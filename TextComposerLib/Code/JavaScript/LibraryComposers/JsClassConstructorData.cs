namespace TextComposerLib.Code.JavaScript.LibraryComposers;

/// <summary>
/// Describes a JavaScript class constructor member of a parsed library class.
/// </summary>
public class JsClassConstructorData :
    JsClassMemberDefinitionData
{
    /// <summary>Always empty; constructors carry no member name.</summary>
    public override string MemberJsName
        => string.Empty;

    /// <summary>The constructor's argument descriptions.</summary>
    public List<JsFunctionArgumentData> ArgumentDataList { get; }
        = new List<JsFunctionArgumentData>();


    /// <summary>
    /// Initializes the constructor data for the given parent class.
    /// </summary>
    /// <param name="classData">The class owning the constructor.</param>
    internal JsClassConstructorData(JsClassDefinitionData classData)
        : base(classData)
    {
    }
}