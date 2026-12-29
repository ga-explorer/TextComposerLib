using System.Diagnostics.CodeAnalysis;

namespace TextComposerLib.Code.JavaScript.LibraryComposers;

/// <summary>
/// Describes a JavaScript class method member of a parsed library class.
/// </summary>
public class JsClassMethodDefinitionData :
    JsClassMemberDefinitionData
{
    /// <summary>The method's JavaScript name.</summary>
    public override string MemberJsName { get; }

    /// <summary>The method's return class type.</summary>
    public JsClassNameData ReturnType { get; }

    /// <summary>True when the method returns the library's generic type class.</summary>
    public bool ReturnsGenericClassType
        => ReturnType == ParentClassData.LibraryData.TypeClassNameData;

    /// <summary>True when the method returns an instance of its own parent class.</summary>
    public bool ReturnsParentClassType
        => ReturnType == ParentClassData.ClassNameData;

    /// <summary>The method's argument descriptions.</summary>
    public List<JsFunctionArgumentData> ArgumentDataList { get; }
        = new List<JsFunctionArgumentData>();

    //public JToken JsonBodyTree { get; }


    /// <summary>
    /// Initializes the method data for the given parent class, name, and return type.
    /// </summary>
    /// <param name="classData">The class owning the method.</param>
    /// <param name="name">The method's JavaScript name.</param>
    /// <param name="returnedClassNameData">The method's return class type.</param>
    internal JsClassMethodDefinitionData(JsClassDefinitionData classData, [NotNull] string name, [NotNull] JsClassNameData returnedClassNameData)
        : base(classData)
    {
        MemberJsName = name;
        ReturnType = returnedClassNameData;
        //JsonBodyTree = jsonBodyTree;
    }
}