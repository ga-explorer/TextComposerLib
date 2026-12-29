using System.Diagnostics.CodeAnalysis;

namespace TextComposerLib.Code.JavaScript.LibraryComposers;

/// <summary>
/// Identifies a class of a parsed JavaScript library by its (optionally parent-qualified) JavaScript name,
/// and derives the corresponding C# wrapper names.
/// </summary>
public sealed record JsClassNameData
{
    /// <summary>The library containing the class.</summary>
    public JsLibraryData LibraryData { get; }

    /// <summary>The JavaScript name of the class's parent namespace/class, or an empty string.</summary>
    public string ClassJsParentName { get; }

    /// <summary>True when the class has a parent name.</summary>
    public bool HasParentName
        => !string.IsNullOrEmpty(ClassJsParentName);

    /// <summary>The JavaScript name of the class.</summary>
    public string ClassJsName { get; }

    /// <summary>The parent-qualified JavaScript class name, e.g. "parent.class".</summary>
    public string ClassJsFullName
        => string.IsNullOrEmpty(ClassJsParentName)
            ? ClassJsName
            : $"{ClassJsParentName}.{ClassJsName}";

    /// <summary>The C# wrapper class name, "Js" + the JavaScript class name.</summary>
    public string ClassCsName
        => $"Js{ClassJsName}";

    /// <summary>The C# name of the class's constructor wrapper.</summary>
    public string ClassConstructorCsName
        => $"{ClassCsName}Constructor";

    /// <summary>The class's definition data, or null when the library has no such class.</summary>
    public JsClassDefinitionData? ClassData
        => LibraryData.TryGetClassData(ClassJsName, out var classData)
            ? classData
            : null;


    /// <summary>
    /// Initializes the class name for a top-level library class.
    /// </summary>
    /// <param name="libraryData">The library containing the class.</param>
    /// <param name="classJsName">The JavaScript class name.</param>
    internal JsClassNameData([NotNull] JsLibraryData libraryData, [NotNull] string classJsName)
    {
        LibraryData = libraryData;
        ClassJsParentName = string.Empty;
        ClassJsName = classJsName;
    }

    /// <summary>
    /// Initializes the class name for a nested library class.
    /// </summary>
    /// <param name="libraryData">The library containing the class.</param>
    /// <param name="classJsParentName">The JavaScript name of the class's parent.</param>
    /// <param name="classJsName">The JavaScript class name.</param>
    internal JsClassNameData([NotNull] JsLibraryData libraryData, [NotNull] string classJsParentName, [NotNull] string classJsName)
    {
        LibraryData = libraryData;
        ClassJsParentName = classJsParentName;
        ClassJsName = classJsName;
    }


    /// <summary>Returns the JavaScript class name.</summary>
    public override string ToString()
    {
        return ClassJsName;
    }
}