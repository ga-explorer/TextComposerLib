using TextComposerLib.Text.Columns;

namespace TextComposerLib.Tests.Text.Columns;

/// <summary>
/// Validation tests for <see cref="TextColumnsComposer"/>: column layout,
/// row/column edge cases, indexer bounds, and text generation.
/// </summary>
public class TextColumnsComposerTests
{
    [Fact]
    public void GenerateText_ZeroRows_DoesNotThrow()
    {
        //Regression: removing the trailing new-line from an empty builder
        //used to throw ArgumentOutOfRangeException
        var composer = new TextColumnsComposer(2);

        Assert.Equal(string.Empty, composer.GenerateText());
    }

    [Fact]
    public void GenerateText_EmptyTrailingColumn_DoesNotThrow()
    {
        //Regression: computing the width of a column with zero items used to
        //throw InvalidOperationException from Max()
        var composer = new TextColumnsComposer(new List<string> { "x" }, 2);

        Assert.Equal(2, composer.ColumnsCount);
        Assert.Equal("x", composer.GenerateText());
    }

    [Fact]
    public void GenerateText_EmptyColumnInJaggedArray_DoesNotThrow()
    {
        var composer = new TextColumnsComposer(2);
        composer.Reset(
            new List<string> { "a" },
            new List<string>()
        );

        Assert.Equal("a", composer.GenerateText());
    }

    [Fact]
    public void Indexer_Get_RowIndexEqualCount_ReturnsEmpty()
    {
        //Regression: the getter used 'rowIndex > column.Count' so an index equal
        //to the item count fell through to the list indexer and threw
        var composer = new TextColumnsComposer(1);
        composer[0, 0] = "a";

        Assert.Equal("a", composer[0, 0]);
        Assert.Equal(string.Empty, composer[0, 1]);
        Assert.Equal(string.Empty, composer[0, 5]);
        Assert.Equal(string.Empty, composer[0, -1]);
    }

    [Fact]
    public void Indexer_Set_BeyondCount_PadsWithEmptyStrings()
    {
        var composer = new TextColumnsComposer(1);

        composer[0, 0] = "a";
        composer[2, 0] = "c";

        var column = composer.GetTextColumn(0);
        Assert.Equal(new[] { "a", string.Empty, "c" }, column);
    }

    [Fact]
    public void GenerateText_TwoColumns_PadsAndSeparates()
    {
        var composer = new TextColumnsComposer(new[,] { { "a", "c" }, { "bb", "d" } })
        {
            ColumnSeparator = " | "
        };

        Assert.Equal("a", composer[0, 0]);
        Assert.Equal("c", composer[0, 1]);
        Assert.Equal("bb", composer[1, 0]);
        Assert.Equal(
            "a  | c" + Environment.NewLine + "bb | d",
            composer.GenerateText()
        );
    }

    [Fact]
    public void GenerateText_DefaultSeparator_IsEmpty()
    {
        var composer = new TextColumnsComposer(new[,] { { "a" }, { "b" } });

        Assert.Equal("a" + Environment.NewLine + "b", composer.GenerateText());
    }

    [Fact]
    public void AppendToColumns_AddsOneItemPerColumn()
    {
        var composer = new TextColumnsComposer(2);

        composer.AppendToColumns("a", "b");
        composer.AppendToColumns("c", "d", "ignored");

        Assert.Equal(new[] { "a", "c" }, composer.GetTextColumn(0));
        Assert.Equal(new[] { "b", "d" }, composer.GetTextColumn(1));
    }

    [Fact]
    public void AddAsLastRow_AppendsToEachColumn()
    {
        var composer = new TextColumnsComposer(2);

        composer.AddAsLastRow("a", "b");
        composer.AddAsLastRow("c", "d");

        Assert.Equal(2, composer.RowsCount);
        Assert.Equal(new[] { "a", "c" }, composer.GetTextColumn(0));
        Assert.Equal(new[] { "b", "d" }, composer.GetTextColumn(1));
    }

    [Fact]
    public void ColumnAlignment_Right_PadsLeft()
    {
        var composer = new TextColumnsComposer(2)
        {
            ColumnSeparator = "|"
        };
        composer.AppendToColumns("a", "b");
        composer.AppendToColumns("cc", "dd");
        composer.SetColumnAlignment(TextColumnAlignment.Right, 0);

        var text = composer.GenerateText();

        Assert.Contains(" a|b", text);
        Assert.Contains("cc|dd", text);
    }

    [Fact]
    public void Reset_WithFlatEnumerable_DistributesRoundRobin()
    {
        var composer = new TextColumnsComposer(2);

        composer.Reset(new[] { "a", "b", "c", "d" }, 2);

        Assert.Equal(new[] { "a", "c" }, composer.GetTextColumn(0));
        Assert.Equal(new[] { "b", "d" }, composer.GetTextColumn(1));
    }
}
