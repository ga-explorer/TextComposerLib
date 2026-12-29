using TextComposerLib.Structures.Combinations;

namespace TextComposerLib.Tests.Combinations;

public class CombinatorialUtilsTests
{
    private static readonly IReadOnlyList<int> List = new[] { 1, 2, 3 };

    [Fact]
    public void GetPermutationsRepeated_Count()
    {
        // n = 3, k = 2: 3^2 = 9 permutations with repetition.
        Assert.Equal(9, List.GetPermutationsRepeated(2).Count());

        var permutations = List.GetPermutationsRepeated(2).ToList();
        Assert.Contains(permutations, p => p.SequenceEqual(new[] { 2, 1 }));
        Assert.Contains(permutations, p => p.SequenceEqual(new[] { 3, 3 }));
    }

    [Fact]
    public void GetPermutationsDistinct_Count()
    {
        // n = 3, k = 2: 3 * 2 = 6 permutations without repetition.
        Assert.Equal(6, List.GetPermutationsDistinct(2).Count());

        var permutations = List.GetPermutationsDistinct(2).ToList();
        Assert.Contains(permutations, p => p.SequenceEqual(new[] { 2, 1 }));
        Assert.DoesNotContain(permutations, p => p.SequenceEqual(new[] { 2, 2 }));
    }

    [Fact]
    public void GetCombinationsRepeated_Count()
    {
        // n = 3, k = 2: C(3 + 2 - 1, 2) = 6 combinations with repetition.
        Assert.Equal(6, List.GetCombinationsRepeated(2).Count());
    }

    [Fact]
    public void GetCombinationsRepeated_NonPositiveLength_Throws()
    {
        // Regression: recursion with length - 1 never terminated for length <= 0.
        Assert.Throws<ArgumentOutOfRangeException>(() => List.GetPermutationsRepeated(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => List.GetPermutationsRepeated(-1));

        Assert.Throws<ArgumentOutOfRangeException>(() => List.GetPermutationsDistinct(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => List.GetPermutationsDistinct(-2));

        Assert.Throws<ArgumentOutOfRangeException>(() => List.GetCombinationsRepeated(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => List.GetCombinationsRepeated(-3));
    }

    [Fact]
    public void GetCombinationsDistinct_Counts()
    {
        var items = new[] { 1, 2, 3, 4 };

        Assert.Equal(6, items.GetCombinationsDistinct(2).Count());
        Assert.Equal(4, items.GetCombinationsDistinct(1).Count());
        Assert.Equal(1, items.GetCombinationsDistinct(0).Count());
        Assert.Equal(0, items.GetCombinationsDistinct(5).Count());
        Assert.Equal(1, items.GetCombinationsDistinct(4).Count());
    }

    [Fact]
    public void GetCombinationsDistinct_ContainsExpectedCombinations()
    {
        var items = new[] { 1, 2, 3, 4 };
        var combinations = items.GetCombinationsDistinct(2).ToList();

        Assert.Contains(combinations, c => c.SequenceEqual(new[] { 2, 4 }));
        Assert.DoesNotContain(combinations, c => c.SequenceEqual(new[] { 4, 2 }));
        Assert.DoesNotContain(combinations, c => c.SequenceEqual(new[] { 2, 2 }));
    }
}
