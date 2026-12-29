using System.Diagnostics.CodeAnalysis;
using Humanizer;

namespace TextComposerLib.Code.JavaScript.LibraryComposers;

/// <summary>
/// Describes a single argument of a JavaScript function or class constructor in a parsed library.
/// </summary>
public class JsFunctionArgumentData
{
    /// <summary>The argument's JavaScript name.</summary>
    public string ArgumentJsName { get; }

    /// <summary>The argument's C# parameter name ("arg" + Pascal-cased JavaScript name).</summary>
    public string ArgumentCsName
        => "arg" + ArgumentJsName.Pascalize();

    /// <summary>The argument's class type.</summary>
    public JsClassNameData ArgumentType { get; }

    /// <summary>The argument's default value, if any.</summary>
    public JsValueData DefaultValue { get; }

    /// <summary>The default value's JavaScript code, or an empty string when there is none.</summary>
    public string DefaultValueJsCode
        => DefaultValue?.GetJsCode() ?? string.Empty;


    /// <summary>
    /// Initializes the argument data with the given name, type, and optional default value.
    /// </summary>
    /// <param name="argumentName">The argument's JavaScript name.</param>
    /// <param name="argumentType">The argument's class type.</param>
    /// <param name="defaultValue">The argument's default value, or null.</param>
    internal JsFunctionArgumentData([NotNull] string argumentName, [NotNull] JsClassNameData argumentType, JsValueData defaultValue)
    {
        ArgumentJsName = argumentName;
        DefaultValue = defaultValue;
        ArgumentType = argumentType;
    }
}