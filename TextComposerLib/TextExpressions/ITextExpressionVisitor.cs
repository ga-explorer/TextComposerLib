using TextComposerLib.TextExpressions.Ast;

namespace TextComposerLib.TextExpressions;

/// <summary>
/// Visitor over the text-expression AST, with a callback per node kind.
/// </summary>
public interface ITextExpressionVisitor
{
    /// <summary>Visits a literal number expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    void Visit(TeLiteralNumber textExpr);

    /// <summary>Visits a literal string expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    void Visit(TeLiteralString textExpr);

    /// <summary>Visits an identifier expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    void Visit(TeIdentifier textExpr);

    /// <summary>Visits a list expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    void Visit(TeList textExpr);

    /// <summary>Visits a dictionary expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    void Visit(TeDictionary textExpr);

    /// <summary>Visits any simple expression not matched by a more specific overload.</summary>
    /// <param name="textExpr">The visited expression.</param>
    void Visit(ISimpleTextExpression textExpr);

    /// <summary>Visits any composite expression not matched by a more specific overload.</summary>
    /// <param name="textExpr">The visited expression.</param>
    void Visit(ICompositeTextExpression textExpr);

    /// <summary>Visits any expression not matched by a more specific overload.</summary>
    /// <param name="textExpr">The visited expression.</param>
    void Visit(ITextExpression textExpr);
}

/// <summary>
/// Visitor over the text-expression AST that produces a value of type <typeparamref name="T"/> for each node kind.
/// </summary>
/// <typeparam name="T">The result type produced by the visitor.</typeparam>
public interface ITextExpressionVisitor<out T>
{
    /// <summary>Visits a literal number expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    /// <returns>The visitor's result.</returns>
    T Visit(TeLiteralNumber textExpr);

    /// <summary>Visits a literal string expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    /// <returns>The visitor's result.</returns>
    T Visit(TeLiteralString textExpr);

    /// <summary>Visits an identifier expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    /// <returns>The visitor's result.</returns>
    T Visit(TeIdentifier textExpr);

    /// <summary>Visits a list expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    /// <returns>The visitor's result.</returns>
    T Visit(TeList textExpr);

    /// <summary>Visits a dictionary expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    /// <returns>The visitor's result.</returns>
    T Visit(TeDictionary textExpr);

    /// <summary>Visits any simple expression not matched by a more specific overload.</summary>
    /// <param name="textExpr">The visited expression.</param>
    /// <returns>The visitor's result.</returns>
    T Visit(ISimpleTextExpression textExpr);

    /// <summary>Visits any composite expression not matched by a more specific overload.</summary>
    /// <param name="textExpr">The visited expression.</param>
    /// <returns>The visitor's result.</returns>
    T Visit(ICompositeTextExpression textExpr);

    /// <summary>Visits any expression not matched by a more specific overload.</summary>
    /// <param name="textExpr">The visited expression.</param>
    /// <returns>The visitor's result.</returns>
    T Visit(ITextExpression textExpr);
}