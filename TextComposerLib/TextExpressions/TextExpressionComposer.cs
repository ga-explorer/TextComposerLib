using TextComposerLib.Text.Linear;
using TextComposerLib.TextExpressions.Ast;

namespace TextComposerLib.TextExpressions;

/// <summary>
/// A visitor that renders a text-expression AST back into DSL concrete syntax using a <see cref="LinearTextComposer"/>,
/// with dictionaries formatted across indented lines.
/// </summary>
public sealed class TextExpressionComposer : TextExpressionVisitor
{
    /// <summary>The text composer that accumulates the rendered expression text.</summary>
    public LinearTextComposer TextComposer { get; }


    private TextExpressionComposer()
    {
        TextComposer = new LinearTextComposer();
    }


    /// <summary>Appends the literal number's text.</summary>
    /// <param name="textExpr">The visited expression.</param>
    public override void Visit(TeLiteralNumber textExpr)
    {
        if (ReferenceEquals(textExpr, null)) return;

        TextComposer.Append(textExpr.ToString());
    }

    /// <summary>Appends the literal string's quoted text.</summary>
    /// <param name="textExpr">The visited expression.</param>
    public override void Visit(TeLiteralString textExpr)
    {
        if (ReferenceEquals(textExpr, null)) return;

        TextComposer.Append(textExpr.ToString());
    }

    /// <summary>Appends the identifier's text.</summary>
    /// <param name="textExpr">The visited expression.</param>
    public override void Visit(TeIdentifier textExpr)
    {
        if (ReferenceEquals(textExpr, null)) return;

        TextComposer.Append(textExpr.ToString());
    }

    /// <summary>Renders the list, e.g. "name[item1, item2]".</summary>
    /// <param name="textExpr">The visited expression.</param>
    public override void Visit(TeList textExpr)
    {
        if (ReferenceEquals(textExpr, null)) return;

        if (textExpr.IsNamed && textExpr.Name is { } listName)
            TextComposer.Append(listName.ToString());

        TextComposer.Append("[");

        var flag = false;
        foreach (var subExpr in textExpr)
        {
            if (flag) TextComposer.Append(", ");
            else flag = true;

            Visit(subExpr);
        }

        TextComposer.Append("]");
    }

    /// <summary>Renders the dictionary across indented lines, with one "key : value" entry per line.</summary>
    /// <param name="textExpr">The visited expression.</param>
    public override void Visit(TeDictionary textExpr)
    {
        if (ReferenceEquals(textExpr, null)) return;

        if (textExpr.IsNamed && textExpr.Name is { } dictName)
            TextComposer.Append(dictName.ToString()).AppendLine(" {").IncreaseIndentation();
        else
            TextComposer.AppendLine("{").IncreaseIndentation();

        var flag = false;
        foreach (var pair in textExpr)
        {
            if (flag) TextComposer.AppendLine(", ");
            else flag = true;

            TextComposer.Append(pair.Key).Append(" : ");

            Visit(pair.Value);
        }

        TextComposer.DecreaseIndentation().AppendAtNewLine("}");
    }

    /// <summary>
    /// Renders the given expression into DSL concrete syntax text.
    /// </summary>
    /// <param name="textExpr">The expression to render.</param>
    /// <returns>The rendered expression text.</returns>
    public static string Generate(ITextExpression textExpr)
    {
        var composer = new TextExpressionComposer();

        composer.Visit(textExpr);

        return composer.TextComposer.ToString();
    }
}