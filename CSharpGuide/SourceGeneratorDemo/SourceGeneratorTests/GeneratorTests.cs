using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using MySourceGenerator;
using System.Reflection;

namespace SourceGeneratorTests
{
    public class SourceGeneratorTests
    {
        [Fact]
        public void GeneratorTests()
        {
            // Create the 'input' compilation that the generator will act on
            Compilation inputCompilation = CreateCompilation(@"
global using System;
namespace MyCode
{
    public class Program
    {
        public static void Main(string[] args)
        {
        }
    }
}
");
            CustomGenerator generator = new();
            GeneratorDriver driver = CSharpGeneratorDriver.Create(generator);

            // 运行生成器通道
            //（注意：生成器驱动本身是不可改变的，所有的调用都会返回一个更新的驱动版本，你应该在随后的调用中使用这个版本）。
            driver = driver.RunGeneratorsAndUpdateCompilation(inputCompilation, out var outputCompilation, out var diagnostics);
            // 断言
            Assert.Empty(diagnostics); // there were no diagnostics created by the generators
            Assert.Equal(2, outputCompilation.SyntaxTrees.Count()); // we have two syntax trees, the original 'user' provided one, and the one added by the generator
            Assert.Empty(outputCompilation.GetDiagnostics()); // verify the compilation with the added source has no diagnostics

            // 或者直接查看结果
            var runResult = driver.GetRunResult();

            // The runResult contains the combined results of all generators passed to the driver
            Assert.Single(runResult.GeneratedTrees);
            Assert.Empty(runResult.Diagnostics);

            // Or you can access the individual results on a by-generator basis
            GeneratorRunResult generatorResult = runResult.Results[0];
            Assert.Same(generator, generatorResult.Generator);
            Assert.Empty(generatorResult.Diagnostics);
            Assert.Single(generatorResult.GeneratedSources);
            Assert.Null(generatorResult.Exception);
        }

        [Fact]
        public async Task ChoiceSyntaxChecksConstantsInArgumentsAndPropertyAssignments()
        {
            Compilation compilation = CreateCompilation("""
                using System.Diagnostics.CodeAnalysis;

                const string typo = "titel";
                Select("title", "other");
                Select(note: "other", field: "author");
                Select(args[0], "other");
                Select(note: "other", field: typo);
                _ = new Profile { Gender = "female" };
                _ = new Profile { Gender = "typo-on-property" };

                static void Select([StringSyntax("Books.Choice", "title", "author")] string field, string note) { }

                class Profile
                {
                    [StringSyntax("Books.Choice", "male", "female", "unknown")]
                    public string Gender { get; init; }
                }
                """);
            Assert.Empty(compilation.GetDiagnostics());

            var analyzers = compilation.WithAnalyzers([new ChoiceSyntaxAnalyzer()]);
            var diagnostics = (await analyzers.GetAnalyzerDiagnosticsAsync()).OrderBy(d => d.Location.SourceSpan.Start).ToArray();
            Assert.All(diagnostics, diagnostic =>
            {
                Assert.Equal("BOOKS001", diagnostic.Id);
                Assert.Equal(DiagnosticSeverity.Warning, diagnostic.Severity);
            });
            Assert.Equal(new[] { "typo", "\"typo-on-property\"" }, diagnostics.Select(
                diagnostic => diagnostic.Location.SourceTree!.GetText().ToString(diagnostic.Location.SourceSpan)));
        }

        private static Compilation CreateCompilation(string source)
            => CSharpCompilation.Create("compilation",
                new[] { CSharpSyntaxTree.ParseText(source) },
                new[]
                {
                    MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
                    MetadataReference.CreateFromFile(typeof(Console).Assembly.Location),
                    MetadataReference.CreateFromFile(Assembly.Load("System.Runtime").Location)
                },
                new CSharpCompilationOptions(OutputKind.ConsoleApplication));
    }
}