# Runtime Async

> 中文译文，译自 [Runtime Async](https://blog.stephencleary.com/2026/12/runtime-async.html)
> 作者：Stephen Cleary　|　发布于 2026 年 12 月 3 日　|　约 8 分钟阅读

本文是 [2026 C# 降临节日历](https://csadvent.christmas) 的一篇：12 月 1 日到 25 日，每天两篇 C# 文章。

C# 里的 Runtime Async（运行时异步）前不久正式发布了，好几个人让我写一篇讲讲。这不就来了。

## async 的用法

我写的东西，大多是在讲怎么用 `async`：开发者该怎么理解异步代码、该怎么写，一路上总结出最佳实践、避开各种坑。至于 `async` 是怎么实现的，我博客里写得很少。做演讲时也常含糊带过，只说编译器会在 `await` 处把 `async` 方法切开，生成一个状态机，好让方法之后能恢复执行。

那些细节我从没深挖过。真有人感兴趣，我一般会推荐 [Jon Skeet 写得极好的 “eduasync” 系列](https://codeblog.jonskeet.uk/2011/05/08/eduasync-part-1-introduction/)，或者干脆让他自己拿 [ILSpy](https://github.com/icsharpcode/ilspy)、[DotPeek](https://www.jetbrains.com/decompiler/) 这类反编译器（把语言版本调到 `async` 出现之前）去看生成结果。

原因之一是我懒。`async` 刚问世那会儿就很明显：编译器这套变换的细节注定会变。后来确实变了：编译器每次大版本更新，状态机生成的代码都会在性能上做改进，尤其是分配方面。而我懒，不愿意写那种过阵子还得回头更新的文章。就算一直不去更新，我也清楚它已经过时了，光这一点就够让我难受的。从最早发表在 MSDN 上的文章，到这个博客，再到我的书，凡是觉得以后可能要改的细节，我都尽量避开。我可**不**想写什么《VS2012 版 Async C#》《VS2013 版 Async C#》《VS2015 版 Async C#》之类的书。我宁愿写一本经得起时间考验的书，多谢了。

当然，回头看，也许每年出一版确实更赚钱……

扯回来：正因为实现细节会变，我一直不去碰 `async` 的内部实现，只讲开发者该怎么用它。

从这个角度看，Runtime Async 的位置挺有意思：我几乎无话可说。Runtime Async 的意义就在于，你不用改代码的写法。唯一的微小影响，是在“该用 `Task` 还是 `ValueTask`”这个问题上，它让天平稍微往 `Task` 这边偏了一点。除此之外，它对代码写法没有任何影响。

所以按常理，Runtime Async 在我博客上根本排不上号。可你现在就在读一篇讲 Runtime Async 的文章（姑且算在讲吧，前提是我能讲到正题）。事实是，在 `async` 这块我勉强算个二把手（一把手当然是 Stephen Toub），所以总觉得该说点什么。

## Runtime Async 的用法

Runtime Async 是 .NET 10 里作为预览特性引入的。说实话，我连试都没试。我一般不怎么碰预览特性（Async CTP 是个明显的例外）。Runtime Async 的开发进度我盯了一阵，确认**用法**上没变化，然后就丢到一边不管了。它就是个性能优化，该来总会来。

写这篇文章的时候，.NET 11 刚发布，Runtime Async 已经进了 .NET 11，BCL 更是直接用 Runtime Async 编译的。不过你自己的代码默认不开，得手动启用。因为在一些边角情况下，Runtime Async 还跑不过状态机——那套状态机虽然更复杂，但毕竟已经做了十五年的优化。

你可能会琢磨：那我到底该不该开？我的答案是，大概该开。我自己还没遇到过由 Runtime Async 引起、严重到让人放弃使用的性能问题。我估计等 .NET 12 发布，这些坑都会填平，那个版本里 Runtime Async 会对所有人默认开启。

顺带说一句：用 Runtime Async 编译的代码，调用没开这个特性的代码完全正常，反过来也一样。向前、向后都完全兼容。

## 原来的 async 做了什么

先回头看看 Runtime Async 出现之前，`async` 做了什么。[最早那篇老文](https://blog.stephencleary.com/2012/02/async-and-await.html)讲用法依然不过时，这里再往实现里多看两眼。

我在“Async Intro”那场演讲里说过，`async` 关键字干两件事：让 `await` 能用，以及把方法拆成一个状态机。每个 `await` 都是一个可能的让出点：方法在此暂停，一个延续（continuation）挂到被 `await` 的对象上，线程回到调用方。等那个对象完成，延续执行，方法接着往下跑。方法恢复后跑在哪个线程之类的细节，这里不展开，博客别处写过（而且这些细节不受 Runtime Async 影响）。今天我关心的是状态机。

用我现在装的这套 .NET SDK，下面这段 .NET 11 代码：

```csharp
async Task MyMethod()
{
    await Task.Delay(1);
}
```

会被编译成下面这样（连支撑它的状态机一起）：

```csharp
[AsyncStateMachine(typeof(<MyMethod>d__9))]
private Task MyMethod()
{
    <MyMethod>d__9 stateMachine = default(<MyMethod>d__9);
    stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
    stateMachine.<>1__state = -1;
    stateMachine.<>t__builder.Start(ref stateMachine);
    return stateMachine.<>t__builder.Task;
}

[StructLayout(LayoutKind.Auto)]
[CompilerGenerated]
private struct <MyMethod>d__9 : IAsyncStateMachine
{
    public int <>1__state;
    public AsyncTaskMethodBuilder <>t__builder;
    private TaskAwaiter <>u__1;

    private void MoveNext()
    {
        int num = <>1__state;
        try
        {
            TaskAwaiter awaiter;
            if (num != 0)
            {
                awaiter = Task.Delay(1).GetAwaiter();
                if (!awaiter.IsCompleted)
                {
                    num = (<>1__state = 0);
                    <>u__1 = awaiter;
                    <>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
                    return;
                }
            }
            else
            {
                awaiter = <>u__1;
                <>u__1 = default(TaskAwaiter);
                num = (<>1__state = -1);
            }
            awaiter.GetResult();
        }
        catch (Exception exception)
        {
            <>1__state = -2;
            <>t__builder.SetException(exception);
            return;
        }
        <>1__state = -2;
        <>t__builder.SetResult();
    }

    [DebuggerHidden]
    private void SetStateMachine([Nullable(1)] IAsyncStateMachine stateMachine)
    {
        <>t__builder.SetStateMachine(stateMachine);
    }
}
```

眯起眼睛看一会儿，能认出原来的代码：初始状态是 `-1`，所以它调用 `Task.Delay(1).GetAwaiter()`；如果 awaiter 还没完成，就把状态置为 `0`，挂上延续（`OnCompleted`），然后返回。下次 `MoveNext` 被调用时，它从 awaiter 上取出结果，把状态置为 `-2`（终止态），再把结果（要么没有结果，要么是个异常）交给异步方法构建器处理。方法体越复杂，生成的状态机也就越夸张。

具体细节不重要，重点是：这代码很复杂。

一个有意思的小插曲：状态机里的方法名叫 `MoveNext`。这事我有自己的猜想，但 C# 编译器团队从没人证实过，所以纯属个人瞎琢磨。我猜最早接下“实现 `async`”这个任务的人，看到需求是“把方法变成状态机”，立刻发现这跟编译器里早就有的一个“把方法变成状态机”操作非常像——也就是[迭代器块](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/building-software/iterators?WT.mc_id=DT-MVP-5000058)。于是这个人从那段变换代码复制粘贴起步，里面自然带着 `MoveNext`——[迭代器状态机里“做下一件事”的方法就叫这个名](https://learn.microsoft.com/dotnet/api/system.collections.ienumerator.movenext?WT.mc_id=DT-MVP-5000058#system-collections-ienumerator-movenext)。结果 `async` 状态机里也留下了 `MoveNext`，尽管这个名字从不对外暴露，只能在堆栈跟踪里看到。

`async` 代码还有一点：它把开发工具折腾得够呛。Visual Studio（还有 VS Code）、各种反编译器、性能分析器，前后花了好几年才都能处理 `async` 代码，而且用着不难受。现在 .NET 运行时会自动帮你清理异常堆栈。小提示：要是你还在 .NET Framework 上，我深表同情，建议看看 [Ben.Demystifier](https://github.com/benaadams/Ben.Demystifier)，它提供差不多的堆栈清理功能。

## Runtime Async 做了什么

同样这段代码，在 .NET 11 里编译，这次打开 Runtime Async：

```csharp
async Task MyMethod()
{
    await Task.Delay(1);
}
```

变成了：

```csharp
[MethodImpl(MethodImplOptions.Async)]
private Task MyMethod()
{
    AsyncHelpers.Await(Task.Delay(1));
    return;
}
```

没开玩笑，整个方法就这些。这次不用眯眼：方法调用 `Task.Delay(1)`，`await` 被换成了一个[方法调用](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.asynchelpers?WT.mc_id=DT-MVP-5000058)。

`MethodImplOptions.Async` 这个标记告诉运行时：这个方法由它负责。返回值只是其中一个方面：`MyMethod` 返回 `Task`，可 `return` 语句后面什么值都没有。生成的 IL 里就是一条 `ret`，栈上没压任何值；放在别的方法里，这会导致栈下溢，但有 `MethodImplOptions.Async` 标记，运行时会正确处理这个方法。

## 所以呢？

好处之一：分配更少。倒也不是永远更少，但在最常见的场景里——一个 `async` 方法调另一个 `async` 方法，中间几乎不干别的——Runtime Async 有可能把中间那个 `Task` 整个省掉。说白了，它大致能判断出“这里本来就可以用 `ValueTask`”，然后自动替你改成那样。这就是我在开头说它让天平稍微偏向 `Task` 的原因：有些情况下它会把 `Task` 自动转成 `ValueTask`（而且随着 Runtime Async 后续的优化，我预计适用的范围还会扩大）。

另一个性能好处：JIT 优化器能把代码看得清楚得多。以前 C# 编译器生成的是那个状态机，JIT 拿到的是这一大团乱麻，还得硬着头皮去优化。现在 C# 编译器生成的代码小得多，比如 `await` 直接变成 `AsyncHelpers.Await`，JIT 面对更简单的代码，优化效果也好得多。别忘了 JIT 编译是有时间限制的：它得在“把代码优化好”和“这代码马上就要跑”之间找平衡，所以必然带一些启发式规则，碰到复杂代码干脆两手一摊，原样执行。不难想象这样一种优化：在 `await` 之前证明了某个事实，`await` 之后接着用。老代码里，这件事落在复杂状态机的两个不同分支上（甚至分属不同的调用！）；新代码里，这个事实只要跨过一条方法边界就行。本质上，JIT 现在把 `await` 当作一等操作，围绕它做优化就能高效得多。

最后一个性能好处很直白：代码就是变小了。占用的内存更少，IL 指令更少，诸如此类。把代码体积压到这个程度，还会带来一些附带的性能好处。

Runtime Async 还有一个与性能无关的好处：代码简单了，开发工具理解起来轻松得多。堆栈跟踪会自然更清晰（异常抛出前后都是），以后的性能分析器、调试器之类支持 `async` 代码也会容易很多。

总的来说，那些边角情况先放一边，我认为 Runtime Async 带来的更像是性能上的一次跃升，而不只是增量优化。往后这类优化还会越来越多，`async` 只会更好用！

觉得有帮助？欢迎[请我喝杯咖啡](https://github.com/sponsors/StephenCleary?frequency=one-time&amount=5)。谢谢！
