# C# 用 `InlineArray` 替代 `fixed` 缓冲区

如果你的结构体有 `private fixed uint data[70];`，项目也已经能用 C# 12 和 .NET 8 或更高版本，新的托管代码可以优先用 `InlineArray`。保留外层的缓冲区字段，把它的类型改成一个标有 `[InlineArray(70)]` 的私有结构体。这个私有类型只声明一个 `uint` 字段，使用时就可以用 `data[i]` 读写全部 70 个元素。[Microsoft Learn C# 结构体与内联数组](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/struct#inline-arrays)

## 照着改一个 70 元素的缓冲区

下面的代码可以直接放进 .NET 8 或更高版本的控制台项目。`WordBuffer` 里的 `_data` 代替原来的 `fixed uint` 字段。试着读写最后一个元素，可以看到这块缓冲区确实有 70 个位置。

```csharp
using System;
using System.Runtime.CompilerServices;

var buffer = new WordBuffer();
int last = WordBuffer.Capacity - 1;

Console.WriteLine(WordBuffer.BufferSizeInBytes);
Console.WriteLine(buffer[last]);
buffer[last] = 42;
Console.WriteLine(buffer[last]);
buffer.Clear();
Console.WriteLine(buffer[last]);

internal struct WordBuffer
{
    public const int Capacity = 70;
    private Data _data;

    public WordBuffer()
    {
        _data = default;
    }

    public static int BufferSizeInBytes => Unsafe.SizeOf<Data>();

    public uint this[int index]
    {
        readonly get => _data[index];
        set => _data[index] = value;
    }

    public void Clear()
    {
        Span<uint> words = _data;
        words.Clear();
    }

    [InlineArray(Capacity)]
    private struct Data
    {
        private uint _element0;
    }
}
```

```text
280
0
42
0
```

`Unsafe.SizeOf<Data>()` 在这里用来测量 `Data` 的托管大小。示例可以用项目默认的安全代码设置编译。读取 `buffer[69]` 会先看到默认值 `0`，写入后的值是 `42`，清理后又回到 `0`。

## 为什么只声明一个字段就够了

`_element0` 就是第 0 个元素占用的那四个字节。它的类型告诉编译器和运行时，每个元素都是 `uint`。`[InlineArray(70)]` 指定元素总数，运行时为 `Data` 保留 70 个连续的 `uint` 槽位。编译器据此支持索引和 `Span<uint>` 转换。[C# 语言规范 §16.6](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/structs#166-inline-arrays) · [`InlineArrayAttribute` 的运行时行为](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.inlinearrayattribute?view=net-8.0#remarks)

![70 个 uint 的三种布局。普通数组通过引用指向独立的堆对象，固定缓冲区和 InlineArray 都把 280 字节存入外层结构体，_element0 对应 InlineArray 的第 0 个元素。](asserts/fixed-buffer-vs-inline-array.svg)

当对象用普通 `uint[]` 字段保存缓冲区时，字段本身只存引用。给每个对象执行一次 `new uint[70]`，就会另外创建一个堆数组，里面有 280 字节的元素，以及对象头、长度和可能的对齐填充。从普通数组换成 `fixed` 或 `InlineArray`，省下的是这一次独立分配。[Microsoft Learn 固定大小缓冲区](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/unsafe-code#fixed-size-buffers) · [托管堆与对象分配](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/fundamentals#memory-allocation)

`fixed` 和 `InlineArray` 的 280 字节都随外层结构体存放。例如，结构体作为某个类的字段时，这些元素就在该类的堆对象里。原例中的 `dataLength` 仍应留在外层结构体里，记录目前用了几个元素。`InlineArray` 容量是 70，实际使用量由业务维护。

## 换成 `InlineArray` 有什么好处

| 关注点 | `fixed uint data[70]` | `[InlineArray(70)]` |
| --- | --- | --- |
| 存储 | 70 个元素直接存在字段里 | 同样内嵌 280 字节，无独立数组分配 |
| 索引 | 按指针访问，调用方负责检查下标 | 编译器能拒绝直接访问内联数组的越界常量。运行时索引越界会抛出 `IndexOutOfRangeException` |
| 批量操作 | 例如通过 `fixed` 取得指针，再构造 `Span<uint>` | 直接转成 `Span<uint>` 后调用 `Clear()`、`CopyTo()` 或切片 |
| 初始化 | 结构体构造函数里的固定缓冲区有专门的初始化规则 | 作为普通值类型字段初始化，`_data = default` 会把 70 个元素都置零 |

最容易看到的变化是 `Clear()`。`Span<uint> words = _data` 直接借用 `_data` 的存储，没有复制出一份数组。随后 `words.Clear()` 就地清零。只读位置也能转换为 `ReadOnlySpan<uint>`，例如拿来遍历或传给只读 API。这样可以省去托管代码里的取指针、固定对象和手动传长度，同时保留原先内嵌存储的布局。[Microsoft Learn 固定大小缓冲区](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/unsafe-code#fixed-size-buffers) · [内联数组索引与转换诊断](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/compiler-messages/inline-array-errors)

构造时的区别也很实在。固定缓冲区不参与结构体字段的明确赋值检查，所以原文中用户定义的构造函数可以把局部缓冲区留在未初始化状态。`InlineArray` 的 `_data` 是普通结构体字段，适用普通初始化规则。示例特意写出 `_data = default`，读构造函数就能确认整段缓冲区是零。如果外层还维护 `dataLength`，构造函数可以继续把它设为 `1`。此时 `default(外层类型)` 仍会绕过该构造函数，`dataLength` 会是 `0`。[延伸阅读《C# 固定缓冲区的隐藏陷阱》](../../blogs/2026/the-hidden-trap-of-fixed-buffers-in-csharp-zh.md) · [C# 结构体自动默认初始化](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-11.0/auto-default-structs)

## 哪些场景需要另外判断

- 这项替换适用于容量在编译期确定、主要在托管代码里读写的缓冲区。运行环境如果仍是 .NET Framework，可以保留 `fixed`，并在构造函数中显式初始化。
- `Data` 是值类型。按值复制外层结构体时，缓冲区的 280 字节也属于要复制的内容。换成 `InlineArray` 后，主要收益是更安全的访问和更简单的代码。热路径同时要留意大结构体的复制成本。
- 如果字段属于原生接口约定，迁移前要核对原生布局、封送方式和指针生命周期。需要向原生方法传 `uint*` 时，仍要按该接口的要求处理对象固定。[Microsoft Learn 原生互操作中的结构体封送](https://learn.microsoft.com/en-us/dotnet/standard/native-interop/customize-struct-marshalling#fixed-size-buffers-and-inline-arrays)
