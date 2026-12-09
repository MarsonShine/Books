using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Completion;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Options;
using Microsoft.CodeAnalysis.Text;

namespace MySourceGenerator;

[ExportCompletionProvider(nameof(ChoiceCompletionProvider), LanguageNames.CSharp), Shared]
public sealed class ChoiceCompletionProvider : CompletionProvider
{
    public override bool ShouldTriggerCompletion(SourceText text, int caretPosition,
        CompletionTrigger trigger, OptionSet options)
    {
        if (trigger.Kind != CompletionTriggerKind.Insertion)
            return false;

        int quote = caretPosition - 1;
        if (trigger.Character != '"')
        {
            if (!char.IsLetterOrDigit(trigger.Character) && trigger.Character != '_')
                return false;
            quote--;
        }
        if (quote < 0 || text[quote] != '"')
            return false;

        int previous = quote - 1;
        if (previous >= 0 && text[previous] == '@')
            previous--;
        // 每次输入只向前看一小段。复杂排版仍可手动列出成员。
        int limit = Math.Max(0, quote - 64);
        while (previous >= limit && char.IsWhiteSpace(text[previous]))
            previous--;
        return previous >= limit && text[previous] is '(' or '[' or ',' or ':' or '=';
    }

    public override async Task ProvideCompletionsAsync(CompletionContext context)
    {
        var position = context.Position;
        if (position == 0)
            return;

        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if (root == null)
            return;

        var token = root.FindToken(position - 1);
        // 普通与逐字字符串共用 StringLiteralToken。原始字符串和插值有各自的分隔规则。
        if (!token.IsKind(SyntaxKind.StringLiteralToken) || position > token.Span.End ||
            token.Parent is not LiteralExpressionSyntax literal ||
            literal.Parent is not (ArgumentSyntax or AssignmentExpressionSyntax))
            return;

        bool verbatim = token.Text.StartsWith("@", StringComparison.Ordinal);
        int prefixLength = verbatim ? 2 : 1;
        int start = token.SpanStart + prefixLength;
        bool unterminated = token.ContainsDiagnostics &&
            token.GetDiagnostics().Any(d => d.Id is "CS1010" or "CS1039");
        // 未闭合时，词法分析可能把后面的分号或右括号也算入 token，只替换到光标。
        int end = unterminated ? position : token.Span.End - 1;
        if (position < start || position > end)
            return;

        var model = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);
        if (model == null)
            return;
        var choices = ChoiceSyntax.GetChoices(model, literal, context.CancellationToken);
        if (choices.IsEmpty)
            return;

        context.CompletionListSpan = TextSpan.FromBounds(start, end);
        context.IsExclusive = true;
        foreach (var choice in choices)
        {
            string quoted = ChoiceSyntax.FormatLiteral(choice, verbatim);
            string content = quoted.Substring(prefixLength, quoted.Length - prefixLength - 1);
            var item = CompletionItem.Create(choice).AddProperty("Content", unterminated ? content + "\"" : content);
            context.AddItem(item);
        }
    }

    public override Task<CompletionChange> GetChangeAsync(Document document, CompletionItem item,
        char? commitKey, CancellationToken cancellationToken) =>
        Task.FromResult(CompletionChange.Create(new TextChange(item.Span, item.Properties["Content"])));
}
