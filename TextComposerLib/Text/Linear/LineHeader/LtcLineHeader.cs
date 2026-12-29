namespace TextComposerLib.Text.Linear.LineHeader;

/// <summary>
/// The base class of all line header objects whose text is prefixed to each line
/// of a <see cref="LinearTextComposer"/>
/// </summary>
public abstract class LtcLineHeader
{
    /// <summary>
    /// Reset all data related to this line header
    /// </summary>
    public abstract void Reset();

    /// <summary>
    /// Get current text of this line header
    /// </summary>
    /// <returns>The current header text</returns>
    public abstract string GetHeaderText();


    /// <summary>
    /// Get the current text of this line header (same as <see cref="GetHeaderText"/>)
    /// </summary>
    /// <returns>The current header text</returns>
    public override string ToString()
    {
        return GetHeaderText();
    }
}