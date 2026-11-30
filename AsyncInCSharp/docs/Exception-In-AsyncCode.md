# 异步异常

在异步代码中，异常是在各自工作在他们自己的调用栈上的，每个方法调用回来，通过他们到达 try catch 并捕捉它们，或者离开这段代码。在异步代码中，特别是在一个方法在等待完成被恢复之后，当前调用栈就与程序员的意图关系不大了，主要是包含框架恢复异步方法的逻辑。异常将在调用的代码中可能被捕获，并且捕捉的堆栈跟踪根本没有用处，所以 C# 改变异常行为会更加有用。

> 你可以在调试器中看到调用栈信息

## 在 Task 返回的方法中的异常

很多异步方法你都会返回一个 Task 或是 Task<T>。这些方法是链式的，它们每个都在等在下一个完成，异步方法的调用栈与同步代码的调用栈很相似。C# 努力使异步方法的异常行为与同步方法的异常行为一样。实际上，**try...catch** 里的异步代码会捕捉异常抛出的异常。

```c#
async Task Catcher() {
    try {
        await Thrower();
    } catch(AlexsException) {
        //发生异常将运行这部分代码
    }
}
async Task Thrower() {
    await Task.Delay(100);
    throw new AlexsException();
}
```

> 直到运行到第一个 await，同步调用栈以及链式异步调用的堆栈都是相同的。此时异常的行为任然会因为一致性而改变，但是所需的改变要小的多。

为此，C# 会捕捉你异步方法中的所有异常。当发生异常时，会返回一个 Task 给调用者，异常信息就在里面。这个 Task 就是 Faulted。如果一个方法正在等待的这个 Task 失败了，这个方法就会由正在等待的 Task 抛出的异常恢复。

异步方法中抛出的异常对象与 await 这个方法后的 Task 中抛出的异常信息对象是相同的。向上传播调用栈时，会继续收集堆栈跟踪，把它新增到已经存在的这个堆栈跟踪中。你甚至尝试重新抛出异常时，会比较惊讶。举个例子，在手写异步代码中，它在 .NET Exception 类型中，作为一个新的特性。

这里有一个两个链式异步方法的堆栈跟踪信息。我自己的代码会高亮显示：

System.NullReferenceException: Object reference not set to an instance of an object.
   at **FaviconBrowser.MainWindow.<GetFavicon>dc.MoveNext() in**
**MainWindow.xaml.cs:line 74**
--- End of stack trace from previous location where exception was thrown ---
   at System.Runtime.CompilerServices.TaskAwaiter.ThrowForNonSuccess(Task task)
   at 
System.Runtime.CompilerServices.TaskAwaiter.HandleNonSuccessAndDebuggerNotification(T
ask task)
   at System.Runtime.CompilerServices.TaskAwaiter`1.GetResult()
   **at FaviconBrowser.MainWindow.<GetButton_OnClick>d0.MoveNext() in**
**MainWindow.xaml.cs:line 41**
--- End of stack trace from previous location where exception was thrown ---
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.<ThrowAsync>b__0(Object 
state)
   at ... Framework methods

要注意 **MoveNext** 已经被编译器转化了，这方面可以看第十四章。在我的每行里有少许的框架方法，但是我任然可以得到我自己调用引起的异常结果这样的效果。

## 未被捕获的异常

同步代码和异步代码一个重要的不同就是被调用的方法抛出的异常。在异步方法中，它是在 await 处抛出的而不是方法实际抛出的地方。显然，如果你调用方法和 await 分开的话，就会出现捕获不到异常的情况，例如下面这段代码

```c#
Task task = Thrower();//never throws exceptions;
try {
    await task;
} catch (Exception e) {
    //Exception will reach here;
}
```

异步方法是很容易忘掉 **await** ，特别是返回一个非泛型的 Task，因为你无需这个方法返回任何值。这就相当于使用空的 catch 块来捕获所有异常并且忽略它们。这是不对的，因为它会导致程序中无效的状态，就好像 bug 发生他们的 bug 引起的一样。一定要总是等待调用异步方法，来避免浪费太多时间来调试。

> 这种忽略异常的行为实际上从 .NET 版本异步方法之前改变过来的。如果你期望异常在你的 TPL 代码重新抛出在线程释放的时候，那么在 .net4.5 应该不会太久就会支持这个功能的。

## 异步 void 方法异常

异步方法返回 void 是不能 await 的，所以他们在异常方面是与众不同的。我们不喜欢它们的异常总是未捕捉的。相反，任何异常离开 async void 方法都在会调用他的线程中重新抛出异常：

1. 如果异步方法被调用的时候存在 SynchronizationContext，则异常被 **Posted**
2. 如果不是，则在线程池抛出异常

在大多数情况，它们最后都将会结束处理，除非一个未处理的异常处理被附加到合适的事件中。那这可能不是你想要的，这也是你应该只写异步 void 方法以便内部代码调用的一个理由，或者你能保证它不会抛出异常。

## 只一次触发（Fire And Forget）

如果调用方决定让任务在后台运行，仍然需要有人观察失败。下面的扩展方法给任务注册一个只在失败时运行的延续，读取 `Exception` 并写入标准错误。任务成功或取消时不会打印故障。

```csharp
public static void ForgetSafety(this Task task) {
    _ = task.ContinueWith(failed => Console.Error.WriteLine(failed.Exception),
        CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted, TaskScheduler.Default);
}
```

调用后原任务继续运行。若调用方需要确认工作或日志在进程退出前完成，应保留任务并等待它。[完整扩展方法](../ExceptionInAsync/FireAndForget.cs)

## AggregateException 以及 WhenAll

同时等待多项操作时，一项先失败，其他任务仍可能在运行。`Task.WhenAll` 在所有输入任务都完成后才结束。只要有一个任务失败，组合任务就进入 `Faulted` 状态。即使有多个任务失败，单次 `await` 也只抛出其中一个异常。要查看全部直接原因，可以保留组合任务，再读取 `Exception.InnerExceptions`。

```csharp
public static async Task<IReadOnlyList<Exception>> CollectFailuresAsync(params Task[] tasks) {
    Task all = Task.WhenAll(tasks);
    try {
        await all;
    } catch when (all.IsFaulted) {
        return all.Exception.InnerExceptions;
    }
    return Array.Empty<Exception>();
}
```

[异常聚合示例](../ExceptionInAsync/MultipleException.cs)传入两个已失败的任务，输出两个错误。全部任务成功时，上面的方法返回空集合。如果有任务取消且没有任务失败，组合任务会被取消，`Exception` 为 `null`。这里的过滤条件让取消继续传播，调用方仍能观察到取消状态。

在仓库根目录执行以下命令可验证多个失败、纯取消、成功以及后台任务发生的故障。

```sh
dotnet run --project AsyncInCSharp/tests/ExceptionObservation -c Release -p:RestoreSources=https://api.nuget.org/v3/index.json
```

## 同步抛出异常

TAP 还推荐允许方法同步抛出异常，但是只有在调用方法时它标识错误的时候（比如在检查某个值是否为 null），而不是一个真正发生异常的。我们也已经看到异步方法捕捉任何异常以及存储到 Task 中，无论这个异常是否发生在第一个 await 之前。所以如果你想同步抛出异常，那么你就需要严格这样使用：在调用异步方法之前使用同步方法来检查错误。

```c#
private Task<int> GetIntegerAsync(int number) {
    if (number == 0) throw new ArgumentException(nameof(number));
    return GetIntegerInternalAsync(number);
}

private Task<int> GetIntegerInternalAsync(int number) {
    return Task.FromResult(number);
}
```

这样做可以让你更容易截获追踪堆栈。这种努力值得么？我对此表示怀疑。但是对理解是非常有帮助的。

## 最后

你要在异步方法中使用 **try...finally** 语句块，它会如你期望的那样运行。在方法运行到离开 **finally** 语句块之前，它是能确保运行。这与是否通过正常执行（流经finally块）离开无关，也与 try 块中是否发生异常无关。

但是这也一个隐藏的警告。对于异步方法，它不能保证方法就能运行离开。你很容易的就能写一个方法并 await，暂停，然后被遗忘并垃圾回收。

```c#
private async void AlexsMethod() {
    try {
        await DelayForever();
    } finally {
        // 永远不会发生
    }
}

private Task DelayForever() {
    return new TaskCompletionSource<object>().Task;
}
```

这里我用了 **TaskCompletionSource** 创建一个可操纵的 Task，然后简单的遗漏它。因为在 AlexsMethod 中已经没有任何线程了，这就意味着它不会恢复或重新抛出异常。最终被垃圾回收。

所以在异步方法中提供 **finally** 会变得更弱。