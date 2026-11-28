# 封闭层次：让“还有没有别的分支”变成编译期问题

`union` 解决的是“几个互不相关的类型选一个”。但有些结果共享同一份数据、有共同的基类成员，还想分好几层继承——这时需要的是**封闭的继承层次**：编译器知道全部直接子类型，于是 `switch` 不用兜底分支也能被判定为穷举。

## 旧写法：开放继承 + 永远不会被删除的 `default`

C# 15 之前，想表达“这三种结局就这些了”，只能靠约定和访问修饰符：

```csharp
internal abstract record SaveOutcome;
internal sealed record GeneratedOutcome(int Version) : SaveOutcome;
internal sealed record ReusedOutcome(int Version) : SaveOutcome;
```

看起来封闭，其实不是。基类是 `abstract`，任何能访问它的程序集都能再派生。编译器因此按“开放层次”分析：`switch` 表达式永远被判定为非穷举，必须写兜底：

```csharp
string Label(SaveOutcome outcome) => outcome switch
{
    GeneratedOutcome generated => $"generated v{generated.Version}",
    ReusedOutcome reused => $"reused v{reused.Version}",
    _ => throw new InvalidOperationException("unknown outcome")
};
```

这个 `_` 分支带来两个后果。第一，新增 `StaleOutcome` 时，所有 `switch` 都不会报警，只在运行时抛异常。第二，兜底分支写得越自然，越没人回头检查它是否真的不可达。

旧版 C# 里有一种“半封闭”技巧：给基类加 `private protected` 构造函数，让外部程序集无法调用它，从而无法派生。但它依赖构造函数的可访问性，遇到 record 的复制构造函数、`InternalsVisibleTo` 的友元程序集，都要逐个确认，编译器仍然按开放层次分析。

## C# 15 的 `closed`

在类（含 record class）上加 `closed`，直接子类型就被限制在声明程序集、同一模块内：

```csharp
// 程序集 1
public closed record class JobStatus;
public record class Queued : JobStatus;
public record class Running(int PercentComplete) : JobStatus;
public record class Completed(TimeSpan Elapsed) : JobStatus;
public record class Failed(string Error) : JobStatus;

// 程序集 2
public record class Paused : JobStatus;   // error: 'JobStatus' 是封闭类
```

规则不多，但每条都会影响设计：

| 规则 | 说明 |
| --- | --- |
| 隐含 `abstract` | `closed` 类不能实例化，也不能叠加 `sealed`、`static` 或显式 `abstract`（实测叠加得到 `CS9381`） |
| 同一程序集、同一模块 | 直接子类型必须与封闭基类同程序集同模块；`InternalsVisibleTo` 不解除限制 |
| 不传递 | 从封闭类派生的类默认仍是开放的，除非它也标 `closed`。想让整棵树都封闭，每一层都要标 |
| 泛型子类受限 | 泛型类直接继承封闭类时，它的每个类型参数都必须出现在基类规格里，否则报错 |

`closed` 是上下文关键字，只在类声明修饰符的位置有特殊含义；要用它作标识符，写 `@closed`。

一旦直接子类型固定，`switch` 表达式覆盖全部子类型即被视为穷举，不需要 `default`、`_` 或 `var`：

```csharp
static string Label(SaveResult result) => result switch
{
    Generated g => $"generated v{g.Version}",
    Reused r => $"reused v{r.Version}",
    Stale => "stale"
};
```

## 案例一：保存提示词的三种结局

`knowledge_graph` 的目录提示词生成后要落库。写库的结果有三种：写入新版本、命中当前版本（幂等复用）、因输入变化放弃写入。`0501785` 之前，它用一个四字段记录加三个布尔/可空字段表达（`CatalogueChatPromptService.cs`）：

```csharp
internal sealed record CataloguePromptSaveResult(
    DialogGenerationResult Generation,
    int? PromptVersion,
    bool StaleInput,
    bool ReusedExistingVersion);
```

四个字段里，`PromptVersion` 有 2 种状态、两个布尔各 2 种，共 8 种组合，业务只承认 3 种。构造一个“过期结果”时，仍然可以顺手塞进一个版本号，没有任何东西阻止你。

改写后是一个封闭记录，三个叶子各带自己的数据：

```csharp
/// <summary>
/// 保存新版本、复用当前版本或因输入变化放弃写入。三种结果都携带本次生成的审计信息。
/// </summary>
internal closed record CataloguePromptSaveResult(DialogGenerationResult Generation)
{
    internal sealed record Generated(DialogGenerationResult Generation, int Version) : CataloguePromptSaveResult(Generation);
    internal sealed record Reused(DialogGenerationResult Generation, int Version) : CataloguePromptSaveResult(Generation);
    internal sealed record StaleInput(DialogGenerationResult Generation) : CataloguePromptSaveResult(Generation);

    internal static CataloguePromptSaveResult FromSavedVersion(
        DialogGenerationResult generation, int? currentVersion, int? savedVersion) => savedVersion switch
    {
        null => new StaleInput(generation),
        int version when version == currentVersion => new Reused(generation, version),
        int version => new Generated(generation, version)
    };

    internal string GetSavedPrompt(int catalogueId) => this switch
    {
        Generated or Reused => Generation.Prompt,
        StaleInput => throw new ChatPromptStaleInputException(catalogueId)
    };
}
```

**公共数据放在基类。** `Generation` 是三种结局都需要的审计信息，放在封闭基类的构造参数里；叶子再各自补充 `Version`。这样即使写入过期，批处理仍能记录调用与指纹——`StaleInput` 没有版本号，但没丢生成信息。

**工厂方法把“可空版本号”收敛到一个地方。** `FromSavedVersion` 是唯一需要处理 `int?` 的地方，用 `switch` 表达式把三种组合一次分派完；`null` 表示数据库没有返回版本，等于过期。它的五个用例直接写进了测试：

| `currentVersion` | `savedVersion` | 期望状态 |
| --- | --- | --- |
| `null` | `1` | `Generated` |
| `4` | `5` | `Generated` |
| `4` | `4` | `Reused` |
| `4` | `null` | `StaleInput` |
| `null` | `null` | `StaleInput` |

**“过期”的处理交给调用方决定。** 在线入口只需要提示词，于是调用 `GetSavedPrompt`，过期就抛异常；批处理需要把过期写进任务状态，于是自己匹配三个变体：

```csharp
(item.Status, item.PromptVersion) = result switch
{
    CataloguePromptSaveResult.Generated saved => (ChatPromptGenerationItemStatus.Generated, saved.Version),
    CataloguePromptSaveResult.Reused saved => (ChatPromptGenerationItemStatus.Reused, saved.Version),
    CataloguePromptSaveResult.StaleInput => (ChatPromptGenerationItemStatus.StaleInput, (long?)null)
};
if (result is CataloguePromptSaveResult.StaleInput)
{
    item.FailureCode = "stale_input";
    item.ErrorMessage = "Source or prompt version changed during generation.";
}
```

这段 `switch` 没有兜底分支，新增第四个结局（比如“写入冲突”）时，编译器会在所有没更新的 `switch` 上给 `CS8509`，这正是本次重构想要的效果。

**`Generated or Reused` 这种“或模式”也是穷举的一部分。** `GetSavedPrompt` 没有分别处理 `Generated` 和 `Reused`，因为它们对“取提示词”这件事行为相同；`or` 模式仍然让编译器把两个子类型都算作已覆盖。

## 案例二：用封闭层次表达解析状态机

第二个案例在题库解析里（`question-bank-import/QuestionBank.Import/AiQuestionProjection.cs`）。OCR 出来的题块要判断“这段内容属于哪个单元的听力专项提优”，而标题里可能根本没有单元号。实现是一台小状态机，五种状态用封闭层次表示：

```csharp
private closed record JoininSection;
private sealed record UnclassifiedSection : JoininSection;
private sealed record AnswerSection : JoininSection;
private record UnitSection(int Number) : JoininSection;
private sealed record TopupSection(int Number, string Marker) : UnitSection(Number);
```

注意层次结构：`TopupSection` 不是直接继承 `JoininSection`，而是继承 `UnitSection`。这样一次类型测试能同时覆盖两层语义：

- `section is UnitSection active` 对 `UnitSection` 和 `TopupSection` 都成立，都能拿到 `Number`；
- `section is TopupSection current` 只有提优段成立，能拿到 `Marker`；
- `section is AnswerSection` 就是“已进入答案区”。

循环里两处用到封闭性：

```csharp
if (previousMaterial != block.Source.MaterialId)
{
    section = section switch
    {
        AnswerSection => unclassified,
        UnclassifiedSection or UnitSection => section
    };
    previousMaterial = block.Source.MaterialId;
}
if (section is AnswerSection) continue;
```

材料切换时要决定“状态是否延续”。答案区是当前材料专属的，换材料就重置；普通单元与提优段可以跨材料延续。这个 `switch` 只有两臂，却覆盖了全部四个直接子类型（`UnclassifiedSection`、`AnswerSection`、`UnitSection`，而 `TopupSection` 被 `UnitSection` 臂覆盖）。编译器知道直接子类型就是这些，于是不要求 `_` 分支。如果哪天有人加了 `ReviewSection`，这里立刻出现 `CS8509`——在题目解析这种事上，漏一个状态的代价往往是一批题被归错单元。

## 编译器给什么、不给什么（实测）

| 写法 | 结果 |
| --- | --- |
| 覆盖全部直接子类型的 `switch` 表达式 | 无警告、无错误 |
| 漏掉 `Stale` 一个子类型 | `warning CS8509`，消息点名 `Stale` |
| 在三个子类型分支之后再加 `SaveResult => "base"` | `error CS8510`：该模式不可达 |
| `public closed sealed class Both { }` | `error CS9381`：闭合类型不能是密封或静态类型 |
| `switch` 的主语可空（如 `SaveResult?`） | 还需要 `null` 分支，否则提示 `null` 未处理 |

`CS8510` 值得特别说：它证明“基类型分支”确实覆盖全部子类型。把 `SaveResult` 这一个臂放在最前面，后面的子类型臂反而全部不可达；放在最后，则它自己不可达。

## `closed` 和 `union` 怎么选

两者都能让编译器检查穷举，差别在“成员是不是共享”：

| 需求 | 选 `closed` | 选 `union` |
| --- | --- | --- |
| 子类型共享字段/方法 | ✅ 基类放公共成员 | ❌ union 不定义成员 |
| 需要多级继承（子类型再分叉） | ✅ 中间层可标 `closed` | ❌ 只有一层 case |
| 只是“几种互斥的值” | 过度设计 | ✅ 声明即完成 |
| 需要在 case 上挂方法 | 可以，但继承更自然 | ✅ union 允许方法体 |
| 需要值语义 | 引用类型层次 | ✅ union 是 struct（case 为引用类型时不多分配） |

一个实用判断：如果你发现自己在写“抽象基类里没有任何成员，只有 `switch` 用它分类”，那它其实是个 union；反过来，如果几种结局共享一大段审计逻辑，用 `closed` 基类更省事。

## 迁移与兼容

**封闭性是对外承诺的收紧。** 一个 `public closed` 类发布之后，第三方再也无法派生。项目里因此把封闭类型声明为 `internal`（`CataloguePromptSaveResult`、`JoininSection` 都是），只在程序集内享受穷举检查，不改变公共契约。

**友元程序集也不行。** `InternalsVisibleTo` 只会让友元看到类型，不能让它派生封闭类型。测试项目因此只做“观察”，不继承。

**record 的复制构造函数要考虑。** `record` 生成的 `protected` 复制构造函数仍然存在，但它不构成“新的直接子类型”；真正限制派生的是 `closed` 修饰符本身。迁移时若原来靠 `private protected` 构造函数挡派生，要逐个确认旧的派生入口在 `closed` 下仍然合法（同程序集内）。

**测试策略。** 穷举性由编译器保证（前提是消费端写成 `switch` 表达式而不是语句），测试只需要覆盖每种结局的**行为**，不必再为“未知子类型抛异常”写用例。`CataloguePromptSaveResult` 的测试就是一个 `Theory`，五行数据分别对应五种版本组合。

## 常见坑

- **以为 `closed` 会传递。** 从封闭类派生的类默认开放；要整棵树封闭，每层都要标。想顺便禁止继续派生，用 `sealed`。
- **可空主语漏 `null`。** 匹配 `SaveResult?` 时 `null` 也是可能值，缺少 `null` 分支同样不算穷举。
- **把基类型臂放在最前面。** 后面所有子类型臂都会 `CS8510`。基类型臂只在“想统一处理剩余全部”时使用，且应放最后。
- **封闭类型上再写 `abstract`/`sealed`/`static`。** 直接 `CS9381`；`closed` 已隐含 `abstract`。
- **用 `closed` 关掉公开可扩展点。** 公开的事件、命令、插件契约一旦封闭，外部实现全部失效。`MS.Microservice` 的 Lab 订单事件正是因此保留开放（见[迁移手册](migration.md#not-adopted)）。
- **把 `closed` 当关键字用。** 它是上下文关键字，变量名叫 `closed` 没问题；只有在修饰符位置需要写 `@closed` 才按标识符解析。

