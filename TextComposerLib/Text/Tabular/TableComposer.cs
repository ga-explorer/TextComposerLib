using System.Text;
using TextComposerLib.Text.Linear;

namespace TextComposerLib.Text.Tabular;

/// <summary>
/// A simple table composer: a 2D grid of string cells with per-row and per-column header
/// info. The ToString method renders the table as aligned, fixed-width text.
///
/// Layout rules:
/// <list type="bullet">
/// <item>When <see cref="RenderByRows"/> is true (the default) each table row is rendered
/// as one output line, preceded by a header line of column headers.</item>
/// <item>When <see cref="RenderByColumns"/> is true the table is transposed before
/// rendering: each table column becomes one output line (the row and column headers swap
/// roles) and the same layout rules are then applied to the transposed grid.</item>
/// <item>The first cell of each line is the row header (or the column header when
/// rendering by columns); the remaining cells are the table cells. Every cell is padded
/// with spaces to its column width, including the last cell of a line.</item>
/// <item>Column widths are computed per column from all its cells and its header. When
/// <see cref="EqualColumnWidths"/> is true, all columns (including the header column) use
/// the width of the widest column instead.</item>
/// <item>Adjacent cells in a line are separated by <see cref="ColumnSeparator"/>
/// (a single space by default).</item>
/// <item>When <see cref="RowSeparator"/> is non-empty, a line made of the separator text
/// repeated (and truncated if needed) to span exactly the rendered grid width is inserted
/// between the header line and the first row, and between each two consecutive row lines.
/// By default it is empty and no separator lines are rendered.</item>
/// </list>
/// </summary>
public sealed class TableComposer
{

    /// <summary>
    /// The header info objects of the table rows
    /// </summary>
    public TableComposerRow[] RowsInfo { get; }

    /// <summary>
    /// The header info objects of the table columns
    /// </summary>
    public TableComposerColumn[] ColumnsInfo { get; }

    /// <summary>
    /// The 2D array of cell texts (first index is the row, second is the column)
    /// </summary>
    public string[,] Items { get; }

    /// <summary>
    /// If true (the default) each table row is rendered as one output line. If false the
    /// table is transposed and each table column is rendered as one output line instead
    /// </summary>
    public bool RenderByRows { get; set; } = true;


    /// <summary>
    /// The number of rows in this table
    /// </summary>
    public int Rows => RowsInfo.Length;

    /// <summary>
    /// The number of columns in this table
    /// </summary>
    public int Columns => ColumnsInfo.Length;

    /// <summary>
    /// The inverse of <see cref="RenderByRows"/>: when set to true the table is
    /// transposed and each table column is rendered as one output line
    /// </summary>
    public bool RenderByColumns
    {
        get => !RenderByRows;
        set => RenderByRows = !value;
    }

    /// <summary>
    /// The text inserted between each two adjacent cells of a rendered line
    /// (a single space by default)
    /// </summary>
    public string ColumnSeparator { get; set; } = " ";

    /// <summary>
    /// When non-empty, a line of this text repeated to span the rendered grid width is
    /// inserted between each two consecutive rendered lines. The default is an empty
    /// string, meaning no row separator lines are rendered
    /// </summary>
    public string RowSeparator { get; set; } = string.Empty;

    /// <summary>
    /// If true all columns (including the header column) are padded to the width of the
    /// widest column instead of using per-column widths. Defaults to false
    /// </summary>
    public bool EqualColumnWidths { get; set; }


    /// <summary>
    /// Create a table composer with the given number of rows and columns. All cells are
    /// initialized to null and all headers to empty strings.
    /// </summary>
    /// <param name="rows">The number of rows</param>
    /// <param name="columns">The number of columns</param>
    public TableComposer(int rows, int columns)
    {
        Items = new string[rows, columns];

        RowsInfo = new TableComposerRow[rows];
        for (var i = 0; i < rows; i++)
        {
            RowsInfo[i] = new TableComposerRow();
        }

        ColumnsInfo = new TableComposerColumn[columns];
        for (var i = 0; i < columns; i++)
        {
            ColumnsInfo[i] = new TableComposerColumn();
        }
    }


    private string RenderCell(string itemText, int itemWidth)
    {
        return (itemText ?? string.Empty).PadRight(itemWidth);
    }

    /// <summary>
    /// Render a single line of the table: the given cells (already padded to their
    /// column widths), separated by the column separator
    /// </summary>
    /// <param name="cells">The cell texts of the line</param>
    /// <returns>The rendered line text</returns>
    private string RenderLine(string[] cells)
    {
        return string.Join(ColumnSeparator, cells);
    }

    /// <summary>
    /// Render this table as fixed-width aligned text (see the class documentation for the
    /// exact layout rules). Each rendered line is terminated by a new line. Returns an
    /// empty string when there are no rows or no columns.
    /// </summary>
    /// <returns>The rendered table text</returns>
    public override string ToString()
    {
        //Nothing to render when there are no rows or no columns
        if (RowsInfo.Length == 0 || ColumnsInfo.Length == 0)
            return string.Empty;

        //When rendering by columns the table is transposed: the roles of rows and
        //columns (and their headers) are swapped, then the same rendering is applied
        var lineCount = RenderByRows ? Rows : Columns;
        var cellCount = RenderByRows ? Columns : Rows;

        string LineHeader(int lineIndex)
        {
            return RenderByRows ? RowsInfo[lineIndex].Header : ColumnsInfo[lineIndex].Header;
        }

        string TopHeader(int cellIndex)
        {
            return RenderByRows ? ColumnsInfo[cellIndex].Header : RowsInfo[cellIndex].Header;
        }

        string Cell(int lineIndex, int cellIndex)
        {
            return RenderByRows ? Items[lineIndex, cellIndex] : Items[cellIndex, lineIndex];
        }

        //Compute the width of the leading header column from its headers
        //(the top-left corner cell is always empty)
        var headerColumnWidth = 0;
        for (var i = 0; i < lineCount; i++)
        {
            var headerLength = (LineHeader(i) ?? string.Empty).Length;
            if (headerLength > headerColumnWidth)
                headerColumnWidth = headerLength;
        }

        //Compute the per-column widths from each column's cells and header
        var columnWidths = new int[cellCount];
        for (var c = 0; c < cellCount; c++)
        {
            var width = (TopHeader(c) ?? string.Empty).Length;

            for (var r = 0; r < lineCount; r++)
            {
                var cell = Cell(r, c) ?? string.Empty;
                if (cell.Length > width)
                    width = cell.Length;
            }

            columnWidths[c] = width;
        }

        //When requested, all columns get the width of the widest column
        //(the header column included)
        if (EqualColumnWidths)
        {
            var maxWidth = headerColumnWidth;
            for (var c = 0; c < cellCount; c++)
                if (columnWidths[c] > maxWidth)
                    maxWidth = columnWidths[c];

            headerColumnWidth = maxWidth;

            for (var c = 0; c < cellCount; c++)
                columnWidths[c] = maxWidth;
        }

        //The total width of a rendered line, used to span the row separator lines
        var gridWidth = headerColumnWidth;
        for (var c = 0; c < cellCount; c++)
            gridWidth += columnWidths[c];

        gridWidth += cellCount * (ColumnSeparator ?? string.Empty).Length;

        var composer = new LinearTextComposer();

        //Add the line of column headers (the leading cell is the empty top-left corner)
        var headerCells = new string[cellCount + 1];
        headerCells[0] = RenderCell(string.Empty, headerColumnWidth);
        for (var c = 0; c < cellCount; c++)
            headerCells[c + 1] = RenderCell(TopHeader(c), columnWidths[c]);

        composer.AppendLine(RenderLine(headerCells));

        //Add the row separator line after the header line when enabled
        if (!string.IsNullOrEmpty(RowSeparator))
            composer.AppendLine(CreateRowSeparatorLine(gridWidth));

        //Add rows
        for (var r = 0; r < lineCount; r++)
        {
            var cells = new string[cellCount + 1];
            cells[0] = RenderCell(LineHeader(r), headerColumnWidth);
            for (var c = 0; c < cellCount; c++)
                cells[c + 1] = RenderCell(Cell(r, c), columnWidths[c]);

            composer.AppendLine(RenderLine(cells));

            //Add a row separator line between each two consecutive rows when enabled
            if (!string.IsNullOrEmpty(RowSeparator) && r < lineCount - 1)
                composer.AppendLine(CreateRowSeparatorLine(gridWidth));
        }

        return composer.ToString();
    }

    /// <summary>
    /// Create a row separator line: the row separator text repeated (and truncated if
    /// needed) to span exactly the given grid width
    /// </summary>
    /// <param name="gridWidth">The total width of a rendered line</param>
    /// <returns>The separator line text</returns>
    private string CreateRowSeparatorLine(int gridWidth)
    {
        var s = new StringBuilder(gridWidth);

        while (s.Length < gridWidth)
            s.Append(RowSeparator);

        s.Length = gridWidth;

        return s.ToString();
    }
}
