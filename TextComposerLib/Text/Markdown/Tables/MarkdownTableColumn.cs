namespace TextComposerLib.Text.Markdown.Tables;

/// <summary>
/// The horizontal alignment of the cell texts inside a Markdown table column
/// </summary>
public enum MarkdownTableColumnAlignment
{
    /// <summary>The column separator uses only dashes, like "-----"</summary>
    Left,

    /// <summary>The column separator is surrounded by colons, like ":---:"</summary>
    Center,

    /// <summary>The column separator ends with a colon, like "----:"</summary>
    Right
}

/// <summary>
/// A single column of a <see cref="MarkdownTable"/>: a list of cell texts with a name,
/// an optional rendered title, and a cell alignment. Cells are padded to the column's
/// Markdown width (at least 5 characters) when rendered.
/// </summary>
public sealed class MarkdownTableColumn : List<string>
{
    /// <summary>
    /// The order of this column inside its parent table
    /// </summary>
    public int ColumnIndex { get; internal set; }

    /// <summary>
    /// The unique name of this column inside its parent table
    /// </summary>
    public string ColumnName { get; private set; }

    /// <summary>
    /// The title text rendered in the title row of the table
    /// </summary>
    public string ColumnTitle { get; set; }

    /// <summary>
    /// The alignment of the cells inside this column (default is center)
    /// </summary>
    public MarkdownTableColumnAlignment ColumnAlignment { get; set; }
        = MarkdownTableColumnAlignment.Center;

    /// <summary>
    /// The rendered width of this column: the maximum of 5, the title length, and the
    /// longest non-empty escaped cell length (widths are computed from the escaped text
    /// that is actually rendered)
    /// </summary>
    public int MarkdownWidth
    {
        get
        {
            var minWidth = Math.Max(5, string.IsNullOrEmpty(ColumnTitle) ? 0 : EscapeCellText(ColumnTitle).Length);

            var items = this
                .Select(s => EscapeCellText(s))
                .Where(s => !string.IsNullOrEmpty(s))
                .ToArray();

            return items.Length == 0
                ? minWidth
                : Math.Max(items.Max(s => s.Length), minWidth);
        }
    }

    /// <summary>
    /// The title of this column, escaped for safe rendering inside a table row and
    /// padded to the column's Markdown width
    /// </summary>
    public string MarkdownTitle
        => EscapeCellText(ColumnTitle).PadRight(MarkdownWidth, ' ');

    /// <summary>
    /// The alignment separator row text of this column, like ":---:" for centered cells
    /// </summary>
    public string MarkdownSeparator
    {
        get
        {
            if (ColumnAlignment == MarkdownTableColumnAlignment.Left)
                return "".PadLeft(MarkdownWidth, '-');

            if (ColumnAlignment == MarkdownTableColumnAlignment.Right)
                return ":".PadLeft(MarkdownWidth, '-');

            return ":" + ":".PadLeft(MarkdownWidth - 1, '-');
        }
    }

    /// <summary>
    /// The cell texts of this column, each escaped for safe rendering inside a table row
    /// and padded to the column's Markdown width
    /// </summary>
    public IEnumerable<string> MarkdownItems
        => this.Select(s => EscapeCellText(s).PadRight(MarkdownWidth));


    internal MarkdownTableColumn(int index, string name, string title = "")
    {
        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(name.Trim()))
            throw new ArgumentNullException(nameof(name));

        ColumnIndex = index;
        ColumnName = name.Trim();
        ColumnTitle = title ?? "";
    }


    /// <summary>
    /// Escape the given cell text for safe rendering inside a Markdown table row: each
    /// new line (or carriage-return new-line pair) becomes a &lt;br&gt; tag, each pipe is
    /// backslash-escaped, and null becomes the empty string
    /// </summary>
    /// <param name="text">The raw cell text</param>
    /// <returns>The escaped cell text</returns>
    private static string EscapeCellText(string text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;

        return text
            .Replace("\r\n", "<br>")
            .Replace("\n", "<br>")
            .Replace("|", "\\|");
    }

    /// <summary>
    /// Get the cell text at the given row index, escaped for safe rendering inside a table
    /// row and padded to the column's Markdown width; out-of-range rows render as spaces
    /// </summary>
    /// <param name="index">The row index of the cell</param>
    /// <returns>The padded escaped cell text</returns>
    public string MarkdownItem(int index)
    {
        var text =
            (index < 0 || index >= Count)
                ? string.Empty
                : EscapeCellText(this[index]);

        return text.PadRight(MarkdownWidth);
    }
}