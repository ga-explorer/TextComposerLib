namespace TextComposerLib.Text.Tabular;

/// <summary>
/// The header info of a single row in a <see cref="TableComposer"/>
/// </summary>
public sealed class TableComposerRow
{
    /// <summary>
    /// The header text of the row, rendered as the first cell of the row line
    /// (defaults to an empty string)
    /// </summary>
    public string Header { get; set; } = string.Empty;
}
