using System.Diagnostics.CodeAnalysis;

namespace TextComposerLib.Code.JavaScript;

/// <summary>
/// A <see cref="JsTypeConstructor"/> that emits a fixed piece of raw JavaScript source text.
/// </summary>
public sealed class JsTextCodeConstructor :
    JsTypeConstructor
{
    /// <summary>
    /// The raw JavaScript source text.
    /// </summary>
    public string JsTextCode { get; }


    /// <summary>
    /// Initializes the constructor with the given raw JavaScript source text.
    /// </summary>
    /// <param name="jsTextCode">Raw JavaScript source text.</param>
    public JsTextCodeConstructor([NotNull] string jsTextCode)
    {
        JsTextCode = jsTextCode;
    }


    /// <summary>
    /// Returns the raw JavaScript source text unchanged.
    /// </summary>
    /// <returns>The raw JavaScript source text.</returns>
    public override string GetJsCode()
    {
        return JsTextCode;
    }
}