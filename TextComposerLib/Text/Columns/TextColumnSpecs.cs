namespace TextComposerLib.Text.Columns;

/// <summary>
/// The horizontal alignment of cell texts inside a column of a
/// <see cref="TextColumnsComposer"/>
/// </summary>
public enum TextColumnAlignment
{
    /// <summary>Cell texts are padded on the right (flush left)</summary>
    Left,

    /// <summary>Cell texts are padded on the left (flush right)</summary>
    Right
}

internal sealed class TextColumnSpecs
{
    public TextColumnAlignment Alignment { get; set; }


    public TextColumnSpecs()
    {
        Alignment = TextColumnAlignment.Left;
    }
}