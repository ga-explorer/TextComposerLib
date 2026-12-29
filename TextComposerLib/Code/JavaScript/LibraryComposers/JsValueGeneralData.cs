using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json.Linq;

namespace TextComposerLib.Code.JavaScript.LibraryComposers;

/// <summary>
/// A general-purpose value of a parsed library, described only by its JSON syntax tree; rendered as an empty object.
/// </summary>
public class JsValueGeneralData :
    JsValueData
{
    /// <summary>The value's JSON syntax tree.</summary>
    public JToken JsonTree { get; }


    /// <summary>
    /// Initializes the general value with the given class type and JSON syntax tree.
    /// </summary>
    /// <param name="valueType">The value's class type.</param>
    /// <param name="jsonTree">The value's JSON syntax tree.</param>
    internal JsValueGeneralData(JsClassNameData valueType, [NotNull] JToken jsonTree)
        : base(valueType)
    {
        JsonTree = jsonTree;
    }


    /// <summary>
    /// Returns the empty object literal "{}".
    /// </summary>
    /// <returns>The emitted JavaScript code.</returns>
    public override string GetJsCode()
    {
        return "{}";
    }

    /// <summary>
    /// Returns the C# expression "new JsObject()".
    /// </summary>
    /// <returns>The emitted C# code.</returns>
    public override string GetCsCode()
    {
        return "new JsObject()";
    }
}