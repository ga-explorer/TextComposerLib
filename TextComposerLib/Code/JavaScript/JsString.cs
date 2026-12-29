namespace TextComposerLib.Code.JavaScript;

/// <summary>
/// A JavaScript string value. May be a string literal, a variable reference, or raw JavaScript text code.
/// </summary>
public class JsString :
    JsPrimitiveType
{
    /// <summary>
    /// A <see cref="JsTypeConstructor"/> representing a string literal.
    /// </summary>
    public sealed class JsTypeCodeSourceString :
        JsTypeConstructor
    {
        /// <summary>
        /// The unescaped string literal value.
        /// </summary>
        public string LiteralValue { get; }


        /// <summary>
        /// Initializes the source with the given string literal value.
        /// </summary>
        /// <param name="literalValue">The unescaped string literal value.</param>
        internal JsTypeCodeSourceString(string literalValue)
        {
            LiteralValue = literalValue;
        }


        /// <summary>
        /// Returns the JavaScript source text of the literal, quoted and escaped (with "\?" sequences unescaped back to "?").
        /// </summary>
        /// <returns>The quoted JavaScript string literal.</returns>
        public override string GetJsCode()
        {
            return LiteralValue.ValueToQuotedLiteral().Replace(@"\?", @"?");
        }

        /// <summary>
        /// Returns the JavaScript source text of the literal.
        /// </summary>
        public override string ToString()
        {
            return GetJsCode();
        }
    }


    /// <summary>
    /// Implicitly converts the string into its emitted JavaScript source code.
    /// </summary>
    public static implicit operator string(JsString value)
    {
        return value.GetJsCode();
    }

    /// <summary>
    /// Implicitly converts a .NET string into a <see cref="JsString"/> literal.
    /// </summary>
    /// <param name="value">The unescaped string literal value.</param>
    public static implicit operator JsString(string value)
    {
        return new JsString(value);
    }


    private readonly JsString? _jsVariableValue;

    /// <summary>
    /// The value assigned to the variable when this string is a variable reference (null when the variable carries
    /// no value); otherwise this instance itself.
    /// </summary>
    public JsString? JsValue
        => TypeConstructor.IsVariable ? _jsVariableValue : this;

    /// <summary>
    /// The unescaped literal value when this string is a literal; otherwise null.
    /// </summary>
    public string? CsValue
        => TypeConstructor is JsTypeCodeSourceString stringSource
            ? stringSource.LiteralValue : null;

    /// <summary>
    /// True when this string is a variable reference carrying an assigned value.
    /// </summary>
    public override bool IsVariableWithValue
        => TypeConstructor.IsVariable && _jsVariableValue is not null;

    /// <summary>
    /// True when this string is a variable reference with no assigned value.
    /// </summary>
    public override bool IsVariableWithNoValue
        => TypeConstructor.IsVariable && _jsVariableValue is null;


    /// <summary>
    /// Initializes a <see cref="JsString"/> from the given constructor, optionally carrying the value assigned to the variable.
    /// </summary>
    /// <param name="jsTypeConstructor">The constructor supplying the JavaScript code.</param>
    /// <param name="jsVariableValue">The value assigned to the variable, if any.</param>
    internal JsString(JsTypeConstructor jsTypeConstructor, JsString? jsVariableValue = null)
        : base(jsTypeConstructor)
    {
        if (!(jsTypeConstructor.IsVariable || jsTypeConstructor.IsTextCode))
            return;

        _jsVariableValue = jsVariableValue;
    }

    /// <summary>
    /// Initializes a string literal.
    /// </summary>
    /// <param name="value">The unescaped string literal value.</param>
    public JsString(string value)
        : base(new JsTypeCodeSourceString(value))
    {
    }


    /// <summary>
    /// Returns the equivalent C# string literal expression (quoted and escaped).
    /// </summary>
    /// <returns>The C# source text of the value.</returns>
    public override string GetCsCode()
    {
        if (TypeConstructor is not JsTypeCodeSourceString stringSource) 
            return TypeConstructor.GetJsCode().ValueToQuotedLiteral();
            
        return stringSource.LiteralValue.ValueToQuotedLiteral().Replace(@"\?", @"?");
    }
}