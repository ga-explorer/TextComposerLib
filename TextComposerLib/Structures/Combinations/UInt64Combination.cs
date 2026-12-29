namespace TextComposerLib.Structures.Combinations;

/// <summary>
/// Represents a single k-combination of a set of at most 64 elements and supports
/// iterating the lexicographic sequence of all combinations via
/// <see cref="Successor"/>.
/// </summary>
public sealed class UInt64Combination
{
    /// <summary>The maximum supported set size (64).</summary>
    public static int MaxSetSize => 64;


    private readonly int[] _dataArray;

    /// <summary>The total number of items n in the underlying set.</summary>
    public int SetSize { get; }

    /// <summary>The number of selected items k.</summary>
    public int SubsetSize
        => _dataArray.Length;

    /// <summary>
    /// Gets the number of elements in this combination (the subset size).
    /// </summary>
    public int Count => SubsetSize;

    /// <summary>
    /// Gets the element at the specified 0-based position of this combination.
    /// </summary>
    /// <param name="index">The 0-based position of the element.</param>
    /// <returns>The element of the combination at that position.</returns>
    public int this[int index] => _dataArray[index];


    /// <summary>
    /// Initializes the lexicographically first subsetSize-combination of setSize items,
    /// i.e. {0, 1, ..., subsetSize-1}.
    /// </summary>
    /// <param name="setSize">The set size; must be between 0 and <see cref="MaxSetSize"/>.</param>
    /// <param name="subsetSize">The subset size; must be between 0 and setSize.</param>
    /// <exception cref="InvalidOperationException">
    /// Thrown when setSize or subsetSize is out of range.
    /// </exception>
    public UInt64Combination(int setSize, int subsetSize)
    {
        if (setSize < 0 || setSize > MaxSetSize)
            throw new InvalidOperationException($"Set size must be between 0 and {MaxSetSize}");

        if (subsetSize < 0 || subsetSize > setSize)
            throw new InvalidOperationException("Subset size must be between 0 and set size");

        SetSize = setSize;
        _dataArray = Enumerable.Range(0, subsetSize).ToArray();
    }


    /// <summary>
    /// Computes the binomial coefficient C(SetSize, subsetSize).
    /// </summary>
    /// <param name="subsetSize">The subset size.</param>
    /// <returns>The binomial coefficient.</returns>
    public ulong GetBinomialCoefficient(int subsetSize)
    {
        return SetSize.GetBinomialCoefficient(subsetSize);
    }

    /// <summary>
    /// Returns the lexicographic successor of this combination, or null when this is
    /// the last combination. A combination with subset size 0 has no successor.
    /// </summary>
    /// <returns>The successor combination, or null.</returns>
    public UInt64Combination? Successor()
    {
        if (SubsetSize == 0 || _dataArray[0] == SetSize - SubsetSize)
            return null;

        var ans = new UInt64Combination(SetSize, SubsetSize);

        int i;
        for (i = 0; i < SubsetSize; ++i)
            ans._dataArray[i] = _dataArray[i];

        for (i = SubsetSize - 1; i > 0 && ans._dataArray[i] == SetSize - SubsetSize + i; --i) 
            ;

        ++ans._dataArray[i];

        for (var j = i; j < SubsetSize - 1; ++j)
            ans._dataArray[j + 1] = ans._dataArray[j] + 1;

        return ans;
    }
}