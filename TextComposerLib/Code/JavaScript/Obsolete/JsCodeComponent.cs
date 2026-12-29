namespace TextComposerLib.Code.JavaScript.Obsolete;

/// <summary>
/// Base class for obsolete JavaScript code components: a named three.js-style object that can render
/// itself as JavaScript constructor code. Superseded by the JsType-based API.
/// </summary>
public abstract class JsCodeComponent
{
    /// <summary>When overridden, the JavaScript class name of this component.</summary>
    public abstract string JavaScriptClassName { get; }

    /// <summary>The default parent name qualifying the class name (e.g. "THREE"); may be empty.</summary>
    public string DefaultParentName { get; set; }
        = string.Empty;

    /// <summary>The JavaScript variable name assigned to the component; when empty the code is emitted inline.</summary>
    public string JavaScriptVariableName { get; set; }
        = string.Empty;


    /// <summary>
    /// When overridden, returns the component's JavaScript code.
    /// </summary>
    /// <returns>The emitted JavaScript code.</returns>
    public abstract string GetJavaScriptCode();

    /// <summary>
    /// Returns the component's variable name when set, otherwise its generated JavaScript code.
    /// </summary>
    /// <returns>The variable name or the generated code.</returns>
    public string GetJavaScriptVariableNameOrCode()
    {
        return string.IsNullOrEmpty(JavaScriptVariableName)
            ? GetJavaScriptCode()
            : JavaScriptVariableName;
    }

    /// <summary>Returns the component's generated JavaScript code.</summary>
    public override string ToString()
    {
        return GetJavaScriptCode();
    }
}