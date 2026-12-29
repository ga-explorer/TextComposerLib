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

    [Fact]
    public void ToMarkdownEscaped_EscapesEverySpecialCharacter()
    {
        //The backslash plus every Markdown special character of the escape set
        const string specialChars = "\\`*_{}[]()#+-.!|<>";

        var expected = string.Concat(specialChars.Select(c => "\\" + c));

        Assert.Equal(expected, specialChars.ToMarkdownEscaped());
    }

    [Fact]
    public void ToMarkdownEscaped_MixedText()
    {
        Assert.Equal("a\\_b \\*c\\* \\|d\\|", "a_b *c* |d|".ToMarkdownEscaped());
    }

    [Fact]
    public void ToMarkdownEscaped_PlainTextIsUnchanged()
    {
        Assert.Equal("hello world 123:", "hello world 123:".ToMarkdownEscaped());
    }

    [Fact]
    public void ToMarkdownEscaped_NullAndEmptyReturnEmpty()
    {
        Assert.Equal(string.Empty, MarkdownUtils.ToMarkdownEscaped(null!));
        Assert.Equal(string.Empty, string.Empty.ToMarkdownEscaped());
    }

    [Fact]
    public void ToMarkdownBulletItem_Level1()
    {
        Assert.Equal("- item", "item".ToMarkdownBulletItem());
    }

    [Fact]
    public void ToMarkdownBulletItem_Level2()
    {
        Assert.Equal("  - item", "item".ToMarkdownBulletItem(2));
    }

    [Theory]
    [InlineData(0, "")]
    [InlineData(1, "")]
    [InlineData(2, "  ")]
    [InlineData(3, "    ")]
    [InlineData(6, "          ")]
    [InlineData(9, "          ")]
    public void ToMarkdownBulletItem_LevelIsClampedToRange(int level, string expectedIndent)
    {
        Assert.Equal(expectedIndent + "- item", "item".ToMarkdownBulletItem(level));
    }

    [Fact]
    public void ToMarkdownOrderedItem_DefaultNumberAndLevel()
    {
        Assert.Equal("1. item", "item".ToMarkdownOrderedItem());
    }

    [Fact]
    public void ToMarkdownOrderedItem_CustomNumber()
    {
        Assert.Equal("3. item", "item".ToMarkdownOrderedItem(3));
    }

    [Fact]
    public void ToMarkdownOrderedItem_Level2()
    {
        Assert.Equal("   1. item", "item".ToMarkdownOrderedItem(1, 2));
    }

    [Fact]
    public void ToMarkdownOrderedItem_NumberAndLevel2()
    {
        Assert.Equal("   5. item", "item".ToMarkdownOrderedItem(5, 2));
    }

    [Theory]
    [InlineData(0, "")]
    [InlineData(1, "")]
    [InlineData(2, "   ")]
    [InlineData(6, "               ")]
    [InlineData(9, "               ")]
    public void ToMarkdownOrderedItem_LevelIsClampedToRange(int level, string expectedIndent)
    {
        Assert.Equal(expectedIndent + "2. item", "item".ToMarkdownOrderedItem(2, level));
    }

    [Fact]
    public void ToMarkdownTaskItem_NotCompleted()
    {
        Assert.Equal("- [ ] item", "item".ToMarkdownTaskItem());
    }

    [Fact]
    public void ToMarkdownTaskItem_Completed()
    {
        Assert.Equal("- [x] item", "item".ToMarkdownTaskItem(true));
    }

    [Fact]
    public void ToMarkdownTaskItem_CompletedLevel2()
    {
        Assert.Equal("  - [x] item", "item".ToMarkdownTaskItem(true, 2));
    }

    [Fact]
    public void ToMarkdownTaskItem_NotCompletedLevel3()
    {
        Assert.Equal("    - [ ] item", "item".ToMarkdownTaskItem(false, 3));
    }

    [Fact]
    public void ToMarkdownFootnoteReference_()
    {
        Assert.Equal("[^1]", "1".ToMarkdownFootnoteReference());
    }

    [Fact]
    public void ToMarkdownFootnoteReference_NoteLabel()
    {
        Assert.Equal("[^note]", "note".ToMarkdownFootnoteReference());
    }

    [Fact]
    public void ToMarkdownFootnote_()
    {
        Assert.Equal("[^1]: the footnote text", "1".ToMarkdownFootnote("the footnote text"));
    }

    [Fact]
    public void ToMarkdownFootnote_NoteLabel()
    {
        Assert.Equal("[^note]: the footnote text", "note".ToMarkdownFootnote("the footnote text"));
    }

    [Fact]
    public void ToMarkdownLineBreak_ReturnsExactlyTwoSpaces()
    {
        Assert.Equal("  ", MarkdownUtils.ToMarkdownLineBreak());
    }

    [Fact]
    public void ToMarkdownBlockquote_Level1_IsUnchanged()
    {
        Assert.Equal("> text" + Environment.NewLine, "text".ToMarkdownBlockquote());
        Assert.Equal("> ", string.Empty.ToMarkdownBlockquote());
    }

    [Fact]
    public void ToMarkdownBlockquote_Level2()
    {
        Assert.Equal(">> text" + Environment.NewLine, "text".ToMarkdownBlockquote(2));
    }

    [Theory]
    [InlineData(0, ">")]
    [InlineData(1, ">")]
    [InlineData(2, ">>")]
    [InlineData(6, ">>>>>>")]
    [InlineData(9, ">>>>>>")]
    public void ToMarkdownBlockquote_LevelIsClampedToRange(int level, string expectedPrefix)
    {
        Assert.Equal(
            expectedPrefix + " text" + Environment.NewLine,
            "text".ToMarkdownBlockquote(level)
        );
    }

    [Fact]
    public void MarkdownTable_CellWithPipe_IsEscapedInRenderedRows()
    {
        var table = MarkdownUtils.ToMarkdownTable("a|b", "c");

        var text = table.ToString();

        //The pipe is escaped and the column width is computed from the escaped text
        Assert.Contains("|a\\|b |", text);
        Assert.Contains("|c    |", text);
    }

    [Fact]
    public void MarkdownTable_CellWithNewLines_BecomesBrTags()
    {
        var table = MarkdownUtils.ToMarkdownTable("a\r\nb", "c\nd");

        var text = table.ToString();

        Assert.Contains("|a<br>b|", text);
        Assert.Contains("|c<br>d|", text);
    }
}
