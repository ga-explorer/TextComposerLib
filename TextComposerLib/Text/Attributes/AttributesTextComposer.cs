using TextComposerLib.Text.Linear;

namespace TextComposerLib.Text.Attributes;

/// <summary>
/// This class is a linear text composer that can also hold a list of
/// attribute-value pairs to be composed inside the final text
/// </summary>
public class AttributesTextComposer : 
    LinearTextComposer
{
    /// <summary>
    /// The attributes dictionary associated with this composer
    /// </summary>
    public TextAttributesDictionary AttributesDictionary { get; }
        = new TextAttributesDictionary();

    /// <summary>
    /// True if the attributes dictionary contains at least one non-hidden attribute
    /// </summary>
    public bool ContainsNonDefaultAttributes
        => AttributesDictionary.ContainsNonDefaultAttributes;

    /// <summary>
    /// The composed "name: value" texts of all non-hidden attributes
    /// </summary>
    public string AttributesText
        => AttributesDictionary.AttributesText;


    /// <summary>
    /// Clear both the text and the attributes of this composer
    /// </summary>
    /// <returns>This composer</returns>
    public override LinearTextComposer Clear()
    {
        base.Clear();

        AttributesDictionary.Clear();

        return this;
    }

    private TextAttribute GetOrAddItem(string key)
    {
        return AttributesDictionary.GetOrAddItem(key);
    }

    /// <summary>
    /// Set a text value and its default value for the attribute with the given name
    /// </summary>
    /// <param name="key">The attribute name</param>
    /// <param name="value">The attribute text value</param>
    /// <param name="valueDefault">The attribute default text value</param>
    /// <returns>This composer</returns>
    public AttributesTextComposer SetAttributeValue(string key, string value, string valueDefault)
    {
        var item = GetOrAddItem(key);

        item.HideDefaultValue = true;
        item.ValueDefault = valueDefault ?? string.Empty;
        item.Value = value ?? string.Empty;

        return this;
    }

    /// <summary>
    /// Set a text value of the attribute with the given name
    /// </summary>
    /// <param name="key">The attribute name</param>
    /// <param name="value">The attribute text value</param>
    /// <returns>This composer</returns>
    public AttributesTextComposer SetAttributeValue(string key, string value)
    {
        var item = GetOrAddItem(key);

        item.HideDefaultValue = true;
        item.Value = value;

        return this;
    }

    /// <summary>
    /// Set a text value of the attribute with the given name; the attribute is removed
    /// when the given predicate marks the value as a default value
    /// </summary>
    /// <param name="key">The attribute name</param>
    /// <param name="value">The attribute text value</param>
    /// <param name="isDefaultPredicate">A predicate deciding whether the value is a default</param>
    /// <returns>This composer</returns>
    public AttributesTextComposer SetAttributeValue(string key, string value, Predicate<string> isDefaultPredicate)
    {
        if (isDefaultPredicate(value))
            RemoveAttribute(key);
        else
            SetAttributeValue(key, value);

        return this;
    }

    /// <summary>
    /// Remove the attribute with the given name
    /// </summary>
    /// <param name="name">The attribute name</param>
    /// <returns>This composer</returns>
    public AttributesTextComposer RemoveAttribute(string name)
    {
        AttributesDictionary.RemoveAttribute(name);

        return this;
    }


    /// <summary>
    /// Append the attributes text to the current line buffer of this composer
    /// </summary>
    /// <returns>This composer</returns>
    public AttributesTextComposer AppendAttributesText()
    {
        Append(AttributesText);

        return this;
    }

    /// <summary>
    /// Append the attributes text as a full line of this composer
    /// </summary>
    /// <returns>This composer</returns>
    public AttributesTextComposer AppendLineAttributesText()
    {
        AppendLine(AttributesText);

        return this;
    }

    /// <summary>
    /// Append the attributes text to this composer making sure it starts at a new line
    /// </summary>
    /// <returns>This composer</returns>
    public AttributesTextComposer AppendAtNewLineAttributesText()
    {
        AppendAtNewLine(AttributesText);

        return this;
    }

    /// <summary>
    /// Append the attributes text as a full line at a new line of this composer
    /// </summary>
    /// <returns>This composer</returns>
    public AttributesTextComposer AppendLineAtNewLineAttributesText()
    {
        AppendLineAtNewLine(AttributesText);

        return this;
    }
}