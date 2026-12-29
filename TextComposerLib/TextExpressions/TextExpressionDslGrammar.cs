using Irony.Parsing;

namespace TextComposerLib.TextExpressions;

/// <summary>
/// The parse-tree node names used by <see cref="TextExpressionDslGrammar"/> when recognizing text expressions.
/// </summary>
internal static class TextExpressionDslParseNodeNames
{
    /// <summary>Node name of a double-quoted string literal terminal.</summary>
    public const string DqString = "DQString";

    /// <summary>Node name of a single-quoted string literal terminal.</summary>
    public const string SqString = "SQString";

    /// <summary>Node name of an identifier terminal.</summary>
    public const string Identifier = "Identifier";

    /// <summary>Node name of a number literal terminal.</summary>
    public const string LiteralNumber = "LiteralNumber";

    /// <summary>Node name of the expression non-terminal (grammar root).</summary>
    public const string Expression = "Expression";

    /// <summary>Node name of a dot-qualified identifier non-terminal.</summary>
    public const string QualifiedIdentifier = "QualifiedIdentifier";

    /// <summary>Node name of the optional name preceding a list or dictionary.</summary>
    public const string ExpressionName = "ExpressionName";

    /// <summary>Node name of a list non-terminal.</summary>
    public const string List = "List";

    /// <summary>Node name of the comma-separated list arguments non-terminal.</summary>
    public const string ListArgs = "ListArgs";

    /// <summary>Node name of a dictionary non-terminal.</summary>
    public const string Dictionary = "Dictionary";

    /// <summary>Node name of the comma-separated dictionary arguments non-terminal.</summary>
    public const string DictionaryArgs = "DictionaryArgs";

    /// <summary>Node name of a single "name : expression" dictionary argument.</summary>
    public const string DictionaryArg = "DictionaryArg";
}

/// <summary>
/// The Irony grammar defining the text-expression DSL: string literals, numbers, (qualified) identifiers,
/// and named/nameless lists "[...]" and dictionaries "{key : value, ...}".
/// </summary>
internal sealed class TextExpressionDslGrammar : Grammar
{
    /// <summary>
    /// Initializes the grammar terminals, non-terminals, and rules for the text-expression DSL.
    /// </summary>
    public TextExpressionDslGrammar()
    {
        #region Terminals

        //Double quoted string
        var dqString = new StringLiteral(TextExpressionDslParseNodeNames.DqString, "\"", StringOptions.AllowsAllEscapes);
        dqString.AddPrefix("@", StringOptions.NoEscapes | StringOptions.AllowsLineBreak | StringOptions.AllowsDoubledQuote);

        //Single quoted string
        var sqString = new StringLiteral(TextExpressionDslParseNodeNames.SqString, "'", StringOptions.AllowsAllEscapes);
        sqString.AddPrefix("@", StringOptions.NoEscapes | StringOptions.AllowsLineBreak | StringOptions.AllowsDoubledQuote);

        var identifier = new IdentifierTerminal(TextExpressionDslParseNodeNames.Identifier);

        var literalNumber = new NumberLiteral(TextExpressionDslParseNodeNames.LiteralNumber, NumberOptions.AllowSign);

        var punctColon = ToTerm(":");
        var punctDot = ToTerm(".");
        var punctComma = ToTerm(",");
        var punctLsb = ToTerm("[");
        var punctRsb = ToTerm("]");
        var punctLcb = ToTerm("{");
        var punctRcb = ToTerm("}");

        #endregion

        #region Non-Terminals

        var ntExpression = new NonTerminal(TextExpressionDslParseNodeNames.Expression);

        var ntQualifiedIdentifier = new NonTerminal(TextExpressionDslParseNodeNames.QualifiedIdentifier);

        var ntExpressionName = new NonTerminal(TextExpressionDslParseNodeNames.ExpressionName);

        var ntList = new NonTerminal(TextExpressionDslParseNodeNames.List);

        var ntListArgs = new NonTerminal(TextExpressionDslParseNodeNames.ListArgs);

        var ntDictionary = new NonTerminal(TextExpressionDslParseNodeNames.Dictionary);

        var ntDictionaryArgs = new NonTerminal(TextExpressionDslParseNodeNames.DictionaryArgs);

        var ntDictionaryArg = new NonTerminal(TextExpressionDslParseNodeNames.DictionaryArg);

        #endregion

        #region Rules

        //Set root of grammar
        Root = ntExpression;

        ntExpression.Rule =
            ntQualifiedIdentifier | dqString | sqString | literalNumber | ntList | ntDictionary;

        ntQualifiedIdentifier.Rule =
            MakePlusRule(ntQualifiedIdentifier, punctDot, identifier);

        ntList.Rule =
            ntExpressionName + punctLsb + ntListArgs + punctRsb;

        ntExpressionName.Rule =
            Empty | ntQualifiedIdentifier;

        ntListArgs.Rule =
            MakeStarRule(ntListArgs, punctComma, ntExpression);

        ntDictionary.Rule =
            ntExpressionName + punctLcb + ntDictionaryArgs + punctRcb;

        ntDictionaryArgs.Rule =
            MakeStarRule(ntDictionaryArgs, punctComma, ntDictionaryArg);

        ntDictionaryArg.Rule =
            ntQualifiedIdentifier + punctColon + ntExpression;

        #endregion

        #region Configuration

        RegisterBracePair("[", "]");
        RegisterBracePair("{", "}");

        MarkPunctuation(
            punctColon,
            punctDot,
            punctComma,
            punctLsb,
            punctRsb,
            punctLcb,
            punctRcb
        );

        #endregion
    }
}