using System.Diagnostics;

namespace TextComposerLib.Text.Linear.LineHeader;

/// <summary>
/// A line header object that renders the elapsed time of an internal stop watch
/// as its header text
/// </summary>
public sealed class LtcStopWatch : LtcLineHeader
{
    /// <summary>
    /// If true, each call to GetHeaderText() method results in a call to Reset() method
    /// </summary>
    public bool ResetOnRead { get; set; }

    /// <summary>
    /// The format string used to render the elapsed time, or an empty string
    /// to use the default format
    /// </summary>
    public string FormatString { get; set; } //"hh:mm:ss.fff";

    private readonly Stopwatch _eventStopwatch = new Stopwatch();


    /// <summary>
    /// Create a stop watch line header with the default format string; the stop watch starts immediately
    /// </summary>
    public LtcStopWatch()
    {
        FormatString = "G";
        _eventStopwatch.Start();
    }

    /// <summary>
    /// Create a stop watch line header with the given format string; the stop watch starts immediately
    /// </summary>
    /// <param name="formatString">The elapsed time format string</param>
    public LtcStopWatch(string formatString)
    {
        FormatString = formatString;
        _eventStopwatch.Start();
    }


    /// <summary>
    /// Stop, reset, and restart the internal stop watch
    /// </summary>
    public override void Reset()
    {
        _eventStopwatch.Stop();
        _eventStopwatch.Reset();
        _eventStopwatch.Start();
    }

    /// <summary>
    /// Get the elapsed time of the internal stop watch formatted with this header's
    /// format string; resets the stop watch when <see cref="ResetOnRead"/> is true
    /// </summary>
    /// <returns>The formatted elapsed time</returns>
    public override string GetHeaderText()
    {
        var result =
            string.IsNullOrEmpty(FormatString) 
                ? _eventStopwatch.Elapsed.ToString() 
                : _eventStopwatch.Elapsed.ToString(FormatString);

        if (ResetOnRead)
            Reset();

        return result;
    }
}