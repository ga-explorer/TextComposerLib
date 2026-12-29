using System.Text;

namespace TextComposerLib.Structures.Combinations;

/// <summary>
/// A cached Pascal triangle of binomial coefficients stored as ulong values,
/// supporting rows 0 through 67.
/// </summary>
public sealed class PascalTriangleUInt64
{
    private readonly ulong[][] _rows;


    /// <summary>The number of computed rows (maxRowIndex + 1).</summary>
    public int RowsCount 
        => _rows.Length;

    /// <summary>
    /// Gets the binomial coefficient C(n, k).
    /// </summary>
    /// <param name="n">The row index.</param>
    /// <param name="k">The column index.</param>
    /// <returns>C(n, k); 0 when k &gt; n.</returns>
    /// <exception cref="IndexOutOfRangeException">Thrown when n or k is negative.</exception>
    public ulong this[int n, int k]
    {
        get
        {
            if (n < 0 || k < 0)
                throw new IndexOutOfRangeException();

            if (k > n)
                return 0UL;

            if (k > n / 2) 
                k = n - k;

            return _rows[n][k];
        }
    }

    /// <summary>
    /// Initializes the triangle with the maximal number of rows (0 through 67).
    /// </summary>
    public PascalTriangleUInt64() : this(67)
    {
    }

    /// <summary>
    /// Initializes the triangle rows 0 through maxRowIndex. A maxRowIndex of 0
    /// produces a triangle containing only the row {1}.
    /// </summary>
    /// <param name="maxRowIndex">The largest row index; must be in [0, 67].</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when maxRowIndex is outside [0, 67].
    /// </exception>
    public PascalTriangleUInt64(int maxRowIndex)
    {
        if (maxRowIndex < 0 || maxRowIndex > 67)
            throw new ArgumentOutOfRangeException($"{nameof(maxRowIndex)} must be between 0 and 67");

        _rows = new ulong[maxRowIndex + 1][];

        ComputePascalTriangleRows(maxRowIndex);
    }

        
    private void ComputePascalTriangleRows(int maxRowIndex)
    {
        //First row of Pascal triangle
        _rows[0] = [1UL];

        //Second row of Pascal triangle
        if (maxRowIndex >= 1)
            _rows[1] = [1UL];

        //Remaining rows of Pascal triangle
        var prevRow = maxRowIndex >= 1 ? _rows[1] : _rows[0];
        for (var i = 2; i <= maxRowIndex; i++)
        {
            var rowSize = i / 2 + 1;

            var row = new ulong[rowSize];

            row[0] = 1UL;
            row[1] = (ulong)i;

            var value1 = (ulong)(i - 1);
            for (var j = 2; j < rowSize; j++)
            {
                var value2 = j < prevRow.Length 
                    ? prevRow[j] 
                    : prevRow[^1];

                checked { row[j] = value1 + value2; }

                value1 = value2;
            }

            _rows[i] = row;

            prevRow = row;
        }
    }

    /// <summary>
    /// Gets the stored (symmetry-truncated) row r, containing C(r, 0) through C(r, r/2).
    /// </summary>
    /// <param name="r">The row index.</param>
    /// <returns>The first half (rounded up) of row r.</returns>
    public IReadOnlyList<ulong> GetRow(int r)
    {
        return _rows[r];
    }

    /// <summary>
    /// Formats the triangle as nested brace-enclosed rows.
    /// </summary>
    public override string ToString()
    {
        var composer = new StringBuilder();

        composer.AppendLine("{");

        for (var n = 0; n < RowsCount; n++)
        {
            composer.Append("   {");

            for (var k = 0; k <= n; k++)
            {
                composer.Append(this[n, k]);

                if (k < n)
                    composer.Append(", ");
            }

            composer.AppendLine("}");
        }

        composer.AppendLine("}");

        return composer.ToString();
    }
}