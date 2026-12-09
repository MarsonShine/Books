using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using MySourceGenerator;

namespace SourceGeneratorTests;

public class ChoiceCodeFixTests
{
    [Theory]
    [InlineData("\"\"", "male|female|unknown", "female", "\"female\"")]
    [InlineData("\"titel\"", "title|author", "title", "\"title\"")]
    [InlineData("@\"bad\"", "a\"b\\c", "a\"b\\c", "@\"a\"\"b\\c\"")]
    [InlineData("wrongField", "", null, null)]
    public async Task FixesOnlyTheChosenLiteral(string expression, string choices, string? selected, string? expected)
    {
        const string source = """
            using System.Diagnostics.CodeAnalysis;
            class ReaderProfile
            {
                [StringSyntax("Books.Choice", "male", "female", "unknown")]
                public string Gender { get; init; }
                static void ReadField([StringSyntax("Books.Choice", "title", 1, "title", "author")] string field) { }
                static void NoStringChoices([StringSyntax("Books.Choice", 1, false)] string value) { }
                static void ReadEscaped([StringSyntax("Books.Choice", @"a""b\c")] string value) { }
                static void Run()
                {
                    _ = new ReaderProfile { Gender = /* before */ "" /* after */ };
                    ReadField("titel");
                    ReadEscaped(@"bad");
                    const string wrongField = "bad";
                    ReadField(wrongField);
                    NoStringChoices("ignored");
                }
            }
            """;
        using var workspace = new AdhocWorkspace();
        var project = workspace.AddProject("Reader", LanguageNames.CSharp)
            .WithCompilationOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
            .AddMetadataReference(MetadataReference.CreateFromFile(typeof(object).Assembly.Location));
        var document = project.AddDocument("Reader.cs", SourceText.From(source));
        var compilation = (await document.Project.GetCompilationAsync())!;
        var diagnostics = await compilation.WithAnalyzers([new ChoiceSyntaxAnalyzer()]).GetAnalyzerDiagnosticsAsync();
        Assert.Equal(4, diagnostics.Length);
        var span = new TextSpan(source.LastIndexOf(expression, StringComparison.Ordinal), expression.Length);
        var diagnostic = Assert.Single(diagnostics, d => d.Id == "BOOKS001" && d.Location.SourceSpan == span);

        var fixes = new List<CodeAction>();
        var context = new CodeFixContext(document, diagnostic, (fix, _) => fixes.Add(fix), CancellationToken.None);
        await new ChoiceCodeFixProvider().RegisterCodeFixesAsync(context);
        Assert.Equal(choices.Split('|', StringSplitOptions.RemoveEmptyEntries)
            .Select(value => $"改为“{value}”"), fixes.Select(fix => fix.Title));
        if (selected == null)
            return;

        var fix = Assert.Single(fixes, action => action.EquivalenceKey == selected);
        var operations = await fix.GetOperationsAsync(CancellationToken.None);
        var solution = Assert.Single(operations.OfType<ApplyChangesOperation>()).ChangedSolution;
        var result = await solution.GetDocument(document.Id)!.GetTextAsync();
        Assert.Equal(source.Remove(span.Start, span.Length).Insert(span.Start, expected!), result.ToString());
    }
}
