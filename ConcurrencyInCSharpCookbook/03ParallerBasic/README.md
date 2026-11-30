# 并行开发基础

本章演示怎样把一段计算分给多个任务，以及调用方何时能拿到完整结果。使用现代 .NET SDK 时，可以在仓库根目录运行 `python ConcurrencyInCSharpCookbook/check_examples.py`，一次验证并行和数据流两章。已安装 .NET Core 2.1 运行时的读者也可以单独运行本章：

```sh
dotnet run --project ConcurrencyInCSharpCookbook/03ParallerBasic -p:RestoreSources=https://api.nuget.org/v3/index.json
```

本章的完整代码见 [Program.cs](Program.cs)。

## Parallel.Invoke

如果两个操作彼此独立，可以交给 `Parallel.Invoke`，调用会等到它们都完成。这个例子把数组分成前后两段，分别将各自的元素乘以 2。长度为奇数时，后半段多处理一个元素。

```csharp
static void ProcessArray(double[] array) {
    int middle = array.Length / 2;
    Parallel.Invoke(
        () => ProcessPartialArray(array, 0, middle),
        () => ProcessPartialArray(array, middle, array.Length));
}

static void ProcessPartialArray(double[] array, int begin, int end) {
    for (int i = begin; i < end; i++)
        array[i] *= 2;
}
```

如果工作项的数量直到运行时才知道，可以把委托放进数组，再传给 `Invoke`。下面的方法重复同一操作 20 次，委托共享的可变状态需要调用方保护。默认入口使用 `Interlocked.Increment` 计数。

```csharp
public static void DoAction20Times(Action action, CancellationToken token) {
    Action[] actions = Enumerable.Repeat(action, 20).ToArray();
    Parallel.Invoke(new ParallelOptions { CancellationToken = token }, actions);
}
```

运行时传入已取消的令牌会抛出 `OperationCanceledException`。如果执行途中才取消，已经启动的委托可以继续执行。需要提前结束的长任务可以在委托内部也检查同一个令牌。

## 并行聚合

对一组数求和时，每个分区可以先求自己的小计，再合并结果。使用 `Parallel.ForEach` 时，只有合并小计才需要同步。

```csharp
static int ParallelSum(IEnumerable<int> values) {
    int total = 0;
    Parallel.ForEach(values, () => 0,
        (item, state, subtotal) => subtotal + item,
        subtotal => Interlocked.Add(ref total, subtotal));
    return total;
}
```

PLINQ 的 `Aggregate` 也支持分区内累加、合并分区、生成最终结果。这里用 0 作初始值，两个累加函数都是加法。输入 1、2、3、4，结果是 10。

```csharp
static int ParallelSumByAggregate(IEnumerable<int> values) {
    return values.AsParallel().Aggregate(
        0,
        (subtotal, item) => subtotal + item,
        (left, right) => left + right,
        total => total);
}
```

只需要整数总和时，可以直接用 PLINQ 的 `Sum`。

```csharp
static int ParallelSumByLinq(IEnumerable<int> values) {
    return values.AsParallel().Sum();
}
```

## 父任务和附加子任务

遍历二叉树时，左右子树可以交给不同任务。下面用两个计数操作演示它们和父任务的关系。父任务没有设置 `DenyChildAttach`，在它的委托内创建的两个任务都指定了 `AttachedToParent`。即使父任务的委托先返回，调用方的 `await parent` 也要等到两个子任务都完成，最终读到 2。

```csharp
static async Task<int> ParentTask() {
    int completed = 0;
    Task parent = Task.Factory.StartNew(() => {
        for (int i = 0; i < 2; i++) {
            Task.Factory.StartNew(() => Interlocked.Increment(ref completed),
                CancellationToken.None, TaskCreationOptions.AttachedToParent,
                TaskScheduler.Default);
        }
    }, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);

    await parent;
    return completed;
}
```

如果手中已经持有一组独立任务，可以用 `await Task.WhenAll(tasks)` 等待整组完成，或用 `await Task.WhenAny(tasks)` 取得最先完成的任务，再等待它以观察其结果或异常。`Task.WaitAll` 和 `Task.WaitAny` 会阻塞调用线程。

## PLINQ 的输出顺序

当每个输入都要产生一个结果时，可以用 `Select`。如果读者需要按输入顺序获取结果，在 `AsParallel()` 后调用 `AsOrdered()`。无序查询的结果有时恰好与输入同序，调用方不能依赖这一点。

```csharp
static IEnumerable<int> MultiplyBy2(IEnumerable<int> values, bool keepOrder) {
    var query = values.AsParallel();
    if (keepOrder) query = query.AsOrdered();
    return query.Select(item => item * 2);
}
```

默认入口的有序示例输出 `2, 4, 6, 8`。

## 验证两章示例

在仓库根目录运行 `python ConcurrencyInCSharpCookbook/check_examples.py` 会构建本章与[数据流基础](../04DataFlow/README.md)，比对 README 中展示的每段 C# 代码，再核对程序输出和退出行为。验证使用 Python 3.7 或更高版本和现代 .NET SDK，已在 SDK 11.0.100 上运行。首次还原需要 nuget.org。未安装 .NET Core 2.1 运行时时，脚本允许程序集在已安装的较高主版本运行。
