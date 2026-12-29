using System.Text;

namespace TextComposerLib.TextExpressions.Ast;

/// <summary>
/// A dictionary text expression: an optional name followed by a "{key : value, ...}" collection of named child expressions.
/// </summary>
public sealed class TeDictionary : Dictionary<string, ITextExpression>, ICompositeTextExpression
{
    /// <summary>The name identifier of this dictionary, or null when nameless.</summary>
    public TeIdentifier? Name { get; set; }

    /// <summary>True when this dictionary carries a non-empty name.</summary>
    public bool IsNamed => IsNamedDictionary;

    /// <summary>True when this dictionary has no name.</summary>
    public bool IsNameless => IsNamelessDictionary;

    /// <summary>The child expressions held as dictionary values.</summary>
    public IEnumerable<ITextExpression> ChildExpressions => Values;

    /// <summary>The dictionary rendered in DSL concrete syntax, e.g. "name{key1 : value1, key2 : value2}".</summary>
    public string Text
    {
        get
        {
            var s = new StringBuilder();

            if (IsNamed) s.Append(Name);

            s.Append("{");

            var flag = false;
            foreach (var pair in this)
            {
                if (flag) s.Append(", ");
                else flag = true;

                s.Append(pair.Key ?? string.Empty)
                    .Append(" : ")
                    .Append(ReferenceEquals(pair.Value, null) ? string.Empty : pair.Value.ToString());
            }

            s.Append("}");

            return s.ToString();
        }
    }

    /// <summary>The dictionary's <see cref="Text"/> quoted as a string literal.</summary>
    public string TextLiteral => Text.ValueToQuotedLiteral();

    /// <summary>Always false; a dictionary is a composite expression.</summary>
    public bool IsSimple => false;

    /// <summary>Always true; a dictionary is a composite expression.</summary>
    public bool IsComposite => true;

    /// <summary>Always false; a dictionary is not a literal.</summary>
    public bool IsLiteral => false;

    /// <summary>Always false; a dictionary is not a number literal.</summary>
    public bool IsLiteralNumber => false;

    /// <summary>Always false; a dictionary is not a string literal.</summary>
    public bool IsLiteralString => false;

    /// <summary>Always false; a dictionary is not an identifier.</summary>
    public bool IsIdentifier => false;

    /// <summary>Always false; a dictionary is not a single identifier.</summary>
    public bool IsSingleIdentifier => false;

    /// <summary>Always false; a dictionary is not a qualified identifier.</summary>
    public bool IsQualifiedIdentifier => false;

    /// <summary>Always false; a dictionary is not a list.</summary>
    public bool IsList => false;

    /// <summary>Always false; a dictionary is not a named list.</summary>
    public bool IsNamedList => false;

    /// <summary>Always false; a dictionary is not a nameless list.</summary>
    public bool IsNamelessList => false;

    /// <summary>Always true.</summary>
    public bool IsDictionary => true;

    /// <summary>True when a name is set and it is non-empty.</summary>
    public bool IsNamedDictionary => Name is not null && Name.HasName;

    /// <summary>True when no name is set or the name is empty.</summary>
    public bool IsNamelessDictionary => ReferenceEquals(Name, null) || Name.HasName == false;


    /// <summary>
    /// Creates a deep copy of this dictionary, copying each child expression.
    /// </summary>
    /// <returns>The copied dictionary expression.</returns>
    public ITextExpression CreateCopy()
    {
        var newDict = new TeDictionary() { Name = Name };

        foreach (var pair in this)
            newDict.Add(pair.Key, pair.Value.CreateCopy());

        return newDict;
    }

    /// <summary>Returns the dictionary's <see cref="Text"/>.</summary>
    public override string ToString()
    {
        return Text;
    }
}