using System.Diagnostics.CodeAnalysis;

namespace TextComposerLib.Code.JavaScript;

/// <summary>
/// A <see cref="JsTypeConstructor"/> that emits a reference to a named JavaScript variable.
/// </summary>
public sealed class JsVariableConstructor :
    JsTypeConstructor
{
    /// <summary>
    /// The name of the referenced JavaScript variable.
    /// </summary>
    public string JsVariableName { get; }


    /// <summary>
    /// Initializes the constructor with the given variable name.
    /// </summary>
    /// <param name="jsVariableName">The name of the referenced JavaScript variable.</param>
    public JsVariableConstructor([NotNull] string jsVariableName)
    {
        JsVariableName = jsVariableName;
    }


    /// <summary>
    /// Returns the variable name.
    /// </summary>
    /// <returns>The variable name.</returns>
    public override string GetJsCode()
    {
        return JsVariableName;
    }
}