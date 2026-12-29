using TextComposerLib.Text.Linear;

namespace TextComposerLib.Code.JavaScript.Obsolete;

/// <summary>
/// An obsolete JavaScript code component rendered as a simple constructor call
/// "new [parent.]Class(arguments)" or "const name = new [parent.]Class(arguments)". Superseded by the JsType-based API.
/// </summary>
public abstract class JsCodeComponentSimple :
    JsCodeComponent
{
    /// <summary>
    /// Returns the arguments used in the constructor of this component
    /// </summary>
    /// <returns></returns>
    protected abstract string GetConstructorArgumentsText();

    /// <summary>
    /// Returns the arguments used in the .set() method of this component
    /// </summary>
    /// <returns></returns>
    protected abstract string GetSetMethodArgumentsText();

    /// <summary>
    /// Returns a JavaScript "&lt;prefix&gt;.set(arguments);" statement for this component.
    /// </summary>
    /// <param name="prefixText">The expression the .set() method is called on.</param>
    /// <returns>The emitted JavaScript statement.</returns>
    public string GetJavaScriptSetMethodCode(string prefixText)
    {
        var argumentsText = GetSetMethodArgumentsText();

        return $"{prefixText}.set({argumentsText});";
    }

    /// <summary>
    /// Returns the component's JavaScript constructor code, optionally assigned to a const variable.
    /// </summary>
    /// <returns>The emitted JavaScript code.</returns>
    public override string GetJavaScriptCode()
    {
        var composer = new LinearTextComposer();

        if (string.IsNullOrEmpty(JavaScriptVariableName))
        {
            composer.AppendAtNewLine(
                string.IsNullOrEmpty(DefaultParentName)
                    ? $"new {JavaScriptClassName}"
                    : $"new {DefaultParentName}.{JavaScriptClassName}"
            );
        }
        else
        {
            composer.AppendAtNewLine($"const {JavaScriptVariableName}");

            composer.AppendAtNewLine(
                string.IsNullOrEmpty(DefaultParentName)
                    ? $"new {JavaScriptClassName}"
                    : $"new {DefaultParentName}.{JavaScriptClassName}"
            );
        }

        var argumentsText = GetConstructorArgumentsText();

        composer.Append($"({argumentsText})");

        return composer.ToString();
    }
}