# 用 StringSyntax 让 IDE 读懂字符串

同样写下 `@"^B-\d{3}$"`，为什么传给 `Regex.IsMatch` 时，编辑器能认出“匹配三个数字”，传给 `Console.WriteLine` 时却只显示一串文字？看两个方法的参数声明就能找到答案。`.NET` 基础类库（BCL）在正则参数上标了 `[StringSyntax(StringSyntaxAttribute.Regex)]`。IDE 读到这个标记，就能用正则语法解释引号里的内容。你自己的 API 也可以这样标。[.NET 团队的正则示例与 IDE 截图](https://devblogs.microsoft.com/dotnet/regular-expression-improvements-in-dotnet-7/#stringsyntaxattributeregex)

## 先试同一条正则

安装 .NET 11 SDK，在仓库根目录运行以下命令。输出中可以找到 `Regex = True`、`Json = 42` 和 `资料 JSON = {"gender":"female"}`，最后一行是 `Books.Choice = C# in Depth`。

```sh
dotnet run --project CSharpGuide/SourceGeneratorDemo/SourceGeneratorGuide -- string-syntax
```

在支持 .NET 11 的 Visual Studio 中打开解决方案，生成一次，再打开控制台项目中的 `StringSyntaxDemo.cs`。以下三行可以分别在 `BuiltInApis` 和 `AnnotatedApis` 找到。把光标放在模式的引号**里面**，按 `Ctrl+J`。[解决方案](../SourceGeneratorDemo/SourceGeneratorDemo.sln) · [示例源码](../SourceGeneratorDemo/SourceGeneratorGuide/StringSyntaxDemo.cs) · [.NET 11 SDK 与 Visual Studio 版本](https://dotnet.microsoft.com/download/dotnet/11.0)

```csharp
Console.WriteLine(@"^B-\d{3}$");                       // 普通文本
Regex.IsMatch("B-042", @"^B-\d{3}$");                  // BCL 参数
Matches("b-042", @"^B-\d{3}$", RegexOptions.IgnoreCase); // 自己的参数
```

后两处都可以观察 `^`、`\d`、`{3}` 的着色和正则候选项。试着把其中一个模式改成 `@"("`，悬停查看未闭合分组的 `RE0001` 提示，然后撤销。第一行仍能原样打印这段文字。

## 把提示带到自己的 API

```csharp
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

static bool Matches(string input,
    [StringSyntax(StringSyntaxAttribute.Regex, nameof(options))] string pattern, RegexOptions options) =>
    Regex.IsMatch(input, pattern, options);
```

标注写在**声明**上，读者在**调用**时受益。封装一层 API 时，把标注也放在自己的参数上。若调用通过接口或基类绑定，把标注写在调用方实际看到的声明上。

| 特性成员 | 在这段代码里读到什么 |
| --- | --- |
| `Syntax` | 字符串 `"Regex"`，告诉工具选哪种语法。内置标识优先用常量，以便编译器检查拼写。 |
| `Arguments` | 第二个构造函数接收 `params object?[]`。这里唯一的元素是参数名 `"options"`，工具可以据此找到正则选项。本次调用实际传入的 `IgnoreCase` 仍由方法接收。 |

只传语法标识时，`Arguments` 是空数组。额外参数的含义由识别该标识的工具约定。BCL 的 `Regex` 构造器采用了相同的 `nameof(options)` 写法。[特性定义](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.stringsyntaxattribute) · [Regex 构造器源码](https://github.com/dotnet/runtime/blob/v11.0.0/src/libraries/System.Text.RegularExpressions/src/System/Text/RegularExpressions/Regex.cs)

除参数外，还能标**字段和属性**。在示例的 `BookPattern` 字段初始化器里试正则补全，在 `LabelFormat` 属性初始化器里试日期补全。BCL 也会标记承载文本的 `string[]` 或 `ReadOnlySpan<char>` 参数。该特性的目标仅有参数、字段、属性，同一目标只能标一次，且标注不继承。局部变量和返回值不在适用范围内。[BCL 标注示例](https://devblogs.microsoft.com/dotnet/regular-expression-improvements-in-dotnet-7/#stringsyntaxattributeregex)

## 在编辑器里再做四个实验

每次只改一个字面量，观察后撤销。运行示例可核对解析、格式化的结果，编辑器里的补全和波浪线则在输入时观察。

| 到哪里 | 动手改什么 | 观察什么 |
| --- | --- | --- |
| `JsonDocument.Parse` | 在原始字符串里删掉 `"pages":42` 的数字，保留冒号 | 属性名、数字有各自的着色，缺少值会触发 `JSON001`。运行时由 JSON 解析器检查，非法输入会抛出 `JsonException`。 |
| `date.ToString` | 在 `"yyyy-MM-dd HH:mm"` 引号内按 `Ctrl+J` | 日期和时间格式候选。将 `MM` 改成 `mm` 后两者仍然合法，但显示的月份 `12` 会变成分钟 `05`。 |
| `ShowCode` | 分别把光标移到三个代码字符串内 | 在本示例的 Roslyn C# 编辑服务中，C# 片段的 `int`、局部变量、数字分别着色。F#、Visual Basic 在同一服务中呈现普通字符串。三个参数运行时都只打印源码。 |
| `ReadField("title")` | 删除 `title`，保留两个引号。在中间按 `Ctrl+J`，选择 `author` 并按 Tab。然后手动改成 `"titel"` | 候选列表提供 `title` 和 `author`，选中 `author` 后运行得到 `Jon Skeet`。拼错的 `titel` 会出现 `BOOKS001` 波浪线。 |

这些操作针对字符串**字面量**。普通字符串 `"\\d"`、逐字字符串 `@"\d"` 和 C# 11 原始字符串 `"""\d"""` 传给正则引擎的内容都是 `\d`。原始字符串尤其适合带引号的 JSON。若要给局部变量加提示，在 `var pattern = @"\d{3}";` 上一行写 `// lang=regex`，Roslyn 就能为这个字面量提供正则提示。这个注释只作用于源码中的这处提示。插值、拼接和从文件读入的值会改变工具在编辑时能看到多少内容，格式器和解析器始终使用运行时的完整值。[C# 字符串字面量](https://learn.microsoft.com/dotnet/csharp/programming-guide/strings/)

## 给书目字段和性别代码提供字符串候选

假设资料接口要求 JSON 中的 `gender` 是字符串，并约定了三个代码。C# 属性可以直接用 `string`。在 `StringSyntaxDemo.Run` 找到下面的初始化器，删掉 `female`，把光标留在引号中间，按 `Ctrl+J`。这里应该能选 `female`、`male`、`unknown`。选中 `female` 后运行，输出为 `资料 JSON = {"gender":"female"}`。

```csharp
var profile = new ReaderProfile { Gender = "female" };
```

两处调用使用同一个自定义语法标识 `Books.Choice`，候选来自**当前形参或属性**上列出的值。

| 声明上的标注 | 在哪里编辑 | 引号里的候选 |
| --- | --- | --- |
| `[StringSyntax("Books.Choice", "title", "author")]` | `ReadField("")` | `title`、`author` |
| `[StringSyntax("Books.Choice", "male", "female", "unknown")]` | `new ReaderProfile { Gender = "" }` | `male`、`female`、`unknown` |

**谁提供哪种提示？** 特性把标识和可选值写入元数据。BCL 对自定义标识没有预设规则。本示例通过 `MySourceGenerator` 项目引用加载三个 Roslyn 组件。

- **编辑时选值。** `ChoiceCompletionProvider` 找到光标处字面量对应的形参或属性，从标注读取候选。示例支持普通字符串 `"..."` 和逐字字符串 `@"..."`。选定后只替换引号里的内容。例如把 `ReadField("title")` 的值换成 `author`，实参类型仍是 `string`。[补全提供器源码](../SourceGeneratorDemo/MySourceGenerator/ChoiceCompletionProvider.cs)
- **写错后提醒。** `ChoiceSyntaxAnalyzer` 检查编译期已知的字符串。输入 `ReadField("titel")` 或 `Gender = "femlae"`，会得到 `BOOKS001`，悬停可看合法值。`ReadField("title")` 已经合法，光标停在上面时没有警告。[分析器源码](../SourceGeneratorDemo/MySourceGenerator/ChoiceSyntaxAnalyzer.cs)
- **从警告直接改值。** `ChoiceCodeFixProvider` 为 `BOOKS001` 提供快速修复。在 `Gender = ""` 的引号处按 `Ctrl+.`，可以选择 **改为“female”**。选中后会写入合法的字符串。已合法的值没有这条警告，仍然可以用补全换值。[快速修复源码](../SourceGeneratorDemo/MySourceGenerator/ChoiceCodeFixProvider.cs)

运行时从表单或文件读入的值由业务代码校验。示例中的 `Gender.init` 会拒绝接口约定之外的代码，`ReadField` 的 `switch` 同样会拒绝未知字段。

### 看到了 BOOKS001，怎样选值？

先在**消费项目**的 `StringSyntaxDemo.Run` 里找到给 `ReaderProfile.Gender` 赋值的那一行，删掉引号内的文字，保留两侧引号。`Gender = ""` 是完整的赋值，适合同时观察两种菜单。在 `[StringSyntax(...)]` 声明里编辑候选清单时，IDE 的上下文不同。

在 `ReadField(` 或 `Gender =` 后新输入开引号或值的首字母时，也可以触发候选。若开引号前隔着注释或很长的空白，可以在引号内用“列出成员”手动打开。

| 想做什么 | 在 Visual Studio 里怎么试 | 预期结果 |
| --- | --- | --- |
| 输入时选值 | 把光标放在两个引号中间，点 **编辑 → IntelliSense → 列出成员**（默认 `Ctrl+J`） | 显示 `female`、`male`、`unknown`。在 VS 18.13 的同一空字符串里，菜单和 `Ctrl+J` 都弹出了列表，单独按 `Ctrl+Space` 没有触发补全请求。 |
| 修改已有警告 | 等空字符串出现 `BOOKS001` 波浪线，把光标放在这个字面量上，点灯泡或按 **`Ctrl+.`** | 出现对应的“改为…”操作，选中一项会替换字面量。用 `ReadField("titel")` 做相同实验，修复项只有 `title`、`author`。 |

**菜单可用但按键没反应**，说明这个编辑位置已经能收到候选。可在 VS 的“工具 → 选项”中搜索“键盘”，查看文本编辑器对 `Edit.ListMembers`（列出成员）和 `Edit.CompleteWord`（完成单词）的绑定。`Ctrl+.` 打开的是快速操作，旧版示例只有 `BOOKS001` 诊断时没有“改为…”操作。[VS 的 IntelliSense 菜单](https://learn.microsoft.com/visualstudio/ide/using-intellisense) · [默认键位和命令名](https://learn.microsoft.com/visualstudio/ide/default-keyboard-shortcuts-in-visual-studio)

**菜单和灯泡都没有相关项**，先看错误列表中当前警告的来源。生成输出里的 `BOOKS001` 只能证明编译器运行了分析器。若有实时波浪线却没有修复项，检查消费项目的“依赖项 → 分析器”是否引用了新版工具。刚升级时先重新生成，保存自己的编辑后重启 VS 再打开项目。项目扩展在后台加载，首次“列出成员”后可稍等再试。[Roslyn 的项目扩展加载](https://github.com/dotnet/roslyn/blob/main/src/Features/Core/Portable/Completion/CompletionService.ProviderManager.cs)

同样的机制也出现在 ASP.NET Core 中。`MapGet` 用框架定义的 `"Route"` 标注路由模板。打开仓库已有的 Web 示例，在 `/reading/{id:int}` 的冒号后触发补全，可以看到路由约束。删掉右花括号可触发 `ASP0017`。这个标识的提示来自 ASP.NET Core 路由工具。[仓库中的路由示例](../dotnet11-features/web/Program.cs) · [官方路由工具演示](https://devblogs.microsoft.com/dotnet/aspnet-core-route-tooling-dotnet-8/)

## 在自己的业务项目里接入

业务侧只需 **.NET 7 或更高版本的 BCL 特性**和 **`Books.StringSyntax.Choice` 工具包**。包包含本例的补全、诊断和快速修复，作为分析器资产加载，业务输出中无需 Roslyn DLL。它由本仓库打包，以下用本地 NuGet 源演示。

**1. 生成工具包。** 在 Books 仓库根目录运行下列 PowerShell 命令，把示例路径换成业务仓库的根目录。团队已有此包的内部源时可以跳过这一步。

```powershell
$businessRoot = 'D:\Code\ReaderService'
dotnet pack CSharpGuide/SourceGeneratorDemo/MySourceGenerator/MySourceGenerator.csproj -c ChoiceTools -o (Join-Path $businessRoot 'tools/nuget')
```

`ChoiceTools` 只打包字符串选值组件。完整的 `MySourceGenerator` 还含生成示例 `Program` 等教学代码的生成器，应留在教学项目中。

**2. 引用工具包。** 在业务仓库根目录的 `NuGet.Config` 中加入本地源并保留已有源。若该文件还不存在，下面即为完整内容。

```xml
<configuration>
  <packageSources>
    <add key="BooksLocal" value="./tools/nuget" />
  </packageSources>
</configuration>
```

在**编写字符串的调用方项目**的 `.csproj` 中添加引用，再运行 `dotnet restore`。若 DTO 在类库 A，赋值写在项目 B，A 用 BCL 声明标注，B 引用这个工具包才能在赋值处得到提示。`PrivateAssets="all"` 让工具依赖保留在引用它的项目里。

```xml
<ItemGroup>
  <PackageReference Include="Books.StringSyntax.Choice" Version="1.0.1" PrivateAssets="all" />
</ItemGroup>
```

**3. 标注属性并试一次。** 以下是一份完整的控制台 `Program.cs`。打开该项目，把 `female` 删成空字符串后试上面两种菜单。保留错拼并运行 `dotnet build -warnaserror:BOOKS001` 可单独验证构建诊断，改回合法值后会正常输出 `female`。

```csharp
using System;
using System.Diagnostics.CodeAnalysis;

var profile = new ReaderProfile { Gender = "female" };
Console.WriteLine(profile.Gender);

public sealed class ReaderProfile
{
    [StringSyntax("Books.Choice", "male", "female", "unknown")]
    public string Gender { get; init; } = "unknown";
}
```

## 内置标识速查

`.NET 7` 引入该特性和前 12 项标识，`.NET 11` 增加最后三项。每一行都能在示例中找到对应字面量。[.NET 7 定义](https://github.com/dotnet/runtime/blob/v7.0.0/src/libraries/System.Private.CoreLib/src/System/Diagnostics/CodeAnalysis/StringSyntaxAttribute.cs) · [.NET 11 定义](https://github.com/dotnet/runtime/blob/v11.0.0/src/libraries/System.Private.CoreLib/src/System/Diagnostics/CodeAnalysis/StringSyntaxAttribute.cs)

| `StringSyntaxAttribute` 常量 | 示例调用或参数 | 传入的内容 |
| --- | --- | --- |
| `Regex` | `Regex.IsMatch` 的模式 | `^B-\d{3}$` |
| `Json` | `JsonDocument.Parse` | `{"title":"C#","pages":42}` |
| `Xml` | `XmlDocument.LoadXml` | `<book pages='42'/>` |
| `Uri` | `new Uri(...)` | `https://example.org/books/42` |
| `CompositeFormat` | `string.Format` 的整条模板 | `{0} 第 {1:D2} 页` |
| `NumericFormat` | 整数的 `ToString` | `D4` 让 `42` 显示为 `0042` |
| `EnumFormat` | 枚举的 `ToString` | `G` 让该枚举值显示为 `Wednesday` |
| `GuidFormat` | `Guid.ToString` | `N` 生成 32 个十六进制数字 |
| `DateOnlyFormat` | `DateOnly.ToString` | `yyyy-MM-dd` |
| `DateTimeFormat` | `DateTime.ToString` | `yyyy-MM-dd HH:mm` |
| `TimeOnlyFormat` | `TimeOnly.ToString` | `HH:mm` |
| `TimeSpanFormat` | `TimeSpan.ToString` | `hh\:mm` 中的反斜杠让冒号按原样输出 |
| `CSharp` | `ShowCode` 的 C# 参数 | 标识值为 `"C#"`，内容为 `int pages = 42;` |
| `FSharp` | `ShowCode` 的 F# 参数 | 标识值为 `"F#"`，内容为 `let pages = 42` |
| `VisualBasic` | `ShowCode` 的 VB 参数 | 标识值为 `"Visual Basic"`，内容为 `Dim pages As Integer = 42` |

**逐项观察的结果。** 在 .NET 11 SDK 的 Roslyn 5.12 C# 语言服务里，`Regex` 有正则着色、补全和诊断，`Json` 有着色和诊断，`DateTimeFormat` 有日期补全，`CSharp` 有代码着色。在表中其余 11 项的示例字面量末尾，未观察到专用着色或补全。IDE 版本、扩展和所选重载都会影响结果。

**查不到内置提示时**，先在本例 `Matches` 的正则字面量里试 `Ctrl+J`，确认项目已加载、C# 语言服务可用。再按 F12 查看当前目标框架中所选重载及其标注。

**在命令行复查自定义提示**，运行 `dotnet test CSharpGuide/SourceGeneratorDemo/SourceGeneratorTests`。其中的补全测试在 C# 工作区中加载项目的分析器引用，实际请求候选并应用所选项，另一个测试检查拼写错误的 `BOOKS001`。

**跨目标框架的库**可以用条件编译在 `.NET 7+` 的声明上使用 BCL 标注。若也要为较旧目标发布标注，可在旧目标中有条件地提供同一命名空间、同名的内部兼容特性，保留工具识别的构造函数签名。应用示例直接使用 `net11.0`，分析器程序集面向 `netstandard2.0`，供编译器和 IDE 宿主加载。
