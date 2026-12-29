using System.Text;

namespace TextComposerLib.Text.Columns;

/// <summary>
/// A composer that arranges text into fixed columns. Each column is a list of cell
/// texts; cells are padded to the column's maximum width and rows are joined with the
/// <see cref="ColumnSeparator"/>. For example columns [a, bb] and [c] with separator
/// " | " produce "a  | c" and "bb | " on two lines.
/// </summary>
public sealed class TextColumnsComposer : IEnumerable<TextColumn>, ITextComposer
{
    internal class TextColumnsDataSpecs
    {
        private static string[][] ColumnDataToRowsOfLines(IEnumerable<string> columnData)
        {
            return new List<string[]>(columnData.Select(rowData => rowData.SplitLines())).ToArray();
        }

        private static string[][][] ColumnsDataToRowsOfLines(IEnumerable<List<string>> columnsData)
        {
            return new List<string[][]>(columnsData.Select(ColumnDataToRowsOfLines)).ToArray();
        }


        public int ColumnsCount { get; }

        public int RowsCount { get; }

        public int[] ColumnWidths { get; }

        public int[] RowHeights { get; }

        public string[][][] LinesMatrix { get; }


        public TextColumnsDataSpecs(TextColumn[] columnsData)
        {
            LinesMatrix = ColumnsDataToRowsOfLines(columnsData);

            ColumnsCount = columnsData.Length;
            RowsCount = columnsData.Max(c => c.Count);
            ColumnWidths = new int[ColumnsCount];
            RowHeights = new int[RowsCount];

            FillSizeArrays();
        }


        private void FillSizeArrays()
        {
            for (var colIndex = 0; colIndex < ColumnWidths.Length; colIndex++)
            {
                var curColumn = LinesMatrix[colIndex];

                ColumnWidths[colIndex] =
                    curColumn
                        .SelectMany(t => t.AsEnumerable())
                        .DefaultIfEmpty(string.Empty)
                        .Max(t => t.Length);

                for (var rowIndex = 0; rowIndex < curColumn.Length; rowIndex++)
                {
                    var curRowHeight = curColumn[rowIndex].Length;

                    if (curRowHeight > RowHeights[rowIndex])
                        RowHeights[rowIndex] = curRowHeight;
                }
            }
        }
    }



    private TextColumn[] _columnsData = Array.Empty<TextColumn>();

    private readonly TextColumnSpecs _defaultColumnSpecs;

    private readonly TextRowSpecs _defaultRowSpecs;

    private readonly Dictionary<int, TextColumnSpecs> _columnSpecsDictionary =
        new Dictionary<int, TextColumnSpecs>();

    private readonly Dictionary<int, TextRowSpecs> _rowSpecsDictionary =
        new Dictionary<int, TextRowSpecs>();


    /// <summary>
    /// The text inserted between each two adjacent columns in the generated text
    /// (defaults to an empty string)
    /// </summary>
    public string ColumnSeparator { get; set; } = string.Empty;

    /// <summary>
    /// The default alignment of the text inside all columns (used when no specific
    /// column alignment is set)
    /// </summary>
    public TextColumnAlignment DefaultColumnAlignment
    {
        get => _defaultColumnSpecs.Alignment;
        set => _defaultColumnSpecs.Alignment = value;
    }

    /// <summary>
    /// The default alignment of multi-line cell content inside all rows (used when no
    /// specific row alignment is set)
    /// </summary>
    public TextRowAlignment DefaultRowAlignment
    {
        get => _defaultRowSpecs.Alignment;
        set => _defaultRowSpecs.Alignment = value;
    }

    /// <summary>
    /// The number of columns in this composer
    /// </summary>
    public int ColumnsCount => _columnsData.Length;

    /// <summary>
    /// The number of rows in this composer (the maximum item count over all columns)
    /// </summary>
    public int RowsCount
    {
        get { return _columnsData.Max(c => c.Count); }
    }

    /// <summary>
    /// Get or set the cell text at the given row and column indices. Reading an
    /// out-of-range row yields an empty string; writing beyond the current row count
    /// pads the column with empty strings first.
    /// </summary>
    /// <param name="rowIndex">The row index</param>
    /// <param name="columnIndex">The column index</param>
    public string this[int rowIndex, int columnIndex]
    {
        get
        {
            //Reading out-of-range rows or columns yields an empty string
            if (columnIndex < 0 || columnIndex >= _columnsData.Length)
                return string.Empty;

            var column = _columnsData[columnIndex];

            if (rowIndex < 0 || rowIndex >= column.Count)
                return string.Empty;

            return column[rowIndex];
        }
        set
        {
            var column = _columnsData[columnIndex];

            if (rowIndex < 0)
                throw new IndexOutOfRangeException();

            if (rowIndex < column.Count)
                column[rowIndex] = value ?? string.Empty;

            else if (rowIndex == column.Count)
                column.Add(value ?? string.Empty);

            else
            {
                column.AddRange(
                    Enumerable.Repeat(string.Empty, rowIndex - column.Count)
                );

                column.Add(value ?? string.Empty);
            }
        }
    }


    /// <summary>
    /// Create a text columns composer with the given number of empty columns
    /// </summary>
    /// <param name="columnsCount">The number of columns</param>
    public TextColumnsComposer(int columnsCount)
    {
        _defaultColumnSpecs = new TextColumnSpecs();
        _defaultRowSpecs = new TextRowSpecs();

        Reset(columnsCount);
    }

    /// <summary>
    /// Create a text columns composer from a 2D array of strings where the first index
    /// is the row and the second is the column
    /// </summary>
    /// <param name="columnsData">The cell texts</param>
    public TextColumnsComposer(string[,] columnsData)
    {
        _defaultColumnSpecs = new TextColumnSpecs();
        _defaultRowSpecs = new TextRowSpecs();

        Reset(columnsData);
    }

    /// <summary>
    /// Create a text columns composer from an array of column item arrays
    /// </summary>
    /// <param name="columnsData">The columns data</param>
    public TextColumnsComposer(string[][] columnsData)
    {
        _defaultColumnSpecs = new TextColumnSpecs();
        _defaultRowSpecs = new TextRowSpecs();

        Reset(columnsData);
    }

    /// <summary>
    /// Create a text columns composer from a list of column item arrays
    /// </summary>
    /// <param name="columnsData">The columns data</param>
    public TextColumnsComposer(List<string[]> columnsData)
    {
        _defaultColumnSpecs = new TextColumnSpecs();
        _defaultRowSpecs = new TextRowSpecs();

        Reset(columnsData);
    }

    /// <summary>
    /// Create a text columns composer from an array of column item lists
    /// </summary>
    /// <param name="columnsData">The columns data</param>
    public TextColumnsComposer(List<string>[] columnsData)
    {
        _defaultColumnSpecs = new TextColumnSpecs();
        _defaultRowSpecs = new TextRowSpecs();

        Reset(columnsData);
    }

    /// <summary>
    /// Create a text columns composer by distributing the given items round-robin
    /// over the given number of columns
    /// </summary>
    /// <param name="columnsData">The items to distribute</param>
    /// <param name="columnsCount">The number of columns</param>
    public TextColumnsComposer(IEnumerable<string> columnsData, int columnsCount)
    {
        _defaultColumnSpecs = new TextColumnSpecs();
        _defaultRowSpecs = new TextRowSpecs();

        Reset(columnsData, columnsCount);
    }


    /// <summary>
    /// Clear the data in this composer and keep the current number of columns
    /// </summary>
    /// <returns></returns>
    public TextColumnsComposer Reset()
    {
        return Reset(_columnsData.Length);
    }

    /// <summary>
    /// Clear the data in this composer and reset its columns to the given number
    /// </summary>
    /// <param name="columnsCount"></param>
    /// <returns></returns>
    public TextColumnsComposer Reset(int columnsCount)
    {
        _columnsData = new TextColumn[columnsCount];

        for (var i = 0; i < columnsCount; i++)
            _columnsData[i] = new TextColumn();

        return this;
    }

    /// <summary>
    /// Reset the data in this composer using a normal 2D array of strings.
    /// The first index of the input array is for the row and the second for the column
    /// </summary>
    /// <param name="columnsData"></param>
    /// <returns></returns>
    public TextColumnsComposer Reset(string[,] columnsData)
    {
        var rowsCount = columnsData.GetUpperBound(0) + 1;
        var columnsCount = columnsData.GetUpperBound(1) + 1;

        Reset(columnsCount);

        for (var columnIndex = 0; columnIndex < columnsCount; columnIndex++)
        for (var rowIndex = 0; rowIndex < rowsCount; rowIndex++)
            _columnsData[columnIndex].Add(columnsData[rowIndex, columnIndex] ?? string.Empty);

        return this;
    }

    /// <summary>
    /// Reset the data of this composer using an array of columns. Each column is an array of strings
    /// in the rows of the column.
    /// </summary>
    /// <param name="columnsData"></param>
    /// <returns></returns>
    public TextColumnsComposer Reset(string[][] columnsData)
    {
        var columnsCount = columnsData.Length;

        Reset(columnsCount);

        for (var columnIndex = 0; columnIndex < columnsCount; columnIndex++)
        {
            var columnData = columnsData[columnIndex];

            if (columnData != null && columnData.Length > 0)
                _columnsData[columnIndex].AddRange(columnData);
        }

        return this;
    }

    /// <summary>
    /// Reset the data of this composer using a list of columns. Each column is an array of strings
    /// in the rows of the column.
    /// </summary>
    /// <param name="columnsData"></param>
    /// <returns></returns>
    public TextColumnsComposer Reset(List<string[]> columnsData)
    {
        var columnsCount = columnsData.Count;

        Reset(columnsCount);

        for (var columnIndex = 0; columnIndex < columnsCount; columnIndex++)
        {
            var columnData = columnsData[columnIndex];

            if (columnData != null && columnData.Length > 0)
                _columnsData[columnIndex].AddRange(columnData);
        }

        return this;
    }

    /// <summary>
    /// Reset the data of this composer using a list of columns. Each column is an array of strings
    /// in the rows of the column.
    /// </summary>
    /// <param name="columnsData"></param>
    /// <returns></returns>
    public TextColumnsComposer Reset(params List<string>[] columnsData)
    {
        var columnsCount = columnsData.Length;

        Reset(columnsCount);

        for (var columnIndex = 0; columnIndex < columnsCount; columnIndex++)
        {
            var columnData = columnsData[columnIndex];

            if (columnData != null && columnData.Count > 0)
                _columnsData[columnIndex].AddRange(columnData);
        }

        return this;
    }

    /// <summary>
    /// Reset the data of this composer by distributing the given items round-robin
    /// over the given number of columns
    /// </summary>
    /// <param name="columnsData">The items to distribute</param>
    /// <param name="columnsCount">The number of columns</param>
    /// <returns>This composer</returns>
    public TextColumnsComposer Reset(IEnumerable<string> columnsData, int columnsCount)
    {
        var textArray = new List<string>[columnsCount];

        for (var i = 0; i < columnsCount; i++)
            textArray[i] = new List<string>();

        var col = 0;
        foreach (var value in columnsData)
        {
            textArray[col].Add(value);

            col++;
            if (col >= columnsCount) col = 0;
        }

        return Reset(textArray);
    }


    /// <summary>
    /// Get the column with the given index
    /// </summary>
    /// <param name="columnIndex">The column index</param>
    /// <returns>The column object</returns>
    public TextColumn GetTextColumn(int columnIndex)
    {
        return _columnsData[columnIndex];
    }

    /// <summary>
    /// Add the given strings to this composer as the last item in each column
    /// </summary>
    /// <param name="rowData"></param>
    /// <returns></returns>
    public TextColumnsComposer AppendToColumns(params string[] rowData)
    {
        var columnIndex = 0;

        foreach (var text in rowData)
        {
            if (columnIndex >= ColumnsCount) break;

            _columnsData[columnIndex++].Add(text);
        }

        return this;
    }

    /// <summary>
    /// Add the given strings to this composer as the last item in each column
    /// </summary>
    /// <param name="rowData"></param>
    /// <returns></returns>
    public TextColumnsComposer AppendToColumns(IEnumerable<string> rowData)
    {
        var columnIndex = 0;

        foreach (var text in rowData)
        {
            if (columnIndex >= ColumnsCount) break;

            _columnsData[columnIndex++].Add(text);
        }

        return this;
    }

    /// <summary>
    /// Add the given number of empty strings to the end of each column
    /// </summary>
    /// <param name="count">The number of empty strings to add</param>
    /// <returns>This composer</returns>
    public TextColumnsComposer AppendEmptyStringsToColumns(int count = 1)
    {
        if (count == 1)
        {
            foreach (var column in _columnsData)
                column.Add(string.Empty);

            return this;
        }

        foreach (var column in _columnsData)
            column.AddRange(Enumerable.Repeat(string.Empty, count));

        return this;
    }

    /// <summary>
    /// Add the given strings as the last row of this composer
    /// </summary>
    /// <param name="rowData">The cell texts of the new row</param>
    /// <returns>This composer</returns>
    public TextColumnsComposer AddAsLastRow(params string[] rowData)
    {
        var rowIndex = RowsCount;
        var columnIndex = 0;

        foreach (var text in rowData)
        {
            if (columnIndex >= ColumnsCount) break;

            this[rowIndex, columnIndex] = text;

            columnIndex++;
        }

        return this;
    }

    /// <summary>
    /// Add the given strings as the last row of this composer
    /// </summary>
    /// <param name="rowData">The cell texts of the new row</param>
    /// <returns>This composer</returns>
    public TextColumnsComposer AddAsLastRow(IEnumerable<string> rowData)
    {
        var rowIndex = RowsCount;
        var columnIndex = 0;

        foreach (var text in rowData)
        {
            if (columnIndex >= ColumnsCount) break;

            this[rowIndex, columnIndex] = text;

            columnIndex++;
        }

        return this;
    }


    /// <summary>
    /// Get the text alignment used inside the column with the given index
    /// </summary>
    /// <param name="columnIndex">The column index</param>
    /// <returns>The column text alignment</returns>
    public TextColumnAlignment GetColumnAlignment(int columnIndex)
    {
        if (columnIndex < 0 || columnIndex >= _columnsData.Length)
            throw new IndexOutOfRangeException();

        return
            _columnSpecsDictionary.TryGetValue(columnIndex, out var columnSpecs)
                ? columnSpecs.Alignment
                : _defaultColumnSpecs.Alignment;
    }

    /// <summary>
    /// Get the multi-line content alignment used inside the row with the given index
    /// </summary>
    /// <param name="rowIndex">The row index</param>
    /// <returns>The row content alignment</returns>
    public TextRowAlignment GetRowAlignment(int rowIndex)
    {
        if (rowIndex < 0)
            throw new IndexOutOfRangeException();

        return
            _rowSpecsDictionary.TryGetValue(rowIndex, out var rowSpecs)
                ? rowSpecs.Alignment
                : _defaultRowSpecs.Alignment;
    }


    /// <summary>
    /// Set the text alignment used inside the column with the given index
    /// </summary>
    /// <param name="alignment">The column text alignment</param>
    /// <param name="columnIndex">The column index</param>
    /// <returns>This composer</returns>
    public TextColumnsComposer SetColumnAlignment(TextColumnAlignment alignment, int columnIndex)
    {
        if (columnIndex < 0 || columnIndex >= _columnsData.Length)
            throw new IndexOutOfRangeException();

        if (_columnSpecsDictionary.TryGetValue(columnIndex, out var columnSpecs) == false)
        {
            columnSpecs = new TextColumnSpecs();
            _columnSpecsDictionary.Add(columnIndex, columnSpecs);
        }

        columnSpecs.Alignment = alignment;

        return this;
    }

    /// <summary>
    /// Set the text alignment used inside the columns with the given indices
    /// </summary>
    /// <param name="alignment">The column text alignment</param>
    /// <param name="columnIndexList">The column indices</param>
    /// <returns>This composer</returns>
    public TextColumnsComposer SetColumnAlignment(TextColumnAlignment alignment, params int[] columnIndexList)
    {
        foreach (var columnIndex in columnIndexList)
            SetColumnAlignment(alignment, columnIndex);

        return this;
    }

    /// <summary>
    /// Set the multi-line content alignment used inside the row with the given index
    /// </summary>
    /// <param name="alignment">The row content alignment</param>
    /// <param name="rowIndex">The row index</param>
    /// <returns>This composer</returns>
    public TextColumnsComposer SetRowAlignment(TextRowAlignment alignment, int rowIndex)
    {
        if (rowIndex < 0)
            throw new IndexOutOfRangeException();

        if (_rowSpecsDictionary.TryGetValue(rowIndex, out var rowSpecs) == false)
        {
            rowSpecs = new TextRowSpecs();
            _rowSpecsDictionary.Add(rowIndex, rowSpecs);
        }

        rowSpecs.Alignment = alignment;

        return this;
    }

    /// <summary>
    /// Set the multi-line content alignment used inside the rows with the given indices
    /// </summary>
    /// <param name="alignment">The row content alignment</param>
    /// <param name="rowIndexList">The row indices</param>
    /// <returns>This composer</returns>
    public TextColumnsComposer SetRowAlignment(TextRowAlignment alignment, params int[] rowIndexList)
    {
        foreach (var rowIndex in rowIndexList)
            SetRowAlignment(alignment, rowIndex);

        return this;
    }


    private string[] GetTextLineParts(TextColumnsDataSpecs specs, int rowIndex, int lineIndex)
    {
        var rowTextArray = new string[ColumnsCount];

        for (var columnIndex = 0; columnIndex < ColumnsCount; columnIndex++)
        {
            var columnData = specs.LinesMatrix[columnIndex];
            var columnAlignment = GetColumnAlignment(columnIndex);
            var columnWidth = specs.ColumnWidths[columnIndex];

            if (rowIndex >= columnData.Length)
            {
                rowTextArray[columnIndex] = new string(' ', columnWidth);
                continue;
            }

            var rowData = columnData[rowIndex];
            var rowAlignment = GetRowAlignment(rowIndex);

            if (
                (rowAlignment == TextRowAlignment.Top && lineIndex >= rowData.Length) ||
                (rowAlignment == TextRowAlignment.Bottom && lineIndex < specs.RowHeights[rowIndex] - rowData.Length)
            )
            {
                rowTextArray[columnIndex] = new string(' ', columnWidth);

                continue;
            }

            var lineText =
                rowAlignment == TextRowAlignment.Top
                    ? rowData[lineIndex]
                    : rowData[lineIndex - (specs.RowHeights[rowIndex] - rowData.Length)];

            rowTextArray[columnIndex] =
                columnAlignment == TextColumnAlignment.Right
                    ? lineText.PadLeft(columnWidth)
                    : lineText.PadRight(columnWidth);
        }

        return rowTextArray;
    }

    /// <summary>
    /// Generate the full text of all columns: each cell is padded to its column width
    /// (respecting the column and row alignments), cells are joined with the column
    /// separator, and rows are placed on separate lines
    /// </summary>
    /// <returns>The generated multi-line text</returns>
    public string GenerateText()
    {
        var tableSpecs = new TextColumnsDataSpecs(_columnsData);

        var s = new StringBuilder();

        for (var rowIndex = 0; rowIndex < tableSpecs.RowsCount; rowIndex++)
        {
            var rowHeight = tableSpecs.RowHeights[rowIndex];

            for (var lineIndex = 0; lineIndex < rowHeight; lineIndex++)
                s.AppendLine(
                    GetTextLineParts(tableSpecs, rowIndex, lineIndex)
                        .Concatenate(ColumnSeparator ?? string.Empty)
                );
        }

        //Remove the trailing new-line; the builder may be empty when there are no rows
        if (s.Length >= Environment.NewLine.Length)
            s.Length -= Environment.NewLine.Length;

        return s.ToString();
    }

    /// <summary>
    /// Get an enumerator over the columns of this composer
    /// </summary>
    /// <returns>The columns enumerator</returns>
    public IEnumerator<TextColumn> GetEnumerator()
    {
        return _columnsData.AsEnumerable().GetEnumerator();
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return _columnsData.GetEnumerator();
    }


    /// <summary>
    /// Get the full text of this composer (same as <see cref="GenerateText"/>)
    /// </summary>
    /// <returns>The generated multi-line text</returns>
    public override string ToString()
    {
        return GenerateText();
    }

    /// <summary>
    /// Generate the full text of all columns (same as <see cref="GenerateText"/>) without
    /// clearing the columns data
    /// </summary>
    /// <returns>The generated multi-line text</returns>
    string ITextComposer.GenerateText()
    {
        return GenerateText();
    }

    /// <summary>
    /// Clear the data in this composer (same as <see cref="Reset()"/>), keeping the
    /// current number of columns and the alignment and separator configuration
    /// </summary>
    void ITextComposer.ClearText()
    {
        Reset();
    }
}