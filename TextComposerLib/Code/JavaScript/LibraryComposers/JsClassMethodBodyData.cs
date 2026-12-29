using Newtonsoft.Json.Linq;

namespace TextComposerLib.Code.JavaScript.LibraryComposers;

/// <summary>
/// Describes the parsed body of a JavaScript class method, giving access to its JSON syntax tree,
/// its arguments, and the constants visible to it.
/// </summary>
public class JsClassMethodBodyData
{
    /// <summary>The class owning the method.</summary>
    public JsClassDefinitionData ClassData { get; }

    /// <summary>The method body's JSON syntax tree, or null when the method has no body.</summary>
    public JToken? JsonTree { get; init; }

    /// <summary>The library containing the method's class.</summary>
    public JsLibraryData LibraryData
        => ClassData.LibraryData;

    /// <summary>The library-level constants visible inside the method body.</summary>
    public IReadOnlyDictionary<string, JsConstantDefinitionData> GlobalConstants
        => LibraryData.ConstantsDictionary;

    /// <summary>The method's arguments, keyed by JavaScript argument name.</summary>
    public IReadOnlyDictionary<string, JsFunctionArgumentData> Arguments { get; init; }
        = new Dictionary<string, JsFunctionArgumentData>();

    /// <summary>The constants declared inside the method body, keyed by name.</summary>
    public IReadOnlyDictionary<string, JsConstantDefinitionData> LocalConstants { get; init; }
        = new Dictionary<string, JsConstantDefinitionData>();


    /// <summary>
    /// Initializes the method body data for the given class.
    /// </summary>
    /// <param name="classData">The class owning the method.</param>
    internal JsClassMethodBodyData(JsClassDefinitionData classData)
    {
        ClassData = classData;
    }


    /// <summary>
    /// Returns the JSON trees of the arguments of all return statements in the method body.
    /// </summary>
    /// <returns>The non-empty return-argument JSON trees; empty when the method has no body.</returns>
    public IEnumerable<JToken> GetReturnArgumentTrees()
    {
        if (JsonTree is null)
            return Enumerable.Empty<JToken>();

        return JsonTree
            .SelectTokens(@"$..[?(@.type=='ReturnStatement')]")
            .Select(t => t["argument"])
            .Where(t => t is not null && t.HasValues)
            .Select(t => t!);
    }

    /// <summary>
    /// Resolves the class type of an identifier by looking it up first in local constants, then in arguments,
    /// then in global constants; falls back to the library's generic type class.
    /// </summary>
    /// <param name="identifierName">The identifier to resolve.</param>
    /// <returns>The resolved class type of the identifier.</returns>
    public JsClassNameData GetIdentifierType(string identifierName)
    {
        if (LocalConstants.TryGetValue(identifierName, out var localConstant))
            return localConstant.ConstantType;

        if (Arguments.TryGetValue(identifierName, out var argumentData))
            return argumentData.ArgumentType;

        if (GlobalConstants.TryGetValue(identifierName, out var globalConstant))
            return globalConstant.ConstantType;

        return LibraryData.TypeClassNameData;
    }
}