using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace MySourceGenerator;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ChoiceSyntaxAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor InvalidChoice = new(
        ChoiceSyntax.DiagnosticId, "选项拼写有误", "“{0}”不在可用选项中，请使用 {1}",
        "StringSyntax", DiagnosticSeverity.Warning, isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(InvalidChoice);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start =>
        {
            var attributeType = start.Compilation.GetTypeByMetadataName(ChoiceSyntax.AttributeName);
            if (attributeType != null)
            {
                start.RegisterOperationAction(ctx => CheckChoice(ctx, attributeType),
                    OperationKind.Argument, OperationKind.SimpleAssignment);
            }
        });
    }

    private static void CheckChoice(OperationAnalysisContext context, INamedTypeSymbol attributeType)
    {
        var (target, expression) = ChoiceSyntax.GetUse(context.Operation);
        if (context.Operation.IsImplicit || target == null ||
            expression?.ConstantValue is not { HasValue: true, Value: string value })
            return;

        var arguments = ChoiceSyntax.GetChoiceArguments(target, attributeType);
        if (arguments.IsEmpty)
            return;

        // 合法值只读特性已有的数组。仅在需要显示警告时整理候选清单。
        foreach (var argument in arguments)
        {
            if (argument.Kind == TypedConstantKind.Primitive && argument.Value is string choice && choice == value)
                return;
        }
        var choices = ChoiceSyntax.GetDistinctChoices(arguments);
        if (!choices.IsEmpty)
        {
            context.ReportDiagnostic(Diagnostic.Create(InvalidChoice, expression.Syntax.GetLocation(),
                value, string.Join("、", choices)));
        }
    }
}
