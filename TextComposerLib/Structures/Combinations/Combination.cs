namespace TextComposerLib.Structures.Combinations;

/// <summary>
/// https://www.developertyrone.com/blog/generating-the-mth-lexicographical-element-of-a-mathematical-combination/
/// </summary>
public class Combination
{
    private readonly long _n = 0;
    private readonly long _k = 0;
    private readonly long[] _data = [];

    /// <summary>
    /// Initializes the lexicographically first k-combination of n items,
    /// i.e. {0, 1, ..., k-1}.
    /// </summary>
    /// <param name="n">The number of items; must be non-negative.</param>
    /// <param name="k">The subset size; must be non-negative.</param>
    /// <exception cref="Exception">Thrown when n or k is negative.</exception>
    public Combination(long n, long k)
    {
        if (n < 0 || k < 0) // normally n >= k
            throw new Exception("Negative parameter in constructor");

        _n = n;
        _k = k;
        _data = new long[k];
        for (long i = 0; i < k; ++i)
            _data[i] = i;
    } // Combination(n,k)

    /// <summary>
    /// Initializes a k-combination directly from the given elements.
    /// </summary>
    /// <param name="n">The number of items.</param>
    /// <param name="k">The subset size.</param>
    /// <param name="a">The combination elements; must be k values in ascending order.</param>
    /// <exception cref="Exception">Thrown when the array length differs from k or the values are invalid.</exception>
    public Combination(long n, long k, long[] a) // Combination from a[]
    {
        if (k != a.Length)
            throw new Exception("Array length does not equal k");

        _n = n;
        _k = k;
        _data = new long[k];
        for (long i = 0; i < a.Length; ++i)
            _data[i] = a[i];

        if (!IsValid())
            throw new Exception("Bad value from array");
    } // Combination(n,k,a)

    /// <summary>
    /// Determines whether the stored elements are within range, distinct, and
    /// lexicographically ordered.
    /// </summary>
    /// <returns>True when the combination is valid.</returns>
    public bool IsValid()
    {
        if (_data.Length != _k)
            return false; // corrupted

        for (long i = 0; i < _k; ++i)
        {
            if (_data[i] < 0 || _data[i] > _n - 1)
                return false; // value out of range

            for (var j = i + 1; j < _k; ++j)
                if (_data[i] >= _data[j])
                    return false; // duplicate or not lexicographic
        }

        return true;
    } // IsValid()

    /// <summary>
    /// Gets the number of elements in this combination (the subset size k).
    /// </summary>
    public long Count => _k;

    /// <summary>
    /// Gets the element at the specified 0-based position of this combination.
    /// </summary>
    /// <param name="index">The 0-based position of the element.</param>
    /// <returns>The element of the combination at that position.</returns>
    public long this[int index] => _data[index];

    /// <summary>
    /// Returns a string of the form <c>{ 0 1 2 }</c>.
    /// </summary>
    public override string ToString()
    {
        var s = "{ ";
        for (long i = 0; i < _k; ++i)
            s += _data[i].ToString() + " ";
        s += "}";
        return s;
    } // ToString()

    /// <summary>
    /// Returns the lexicographic successor of this combination, or null when this is
    /// the last combination. A combination with k = 0 has no successor.
    /// </summary>
    /// <returns>The successor combination, or null.</returns>
    public Combination? Successor()
    {
        if (_k == 0 || _data[0] == _n - _k)
            return null;

        var ans = new Combination(_n, _k);

        long i;
        for (i = 0; i < _k; ++i)
            ans._data[i] = _data[i];

        for (i = _k - 1; i > 0 && ans._data[i] == _n - _k + i; --i)
            ;

        ++ans._data[i];

        for (var j = i; j < _k - 1; ++j)
            ans._data[j + 1] = ans._data[j] + 1;

        return ans;
    } // Successor()

    /// <summary>
    /// Computes the binomial coefficient C(n, k).
    /// </summary>
    /// <param name="n">The number of items; must be non-negative.</param>
    /// <param name="k">The subset size; must be non-negative.</param>
    /// <returns>C(n, k); 0 when n &lt; k, 1 when n == k.</returns>
    /// <exception cref="Exception">Thrown when n or k is negative.</exception>
    public static long Choose(long n, long k)
    {
        if (n < 0 || k < 0)
            throw new Exception("Invalid negative parameter in Choose()");
        if (n < k)
            return 0;  // special case
        if (n == k)
            return 1;
        if (k == 0)  // C(n, 0) == 1; the loop below would otherwise return n + 1
            return 1;

        long delta, iMax;

        if (k < n - k) // ex: Choose(100,3)
        {
            delta = n - k;
            iMax = k;
        }
        else         // ex: Choose(100,97)
        {
            delta = k;
            iMax = n - k;
        }

        var ans = delta + 1;

        for (long i = 2; i <= iMax; ++i)
        {
            checked { ans = (ans * (delta + i)) / i; }
        }

        return ans;
    } // Choose()

} // Combination class