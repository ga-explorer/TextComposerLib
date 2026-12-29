namespace TextComposerLib.Text.Linear.LineHeader;

/// <summary>
/// A line header object that renders the current line count of its parent
/// <see cref="LinearTextComposer"/> as its header text
/// </summary>
public sealed class LtcLineCount : LtcLineHeader
{
    /// <summary>
    /// The format string used to render the line count, or an empty string
    /// to use the default format
    /// </summary>
    public string FormatString { get; } = "D4";

    /// <summary>
    /// The parent linear text composer whose line count is rendered
    /// </summary>
    public LinearTextComposer ParentComposer { get; }


    /// <summary>
    /// Create a line count line header with the default format string
    /// </summary>
    /// <param name="parentComposer">The parent linear text composer</param>
    public LtcLineCount(LinearTextComposer parentComposer)
    {
        ParentComposer = parentComposer;
    }

    /// <summary>
    /// Create a line count line header with the given format string
    /// </summary>
    /// <param name="parentComposer">The parent linear text composer</param>
    /// <param name="formatString">The line count format string</param>
    public LtcLineCount(LinearTextComposer parentComposer, string formatString)
    {
        ParentComposer = parentComposer;
        FormatString = formatString;
    }


    /// <summary>
    /// Reset this header; a line count holds no state so this does nothing
    /// </summary>
    public override void Reset()
    {
    }

    /// <summary>
    /// Get the current line count of the parent composer formatted with this header's format string
    /// </summary>
    /// <returns>The formatted line count</returns>
    public override string GetHeaderText()
    {
        return 
            string.IsNullOrEmpty(FormatString) 
                ? ParentComposer.LinesCount.ToString() 
                : ParentComposer.LinesCount.ToString(FormatString);
    }
}