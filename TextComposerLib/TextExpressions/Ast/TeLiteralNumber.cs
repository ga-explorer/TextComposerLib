using System.Globalization;

namespace TextComposerLib.TextExpressions.Ast;

/// <summary>
/// A numeric literal text expression holding the number's text (rendered culture-invariant for floating-point types).
/// </summary>
public sealed class TeLiteralNumber : ISimpleTextExpression
{
    /// <summary>The number's text.</summary>
    public string Text { get; set; }

    /// <summary>The number's text quoted as a string literal.</summary>
    public string TextLiteral => Text.ValueToQuotedLiteral();

    /// <summary>Always true; a number literal is a simple expression.</summary>
    public bool IsSimple => true;

    /// <summary>Always false; a number literal is not composite.</summary>
    public bool IsComposite => false;

    /// <summary>Always true.</summary>
    public bool IsLiteral => true;

    /// <summary>Always true.</summary>
    public bool IsLiteralNumber => true;

    /// <summary>Always false; this is not a string literal.</summary>
    public bool IsLiteralString => false;

    /// <summary>Always false; a number literal is not an identifier.</summary>
    public bool IsIdentifier => false;

    /// <summary>Always false; a number literal is not a single identifier.</summary>
    public bool IsSingleIdentifier => false;

    /// <summary>Always false; a number literal is not a qualified identifier.</summary>
    public bool IsQualifiedIdentifier => false;

    /// <summary>Always false; a number literal is not a list.</summary>
    public bool IsList => false;

    /// <summary>Always false; a number literal is not a named list.</summary>
    public bool IsNamedList => false;

    /// <summary>Always false; a number literal is not a nameless list.</summary>
    public bool IsNamelessList => false;

    /// <summary>Always false; a number literal is not a dictionary.</summary>
    public bool IsDictionary => false;

    /// <summary>Always false; a number literal is not a named dictionary.</summary>
    public bool IsNamedDictionary => false;

    /// <summary>Always false; a number literal is not a nameless dictionary.</summary>
    public bool IsNamelessDictionary => false;


    /// <summary>
    /// Initializes the literal from an int.
    /// </summary>
    /// <param name="number">The number value.</param>
    public TeLiteralNumber(int number)
    {
        Text = number.ToString();
    }

    /// <summary>
    /// Initializes the literal from a long.
    /// </summary>
    /// <param name="number">The number value.</param>
    public TeLiteralNumber(long number)
    {
        Text = number.ToString();
    }

    /// <summary>
    /// Initializes the literal from a float, rendered in general format using the invariant culture.
    /// </summary>
    /// <param name="number">The number value.</param>
    public TeLiteralNumber(float number)
    {
        Text = number.ToString("G", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Initializes the literal from a double, rendered in general format using the invariant culture.
    /// </summary>
    /// <param name="number">The number value.</param>
    public TeLiteralNumber(double number)
    {
        Text = number.ToString("G", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Initializes the literal from the number's text.
    /// </summary>
    /// <param name="number">The number text.</param>
    public TeLiteralNumber(string number)
    {
        Text = number;
    }


    /// <summary>
    /// Creates a copy of this literal.
    /// </summary>
    /// <returns>The copied literal.</returns>
    public ITextExpression CreateCopy()
    {
        return new TeLiteralNumber(Text);
    }

    /// <summary>Returns the number's text.</summary>
    public override string ToString()
    {
        return Text;
    }
}