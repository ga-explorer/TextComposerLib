using System.Diagnostics.CodeAnalysis;
using Humanizer;

namespace TextComposerLib.Code.JavaScript.LibraryComposers;

/// <summary>
/// Base class describing a single member (constructor, method, or property) of a parsed JavaScript library class.
/// </summary>
public abstract class JsClassMemberDefinitionData
{
    /// <summary>When overridden, the member's JavaScript name.</summary>
    public abstract string MemberJsName { get; }

    /// <summary>The member's C# name (the Pascal-cased JavaScript name).</summary>
    public string MemberCsName
        => MemberJsName.Pascalize();

    /// <summary>The class owning this member.</summary>
    public JsClassDefinitionData ParentClassData { get; }

    /// <summary>True when the member is declared static.</summary>
    public bool IsStatic { get; init; }

    /// <summary>True when the member is computed (e.g. a getter).</summary>
    public bool IsComputed { get; init; }


    /// <summary>
    /// Initializes the member data with its parent class.
    /// </summary>
    /// <param name="parentClassData">The class owning this member.</param>
    protected JsClassMemberDefinitionData([NotNull] JsClassDefinitionData parentClassData)
    {
        ParentClassData = parentClassData;
    }
}