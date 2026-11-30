# C# `Lazy<T>` 的三种线程安全模式与异常缓存

本站阅读笔记。原文作者 Andrew Lock，发表于 2026 年 11 月 3 日。[Understanding Lazy&lt;T&gt; thread safety modes](https://andrewlock.net/understanding-lazy-thread-safety-modes/)

## 第一次用到时再创建

假设服务里只有一部分请求需要查商品编码。可以把查找表的构建方法交给 `new Lazy<T>(构建方法)`，在查询时用 `.Value` 取表。第一次查询负责构建，后面的查询复用同一张表。

把下面的代码放进 .NET 控制台项目的 `Program.cs` 就能运行。

```csharp
using System;
using System.Collections.Generic;

var productCodes = new Lazy<HashSet<string>>(BuildProductCodes);
Console.WriteLine("Created Lazy");
Console.WriteLine(productCodes.Value.Contains("P100"));
Console.WriteLine(productCodes.Value.Contains("P999"));

static HashSet<string> BuildProductCodes()
{
    Console.WriteLine("Building index");
    return new HashSet<string>(StringComparer.Ordinal) { "P100", "P200" };
}
```

```text
Created Lazy
Building index
True
False
```

`BuildProductCodes` 是工厂方法。把方法名传进去，只是告诉 `Lazy<T>` 将来要执行什么。输出中的 `Building index` 只出现一次，而且在第一次读取 `.Value` 时才出现。首次查询会承担构建耗时。

放进服务类时，可以把示例中的局部变量改成字段 `private readonly Lazy<HashSet<string>> _productCodes = new(BuildProductCodes);`，在查询方法里调用 `_productCodes.Value.Contains(code)`。让需要共用查找表的请求使用同一个服务实例。如果每次查询都新建 `Lazy<T>`，每次都要重新构建。上面的 `HashSet<string>` 建好后只用来查询。若还要更新共享的集合，更新操作需要自己的同步机制。[Microsoft Learn `Lazy<T>`](https://learn.microsoft.com/en-us/dotnet/api/system.lazy-1?view=net-10.0)

## 默认模式够用吗

上面的构造函数使用默认的 `ExecutionAndPublication`。如果两个请求第一次同时读 `.Value`，一个请求构建索引，另一个等它完成。构建成功后，两个请求拿到同一张表。对昂贵的初始化，或者只应执行一次的注册操作，先用这个默认写法。

如果确实要改变行为，给构造函数加上第二个参数，并引入 `System.Threading`。例如 `new Lazy<HashSet<string>>(BuildProductCodes, LazyThreadSafetyMode.PublicationOnly)`。

| 模式 | 什么时候用 | 第一次有多个线程来取值 | 传入的工厂抛异常时 |
| --- | --- | --- | --- |
| `ExecutionAndPublication` | 多线程共享，构建应只做一次 | 一个线程构建，其他线程等待 | 缓存异常 |
| `PublicationOnly` | 构建可重复执行，多构建几份也能接受 | 多个线程可各自构建，只保留一个成功结果 | 本次读取抛出，实例不缓存异常 |
| `None` | 确定始终由同一个线程使用，例如仅供 UI 线程读取 | 没有同步，多线程访问的行为未定义 | 缓存异常 |

用 `PublicationOnly` 时，假设请求 A 和 B 都已开始构建，B 的结果先被存下来。A 成功结束时也拿到 B 的结果，A 自己造出的那份会被丢弃。如果 A 抛出异常，即使 B 已经成功，A 的这次读取仍然会失败。等 A 再次读取 `.Value`，才会拿到 B 已存下的结果。

因此，要用 `PublicationOnly`，先确认重复执行的代价。重复生成一张小查找表通常容易接受，重复写入外部系统或注册回调则会产生额外副作用。被丢弃的结果即使实现了 `IDisposable`，`Lazy<T>` 也不会替你释放它。[Microsoft Learn `LazyThreadSafetyMode`](https://learn.microsoft.com/en-us/dotnet/api/system.threading.lazythreadsafetymode?view=net-10.0) · [.NET 运行时实现](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Lazy.cs)

## 文件恢复了，为什么下一次查询还是失败

把示例中的工厂换成读商品文件。若第一次读取发生在文件暂时不可用时，默认模式会把工厂抛出的异常存到这个 `Lazy<T>` 实例里。即使文件恢复，第二次读同一个 `.Value` 仍会抛出同一个异常，读取文件的方法也不会再执行。`IsValueCreated` 此时仍为 `false`，它只告诉你有没有成功创建值。

表中的异常规则针对传入工厂的构造方式。比如 `new Lazy<ProductIndex>(() => new ProductIndex())` 传入了工厂，适用表中的规则。`new Lazy<ProductIndex>()` 则让 `Lazy<T>` 直接调用 `ProductIndex` 的公开无参构造函数。这个构造函数抛出的异常在三种模式中都不缓存，后续读取可以再试。若用的是 `ExecutionAndPublication`，这些尝试仍然一次只执行一个。[Microsoft Learn 异常缓存规则](https://learn.microsoft.com/en-us/dotnet/api/system.threading.lazythreadsafetymode?view=net-10.0#remarks) · [`IsValueCreated`](https://learn.microsoft.com/en-us/dotnet/api/system.lazy-1.isvaluecreated?view=net-10.0)

## 既要失败后重试，又要避免并行构建

如果商品文件可能暂时读不到，又不希望两个请求一起构建查找表，可以用带锁的 `LazyInitializer.EnsureInitialized`。在服务对象里用一个字段存结果，另一个字段用来同步。查询时把这两个字段和构建方法传进去。同一时间只会有一个线程执行工厂，成功后就把结果存下来。[Microsoft Learn `LazyInitializer.EnsureInitialized`](https://learn.microsoft.com/en-us/dotnet/api/system.threading.lazyinitializer.ensureinitialized?view=net-10.0)

下面模拟文件第一次读不到、第二次恢复。代码中的 `codes` 和 `syncLock` 对应服务里的两个字段。

```csharp
using System;
using System.IO;
using System.Threading;

string[]? codes = null;
object? syncLock = null;
int factoryCalls = 0;

for (int read = 0; read < 2; read++)
{
    try
    {
        var loaded = LazyInitializer.EnsureInitialized(ref codes, ref syncLock, LoadCodes);
        Console.WriteLine(string.Join(", ", loaded));
    }
    catch (IOException ex)
    {
        Console.WriteLine(ex.Message);
    }
}

string[] LoadCodes()
{
    if (++factoryCalls == 1)
    {
        throw new IOException("Product file unavailable");
    }

    return new[] { "P100", "P200" };
}
```

```text
Product file unavailable
P100, P200
```

第一次读取把异常交给当前调用方，第二次读取才触发重试。这个重载用 `null` 表示还没初始化，所以工厂要返回非空引用。实际业务可在 `LoadCodes` 里读文件，重试时机仍由调用方决定。

工厂里应避免再次读取同一个 `Lazy<T>` 实例的 `.Value`。`None` 和 `ExecutionAndPublication` 会对这种递归读取抛出 `InvalidOperationException`。`PublicationOnly` 没有这项检查，递归可能耗尽调用栈。若工厂等待另一个也在等该值的线程，默认模式下还可能形成死锁。[Microsoft Learn `LazyThreadSafetyMode`](https://learn.microsoft.com/en-us/dotnet/api/system.threading.lazythreadsafetymode?view=net-10.0)
