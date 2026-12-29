using System.Diagnostics.CodeAnalysis;
using Humanizer;

namespace TextComposerLib.Code.JavaScript.LibraryComposers;

/// <summary>
/// A value that refers to a named library constant.
/// </summary>
public class JsValueConstantData :
    JsValueData
{
    /// <summary>The constant's JavaScript name.</summary>
    public string JsName { get; }

    /// <summary>The constant's C# name ("$" replaced by "_", then Pascal-cased).</summary>
    public string CsName
        => JsName.Replace('$', '_').Pascalize();

    /// <summary>The referenced constant's value description.</summary>
    public JsValueData ValueData { get; }


    /// <summary>
    /// Initializes the constant reference with the given name and value description.
    /// </summary>
    /// <param name="jsName">The constant's JavaScript name.</param>
    /// <param name="valueData">The referenced constant's value description.</param>
    internal JsValueConstantData([NotNull] string jsName, [NotNull] JsValueData valueData)
        : base(valueData.ValueType)
    {
        JsName = jsName;
        ValueData = valueData;
    }
        

    /// <summary>
    /// Returns the constant's JavaScript name.
    /// </summary>
    /// <returns>The constant's JavaScript name.</returns>
    public override string GetJsCode()
    {
        return JsName;
    }

    /// <summary>
    /// Returns the C# reference text "ThreeJsConstants.&lt;CsName&gt;".
    /// </summary>
    /// <returns>The emitted C# code.</returns>
    public override string GetCsCode()
    {
        return $"ThreeJsConstants.{CsName}";
    }
}