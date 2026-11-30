# 用 `[InterpolatedStringHandler]` 实现固定区域性的字符串插值

> 中文译文，译自 [Invariant culture string interpolation with [InterpolatedStringHandler]](https://andrewlock.net/invariant-culture-string-interpolation-with-interpolatedstringhandler/)
> 作者：Andrew Lock　|　发布于 2026 年 11 月 24 日　|　约 12 分钟阅读

这篇文章讲怎么用自定义的 `[InterpolatedStringHandler]`，让字符串插值（比如 `$"My value is {value}"`）按固定区域性（invariant culture）来格式化。很多场景下这一点很关键，比如日志和其他遥测，或者在几种格式之间来回转换（round trip）的时候。

## 插值字符串与区域性格式化

字符串插值早在 C# 6 就有了，那会儿 .NET Core 1.0 才刚发布不久。最朴素地说，它就是在老掉牙的 `string.Format()` 外面包了一层语法糖。所以，与其写成这样：

```csharp
var someInt = 123;
var someDouble = -1.23d;

string formatted = string.Format("the int is: {0}, the double is: {1}", someInt, someDouble);
```

不如写成这样：

```csharp
string formatted = $"the int is: {someInt}, the double is: {someDouble}";
```

不光更清爽、更好读，还顺带消掉了一类 bug——"占位符"和"值"对不上号那种。随着 .NET 一路演进（对 .NET Core 来说这也不算意外），字符串插值的性能提升非常明显，功能也越加越多。

有一点要注意：默认情况下，字符串插值总是使用**当前**区域性，也就是说 `formatted` 里的最终文本是带区域性色彩的，取决于应用跑在什么地方。

比如把 `en-US`（英语-美国）和 `de-DE`（德语-德国）下的结果摆在一起对比，double 的格式差别就很明显：

```csharp
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
Console.WriteLine($"the double is: {someDouble}"); // the double is: -1.23

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
Console.WriteLine($"the double is: {someDouble}"); // the double is: -1,23
```

区域性一变，double 的格式就跟着变……

可如果你**不想要**这种行为，而是想用 `CultureInfo.InvariantCulture` 得到**一致**的格式呢？`$"..."` 这个语法并没有地方可以"传入"区域性，那是不是只能退回去用 `string.Format`？又或者你**永远**都想用固定区域性，那都有哪些选择？

## 固定区域模式（Globalization Invariant Mode）

先回答最后那个问题——如果你**永远**想用固定区域性。假设你写的是**应用**，而且用的是 .NET Core，那可以开启 [Globalization Invariant Mode](https://learn.microsoft.com/en-us/dotnet/core/runtime-config/globalization#invariant-mode)。开启的路子有好几条：设环境变量 `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1`；改 *runtimeconfig.json*；或者设置 MSBuild 属性：

```xml
<PropertyGroup>
  <InvariantGlobalization>true</InvariantGlobalization>
</PropertyGroup>
```

这个开关挺重的，因为它把**所有**东西都切到固定区域性规则，是不是你想要的就不一定了。而且它作用在**应用**这一层，所以你写的是类库的话，压根靠不上它。最后一点，它对 .NET Framework 不生效，能不能用还得看你的运行环境。

把这条路排除掉之后，我们看看更精准的做法。

## 现代 .NET 里的 `string.Create()`

先从现代 .NET 说起。达成目标有个[简单的办法](https://github.com/dotnet/runtime/issues/73639)，就是用 .NET 6 引入的 `string.Create()`：

```csharp
// 把想要的区域性作为第一个参数传进去
string formatted = string.Create(CultureInfo.InvariantCulture, $"the double is: {someDouble}");
```

不熟悉它的人，乍一看会以为这儿有**两个** string：一个是插值字符串，一个是 `string.Create()` 的返回值。其实不是这么回事。[方法签名](https://learn.microsoft.com/en-us/dotnet/api/system.string.create?view=net-10.0#system-string-create%28system-iformatprovider-system-runtime-compilerservices-defaultinterpolatedstringhandler@%29)能看出点端倪：

```csharp
public static string Create(
    IFormatProvider? provider,
    ref DefaultInterpolatedStringHandler handler);
```

有意思的是那个 `DefaultInterpolatedStringHandler`，文章结尾之前我们会回过头来讲它。

如果你只跟现代 .NET 打交道，`string.Create()` 完全够用。但要是你像我一样，写的类库还要在老框架（`netstandard2.0`、.NET Framework）里跑，那就得换个法子。

## 老框架用 `FormattableString.Invariant()`

`FormattableString` 是和 C# 的字符串插值一起登场的（.NET Framework 4.6、.NET Core 1.0）。它提供了一个静态方法 `FormattableString.Invariant()`，可以用固定区域性来格式化插值字符串：

```csharp
string formatted = FormattableString.Invariant($"the double is: {someDouble}"); // the double is: -1.23
```

插值字符串会被隐式转换成一个 `FormattableString` 实例（它是个抽象类），比如：

```csharp
// 隐式转换为 FormattableString
FormattableString formattable = $"the double is: {someDouble}";

// 用固定区域性把 FormattableString 格式化成 string
string formatted = FormattableString.Invariant(formattable);
```

在 .NET Framework 背后，编译器实际调用的是 `FormattableStringFactory.Create()`，它返回一个私有实现 `ConcreteFormattableString`：

```csharp
public static class FormattableStringFactory
{
    public static FormattableString Create(string format,params object[] arguments)
      =>  new ConcreteFormattableString(format, arguments);

    // FormattableString 的私有实现
    private sealed class ConcreteFormattableString : FormattableString
    {
        private readonly string _format;
        private readonly object[] _arguments;

        public ConcreteFormattableString(string format, object[] arguments)
        {
            _format = format;
            _arguments = arguments;
        }

        public override string Format => _format;
        public override object[] GetArguments() => _arguments;
        public override int ArgumentCount => _arguments.Length;
        public override object GetArgument(int index) => _arguments[index];
        public override string ToString(IFormatProvider formatProvider)
            => string.Format(formatProvider, _format, _arguments);
    }
}
```

上面这段代码最值得留意的是：插值字符串被拆成了一个 `string format` 和一个 `object[] arguments`，最后转成字符串时又变回一次普通的 `string.Format` 调用。这当然**能用**，但那个 `object[]` 分配很扎眼，是额外的开销来源；不光数组本身要分配，所有值类型（比如上面的 `int`、`double`）还得装箱，开销又多一层。

另外，在 .NET 6 和老框架之间，处理固定区域性的插值字符串居然要用两套完全不同的 API，这事儿也够烦的。理想情况是有一个简单的辅助方法，在多目标框架的类库里自动分派到最优实现，调用处不用再惦记这些。

下一节给出一个可行实现，既统一了跨框架的 API，也减少了分配。

## 用 `[InterpolatedStringHandler]` 给老 TFM 一个方案

下面这个方案的关键是 `[InterpolatedStringHandler]` 特性。它随 C# 10（和 .NET 6 一起）加入，[让你能控制 `$"..."` 插值字符串**怎么**被处理](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/performance/interpolated-string-handler)。前面看到的 `string.Create()` 在 .NET 6 里用的就是[其中一个实现 `DefaultInterpolatedStringHandler`](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.defaultinterpolatedstringhandler?view=net-10.0)，它把内容直接格式化进正在创建的 `string` 内部的 `Span<T>`，效率很高。不过，你也可以写自己的处理器。

所谓插值字符串处理器，就是一个以某种方式处理插值字符串表达式的类型。它**不一定**非要把值直接创建或格式化成一个 `string`——尽管这显然是最常见的用法。

### 写一个固定区域性格式化的辅助方法

处理器怎么实现，待会儿再说，先看怎么用。针对固定区域性这个场景，我们做一个简单的辅助类，所有框架上都能调：

```csharp
var formatted = StringUtil.Invariant($"the double is {someDouble}");
```

同一个方法可以在所有目标框架上调（本例中是 .NET Framework、.NET Standard、.NET 6+ 等等），用法和 `FormattableString.Invariant()` 类似，但**没有**它那些额外分配。

这个辅助类的实现非常简单——因为主要工作都在自定义的插值字符串处理器里。它只干一件事：接收 `InvariantInterpolatedStringHandler` 实例，调它的 `ToStringAndClear()`：

```csharp
public static class StringUtil
{
    public static string Invariant(ref InvariantInterpolatedStringHandler handler)
        => handler.ToStringAndClear();
}
```

创建 `InvariantInterpolatedStringHandler` 实例、按需调用它身上的各个方法、再以引用方式把它传给 `StringUtil.Invariant`——这些全都由编译器负责。

显然 `InvariantInterpolatedStringHandler` 才是重头戏，所以下面先看一个自定义处理器的实现。

### 实现自定义插值字符串处理器

自定义的插值字符串处理器**至少**得具备这些：

- 类型上标了 `[InterpolatedStringHandler]` 特性；
- 一个接受两个 `int` 参数（`literalLength` 和 `formattedCount`）的构造函数；
- 处理字符串字面量的公开方法：`public void AppendLiteral(string s)`；
- 处理任意值的公开方法：`public void AppendFormatted<T>(T t)`。

比这套最小集合**多**一些方法是合法的（也很常见），运行时会优先用它们；但**至少**得有这一套。另外，实现通常写成 `ref struct`，避免任何额外分配。

满足这些要求的最小处理器大概长这样：

```csharp
[InterpolatedStringHandler]
public ref struct StringBuilderInterpolatedStringHandler
{
    StringBuilder builder;

    public StringBuilderInterpolatedStringHandler(int literalLength, int formattedCount)
    {
        builder = new StringBuilder(literalLength);
    }

    public void AppendLiteral(string s) => builder.Append(s);

    public void AppendFormatted<T>(T t) => builder.Append(t?.ToString());

    public override string ToString() => builder.ToString();
}
```

条件全都满足了，内部用一个 `StringBuilder` 把最终字符串拼出来。我不是建议你在任何地方都这么写，它只是说明"最少需要写多少"。

下一节终于要正式动手写处理器了，从 .NET 6+ 的实现开始。

### .NET 6+：委托给 `DefaultInterpolatedStringHandler`

做 `StringUtil.Invariant()` 有**一半**原因是想在多个框架上提供一致的 API，**另一半**原因是想要更高效的固定区域性格式化方式。.NET 6+ 本身**已经有**很高效的格式化实现，所以下面这个 .NET 6+ 版本的 `InvariantInterpolatedStringHandler` 干脆把它整个用起来，我们只需要保证自己的 API 能用上它。

下面的实现基本上把所有事情都委托给 .NET 6 自带的 `DefaultInterpolatedStringHandler`（高度优化过）。既然 `string.Create()` 用的就是它，那我们只要把内部处理器的区域性设成 `CultureInfo.InvariantCulture`，然后把运行时对**我们**这个处理器的调用全部转交给它。

```csharp
// 这是 .NET 6+ 的实现
#if NET6_0_OR_GREATER

using System.Globalization;
using System.Runtime.CompilerServices;

namespace System;

[InterpolatedStringHandler]
internal ref struct InvariantInterpolatedStringHandler
{
    // 所有调用都委托给它
    private DefaultInterpolatedStringHandler _handler;

    // 镜像 DefaultInterpolatedStringHandler 上的构造函数
    public InvariantInterpolatedStringHandler(int literalLength, int formattedCount)
    {
        // 显式传入 CultureInfo.InvariantCulture，强制使用固定区域性格式化
        _handler = new DefaultInterpolatedStringHandler(literalLength, formattedCount, CultureInfo.InvariantCulture);
    }

    public InvariantInterpolatedStringHandler(int literalLength, int formattedCount, Span<char> initialBuffer)
    {
        // 显式传入 CultureInfo.InvariantCulture，强制使用固定区域性格式化
        _handler = new DefaultInterpolatedStringHandler(literalLength, formattedCount, CultureInfo.InvariantCulture, initialBuffer);
    }

    // 镜像并转交 DefaultInterpolatedStringHandler 上的方法

    public void AppendLiteral(string value) => _handler.AppendLiteral(value);

    public void AppendFormatted(scoped ReadOnlySpan<char> value) => _handler.AppendFormatted(value);
    public void AppendFormatted(string? value) => _handler.AppendFormatted(value);
    public void AppendFormatted(object? value, int alignment = 0, string? format = default)
      => _handler.AppendFormatted(value, alignment, format);
    public void AppendFormatted(scoped ReadOnlySpan<char> value, int alignment = 0, string? format = default)
      => _handler.AppendFormatted(value, alignment, format);
    public void AppendFormatted(string? value, int alignment = 0, string? format = default)
      => _handler.AppendFormatted(value, alignment, format);
    public void AppendFormatted<T>(T value, int alignment, string? format)
      => _handler.AppendFormatted(value, alignment, format);
    public void AppendFormatted<T>(T value, string? format) => _handler.AppendFormatted(value, format);
    public void AppendFormatted<T>(T value) => _handler.AppendFormatted(value);
    public void AppendFormatted<T>(T value, int alignment) => _handler.AppendFormatted(value, alignment);

    public void Clear() => _handler.Clear();

    public override string ToString() => _handler.ToString();
    public string ToStringAndClear() => _handler.ToStringAndClear();
}
#endif
```

要把这一堆方法一个个镜像过来，看着确实有点乱，事实也确实如此——但很遗憾，我只找到这一个办法。**理想**情况下，能直接用 `DefaultInterpolatedStringHandler` 并指定自己想要的区域性就好了，可惜我找不到这样的路子，所以才有了上面这段代码。

好消息是，用自定义处理器的 `StringUtil.Invariant()` 在分配上和 `string.Create()`、`DefaultInterpolatedStringHandler` 基本一致（而且比替代方案明显更好）：

| 方法 | 平均值 | 误差 | 标准差 | 分配 |
| --- | ---: | ---: | ---: | ---: |
| `StringCreate_InvariantCulture` | 191.9 ns | 3.80 ns | 9.88 ns | 176 B |
| `StringUtil_Invariant` | 177.4 ns | 3.07 ns | 2.72 ns | 176 B |
| `FormattableString_InvariantCulture` | 196.3 ns | 3.44 ns | 3.53 ns | 264 B |
| `StringFormat_InvariantCulture` | 190.2 ns | 3.59 ns | 3.36 ns | 224 B |

对我来说，重要的是这些乱七八糟的东西对 API 的**使用者**是隐藏的，最终效果是下面两种写法在 .NET 6+ 上输出完全一样：

```csharp
// .NET 6+ 里可用的"原始" string.Create 写法
string formatted = string.Create(CultureInfo.InvariantCulture, $"the double is: {someDouble}");

// 走我们自己 InvariantInterpolatedStringHandler 的统一 API
var formatted = StringUtil.Invariant($"the double is {someDouble}")
```

.NET 6+ 解决了，接下来得给其他框架（比如 .NET Framework）补上实现。

### 在 .NET Framework 上实现 `InvariantInterpolatedStringHandler`

.NET Framework 版本的自定义处理器，用 `StringBuilder` 当核心构建类型，[再加一个简单的线程本地缓存](https://github.com/DataDog/dd-trace-dotnet/blob/master/tracer/src/Datadog.Trace/Util/StringBuilderCache.cs)复用 `StringBuilder` 实例，这样 `StringBuilder` 的分配就被摊薄到零了。

下面这个实现比较简单，只多加了几个 `AppendFormatted` 重载。它肯定不完美，而且到处都得调 `ToString()`，写惯现代 .NET 的人看了会觉得脏 😅 但结果还是划算的，你马上就看到了：

```csharp
#if !NET6_0_OR_GREATER
[InterpolatedStringHandler]
public ref struct InvariantInterpolatedStringHandler
{
    private readonly StringBuilder _builder;

    public InvariantInterpolatedStringHandler(int literalLength, int formattedCount)
    {
        // 粗略假设每个占位符的长度约等于一个格式化后的 int，
        // 以此预估 StringBuilder 的初始容量
        _builder = StringBuilderCache.Acquire(literalLength + (formattedCount * 11));
    }

    public void AppendLiteral(string value) => _builder.Append(value);

    // 为最常见的几种占位符提供非泛型重载，免得在 .NET Framework 上装箱
    public void AppendFormatted(int value) => _builder.Append(value.ToString(CultureInfo.InvariantCulture));

    public void AppendFormatted(long value) => _builder.Append(value.ToString(CultureInfo.InvariantCulture));

    public void AppendFormatted(double value) => _builder.Append(value.ToString(CultureInfo.InvariantCulture));

    public void AppendFormatted<T>(T value) => AppendFormatted(value, format: null);

    public void AppendFormatted<T>(T value, string? format)
    {
        if (value is IFormattable formattable)
        {
            _builder.Append(formattable.ToString(format, CultureInfo.InvariantCulture));
        }
        else if (value is not null)
        {
            _builder.Append(value.ToString());
        }
    }

    public void AppendFormatted(string? value) => _builder.Append(value);

    public string ToStringAndClear() => StringBuilderCache.GetStringAndRelease(_builder);
}
#endif
```

这里面不理想的地方不少，也可以再接一堆重载。不过写个简单的基准跑一下，能看出它还是比替代方案更划算：

```csharp
[MemoryDiagnoser]
public class StringInterpolationBenchmark
{
    [Benchmark]
    public string StringUtil_Invariant()
        => StringUtil.Invariant($"MinValue is {double.MinValue}. MaxValue is {double.MaxValue}.");

    // 用的是当前区域性而不是固定区域性，这里只作对比
    [Benchmark]
    public string StringInterpolation_CurrentCulture()
        => $"MinValue is {double.MinValue}. MaxValue is {double.MaxValue}.";

    [Benchmark]
    public string StringFormat_InvariantCulture()
        => string.Format(CultureInfo.InvariantCulture,
            "MinValue is {0}. MaxValue is {1}.",
            double.MinValue,
            double.MaxValue);

    [Benchmark]
    public string FormattableString_Invariant()
    {
        FormattableString formattable = $"MinValue is {double.MinValue}. MaxValue is {double.MaxValue}.";
        return FormattableString.Invariant(formattable);
    }
}
```

看结果就知道，在 .NET Framework 上，我们的自定义处理器比现有替代方案既**更快**，分配也**更少**：

| 方法 | 平均值 | 误差 | 标准差 | 分配 |
| --- | ---: | ---: | ---: | ---: |
| `StringUtil_Invariant` | 4.464 us | 0.0813 us | 0.0721 us | 313 B |
| `StringInterpolation_CurrentCulture` | 4.601 us | 0.0745 us | 0.0697 us | 361 B |
| `StringFormat_InvariantCulture` | 4.590 us | 0.0491 us | 0.0435 us | 361 B |
| `FormattableString_InvariantCulture` | 4.665 us | 0.0903 us | 0.1174 us | 433 B |

再提醒一下：我们最初跑来研究插值字符串处理器的**主要**原因，就是想比 `FormattableString.Invariant` 少分配一点，上面的基准至少在这个简单例子里证明了，一个简单的辅助方法就达成了目标。

不过这也不是**唯一**的原因。把两个 `InvariantInterpolatedStringHandler` 实现凑到一起，我们就能在所有需要支持的目标框架上提供一致的 API，同时保住 .NET 6+ `string.Create()` 的高性能。双赢。

## 小结

本文聊的是这么一件事：`$"double: {someDouble}"` 这类插值字符串默认总是用当前区域性格式化，而有时候你就是想用 `CultureInfo.InvariantCulture` 拿到一致的格式。我介绍了几种内置方案：面向应用的固定区域模式、.NET 6+ 的 `string.Create()`，以及老框架上的 `FormattableString.Invariant`。

最后给出一个兼得各方好处的做法：.NET 6+ 上享有 `string.Create()` 的性能，同时比 `FormattableString` 分配更少。具体做法是写一个小小的辅助方法，再用 `[InterpolatedStringHandler]` 实现自定义的插值字符串处理器。在 .NET 6+ 上它只是转交给标准的 `DefaultInterpolatedStringHandler`；在 .NET Framework 上，我们用 `StringBuilder` 加一个简单的对象缓存，把分配和执行时间都压下来。
