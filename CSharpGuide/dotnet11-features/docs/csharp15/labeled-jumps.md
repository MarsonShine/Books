# 带标签的 `break` / `continue`：给外层循环起个名字

嵌套循环里想“从里面直接退出外面”，C# 15 之前只有两条路：设一个布尔标志层层检查，或者 `goto` 到循环后面的标签。前者啰嗦，后者在代码评审里总要解释一遍“我真的只是想跳出循环”。

## 旧写法：`goto ExitLoop`

`knowledge_graph` 的火山 TTS 服务要把 WebSocket 收到的音频帧拼起来，直到服务端发来序号为负的结束帧。收流是一个 `while`，帧类型用 `switch` 分派，结束标记出现在 `switch` 的某个 `case` 里（`0501785` 之前）：

```csharp
while (webSocket.State == WebSocketState.Open)
{
    var message = await ReceiveMessage(webSocket, cancellationTokenSource.Token);

    switch (message.MsgType)
    {
        case MsgType.AudioOnlyServer:
            if (message.Payload != null && message.Payload.Length > 0)
            {
                audioData.AddRange(message.Payload);
            }
            if (message.Sequence < 0)
            {
                goto ExitLoop;      // 想跳出 while
            }
            break;                  // 这里的 break 只跳出 switch

        case MsgType.FullServerResponse:
            /* ... */
            break;

        case MsgType.Error:
            return (false, null, errorMsg);
    }
}

ExitLoop:
if (audioData.Count == 0)
{
    return (false, null, "No audio data received");
}
```

`break` 在这里帮不上忙：它最内层只跳到 `switch` 外面。`return` 也不行——循环结束后还有“没有音频数据”的检查与日志。所以当时用了 `goto`。

`goto` 能用，但代价是：标签与跳转点隔着一个 `while` 和一个 `switch`，读者要跨三层结构对上号；而且标签是一个可被再次 `goto` 的入口，后来者随时可能从别处跳进来，形成意大利面。

## 改写后：标签加在循环上

```csharp
receiveAudio: while (webSocket.State == WebSocketState.Open)
{
    var message = await ReceiveMessage(webSocket, cancellationTokenSource.Token);

    switch (message.MsgType)
    {
        case MsgType.AudioOnlyServer:
            if (message.Payload != null && message.Payload.Length > 0)
            {
                audioData.AddRange(message.Payload);
            }
            if (message.Sequence < 0)
            {
                break receiveAudio;   // 直接退出被标记的 while
            }
            break;

        case MsgType.FullServerResponse:
            /* ... */
            break;

        case MsgType.Error:
            return (false, null, errorMsg);
    }
}

if (audioData.Count == 0)
{
    return (false, null, "No audio data received");
}
```

行为完全等价：`break receiveAudio` 把控制转移到被标记语句之后的第一条语句，也就是 `if (audioData.Count == 0)` 那行——正是原来 `ExitLoop:` 标签所在的位置。少了一个跨层标签，读者不需要再回头找“这个 `break` 到底跳哪儿”。

## 语法与规则

- 标签直接写在循环或 `switch` 语句前面：`name: while (...)`、`name: for (...)`、`name: foreach (...)`、`name: switch (...)`。
- `break name;` 退出被标记的那个循环或 `switch`。
- `continue name;` 让被标记的**循环**进入下一轮；`continue` 不能指向 `switch`。
- 不写标签时，`break`/`continue` 保持原义：最内层可用的语句。
- 只有“直接嵌套在标签语句里”的那条语句拥有该标签。`a: b: while (...)` 中，`while` 的标签是 `b`，不是 `a`。

几条错误写法与实测诊断：

| 写法 | 结果 |
| --- | --- |
| `label: switch (x) { case 1: continue label; }` | `error CS9394`：没有带该标签的外层循环，无法继续 |
| 标签指向 `if`、代码块或语句之外的任意位置 | 标签只能贴在循环或 `switch` 上 |
| 跳到标签前（“跳入作用域”） | 与 `goto` 的规则一致，编译期拒绝 |

`continue` 只能用于循环，这一点值得单独记住：`switch` 可以被 `break` 标记，但不能被 `continue` 标记。

## 一个能数出来的例子

光看语法容易记混 `break` 与 `continue` 的差别，跑一遍就清楚了：

```csharp
int[,] grid = new int[3, 4];
int visited = 0;
outer:
for (int row = 0; row < 3; row++)
{
    for (int column = 0; column < 4; column++)
    {
        visited++;
        if (row == 1 && column == 2)
        {
            break outer;
        }
        if (column == 3)
        {
            continue outer;
        }
    }
}
```

输出是 `labeled jump visited: 7`。数的过程：第 0 行走了 4 列，第 4 列触发 `continue outer`，直接进入下一行；第 1 行走到第 2 列时 `break outer`，整个循环结束。

这个例子还藏着一个容易忽略的点：在这里，`continue outer` 与普通 `continue` 结果相同——第 4 列本来就是最后一列，继续内层也会自然结束。两者的差别出现在“外层循环在内层之后还有语句”的时候：`continue outer` 会跳过那些语句直接开下一轮，普通 `continue` 只结束内层，那些语句照常执行。想验证这点，在内层循环后面加一句 `processedRows++;`，再把 `continue outer` 换成 `continue` 跑一次，计数就不同了。

## 项目里为什么没有全面铺开

`MS.Microservice` 在升级时做过一次审计（`docs/NET11-Optimization-Comparison.md`）：用 Roslyn 语法树扫描 1,137 个 C# 文件，找到 145 个处于另一循环内部的循环节点，排除测试与基准后约 65 个；全仓没有 `goto`；再用语法启发式找“内层赋值、外层读取”的布尔标志，没有找到可以直接删掉的跨层退出。结论是**这一轮不为用语法而改写**。几个被逐个检查过的位置：

| 位置 | 现状 | 判断 |
| --- | --- | --- |
| `ICollectionExtensions` | 内层 `break` 只停当前内层循环 | 跳出外层会改变结果，保持原样 |
| `ExternalIdentity` | 找到匹配后直接 `return` | 已经退出方法，加标签没有收益 |
| `JobExecutor` | 针对当前队列结束扫描，并在 `finally` 里释放资源 | 跨层跳转可能改变调度与清理，保持原样 |
| `CsvHelper` | `quote` 是字段输出格式名 | 不是跨层退出标志，不能用标签替换 |

这其实是这份文档最想强调的一点：**新语法降低的是“表达跨层跳转”的成本，不是“到处跳转”的成本**。判断标准只有一条：这段控制流原本就需要从内层直接结束外层吗？如果是，标签比标志和 `goto` 都清楚；如果本来只需要结束内层，普通 `break` 就是正确答案。

## 什么时候仍然该抽方法

如果循环体已经长到需要滚动屏幕，或者退出后还要处理一堆局部状态，抽成一个方法、用 `return` 退出往往比标签更清楚：

```csharp
private async Task<(bool Success, byte[]? Audio, string? Error)> ReceiveAudioAsync(...)
{
    while (webSocket.State == WebSocketState.Open)
    {
        /* 结束时直接 return */
    }
    return (false, null, "No audio data received");
}
```

TTS 这里没有抽，是因为接收循环依赖大量局部状态（连接、日志计数、取消源），抽出去要传六七个参数，反而更难读。标签的价值区间是“结构简单、但层级必须保留”的场景。

## 分析器与迁移

.NET SDK 带了一条样式规则 `IDE0410`，专门识别“布尔标志传播退出”和“用 `goto` 跳出循环”这两种模式，并给出改写为标签跳转的修复建议。迁移时可以：

1. 打开 `IDE0410`（默认是建议级别），先看它报出来的位置；
2. 逐个确认“是否真的需要退出外层”，只改确实需要的；
3. 改完跑一遍涉及 `finally`、取消、计数的测试，确认退出路径的资源释放与迭代次数没有变化。

## 常见坑

- **把标签当成任意跳转。** 标签只作用于紧随其后的循环或 `switch`，不是 `goto` 的替代品；不能跨方法、不能跳入作用域。
- **`continue` 指向 `switch`。** 直接 `CS9394`。想“跳过本轮剩下的 case”，用 `break` 退出 `switch`，再由外层循环继续。
- **标签重名。** 同一作用域内不能有重名标签；嵌套作用域里的同名标签会让跳转目标变得难以判断，读代码时容易看错，尽量避免。
- **为了消除 `goto` 而引入更复杂的结构。** 如果 `goto` 只是跳到方法末尾做清理，`try/finally` 或抽方法通常更合适。
- **以为标签能改善性能。** 它只是控制流的书写方式，编译结果与 `break`/`goto` 等价，没有运行时开销差异。
