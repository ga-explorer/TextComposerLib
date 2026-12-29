namespace TextComposerLib.TextExpressions.Ast;

/// <summary>
/// An identifier text expression: a single name (e.g. "width") or a dot-qualified name (e.g. "style.width").
/// </summary>
public sealed class TeIdentifier : ISimpleTextExpression
{
    /// <summary>The identifier text.</summary>
    public string Text { get; set; }

    /// <summary>The identifier text quoted as a string literal.</summary>
    public string TextLiteral => Text.ValueToQuotedLiteral();

    /// <summary>Always true; an identifier is a simple expression.</summary>
    public bool IsSimple => true;

    /// <summary>Always false; an identifier is not composite.</summary>
    public bool IsComposite => false;

    /// <summary>Always false; an identifier is not a literal.</summary>
    public bool IsLiteral => false;

    /// <summary>Always false; an identifier is not a number literal.</summary>
    public bool IsLiteralNumber => false;

    /// <summary>Always false; an identifier is not a string literal.</summary>
    public bool IsLiteralString => false;

    /// <summary>Always true.</summary>
    public bool IsIdentifier => true;

    /// <summary>True when the identifier contains no dot.</summary>
    public bool IsSingleIdentifier => Text.Contains('.') == false;

    /// <summary>True when the identifier contains a dot (is qualified).</summary>
    public bool IsQualifiedIdentifier => Text.Contains('.');

    /// <summary>Always false; an identifier is not a list.</summary>
    public bool IsList => false;

    /// <summary>Always false; an identifier is not a named list.</summary>
    public bool IsNamedList => false;

    /// <summary>Always false; an identifier is not a nameless list.</summary>
    public bool IsNamelessList => false;

    /// <summary>Always false; an identifier is not a dictionary.</summary>
    public bool IsDictionary => false;

    /// <summary>Always false; an identifier is not a named dictionary.</summary>
    public bool IsNamedDictionary => false;

    /// <summary>Always false; an identifier is not a nameless dictionary.</summary>
    public bool IsNamelessDictionary => false;

    /// <summary>True when the identifier text is non-empty.</summary>
    public bool HasName => string.IsNullOrEmpty(Text) == false;

    /// <summary>The identifier split into its dot-separated parts.</summary>
    public string[] Split => Text.Split(new[] { '.' }, StringSplitOptions.None);


    /// <summary>
    /// Initializes the identifier with the given text.
    /// </summary>
    /// <param name="name">The identifier text.</param>
    public TeIdentifier(string name)
    {
        Text = name;
    }


    /// <summary>
    /// Creates a copy of this identifier.
    /// </summary>
    /// <returns>The copied identifier.</returns>
    public ITextExpression CreateCopy()
    {
        return new TeIdentifier(Text);
    }

    /// <summary>Returns the identifier text.</summary>
    public override string ToString()
    {
        return Text;
    }
}