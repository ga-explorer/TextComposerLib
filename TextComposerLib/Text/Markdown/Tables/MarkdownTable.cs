using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace TextComposerLib.Text.Markdown.Tables;

/// <summary>
/// A Markdown pipe table: a set of named columns, each a list of cell texts with an
/// optional title and alignment. The table renders as a title row, an alignment separator
/// row, and one row per table row, all in the pipe format like "| a | b |".
/// </summary>
public sealed class MarkdownTable
{
    private readonly Dictionary<string, MarkdownTableColumn> _columnsDictionary
        = new Dictionary<string, MarkdownTableColumn>();


    /// <summary>
    /// The columns of this table ordered by their column index
    /// </summary>
    public IEnumerable<MarkdownTableColumn> Columns
        => _columnsDictionary.Values.OrderBy(c => c.ColumnIndex);

    /// <summary>
    /// The number of columns in this table
    /// </summary>
    public int ColumnsCount
        => _columnsDictionary.Count;

    /// <summary>
    /// The Markdown title row of this table, like "| a | b |"
    /// </summary>
    public string MarkdownTitle
        => Columns
            .Select(c => c.MarkdownTitle)
            .Concatenate("|", "|", "|");

    /// <summary>
    /// The Markdown alignment separator row of this table, like "|:---:|:---:|"
    /// </summary>
    public string MarkdownSeparator
        => Columns
            .Select(c => c.MarkdownSeparator)
            .Concatenate("|", "|", "|");

    /// <summary>
    /// The number of rows in this table (the maximum cell count over all columns)
    /// </summary>
    public int RowsCount
        => _columnsDictionary.Max(p => p.Value.Count);

    /// <summary>
    /// The total number of characters of the widest rendered row of this table
    /// </summary>
    public int MarkdownWidth
        => 1 + _columnsDictionary.Count + _columnsDictionary.Sum(p => p.Value.MarkdownWidth);

    /// <summary>
    /// The total number of rendered rows of this table (title, separator, and data rows)
    /// </summary>
    public int MarkdownHeight
        => 2 + RowsCount;

    /// <summary>
    /// The Markdown data rows of this table, like "| a | b |", one per table row
    /// </summary>
    public IEnumerable<string> MarkdownRows
    {
        get
        {
            if (_columnsDictionary.Count == 0) yield break;

            var rowsCount = _columnsDictionary.Max(p => p.Value.Count);

            for (var r = 0; r < rowsCount; r++)
            {
                var r1 = r; //To prevent 'Access to modified closure' warning

                yield return
                    Columns
                        .Select(c => c.MarkdownItem(r1))
                        .Concatenate("|", "|", "|");
            }
        }
    }

    /// <summary>
    /// Get the column with the given name
    /// </summary>
    /// <param name="name">The column name</param>
    /// <exception cref="KeyNotFoundException">When no column with the given name exists</exception>
    public MarkdownTableColumn this[string name]
        => _columnsDictionary[name];

    /// <summary>
    /// Get the column with the given index
    /// </summary>
    /// <param name="index">The column index</param>
    /// <exception cref="InvalidOperationException">When no column with the given index exists</exception>
    public MarkdownTableColumn this[int index]
        => _columnsDictionary.First(p => p.Value.ColumnIndex == index).Value;


    /// <summary>
    /// Remove all columns from this table
    /// </summary>
    /// <returns>This table</returns>
    public MarkdownTable Clear()
    {
        _columnsDictionary.Clear();

        return this;
    }

    /// <summary>
    /// Add a new column with the given name and optional title. Adding a column with an
    /// existing name replaces that column (keeping its position) with an empty one.
    /// </summary>
    /// <param name="name">The unique column name</param>
    /// <param name="title">The column title rendered in the title row</param>
    /// <returns>The added column</returns>
    public MarkdownTableColumn AddColumn(string name, string title = "")
    {
        if (_columnsDictionary.TryGetValue(name, out var column))
        {
            var order = column.ColumnIndex;
            column = new MarkdownTableColumn(order, name, title);
            _columnsDictionary[name] = column;
        }
        else
        {
            var order = _columnsDictionary.Count;
            column = new MarkdownTableColumn(order, name, title);
            _columnsDictionary.Add(name, column);
        }
                
        return column;
    }

    /// <summary>
    /// Add a new column with the given name, alignment, and optional title. Adding a
    /// column with an existing name replaces that column (keeping its position) with an empty one.
    /// </summary>
    /// <param name="name">The unique column name</param>
    /// <param name="alignment">The cell alignment inside the column</param>
    /// <param name="title">The column title rendered in the title row</param>
    /// <returns>The added column</returns>
    public MarkdownTableColumn AddColumn(string name, MarkdownTableColumnAlignment alignment, string title = "")
    {
        if (_columnsDictionary.TryGetValue(name, out var column))
        {
            var order = column.ColumnIndex;
            column = new MarkdownTableColumn(order, name, title) { ColumnAlignment = alignment };
            _columnsDictionary[name] = column;
        }
        else
        {
            var order = _columnsDictionary.Count;
            column = new MarkdownTableColumn(order, name, title) { ColumnAlignment = alignment };
            _columnsDictionary.Add(name, column);
        }

        return column;
    }

    /// <summary>
    /// Try to get the column with the given name
    /// </summary>
    /// <param name="name">The column name</param>
    /// <param name="column">The found column, or null when not found</param>
    public bool TryGetColumn(string name, [MaybeNullWhen(false)] out MarkdownTableColumn column)
    {
        return _columnsDictionary.TryGetValue(name, out column);
    }

    /// <summary>
    /// Try to get the column with the given index
    /// </summary>
    /// <param name="index">The column index</param>
    /// <param name="column">The found column, or null when not found</param>
    public bool TryGetColumn(int index, out MarkdownTableColumn column)
    {
        column = _columnsDictionary.FirstOrDefault(p => p.Value.ColumnIndex == index).Value;

        return column != null;
    }

    /// <summary>
    /// Change the index of the column with the given name, shifting the indices of the
    /// columns between the old and new positions
    /// </summary>
    /// <param name="name">The name of the column to move</param>
    /// <param name="newIndex">The new index of the column</param>
    /// <returns>This table</returns>
    public MarkdownTable SetColumnIndex(string name, int newIndex)
    {
        var column = _columnsDictionary[name];
        var oldIndex = column.ColumnIndex;

        if (newIndex == column.ColumnIndex) return this;

        //Modify indices of columns between new and old column index
        if (newIndex > oldIndex)
        {
            foreach (var col in _columnsDictionary.Values)
                if (col.ColumnIndex > oldIndex && col.ColumnIndex < newIndex)
                    col.ColumnIndex--;
        }
        else
        {
            foreach (var col in _columnsDictionary.Values)
                if (col.ColumnIndex < oldIndex && col.ColumnIndex > newIndex)
                    col.ColumnIndex++;
        }

        column.ColumnIndex = newIndex;

        return this;
    }

    /// <summary>
    /// Change the index of the column with the given old index, shifting the indices of
    /// the columns between the old and new positions
    /// </summary>
    /// <param name="oldIndex">The current index of the column to move</param>
    /// <param name="newIndex">The new index of the column</param>
    /// <returns>This table</returns>
    public MarkdownTable SetColumnIndex(int oldIndex, int newIndex)
    {
        var column = this[oldIndex];

        if (newIndex == column.ColumnIndex) return this;

        //Modify indices of columns between new and old column index
        if (newIndex > oldIndex)
        {
            foreach (var col in _columnsDictionary.Values)
                if (col.ColumnIndex > oldIndex && col.ColumnIndex < newIndex)
                    col.ColumnIndex--;
        }
        else
        {
            foreach (var col in _columnsDictionary.Values)
                if (col.ColumnIndex < oldIndex && col.ColumnIndex > newIndex)
                    col.ColumnIndex++;
        }

        column.ColumnIndex = newIndex;

        return this;
    }

    /// <summary>
    /// Remove the column with the given name from this table
    /// </summary>
    /// <param name="name">The column name</param>
    /// <returns>True if the column was found and removed</returns>
    public bool RemoveColumn(string name)
    {
        return _columnsDictionary.Remove(name);
    }

    /// <summary>
    /// Remove the column with the given index from this table
    /// </summary>
    /// <param name="index">The column index</param>
    /// <returns>True if the column was found and removed</returns>
    public bool RemoveColumn(int index)
    {
        return _columnsDictionary.Remove(this[index].ColumnName);
    }

    /// <summary>
    /// Render this table as Markdown: the title row, the alignment separator row, and one
    /// line per data row, each ending with a new line
    /// </summary>
    /// <returns>The rendered Markdown table</returns>
    public override string ToString()
    {
        var s = new StringBuilder();

        s.AppendLine(MarkdownTitle);
        s.AppendLine(MarkdownSeparator);

        foreach (var row in MarkdownRows)
            s.AppendLine(row);

        return s.ToString();
    }
}