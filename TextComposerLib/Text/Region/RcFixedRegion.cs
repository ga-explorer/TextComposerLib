using System.Text;

namespace TextComposerLib.Text.Region;

/// <summary>
/// A fixed region of text that will be preserved in the final generated text
/// </summary>
public sealed class RcFixedRegion : IRcRegion
{
    /// <summary>
    /// The text lines of this fixed region
    /// </summary>
    private readonly List<string> _fixedLinesList;


    /// <summary>
    /// The text lines of this region (fixed regions have a single view of their lines)
    /// </summary>
    public IEnumerable<string> TextLines => _fixedLinesList;

    /// <summary>
    /// The template text lines of this region (same as <see cref="TextLines"/>)
    /// </summary>
    public IEnumerable<string> TemplateTextLines => _fixedLinesList;

    /// <summary>
    /// The generated text lines of this region (same as <see cref="TextLines"/>)
    /// </summary>
    public IEnumerable<string> GeneratedTextLines => _fixedLinesList;

    /// <summary>
    /// Always true: this region is fixed text
    /// </summary>
    public bool IsFixed => true;

    /// <summary>
    /// Always false: this region is not a slot
    /// </summary>
    public bool IsSlot => false;


    internal RcFixedRegion()
    {
        _fixedLinesList = new List<string>();
    }


    /// <summary>
    /// Create an exact copy of this region
    /// </summary>
    /// <returns></returns>
    public RcFixedRegion CreateCopy()
    {
        var newRegion = new RcFixedRegion();

        newRegion._fixedLinesList.AddRange(_fixedLinesList);

        return newRegion;
    }

    /// <summary>
    /// Clear all text in this region
    /// </summary>
    /// <returns></returns>
    public RcFixedRegion ClearText()
    {
        _fixedLinesList.Clear();

        return this;
    }

    /// <summary>
    /// Add text to this region
    /// </summary>
    /// <param name="text"></param>
    /// <param name="linePrefix">An optional prefix added to each added text line</param>
    /// <returns></returns>
    public RcFixedRegion AddText(string text, string? linePrefix = null)
    {
        if (string.IsNullOrEmpty(text)) return this;

        var textLines = text.SplitLines();

        _fixedLinesList.AddRange(
            string.IsNullOrEmpty(linePrefix)
                ? textLines
                : textLines.Select(t => linePrefix + t)
        );

        return this;
    }

    /// <summary>
    /// Add text lines to this region
    /// </summary>
    /// <param name="textLines"></param>
    /// <returns></returns>
    public RcFixedRegion AddTextLines(IEnumerable<string> textLines)
    {
        _fixedLinesList.AddRange(textLines);

        return this;
    }

    /// <summary>
    /// Add text lines to this region
    /// </summary>
    /// <param name="textLines"></param>
    /// <returns></returns>
    public RcFixedRegion AddTextLines(params string[] textLines)
    {
        _fixedLinesList.AddRange(textLines);

        return this;
    }

    /// <summary>
    /// Set text of this region
    /// </summary>
    /// <param name="text"></param>
    /// <param name="linePrefix">An optional prefix added to each added text line</param>
    /// <returns></returns>
    public RcFixedRegion SetText(string text, string? linePrefix = null)
    {
        ClearText();
        return AddText(text, linePrefix);
    }

    /// <summary>
    /// Get the text lines of this region, each terminated by a new line
    /// </summary>
    /// <returns>The full text of this region</returns>
    public override string ToString()
    {
        var s = new StringBuilder();

        foreach (var codeLine in _fixedLinesList)
            s.AppendLine(codeLine);

        return s.ToString();
    }
}