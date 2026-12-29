namespace TextComposerLib.Code.JavaScript;

/// <summary>
/// A JavaScript value represented by raw, unvalidated JavaScript source text.
/// </summary>
public sealed class JsTextCode :
    JsType
{
    /// <summary>
    /// Implicitly converts a string of raw JavaScript code into a <see cref="JsTextCode"/>.
    /// </summary>
    /// <param name="jsTextCode">Raw JavaScript source text.</param>
    public static implicit operator JsTextCode(string jsTextCode)
    {
        return new JsTextCode(jsTextCode);
    }

    /// <summary>
    /// Implicitly converts the value into its emitted JavaScript source code.
    /// </summary>
    public static implicit operator string(JsTextCode value)
    {
        return value.GetJsCode();
    }

        
    private readonly JsTextCode? _jsVariableValue;

    /// <summary>
    /// The value assigned to the variable when this text code is a variable reference (null when the variable
    /// carries no value); otherwise this instance itself.
    /// </summary>
    public JsTextCode? JsValue
        => TypeConstructor.IsVariable ? _jsVariableValue : this;

    /// <summary>
    /// The emitted JavaScript code quoted as a C# string literal.
    /// </summary>
    public string CsValue
        => TypeConstructor.GetJsCode().ValueToQuotedLiteral();

    /// <summary>
    /// True when this text code is a variable reference carrying an assigned value.
    /// </summary>
    public override bool IsVariableWithValue
        => TypeConstructor.IsVariable && _jsVariableValue is not null;

    /// <summary>
    /// True when this text code is a variable reference with no assigned value.
    /// </summary>
    public override bool IsVariableWithNoValue
        => TypeConstructor.IsVariable && _jsVariableValue is null;


    /// <summary>
    /// Initializes a <see cref="JsTextCode"/> from the given constructor, which must be a variable or text-code constructor.
    /// </summary>
    /// <param name="jsCodeSource">The constructor supplying the JavaScript code.</param>
    /// <param name="jsVariableValue">The value assigned to the variable, if any.</param>
    internal JsTextCode(JsTypeConstructor jsCodeSource, JsTextCode? jsVariableValue = null)
        : base(jsCodeSource)
    {
        if (!(jsCodeSource.IsVariable || jsCodeSource.IsTextCode))
            throw new InvalidOperationException();

        _jsVariableValue = jsVariableValue;
    }

    /// <summary>
    /// Initializes the value from raw JavaScript source text.
    /// </summary>
    /// <param name="jsTextCode">Raw JavaScript source text.</param>
    public JsTextCode(string jsTextCode)
        : base(new JsTextCodeConstructor(jsTextCode))
    {
    }
}