using System.Collections;
using System.Diagnostics.CodeAnalysis;
using TextComposerLib.Text.Linear;

namespace TextComposerLib.Code.JavaScript.LibraryComposers;

/// <summary>
/// A value described as an object literal with named property values, e.g. "{x: 1, y: 2}".
/// Implements <see cref="IReadOnlyDictionary{TKey, TValue}"/> over the properties.
/// </summary>
public class JsValueObjectConstructorData :
    JsValueData,
    IReadOnlyDictionary<string, JsValueData>
{
    private readonly Dictionary<string, JsValueData> _propertiesDictionary
        = new Dictionary<string, JsValueData>();


    /// <summary>The number of properties in the object.</summary>
    public int Count
        => _propertiesDictionary.Count;

    /// <summary>Gets the property value with the given key.</summary>
    /// <param name="key">The property name.</param>
    public JsValueData this[string key]
        => _propertiesDictionary[key];

    /// <summary>The property names of the object.</summary>
    public IEnumerable<string> Keys
        => _propertiesDictionary.Keys;

    /// <summary>The property values of the object.</summary>
    public IEnumerable<JsValueData> Values
        => _propertiesDictionary.Values;

        
    /// <summary>
    /// Initializes an empty object value of the given class type.
    /// </summary>
    /// <param name="valueType">The value's class type.</param>
    internal JsValueObjectConstructorData(JsClassNameData valueType)
        : base(valueType)
    {
    }


    /// <summary>
    /// Returns true when the object contains a property with the given key.
    /// </summary>
    /// <param name="key">The property name to look for.</param>
    /// <returns>True when the key exists.</returns>
    public bool ContainsKey(string key)
    {
        return _propertiesDictionary.ContainsKey(key);
    }

    /// <summary>
    /// Attempts to get the property value with the given key.
    /// </summary>
    /// <param name="key">The property name to look for.</param>
    /// <param name="value">The found property value, or default when absent.</param>
    /// <returns>True when the key was found.</returns>
    public bool TryGetValue(string key, [MaybeNullWhen(false)] out JsValueData value)
    {
        return _propertiesDictionary.TryGetValue(key, out value);
    }

    /// <summary>
    /// Removes all properties from the object.
    /// </summary>
    /// <returns>This object value, for chaining.</returns>
    public JsValueObjectConstructorData Clear()
    {
        _propertiesDictionary.Clear();

        return this;
    }

    /// <summary>
    /// Adds a property with the given name and value.
    /// </summary>
    /// <param name="name">The property name.</param>
    /// <param name="value">The property value.</param>
    /// <returns>This object value, for chaining.</returns>
    public JsValueObjectConstructorData Add([NotNull] string name, [NotNull] JsValueData value)
    {
        _propertiesDictionary.Add(name, value);

        return this;
    }

    /// <summary>
    /// Returns the JavaScript object literal text, e.g. "{x: 1, y: 2}"; an empty object renders as "{}".
    /// </summary>
    /// <returns>The emitted JavaScript code.</returns>
    public override string GetJsCode()
    {
        if (_propertiesDictionary.Count == 0)
            return "{}";

        var composer = new LinearTextComposer();

        composer.Append("{");

        var firstPair = true;
        foreach (var (name, value) in _propertiesDictionary)
        {
            if (firstPair)
                firstPair = false;
            else
                composer.AppendLine(", ");

            composer.Append($"{name}: {value.GetJsCode()}");
        }

        composer.Append("}");

        return composer.ToString();
    }

    /// <summary>
    /// Returns the C# expression building an equivalent JsObject dictionary ending with ".AsJsObject()";
    /// an empty object renders as "new JsObject()".
    /// </summary>
    /// <returns>The emitted C# code.</returns>
    public override string GetCsCode()
    {
        if (_propertiesDictionary.Count == 0)
            return "new JsObject()";

        var composer = new LinearTextComposer();

        composer
            .AppendLine("new Dictionary<string, JsType>()")
            .AppendLine("{")
            .IncreaseIndentation();

        var firstPair = true;
        foreach (var (name, value) in _propertiesDictionary)
        {
            if (firstPair)
                firstPair = false;
            else
                composer.AppendLine(",");

            var valueText = value.GetCsCode();

            composer.AppendAtNewLine($@"{{""{name}"", {valueText}}}");
        }

        composer
            .DecreaseIndentation()
            .AppendAtNewLine("}.AsJsObject()");

        return composer.ToString();
    }

    /// <summary>
    /// Returns an enumerator over the property name/value pairs.
    /// </summary>
    /// <returns>The properties enumerator.</returns>
    public IEnumerator<KeyValuePair<string, JsValueData>> GetEnumerator()
    {
        return _propertiesDictionary.GetEnumerator();
    }

    /// <summary>
    /// Returns a non-generic enumerator over the property name/value pairs.
    /// </summary>
    /// <returns>The properties enumerator.</returns>
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}