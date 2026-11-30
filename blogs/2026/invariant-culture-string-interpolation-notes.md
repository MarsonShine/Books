# C# 字符串插值中的 `InvariantCulture` 与自定义处理器

本站阅读笔记。原文作者 Andrew Lock，发表于 2026 年 11 月 24 日。[Invariant culture string interpolation with `[InterpolatedStringHandler]`](https://andrewlock.net/invariant-culture-string-interpolation-with-interpolatedstringhandler/)

## 让一行日志始终输出 `12.50`

同一个采集器把数值 `12.5` 写进日志。普通插值 `$"reading={reading:F2}"` 在 `en-US` 下输出 `reading=12.50`，在 `de-DE` 下输出 `reading=12,50`。`F2` 决定保留两位小数，当前区域性决定用点还是逗号。要让机器读到固定的格式，就在把数值转成文本的那一行指定 `CultureInfo.InvariantCulture`。[Microsoft Learn C# 字符串插值](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/tokens/interpolated#culture-specific-formatting)

按目标框架和需要格式化的内容，从下面三个赋值语句里选一个。整段示例可在 .NET 6 及以上的控制台项目中运行。用 .NET Framework 4.6 及以上版本时，格式化整句可直接把 `FormattableString.Invariant` 那一行放进现有方法。

```csharp
using System;
using System.Globalization;

decimal reading = 12.5m;

// .NET 6 及以上，格式化整句。
string message = string.Create(CultureInfo.InvariantCulture, $"reading={reading:F2}");

// 兼容 .NET Framework 4.6 及以上，格式化整句。
string compatibleMessage = FormattableString.Invariant($"reading={reading:F2}");

// 只需要这个数值的文本。
string number = reading.ToString("F2", CultureInfo.InvariantCulture);

Console.WriteLine(message);            // reading=12.50
Console.WriteLine(compatibleMessage);  // reading=12.50
Console.WriteLine(number);             // 12.50
```

面向用户展示时，普通插值会遵循当前区域性的习惯。写入供程序读取的字段时，读写两端还要约定格式和精度。比如 `F2` 会把 `12.345` 舍入到两位小数，解析时无法恢复第三位。输出 JSON 时，可以直接把数值交给序列化器处理。[Microsoft Learn `string.Create`](https://learn.microsoft.com/en-us/dotnet/api/system.string.create?view=net-10.0) · [`FormattableString.Invariant`](https://learn.microsoft.com/en-us/dotnet/api/system.formattablestring.invariant?view=net-10.0)

## 已经转成字符串，换区域性就晚了

把下面的程序单独运行。它先把当前区域性设为 `de-DE`，再比较两种写法。

```csharp
using System;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
decimal reading = 12.5m;

var text = $"{reading:F2}";
Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"reading={text}"));

FormattableString pending = $"reading={reading:F2}";
Console.WriteLine(FormattableString.Invariant(pending));
```

```text
reading=12,50
reading=12.50
```

第一种写法里，`var` 推断出来的是 `string`。`text` 已经是 `12,50`，后面的插值只是把这几个字符放进长字符串里。第二种写法保存的是格式模板和参数 `12.5m`，所以稍后仍能选择区域性。`FormattableString` 会在赋值时求出花括号里的值，推迟的是把这些值转成文本的时间。[Microsoft Learn C# 语言规范](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/expressions#1283-interpolated-string-expressions)

## 同时支持新旧 .NET 时，怎样保留同一种调用写法

如果项目只面向现代 .NET，直接用 `string.Create` 就够了。自定义处理器适用于另一种情况。比如库同时编译为 `net6.0` 和 `net48`，两边都希望调用 `MetricText.Invariant($"...")`，而现代目标还想沿用 `string.Create` 的格式化机制。可以让 `net6.0` 的入口接收自定义处理器，`net48` 的入口接收 `FormattableString`。

下面的示例在两种目标下都输出 `samples=  08 mean=1.25`。`{samples,4:D2}` 要求用两位数显示 `8`，再用两个空格补到宽度 `4`。`{mean:F2}` 在 `de-DE` 环境下仍会用小数点。

```csharp
using System;
using System.Globalization;
#if NET6_0_OR_GREATER
using System.Runtime.CompilerServices;
#endif

internal static class Program
{
    private static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
        int samples = 8;
        decimal mean = 1.25m;
        Console.WriteLine(MetricText.Invariant($"samples={samples,4:D2} mean={mean:F2}"));
    }
}

internal static class MetricText
{
#if NET6_0_OR_GREATER
    internal static string Invariant(ref MetricInterpolation handler) => handler.GetText();
#else
    internal static string Invariant(FormattableString template) => FormattableString.Invariant(template);
#endif
}

#if NET6_0_OR_GREATER
[InterpolatedStringHandler]
internal ref struct MetricInterpolation
{
    private DefaultInterpolatedStringHandler _inner;

    public MetricInterpolation(int literalLength, int formattedCount)
    {
        _inner = new DefaultInterpolatedStringHandler(literalLength, formattedCount, CultureInfo.InvariantCulture);
    }

    public void AppendLiteral(string text) => _inner.AppendLiteral(text);
    public void AppendFormatted<T>(T value) => _inner.AppendFormatted(value);
    public void AppendFormatted<T>(T value, string? format) => _inner.AppendFormatted(value, format);
    public void AppendFormatted<T>(T value, int alignment) => _inner.AppendFormatted(value, alignment);
    public void AppendFormatted<T>(T value, int alignment, string? format) =>
        _inner.AppendFormatted(value, alignment, format);

    internal string GetText() => _inner.ToStringAndClear();
}
#endif
```

在现代目标里，编译器看到 `MetricInterpolation` 上的 `[InterpolatedStringHandler]`，就会先创建处理器，把 `samples=` 交给 `AppendLiteral`，再把 `samples`、`4` 和 `"D2"` 交给 `AppendFormatted`。这里把所有工作转交给 .NET 自带的处理器，只在它的构造函数里固定区域性。用 `string.Create` 时，原理类似，只是区域性由调用方显式传入。[Microsoft Learn 自定义插值处理器](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/performance/interpolated-string-handler) · [.NET 默认处理器源码](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Runtime/CompilerServices/DefaultInterpolatedStringHandler.cs)

`FormattableString` 用参数数组保存数值，值类型会装箱。默认处理器可以把许多常见数值直接格式化到字符缓冲区，最后再生成字符串。如果已测出旧目标的格式化是热点，可以考虑 Andrew Lock 的做法，在旧目标也实现处理器，用 `StringBuilder` 逐段拼接。那条路径需要支持 C# 10 的调用方编译器，还要补齐旧框架缺少的处理器特性，以及实际用到的格式和对齐重载。例如只接收 `value` 和 `format` 的重载无法处理 `{samples,4:D2}`。[Andrew Lock 的旧框架实现与基准](https://andrewlock.net/invariant-culture-string-interpolation-with-interpolatedstringhandler/) · [C# 语言版本](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/configure-language-version)

`InvariantGlobalization` 是应用级设置，会影响整个进程的区域性支持。只想固定某些日志字段时，给这些格式化调用传入 `InvariantCulture` 就够了。[Microsoft Learn .NET 全球化配置](https://learn.microsoft.com/en-us/dotnet/core/runtime-config/globalization)
