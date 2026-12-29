namespace TextComposerLib.Code.JavaScript;

/// <summary>
/// A JavaScript number value. May be a numeric literal, a variable reference, or raw JavaScript text code.
/// </summary>
public sealed class JsNumber :
    JsPrimitiveType
{
    /// <summary>
    /// A <see cref="JsTypeConstructor"/> representing a numeric literal.
    /// </summary>
    public sealed class JsTypeCodeSourceNumber :
        JsTypeConstructor
    {
        /// <summary>
        /// The numeric literal value.
        /// </summary>
        public double LiteralValue { get; }


        /// <summary>
        /// Initializes the source with the given numeric literal value.
        /// </summary>
        /// <param name="literalValue">The numeric literal value.</param>
        internal JsTypeCodeSourceNumber(double literalValue)
        {
            LiteralValue = literalValue;
        }


        /// <summary>
        /// Returns the JavaScript literal text: "NaN", "Infinity", "- Infinity", or the value in general ("G") format.
        /// </summary>
        /// <returns>The JavaScript source text of the literal.</returns>
        public override string GetJsCode()
        {
            if (double.IsNaN(LiteralValue))
                return "NaN";

            if (double.IsPositiveInfinity(LiteralValue))
                return "Infinity";

            if (double.IsNegativeInfinity(LiteralValue))
                return "- Infinity";

            return LiteralValue.ToString("G");
        }
    }


    /// <summary>
    /// Implicitly converts a string into a <see cref="JsNumber"/>. Recognizes "Infinity", "- Infinity", "-Infinity" and "NaN";
    /// parses numeric text as a literal; otherwise treats the string as raw JavaScript text code.
    /// </summary>
    /// <param name="jsTextCode">The text to convert.</param>
    public static implicit operator JsNumber(string jsTextCode)
    {
        if (jsTextCode == "Infinity")
            return new JsNumber(double.PositiveInfinity);

        if (jsTextCode == "- Infinity")
            return new JsNumber(double.NegativeInfinity);

        if (jsTextCode == "-Infinity")
            return new JsNumber(double.NegativeInfinity);

        if (jsTextCode == "NaN")
            return new JsNumber(double.NaN);

        return double.TryParse(jsTextCode, out var number) 
            ? new JsNumber(number)
            : new JsNumber(new JsTextCodeConstructor(jsTextCode));
    }

    /// <summary>
    /// Implicitly converts the number into its emitted JavaScript source code.
    /// </summary>
    public static implicit operator string(JsNumber value)
    {
        return value.GetJsCode();
    }

    /// <summary>
    /// Implicitly converts a double into a <see cref="JsNumber"/> literal.
    /// </summary>
    /// <param name="value">The numeric literal value.</param>
    public static implicit operator JsNumber(double value)
    {
        return new JsNumber(value);
    }


    private readonly JsNumber? _jsVariableValue;

    /// <summary>
    /// The value assigned to the variable when this number is a variable reference (null when the variable carries
    /// no value); otherwise this instance itself.
    /// </summary>
    public JsNumber? JsValue
        => TypeConstructor.IsVariable ? _jsVariableValue : this;

    /// <summary>
    /// The numeric literal value when this number is a literal; otherwise null.
    /// </summary>
    public double? CsValue
        => TypeConstructor is JsTypeCodeSourceNumber booleanSource
            ? booleanSource.LiteralValue : null;

    /// <summary>
    /// True when this number is a variable reference carrying an assigned value.
    /// </summary>
    public override bool IsVariableWithValue
        => TypeConstructor.IsVariable && _jsVariableValue is not null;

    /// <summary>
    /// True when this number is a variable reference with no assigned value.
    /// </summary>
    public override bool IsVariableWithNoValue
        => TypeConstructor.IsVariable && _jsVariableValue is null;


    /// <summary>
    /// Initializes a <see cref="JsNumber"/> from the given constructor, optionally carrying the value assigned to the variable.
    /// </summary>
    /// <param name="jsCodeSource">The constructor supplying the JavaScript code.</param>
    /// <param name="jsVariableValue">The value assigned to the variable, if any.</param>
    internal JsNumber(JsTypeConstructor jsCodeSource, JsNumber? jsVariableValue = null)
        : base(jsCodeSource)
    {
        if (!(jsCodeSource.IsVariable || jsCodeSource.IsTextCode))
            return;

        _jsVariableValue = jsVariableValue;
    }

    /// <summary>
    /// Initializes a numeric literal.
    /// </summary>
    /// <param name="value">The numeric literal value.</param>
    public JsNumber(double value)
        : base(new JsTypeCodeSourceNumber(value))
    {
    }


    /// <summary>
    /// Returns the equivalent C# source expression: double.NaN, double.PositiveInfinity, double.NegativeInfinity, or the value in general ("G") format.
    /// </summary>
    /// <returns>The C# source text of the value.</returns>
    public override string GetCsCode()
    {
        if (TypeConstructor is not JsTypeCodeSourceNumber numberSource) 
            return TypeConstructor.GetJsCode().ValueToQuotedLiteral();
            
        var literalValue = numberSource.LiteralValue;

        if (double.IsNaN(literalValue))
            return "double.NaN";

        if (double.IsPositiveInfinity(literalValue))
            return "double.PositiveInfinity";

        if (double.IsNegativeInfinity(literalValue))
            return "double.NegativeInfinity";

        return literalValue.ToString("G");
    }
}