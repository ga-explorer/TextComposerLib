using System.Text;
using TextComposerLib.Text.Linear;

namespace TextComposerLib.Loggers.Progress;

/// <summary>
/// The kind of a progress event: a plain report, or a start/finish/error/warning marker.
/// </summary>
public enum ProgressEventArgsKind
{
    /// <summary>A plain progress report.</summary>
    Normal,

    /// <summary> Marks the start of a reported operation.</summary>
    Start,

    /// <summary>Marks the finish of a reported operation.</summary>
    Finish,

    /// <summary>An error report.</summary>
    Error,

    /// <summary>A warning report.</summary>
    Warning
}

/// <summary>
/// The result of a progress event: normal, success, or failure.
/// </summary>
public enum ProgressEventArgsResult
{
    /// <summary>No particular result.</summary>
    Normal,

    /// <summary>The reported operation succeeded.</summary>
    Success,

    /// <summary>The reported operation failed.</summary>
    Failure
}


/// <summary>
/// Describes a single progress event raised by a <see cref="ProgressComposer"/> on an <see cref="IProgressReportSource"/>.
/// </summary>
public class ProgressEventArgs : EventArgs
{
    /// <summary>The event's unique ID.</summary>
    public int ProgressId { get; }

    /// <summary>The event's start time.</summary>
    public DateTime StartTime { get; internal set; }

    /// <summary>The event's finish time.</summary>
    public DateTime FinishTime { get; internal set; }

    /// <summary>The source that raised the event.</summary>
    public IProgressReportSource Source { get; internal set; }

    /// <summary>The progress source ID of the raising source.</summary>
    public string SourceId => Source.ProgressSourceId;

    /// <summary>The event's title.</summary>
    public string Title { get; internal set; }

    /// <summary>The event's details text, if any.</summary>
    public string Details { get; internal set; }

    /// <summary>The event's kind.</summary>
    public ProgressEventArgsKind Kind { get; }

    /// <summary>The event's result.</summary>
    public ProgressEventArgsResult Result { get; }

    /// <summary>The time span between the event's start and finish times.</summary>
    public TimeSpan Duration => FinishTime - StartTime;

    /// <summary>The start time rendered in the round-trip ("O") format.</summary>
    public string StartTimeText => StartTime.ToString("O");

    /// <summary>The finish time rendered in the round-trip ("O") format.</summary>
    public string FinishTimeText => FinishTime.ToString("O");

    /// <summary>The duration rendered in general format; empty when start and finish coincide.</summary>
    public string DurationText => StartTime == FinishTime ? string.Empty : Duration.ToString("G");

    /// <summary>The kind name ("Start", "Finish", "Error", "Warning"), or an empty string for Normal.</summary>
    public string KindText
    {
        get
        {
            switch (Kind)
            {
                case ProgressEventArgsKind.Start:
                    return "Start";

                case ProgressEventArgsKind.Finish:
                    return "Finish";

                case ProgressEventArgsKind.Error:
                    return "Error";

                case ProgressEventArgsKind.Warning:
                    return "Warning";

                default:
                    return string.Empty;
            }
        }
    }

    /// <summary>The result name ("Success", "Failure"), or an empty string for Normal.</summary>
    public string ResultText
    {
        get
        {
            switch (Result)
            {
                case ProgressEventArgsResult.Success:
                    return "Success";

                case ProgressEventArgsResult.Failure:
                    return "Failure";

                default:
                    return string.Empty;
            }
        }
    }

    /// <summary>
    /// The full title: the source, optional kind/result tags, and the title.
    /// </summary>
    public string FullTitle
    {
        get
        {
            var s = new StringBuilder();

            s.Append(Source).Append(": ");

            if (Result != ProgressEventArgsResult.Normal && Kind != ProgressEventArgsKind.Normal)
                s.Append("<").Append(KindText).Append(", ").Append(ResultText).Append("> ");

            else if (Result != ProgressEventArgsResult.Normal)
                s.Append("<").Append(ResultText).Append("> ");

            if (Kind != ProgressEventArgsKind.Normal)
                s.Append("<").Append(KindText).Append("> ");

            s.Append(Title);

            return s.ToString();
        }
    }

    /// <summary>
    /// The full timing text: the start time, or "start =&gt; finish &lt; duration &gt;" when the times differ.
    /// </summary>
    public string FullTimingText
    {
        get
        {
            var s = new StringBuilder();

            if (StartTime == FinishTime)
                s.Append(StartTimeText);

            else
                s.Append(StartTimeText)
                    .Append(" => ")
                    .Append(FinishTimeText)
                    .Append(" < ")
                    .Append(DurationText)
                    .Append(" >");

            return s.ToString();
        }
    }


    /// <summary>
    /// Initializes the event with the given ID, start time, source, title, details, kind, and result.
    /// </summary>
    /// <param name="progressId">The event's unique ID.</param>
    /// <param name="startTime">The event's start time.</param>
    /// <param name="source">The source raising the event.</param>
    /// <param name="title">The event's title.</param>
    /// <param name="details">The event's details text.</param>
    /// <param name="kind">The event's kind.</param>
    /// <param name="result">The event's result.</param>
    internal ProgressEventArgs(int progressId, DateTime startTime, IProgressReportSource source, string title, string details, ProgressEventArgsKind kind, ProgressEventArgsResult result)
    {
        ProgressId = progressId;
        StartTime = startTime;
        FinishTime = startTime;
        Source = source;
        Title = title;
        Details = details;
        Kind = kind;
        Result = result;
    }


    /// <summary>
    /// Renders the event as its ID, timing, full title, and (indented) details.
    /// </summary>
    /// <returns>The rendered event text.</returns>
    public override string ToString()
    {
        var s = new LinearTextComposer();

        s.Append(ProgressId.ToString("D6")).Append(": ").Append(FullTimingText);

        s.AppendLineAtNewLine(FullTitle);

        if (string.IsNullOrEmpty(Details) == false)
            s.AppendLineAtNewLine()
                .AppendLineAtNewLine("Begin Details")
                .IncreaseIndentation()
                .AppendAtNewLine(Details)
                .DecreaseIndentation()
                .AppendLineAtNewLine("End Details");

        return s.ToString();
    }
}

/// <summary>
/// Handler of <see cref="ProgressEventArgs"/> events.
/// </summary>
/// <param name="sender">The sender of the event.</param>
/// <param name="eventArgs">The progress event data.</param>
public delegate void ProgressEventHandler(object sender, ProgressEventArgs eventArgs);


/// <summary>
/// A progress event carrying the exception that caused the error.
/// </summary>
public sealed class ErrorEventArgs : ProgressEventArgs
{
    /// <summary>The exception describing the error.</summary>
    public Exception Error { get; private set; }


    /// <summary>
    /// Initializes the error event with the default title "Error" and the exception's text as details.
    /// </summary>
    /// <param name="progressId">The event's unique ID.</param>
    /// <param name="startTime">The event's start time.</param>
    /// <param name="error">The exception describing the error.</param>
    /// <param name="source">The source raising the event.</param>
    internal ErrorEventArgs(int progressId, DateTime startTime, Exception error, IProgressReportSource source)
        : base(progressId, startTime, source, "Error", error.ToString(), ProgressEventArgsKind.Error, ProgressEventArgsResult.Normal)
    {
        Error = error;
    }

    /// <summary>
    /// Initializes the error event with a custom title and details.
    /// </summary>
    /// <param name="progressId">The event's unique ID.</param>
    /// <param name="startTime">The event's start time.</param>
    /// <param name="error">The exception describing the error.</param>
    /// <param name="source">The source raising the event.</param>
    /// <param name="title">The event's title.</param>
    /// <param name="details">The event's details text.</param>
    internal ErrorEventArgs(int progressId, DateTime startTime, Exception error, IProgressReportSource source, string title, string details)
        : base(progressId, startTime, source, title, details, ProgressEventArgsKind.Error, ProgressEventArgsResult.Normal)
    {
        Error = error;
    }
}

/// <summary>
/// Handler of <see cref="ErrorEventArgs"/> events.
/// </summary>
/// <param name="sender">The sender of the event.</param>
/// <param name="eventArgs">The error event data.</param>
public delegate void ErrorEventHandler(object sender, ErrorEventArgs eventArgs);