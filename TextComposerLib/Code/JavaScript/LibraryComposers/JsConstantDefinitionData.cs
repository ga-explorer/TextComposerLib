using System.Diagnostics.CodeAnalysis;
using Humanizer;

namespace TextComposerLib.Code.JavaScript.LibraryComposers;

/// <summary>
/// Describes a named constant of a parsed JavaScript library.
/// </summary>
public class JsConstantDefinitionData
{
    /// <summary>The constant's JavaScript name.</summary>
    public string JsConstantName { get; }

    /// <summary>The constant's value description.</summary>
    public JsValueData ValueData { get; }

    /// <summary>The C# variable name ("$" replaced by "_", then Pascal-cased).</summary>
    public string CsVariableName
        => JsConstantName.Replace('$', '_').Pascalize();

    /// <summary>The constant's class type.</summary>
    public JsClassNameData ConstantType
        => ValueData.ValueType;

    /// <summary>True when the constant is referenced by generated code.</summary>
    public bool IsReferenced { get; internal set; } = false;


    /// <summary>
    /// Initializes the constant data with the given name and value.
    /// </summary>
    /// <param name="jsConstantName">The constant's JavaScript name.</param>
    /// <param name="valueData">The constant's value description.</param>
    internal JsConstantDefinitionData([NotNull] string jsConstantName, [NotNull] JsValueData valueData)
    {
        JsConstantName = jsConstantName;
        ValueData = valueData;
    }
}