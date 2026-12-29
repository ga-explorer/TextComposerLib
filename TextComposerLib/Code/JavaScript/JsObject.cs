using System.Collections;
using System.Diagnostics.CodeAnalysis;
using TextComposerLib.Text;

namespace TextComposerLib.Code.JavaScript;

/// <summary>
/// A JavaScript object value, composed from a properties dictionary and emitted as an object literal of the form "{key: value, ...}".
/// </summary>
public class JsObject :
    JsObjectType
{
    /// <summary>
    /// A <see cref="JsTypeConstructor"/> that emits a JavaScript object literal from a properties dictionary.
    /// Implements <see cref="IReadOnlyDictionary{TKey, TValue}"/> over the properties.
    /// </summary>
    public sealed class JsObjectConstructor :
        JsTypeConstructor,
        IReadOnlyDictionary<string, JsType>
    {
        private readonly Dictionary<string, JsType> _propertiesDictionary;

        /// <summary>
        /// The number of properties in the object.
        /// </summary>
        public int Count
            => _propertiesDictionary.Count;
        
        /// <summary>
        /// Gets the property value with the given key.
        /// </summary>
        /// <param name="key">The property name.</param>
        public JsType this[string key]
            => _propertiesDictionary[key];

        /// <summary>
        /// The property names of the object.
        /// </summary>
        public IEnumerable<string> Keys
            => _propertiesDictionary.Keys;

        /// <summary>
        /// The property values of the object.
        /// </summary>
        public IEnumerable<JsType> Values
            => _propertiesDictionary.Values;


        /// <summary>
        /// Initializes an empty object constructor.
        /// </summary>
        public JsObjectConstructor()
        {
            _propertiesDictionary = new Dictionary<string, JsType>();
        }

        /// <summary>
        /// Initializes the constructor from the given properties dictionary. The dictionary is always copied
        /// so the constructed object never aliases the caller's dictionary.
        /// </summary>
        /// <param name="propertiesDictionary">The property name/value pairs of the object.</param>
        public JsObjectConstructor([NotNull] IReadOnlyDictionary<string, JsType> propertiesDictionary)
        {
            //Always copy the input to avoid aliasing the caller's dictionary
            _propertiesDictionary =
                propertiesDictionary.ToDictionary(
                    pair => pair.Key,
                    pair => pair.Value
                );
        }

            
        /// <summary>
        /// Returns the JavaScript object literal text, e.g. "{key1: value1, key2: value2}".
        /// </summary>
        /// <returns>The emitted JavaScript object literal.</returns>
        public override string GetJsCode()
        {
            return _propertiesDictionary.Select(
                keyValuePair => $"{keyValuePair.Key}: {keyValuePair.Value.GetJsCode()}"
            ).Concatenate(", ", "{", "}");
        }

        /// <summary>
        /// Returns true when the object contains a property with the given key.
        /// </summary>
        /// <param name="key">The property name to look for.</param>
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
        public bool TryGetValue(string key, [MaybeNullWhen(false)] out JsType value)
        {
            return _propertiesDictionary.TryGetValue(key, out value);
        }

        /// <summary>
        /// Returns an enumerator over the property name/value pairs.
        /// </summary>
        public IEnumerator<KeyValuePair<string, JsType>> GetEnumerator()
        {
            return _propertiesDictionary.GetEnumerator();
        }

        /// <summary>
        /// Returns a non-generic enumerator over the property name/value pairs.
        /// </summary>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

        
    /// <summary>
    /// Implicitly converts a properties dictionary into a <see cref="JsObject"/> object literal.
    /// </summary>
    /// <param name="propertiesDictionary">The property name/value pairs of the object.</param>
    public static implicit operator JsObject(Dictionary<string, JsType> propertiesDictionary)
    {
        return new JsObject(
            new JsObjectConstructor(propertiesDictionary)
        );
    }

    /// <summary>
    /// Implicitly converts a string of raw JavaScript code into a <see cref="JsObject"/>.
    /// </summary>
    /// <param name="jsTextCode">Raw JavaScript source text.</param>
    public static implicit operator JsObject(string jsTextCode)
    {
        return new JsObject(
            new JsTextCodeConstructor(jsTextCode)
        );
    }

    /// <summary>
    /// Implicitly converts the object into its emitted JavaScript source code.
    /// </summary>
    public static implicit operator string(JsObject value)
    {
        return value.GetJsCode();
    }


    private readonly JsObject? _jsVariableValue;

    /// <summary>
    /// The value assigned to the variable when this object is a variable reference (null when the variable carries
    /// no value); otherwise this instance itself.
    /// </summary>
    public JsObject? JsValue
        => TypeConstructor.IsVariable ? _jsVariableValue : this;

    /// <summary>
    /// True when this object is a variable reference carrying an assigned value.
    /// </summary>
    public override bool IsVariableWithValue
        => TypeConstructor.IsVariable && _jsVariableValue is not null;

    /// <summary>
    /// True when this object is a variable reference with no assigned value.
    /// </summary>
    public override bool IsVariableWithNoValue
        => TypeConstructor.IsVariable && _jsVariableValue is null;


    /// <summary>
    /// Initializes a <see cref="JsObject"/> from the given constructor, optionally carrying the value assigned to the variable.
    /// </summary>
    /// <param name="jsCodeSource">The constructor supplying the JavaScript code.</param>
    /// <param name="jsVariableValue">The value assigned to the variable, if any.</param>
    public JsObject(JsTypeConstructor jsCodeSource, JsObject? jsVariableValue = null)
        : base(jsCodeSource)
    {
        if (!(jsCodeSource.IsVariable || jsCodeSource.IsTextCode))
            return;

        _jsVariableValue = jsVariableValue;
    }

    /// <summary>
    /// Initializes an empty object.
    /// </summary>
    public JsObject()
        : base(new JsObjectConstructor())
    {
    }

    /// <summary>
    /// Initializes an object with the given properties dictionary.
    /// </summary>
    /// <param name="propertiesDictionary">The property name/value pairs of the object.</param>
    public JsObject(IReadOnlyDictionary<string, JsType> propertiesDictionary)
        : base(new JsObjectConstructor(propertiesDictionary))
    {
    }
}