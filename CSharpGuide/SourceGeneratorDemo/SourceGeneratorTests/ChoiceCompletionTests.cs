using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Completion;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using MySourceGenerator;

namespace SourceGeneratorTests;

public class ChoiceCompletionTests
{
    [Fact]
    public void AutomaticTriggerLooksForTheStartOfAnArgumentOrAssignment()
    {
        using var workspace = new AdhocWorkspace();
        var provider = new ChoiceCompletionProvider();
        bool Triggers(string typed) => provider.ShouldTriggerCompletion(SourceText.From(typed), typed.Length,
            CompletionTrigger.CreateInsertionTrigger(typed[^1]), workspace.Options);

        Assert.True(Triggers("ReadField(\""));
        Assert.True(Triggers("Read(field: @\"t"));
        Assert.True(Triggers("Read(0, \""));
        Assert.True(Triggers("items[\""));
        Assert.True(Triggers("Gender =\n    \"f"));
        Assert.False(Triggers("ReadField(\"title\""));
        Assert.False(Triggers("ReadField(\"\""));
        Assert.False(Triggers("// Ordinary \""));
        Assert.False(Triggers("return \"f"));
        Assert.False(Triggers("ReadField(\"ti"));
        Assert.False(Triggers("Read(" + new string(' ', 100) + "\""));
    }

    [Fact]
    public async Task AnalyzerReferenceProvidesChoicesInsideTheAnnotatedString()
    {
        const string source = """
            global using System;
            using System.Diagnostics.CodeAnalysis;
            namespace Demo;
            partial class Program
            {
                static partial void HelloFrom(string name);
                static void Main()
                {
                    Select("", "ordinary");
                    Select(note: "other", field: "tx");
                    _ = new Profile { Gender = "f" };
                    PickEscaped("standard");
                    PickEscaped(@"verbatim");
                }
                static void Select([StringSyntax("Books.Choice", "title", "author")] string field, string note) { }
                static void PickEscaped([StringSyntax("Books.Choice", @"a""b\c")] string value) { }
            }
            class Profile
            {
                [StringSyntax("Books.Choice", "male", "female", "unknown")]
                public string Gender { get; init; }
            }
            """;
        using var workspace = new AdhocWorkspace();
        var project = workspace.AddProject("ChoiceConsumer", LanguageNames.CSharp)
            .WithCompilationOptions(new CSharpCompilationOptions(OutputKind.ConsoleApplication))
            .AddMetadataReferences(new[]
            {
                MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
                MetadataReference.CreateFromFile(typeof(Console).Assembly.Location),
                MetadataReference.CreateFromFile(Assembly.Load("System.Runtime").Location)
            })
            .AddAnalyzerReference(new AnalyzerFileReference(typeof(CustomGenerator).Assembly.Location, new TestAssemblyLoader()));
        var document = project.AddDocument("Program.cs", SourceText.From(source));
        var service = CompletionService.GetService(document)!;
        var text = await document.GetTextAsync();

        int Inside(string literal, int typed = 0) => source.IndexOf(literal, StringComparison.Ordinal) + 1 + typed;

        // Roslyn 在后台首次扫描项目的分析器引用，首轮查询可能早于加载完成。
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        CompletionList choices;
        while (true)
        {
            choices = await service.GetCompletionsAsync(document, Inside("\"\""), cancellationToken: timeout.Token);
            if (choices.ItemsList.Any(item => item.DisplayText == "title"))
                break;
            await Task.Delay(100, timeout.Token);
        }
        Assert.Equal(new[] { "author", "title" }, choices.ItemsList.Select(item => item.DisplayText).Order());

        var editing = await service.GetCompletionsAsync(document, Inside("\"tx\"", 1));
        var title = Assert.Single(editing.ItemsList, item => item.DisplayText == "title");
        var change = await service.GetChangeAsync(document, title);
        Assert.Equal(source.Replace("\"tx\"", "\"title\""), text.WithChanges(change.TextChange).ToString());

        var gender = await service.GetCompletionsAsync(document, Inside("\"f\"", 1), CompletionTrigger.CreateInsertionTrigger('f'));
        Assert.Equal(new[] { "female", "male", "unknown" }, gender.ItemsList.Select(item => item.DisplayText).Order());

        var ordinary = await service.GetCompletionsAsync(document, Inside("\"ordinary\""));
        Assert.DoesNotContain(ordinary.ItemsList, item => item.DisplayText is "title" or "author" or "male" or "female" or "unknown");

        const string escapedChoice = "a\"b\\c";
        foreach (string marker in new[] { "\"standard\"", "\"verbatim\"" })
        {
            int position = Inside(marker);
            var options = await service.GetCompletionsAsync(document, position);
            var item = Assert.Single(options.ItemsList, candidate => candidate.DisplayText == escapedChoice);
            var edit = await service.GetChangeAsync(document, item);
            var committed = document.WithText(text.WithChanges(edit.TextChange));
            var model = (await committed.GetSemanticModelAsync())!;
            var literal = model.SyntaxTree.GetRoot().FindToken(position).Parent!;
            Assert.DoesNotContain(model.GetDiagnostics(), diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
            Assert.Equal(escapedChoice, model.GetConstantValue(literal).Value);
        }
    }

    private sealed class TestAssemblyLoader : IAnalyzerAssemblyLoader
    {
        // 测试宿主按 .deps.json 解析此 DLL 的依赖。
        public void AddDependencyLocation(string fullPath) { }
        public Assembly LoadFromPath(string fullPath) => Assembly.LoadFrom(fullPath);
    }
}
