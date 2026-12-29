using TextComposerLib.TextExpressions.Ast;

namespace TextComposerLib.TextExpressions;

/// <summary>
/// Base class for text-expression AST visitors without a result value. Concrete visitors implement the
/// typed <see cref="Visit(TeLiteralNumber)"/>-style overloads; the non-specific overloads dispatch by runtime type.
/// </summary>
public abstract class TextExpressionVisitor : ITextExpressionVisitor
{
    /// <summary>When overridden, visits a literal number expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    public abstract void Visit(TeLiteralNumber textExpr);

    /// <summary>When overridden, visits a literal string expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    public abstract void Visit(TeLiteralString textExpr);

    /// <summary>When overridden, visits an identifier expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    public abstract void Visit(TeIdentifier textExpr);

    /// <summary>When overridden, visits a list expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    public abstract void Visit(TeList textExpr);

    /// <summary>When overridden, visits a dictionary expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    public abstract void Visit(TeDictionary textExpr);

    /// <summary>Dispatches a simple expression to its concrete-type overload.</summary>
    /// <param name="textExpr">The visited expression.</param>
    public virtual void Visit(ISimpleTextExpression textExpr)
    {
        if (ReferenceEquals(textExpr, null)) return;

        var textExprNumber = textExpr as TeLiteralNumber;

        if (ReferenceEquals(textExprNumber, null) == false)
        {
            Visit(textExprNumber);
            return;
        }

        var textExprString = textExpr as TeLiteralString;

        if (ReferenceEquals(textExprString, null) == false)
        {
            Visit(textExprString);
            return;
        }

        var textExprIdentifier = textExpr as TeIdentifier;

        if (ReferenceEquals(textExprIdentifier, null) == false)
            Visit(textExprIdentifier);
    }

    /// <summary>Dispatches a composite expression to its concrete-type overload.</summary>
    /// <param name="textExpr">The visited expression.</param>
    public virtual void Visit(ICompositeTextExpression textExpr)
    {
        if (ReferenceEquals(textExpr, null)) return;

        var textExprList = textExpr as TeList;

        if (ReferenceEquals(textExprList, null) == false)
        {
            Visit(textExprList);
            return;
        }

        var textExprDict = textExpr as TeDictionary;

        if (ReferenceEquals(textExprDict, null) == false)
            Visit(textExprDict);
    }

    /// <summary>Dispatches any expression to its concrete-type overload.</summary>
    /// <param name="textExpr">The visited expression.</param>
    public virtual void Visit(ITextExpression textExpr)
    {
        if (ReferenceEquals(textExpr, null)) return;

        var textExprNumber = textExpr as TeLiteralNumber;

        if (ReferenceEquals(textExprNumber, null) == false)
        {
            Visit(textExprNumber);
            return;
        }

        var textExprString = textExpr as TeLiteralString;

        if (ReferenceEquals(textExprString, null) == false)
        {
            Visit(textExprString);
            return;
        }

        var textExprIdentifier = textExpr as TeIdentifier;

        if (ReferenceEquals(textExprIdentifier, null) == false)
        {
            Visit(textExprIdentifier);
            return;
        }

        var textExprList = textExpr as TeList;

        if (ReferenceEquals(textExprList, null) == false)
        {
            Visit(textExprList);
            return;
        }

        var textExprDict = textExpr as TeDictionary;

        if (ReferenceEquals(textExprDict, null) == false)
            Visit(textExprDict);
    }
}

/// <summary>
/// Base class for text-expression AST visitors producing a result of type <typeparamref name="T"/>. Concrete visitors
/// implement the typed <see cref="Visit(TeLiteralNumber)"/>-style overloads; the non-specific overloads dispatch by runtime type.
/// </summary>
/// <typeparam name="T">The result type produced by the visitor.</typeparam>
public abstract class TextExpressionVisitor<T> : ITextExpressionVisitor<T>
{
    /// <summary>When overridden, visits a literal number expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    /// <returns>The visitor's result.</returns>
    public abstract T Visit(TeLiteralNumber textExpr);

    /// <summary>When overridden, visits a literal string expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    /// <returns>The visitor's result.</returns>
    public abstract T Visit(TeLiteralString textExpr);

    /// <summary>When overridden, visits an identifier expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    /// <returns>The visitor's result.</returns>
    public abstract T Visit(TeIdentifier textExpr);

    /// <summary>When overridden, visits a list expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    /// <returns>The visitor's result.</returns>
    public abstract T Visit(TeList textExpr);

    /// <summary>When overridden, visits a dictionary expression.</summary>
    /// <param name="textExpr">The visited expression.</param>
    /// <returns>The visitor's result.</returns>
    public abstract T Visit(TeDictionary textExpr);

    /// <summary>Dispatches a simple expression to its concrete-type overload.</summary>
    /// <param name="textExpr">The visited expression.</param>
    /// <returns>The visitor's result, or the default value when the type is unknown.</returns>
    public virtual T Visit(ISimpleTextExpression textExpr)
    {
        if (ReferenceEquals(textExpr, null)) return default!;

        var textExprNumber = textExpr as TeLiteralNumber;

        if (ReferenceEquals(textExprNumber, null) == false)
            return Visit(textExprNumber);

        var textExprString = textExpr as TeLiteralString;

        if (ReferenceEquals(textExprString, null) == false)
            return Visit(textExprString);

        var textExprIdentifier = textExpr as TeIdentifier;

        if (ReferenceEquals(textExprIdentifier, null) == false)
            return Visit(textExprIdentifier);

        return default!;
    }

    /// <summary>Dispatches a composite expression to its concrete-type overload.</summary>
    /// <param name="textExpr">The visited expression.</param>
    /// <returns>The visitor's result, or the default value when the type is unknown.</returns>
    public virtual T Visit(ICompositeTextExpression textExpr)
    {
        if (ReferenceEquals(textExpr, null)) return default!;

        var textExprList = textExpr as TeList;

        if (ReferenceEquals(textExprList, null) == false)
            return Visit(textExprList);

        var textExprDict = textExpr as TeDictionary;

        if (ReferenceEquals(textExprDict, null) == false)
            return Visit(textExprDict);

        return default!;
    }

    /// <summary>Dispatches any expression to its concrete-type overload.</summary>
    /// <param name="textExpr">The visited expression.</param>
    /// <returns>The visitor's result, or the default value when the type is unknown.</returns>
    public virtual T Visit(ITextExpression textExpr)
    {
        if (ReferenceEquals(textExpr, null)) return default!;

        var textExprNumber = textExpr as TeLiteralNumber;

        if (ReferenceEquals(textExprNumber, null) == false)
            return Visit(textExprNumber);

        var textExprString = textExpr as TeLiteralString;

        if (ReferenceEquals(textExprString, null) == false)
            return Visit(textExprString);

        var textExprIdentifier = textExpr as TeIdentifier;

        if (ReferenceEquals(textExprIdentifier, null) == false)
            return Visit(textExprIdentifier);

        var textExprList = textExpr as TeList;

        if (ReferenceEquals(textExprList, null) == false)
            return Visit(textExprList);

        var textExprDict = textExpr as TeDictionary;

        if (ReferenceEquals(textExprDict, null) == false)
            return Visit(textExprDict);

        return default!;
    }
}