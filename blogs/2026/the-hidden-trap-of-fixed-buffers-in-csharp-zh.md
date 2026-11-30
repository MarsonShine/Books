# C# 固定缓冲区的隐藏陷阱

> 中文译文，译自 [The hidden trap of fixed buffers in C#](https://minidump.net/the-hidden-trap-of-fixed-buffers-in-csharp/)
> 作者：Kevin Gosse　|　发布于 2026 年 9 月 29 日　|　约 6 分钟阅读

## 一个平平无奇的性能优化日……

优化 ReSharper 的授权（licensing）代码时，我碰到了一个挺有意思的问题。先说背景：这段代码写成的年头，比 .NET Framework 加入 `BigInteger` 还早，用的是一份很老的开源实现，最早出自 Chew Keong Tan 之手。原始版本如今已经找不到了，不过[零零散散还有几个 fork](https://github.com/bazzilic/BigInteger/blob/master/BigInteger/BigInteger.cs)。

能用是能用，可它当初压根没考虑过性能，在 ReSharper 里惹出了不少麻烦。它的结构大致是这样：

```csharp
public class BigInteger
{
    private const int maxLength = 70;
    private uint[] data;
    private int dataLength;

    public BigInteger()
    {
        data = new uint[maxLength];
        dataLength = 1;
    }

    // ...
}
```

毛病出在哪？它是个 class，分配在堆上，内部还裹着一个长度为 70 的 `uint[]` 数组，块头不小。每一次数学运算（加法、乘法、取模，随便什么）都会新建一个 `BigInteger` 实例，新实例又顺带分配一个新数组。ReSharper 的授权代码用到了密码学，这类运算多得离谱，分配量很快就堆了起来，最后在性能分析（profiling）结果里都看得见。

于是我干脆把它改写成 struct，把数组内嵌进去：

```csharp
public unsafe struct BigInteger
{
    private const int maxLength = 70;
    private fixed uint data[maxLength];
    private int dataLength;

    public BigInteger()
    {
        dataLength = 1;
    }

    // ...
}
```

如果你没接触过 fixed 数组：这个特性会把数组内联存放，直接塞在 struct 里面。

![堆上的数组与内联的固定缓冲区](images/fixed-buffer-heap-vs-inline.svg)

在现代 C# 里，应该改用 `InlineArray` 特性，它更安全，也更优雅：

```csharp
public struct BigInteger
{
    private const int maxLength = 70;
    private Data data;
    private int dataLength;

    public BigInteger()
    {
        dataLength = 1;
    }

    // ...

    [InlineArray(maxLength)]
    private struct Data
    {
        private uint _element;
    }
}
```

可惜 ReSharper 跑在 Visual Studio 里面，只能守着 .NET Framework，于是 fixed 数组还得继续用下去。

> 补充阅读 [C# 用 `InlineArray` 替代 `fixed` 缓冲区](../../CSharpGuide/docs/inline-array.md)，包含单字段布局、构造时清零和用 `Span<uint>` 操作缓冲区的完整示例。

改写的活儿看着不难，可真一测，整个功能全废了。调试特别费劲，原因很简单：这段密码学代码每一步该算出什么中间结果，我压根不知道（到现在也不知道），也就判断不出结果是从哪一步开始跑偏。反复折腾下来，我最终还是把范围缩小到了 fixed 数组一个出人意料的行为上。

先不揭晓答案，花一分钟看看下面这段代码（如果你已经不读代码了，那就让 agent 替你看）：

```csharp
for (int i = 0; i < 5; i++)
{
    var a = new StructWithFixedBuffer();
    Console.Write($"{a.buffer[0]} ");
    a.buffer[0]++;
}

unsafe struct StructWithFixedBuffer
{
    public fixed long buffer[1];
}
```

仔细看就会发现，自增是在那个用完就扔的 struct 实例上做的，自然不生效。输出是：

```text
0 0 0 0 0
```

现在对代码做一丁点改动：

```csharp
for (int i = 0; i < 5; i++)
{
    var a = new StructWithFixedBuffer();
    Console.Write($"{a.buffer[0]} ");
    a.buffer[0]++;
}

unsafe struct StructWithFixedBuffer
{
    public fixed long buffer[1];

    public StructWithFixedBuffer()
    {
        // Nothing to see here
    }
}
```

你可能没留意，我给这个 struct 加了一个空构造函数。两版代码之间就这一处不同。再跑一遍，输出变成：

```text
0 1 2 3 4
```

事情是这样的：新建实例时，缓冲区不再清零，每一轮循环看到的都是上一轮留下的值。你此刻的困惑，和我当时一模一样。给 struct 加个构造函数（空的也算），凭什么能决定 fixed 缓冲区要不要清零？我把这事发到了 Twitter 上，连 Egor Bogatov（微软的 JIT 工程师之一）也给不出解释。

![Egor Bogatov 的推文：这看起来更像是个 bug](images/egor-tweet-fixed-buffer-bug.png)

那底层到底发生了什么？接下来就是翻 C# 规范的部分了。

## 翻 C# 规范的部分（没错，就是那种部分）

一年前第一次遇到这个问题时，世界还不太一样。我打开 C# 规范，搜了几个相关关键词，没找到任何能解释这个行为的东西，于是判定这是个 bug。一年过去，agent 已经接管世界，我让 Claude 去读 JIT 代码、把这个 bug 讲清楚，它给出的结论是：这是*设计使然*，还顺手把证据摊了出来。

原来，C# 里有几个特性让这个问题更难理解（也更危险）。所以，先退回 C# 7.3，在 csproj 里加上这几行：

```xml
<PropertyGroup>
    <LangVersion>7.3</LangVersion>
</PropertyGroup>
```

代码就编不过了：

```text
error CS8370: Feature 'parameterless struct constructors' is not available in C# 7.3. Please use language version 10.0 or greater.
```

加个构造函数参数就能编过，顺带再加一个字段把值存下来：

```csharp
for (int i = 0; i < 5; i++)
{
    var a = new StructWithFixedBuffer(42);
    Console.Write($"{a.buffer[0]} ");
    a.buffer[0]++;
}

unsafe struct StructWithFixedBuffer
{
    public fixed long buffer[1];
    public int value;

    public StructWithFixedBuffer(int val)
    {
        value = val;
    }
}
```

跑起来，输出仍然是 `0 1 2 3 4`。不过请注意：如果把构造函数里对字段的赋值去掉……

```csharp
unsafe struct StructWithFixedBuffer
{
    public fixed long buffer[1];
    public int value;

    public StructWithFixedBuffer(int val)
    {
        // Nothing
    }
}
```

……编译就会报错：

```text
error CS0171: Field 'Program.StructWithFixedBuffer.value' must be fully assigned before control is returned to the caller. Consider updating to language version '11.0' to auto-default the field.
```

没错，给 struct 写构造函数时，每个字段都必须赋上值。那为什么缓冲区可以例外？这要归结到 C# 规范里一个小怪癖，具体是[第 §23.8.4 节“明确赋值检查”（Definite assignment checking）](https://github.com/dotnet/csharpstandard/blob/standard-v7/standard/unsafe-code.md#2384-definite-assignment-checking)：

> 固定大小缓冲区不参与明确赋值检查（§9.4）；在对 struct 类型变量做明确赋值检查时，固定大小缓冲区成员会被忽略。当某个固定大小缓冲区成员最外层的所属 struct 变量是静态变量、类实例的实例变量，或者数组元素时，该缓冲区的元素会自动初始化为默认值（§9.3）。在其他所有情况下，固定大小缓冲区的初始内容是未定义的。

“明确赋值检查”就是那个确保 struct 每个字段在初始化时都被赋上值的机制。这段话翻成大白话：编译器不会强制你给 fixed 缓冲区赋值。如果 struct 住在堆上（静态字段、类字段、数组元素），缓冲区会被清零；如果它是个局部变量，那就只能自求多福。

这在旧版 C# 里已经够危险了（重磅消息：unsafe 代码本来就危险），自动默认值 struct（auto-default structs）又让它雪上加霜。从 C# 11 开始，你不必再把 struct 的所有字段手动清零，编译器会替你搞定——*fixed 缓冲区除外*。所以下面这段代码是合法的：

```csharp
unsafe struct StructWithFixedBuffer
{
    public fixed long buffer[1];
    public int value1;
    public int value2;

    public StructWithFixedBuffer(int val)
    {
        value1 = val;
    }
}
```

编译器会替你清零没赋值的 `value2`，但 `buffer` 它碰都不碰。

那不带构造函数的版本呢？

```csharp
unsafe struct StructWithFixedBuffer
{
    public fixed long buffer[1];
    public int value1;
    public int value2;
}
```

这种情况下，构造 struct 时编译器会发出一条 `initobj` 指令，差不多等同于写下：

```csharp
var a = default(StructWithFixedBuffer);
```

此时 JIT 会把 struct 的字段统统清零，*连 fixed 缓冲区一起*。真是够让人迷糊的。

## 怎么修

想明白问题之后，修法相当直接：~~请微软重写 C# 规范~~、~~请微软把 Visual Studio 迁到 .NET Core，好让 ReSharper 用上 InlineArray~~，然后在构造函数里手动把缓冲区清零。

```csharp
public unsafe struct BigInteger
{
    private const int maxLength = 70;
    private fixed uint data[maxLength];
    private int dataLength;

    public BigInteger()
    {
        dataLength = 1;
        fixed (uint* d = data)
            new Span<uint>(d, maxLength).Clear(); // Use Span to get vectorization for free
    }

    // ...
}
```

当然，如果你用得上 `InlineArray`，那就尽管用，省得给自己找麻烦。
