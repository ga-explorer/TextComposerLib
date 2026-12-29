using TextComposerLib.Structures.Combinations;

namespace TextComposerLib.Tests.Combinations;

public class PascalTriangleTests
{
    [Fact]
    public void UInt16_KnownBinomialCoefficients()
    {
        var triangle = new PascalTriangleUInt16(18);

        Assert.Equal(19, triangle.RowsCount);
        Assert.Equal((ushort)252, triangle[10, 5]);
        Assert.Equal((ushort)1, triangle[0, 0]);
        Assert.Equal((ushort)1, triangle[18, 0]);
        Assert.Equal((ushort)48620, triangle[18, 9]);
        Assert.Equal((ushort)0, triangle[5, 7]); // k > n
    }

    [Fact]
    public void UInt16_RowZeroConstructor_Works()
    {
        // Regression: the constructor used to index _rows[1] unconditionally.
        var triangle = new PascalTriangleUInt16(0);

        Assert.Equal(1, triangle.RowsCount);
        Assert.Equal((ushort)1, triangle[0, 0]);
    }

    [Fact]
    public void UInt32_KnownBinomialCoefficients()
    {
        var triangle = new PascalTriangleUInt32(34);

        Assert.Equal(35, triangle.RowsCount);
        Assert.Equal((uint)252, triangle[10, 5]);
        Assert.Equal(2333606220U, triangle[34, 17]);
        Assert.Equal((uint)0, triangle[3, 5]);
    }

    [Fact]
    public void UInt32_RowZeroConstructor_Works()
    {
        var triangle = new PascalTriangleUInt32(0);

        Assert.Equal(1, triangle.RowsCount);
        Assert.Equal((uint)1, triangle[0, 0]);
    }

    [Fact]
    public void UInt64_KnownBinomialCoefficients()
    {
        var triangle = new PascalTriangleUInt64(67);

        Assert.Equal(68, triangle.RowsCount);
        Assert.Equal((ulong)252, triangle[10, 5]);
        Assert.Equal(14226520737620288370UL, triangle[67, 33]);
        Assert.Equal((ulong)0, triangle[3, 5]);
    }

    [Fact]
    public void UInt64_RowZeroConstructor_Works()
    {
        // Regression: the constructor used to index _rows[1] unconditionally.
        var triangle = new PascalTriangleUInt64(0);

        Assert.Equal(1, triangle.RowsCount);
        Assert.Equal((ulong)1, triangle[0, 0]);
    }

    [Fact]
    public void UInt64_DefaultConstructor_HasMaximalRows()
    {
        var triangle = new PascalTriangleUInt64();

        Assert.Equal(68, triangle.RowsCount);
        Assert.Equal(14226520737620288370UL, triangle[67, 33]);
    }

    [Fact]
    public void Constructors_OutOfRangeMaxRowIndex_Throw()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PascalTriangleUInt16(19));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PascalTriangleUInt16(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PascalTriangleUInt32(35));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PascalTriangleUInt64(68));
    }

    [Fact]
    public void Indexer_NegativeArguments_Throw()
    {
        var triangle = new PascalTriangleUInt64(10);

        Assert.Throws<IndexOutOfRangeException>(() => _ = triangle[-1, 0]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = triangle[0, -1]);
    }
}
