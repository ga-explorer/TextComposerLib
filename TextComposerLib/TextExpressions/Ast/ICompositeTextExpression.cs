namespace TextComposerLib.TextExpressions.Ast;

/// <summary>
/// A composite text expression (a list or a dictionary) that may carry a name and contains child expressions.
/// </summary>
public interface ICompositeTextExpression : ITextExpression
{
    /// <summary>The name identifier of this expression, or null when nameless.</summary>
    TeIdentifier? Name { get; }

    /// <summary>True when this expression carries a non-empty name.</summary>
    bool IsNamed { get; }

    /// <summary>True when this expression has no name.</summary>
    bool IsNameless { get; }

    /// <summary>The child expressions contained in this composite expression.</summary>
    IEnumerable<ITextExpression> ChildExpressions { get; }
}