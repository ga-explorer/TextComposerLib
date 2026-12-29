using TextComposerLib.Structures.Tuples;

namespace TextComposerLib.Tests.Structures;

/// <summary>
/// Basic validation tests for IndexRange and IntegerSign.
/// </summary>
public class IndexRangeAndIntegerSignTests
{
    [Fact]
    public void IndexRange_Basics()
    {
        var range = new IndexRange(2, 5);

        Assert.Equal(2, range.Index1);
        Assert.Equal(5, range.Index2);
        Assert.Equal(4, range.Count);
        Assert.True(range.IsValid);
        Assert.True(range.IsCountEven);
        Assert.False(range.IsCountOdd);
        Assert.Equal(2, range[0]);
        Assert.Equal(5, range[3]);
        Assert.Equal(new[] { 2, 3, 4, 5 }, range);
    }

    [Fact]
    public void IndexRange_SingleArgumentStartsAtZero()
    {
        var range = new IndexRange(3);

        Assert.Equal(0, range.Index1);
        Assert.Equal(3, range.Index2);
        Assert.Equal(4, range.Count);
    }

    [Fact]
    public void IndexRange_IndexerOutOfRangeThrows()
    {
        var range = new IndexRange(2, 5);

        Assert.Throws<IndexOutOfRangeException>(() => range[4]);
        Assert.Throws<IndexOutOfRangeException>(() => range[-1]);
    }

    [Fact]
    public void IndexRange_InvertedRangeIsInvalidAndEmpty()
    {
        var range = new IndexRange(5, 2);

        Assert.False(range.IsValid);
        Assert.Empty(range);
        Assert.Equal(-2, range.Count);
    }

    [Fact]
    public void IndexRange_IncreaseAndDecreaseRecomputeCount()
    {
        var range = new IndexRange(2, 5);

        range.IncreaseIndex1();
        Assert.Equal(3, range.Index1);
        Assert.Equal(3, range.Count);

        range.DecreaseIndex2();
        Assert.Equal(4, range.Index2);
        Assert.Equal(2, range.Count);

        range.DecreaseIndex1();
        range.IncreaseIndex2();
        Assert.Equal(2, range.Index1);
        Assert.Equal(5, range.Index2);
        Assert.Equal(4, range.Count);
    }

    [Fact]
    public void IndexRange_GetItems_SelectsFromList()
    {
        var items = new[] { 10, 20, 30, 40, 50 };

        Assert.Equal(new[] { 20, 30, 40 }, new IndexRange(1, 3).GetItems(items));
    }

    [Fact]
    public void IndexRange_OddCountDetected()
    {
        var range = new IndexRange(0, 2);

        Assert.True(range.IsValid);
        Assert.True(range.IsCountOdd);
        Assert.False(range.IsCountEven);
    }

    [Fact]
    public void IntegerSign_FactoriesAndPredicates()
    {
        Assert.True(IntegerSign.CreateFromInt32(7).IsPositive);
        Assert.True(IntegerSign.CreateFromInt32(-7).IsNegative);
        Assert.True(IntegerSign.CreateFromInt32(0).IsZero);

        Assert.True(IntegerSign.Positive.IsPositive);
        Assert.True(IntegerSign.Negative.IsNegative);
        Assert.True(IntegerSign.Zero.IsZero);
        Assert.True(IntegerSign.Zero.IsNotPositive);
        Assert.True(IntegerSign.Zero.IsNotNegative);
        Assert.True(IntegerSign.Positive.IsNotNegative);
        Assert.True(IntegerSign.Negative.IsNotPositive);
        Assert.True(IntegerSign.Positive.IsNotZero);
    }

    [Fact]
    public void IntegerSign_NegationAndConversion()
    {
        Assert.Equal(IntegerSign.Positive, -IntegerSign.Negative);
        Assert.Equal(IntegerSign.Negative, -IntegerSign.Positive);
        Assert.Equal(IntegerSign.Zero, -IntegerSign.Zero);
        Assert.Equal(IntegerSign.Positive, +IntegerSign.Positive);

        Assert.Equal(1, (int)IntegerSign.Positive);
        Assert.Equal(-1, (int)IntegerSign.Negative);
        Assert.Equal(0, (int)IntegerSign.Zero);

        Assert.Equal(1, IntegerSign.Positive.ToInt32());
        Assert.Equal(-1L, IntegerSign.Negative.ToInt64());
        Assert.Equal(1d, IntegerSign.Positive.ToFloat64());
        Assert.Equal(0f, IntegerSign.Zero.ToFloat32());
        Assert.Equal(IntegerSign.Negative, IntegerSign.Positive.GetNegative());
    }

    [Fact]
    public void IntegerSign_MultiplySignByNumber()
    {
        Assert.Equal(-5, IntegerSign.Negative * 5);
        Assert.Equal(5, IntegerSign.Positive * 5);
        Assert.Equal(0, IntegerSign.Zero * 5);
        Assert.Equal(-5, 5 * IntegerSign.Negative);
        Assert.Equal(-2.5, IntegerSign.Negative * 2.5);
        Assert.Equal(-3L, IntegerSign.Negative * 3L);
    }

    [Fact]
    public void IntegerSign_MultiplySignBySign()
    {
        Assert.Equal(IntegerSign.Negative, IntegerSign.Positive * IntegerSign.Negative);
        Assert.Equal(IntegerSign.Positive, IntegerSign.Negative * IntegerSign.Negative);
        Assert.Equal(IntegerSign.Zero, IntegerSign.Zero * IntegerSign.Positive);
    }

    [Fact]
    public void IntegerSign_Power()
    {
        Assert.Equal(IntegerSign.Positive, IntegerSign.Negative.Power(2));
        Assert.Equal(IntegerSign.Negative, IntegerSign.Negative.Power(3));
        Assert.Equal(IntegerSign.Positive, IntegerSign.Positive.Power(7));
        Assert.Equal(IntegerSign.Zero, IntegerSign.Zero.Power(3));

        Assert.Throws<InvalidOperationException>(() => IntegerSign.Zero.Power(0));
    }

    [Fact]
    public void IntegerSign_Comparison()
    {
        Assert.True(IntegerSign.Negative < IntegerSign.Zero);
        Assert.True(IntegerSign.Zero < IntegerSign.Positive);
        Assert.True(IntegerSign.Positive >= IntegerSign.Positive);
        Assert.True(IntegerSign.Negative <= IntegerSign.Zero);
        Assert.Equal(0, IntegerSign.Positive.CompareTo(IntegerSign.Positive));
        Assert.Equal("1", IntegerSign.Positive.ToString());
    }
}
