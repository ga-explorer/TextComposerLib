namespace TextComposerLib.Code.JavaScript;

/// <summary>
/// Base class for JavaScript primitive values (numbers, strings, booleans) that can also be rendered as C# source code.
/// </summary>
public abstract class JsPrimitiveType :
    JsType
{
    /// <summary>
    /// Initializes the primitive type with the given constructor.
    /// </summary>
    /// <param name="jsCodeSource">The constructor supplying the JavaScript code.</param>
    protected JsPrimitiveType(JsTypeConstructor jsCodeSource)
        : base(jsCodeSource)
    {
    }


    /// <summary>
    /// When overridden, returns the equivalent C# source expression for this value.
    /// </summary>
    /// <returns>The C# source text of the value.</returns>
    public abstract string GetCsCode();
}