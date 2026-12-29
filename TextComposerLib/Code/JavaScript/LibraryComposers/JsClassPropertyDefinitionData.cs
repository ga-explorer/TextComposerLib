using System.Diagnostics.CodeAnalysis;
using Humanizer;

namespace TextComposerLib.Code.JavaScript.LibraryComposers;

/// <summary>
/// Describes a JavaScript class property member of a parsed library class.
/// </summary>
public sealed class JsClassPropertyDefinitionData :
    JsClassMemberDefinitionData
{
    /// <summary>The property's JavaScript name.</summary>
    public override string MemberJsName { get; }

    /// <summary>The C# name of the private backing field ("_" + camel-cased JavaScript name).</summary>
    public string PrivateFieldCsName
        => $"_{MemberJsName.Camelize()}";

    /// <summary>The property's class type.</summary>
    public JsClassNameData PropertyType { get; internal set; }

    /// <summary>The property's default value, or null when it has none.</summary>
    public JsValueData? DefaultValue { get; internal set; }

    /// <summary>True when the property has a getter.</summary>
    public bool HasGetMethod { get; internal set; }

    /// <summary>True when the property has a setter.</summary>
    public bool HasSetMethod { get; internal set; }


    /// <summary>
    /// Initializes the property data for the given parent class, name, and type.
    /// A null type falls back to the library's generic type class.
    /// </summary>
    /// <param name="classData">The class owning the property.</param>
    /// <param name="name">The property's JavaScript name.</param>
    /// <param name="propertyType">The property's class type, or null.</param>
    internal JsClassPropertyDefinitionData(JsClassDefinitionData classData, [NotNull] string name, JsClassNameData? propertyType)
        : base(classData)
    {
        MemberJsName = name;
        PropertyType = propertyType ?? classData.LibraryData.TypeClassNameData;
    }
}