using System.Collections;
using System.Diagnostics.CodeAnalysis;
using TextComposerLib.Text.Parametric;

namespace TextComposerLib.Text.Structured;

/// <summary>
/// A named collection of <see cref="ListTextComposer"/> objects that can be configured
/// as a group and used as a parameter value source for parametric text composers.
/// </summary>
public class ListComposerCollection : IDictionary<string, ListTextComposer>, IParametricTextComposerValueSource
{
    /// <summary>
    /// The internal dictionary of composer names to list text composers
    /// </summary>
    protected Dictionary<string, ListTextComposer> InternalDictionary =
        new Dictionary<string, ListTextComposer>();


    /// <summary>
    /// Create an empty list composer collection
    /// </summary>
    public ListComposerCollection()
    {
    }

    /// <summary>
    /// Create a list composer collection with an empty list composer for each given name
    /// </summary>
    /// <param name="composersNames">The names of the composers to create</param>
    public ListComposerCollection(params string[] composersNames)
    {
        foreach (var builderName in composersNames)
            InternalDictionary.Add(builderName, new ListTextComposer());
    }


    /// <summary>
    /// Clear the items of all list composers in this collection without removing the composers
    /// </summary>
    public void ClearText()
    {
        foreach (var pair in InternalDictionary)
            pair.Value.Clear();
    }

    /// <summary>
    /// Set the separator of all list composers in this collection
    /// </summary>
    /// <param name="separator">The separator text</param>
    public void SetSeparator(string separator)
    {
        foreach (var pair in InternalDictionary)
            pair.Value.Separator = separator;
    }

    /// <summary>
    /// Set the active item prefix of all list composers in this collection
    /// </summary>
    /// <param name="itemPrefix">The item prefix text</param>
    public void SetItemPrefix(string itemPrefix)
    {
        foreach (var pair in InternalDictionary)
            pair.Value.ActiveItemPrefix = itemPrefix;
    }

    /// <summary>
    /// Set the active item suffix of all list composers in this collection
    /// </summary>
    /// <param name="itemPostfix">The item suffix text</param>
    public void SetItemSuffix(string itemPostfix)
    {
        foreach (var pair in InternalDictionary)
            pair.Value.ActiveItemSuffix = itemPostfix;
    }

    /// <summary>
    /// Set the final prefix of all list composers in this collection
    /// </summary>
    /// <param name="listPrefix">The final prefix text</param>
    public void SetFinalPrefix(string listPrefix)
    {
        foreach (var pair in InternalDictionary)
            pair.Value.FinalPrefix = listPrefix;
    }

    /// <summary>
    /// Set the final suffix of all list composers in this collection
    /// </summary>
    /// <param name="listPostfix">The final suffix text</param>
    public void SetFinalPostfix(string listPostfix)
    {
        foreach (var pair in InternalDictionary)
            pair.Value.FinalSuffix = listPostfix;
    }


    /// <summary>
    /// Create and add a new list composer with the given name and separator
    /// </summary>
    /// <param name="key">The name of the new composer</param>
    /// <param name="separator">The separator of the new composer</param>
    /// <returns>The created composer</returns>
    public ListTextComposer AddComposer(string key, string separator)
    {
        var textBuilder = new ListTextComposer() { Separator = separator };

        InternalDictionary.Add(key, textBuilder);

        return textBuilder;
    }

    /// <summary>
    /// Add the given texts as items to the composers with matching names
    /// </summary>
    /// <param name="itemsDict">A dictionary of composer names to item texts</param>
    public void AddTextItems(Dictionary<string, string> itemsDict)
    {
        foreach (var pair in InternalDictionary)
        {
            if (itemsDict.TryGetValue(pair.Key, out var text) == false)
                continue;

            pair.Value.Add(text);
        }
    }


    /// <summary>
    /// Add a list composer with the given name
    /// </summary>
    /// <param name="key">The composer's name</param>
    /// <param name="value">The composer to add</param>
    public void Add(string key, ListTextComposer value)
    {
        InternalDictionary.Add(key, value);
    }

    /// <summary>
    /// Returns true if a composer with the given name exists in this collection
    /// </summary>
    /// <param name="key">The composer's name</param>
    public bool ContainsKey(string key)
    {
        return InternalDictionary.ContainsKey(key);
    }

    /// <summary>The names of all composers in this collection</summary>
    public ICollection<string> Keys => InternalDictionary.Keys;

    /// <summary>
    /// Remove the composer with the given name from this collection
    /// </summary>
    /// <param name="key">The composer's name</param>
    public bool Remove(string key)
    {
        return InternalDictionary.Remove(key);
    }

    /// <summary>
    /// Try to get the composer with the given name from this collection
    /// </summary>
    /// <param name="key">The composer's name</param>
    /// <param name="value">The found composer, or null when not found</param>
    public bool TryGetValue(string key, [MaybeNullWhen(false)] out ListTextComposer value)
    {
        return InternalDictionary.TryGetValue(key, out value);
    }

    /// <summary>The composers of this collection</summary>
    public ICollection<ListTextComposer> Values => InternalDictionary.Values;

    /// <summary>
    /// Get or set the composer with the given name
    /// </summary>
    /// <param name="key">The composer's name</param>
    public ListTextComposer this[string key]
    {
        get => InternalDictionary[key];
        set => InternalDictionary[key] = value;
    }

    /// <summary>
    /// Add a composer using the given key/value pair
    /// </summary>
    /// <param name="item">The name/composer pair to add</param>
    public void Add(KeyValuePair<string, ListTextComposer> item)
    {
        InternalDictionary.Add(item.Key, item.Value);
    }

    /// <summary>
    /// Remove all composers from this collection
    /// </summary>
    public void Clear()
    {
        InternalDictionary.Clear();
    }

    /// <summary>
    /// Returns true if the given name/composer pair exists in this collection
    /// </summary>
    /// <param name="item">The name/composer pair to locate</param>
    public bool Contains(KeyValuePair<string, ListTextComposer> item)
    {
        return
            InternalDictionary.TryGetValue(item.Key, out var value) &&
            EqualityComparer<ListTextComposer>.Default.Equals(value, item.Value);
    }

    /// <summary>
    /// Copy all name/composer pairs of this collection into the given array
    /// </summary>
    /// <param name="array">The destination array</param>
    /// <param name="arrayIndex">The start index in the destination array</param>
    public void CopyTo(KeyValuePair<string, ListTextComposer>[] array, int arrayIndex)
    {
        ((ICollection<KeyValuePair<string, ListTextComposer>>)InternalDictionary)
            .CopyTo(array, arrayIndex);
    }

    /// <summary>The number of composers in this collection</summary>
    public int Count => InternalDictionary.Count;

    /// <summary>Always false</summary>
    public bool IsReadOnly => false;

    /// <summary>
    /// Remove the given name/composer pair from this collection if the stored composer matches
    /// </summary>
    /// <param name="item">The name/composer pair to remove</param>
    public bool Remove(KeyValuePair<string, ListTextComposer> item)
    {
        return Contains(item) && InternalDictionary.Remove(item.Key);
    }

    /// <summary>
    /// Get an enumerator over the name/composer pairs of this collection
    /// </summary>
    /// <returns>The pairs enumerator</returns>
    public IEnumerator<KeyValuePair<string, ListTextComposer>> GetEnumerator()
    {
        return InternalDictionary.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return InternalDictionary.GetEnumerator();
    }


    /// <summary>
    /// Returns true if a composer with the given parameter name exists in this collection
    /// </summary>
    /// <param name="paramName">The parameter (composer) name</param>
    public bool ContainsParameter(string paramName)
    {
        return InternalDictionary.ContainsKey(paramName);
    }

    /// <summary>
    /// Try to get the final generated text of the composer with the given parameter name
    /// </summary>
    /// <param name="paramName">The parameter (composer) name</param>
    /// <param name="paramValue">The composer's final text, or an empty string when not found</param>
    public bool TryGetParameterValue(string paramName, out string paramValue)
    {
        if (InternalDictionary.TryGetValue(paramName, out var textBuilder))
        {
            paramValue = textBuilder.ToString();
            return true;
        }

        paramValue = string.Empty;
        return false;
    }

    /// <summary>
    /// Get the final generated text of the composer with the given parameter name
    /// </summary>
    /// <param name="paramName">The parameter (composer) name</param>
    /// <returns>The composer's final text</returns>
    public string GetParameterValue(string paramName)
    {
        return InternalDictionary[paramName].ToString();
    }

    /// <summary>
    /// Create a dictionary of parameter names to the final generated texts of all composers
    /// in this collection
    /// </summary>
    /// <returns>The parameters dictionary</returns>
    public Dictionary<string, string> ToParametersDictionary()
    {
        return 
            InternalDictionary
                .ToDictionary(
                    pair => pair.Key, 
                    pair => pair.Value.ToString()
                );
    }
}