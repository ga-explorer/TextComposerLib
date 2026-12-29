namespace TextComposerLib.Text.Structured;

/// <summary>
/// Common interface for all structured text composers. A structured composer holds a
/// collection of text items and combines them into a final string using a separator
/// between items, an optional prefix/suffix around each item, and an optional
/// prefix/suffix around the whole result. For example items a,b,c with
/// <see cref="Separator"/> ", " produce "a, b, c".
/// </summary>
public interface IStructuredTextComposer
{
    /// <summary>
    /// The text inserted between each two consecutive items in the final text
    /// </summary>
    string Separator { get; set; }

    /// <summary>
    /// The text inserted before each item in the final text
    /// </summary>
    string ActiveItemPrefix { get; set; }

    /// <summary>
    /// The text inserted after each item in the final text
    /// </summary>
    string ActiveItemSuffix { get; set; }

    /// <summary>
    /// The text inserted once before all items in the final text
    /// </summary>
    string FinalPrefix { get; set; }

    /// <summary>
    /// The text inserted once after all items in the final text
    /// </summary>
    string FinalSuffix { get; set; }

    /// <summary>
    /// If true the items are combined in reverse order in the final text
    /// </summary>
    bool ReverseItems { get; set; }

    /// <summary>
    /// Generate the final string using default item conversion method
    /// </summary>
    /// <returns></returns>
    string Generate();

    /// <summary>
    /// Generate the final string using a special conversion function for each item
    /// </summary>
    /// <param name="itemFunc"></param>
    /// <returns></returns>
    string Generate(Func<StructuredTextItem, string> itemFunc);
}