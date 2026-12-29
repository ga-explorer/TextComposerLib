using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace TextComposerLib.Text.Structured;

/// <summary>
/// A structured text composer based on a dictionary of key to <see cref="StructuredTextItem"/>
/// mappings. The final text is FinalPrefix followed by the entries (each rendered as
/// KeyPrefix + key + KeySuffix + item prefix/text/suffix) separated by <see cref="Separator"/>,
/// followed by FinalSuffix.
/// </summary>
public sealed class DictionaryTextComposer : IDictionary<string, StructuredTextItem>, IStructuredTextComposer, ITextComposer
{
    private readonly Dictionary<string, StructuredTextItem> _itemsDictionary =
        new Dictionary<string, StructuredTextItem>();


    /// <summary>
    /// If set to true updating an existing key will remove the entry then insert a new one
    /// into the internal dictionary. Note that .NET dictionaries may reuse the freed slot of
    /// the removed entry, so the entry order is NOT guaranteed to change and update order is
    /// not tracked; the insertion order of the enumeration may remain the same.
    /// </summary>
    public bool UpdateByRemoveInsert { get; set; }

    /// <summary>The text inserted between each two consecutive entries</summary>
    public string Separator { get; set; }

    /// <summary>The prefix of the value items added through the Add methods</summary>
    public string ActiveItemPrefix { get; set; }

    /// <summary>The suffix of the value items added through the Add methods</summary>
    public string ActiveItemSuffix { get; set; }

    /// <summary>The text inserted before each entry's key in the final text</summary>
    public string KeyPrefix { get; set; }

    /// <summary>The text inserted after each entry's key in the final text</summary>
    public string KeySuffix { get; set; }

    /// <summary>The text inserted once before all entries in the final text</summary>
    public string FinalPrefix { get; set; }

    /// <summary>The text inserted once after all entries in the final text</summary>
    public string FinalSuffix { get; set; }

    /// <summary>If true the entries are combined in reverse order in the final text</summary>
    public bool ReverseItems { get; set; }


    /// <summary>
    /// Create an empty dictionary text composer with an empty separator and affixes
    /// </summary>
    public DictionaryTextComposer()
    {
        Separator = string.Empty;
        ActiveItemPrefix = string.Empty;
        ActiveItemSuffix = string.Empty;
        KeyPrefix = string.Empty;
        KeySuffix = string.Empty;
        FinalPrefix = string.Empty;
        FinalSuffix = string.Empty;
    }

    /// <summary>
    /// Create an empty dictionary text composer with the given separator
    /// </summary>
    /// <param name="separator">The text inserted between each two consecutive entries</param>
    public DictionaryTextComposer(string separator)
    {
        Separator = separator ?? string.Empty;
        ActiveItemPrefix = string.Empty;
        ActiveItemSuffix = string.Empty;
        KeyPrefix = string.Empty;
        KeySuffix = string.Empty;
        FinalPrefix = string.Empty;
        FinalSuffix = string.Empty;
    }


    private void PrepareData()
    {
        Separator = Separator ?? string.Empty;

        ActiveItemPrefix = ActiveItemPrefix ?? string.Empty;
        ActiveItemSuffix = ActiveItemSuffix ?? string.Empty;
            
        KeyPrefix = KeyPrefix ?? string.Empty;
        KeySuffix = KeySuffix ?? string.Empty;

        FinalPrefix = FinalPrefix ?? string.Empty;
        FinalSuffix = FinalSuffix ?? string.Empty;
    }


    /// <summary>
    /// Generate the final text from all entries, each rendered as
    /// KeyPrefix + key + KeySuffix + item prefix/text/suffix, separated by the separator
    /// and surrounded by the final prefix/suffix
    /// </summary>
    /// <returns>The final text</returns>
    public string Generate()
    {
        PrepareData();

        var items = ReverseItems ? this.Reverse() : this;

        var s = new StringBuilder();

        s.Append(FinalPrefix);

        var flag = false;
        foreach (var item in items)
        {
            if (flag)
                s.Append(Separator);
            else
                flag = true;

            s.Append(KeyPrefix)
                .Append(item.Key)
                .Append(KeySuffix)
                .Append(item.Value.Prefix)
                .Append(item.Value.Text)
                .Append(item.Value.Suffix);
        }

        s.Append(FinalSuffix);

        return s.ToString();
    }

    /// <summary>
    /// Generate the final text by converting each entry's value with the given function.
    /// The key affixes and the separator and final affixes are still applied.
    /// </summary>
    /// <param name="itemFunc">A function that converts each value item into its final text</param>
    /// <returns>The final text</returns>
    public string Generate(Func<StructuredTextItem, string> itemFunc)
    {
        PrepareData();

        var items = ReverseItems ? this.Reverse() : this;

        var s = new StringBuilder();

        s.Append(FinalPrefix);

        var flag = false;
        foreach (var item in items)
        {
            if (flag)
                s.Append(Separator);
            else
                flag = true;

            s.Append(KeyPrefix)
                .Append(item.Key)
                .Append(KeySuffix)
                .Append(itemFunc(item.Value));
        }

        s.Append(FinalSuffix);

        return s.ToString();
    }

    /// <summary>
    /// Generate the final text by converting each whole key/value entry with the given function,
    /// separating the results with the separator and surrounding them with the final prefix/suffix
    /// </summary>
    /// <param name="itemFunc">A function that converts each entry into its final text</param>
    /// <returns>The final text</returns>
    public string Generate(Func<KeyValuePair<string, StructuredTextItem>, string> itemFunc)
    {
        var items = ReverseItems ? this.Reverse() : this;

        return
            items
                .Select(itemFunc)
                .Concatenate(Separator, FinalPrefix, FinalSuffix);
    }

    /// <summary>
    /// Generate the final text by converting each entry's key and value with the given functions
    /// </summary>
    /// <param name="keyFunc">A function that converts each key into its final text</param>
    /// <param name="valueFunc">A function that converts each value item into its final text</param>
    /// <returns>The final text</returns>
    public string Generate(Func<string, string> keyFunc, Func<StructuredTextItem, string> valueFunc)
    {
        PrepareData();

        var items = ReverseItems ? this.Reverse() : this;

        var s = new StringBuilder();

        s.Append(FinalPrefix);

        var flag = false;
        foreach (var item in items)
        {
            if (flag)
                s.Append(Separator);
            else
                flag = true;

            s.Append(keyFunc(item.Key)).Append(valueFunc(item.Value));
        }

        s.Append(FinalSuffix);

        return s.ToString();
    }

    /// <summary>
    /// Generate the final text by converting each entry's key and value text with the given functions
    /// </summary>
    /// <param name="keyFunc">A function that converts each key into its final text</param>
    /// <param name="valueFunc">A function that converts each value text into its final text</param>
    /// <returns>The final text</returns>
    public string Generate(Func<string, string> keyFunc, Func<string, string> valueFunc)
    {
        PrepareData();

        var items = ReverseItems ? this.Reverse() : this;

        var s = new StringBuilder();

        s.Append(FinalPrefix);

        var flag = false;
        foreach (var item in items)
        {
            if (flag)
                s.Append(Separator);
            else
                flag = true;

            s.Append(keyFunc(item.Key)).Append(valueFunc(item.Value.Text));
        }

        s.Append(FinalSuffix);

        return s.ToString();
    }

    /// <summary>
    /// Add an item with the given key
    /// </summary>
    /// <param name="key">The item's key</param>
    /// <param name="value">The item</param>
    public void Add(string key, StructuredTextItem value)
    {
        this[key] = value;
    }

    /// <summary>
    /// Add an item with the given key, wrapping the value with the active item prefix/suffix
    /// </summary>
    /// <param name="key">The item's key</param>
    /// <param name="value">The item's text</param>
    public void Add(string key, string value)
    {
        this[key] = new StructuredTextItem(ActiveItemPrefix, value, ActiveItemSuffix);
    }

    /// <summary>
    /// Add an item with the given key and the given item prefix/text/suffix
    /// </summary>
    /// <param name="key">The item's key</param>
    /// <param name="prefix">The item's prefix</param>
    /// <param name="value">The item's text</param>
    /// <param name="suffix">The item's suffix</param>
    public void Add(string key, string prefix, string value, string suffix)
    {
        this[key] = new StructuredTextItem(prefix, value, suffix);
    }

    /// <summary>
    /// Returns true if an item with the given key exists in this composer
    /// </summary>
    /// <param name="key">The item's key</param>
    public bool ContainsKey(string key)
    {
        return _itemsDictionary.ContainsKey(key);
    }

    /// <summary>The keys of all items in this composer</summary>
    public ICollection<string> Keys => _itemsDictionary.Keys;

    /// <summary>
    /// Remove the item with the given key from this composer
    /// </summary>
    /// <param name="key">The item's key</param>
    public bool Remove(string key)
    {
        return _itemsDictionary.Remove(key);
    }

    /// <summary>
    /// Try to get the item with the given key from this composer
    /// </summary>
    /// <param name="key">The item's key</param>
    /// <param name="value">The found item, or default when not found</param>
    public bool TryGetValue(string key, [MaybeNullWhen(false)] out StructuredTextItem value)
    {
        return _itemsDictionary.TryGetValue(key, out value);
    }

    /// <summary>The items of all entries in this composer</summary>
    public ICollection<StructuredTextItem> Values => _itemsDictionary.Values;

    /// <summary>
    /// Get or set the item with the given key. A missing key yields
    /// <see cref="StructuredTextItem.Empty"/> on read.
    /// </summary>
    /// <param name="key">The item's key</param>
    public StructuredTextItem this[string key]
    {
        get => (_itemsDictionary.TryGetValue(key, out var value)) ? value : StructuredTextItem.Empty;
        set
        {
            if (ReferenceEquals(value, null)) value = StructuredTextItem.Empty;

            //Jey doesn't exist, just add value
            if (_itemsDictionary.ContainsKey(key) == false)
            {
                _itemsDictionary.Add(key, value);
                return;
            }

            //Key exists, update value
            if (UpdateByRemoveInsert == false)
            {
                _itemsDictionary[key] = value;
                return;
            }

            _itemsDictionary.Remove(key);
            _itemsDictionary.Add(key, value);
        }
    }

    /// <summary>
    /// Add an item with the given key/value pair
    /// </summary>
    /// <param name="item">The key/value pair to add</param>
    public void Add(KeyValuePair<string, StructuredTextItem> item)
    {
        this[item.Key] = item.Value;
    }

    /// <summary>
    /// Remove all items from this composer
    /// </summary>
    public void Clear()
    {
        _itemsDictionary.Clear();
    }

    /// <summary>
    /// Returns true if the given key/value pair exists in this composer
    /// </summary>
    /// <param name="item">The key/value pair to locate</param>
    public bool Contains(KeyValuePair<string, StructuredTextItem> item)
    {
        if (_itemsDictionary.TryGetValue(item.Key, out var value) == false) return false;

        if (value.Prefix != item.Value.Prefix) return false;

        if (value.Text != item.Value.Text) return false;

        if (value.Suffix != item.Value.Suffix) return false;

        return true;
    }

    /// <summary>
    /// Copy all key/value pairs of this composer into the given array
    /// </summary>
    /// <param name="array">The destination array</param>
    /// <param name="arrayIndex">The start index in the destination array</param>
    public void CopyTo(KeyValuePair<string, StructuredTextItem>[] array, int arrayIndex)
    {
        var i = arrayIndex;
        foreach (var pair in _itemsDictionary)
            array[i++] = pair;
    }

    /// <summary>The number of items in this composer</summary>
    public int Count => _itemsDictionary.Count;

    /// <summary>Always false</summary>
    public bool IsReadOnly => false;

    /// <summary>
    /// Remove the given key/value pair from this composer if its value matches
    /// </summary>
    /// <param name="item">The key/value pair to remove</param>
    public bool Remove(KeyValuePair<string, StructuredTextItem> item)
    {
        return Contains(item) && _itemsDictionary.Remove(item.Key);
    }

    /// <summary>
    /// Get the final text of this composer (same as <see cref="Generate()"/>)
    /// </summary>
    /// <returns>The final text</returns>
    public override string ToString()
    {
        return Generate();
    }

    /// <summary>
    /// Generate the final text of this composer (same as <see cref="Generate()"/>)
    /// without clearing its entries
    /// </summary>
    /// <returns>The final text</returns>
    string ITextComposer.GenerateText()
    {
        return Generate();
    }

    /// <summary>
    /// Remove all entries from this composer (same as <see cref="Clear"/>), keeping
    /// the separator and affix configuration
    /// </summary>
    void ITextComposer.ClearText()
    {
        Clear();
    }

    /// <summary>
    /// Get an enumerator over the key/value pairs of this composer
    /// </summary>
    /// <returns>The entries enumerator</returns>
    public IEnumerator<KeyValuePair<string, StructuredTextItem>> GetEnumerator()
    {
        return _itemsDictionary.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return _itemsDictionary.GetEnumerator();
    }
}