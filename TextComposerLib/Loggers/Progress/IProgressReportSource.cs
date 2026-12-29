namespace TextComposerLib.Loggers.Progress;

/// <summary>
/// Implemented by classes that report their progress through an associated <see cref="ProgressComposer"/>.
/// </summary>
public interface IProgressReportSource
{
    /// <summary>
    /// The ID of this class as a progress reporting source
    /// </summary>
    string ProgressSourceId { get; }

    /// <summary>
    /// The progress composer object used for reporting progress events on this class
    /// </summary>
    ProgressComposer Progress { get; }
}