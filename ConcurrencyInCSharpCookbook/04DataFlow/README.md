# TPL 数据流基础

TPL Dataflow 可以把异步处理拆成几个独立的块，用 `LinkTo` 将它们连成管道。示例面向 .NET Core 2.1，使用 `System.Threading.Tasks.Dataflow`。使用现代 .NET SDK 时，在仓库根目录运行 `python ConcurrencyInCSharpCookbook/check_examples.py` 即可核对两章输出。已安装 .NET Core 2.1 运行时的读者也可以单独运行本章：

```sh
dotnet run --project ConcurrencyInCSharpCookbook/04DataFlow -p:RestoreSources=https://api.nuget.org/v3/index.json
```

本章的完整代码见 [Program.cs](Program.cs)。

## 链接、发送和完成

这条管道先将输入乘以 2，再减去 2，最后由 `ActionBlock` 把输出加入列表。每个链接都设置 `PropagateCompletion`，因此源块完成后，剩余数据依次流向下游，末端处理完最后一项才会完成。四次输入 10，列表里就应该有四个 18。

```csharp
static async Task<int[]> RunPipeline(int[] values, int parallelism) {
    var options = new ExecutionDataflowBlockOptions {
        BoundedCapacity = 2,
        MaxDegreeOfParallelism = parallelism
    };
    var multiply = new TransformBlock<int, int>(item => item * 2, options);
    var subtract = new TransformBlock<int, int>(item => item - 2);
    var results = new List<int>();
    var collect = new ActionBlock<int>(results.Add);
    var link = new DataflowLinkOptions { PropagateCompletion = true };
    multiply.LinkTo(subtract, link);
    subtract.LinkTo(collect, link);

    foreach (int value in values) {
        if (!await multiply.SendAsync(value))
            throw new InvalidOperationException("Pipeline declined an input.");
    }
    multiply.Complete();
    await collect.Completion;
    return results.ToArray();
}
```

`Complete()` 表示调用方已经发完输入。此后源块会拒收新数据，`Post` 或 `SendAsync` 返回 `false`。先发数据、再关闭入口、最后等待末端，可以同时验证处理结果和完成传播。如果末端是仍有未读取输出的 `TransformBlock`，还需要消费者取走这些结果。

## 异常传播

在下面的两个练习中，转换函数收到 1 就抛出异常。

```csharp
static int DoubleExceptOne(int item) {
    if (item == 1) throw new InvalidOperationException("input 1");
    return item * 2;
}
```

`Post` 返回时，处理该输入的委托可能尚未运行。等待出错块的 `Completion` 可以观察委托抛出的异常。默认入口会输出 `Source fault: input 1`。

```csharp
static async Task HandleBlockFault() {
    var block = new TransformBlock<int, int>(DoubleExceptOne);
    block.Post(1);
    block.Complete();
    try {
        await block.Completion;
    } catch (InvalidOperationException error) {
        Console.WriteLine("Source fault: " + error.Message);
    }
}
```

如果异常沿已设置 `PropagateCompletion` 的链接传到下游，等待下游块时可以收到包装原因的 `AggregateException`。这个例子用 `Flatten()` 枚举原始原因，输出 `Propagated fault: input 1`。

```csharp
static async Task HandlePropagatedFault() {
    var source = new TransformBlock<int, int>(DoubleExceptOne);
    var sink = new ActionBlock<int>(item => Console.WriteLine(item));
    source.LinkTo(sink, new DataflowLinkOptions { PropagateCompletion = true });
    source.Post(1);
    source.Complete();
    try {
        await sink.Completion;
    } catch (AggregateException error) {
        foreach (var cause in error.Flatten().InnerExceptions)
            Console.WriteLine("Propagated fault: " + cause.Message);
    }
}
```

## 断开链接

`LinkTo` 返回一个 `IDisposable`。下面先等待第一个值到达目标块，然后释放链接，再发送第二个值。第二个值留在源块，可从源块读出。若使用带谓词的链接，未匹配的数据也可能留在源块，直到另一个目标能接收它。

```csharp
static async Task<int> ReleaseBlock() {
    var source = new BufferBlock<int>();
    var target = new BufferBlock<int>();
    using (source.LinkTo(target)) {
        source.Post(1);
        await target.ReceiveAsync();
    }
    source.Post(2);
    source.Complete();
    int value = await source.ReceiveAsync();
    await source.Completion;
    return value;
}
```

## 限制流量与并行处理

`RunPipeline` 给第一个转换块设置了 `BoundedCapacity = 2`。它达到容量上限时，生产者会在 `await SendAsync` 等待可用位置。若希望整条管道都有界，下游各块也要设置容量。在分叉管道中，普通源块把一个值交给一个接受它的目标。给目标设置容量可以让其他可用目标也有机会接收。

`MaxDegreeOfParallelism` 控制同一个块内可以同时运行多少次转换。默认入口先以 1 运行，再以 2 处理 10、11、12、13。`TransformBlock` 默认保留输入顺序，末端 `ActionBlock` 串行收集，结果稳定为 `18, 20, 22, 24`。

## 封装自定义数据流块

下面把乘 2、加 2、除以 2 三步封装成一个块。从外部写入的数据要交给第一个块，供读取的结果要来自最后一个块。`DataflowBlock.Encapsulate` 的两个参数分别对应这两个端点。

```csharp
static IPropagatorBlock<int, int> CreateCustomBlock() {
    var multiply = new TransformBlock<int, int>(item => item * 2);
    var add = new TransformBlock<int, int>(item => item + 2);
    var divide = new TransformBlock<int, int>(item => item / 2);
    var link = new DataflowLinkOptions { PropagateCompletion = true };
    multiply.LinkTo(add, link);
    add.LinkTo(divide, link);
    return DataflowBlock.Encapsulate(multiply, divide);
}
```

默认入口发送 10，从封装块取到 11，然后等待它完成。在仓库根目录运行 `python ConcurrencyInCSharpCookbook/check_examples.py`，可以复查输出与代码块。
