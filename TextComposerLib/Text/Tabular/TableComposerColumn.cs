namespace TextComposerLib.Text.Tabular;

/// <summary>
/// The header info of a single column in a <see cref="TableComposer"/>
/// </summary>
public sealed class TableComposerColumn
{
    /// <summary>
    /// The header text of the column, rendered in the header line of the table
    /// (defaults to an empty string)
    /// </summary>
    public string Header { get; set; } = string.Empty;
}
