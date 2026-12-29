using System.IO;
using System.Text;
using TextComposerLib.Text.Tabular;

namespace TextComposerLib.Tests.Text.Tabular;

/// <summary>
/// Validation tests for <see cref="TableComposer"/> and <see cref="ArrayPrinter"/>.
/// </summary>
public class TabularTests
{
    private static string NL => Environment.NewLine;

    private static string PrintToString(string[,] values)
    {
        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream);

        ArrayPrinter.PrintToStream(values, writer);

        writer.Flush();

        return Encoding.UTF8.GetString(stream.ToArray());
    }

    private static TableComposer CreateSampleTable()
    {
        var table = new TableComposer(2, 2);

        table.RowsInfo[0].Header = "R1";
        table.RowsInfo[1].Header = "R2";
        table.ColumnsInfo[0].Header = "C1";
        table.ColumnsInfo[1].Header = "C2";

        table.Items[0, 0] = "a";
        table.Items[0, 1] = "bb";
        table.Items[1, 0] = "ccc";
        table.Items[1, 1] = "d";

        return table;
    }

    private static string Lines(params string[] lines)
    {
        return string.Join(NL, lines) + NL;
    }


    [Fact]
    public void TableComposer_DefaultInstance_ToStringDoesNotThrow()
    {
        //Regression: the Header properties of rows/columns were non-nullable but
        //never initialized, so ToString() threw NullReferenceException
        var table = new TableComposer(2, 3);

        table.Items[0, 1] = "x";
        table.Items[1, 2] = "longer";

        var text = table.ToString();

        Assert.Contains("x", text);
        Assert.Contains("longer", text);
    }

    [Fact]
    public void TableComposer_ZeroRowsAndColumns_ToStringIsEmpty()
    {
        //Regression: Max() over empty row/column collections used to throw
        Assert.Equal(string.Empty, new TableComposer(0, 0).ToString());
    }

    [Fact]
    public void TableComposer_Dimensions()
    {
        var table = new TableComposer(2, 3);

        Assert.Equal(2, table.Rows);
        Assert.Equal(3, table.Columns);
    }

    [Fact]
    public void TableComposer_Headers_DefaultToEmptyStrings()
    {
        var table = new TableComposer(1, 1);

        Assert.Equal(string.Empty, table.RowsInfo[0].Header);
        Assert.Equal(string.Empty, table.ColumnsInfo[0].Header);
    }

    [Fact]
    public void TableComposer_DefaultRendering_IsUnchanged()
    {
        //Default: render by rows, single-space column separator, no row separator,
        //per-column widths, every cell padded to its column width
        var table = CreateSampleTable();

        Assert.Equal(
            Lines(
                "   C1  C2",
                "R1 a   bb",
                "R2 ccc d "
            ),
            table.ToString()
        );
    }

    [Fact]
    public void TableComposer_ColumnSeparator_IsInsertedBetweenCells()
    {
        var table = CreateSampleTable();

        table.ColumnSeparator = " | ";

        Assert.Equal(
            Lines(
                "   | C1  | C2",
                "R1 | a   | bb",
                "R2 | ccc | d "
            ),
            table.ToString()
        );
    }

    [Fact]
    public void TableComposer_RowSeparator_SpansGridWidthBetweenLines()
    {
        var table = CreateSampleTable();

        table.RowSeparator = "-";

        //Grid width: header column (2) + columns (3 + 2) + two separators (1 + 1) = 9
        Assert.Equal(
            Lines(
                "   C1  C2",
                "---------",
                "R1 a   bb",
                "---------",
                "R2 ccc d "
            ),
            table.ToString()
        );
    }

    [Fact]
    public void TableComposer_RowSeparator_MultiCharacterTextIsRepeatedAndTruncated()
    {
        var table = CreateSampleTable();

        table.RowSeparator = "-+";

        //Grid width is 9: "-+" repeated until it spans at least 9 characters then
        //truncated to exactly 9 characters
        Assert.Equal(
            Lines(
                "   C1  C2",
                "-+-+-+-+-",
                "R1 a   bb",
                "-+-+-+-+-",
                "R2 ccc d "
            ),
            table.ToString()
        );
    }

    [Fact]
    public void TableComposer_EqualColumnWidths_UsesWidestColumnWidth()
    {
        var table = CreateSampleTable();

        table.EqualColumnWidths = true;

        //Widest column is column 0 (3 chars, "ccc"); the header column and both
        //columns are padded to 3 characters
        Assert.Equal(
            Lines(
                "    C1  C2 ",
                "R1  a   bb ",
                "R2  ccc d  "
            ),
            table.ToString()
        );
    }

    [Fact]
    public void TableComposer_RenderByColumns_TransposesTheTable()
    {
        var table = CreateSampleTable();

        table.RenderByColumns = true;

        //Transposed: each table column becomes a line (with its header as the line
        //header), and the row headers become the header line. Column widths are the
        //max of each transposed column's header and cells (R2's column holds
        //"R2", "ccc", "d" so it is 3 wide)
        Assert.Equal(
            Lines(
                "   R1 R2 ",
                "C1 a  ccc",
                "C2 bb d  "
            ),
            table.ToString()
        );
    }

    [Fact]
    public void TableComposer_RenderByColumns_WithSeparators()
    {
        var table = CreateSampleTable();

        table.RenderByColumns = true;
        table.ColumnSeparator = " | ";
        table.RowSeparator = "=";

        //Grid width: header column (2) + columns (2 + 3) + two separators (3 + 3) = 13
        Assert.Equal(
            Lines(
                "   | R1 | R2 ",
                "=============",
                "C1 | a  | ccc",
                "=============",
                "C2 | bb | d  "
            ),
            table.ToString()
        );
    }

    [Fact]
    public void ArrayPrinter_NullCells_DoNotThrow()
    {
        //Regression: GetMaxCellWidth used to dereference null cells
        var values = new string[2, 2];
        values[0, 0] = "a";
        values[1, 1] = "bb";

        var text = PrintToString(values);

        Assert.Contains("a", text);
        Assert.Contains("bb", text);
        Assert.Contains("┌", text);
        Assert.Contains("└", text);
    }

    [Fact]
    public void ArrayPrinter_AllNullCells_DoNotThrow()
    {
        var values = new string[2, 2];

        var text = PrintToString(values);

        Assert.NotEqual(string.Empty, text);
    }

    [Fact]
    public void ArrayPrinter_NullArray_IsIgnored()
    {
        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream);

        ArrayPrinter.PrintToStream(null!, writer);

        writer.Flush();

        Assert.Equal(0, stream.Length);
    }
}
