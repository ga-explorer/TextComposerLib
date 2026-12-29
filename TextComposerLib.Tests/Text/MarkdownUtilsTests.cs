using TextComposerLib.Text.Markdown;
using TextComposerLib.Text.Markdown.Tables;

namespace TextComposerLib.Tests.Text.Markdown;

/// <summary>
/// Validation tests for the Markdown utility extension methods and the
/// <see cref="MarkdownTable"/> composer.
/// </summary>
public class MarkdownUtilsTests
{
    [Fact]
    public void ToMarkdownHeader_Level2()
    {
        Assert.Equal("## Title" + Environment.NewLine, "Title".ToMarkdownHeader(2));
    }

    [Theory]
    [InlineData(0, "#")]
    [InlineData(1, "#")]
    [InlineData(6, "######")]
    [InlineData(9, "######")]
    public void ToMarkdownHeader_LevelIsClampedToRange(int level, string expectedPrefix)
    {
        Assert.Equal(
            expectedPrefix + " Title" + Environment.NewLine,
            "Title".ToMarkdownHeader(level)
        );
    }

    [Fact]
    public void ToMarkdownHeader_EmptyText()
    {
        Assert.Equal("# ", string.Empty.ToMarkdownHeader());
    }

    [Fact]
    public void ToMarkdownEmphasis_And_StrongEmphasis()
    {
        Assert.Equal("_text_", "text".ToMarkdownEmphasis());
        Assert.Equal("*text*", "text".ToMarkdownEmphasis(true));
        Assert.Equal("__text__", "text".ToMarkdownStrongEmphasis());
        Assert.Equal("**text**", "text".ToMarkdownStrongEmphasis(true));
    }

    [Fact]
    public void ToMarkdownTable_From2DArray_RendersAllRowsAndColumns()
    {
        //Regression: the 2D-array overload used GetUpperBound instead of GetLength,
        //dropping the last row and the last column
        var items = new[,] { { "a", "b", "c" }, { "d", "e", "f" } };

        var table = items.ToMarkdownTable();
        var text = table.ToString();

        Assert.Equal(3, table.ColumnsCount);
        Assert.Equal(2, table.RowsCount);
        Assert.Contains("|a    |b    |c    |", text);
        Assert.Contains("|d    |e    |f    |", text);
    }

    [Fact]
    public void ToMarkdownTable_From2DArray_HeaderAndSeparatorRows()
    {
        var items = new[,] { { "a" }, { "d" } };

        var text = items.ToMarkdownTable().ToString();

        //Empty default titles pad to the minimum column width of 5
        Assert.Contains("|     |", text);
        Assert.Contains("|:---:|", text);
    }

    [Fact]
    public void ToMarkdownTable_UseAsColumnTitles_CreatesOneTitledColumnPerItem()
    {
        //Regression: the titled columns used to be replaced by a single "0" column
        //containing all items
        var table = new[] { "A", "B" }.ToMarkdownTable(true);

        Assert.Equal(2, table.ColumnsCount);
        Assert.Equal("A", table["0"].ColumnTitle);
        Assert.Equal("B", table["1"].ColumnTitle);
        Assert.Equal(0, table.RowsCount);
        Assert.Empty(table.MarkdownRows);
        Assert.Contains("|A    |B    |", table.ToString());
    }

    [Fact]
    public void ToMarkdownTable_NotUseAsColumnTitles_PutsAllItemsInOneColumn()
    {
        var table = new[] { "A", "B" }.ToMarkdownTable(false);

        Assert.Equal(1, table.ColumnsCount);
        Assert.Equal(2, table.RowsCount);
        Assert.Equal("A", table["0"][0]);
        Assert.Equal("B", table["0"][1]);
    }

    [Fact]
    public void ToMarkdownTable_ParamsOverload_SingleColumn()
    {
        var table = MarkdownUtils.ToMarkdownTable("x", "y");

        Assert.Equal(1, table.ColumnsCount);
        Assert.Equal(2, table.RowsCount);
        Assert.Equal("x", table["0"][0]);
        Assert.Equal("y", table["0"][1]);
    }

    [Fact]
    public void MarkdownTable_EmptyTable_ToStringDoesNotThrow()
    {
        var table = new MarkdownTable();

        var text = table.ToString();

        Assert.Equal("||" + Environment.NewLine + "||" + Environment.NewLine, text);
    }

    [Fact]
    public void MarkdownTable_EmptyArray_IsSafe()
    {
        var table = MarkdownUtils.ToMarkdownTable(Array.Empty<string>());

        Assert.Equal(1, table.ColumnsCount);
        Assert.Equal(0, table.RowsCount);
    }

    [Fact]
    public void MarkdownTable_AddColumn_AndRows()
    {
        var table = new MarkdownTable();

        var column = table.AddColumn("a", "A");
        column.Add("x");

        Assert.Equal(1, table.ColumnsCount);
        Assert.Equal(1, table.RowsCount);
        Assert.Equal("A", table["a"].ColumnTitle);

        var text = table.ToString();
        Assert.Contains("|A    |", text);
        Assert.Contains("|x    |", text);
    }

    [Fact]
    public void MarkdownTable_AddColumn_SameName_ReplacesColumn()
    {
        var table = new MarkdownTable();

        table.AddColumn("a", "A");
        table.AddColumn("a", "B");

        Assert.Equal(1, table.ColumnsCount);
        Assert.Equal("B", table["a"].ColumnTitle);
    }

    [Fact]
    public void MarkdownTable_AddColumn_NullOrEmptyName_Throws()
    {
        var table = new MarkdownTable();

        Assert.Throws<ArgumentNullException>(() => table.AddColumn(null!));
        Assert.Throws<ArgumentNullException>(() => table.AddColumn("   "));
    }

    [Fact]
    public void MarkdownTable_TryGetColumn()
    {
        var table = new MarkdownTable();
        table.AddColumn("a", "A");

        Assert.True(table.TryGetColumn("a", out var byName));
        Assert.Equal("A", byName.ColumnTitle);

        Assert.False(table.TryGetColumn("missing", out var missing));
        Assert.Null(missing);
    }
}
