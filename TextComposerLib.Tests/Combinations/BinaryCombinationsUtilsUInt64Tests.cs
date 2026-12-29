using TextComposerLib.Structures.Combinations;

namespace TextComposerLib.Tests.Combinations;

public class BinaryCombinationsUtilsUInt64Tests
{
    public static IEnumerable<object[]> Pairs { get; } =
    [
        new object[] { 0UL, 1UL },
        new object[] { 1UL, 2UL },
        new object[] { 0UL, 5UL },
        new object[] { 4UL, 9UL },
        new object[] { 10UL, 30UL },
        new object[] { 31UL, 63UL },
        new object[] { 62UL, 63UL },
        new object[] { 0UL, 63UL }
    ];

    [Theory]
    [MemberData(nameof(Pairs))]
    public void IndexToCombinadic_RoundTripsWithCombinadicToIndex(ulong n1, ulong n2)
    {
        var index = BinaryCombinationsUtilsUInt64.CombinadicToIndex(n1, n2);

        var (m1, m2) = BinaryCombinationsUtilsUInt64.IndexToCombinadic(index);

        Assert.Equal(n1, m1);
        Assert.Equal(n2, m2);
    }

    [Theory]
    [MemberData(nameof(Pairs))]
    public void IndexToCombinadicPattern_RoundTripsWithCombinadicPatternToIndex(ulong n1, ulong n2)
    {
        var index = BinaryCombinationsUtilsUInt64.CombinadicToIndex(n1, n2);

        var pattern = BinaryCombinationsUtilsUInt64.IndexToCombinadicPattern(index);

        Assert.Equal((1UL << (int)n1) | (1UL << (int)n2), pattern);
        Assert.Equal(index, BinaryCombinationsUtilsUInt64.CombinadicPatternToIndex(pattern));
    }

    [Fact]
    public void CombinadicToIndex_IntOverload_MatchesUlongOverload()
    {
        Assert.Equal(
            BinaryCombinationsUtilsUInt64.CombinadicToIndex(4, 9),
            BinaryCombinationsUtilsUInt64.CombinadicToIndex(4UL, 9UL));
    }

    [Fact]
    public void IndexToCombinadic_MaximalIndex_DoesNotThrow()
    {
        const ulong maxIndex = (ulong.MaxValue - 1UL) / 8UL;

        // Must not throw; the result is not meaningful at this extreme.
        _ = BinaryCombinationsUtilsUInt64.IndexToCombinadic(maxIndex);
        _ = BinaryCombinationsUtilsUInt64.IndexToCombinadicPattern(maxIndex);
    }

    [Fact]
    public void IndexToCombinadic_OverflowingIndex_Throws()
    {
        // Regression: 1UL + 8UL * index used to overflow silently for large indices.
        var tooLarge = (ulong.MaxValue - 1UL) / 8UL + 1UL;

        Assert.Throws<ArgumentOutOfRangeException>(
            () => BinaryCombinationsUtilsUInt64.IndexToCombinadic(tooLarge));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => BinaryCombinationsUtilsUInt64.IndexToCombinadic(ulong.MaxValue));
    }

    [Fact]
    public void IndexToCombinadicPattern_OverflowingIndex_Throws()
    {
        var tooLarge = (ulong.MaxValue - 1UL) / 8UL + 1UL;

        Assert.Throws<ArgumentOutOfRangeException>(
            () => BinaryCombinationsUtilsUInt64.IndexToCombinadicPattern(tooLarge));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => BinaryCombinationsUtilsUInt64.IndexToCombinadicPattern(ulong.MaxValue));
    }
}
