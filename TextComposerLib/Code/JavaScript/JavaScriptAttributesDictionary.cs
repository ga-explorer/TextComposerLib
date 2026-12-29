using TextComposerLib.Text.Attributes;

namespace TextComposerLib.Code.JavaScript;

/// <summary>
/// An attributes dictionary with separators formatted for inline JavaScript object literals
/// (": " between key and value, "," + newline between entries).
/// </summary>
public class JavaScriptAttributesDictionary
    : TextAttributesDictionary
{
    /// <summary>
    /// Initializes the dictionary with JavaScript-style separators.
    /// </summary>
    public JavaScriptAttributesDictionary()
    {
        KeyValueSeparator = ": ";
        AttributesSeparator = "," + Environment.NewLine;
    }

}