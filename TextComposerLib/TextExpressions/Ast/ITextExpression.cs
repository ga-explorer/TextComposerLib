namespace TextComposerLib.TextExpressions.Ast;

/// <summary>
/// A node of the text-expression AST: a literal number, a literal string, an identifier, a list, or a dictionary of expressions.
/// </summary>
public interface ITextExpression
{
    /// <summary>The expression rendered as text in the DSL concrete syntax.</summary>
    string Text { get; }

    /// <summary>The expression's <see cref="Text"/> quoted as a string literal.</summary>
    string TextLiteral { get; }


    /// <summary>True when this expression is a simple (leaf) expression.</summary>
    bool IsSimple { get; }

    /// <summary>True when this expression is a composite (list or dictionary) expression.</summary>
    bool IsComposite { get; }

    /// <summary>True when this expression is a literal number or string.</summary>
    bool IsLiteral { get; }

    /// <summary>True when this expression is a literal number.</summary>
    bool IsLiteralNumber { get; }

    /// <summary>True when this expression is a literal string.</summary>
    bool IsLiteralString { get; }

    /// <summary>True when this expression is an identifier.</summary>
    bool IsIdentifier { get; }

    /// <summary>True when this expression is a single (non-qualified) identifier.</summary>
    bool IsSingleIdentifier { get; }

    /// <summary>True when this expression is a dot-qualified identifier.</summary>
    bool IsQualifiedIdentifier { get; }

    /// <summary>True when this expression is a list.</summary>
    bool IsList { get; }

    /// <summary>True when this expression is a named list (e.g. "name[...]").</summary>
    bool IsNamedList { get; }

    /// <summary>True when this expression is a nameless list (e.g. "[...]").</summary>
    bool IsNamelessList { get; }

    /// <summary>True when this expression is a dictionary.</summary>
    bool IsDictionary { get; }

    /// <summary>True when this expression is a named dictionary (e.g. "name{...}").</summary>
    bool IsNamedDictionary { get; }

    /// <summary>True when this expression is a nameless dictionary (e.g. "{...}").</summary>
    bool IsNamelessDictionary { get; }


    /// <summary>
    /// Creates a deep copy of this expression.
    /// </summary>
    /// <returns>A copy of this expression.</returns>
    ITextExpression CreateCopy();
}