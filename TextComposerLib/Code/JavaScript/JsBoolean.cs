namespace TextComposerLib.Code.JavaScript;

/// <summary>
/// A JavaScript boolean value. May be a boolean literal, a variable reference, or raw JavaScript text code.
/// </summary>
public class JsBoolean :
    JsPrimitiveType
{
    /// <summary>
    /// A <see cref="JsTypeConstructor"/> representing a boolean literal.
    /// </summary>
    public sealed class JsBooleanConstructor :
        JsTypeConstructor
    {
        /// <summary>
        /// The boolean literal value.
        /// </summary>
        public bool LiteralValue { get; }


        /// <summary>
        /// Initializes the source with the given boolean literal value.
        /// </summary>
        /// <param name="literalValue">The boolean literal value.</param>
        internal JsBooleanConstructor(bool literalValue)
        {
            LiteralValue = literalValue;
        }


        /// <summary>
        /// Returns the JavaScript literal text "true" or "false".
        /// </summary>
        /// <returns>The JavaScript source text of the literal.</returns>
        public override string GetJsCode()
        {
            return LiteralValue ? "true" : "false";
        }

        /// <summary>
        /// Returns the JavaScript literal text "true" or "false".
        /// </summary>
        public override string ToString()
        {
            return LiteralValue ? "true" : "false";
        }
    }


    /// <summary>
    /// Implicitly converts a string into a <see cref="JsBoolean"/>. Recognizes "true" and "false" (case-insensitive);
    /// otherwise treats the string as raw JavaScript text code.
    /// </summary>
    /// <param name="jsTextCode">The text to convert.</param>
    public static implicit operator JsBoolean(string jsTextCode)
    {
        return jsTextCode.ToLower() switch
        {
            "true" => new JsBoolean(true),
            "false" => new JsBoolean(false),
            _ => new JsBoolean(new JsTextCodeConstructor(jsTextCode))
        };
    }

    /// <summary>
    /// Implicitly converts the boolean into its emitted JavaScript source code.
    /// </summary>
    public static implicit operator string(JsBoolean value)
    {
        return value.GetJsCode();
    }

    /// <summary>
    /// Implicitly converts a .NET bool into a <see cref="JsBoolean"/> literal.
    /// </summary>
    /// <param name="value">The boolean literal value.</param>
    public static implicit operator JsBoolean(bool value)
    {
        return new JsBoolean(value);
    }


    private readonly JsBoolean? _jsVariableValue;

    /// <summary>
    /// The value assigned to the variable when this boolean is a variable reference (null when the variable carries
    /// no value); otherwise this instance itself.
    /// </summary>
    public JsBoolean? JsValue
        => TypeConstructor.IsVariable ? _jsVariableValue : this;

    /// <summary>
    /// The boolean literal value when this is a literal; otherwise null.
    /// </summary>
    public bool? CsValue
        => TypeConstructor is JsBooleanConstructor booleanSource
            ? booleanSource.LiteralValue : null;

    /// <summary>
    /// True when this boolean is a variable reference carrying an assigned value.
    /// </summary>
    public override bool IsVariableWithValue
        => TypeConstructor.IsVariable && _jsVariableValue is not null;

    /// <summary>
    /// True when this boolean is a variable reference with no assigned value.
    /// </summary>
    public override bool IsVariableWithNoValue
        => TypeConstructor.IsVariable && _jsVariableValue is null;


    /// <summary>
    /// Initializes a <see cref="JsBoolean"/> from the given constructor, optionally carrying the value assigned to the variable.
    /// </summary>
    /// <param name="jsCodeSource">The constructor supplying the JavaScript code.</param>
    /// <param name="jsVariableValue">The value assigned to the variable, if any.</param>
    internal JsBoolean(JsTypeConstructor jsCodeSource, JsBoolean? jsVariableValue = null)
        : base(jsCodeSource)
    {
        if (!(jsCodeSource.IsVariable || jsCodeSource.IsTextCode))
            return;

        _jsVariableValue = jsVariableValue;
    }

    /// <summary>
    /// Initializes a boolean literal.
    /// </summary>
    /// <param name="value">The boolean literal value.</param>
    public JsBoolean(bool value)
        : base(new JsBooleanConstructor(value))
    {
    }


    /// <summary>
    /// Returns the equivalent C# literal expression "true" or "false".
    /// </summary>
    /// <returns>The C# source text of the value.</returns>
    public override string GetCsCode()
    {
        if (TypeConstructor is not JsBooleanConstructor booleanSource) 
            return TypeConstructor.GetJsCode().ValueToQuotedLiteral();
            
        return booleanSource.LiteralValue ? "true" : "false";
    }
}