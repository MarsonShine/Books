using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml;

namespace MySourceGenerator;

internal static class StringSyntaxDemo
{
    public static void Run()
    {
        BuiltInApis();
        AnnotatedApis();
        // 清空引号内的值，按 Ctrl+J 列出资料接口接受的性别代码。
        var profile = new ReaderProfile { Gender = "male" };
        Console.WriteLine($"资料 JSON = {JsonSerializer.Serialize(profile, JsonSerializerOptions.Web)}");
        Console.WriteLine($"Books.Choice = {ReadField("author")}");
    }

    private static void BuiltInApis()
    {
        var culture = CultureInfo.InvariantCulture;
        var date = new DateTime(2026, 12, 9, 14, 5, 0);
        Console.WriteLine(@"^B-\d{3}$");
        Console.WriteLine($"Regex = {Regex.IsMatch("B-042", @"^B-\d{3}$")}");
        using var book = JsonDocument.Parse("""{"title":"C#","pages":42}""");
        Console.WriteLine($"Json = {book.RootElement.GetProperty("pages").GetInt32()}");

        var xml = new XmlDocument();
        xml.LoadXml("<book pages='42'/>");
        Console.WriteLine($"Xml = {xml.DocumentElement!.GetAttribute("pages")}");
        Console.WriteLine($"Uri = {new Uri("https://example.org/books/42").AbsolutePath}");

        Console.WriteLine(string.Format(culture, "CompositeFormat = {0} 第 {1:D2} 页", "C#", 7));
        Console.WriteLine($"NumericFormat = {42.ToString("D4", culture)}");
        Console.WriteLine($"EnumFormat = {DayOfWeek.Wednesday.ToString("G")}");
        Console.WriteLine($"GuidFormat = {Guid.Empty.ToString("N")}");
        Console.WriteLine($"DateOnlyFormat = {DateOnly.FromDateTime(date).ToString("yyyy-MM-dd", culture)}");
        Console.WriteLine($"DateTimeFormat = {date.ToString("yyyy-MM-dd HH:mm", culture)}");
        Console.WriteLine($"TimeOnlyFormat = {TimeOnly.FromDateTime(date).ToString("HH:mm", culture)}");
        Console.WriteLine($"TimeSpanFormat = {TimeSpan.FromMinutes(65).ToString(@"hh\:mm", culture)}");
    }

    [StringSyntax(StringSyntaxAttribute.Regex)]
    private const string BookPattern = @"^B-\d{3}$";

    [StringSyntax(StringSyntaxAttribute.DateTimeFormat)]
    private static string LabelFormat { get; } = "yyyy-MM";

    private static void AnnotatedApis()
    {
        // 同一段文字，依次传给普通 string 参数和标为 Regex 的参数。
        Console.WriteLine(@"^B-\d{3}$");
        Console.WriteLine($"匹配编号 = {Matches("b-042", @"^B-\d{3}$", RegexOptions.IgnoreCase)}");
        Console.WriteLine($"字段 = {Regex.IsMatch("B-042", BookPattern)}");
        var label = new DateTime(2026, 12, 9).ToString(LabelFormat, CultureInfo.InvariantCulture);
        Console.WriteLine($"属性 = {label}");

        ShowCode(csharp: "int pages = 42;", fsharp: "let pages = 42", visualBasic: "Dim pages As Integer = 42");
    }

    private static bool Matches(string input,
        [StringSyntax(StringSyntaxAttribute.Regex, nameof(options))] string pattern, RegexOptions options) =>
        Regex.IsMatch(input, pattern, options);

    private static void ShowCode(
        [StringSyntax(StringSyntaxAttribute.CSharp)] string csharp,
        [StringSyntax(StringSyntaxAttribute.FSharp)] string fsharp,
        [StringSyntax(StringSyntaxAttribute.VisualBasic)] string visualBasic)
    {
        Console.WriteLine($"C# = {csharp}");
        Console.WriteLine($"F# = {fsharp}");
        Console.WriteLine($"Visual Basic = {visualBasic}");
    }

    private static string ReadField([StringSyntax("Books.Choice", "title", "author")] string field) =>
        field switch
        {
            "title" => "C# in Depth",
            "author" => "Jon Skeet",
            _ => throw new ArgumentOutOfRangeException(nameof(field), field, "可选字段为 title、author")
        };

    private sealed class ReaderProfile
    {
        [StringSyntax("Books.Choice", "male", "female", "unknown")]
        public required string Gender
        {
            get;
            init => field = value is "male" or "female" or "unknown"
                ? value
                : throw new ArgumentOutOfRangeException(nameof(value), value, "资料接口无法识别此性别代码");
        }
    }
}
