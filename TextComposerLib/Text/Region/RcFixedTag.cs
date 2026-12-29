namespace TextComposerLib.Text.Region;

/// <summary>
/// This class is a fixed text tag inside a slot text region
/// </summary>
public sealed class RcFixedTag : IRcTag
{
    /// <summary>
    /// The fixed text lines of this tag
    /// </summary>
    private readonly List<string> _fixedLinesList;

    private readonly RcTemplateMarkers _markers;


    /// <summary>
    /// The text line marking the baginning of this tag
    /// </summary>
    public string BeginTagLine => FixedTagMarker.MarkerText;

    /// <summary>
    /// All text lines of this tag: its begin marker line followed by its fixed text lines
    /// </summary>
    public IEnumerable<string> TextLines
    {
        get
        {
            yield return BeginTagLine;

            foreach (var textLine in _fixedLinesList)
                yield return textLine;
        }
    }

    /// <summary>
    /// The template text lines of this tag (same as <see cref="TextLines"/>)
    /// </summary>
    public IEnumerable<string> TemplateTextLines => TextLines;

    /// <summary>
    /// The generated text lines of this tag (its fixed lines without the marker line)
    /// </summary>
    public IEnumerable<string> GeneratedTextLines => _fixedLinesList;

    /// <summary>
    /// Always true: this tag is fixed text
    /// </summary>
    public bool IsFixed => true;

    /// <summary>
    /// Always false: this tag is not a slot
    /// </summary>
    public bool IsSlot => false;

    /// <summary>
    /// The marker of a fixed tag inside a slot region
    /// </summary>
    public RcLineMarker FixedTagMarker => _markers.FixedTagMarker;


    internal RcFixedTag(RcTemplateMarkers markers)
    {
        _fixedLinesList = new List<string>();
        _markers = markers;
    }


    /// <summary>
    /// Create an exact copy of this tag
    /// </summary>
    /// <returns></returns>
    internal RcFixedTag CreateCopy(RcTemplateMarkers newMarkers)
    {
        var newTag = new RcFixedTag(newMarkers);

        newTag._fixedLinesList.AddRange(_fixedLinesList);

        return newTag;
    }

    /// <summary>
    /// Clear all text of this tag
    /// </summary>
    /// <returns></returns>
    public RcFixedTag ClearText()
    {
        _fixedLinesList.Clear();
        return this;
    }

    /// <summary>
    /// Add text to this tag
    /// </summary>
    /// <param name="text"></param>
    /// <param name="linePrefix">An optional prefix added to each added text line</param>
    /// <returns></returns>
    public RcFixedTag AddText(string text, string? linePrefix = null)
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
    /// Add text lines to this tag
    /// </summary>
    /// <param name="textLines"></param>
    /// <returns></returns>
    public RcFixedTag AddTextLines(IEnumerable<string> textLines)
    {
        _fixedLinesList.AddRange(textLines);

        return this;
    }

    /// <summary>
    /// Add text lines to this tag
    /// </summary>
    /// <param name="textLines"></param>
    /// <returns></returns>
    public RcFixedTag AddTextLines(params string[] textLines)
    {
        _fixedLinesList.AddRange(textLines);

        return this;
    }

    /// <summary>
    /// Set text of this tag
    /// </summary>
    /// <param name="text"></param>
    /// <param name="linePrefix">An optional prefix added to each added text line</param>
    /// <returns></returns>
    public RcFixedTag SetText(string text, string? linePrefix = null)
    {
        ClearText();
        return AddText(text, linePrefix);
    }

    /// <summary>
    /// Get all text lines of this tag joined by the environment new line
    /// </summary>
    /// <returns>The full text of this tag</returns>
    public override string ToString()
    {
        return TextLines.Concatenate(Environment.NewLine);
    }
}