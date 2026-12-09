using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace MySourceGenerator;

internal static class ChoiceSyntax
{
    internal const string AttributeName = "System.Diagnostics.CodeAnalysis.StringSyntaxAttribute";
    internal const string DiagnosticId = "BOOKS001";

    internal static string FormatLiteral(string choice, bool verbatim) => verbatim
        ? "@\"" + choice.Replace("\"", "\"\"") + "\""
        : SymbolDisplay.FormatLiteral(choice, quote: true);

    internal static ImmutableArray<string> GetChoices(SemanticModel model,
        LiteralExpressionSyntax literal, CancellationToken cancellationToken)
    {
        if (literal.Parent is not (ArgumentSyntax or AssignmentExpressionSyntax))
            return ImmutableArray<string>.Empty;
        var (target, expression) = GetUse(model.GetOperation(literal.Parent, cancellationToken));
        var attributeType = model.Compilation.GetTypeByMetadataName(AttributeName);
        return target != null && expression?.Syntax == literal && attributeType != null
            ? GetDistinctChoices(GetChoiceArguments(target, attributeType))
            : ImmutableArray<string>.Empty;
    }

    // Roslyn 已经把命名实参绑定到了参数，也把对象初始化器绑定到了属性或字段。
    internal static (ISymbol? Target, IOperation? Value) GetUse(IOperation? operation) => operation switch
    {
        IArgumentOperation arg => (arg.Parameter, arg.Value),
        ISimpleAssignmentOperation { Target: IPropertyReferenceOperation property } assignment =>
            (property.Property, assignment.Value),
        ISimpleAssignmentOperation { Target: IFieldReferenceOperation field } assignment =>
            (field.Field, assignment.Value),
        _ => default
    };

    internal static ImmutableArray<TypedConstant> GetChoiceArguments(ISymbol target, INamedTypeSymbol attributeType)
    {
        foreach (var attribute in target.GetAttributes())
        {
            if (!SymbolEqualityComparer.Default.Equals(attribute.AttributeClass, attributeType))
                continue;

            // 第二个构造形参是 params object[]，Roslyn 将整个数组作为一个实参。
            var args = attribute.ConstructorArguments;
            if (args.Length == 2 && args[0].Value is "Books.Choice" &&
                args[1].Kind == TypedConstantKind.Array && !args[1].IsNull)
                return args[1].Values;
        }
        return ImmutableArray<TypedConstant>.Empty;
    }

    internal static ImmutableArray<string> GetDistinctChoices(ImmutableArray<TypedConstant> arguments) =>
        arguments.IsEmpty ? ImmutableArray<string>.Empty : arguments.Where(item => item.Kind == TypedConstantKind.Primitive)
            .Select(item => item.Value).OfType<string>().Distinct(StringComparer.Ordinal).ToImmutableArray();
}
