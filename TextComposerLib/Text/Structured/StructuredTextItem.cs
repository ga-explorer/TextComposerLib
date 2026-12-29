using System.Text;

namespace TextComposerLib.Text.Structured;

/// <summary>
/// A single text item inside a structured text composer. The item is rendered as
/// Prefix + Text + Suffix in the final composed text.
/// </summary>
public sealed class StructuredTextItem
{
    /// <summary>
    /// A shared empty text item with empty prefix, text, and suffix
    /// </summary>
    public static StructuredTextItem Empty { get; private set; }

    static StructuredTextItem()
    {
        Empty = new StructuredTextItem(string.Empty);
    }


    /// <summary>
    /// The text inserted before this item's text
    /// </summary>
    public string Prefix { get; }

    /// <summary>
    /// The text inserted after this item's text
    /// </summary>
    public string Suffix { get; }

    /// <summary>
    /// The text of this item
    /// </summary>
    public string Text { get; }


    /// <summary>
    /// Create a text item with empty prefix and suffix
    /// </summary>
    /// <param name="text">The text of the item</param>
    public StructuredTextItem(string text)
    {
        Prefix = string.Empty;
        Suffix = string.Empty;
        Text = text ?? string.Empty;
    }

    /// <summary>
    /// Create a text item with the given prefix, text, and suffix
    /// </summary>
    /// <param name="prefix">The text inserted before the item's text</param>
    /// <param name="text">The text of the item</param>
    /// <param name="suffix">The text inserted after the item's text</param>
    public StructuredTextItem(string prefix, string text, string suffix)
    {
        Prefix = prefix ?? string.Empty;
        Suffix = suffix ?? string.Empty;
        Text = text ?? string.Empty;
    }


    /// <summary>
    /// Get the full text of this item as Prefix + Text + Suffix
    /// </summary>
    /// <returns>The rendered text of this item</returns>
    public override string ToString()
    {
        return 
            new StringBuilder(Prefix.Length + Text.Length + Suffix.Length)
                .Append(Prefix)
                .Append(Text)
                .Append(Suffix)
                .ToString();
    }
}