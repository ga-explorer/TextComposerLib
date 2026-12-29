namespace TextComposerLib.Code.JavaScript;

/// <summary>
/// Base class for objects that supply the JavaScript source code of a <see cref="JsType"/> value.
/// Concrete constructors represent literals, variable references, or raw text code.
/// </summary>
public abstract class JsTypeConstructor
{
    /// <summary>
    /// True when this constructor is a named variable reference.
    /// </summary>
    public bool IsVariable
        => this is JsVariableConstructor;

    /// <summary>
    /// True when this constructor is raw JavaScript text code.
    /// </summary>
    public bool IsTextCode
        => this is JsTextCodeConstructor;

    /// <summary>
    /// When overridden, returns the JavaScript source code supplied by this constructor.
    /// </summary>
    /// <returns>The emitted JavaScript code.</returns>
    public abstract string GetJsCode();

    /// <summary>
    /// Returns the JavaScript source code supplied by this constructor.
    /// </summary>
    public override string ToString()
    {
        return GetJsCode();
    }
}