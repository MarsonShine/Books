# 理解 `Lazy<T>` 的线程安全模式

> 中文译文，译自 [Understanding Lazy<T> thread safety modes](https://andrewlock.net/understanding-lazy-thread-safety-modes/)
> 作者：Andrew Lock　|　发布于 2026 年 11 月 3 日　|　约 9 分钟阅读

这篇文章聊聊 `Lazy<T>` 这个老牌类型支持的几种线程安全模式。它存在很久了，但最近我看到一些人（这也可以理解）被 `LazyThreadSafetyMode` 和异常之间的相互作用绕晕了，所以写一篇来演示它们实际是怎么工作的。

## `Lazy<T>` 是干什么的

`Lazy<T>` 从 .NET Framework 4.0（以及 .NET Core 1.0）起就有了。它提供了一种描述对象"该怎么创建"的方式，而把真正的创建推迟到后面。换句话说，这个对象是**延迟初始化**的。最简单的一种形式大概长这样：

```csharp
// 传入一个「需要这个对象时才会被调用」的函数
Lazy<object> lazy = new(Create);

// 在你访问 Lazy<T> 的 Value 属性之前，
// Create 工厂方法不会被调用（对象也不会被创建）
var obj = lazy.Value;

// 工厂方法
object Create()
{
    // 真实场景里，这里一般做些昂贵或者有副作用的事情
    return new object();
}
```

> 它还有别的重载形式，并不是都用工厂方法，不过据我观察工厂模式用得最多，所以本文只看这一种。

凡是想推迟或控制目标对象 `T` 的创建，`Lazy<T>` 都派得上用场。多数情况下是因为创建 `T` 的代价很高，不需要时就不想先建出来。除此之外，`Lazy<T>` 还提供了一种手段，用来调节**多个线程**同时访问 `Value` 属性时的行为——行为由构造函数里的 `LazyThreadSafetyMode` 决定。

> 除了接受 `LazyThreadSafetyMode` 的重载，还有接受 `isThreadSafe` 布尔值的重载，那些本文不涉及。

## 选一个 `LazyThreadSafetyMode`

`Lazy<T>` 可以配三种线程安全模式，先简单说一下：

- `None`：`Lazy<T>` 对象不提供任何线程安全保障，从多个线程调用**不**安全。
- `PublicationOnly`：多个线程可以同时运行工厂方法，但"发布"最终 `Value` 的过程是线程安全的，所以只有一个线程能"赢"。
- `ExecutionAndPublication`：只有一个线程会运行工厂，并把它的值发布出去给其他所有线程看。

下面逐个展开。

### 只有一个线程时，用 `None`

`None` 这种最省事，因为它干脆绕开了整个线程和并发问题。用 `LazyThreadSafetyMode.None` 创建的 `Lazy<T>`，从多个线程调用是不安全的——只要你的应用里存在这种可能，`None` 就不适合你。真这么干，多半会抛 `InvalidOperationException`。

正因为有这个限制，`LazyThreadSafetyMode.None` 真正说得上有意义的场景，就是把某个函数的执行推迟到以后、并把结果缓存下来。而在这种场景下，直接用一句 `??=` **可能**在概念上更简单（取决于你的代码长什么样），或者用后文会提到的 `LazyInitializer`。

比如下面这两段代码大体是等价的：

```csharp
// Lazy 拿到了 Create 工厂方法
private readonly Lazy<object> _lazy = new(Create, LazyThreadSafetyMode.None);

// 要用这个 lazy，永远得通过 .Value，
// 值会在第一次被访问时创建
public void SomeMethod()
{
    var myValue = _lazy.Value;
    // .. 拿 myValue 做点什么
}
```

```csharp
// 字段可空、不是 readonly、也没有初始化
private object? _value;

// 确保值在第一次被访问时完成初始化
// 用属性可以保证值在第一次使用时一定已经初始化好了
private object Value => _value ??= Create();

public void SomeMethod()
{
    var myValue = Value;
    // .. 拿 myValue 做点什么
}
```

既然前面已经说过这段代码是单线程的，那么配 `None` 的 `Lazy<T>` 相比一个简单的可空字段，也没多出多少价值——不过它确实更好地表达了意图。

### 在 `PublicationOnly` 下抢跑

接下来看真正为并发访问设计的那两种模式。用 `LazyThreadSafetyMode.PublicationOnly` 创建 `Lazy<T>` 之后，如果有多个线程同时访问 `Value` 属性：

- 多个线程各自独立地开始运行工厂方法。
- 哪个线程先跑完就"赢"，它的返回值被"发布"到 `Value` 属性。
- 其他线程跑完工厂方法后，它们产出的值被丢弃，所有线程拿到的都是先前发布的那个值。
- 在值发布**之后**才访问 `Value` 的线程，会立刻拿到已发布的值，不再执行工厂函数。

下图演示了这个过程。所有在值发布之前调用 `Value` 的线程，都会并发执行工厂方法：

![三个线程同时运行值工厂](images/lazy-publication-only-01-concurrent.svg)

哪个线程先跑完，就由它来设置 `Lazy<T>.Value`：

![最先完成的结果被发布](images/lazy-publication-only-02-first-published.svg)

等其余线程跑完，它们的值被忽略，大家最终都拿到同一个已发布的值：

![其余结果被丢弃](images/lazy-publication-only-03-discarded.svg)

所以说，尽管工厂方法可能跑了不止一次、产出了不止一个对象，所有线程看到的却是同一个值。

### `ExecutionAndPublication`：只初始化一次

另一种线程安全模式是 `ExecutionAndPublication`。用 `LazyThreadSafetyMode.ExecutionAndPublication` 创建 `Lazy<T>` 之后，多个线程访问 `Value` 时：

- 只有第一个访问 `Value` 的线程会执行工厂方法。
- 其他所有线程都阻塞，等第一个线程跑完。
- 第一个线程跑完后把值发布出去，再把值返回给其他线程。

下图演示了这个过程。只有**第一个**在值发布前调用 `Value` 的线程会运行工厂方法，其余线程全部阻塞等待：

![线程 A 只运行一次工厂并发布值，线程 B 和 C 在等待](images/lazy-execution-publication-01-single-run.svg)

这个线程跑完后，值被传给所有正在等待的线程：

![线程 A 完成工厂并发布值，B 和 C 随后拿到该值](images/lazy-execution-publication-02-published.svg)

工厂只跑一次，只发布一个值。

以我的经验，大多数情况下你想要的就是 `ExecutionAndPublication` 这种"只跑一次"的行为，但也并非**总是**如此。

### `PublicationOnly` 和 `ExecutionAndPublication` 怎么选

`ExecutionAndPublication` 最大的优势是工厂只执行一次。如果你用 `Lazy<T>` 是为了避免重复做昂贵的初始化，或者用它来给某些资源加一道门禁，那么 `ExecutionAndPublication` 办得到，`PublicationOnly` 办不到。它还能避免你先创建出多个返回对象、再丢掉其中一部分，所以如果创建出来的对象比较大，`ExecutionAndPublication` 能省掉这些额外分配。

不过**有些**场景下 `PublicationOnly` 反而更快，因为它不需要 `ExecutionAndPublication` 那套额外的同步机制。如果运行工厂方法（以及创建返回对象）本身很便宜，那么让 `PublicationOnly` 把工厂跑好几份，有时比加锁串行化更划算。比如同时满足这几点：

- 初始化期间并发访问非常密集；
- 工厂执行很快；
- 工厂重复执行是安全的；
- 重复分配的代价很低；
- 锁竞争明显。

这时 `PublicationOnly` 可能是比 `ExecutionAndPublication` 更好的选择。

除此之外，两者还有一个关键差别：怎么处理异常。

## 理解 `LazyThreadSafetyMode` 与异常

工厂方法抛异常时，`Lazy<T>` 有两种可能的行为：

- **缓存**：工厂抛出的异常会像"成功"结果一样被缓存，之后每次访问 `Value` 都会再抛一次这个异常。
- **不缓存**：异常抛给调用者，但后续或并发的调用**不会**自动拿到同一个异常。

缓存与否完全取决于 `LazyThreadSafetyMode`：

| 模式 | 是否缓存异常 |
| --- | :---: |
| `None` | 是 |
| `PublicationOnly` | 否 |
| `ExecutionAndPublication` | 是 |

可以看到，`PublicationOnly` 是**唯一**不缓存异常的场景。下面几种情形能更清楚地说明这一点。

### `ExecutionAndPublication` 会缓存异常

前面已经说过，`ExecutionAndPublication` 只在单个线程上运行工厂方法。如果这个工厂抛了异常，异常会被缓存：

![线程 A 运行工厂并抛出异常，异常被缓存，线程 B、C 仍在等待](images/lazy-exceptions-execution-publication-01-cached.svg)

所有并发线程，**以及**之后任何调用 `Value` 的线程，收到的都是这个缓存下来的异常：

![线程 A、B、C 都从缓存中拿到同一个异常](images/lazy-exceptions-execution-publication-02-from-cache.svg)

每个调用者拿到的都是同一个 `Exception` 实例。走到这一步，这个 `Lazy<T>` 基本上算是"废"了，它再也不会返回一个真正可用的值。`None` 模式的行为也是一样的（只是它不支持并发访问）。

### `PublicationOnly` 不缓存异常

对 `PublicationOnly` 来说，值还没发布到 `Value` 时，工厂方法会在多个线程上运行。如果某个线程（比如线程 A）的工厂方法抛了异常，那么只有**这个**线程会看到异常；异常不会传播到其他线程，也**不会**被缓存：

![线程 A 抛出异常，线程 B、C 仍在创建值](images/lazy-exceptions-publication-only-01-concurrent.svg)

凡是工厂方法抛异常的线程，异常都会向上抛给自己的调用者；第一个**成功**执行完工厂的线程则发布它的值：

![线程 B 的结果成为发布值，A、C 的异常被忽略](images/lazy-exceptions-publication-only-02-first-success.svg)

那些还在运行、并且在值发布之后才结束的线程，其结果会被丢弃，替换成已发布的值。但如果这些正在运行的线程抛了异常，异常**仍然**会照常抛出——即使成功的结果已经发布，异常也不会被吞掉：

![仍在抛出的异常照常抛出，被丢弃的结果不再使用](images/lazy-exceptions-publication-only-03-discarded.svg)

一旦某个值成功发布，之后所有调用 `Value` 的线程都会拿到这个值；它们不会再执行工厂方法，因此也不会抛异常。

## .NET 12 里可能会有的变化

异常是否缓存，本来和线程安全行为是两件相互独立的事，现在却绑在一起——这算是这个 API 的一个瑕疵。

.NET runtime 上有个挂了 8 年的提案，希望新增一种**新**模式，让 `ExecutionAndPublication` 不缓存异常。后来提案改成更简单的 `bool cacheExceptions` 开关，这样各种行为组合都能覆盖到。

好消息是，这个提案最近通过了 🎉。目前还没实现，但希望到 .NET 12，你能把这两件事拆开，比如用 `ExecutionAndPublication` 而**不**缓存异常。

## 另一条路：`LazyInitializer`

本文主要讲 `Lazy<T>`，不过还有另一种做法，能达到和 `ExecutionAndPublication` **类似**的效果，而且完全不用分配 `Lazy<T>` 对象，那就是 `LazyInitializer.EnsureInitialized<T>()`。

`LazyInitializer` 有好几种用法，下面这个例子展示了怎么按需要拿到类似 `PublicationOnly` 或 `ExecutionAndPublication` 的行为，而**不用**专门建一个 `Lazy<T>` 对象。

类似 `PublicationOnly` 的写法是这样：

```csharp
// 等待被延迟初始化的字段
private object? _value;

// LazyInitializer 会确保这个 ref 字段已经初始化（如果还没有的话），
// 然后把值返回。这个重载的行为类似 PublicationOnly：
// 各线程抢着创建值并发布。
var value = LazyInitializer.EnsureInitialized(ref _value, Create);
```

而类似 `ExecutionAndPublication` 的版本，要多一个字段充当锁：

```csharp
// 等待被延迟初始化的字段
private object? _value;
// 用作锁的对象
private object? _lock;

// LazyInitializer 会确保这个 ref 字段已经初始化（如果还没有的话），
// 期间会用到 _lock（必要时先初始化它）来保证工厂只运行一次，
// 最后返回该值。这个重载的行为类似 ExecutionAndPublication：
// Create 工厂最多只会执行一次。
var value = LazyInitializer.EnsureInitialized(ref _value, ref _lock, Create);
```

> 译者注：原文这里声明的字段名是 `_lock`，调用处写的是 `_synclock`，按上下文应是同一个字段，译文已统一为 `_lock`。

和 `Lazy<T>` 的对应版本相比，一个很大的区别是：这两种写法都不捕获、也不缓存异常。

到底该用 `Lazy<T>` 还是 `LazyInitializer`，取决于你想达成什么。如果你需要把延迟初始化的值传来传去，`Lazy<T>` 是显而易见的选择。反过来说，用 `LazyInitializer` 可以省掉一次额外的对象分配；如果你只是要初始化一个字段，它可能还更简单。

## 小结

本文介绍了 `Lazy<T>` 的几种线程安全模式。`None` 不是线程安全的，多线程场景下不能用。`PublicationOnly` 下多个线程"抢着"创建值，但最终大家看到的都是胜出那个线程的结果。`ExecutionAndPublication` 下只有一个线程运行工厂方法，随后所有线程看到这个值。`None` 和 `ExecutionAndPublication` 会缓存异常，后续访问时再次抛出；`PublicationOnly` 不缓存异常。
