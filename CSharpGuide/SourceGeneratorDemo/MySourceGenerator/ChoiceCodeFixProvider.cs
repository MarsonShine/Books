using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace MySourceGenerator;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(ChoiceCodeFixProvider)), Shared]
public sealed class ChoiceCodeFixProvider : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds => ImmutableArray.Create(ChoiceSyntax.DiagnosticId);

    // 每次赋值都要由读者选择一个值。
    public override FixAllProvider? GetFixAllProvider() => null;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var document = context.Document;
        var root = await document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if (root?.FindNode(context.Span, getInnermostNodeForTie: true) is not LiteralExpressionSyntax literal ||
            literal.Span != context.Span || literal.ContainsDiagnostics ||
            !literal.Token.IsKind(SyntaxKind.StringLiteralToken))
            return;

        var model = await document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);
        if (model == null)
            return;

        var token = literal.Token;
        bool verbatim = token.Text.StartsWith("@", StringComparison.Ordinal);
        foreach (string choice in ChoiceSyntax.GetChoices(model, literal, context.CancellationToken))
        {
            context.RegisterCodeFix(CodeAction.Create($"改为“{choice}”", _ =>
            {
                string text = ChoiceSyntax.FormatLiteral(choice, verbatim);
                var replacement = SyntaxFactory.Literal(token.LeadingTrivia, text, choice, token.TrailingTrivia);
                return Task.FromResult(document.WithSyntaxRoot(root.ReplaceToken(token, replacement)));
            }, equivalenceKey: choice), context.Diagnostics);
        }
    }
}
