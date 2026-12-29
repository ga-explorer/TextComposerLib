namespace TextComposerLib.Text.Columns;

/// <summary>
/// The vertical alignment of multi-line cell content inside a row of a
/// <see cref="TextColumnsComposer"/>
/// </summary>
public enum TextRowAlignment
{
    /// <summary>Multi-line cell content starts at the top of the row</summary>
    Top,

    /// <summary>Multi-line cell content ends at the bottom of the row</summary>
    Bottom
}

internal sealed class TextRowSpecs
{
    public TextRowAlignment Alignment { get; set; }


    public TextRowSpecs()
    {
        Alignment = TextRowAlignment.Top;
    }
}