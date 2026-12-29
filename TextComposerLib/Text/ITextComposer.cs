namespace TextComposerLib.Text;

/// <summary>
/// Common interface for text composers: components that build text incrementally
/// and can render it to a string.
/// </summary>
public interface ITextComposer
{
    /// <summary>
    /// Render the text composed so far to a string WITHOUT clearing or resetting
    /// the composer (non-destructive).
    /// </summary>
    string GenerateText();

    /// <summary>
    /// Clear all composed text and reset the composer to its initial empty state
    /// (configuration such as separators and indentation settings is preserved).
    /// </summary>
    void ClearText();
}
