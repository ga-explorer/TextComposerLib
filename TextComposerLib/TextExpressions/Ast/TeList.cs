using TextComposerLib.Text;

namespace TextComposerLib.TextExpressions.Ast;

/// <summary>
/// A list text expression: an optional name followed by a "[item1, item2, ...]" collection of child expressions.
/// </summary>
public sealed class TeList : List<ITextExpression>, ICompositeTextExpression
{
    /// <summary>The name identifier of this list, or null when nameless.</summary>
    public TeIdentifier? Name { get; set; }

    /// <summary>True when this list carries a non-empty name.</summary>
    public bool IsNamed => IsNamedList;

    /// <summary>True when this list has no name.</summary>
    public bool IsNameless => IsNamelessList;

    /// <summary>The child expressions held as list items.</summary>
    public IEnumerable<ITextExpression> ChildExpressions => this;

    /// <summary>The list rendered in DSL concrete syntax, e.g. "name[item1, item2]" or "[item1, item2]".</summary>
    public string Text => IsNamed
        ? Name + this.Concatenate(", ", "[", "]")
        : this.Concatenate(", ", "[", "]");

    /// <summary>The list's <see cref="Text"/> quoted as a string literal.</summary>
    public string TextLiteral => Text.ValueToQuotedLiteral();

    /// <summary>Always false; a list is a composite expression.</summary>
    public bool IsSimple => false;

    /// <summary>Always true; a list is a composite expression.</summary>
    public bool IsComposite => true;

    /// <summary>Always false; a list is not a literal.</summary>
    public bool IsLiteral => false;

    /// <summary>Always false; a list is not a number literal.</summary>
    public bool IsLiteralNumber => false;

    /// <summary>Always false; a list is not a string literal.</summary>
    public bool IsLiteralString => false;

    /// <summary>Always false; a list is not an identifier.</summary>
    public bool IsIdentifier => false;

    /// <summary>Always false; a list is not a single identifier.</summary>
    public bool IsSingleIdentifier => false;

    /// <summary>Always false; a list is not a qualified identifier.</summary>
    public bool IsQualifiedIdentifier => false;

    /// <summary>Always true.</summary>
    public bool IsList => true;

    /// <summary>True when a name is set and it is non-empty.</summary>
    public bool IsNamedList => Name is not null && Name.HasName;

    /// <summary>True when no name is set or the name is empty.</summary>
    public bool IsNamelessList => IsNamedList == false;

    /// <summary>Always false; a list is not a dictionary.</summary>
    public bool IsDictionary => false;

    /// <summary>Always false; a list is not a named dictionary.</summary>
    public bool IsNamedDictionary => false;

    /// <summary>Always false; a list is not a nameless dictionary.</summary>
    public bool IsNamelessDictionary => false;


    /// <summary>
    /// Creates a deep copy of this list, copying each child expression.
    /// </summary>
    /// <returns>The copied list expression.</returns>
    public ITextExpression CreateCopy()
    {
        var newList = new TeList { Name = Name };

        newList.AddRange(this.Select(t => t.CreateCopy()));

        return newList;
    }

    /// <summary>Returns the list's <see cref="Text"/>.</summary>
    public override string ToString()
    {
        return Text;
    }
}