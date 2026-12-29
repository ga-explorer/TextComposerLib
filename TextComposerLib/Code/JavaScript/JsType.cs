using System.Diagnostics.CodeAnalysis;
using TextComposerLib.Text;

namespace TextComposerLib.Code.JavaScript;

/// <summary>
/// Base class for all JavaScript type values composed by this library.
/// Each instance wraps a <see cref="JsTypeConstructor"/> that supplies the emitted JavaScript code (a literal, a variable reference, or raw text code).
/// </summary>
public abstract class JsType
{
    /// <summary>
    /// Implicitly converts a boolean literal into a <see cref="JsBoolean"/>.
    /// </summary>
    public static implicit operator JsType(bool literalValue)
    {
        return new JsBoolean(literalValue);
    }

    /// <summary>
    /// Implicitly converts a byte literal into a <see cref="JsNumber"/>.
    /// </summary>
    public static implicit operator JsType(byte literalValue)
    {
        return new JsNumber(literalValue);
    }

    /// <summary>
    /// Implicitly converts a short literal into a <see cref="JsNumber"/>.
    /// </summary>
    public static implicit operator JsType(short literalValue)
    {
        return new JsNumber(literalValue);
    }

    /// <summary>
    /// Implicitly converts an unsigned short literal into a <see cref="JsNumber"/>.
    /// </summary>
    public static implicit operator JsType(ushort literalValue)
    {
        return new JsNumber(literalValue);
    }

    /// <summary>
    /// Implicitly converts an int literal into a <see cref="JsNumber"/>.
    /// </summary>
    public static implicit operator JsType(int literalValue)
    {
        return new JsNumber(literalValue);
    }

    /// <summary>
    /// Implicitly converts an unsigned int literal into a <see cref="JsNumber"/>.
    /// </summary>
    public static implicit operator JsType(uint literalValue)
    {
        return new JsNumber(literalValue);
    }

    /// <summary>
    /// Implicitly converts a long literal into a <see cref="JsNumber"/>.
    /// </summary>
    public static implicit operator JsType(long literalValue)
    {
        return new JsNumber(literalValue);
    }

    /// <summary>
    /// Implicitly converts an unsigned long literal into a <see cref="JsNumber"/>.
    /// </summary>
    public static implicit operator JsType(ulong literalValue)
    {
        return new JsNumber(literalValue);
    }

    /// <summary>
    /// Implicitly converts a float literal into a <see cref="JsNumber"/>.
    /// </summary>
    public static implicit operator JsType(float literalValue)
    {
        return new JsNumber(literalValue);
    }

    /// <summary>
    /// Implicitly converts a double literal into a <see cref="JsNumber"/>.
    /// </summary>
    public static implicit operator JsType(double literalValue)
    {
        return new JsNumber(literalValue);
    }

    /// <summary>
    /// Implicitly converts a string of raw JavaScript code into a <see cref="JsTextCode"/>.
    /// </summary>
    /// <param name="jsTextCode">Raw JavaScript source text.</param>
    public static implicit operator JsType(string jsTextCode)
    {
        return new JsTextCode(jsTextCode);
    }

    /// <summary>
    /// Implicitly converts the type into its emitted JavaScript source code (same as <see cref="GetJsCode"/>).
    /// </summary>
    public static implicit operator string(JsType jsType)
    {
        return jsType.GetJsCode();
    }

    /// <summary>
    /// Implicitly converts a properties dictionary into a <see cref="JsObject"/> object literal.
    /// </summary>
    /// <param name="propertiesDictionary">Property name/value pairs of the object.</param>
    public static implicit operator JsType(Dictionary<string, JsType> propertiesDictionary)
    {
        return new JsObject(
            new JsObject.JsObjectConstructor(propertiesDictionary)
        );
    }


    /// <summary>
    /// The constructor that supplies the JavaScript code of this type.
    /// </summary>
    protected JsTypeConstructor TypeConstructor { get; }

    /// <summary>
    /// The name of the variable this type is bound to, or an empty string when this type is not a variable.
    /// </summary>
    public string VariableName
        => TypeConstructor.IsVariable 
            ? TypeConstructor.GetJsCode() : string.Empty;

    /// <summary>
    /// True when this type is a reference to a named JavaScript variable.
    /// </summary>
    public bool IsVariable
        => TypeConstructor.IsVariable;

    /// <summary>
    /// When overridden, returns true when this type is a variable that carries an assigned value.
    /// </summary>
    public abstract bool IsVariableWithValue { get; }

    /// <summary>
    /// When overridden, returns true when this type is a variable with no assigned value.
    /// </summary>
    public abstract bool IsVariableWithNoValue { get; }

    /// <summary>
    /// True when this type is raw JavaScript text code.
    /// </summary>
    public bool IsTextCode
        => TypeConstructor.IsTextCode;

    /// <summary>
    /// True when this type is a variable reference or raw text code.
    /// </summary>
    public bool IsVariableOrTextCode
        => TypeConstructor.IsVariable || TypeConstructor.IsTextCode;

    /// <summary>
    /// True when this type is a literal value built by a constructor (i.e. neither a variable nor raw text code).
    /// </summary>
    public bool IsConstructor
        => !(TypeConstructor.IsVariable || TypeConstructor.IsTextCode);


    /// <summary>
    /// Initializes the base type with the given constructor.
    /// </summary>
    /// <param name="typeConstructor">The constructor supplying the JavaScript code of this type.</param>
    protected JsType([NotNull] JsTypeConstructor typeConstructor)
    {
        TypeConstructor = typeConstructor;
    }


    /// <summary>
    /// Emits a standalone statement line calling the given method of this value on <see cref="JavaScriptCodeComposer.DefaultComposer"/>.
    /// </summary>
    /// <param name="methodName">Name of the JavaScript method to call.</param>
    /// <param name="argumentsList">Arguments passed to the method call.</param>
    protected void CallMethodVoid(string methodName, params JsType[] argumentsList)
    {
        JavaScriptCodeComposer.DefaultComposer.CodeLine(
            CallMethod(methodName, argumentsList)
        );
    }

    /// <summary>
    /// Returns a <see cref="JsNumber"/> bound to the result of calling the given method of this value.
    /// </summary>
    /// <param name="methodName">Name of the JavaScript method to call.</param>
    /// <param name="argumentsList">Arguments passed to the method call.</param>
    protected JsNumber CallMethodNumber(string methodName, params JsType[] argumentsList)
    {
        return CallMethod(methodName, argumentsList);
    }

    /// <summary>
    /// Returns the JavaScript source text of a call to the given method of this value with the given arguments.
    /// </summary>
    /// <param name="methodName">Name of the JavaScript method to call.</param>
    /// <param name="argumentsList">Arguments passed to the method call.</param>
    protected string CallMethod(string methodName, params JsType[] argumentsList)
    {
        var argumentsText =
            argumentsList
                .Select(a => a.GetJsCode())
                .Concatenate(",");

        return $"{GetJsCode()}.{methodName}({argumentsText});";
    }


    /// <summary>
    /// Returns the JavaScript source code of this type.
    /// </summary>
    /// <returns>The emitted JavaScript code.</returns>
    public string GetJsCode()
    {
        return TypeConstructor.GetJsCode();
    }

    /// <summary>
    /// Returns the JavaScript source code of this type.
    /// </summary>
    public override string ToString()
    {
        return TypeConstructor.GetJsCode();
    }
}