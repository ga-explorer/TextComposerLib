using System.Globalization;

namespace TextComposerLib.Text.Linear.LineHeader;

/// <summary>
/// A line header object that renders the current local time as its header text
/// </summary>
public sealed class LtcTimeStamp : LtcLineHeader
{
    /// <summary>
    /// The format string used to render the current time, or an empty string to use
    /// the default culture-invariant format
    /// </summary>
    public string FormatString { get; } = "hh:mm:ss.fffffff";


    /// <summary>
    /// Create a time stamp line header with the default format string
    /// </summary>
    public LtcTimeStamp()
    {
    }

    /// <summary>
    /// Create a time stamp line header with the given format string
    /// </summary>
    /// <param name="formatString">The time stamp format string</param>
    public LtcTimeStamp(string formatString)
    {
        FormatString = formatString;
    }


    /// <summary>
    /// Reset this header; a time stamp holds no state so this does nothing
    /// </summary>
    public override void Reset()
    {
    }

    /// <summary>
    /// Get the current local time formatted using this header's format string. The
    /// format is always rendered with the invariant culture so the output does not
    /// depend on the current culture
    /// </summary>
    /// <returns>The formatted current time</returns>
    public override string GetHeaderText()
    {
        return
            string.IsNullOrEmpty(FormatString)
                ? DateTime.Now.ToString(CultureInfo.InvariantCulture)
                : DateTime.Now.ToString(FormatString, CultureInfo.InvariantCulture);
    }
}