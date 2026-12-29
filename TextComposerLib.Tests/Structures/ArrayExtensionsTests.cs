using TextComposerLib.Structures.Extensions;

namespace TextComposerLib.Tests.Structures;

/// <summary>
/// Regression tests for ArrayExtensions: 2D array copies, padded element-wise
/// mapping, and column views of non-square arrays.
/// </summary>
public class ArrayExtensionsTests
{
    [Fact]
    public void GetArrayCopy_NonSquareArray_Regression()
    {
        // A 2x3 (non-square) array must be copied with both dimensions preserved.
        var source = new[,] { { 1, 2, 3 }, { 4, 5, 6 } };

        var copy = source.GetArrayCopy();

        Assert.Equal(2, copy.GetLength(0));
        Assert.Equal(3, copy.GetLength(1));

        for (var i = 0; i < 2; i++)
            for (var j = 0; j < 3; j++)
                Assert.Equal(source[i, j], copy[i, j]);

        // The copy is independent of the source.
        copy[0, 0] = 99;
        Assert.Equal(1, source[0, 0]);
    }

    [Fact]
    public void MapItems_TwoDimensionalPadded_Regression()
    {
        // A 2x2 array combined with a 3x3 array: both are padded with the init
        // item to 3x3, and the element-wise sum is a 3x3 array.
        var a = new[,] { { 1, 2 }, { 3, 4 } };
        var b = new[,]
        {
            { 1, 0, 0 },
            { 0, 1, 0 },
            { 0, 0, 1 }
        };

        var result = a.MapItems(b, 0, (x, y) => x + y);

        Assert.Equal(3, result.GetLength(0));
        Assert.Equal(3, result.GetLength(1));
        Assert.Equal(
            new[,] { { 2, 2, 0 }, { 3, 5, 0 }, { 0, 0, 1 } },
            result
        );
    }

    [Fact]
    public void MapItems_TwoDimensionalElementWise()
    {
        var a = new[,] { { 1, 2 }, { 3, 4 } };
        var b = new[,] { { 10, 20 }, { 30, 40 } };

        Assert.Equal(
            new[,] { { 11, 22 }, { 33, 44 } },
            a.MapItems(b, (x, y) => x + y)
        );
    }

    [Fact]
    public void ViewColumns_NonSquareArray_Regression()
    {
        // A 2x3 double array must yield 3 column views of length 2.
        var array = new double[,] { { 1, 2, 3 }, { 4, 5, 6 } };

        var columns = array.ViewColumns().ToArray();

        Assert.Equal(3, columns.Length);

        Assert.Equal(2, columns[0].Count);
        Assert.Equal(new double[] { 1, 4 }, columns[0]);
        Assert.Equal(new double[] { 2, 5 }, columns[1]);
        Assert.Equal(new double[] { 3, 6 }, columns[2]);
    }

    [Fact]
    public void ViewRows_YieldsOneViewPerRow()
    {
        var array = new[,] { { 1, 2, 3 }, { 4, 5, 6 } };

        var rows = array.ViewRows().ToArray();

        Assert.Equal(2, rows.Length);
        Assert.Equal(new[] { 1, 2, 3 }, rows[0]);
        Assert.Equal(new[] { 4, 5, 6 }, rows[1]);
    }

    [Fact]
    public void Transpose_SwapsDimensions()
    {
        var array = new[,] { { 1, 2, 3 }, { 4, 5, 6 } };

        var transposed = array.Transpose();

        Assert.Equal(3, transposed.GetLength(0));
        Assert.Equal(2, transposed.GetLength(1));
        Assert.Equal(new[,] { { 1, 4 }, { 2, 5 }, { 3, 6 } }, transposed);
    }

    [Fact]
    public void ToArray1D_ColumnAndRowMajor()
    {
        var array = new[,] { { 1, 2, 3 }, { 4, 5, 6 } };

        Assert.Equal(new[] { 1, 4, 2, 5, 3, 6 }, array.ToArray1D());
        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6 }, array.ToArray1D(false));
    }

    [Fact]
    public void RowToArray1D_And_ColumnToArray1D()
    {
        var array = new[,] { { 1, 2, 3 }, { 4, 5, 6 } };

        Assert.Equal(new[] { 4, 5, 6 }, array.RowToArray1D(1));
        Assert.Equal(new[] { 2, 5 }, array.ColumnToArray1D(1));
    }

    [Fact]
    public void GetSubArray_ExtractsRectangle()
    {
        var array = new[,] { { 1, 2, 3 }, { 4, 5, 6 } };

        var sub = array.GetSubArray(0, 1, 2, 2);

        Assert.Equal(2, sub.GetLength(0));
        Assert.Equal(2, sub.GetLength(1));
        Assert.Equal(new[,] { { 2, 3 }, { 5, 6 } }, sub);
    }

    [Fact]
    public void IsSquare_And_Size()
    {
        var square = new[,] { { 1, 2 }, { 3, 4 } };
        var rect = new[,] { { 1, 2, 3 }, { 4, 5, 6 } };

        Assert.True(square.IsSquare());
        Assert.False(rect.IsSquare());
        Assert.Equal(new TextComposerLib.Structures.Tuples.Pair<int>(2, 3), rect.Size());
    }
}
