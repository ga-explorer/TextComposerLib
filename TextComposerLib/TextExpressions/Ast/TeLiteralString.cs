namespace TextComposerLib.TextExpressions.Ast;

/// <summary>
/// A string literal text expression holding the unescaped string value.
/// </summary>
public sealed class TeLiteralString : ISimpleTextExpression
{
    /// <summary>The unescaped string value.</summary>
    public string Text { get; set; }

    /// <summary>The string value quoted (and escaped) as a literal.</summary>
    public string TextLiteral => Text.ValueToQuotedLiteral();

    /// <summary>Always true; a string literal is a simple expression.</summary>
    public bool IsSimple => true;

    /// <summary>Always false; a string literal is not composite.</summary>
    public bool IsComposite => false;

    /// <summary>Always true.</summary>
    public bool IsLiteral => true;

    /// <summary>Always false; this is not a number literal.</summary>
    public bool IsLiteralNumber => false;

    /// <summary>Always true.</summary>
    public bool IsLiteralString => true;

    /// <summary>Always false; a string literal is not an identifier.</summary>
    public bool IsIdentifier => false;

    /// <summary>Always false; a string literal is not a single identifier.</summary>
    public bool IsSingleIdentifier => false;

    /// <summary>Always false; a string literal is not a qualified identifier.</summary>
    public bool IsQualifiedIdentifier => false;

    /// <summary>Always false; a string literal is not a list.</summary>
    public bool IsList => false;

    /// <summary>Always false; a string literal is not a named list.</summary>
    public bool IsNamedList => false;

    /// <summary>Always false; a string literal is not a nameless list.</summary>
    public bool IsNamelessList => false;

    /// <summary>Always false; a string literal is not a dictionary.</summary>
    public bool IsDictionary => false;

    /// <summary>Always false; a string literal is not a named dictionary.</summary>
    public bool IsNamedDictionary => false;

    /// <summary>Always false; a string literal is not a nameless dictionary.</summary>
    public bool IsNamelessDictionary => false;


    /// <summary>
    /// Initializes the literal with the given unescaped string value.
    /// </summary>
    /// <param name="text">The unescaped string value.</param>
    public TeLiteralString(string text)
    {
        Text = text;
    }


    /// <summary>
    /// Creates a copy of this literal.
    /// </summary>
    /// <returns>The copied literal.</returns>
    public ITextExpression CreateCopy()
    {
        return new TeLiteralString(Text);
    }

    /// <summary>Returns the string value quoted as a literal.</summary>
    public override string ToString()
    {
        return TextLiteral;
    }
}