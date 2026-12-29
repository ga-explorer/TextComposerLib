using System.Collections;
using System.Globalization;
using System.Text;

namespace TextComposerLib.Text.Attributes;

/// <summary>
/// A dictionary of named text attributes rendered as "name: value" pairs joined by the
/// <see cref="AttributesSeparator"/>. Attributes whose value equals their default value
/// are hidden from the normal <see cref="Attributes"/> view when configured to do so.
/// </summary>
public class TextAttributesDictionary :
    IReadOnlyDictionary<string, string>
{
    private readonly Dictionary<string, TextAttribute> _attributesDictionary
        = new Dictionary<string, TextAttribute>();


    /// <summary>
    /// The number of attributes in this dictionary (including hidden ones)
    /// </summary>
    public int Count
        => _attributesDictionary.Count;

    /// <summary>
    /// The name/value pairs of all non-hidden attributes
    /// </summary>
    public IEnumerable<KeyValuePair<string, string>> KeyValuesPairs
        => _attributesDictionary
            .Where(p => !p.Value.IsHidden)
            .Select(p => new KeyValuePair<string, string>(
                p.Key, p.Value.Value
            ));

    /// <summary>
    /// The name/value pairs of all attributes including hidden ones
    /// </summary>
    public IEnumerable<KeyValuePair<string, string>> AllKeyValuesPairs
        => _attributesDictionary
            .Select(p => new KeyValuePair<string, string>(
                p.Key, p.Value.Value
            ));

    /// <summary>
    /// True if this dictionary contains at least one non-hidden attribute
    /// </summary>
    public bool ContainsNonDefaultAttributes
        => _attributesDictionary.Any(p => !p.Value.IsHidden);

    /// <summary>
    /// The "name: value" texts of all non-hidden attributes
    /// </summary>
    public IEnumerable<string> Attributes
    {
        get
        {
            var s = new StringBuilder();

            foreach (var (key, value) in _attributesDictionary)
            {
                s.Clear();

                if (value.IsHidden)
                    continue;

                s.Append(key)
                    .Append(KeyValueSeparator)
                    .Append(value.Value);

                yield return s.ToString();
            }
        }
    }

    /// <summary>
    /// The "name: value" texts of all attributes including hidden ones
    /// </summary>
    public IEnumerable<string> AllAttributes
    {
        get
        {
            var s = new StringBuilder();

            foreach (var (key, value) in _attributesDictionary)
            {
                s.Clear();

                s.Append(key)
                    .Append(KeyValueSeparator)
                    .Append(value.Value);

                yield return s.ToString();
            }
        }
    }

    /// <summary>
    /// The "name: value" texts of all non-hidden attributes joined by the attributes separator
    /// </summary>
    public string AttributesText
        => Attributes.Concatenate(AttributesSeparator);

    /// <summary>
    /// The "name: value" texts of all attributes (including hidden ones) joined by
    /// the attributes separator
    /// </summary>
    public string AllAttributesText
        => AllAttributes.Concatenate(AttributesSeparator);

    /// <summary>
    /// The names of all attributes in this dictionary
    /// </summary>
    public IEnumerable<string> Keys
        => _attributesDictionary.Keys;

    /// <summary>
    /// The values of all attributes in this dictionary
    /// </summary>
    public IEnumerable<string> Values
        => _attributesDictionary.Values.Select(s => s.Value);

    /// <summary>
    /// The separator inserted between an attribute name and its value
    /// </summary>
    public string KeyValueSeparator { get; set; }
        = ": ";

    /// <summary>
    /// The separator inserted between each two attributes in the composed attributes text
    /// </summary>
    public string AttributesSeparator { get; set; }
        = "," + Environment.NewLine;

    /// <summary>
    /// Get or set the value of the attribute with the given name. Reading a missing
    /// attribute yields an empty string; writing creates the attribute if needed.
    /// </summary>
    /// <param name="key">The attribute name</param>
    public string this[string key]
    {
        get
        {
            if (string.IsNullOrEmpty(key))
                throw new KeyNotFoundException();

            return _attributesDictionary.TryGetValue(key, out var item)
                ? item.Value : string.Empty;
        }
        set
        {
            var item = GetOrAddItem(key);

            item.Value = value;
        }
    }


    /// <summary>
    /// Remove all attributes from this dictionary
    /// </summary>
    /// <returns>This dictionary</returns>
    public TextAttributesDictionary Clear()
    {
        _attributesDictionary.Clear();

        return this;
    }

    internal TextAttribute GetOrAddItem(string key)
    {
        if (string.IsNullOrEmpty(key))
            throw new KeyNotFoundException();

        if (_attributesDictionary.TryGetValue(key, out var item)) 
            return item;

        item = new TextAttribute(key);
        _attributesDictionary.Add(key, item);

        return item;
    }

    /// <summary>
    /// Set the value of the attribute with the given name to its default value
    /// </summary>
    /// <param name="key">The attribute name</param>
    /// <returns>This dictionary</returns>
    public TextAttributesDictionary SetAttributeValueToDefault(string key)
    {
        var item = GetOrAddItem(key);

        item.Value = item.ValueDefault;

        return this;
    }

    /// <summary>
    /// Set a text value of the attribute with the given name
    /// </summary>
    /// <param name="key">The attribute name</param>
    /// <param name="value">The attribute text value</param>
    /// <returns>This dictionary</returns>
    public TextAttributesDictionary SetTextValue(string key, string value)
    {
        var item = GetOrAddItem(key);

        item.HideDefaultValue = true;
        item.Value = value;

        return this;
    }

    /// <summary>
    /// Set a text value and its default value for the attribute with the given name;
    /// the attribute is hidden when its value equals its default
    /// </summary>
    /// <param name="key">The attribute name</param>
    /// <param name="value">The attribute text value</param>
    /// <param name="valueDefault">The attribute default text value</param>
    /// <returns>This dictionary</returns>
    public TextAttributesDictionary SetTextValue(string key, string value, string valueDefault)
    {
        var item = GetOrAddItem(key);

        item.HideDefaultValue = true;
        item.ValueDefault = valueDefault ?? string.Empty;
        item.Value = value ?? string.Empty;

        return this;
    }

    /// <summary>
    /// Set a text value of the attribute with the given name; the attribute is removed
    /// when the given predicate marks the value as a default value
    /// </summary>
    /// <param name="key">The attribute name</param>
    /// <param name="value">The attribute text value</param>
    /// <param name="isDefaultPredicate">A predicate deciding whether the value is a default</param>
    /// <returns>This dictionary</returns>
    public TextAttributesDictionary SetTextValue(string key, string value, Predicate<string> isDefaultPredicate)
    {
        if (isDefaultPredicate(value))
            RemoveAttribute(key);
        else
            SetTextValue(key, value);

        return this;
    }

    /// <summary>
    /// Set a number value of the attribute with the given name. The number is formatted
    /// using the invariant culture so the decimal point is always '.'.
    /// </summary>
    /// <param name="key">The attribute name</param>
    /// <param name="value">The attribute number value</param>
    /// <returns>This dictionary</returns>
    public TextAttributesDictionary SetNumberValue(string key, double value)
    {
        var item = GetOrAddItem(key);

        item.HideDefaultValue = true;
        item.Value = value.ToString("G", CultureInfo.InvariantCulture);

        return this;
    }

    /// <summary>
    /// Set the default value of the attribute with the given name
    /// </summary>
    /// <param name="key">The attribute name</param>
    /// <param name="valueDefault">The attribute default text value</param>
    /// <returns>This dictionary</returns>
    public TextAttributesDictionary SetAttributeValueDefault(string key, string valueDefault)
    {
        var item = GetOrAddItem(key);

        item.HideDefaultValue = true;
        item.ValueDefault = valueDefault;

        return this;
    }

    /// <summary>
    /// Get the default value of the attribute with the given name, creating the
    /// attribute with an empty default when it does not exist
    /// </summary>
    /// <param name="key">The attribute name</param>
    /// <param name="valueDefault">An unused fallback parameter</param>
    /// <returns>The attribute's default value</returns>
    public string GetAttributeValueDefault(string key, string valueDefault)
    {
        var item = GetOrAddItem(key);

        return item.ValueDefault;
    }

    /// <summary>
    /// Disable hiding of the default value of the attribute with the given name
    /// </summary>
    /// <param name="key">The attribute name</param>
    /// <returns>This dictionary</returns>
    public TextAttributesDictionary DisableAttributeValueDefault(string key)
    {
        var item = GetOrAddItem(key);

        item.HideDefaultValue = false;
        item.ValueDefault = string.Empty;

        return this;
    }

    /// <summary>
    /// Returns true if an attribute with the given name exists in this dictionary
    /// </summary>
    /// <param name="key">The attribute name</param>
    public bool ContainsKey(string key)
    {
        return _attributesDictionary.ContainsKey(key);
    }

    /// <summary>
    /// Try to get the value of the attribute with the given name
    /// </summary>
    /// <param name="key">The attribute name</param>
    /// <param name="value">The attribute value, or an empty string when not found</param>
    public bool TryGetValue(string key, out string value)
    {
        if (_attributesDictionary.TryGetValue(key, out var item))
        {
            value = item.Value;
            return true;
        }

        value = string.Empty;
        return false;
    }

    /// <summary>
    /// Remove the attribute with the given name from this dictionary
    /// </summary>
    /// <param name="name">The attribute name</param>
    /// <returns>This dictionary</returns>
    public TextAttributesDictionary RemoveAttribute(string name)
    {
        if (string.IsNullOrEmpty(name))
            throw new IndexOutOfRangeException();

        _attributesDictionary.Remove(name);

        return this;
    }

    /// <summary>
    /// Remove the attributes with the given names from this dictionary
    /// </summary>
    /// <param name="attributeNames">The attribute names</param>
    /// <returns>This dictionary</returns>
    public TextAttributesDictionary RemoveAttributes(params string[] attributeNames)
    {
        foreach (var name in attributeNames)
        {
            if (string.IsNullOrEmpty(name))
                throw new IndexOutOfRangeException();

            _attributesDictionary.Remove(name);
        }

        return this;
    }

        
    /// <summary>
    /// Get an enumerator over the name/value pairs of all attributes in this dictionary
    /// </summary>
    /// <returns>The attributes enumerator</returns>
    public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
    {
        return _attributesDictionary.Select(
            p => new KeyValuePair<string, string>(p.Key, p.Value.Value)
        ).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return _attributesDictionary.Select(
            p => new KeyValuePair<string, string>(p.Key, p.Value.Value)
        ).GetEnumerator();
    }
}