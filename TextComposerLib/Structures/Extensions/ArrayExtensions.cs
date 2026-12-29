using System.Runtime.CompilerServices;
using TextComposerLib.Structures.BitManipulation;
using TextComposerLib.Structures.Lists;
using TextComposerLib.Structures.Tuples;

namespace TextComposerLib.Structures.Extensions;

/// <summary>
/// Extension methods for 1D, 2D and 3D arrays: validation, copying, read-only views, item mapping and enumeration.
/// </summary>
public static class ArrayExtensions
{
    /// <summary>
    /// Validates that the array has exactly the specified length.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="itemArray">The array to validate.</param>
    /// <param name="size">The required array length.</param>
    /// <exception cref="ArgumentException">Thrown when the array length differs from <paramref name="size" />.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ValidateLength<T>(this T[] itemArray, int size)
    {
        if (itemArray.Length != size)
            throw new ArgumentException("Invalid array length");
    }

    /// <summary>
    /// Validates that the array has at least the specified length.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="itemArray">The array to validate.</param>
    /// <param name="size">The minimum required array length.</param>
    /// <exception cref="ArgumentException">Thrown when the array length is less than <paramref name="size" />.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ValidateMinLength<T>(this T[] itemArray, int size)
    {
        if (itemArray.Length < size)
            throw new ArgumentException("Invalid array length");
    }
    
    /// <summary>
    /// Validates that the array has at most the specified length.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="itemArray">The array to validate.</param>
    /// <param name="size">The maximum allowed array length.</param>
    /// <exception cref="ArgumentException">Thrown when the array length is greater than <paramref name="size" />.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ValidateMaxLength<T>(this T[] itemArray, int size)
    {
        if (itemArray.Length > size)
            throw new ArgumentException("Invalid array length");
    }
    
    /// <summary>
    /// Validates that the array length lies within the specified inclusive range.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="itemArray">The array to validate.</param>
    /// <param name="minSize">The minimum required array length.</param>
    /// <param name="maxSize">The maximum allowed array length.</param>
    /// <exception cref="ArgumentException">Thrown when the array length is outside the range [<paramref name="minSize" />, <paramref name="maxSize" />].</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ValidateLength<T>(this T[] itemArray, int minSize, int maxSize)
    {
        if (itemArray.Length < minSize || itemArray.Length > maxSize)
            throw new ArgumentException("Invalid array length");
    }


    /// <summary>
    /// Determines whether the 2D array is square, i.e. its row and column counts are equal.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="itemArray">The source array.</param>
    /// <returns>True if the row and column counts are equal; otherwise false.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsSquare<T>(this T[,] itemArray)
    {
        return itemArray.GetLength(0) == itemArray.GetLength(1);
    }

    /// <summary>
    /// Gets the size of the 2D array as a (rows, columns) pair.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="itemArray">The source array.</param>
    /// <returns>A pair whose first item is the row count and second item the column count.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Pair<int> Size<T>(this T[,] itemArray)
    {
        var m = itemArray.GetLength(0);
        var n = itemArray.GetLength(1);

        return new Pair<int>(m, n);
    }


    /// <summary>
    /// Concatenates the array with a sequence into a new array.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="source1">The source array.</param>
    /// <param name="source2">The sequence to append.</param>
    /// <returns>A new array containing the items of <paramref name="source1" /> followed by the items of <paramref name="source2" />.</returns>
    public static T[] Concat<T>(this T[] source1, IEnumerable<T> source2)
    {
        return ((IEnumerable<T>)source1).Concat(source2).ToArray();
    }

    /// <summary>
    /// Copies a range of the specified <see cref="Array" />.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="source">The source array.</param>
    /// <param name="from">The start index.</param>
    /// <param name="to">The end index.</param>
    /// <returns>An <see cref="Array" /> containing the items from index <paramref name="from" /> to index <paramref name="to" />.</returns>
    public static T[] CopyOfRange<T>(this T[] source, int from, int to)
    {
        var result = new T[to - from];
        for (var i = from; i < Math.Min(source.Length, to); i++)
        {
            result[i - from] = source[i];
        }

        return result;
    }

    /// <summary>
    /// Copies the first items of the specified <see cref="Array" />.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="source">The source array.</param>
    /// <param name="newLength">The number of items to copy.</param>
    /// <returns>An <see cref="Array" /> containing the items from index 0 to index <paramref name="newLength" />.</returns>
    public static T[] CopyOf<T>(this T[] source, int newLength)
    {
        var result = new T[newLength];
        for (var i = 0; i < Math.Min(source.Length, newLength); i++)
        {
            result[i] = source[i];
        }

        return result;
    }

    /// <summary>
    /// Fills the specified array with values in the specified range.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="source">The source array.</param>
    /// <param name="i0">The start index.</param>
    /// <param name="i1">The end index.</param>
    /// <param name="v">The value to fill.</param>
    public static void Fill<T>(this T[] source, int i0, int i1, T v)
    {
        for (var i = i0; i < i1; i++)
        {
            source[i] = v;
        }
    }


    /// <summary>
    /// Flattens the 2D array into a new 1D array.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="columnMajorOrder">If true (default), items are stored column-major; otherwise row-major.</param>
    /// <returns>A new 1D array containing all items of the 2D array.</returns>
    public static T[] ToArray1D<T>(this T[,] array, bool columnMajorOrder = true)
    {
        var rows = array.GetLength(0);
        var cols = array.GetLength(1);

        var result = new T[rows * cols];

        var k = 0;

        if (columnMajorOrder)
        {
            for (var j = 0; j < cols; j++)
                for (var i = 0; i < rows; i++)
                {
                    result[k] = array[i, j];
                    k++;
                }
        }
        else
        {
            for (var i = 0; i < rows; i++)
                for (var j = 0; j < cols; j++)
                {
                    result[k] = array[i, j];
                    k++;
                }
        }

        return result;
    }

    /// <summary>
    /// Copies a single row of the 2D array into a new 1D array.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="arrayIn">The source 2D array.</param>
    /// <param name="rowIndex">The index of the row to copy.</param>
    /// <returns>A new 1D array containing the items of the specified row.</returns>
    public static T[] RowToArray1D<T>(this T[,] arrayIn, int rowIndex)
    {
        var n2 = arrayIn.GetLength(1);

        var arrayOut = new T[n2];
        for (var j = 0; j < n2; j++)
            arrayOut[j] = arrayIn[rowIndex, j];

        return arrayOut;
    }
    
    /// <summary>
    /// Creates one new 1D array per row of the 2D array.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="arrayIn">The source 2D array.</param>
    /// <returns>An enumeration of 1D arrays, one for each row of the source array.</returns>
    public static IEnumerable<T[]> RowsToArrays1D<T>(this T[,] arrayIn)
    {
        return arrayIn
            .GetLength(0)
            .GetRange(arrayIn.RowToArray1D);
    }

    /// <summary>
    /// Copies a single column of the 2D array into a new 1D array.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="arrayIn">The source 2D array.</param>
    /// <param name="columnIndex">The index of the column to copy.</param>
    /// <returns>A new 1D array containing the items of the specified column.</returns>
    public static T[] ColumnToArray1D<T>(this T[,] arrayIn, int columnIndex)
    {
        var n1 = arrayIn.GetLength(0);

        var arrayOut = new T[n1];
        for (var i = 0; i < n1; i++)
            arrayOut[i] = arrayIn[i, columnIndex];

        return arrayOut;
    }
    
    /// <summary>
    /// Creates one new 1D array per column of the 2D array.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="arrayIn">The source 2D array.</param>
    /// <returns>An enumeration of 1D arrays, one for each column of the source array.</returns>
    public static IEnumerable<T[]> ColumnsToArrays1D<T>(this T[,] arrayIn)
    {
        return arrayIn
            .GetLength(1)
            .GetRange(arrayIn.ColumnToArray1D);
    }


    /// <summary>
    /// Flattens the 2D array into a new list.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="columnMajorOrder">If true (default), items are added column-major; otherwise row-major.</param>
    /// <returns>A list containing all items of the 2D array.</returns>
    public static List<T> ToList<T>(this T[,] array, bool columnMajorOrder = true)
    {
        var rows = array.GetLength(0);
        var cols = array.GetLength(1);

        var result = new List<T>(rows * cols);

        if (columnMajorOrder)
        {
            for (var j = 0; j < cols; j++)
                for (var i = 0; i < rows; i++)
                    result.Add(array[i, j]);
        }
        else
        {
            for (var i = 0; i < rows; i++)
                for (var j = 0; j < cols; j++)
                    result.Add(array[i, j]);
        }

        return result;
    }


    /// <summary>
    /// Creates a lazily-evaluated read-only view of a single row of the 2D array.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="rowIndex">The index of the row to view.</param>
    /// <returns>A read-only list view over the items of the specified row.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Array2DAsReadOnlyList<T> ViewRow<T>(this T[,] array, int rowIndex)
    {
        return Array2DAsReadOnlyList<T>.Row(array, rowIndex);
    }
    
    /// <summary>
    /// Creates a lazily-evaluated read-only view of a single row of the 2D array, with each item mapped to an output type.
    /// </summary>
    /// <typeparam name="TIn">The type of the source array items.</typeparam>
    /// <typeparam name="TOut">The type of the mapped view items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="itemMap">A function mapping each source item to the output type.</param>
    /// <param name="rowIndex">The index of the row to view.</param>
    /// <returns>A read-only list view over the mapped items of the specified row.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Array2DAsReadOnlyList<TIn, TOut> ViewRow<TIn, TOut>(this TIn[,] array, Func<TIn, TOut> itemMap, int rowIndex)
    {
        return Array2DAsReadOnlyList<TIn, TOut>.Row(array, itemMap, rowIndex);
    }

    /// <summary>
    /// Creates a lazily-evaluated read-only view of a single column of the 2D array.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="colIndex">The index of the column to view.</param>
    /// <returns>A read-only list view over the items of the specified column.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Array2DAsReadOnlyList<T> ViewColumn<T>(this T[,] array, int colIndex)
    {
        return Array2DAsReadOnlyList<T>.Column(array, colIndex);
    }
    
    /// <summary>
    /// Creates a lazily-evaluated read-only view of the main diagonal of the 2D array.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <returns>A read-only list view over the items of the main diagonal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Array2DAsReadOnlyList<T> ViewDiagonal<T>(this T[,] array)
    {
        return Array2DAsReadOnlyList<T>.Diagonal(array);
    }
    
    /// <summary>
    /// Creates a lazily-evaluated read-only view of a sub-diagonal of the 2D array. The diagonal starts at
    /// (offset, 0) for a non-negative offset, or at (0, -offset) for a negative offset; an out-of-bounds offset yields an empty view.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="offset">The offset of the diagonal from the main diagonal.</param>
    /// <returns>A read-only list view over the items of the selected diagonal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Array2DAsReadOnlyList<T> ViewSubDiagonal<T>(this T[,] array, int offset)
    {
        return Array2DAsReadOnlyList<T>.SubDiagonal(array, offset);
    }
    
    /// <summary>
    /// Creates a lazily-evaluated read-only view of all cells of the 2D array traversed in row-major order.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <returns>A read-only list view over all items of the array in row-major order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Array2DAsReadOnlyList<T> ViewFullRowMajor<T>(this T[,] array)
    {
        return Array2DAsReadOnlyList<T>.FullRowMajor(array);
    }
    
    /// <summary>
    /// Creates a lazily-evaluated read-only view of all cells of the 2D array traversed in column-major order.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <returns>A read-only list view over all items of the array in column-major order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Array2DAsReadOnlyList<T> ViewFullColumnMajor<T>(this T[,] array)
    {
        return Array2DAsReadOnlyList<T>.FullColumnMajor(array);
    }
    
    /// <summary>
    /// Creates a lazily-evaluated read-only view over selected cells of the 2D array, given as (row, column) index pairs.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="indexPairs">The (row, column) index pairs selecting the viewed cells, in order.</param>
    /// <returns>A read-only list view over the selected items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Array2DAsReadOnlyList<T> ViewItems<T>(this T[,] array, params (int, int)[] indexPairs)
    {
        return Array2DAsReadOnlyList<T>.Create(array, indexPairs);
    }
    
    /// <summary>
    /// Creates a lazily-evaluated read-only view over selected cells of the 2D array, given as a list of (row, column) index pairs.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="indexPairList">The (row, column) index pairs selecting the viewed cells, in order.</param>
    /// <returns>A read-only list view over the selected items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Array2DAsReadOnlyList<T> ViewItems<T>(this T[,] array, IReadOnlyList<IPair<int>> indexPairList)
    {
        return Array2DAsReadOnlyList<T>.Create(array, indexPairList);
    }
    
    /// <summary>
    /// Creates a lazily-evaluated read-only view over selected cells of the 2D array, where the cell positions are produced by an index-to-(row, column) mapping.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="count">The number of cells in the view.</param>
    /// <param name="indexToIndexPairMap">A function mapping a view position to a (row, column) index pair.</param>
    /// <returns>A read-only list view over the selected items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Array2DAsReadOnlyList<T> ViewItems<T>(this T[,] array, int count, Func<int, Pair<int>> indexToIndexPairMap)
    {
        return Array2DAsReadOnlyList<T>.Create(array, count, indexToIndexPairMap);
    }
    
    /// <summary>
    /// Creates one lazily-evaluated read-only row view per row of the 2D array.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <returns>An enumeration of read-only list views, one for each row.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<Array2DAsReadOnlyList<T>> ViewRows<T>(this T[,] array)
    {
        return array
            .GetLength(0)
            .GetRange(array.ViewRow);
    }

    /// <summary>
    /// Creates one lazily-evaluated read-only column view per column of the 2D array.
    /// </summary>
    /// <param name="array">The source 2D array.</param>
    /// <returns>An enumeration of read-only list views, one for each column.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<Array2DAsReadOnlyList<double>> ViewColumns(this double[,] array)
    {
        return array
            .GetLength(1)
            .GetRange(array.ViewColumn);
    }


    /// <summary>
    /// Yields all items of the 2D array.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="columnMajorOrder">If true (default), items are yielded column-major; otherwise row-major.</param>
    /// <returns>An enumeration of all items of the array in the selected order.</returns>
    public static IEnumerable<T> GetItems<T>(this T[,] array, bool columnMajorOrder = true)
    {
        var rows = array.GetLength(0);
        var cols = array.GetLength(1);

        if (columnMajorOrder)
        {
            for (var j = 0; j < cols; j++)
                for (var i = 0; i < rows; i++)
                    yield return array[i, j];
        }
        else
        {
            for (var i = 0; i < rows; i++)
                for (var j = 0; j < cols; j++)
                    yield return array[i, j];
        }
    }

    /// <summary>
    /// Yields all items of the 2D array, each mapped by <paramref name="mappingFunc" />.
    /// </summary>
    /// <typeparam name="T">The type of the source array items.</typeparam>
    /// <typeparam name="T1">The type of the mapped items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="mappingFunc">A function applied to each item.</param>
    /// <param name="columnMajorOrder">If true (default), items are yielded column-major; otherwise row-major.</param>
    /// <returns>An enumeration of the mapped items in the selected order.</returns>
    public static IEnumerable<T1> GetItems<T, T1>(this T[,] array, Func<T, T1> mappingFunc, bool columnMajorOrder = true)
    {
        var rows = array.GetLength(0);
        var cols = array.GetLength(1);

        if (columnMajorOrder)
        {
            for (var j = 0; j < cols; j++)
                for (var i = 0; i < rows; i++)
                    yield return mappingFunc(array[i, j]);
        }
        else
        {
            for (var i = 0; i < rows; i++)
                for (var j = 0; j < cols; j++)
                    yield return mappingFunc(array[i, j]);
        }
    }

    /// <summary>
    /// Yields the items of a single row of the 2D array.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="rowIndex">The index of the row.</param>
    /// <returns>An enumeration of the items of the specified row.</returns>
    public static IEnumerable<T> GetRowItems<T>(this T[,] array, int rowIndex)
    {
        return Enumerable
            .Range(0, array.GetLength(1))
            .Select(i => array[rowIndex, i]);
    }

    /// <summary>
    /// Yields the items of a single row of the 2D array, each mapped by <paramref name="mappingFunc" />.
    /// </summary>
    /// <typeparam name="T">The type of the source array items.</typeparam>
    /// <typeparam name="T1">The type of the mapped items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="mappingFunc">A function applied to each item of the row.</param>
    /// <param name="rowIndex">The index of the row.</param>
    /// <returns>An enumeration of the mapped items of the specified row.</returns>
    public static IEnumerable<T1> GetRowItems<T, T1>(this T[,] array, Func<T, T1> mappingFunc, int rowIndex)
    {
        return Enumerable
            .Range(0, array.GetLength(1))
            .Select(i => mappingFunc(array[rowIndex, i]));
    }

    /// <summary>
    /// Yields the items of a single column of the 2D array.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="columnIndex">The index of the column.</param>
    /// <returns>An enumeration of the items of the specified column.</returns>
    public static IEnumerable<T> GetColumnItems<T>(this T[,] array, int columnIndex)
    {
        return Enumerable
            .Range(0, array.GetLength(0))
            .Select(i => array[i, columnIndex]);
    }

    /// <summary>
    /// Yields the items of a single column of the 2D array, each mapped by <paramref name="mappingFunc" />.
    /// </summary>
    /// <typeparam name="T">The type of the source array items.</typeparam>
    /// <typeparam name="T1">The type of the mapped items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="mappingFunc">A function applied to each item of the column.</param>
    /// <param name="columnIndex">The index of the column.</param>
    /// <returns>An enumeration of the mapped items of the specified column.</returns>
    public static IEnumerable<T1> GetColumnItems<T, T1>(this T[,] array, Func<T, T1> mappingFunc, int columnIndex)
    {
        return Enumerable
            .Range(0, array.GetLength(0))
            .Select(i => mappingFunc(array[i, columnIndex]));
    }


    /// <summary>
    /// Yields (index, item) tuples for all items of the 1D array.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 1D array.</param>
    /// <returns>An enumeration of (index, item) tuples.</returns>
    public static IEnumerable<Tuple<int, T>> GetIndexItemTuples<T>(this T[] array)
    {
        var n1 = array.Length;

        for (var i = 0; i < n1; i++)
            yield return Tuple.Create(i, array[i]);
    }

    /// <summary>
    /// Yields (index, item) tuples for all items of the 1D array, with each item mapped by <paramref name="mappingFunc" />.
    /// </summary>
    /// <typeparam name="T">The type of the source array items.</typeparam>
    /// <typeparam name="T1">The type of the mapped items.</typeparam>
    /// <param name="array">The source 1D array.</param>
    /// <param name="mappingFunc">A function applied to each item.</param>
    /// <returns>An enumeration of (index, mapped item) tuples.</returns>
    public static IEnumerable<Tuple<int, T1>> GetIndexItemTuples<T, T1>(this T[] array, Func<T, T1> mappingFunc)
    {
        var n1 = array.Length;

        for (var i = 0; i < n1; i++)
            yield return Tuple.Create(i, mappingFunc(array[i]));
    }

    /// <summary>
    /// Yields (index, item) tuples for the items of the 1D array that satisfy the selection predicate.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 1D array.</param>
    /// <param name="selectionFunc">A predicate selecting the items to include.</param>
    /// <returns>An enumeration of (index, item) tuples for the selected items.</returns>
    public static IEnumerable<Tuple<int, T>> GetIndexItemTuples<T>(this T[] array, Func<T, bool> selectionFunc)
    {
        var n1 = array.Length;

        for (var i = 0; i < n1; i++)
        {
            var item = array[i];

            if (selectionFunc(item))
                yield return Tuple.Create(i, item);
        }
    }

    /// <summary>
    /// Yields (index, item) tuples for the items of the 1D array that satisfy the selection predicate, with each selected item mapped by <paramref name="mappingFunc" />.
    /// </summary>
    /// <typeparam name="T">The type of the source array items.</typeparam>
    /// <typeparam name="T1">The type of the mapped items.</typeparam>
    /// <param name="array">The source 1D array.</param>
    /// <param name="mappingFunc">A function applied to each selected item.</param>
    /// <param name="selectionFunc">A predicate selecting the items to include.</param>
    /// <returns>An enumeration of (index, mapped item) tuples for the selected items.</returns>
    public static IEnumerable<Tuple<int, T1>> GetIndexItemTuples<T, T1>(this T[] array, Func<T, T1> mappingFunc, Func<T, bool> selectionFunc)
    {
        var n1 = array.Length;

        for (var i = 0; i < n1; i++)
        {
            var item = array[i];

            if (selectionFunc(item))
                yield return Tuple.Create(i, mappingFunc(item));
        }
    }

    /// <summary>
    /// Yields (index, item) tuples for the items of the 1D array that satisfy the index-aware selection predicate.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 1D array.</param>
    /// <param name="selectionFunc">A predicate receiving the index and the item, selecting the items to include.</param>
    /// <returns>An enumeration of (index, item) tuples for the selected items.</returns>
    public static IEnumerable<Tuple<int, T>> GetIndexItemTuples<T>(this T[] array, Func<int, T, bool> selectionFunc)
    {
        var n1 = array.Length;

        for (var i = 0; i < n1; i++)
        {
            var item = array[i];

            if (selectionFunc(i, item))
                yield return Tuple.Create(i, item);
        }
    }

    /// <summary>
    /// Yields (index, item) tuples for the items of the 1D array that satisfy the index-aware selection predicate, with each selected item mapped by <paramref name="mappingFunc" />.
    /// </summary>
    /// <typeparam name="T">The type of the source array items.</typeparam>
    /// <typeparam name="T1">The type of the mapped items.</typeparam>
    /// <param name="array">The source 1D array.</param>
    /// <param name="mappingFunc">A function applied to each selected item.</param>
    /// <param name="selectionFunc">A predicate receiving the index and the item, selecting the items to include.</param>
    /// <returns>An enumeration of (index, mapped item) tuples for the selected items.</returns>
    public static IEnumerable<Tuple<int, T1>> GetIndexItemTuples<T, T1>(this T[] array, Func<T, T1> mappingFunc, Func<int, T, bool> selectionFunc)
    {
        var n1 = array.Length;

        for (var i = 0; i < n1; i++)
        {
            var item = array[i];

            if (selectionFunc(i, item))
                yield return Tuple.Create(i, mappingFunc(item));
        }
    }


    /// <summary>
    /// Yields (row, column, item) tuples for all items of the 2D array.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <returns>An enumeration of (row, column, item) tuples.</returns>
    public static IEnumerable<Tuple<int, int, T>> GetIndexItemTuples<T>(this T[,] array)
    {
        var n1 = array.GetLength(0);
        var n2 = array.GetLength(1);

        for (var i = 0; i < n1; i++)
            for (var j = 0; j < n2; j++)
                yield return Tuple.Create(i, j, array[i, j]);
    }

    /// <summary>
    /// Yields (row, column, item) tuples for all items of the 2D array, with each item mapped by <paramref name="mappingFunc" />.
    /// </summary>
    /// <typeparam name="T">The type of the source array items.</typeparam>
    /// <typeparam name="T1">The type of the mapped items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="mappingFunc">A function applied to each item.</param>
    /// <returns>An enumeration of (row, column, mapped item) tuples.</returns>
    public static IEnumerable<Tuple<int, int, T1>> GetIndexItemTuples<T, T1>(this T[,] array, Func<T, T1> mappingFunc)
    {
        var n1 = array.GetLength(0);
        var n2 = array.GetLength(1);

        for (var i = 0; i < n1; i++)
            for (var j = 0; j < n2; j++)
                yield return Tuple.Create(i, j, mappingFunc(array[i, j]));
    }

    /// <summary>
    /// Yields (row, column, item) tuples for the items of the 2D array that satisfy the selection predicate.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="selectionFunc">A predicate selecting the items to include.</param>
    /// <returns>An enumeration of (row, column, item) tuples for the selected items.</returns>
    public static IEnumerable<Tuple<int, int, T>> GetIndexItemTuples<T>(this T[,] array, Func<T, bool> selectionFunc)
    {
        var n1 = array.GetLength(0);
        var n2 = array.GetLength(1);

        for (var i = 0; i < n1; i++)
            for (var j = 0; j < n2; j++)
            {
                var item = array[i, j];

                if (selectionFunc(item))
                    yield return Tuple.Create(i, j, item);
            }
    }

    /// <summary>
    /// Yields (row, column, item) tuples for the items of the 2D array that satisfy the selection predicate, with each selected item mapped by <paramref name="mappingFunc" />.
    /// </summary>
    /// <typeparam name="T">The type of the source array items.</typeparam>
    /// <typeparam name="T1">The type of the mapped items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="mappingFunc">A function applied to each selected item.</param>
    /// <param name="selectionFunc">A predicate selecting the items to include.</param>
    /// <returns>An enumeration of (row, column, mapped item) tuples for the selected items.</returns>
    public static IEnumerable<Tuple<int, int, T1>> GetIndexItemTuples<T, T1>(this T[,] array, Func<T, T1> mappingFunc, Func<T, bool> selectionFunc)
    {
        var n1 = array.GetLength(0);
        var n2 = array.GetLength(1);

        for (var i = 0; i < n1; i++)
            for (var j = 0; j < n2; j++)
            {
                var item = array[i, j];

                if (selectionFunc(item))
                    yield return Tuple.Create(i, j, mappingFunc(item));
            }
    }

    /// <summary>
    /// Yields (row, column, item) tuples for the items of the 2D array that satisfy the index-aware selection predicate.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="selectionFunc">A predicate receiving the row index, column index and item, selecting the items to include.</param>
    /// <returns>An enumeration of (row, column, item) tuples for the selected items.</returns>
    public static IEnumerable<Tuple<int, int, T>> GetIndexItemTuples<T>(this T[,] array, Func<int, int, T, bool> selectionFunc)
    {
        var n1 = array.GetLength(0);
        var n2 = array.GetLength(1);

        for (var i = 0; i < n1; i++)
            for (var j = 0; j < n2; j++)
            {
                var item = array[i, j];

                if (selectionFunc(i, j, item))
                    yield return Tuple.Create(i, j, item);
            }
    }

    /// <summary>
    /// Yields (row, column, item) tuples for the items of the 2D array that satisfy the index-aware selection predicate, with each selected item mapped by <paramref name="mappingFunc" />.
    /// </summary>
    /// <typeparam name="T">The type of the source array items.</typeparam>
    /// <typeparam name="T1">The type of the mapped items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="mappingFunc">A function applied to each selected item.</param>
    /// <param name="selectionFunc">A predicate receiving the row index, column index and item, selecting the items to include.</param>
    /// <returns>An enumeration of (row, column, mapped item) tuples for the selected items.</returns>
    public static IEnumerable<Tuple<int, int, T1>> GetIndexItemTuples<T, T1>(this T[,] array, Func<T, T1> mappingFunc, Func<int, int, T, bool> selectionFunc)
    {
        var n1 = array.GetLength(0);
        var n2 = array.GetLength(1);

        for (var i = 0; i < n1; i++)
            for (var j = 0; j < n2; j++)
            {
                var item = array[i, j];

                if (selectionFunc(i, j, item))
                    yield return Tuple.Create(i, j, mappingFunc(item));
            }
    }


    /// <summary>
    /// Yields (i, j, k, item) tuples for all items of the 3D array.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 3D array.</param>
    /// <returns>An enumeration of (i, j, k, item) tuples.</returns>
    public static IEnumerable<Tuple<int, int, int, T>> GetIndexItemTuples<T>(this T[,,] array)
    {
        var n1 = array.GetLength(0);
        var n2 = array.GetLength(1);
        var n3 = array.GetLength(2);

        for (var i = 0; i < n1; i++)
            for (var j = 0; j < n2; j++)
                for (var k = 0; k < n3; k++)
                    yield return Tuple.Create(i, j, k, array[i, j, k]);
    }

    /// <summary>
    /// Yields (i, j, k, item) tuples for all items of the 3D array, with each item mapped by <paramref name="mappingFunc" />.
    /// </summary>
    /// <typeparam name="T">The type of the source array items.</typeparam>
    /// <typeparam name="T1">The type of the mapped items.</typeparam>
    /// <param name="array">The source 3D array.</param>
    /// <param name="mappingFunc">A function applied to each item.</param>
    /// <returns>An enumeration of (i, j, k, mapped item) tuples.</returns>
    public static IEnumerable<Tuple<int, int, int, T1>> GetIndexItemTuples<T, T1>(this T[,,] array, Func<T, T1> mappingFunc)
    {
        var n1 = array.GetLength(0);
        var n2 = array.GetLength(1);
        var n3 = array.GetLength(2);

        for (var i = 0; i < n1; i++)
            for (var j = 0; j < n2; j++)
                for (var k = 0; k < n3; k++)
                    yield return Tuple.Create(i, j, k, mappingFunc(array[i, j, k]));
    }

    /// <summary>
    /// Yields (i, j, k, item) tuples for the items of the 3D array that satisfy the selection predicate.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 3D array.</param>
    /// <param name="selectionFunc">A predicate selecting the items to include.</param>
    /// <returns>An enumeration of (i, j, k, item) tuples for the selected items.</returns>
    public static IEnumerable<Tuple<int, int, int, T>> GetIndexItemTuples<T>(this T[,,] array, Func<T, bool> selectionFunc)
    {
        var n1 = array.GetLength(0);
        var n2 = array.GetLength(1);
        var n3 = array.GetLength(2);

        for (var i = 0; i < n1; i++)
            for (var j = 0; j < n2; j++)
                for (var k = 0; k < n3; k++)
                {
                    var item = array[i, j, k];

                    if (selectionFunc(item))
                        yield return Tuple.Create(i, j, k, item);
                }
    }

    /// <summary>
    /// Yields (i, j, k, item) tuples for the items of the 3D array that satisfy the selection predicate, with each selected item mapped by <paramref name="mappingFunc" />.
    /// </summary>
    /// <typeparam name="T">The type of the source array items.</typeparam>
    /// <typeparam name="T1">The type of the mapped items.</typeparam>
    /// <param name="array">The source 3D array.</param>
    /// <param name="mappingFunc">A function applied to each selected item.</param>
    /// <param name="selectionFunc">A predicate selecting the items to include.</param>
    /// <returns>An enumeration of (i, j, k, mapped item) tuples for the selected items.</returns>
    public static IEnumerable<Tuple<int, int, int, T1>> GetIndexItemTuples<T, T1>(this T[,,] array, Func<T, T1> mappingFunc, Func<T, bool> selectionFunc)
    {
        var n1 = array.GetLength(0);
        var n2 = array.GetLength(1);
        var n3 = array.GetLength(2);

        for (var i = 0; i < n1; i++)
            for (var j = 0; j < n2; j++)
                for (var k = 0; k < n3; k++)
                {
                    var item = array[i, j, k];

                    if (selectionFunc(item))
                        yield return Tuple.Create(i, j, k, mappingFunc(item));
                }
    }

    /// <summary>
    /// Yields (i, j, k, item) tuples for the items of the 3D array that satisfy the index-aware selection predicate.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 3D array.</param>
    /// <param name="selectionFunc">A predicate receiving the three indices and the item, selecting the items to include.</param>
    /// <returns>An enumeration of (i, j, k, item) tuples for the selected items.</returns>
    public static IEnumerable<Tuple<int, int, int, T>> GetIndexItemTuples<T>(this T[,,] array, Func<int, int, int, T, bool> selectionFunc)
    {
        var n1 = array.GetLength(0);
        var n2 = array.GetLength(1);
        var n3 = array.GetLength(2);

        for (var i = 0; i < n1; i++)
            for (var j = 0; j < n2; j++)
                for (var k = 0; k < n3; k++)
                {
                    var item = array[i, j, k];

                    if (selectionFunc(i, j, k, item))
                        yield return Tuple.Create(i, j, k, item);
                }
    }

    /// <summary>
    /// Yields (i, j, k, item) tuples for the items of the 3D array that satisfy the index-aware selection predicate, with each selected item mapped by <paramref name="mappingFunc" />.
    /// </summary>
    /// <typeparam name="T">The type of the source array items.</typeparam>
    /// <typeparam name="T1">The type of the mapped items.</typeparam>
    /// <param name="array">The source 3D array.</param>
    /// <param name="mappingFunc">A function applied to each selected item.</param>
    /// <param name="selectionFunc">A predicate receiving the three indices and the item, selecting the items to include.</param>
    /// <returns>An enumeration of (i, j, k, mapped item) tuples for the selected items.</returns>
    public static IEnumerable<Tuple<int, int, int, T1>> GetIndexItemTuples<T, T1>(this T[,,] array, Func<T, T1> mappingFunc, Func<int, int, int, T, bool> selectionFunc)
    {
        var n1 = array.GetLength(0);
        var n2 = array.GetLength(1);
        var n3 = array.GetLength(2);

        for (var i = 0; i < n1; i++)
            for (var j = 0; j < n2; j++)
                for (var k = 0; k < n3; k++)
                {
                    var item = array[i, j, k];

                    if (selectionFunc(i, j, k, item))
                        yield return Tuple.Create(i, j, k, mappingFunc(item));
                }
    }


    /// <summary>
    /// Creates a new array containing the items of the source list in reverse order.
    /// </summary>
    /// <typeparam name="T">The type of the list items.</typeparam>
    /// <param name="array">The source list.</param>
    /// <returns>A new array with the items in reverse order.</returns>
    public static T[] ArrayReverse<T>(this IReadOnlyList<T> array)
    {
        var n = array.Count;
        var result = new T[n];

        for (var i = 0; i < n; i++)
            result[i] = array[n - i - 1];

        return result;
    }


    /// <summary>
    /// Element-wise maps two lists into a new array of the longer length; the shorter list is padded with <paramref name="initItem" />.
    /// </summary>
    /// <typeparam name="T">The type of the list items.</typeparam>
    /// <param name="array1">The first source list.</param>
    /// <param name="array2">The second source list.</param>
    /// <param name="initItem">The padding value used where a list is shorter.</param>
    /// <param name="itemMapping">The function combining corresponding items of the two lists.</param>
    /// <returns>A new array containing the mapped items.</returns>
    public static T[] MapItems<T>(this IReadOnlyList<T> array1, IReadOnlyList<T> array2, T initItem, Func<T, T, T> itemMapping)
    {
        var count1 = array1.Count;
        var count2 = array2.Count;
        var count = Math.Max(count1, count2);

        var newArray = new T[count];

        for (var i = 0; i < count; i++)
        {
            var s1 = i < count1
                ? array1[i]
                : initItem;

            var s2 = i < count2
                ? array2[i]
                : initItem;

            newArray[i] = itemMapping(s1, s2);
        }

        return newArray;
    }

    /// <summary>
    /// Maps each item of the list into a new array of the same length.
    /// </summary>
    /// <typeparam name="TIn">The type of the source list items.</typeparam>
    /// <typeparam name="TOut">The type of the mapped items.</typeparam>
    /// <param name="array1">The source list.</param>
    /// <param name="itemMapping">A function applied to each item.</param>
    /// <returns>A new array containing the mapped items.</returns>
    public static TOut[] MapItems<TIn, TOut>(this IReadOnlyList<TIn> array1, Func<TIn, TOut> itemMapping)
    {
        var count = array1.Count;
        var newArray = new TOut[count];

        for (var i = 0; i < count; i++)
            newArray[i] = itemMapping(array1[i]);

        return newArray;
    }

    /// <summary>
    /// Maps each item of the list, together with its index, into a new array of the same length.
    /// </summary>
    /// <typeparam name="TIn">The type of the source list items.</typeparam>
    /// <typeparam name="TOut">The type of the mapped items.</typeparam>
    /// <param name="array1">The source list.</param>
    /// <param name="itemMapping">A function receiving the index and the item.</param>
    /// <returns>A new array containing the mapped items.</returns>
    public static TOut[] MapItems<TIn, TOut>(this IReadOnlyList<TIn> array1, Func<int, TIn, TOut> itemMapping)
    {
        var count = array1.Count;
        var newArray = new TOut[count];

        for (var i = 0; i < count; i++)
            newArray[i] = itemMapping(i, array1[i]);

        return newArray;
    }

    /// <summary>
    /// Element-wise maps two lists into a new array of the longer length; the shorter list is padded with values produced by the corresponding init factories.
    /// </summary>
    /// <typeparam name="TIn1">The type of the first list items.</typeparam>
    /// <typeparam name="TIn2">The type of the second list items.</typeparam>
    /// <typeparam name="TOut">The type of the mapped items.</typeparam>
    /// <param name="array1">The first source list.</param>
    /// <param name="array2">The second source list.</param>
    /// <param name="initFunc1">Factory producing the padding value where <paramref name="array1" /> is shorter.</param>
    /// <param name="initFunc2">Factory producing the padding value where <paramref name="array2" /> is shorter.</param>
    /// <param name="itemMapping">The function combining corresponding items of the two lists.</param>
    /// <returns>A new array containing the mapped items.</returns>
    public static TOut[] MapItems<TIn1, TIn2, TOut>(this IReadOnlyList<TIn1> array1, IReadOnlyList<TIn2> array2, Func<TIn1> initFunc1, Func<TIn2> initFunc2, Func<TIn1, TIn2, TOut> itemMapping)
    {
        var count1 = array1.Count;
        var count2 = array2.Count;
        var count = Math.Max(count1, count2);

        var newArray = new TOut[count];

        for (var i = 0; i < count; i++)
        {
            var s1 = i < count1
                ? array1[i]
                : initFunc1();

            var s2 = i < count2
                ? array2[i]
                : initFunc2();

            newArray[i] = itemMapping(s1, s2);
        }

        return newArray;
    }


    /// <summary>
    /// Maps the items of the 2D array passing the filter into a new array of the same shape; items failing the filter are replaced by <paramref name="initItem" />.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="itemMapping">A function applied to the items passing the filter.</param>
    /// <param name="initItem">The value replacing the items failing the filter.</param>
    /// <param name="itemFilter">A predicate selecting the items to map.</param>
    /// <returns>A new 2D array of the same shape containing the mapped and replaced items.</returns>
    public static T[,] MapItems<T>(this T[,] array, Func<T, T> itemMapping, T initItem, Func<T, bool> itemFilter)
    {
        var rowsCount = array.GetLength(0);
        var colsCount = array.GetLength(1);

        var newArray = new T[rowsCount, colsCount];

        for (var i = 0; i < rowsCount; i++)
        for (var j = 0; j < colsCount; j++)
        {
            var item = array[i, j];

            newArray[i, j] = itemFilter(item) 
                ? itemMapping(array[i, j]) 
                : initItem;
        }

        return newArray;
    }
    
    /// <summary>
    /// Computes a general matrix product of two 2D arrays: each result item is a fold of <paramref name="accumulatorFunc" />
    /// over the inner dimension max(columns of array1, rows of array2), with out-of-range entries replaced by <paramref name="initItem" />.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array1">The left (first) operand array.</param>
    /// <param name="array2">The right (second) operand array.</param>
    /// <param name="initItem">The initial accumulator value, also used for out-of-range entries.</param>
    /// <param name="accumulatorFunc">The function accumulating (current, array1[i, k], array2[k, j]) into the result.</param>
    /// <returns>A new 2D array of shape (rows of array1, columns of array2).</returns>
    public static T[,] MapItems<T>(this T[,] array1, T[,] array2, T initItem, Func<T, T, T, T> accumulatorFunc)
    {
        var rowsCount1 = array1.GetLength(0);
        var colsCount1 = array1.GetLength(1);

        var rowsCount2 = array2.GetLength(0);
        var colsCount2 = array2.GetLength(1);

        var innerCount = Math.Max(colsCount1, rowsCount2);

        var newArray = new T[rowsCount1, colsCount2];

        for (var i = 0; i < rowsCount1; i++)
        {
            for (var j = 0; j < colsCount2; j++)
            {
                var item = initItem;

                for (var k = 0; k < innerCount; k++)
                {
                    var aik = i < rowsCount1 && k < colsCount1
                        ? array1[i, k]
                        : initItem;

                    var bkj = k < rowsCount2 && j < colsCount2
                        ? array2[k, j]
                        : initItem;

                    item = accumulatorFunc(item, aik, bkj);
                }

                newArray[i, j] = item;
            }
        }

        return newArray;
    }

    /// <summary>
    /// Maps every item of the 2D array against a fixed scalar into a new array of the same shape.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array1">The source 2D array.</param>
    /// <param name="item2">The fixed scalar passed as the second argument to the mapping.</param>
    /// <param name="itemMapping">The function combining each array item with the scalar.</param>
    /// <returns>A new 2D array of the same shape containing the mapped items.</returns>
    public static T[,] MapItems<T>(this T[,] array1, T item2, Func<T, T, T> itemMapping)
    {
        var rowsCount = array1.GetLength(0);
        var colsCount = array1.GetLength(1);

        var array = new T[rowsCount, colsCount];

        for (var i = 0; i < rowsCount; i++)
        for (var j = 0; j < colsCount; j++)
        {
            array[i, j] = itemMapping(
                array1[i, j],
                item2
            );
        }

        return array;
    }

    /// <summary>
    /// Maps a fixed scalar against every item of the 2D array into a new array of the same shape.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="item1">The fixed scalar passed as the first argument to the mapping.</param>
    /// <param name="array2">The source 2D array.</param>
    /// <param name="itemMapping">The function combining the scalar with each array item.</param>
    /// <returns>A new 2D array of the same shape containing the mapped items.</returns>
    public static T[,] MapItems<T>(this T item1, T[,] array2, Func<T, T, T> itemMapping)
    {
        var rowsCount = array2.GetLength(0);
        var colsCount = array2.GetLength(1);

        var array = new T[rowsCount, colsCount];

        for (var i = 0; i < rowsCount; i++)
        for (var j = 0; j < colsCount; j++)
        {
            array[i, j] = itemMapping(
                item1,
                array2[i, j]
            );
        }

        return array;
    }

    /// <summary>
    /// Element-wise maps two 2D arrays of the same shape into a new array using the shape of <paramref name="array1" />.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array1">The first source array, which determines the result shape.</param>
    /// <param name="array2">The second source array.</param>
    /// <param name="itemMapping">The function combining corresponding items of the two arrays.</param>
    /// <returns>A new 2D array containing the mapped items.</returns>
    public static T[,] MapItems<T>(this T[,] array1, T[,] array2, Func<T, T, T> itemMapping)
    {
        var rowsCount = array1.GetLength(0);
        var colsCount = array1.GetLength(1);

        var array = new T[rowsCount, colsCount];

        for (var i = 0; i < rowsCount; i++)
        for (var j = 0; j < colsCount; j++)
        {
            array[i, j] = itemMapping(
                array1[i, j],
                array2[i, j]
            );
        }

        return array;
    }
    
    /// <summary>
    /// Element-wise maps two 2D arrays into a new array of the maximum row and column counts; both arrays are padded with <paramref name="initItem" /> where out of range.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array1">The first source array.</param>
    /// <param name="array2">The second source array.</param>
    /// <param name="initItem">The padding value used where an array is smaller.</param>
    /// <param name="itemMapping">The function combining corresponding items of the two arrays.</param>
    /// <returns>A new 2D array of the maximum dimensions containing the mapped items.</returns>
    public static T[,] MapItems<T>(this T[,] array1, T[,] array2, T initItem, Func<T, T, T> itemMapping)
    {
        var rowCount1 = array1.GetLength(0);
        var colCount1 = array1.GetLength(1);

        var rowCount2 = array2.GetLength(0);
        var colCount2 = array2.GetLength(1);

        var rowCount = Math.Max(rowCount1, rowCount2);
        var colCount = Math.Max(colCount1, colCount2);

        var newArray = new T[rowCount, colCount];

        for (var j = 0; j < colCount; j++)
        for (var i = 0; i < rowCount; i++)
        {
            var s1 = i < rowCount1 && j < colCount1
                ? array1[i, j]
                : initItem;

            var s2 = i < rowCount2 && j < colCount2
                ? array2[i, j]
                : initItem;

            newArray[i, j] = itemMapping(s1, s2);
        }

        return newArray;
    }


    /// <summary>
    /// Maps each item of the 1D array into a new array of the same length.
    /// </summary>
    /// <typeparam name="TIn">The type of the source array items.</typeparam>
    /// <typeparam name="TOut">The type of the mapped items.</typeparam>
    /// <param name="arrayIn">The source 1D array.</param>
    /// <param name="mapFunc">A function applied to each item.</param>
    /// <returns>A new 1D array containing the mapped items.</returns>
    public static TOut[] MapItems<TIn, TOut>(this TIn[] arrayIn, Func<TIn, TOut> mapFunc)
    {
        var n = arrayIn.Length;
        var arrayOut = new TOut[n];

        for (var i = 0; i < n; i++)
            arrayOut[i] = mapFunc(arrayIn[i]);

        return arrayOut;
    }

    /// <summary>
    /// Maps each item of the 2D array into a new array of the same shape.
    /// </summary>
    /// <typeparam name="TIn">The type of the source array items.</typeparam>
    /// <typeparam name="TOut">The type of the mapped items.</typeparam>
    /// <param name="arrayIn">The source 2D array.</param>
    /// <param name="mapFunc">A function applied to each item.</param>
    /// <returns>A new 2D array containing the mapped items.</returns>
    public static TOut[,] MapItems<TIn, TOut>(this TIn[,] arrayIn, Func<TIn, TOut> mapFunc)
    {
        var n1 = arrayIn.GetLength(0);
        var n2 = arrayIn.GetLength(1);
        var arrayOut = new TOut[n1, n2];

        for (var i = 0; i < n1; i++)
        for (var j = 0; j < n2; j++)
            arrayOut[i, j] = mapFunc(arrayIn[i, j]);

        return arrayOut;
    }

    /// <summary>
    /// Maps each item of the 3D array into a new array of the same shape.
    /// </summary>
    /// <typeparam name="TIn">The type of the source array items.</typeparam>
    /// <typeparam name="TOut">The type of the mapped items.</typeparam>
    /// <param name="arrayIn">The source 3D array.</param>
    /// <param name="mapFunc">A function applied to each item.</param>
    /// <returns>A new 3D array containing the mapped items.</returns>
    public static TOut[,,] MapItems<TIn, TOut>(this TIn[,,] arrayIn, Func<TIn, TOut> mapFunc)
    {
        var n1 = arrayIn.GetLength(0);
        var n2 = arrayIn.GetLength(1);
        var n3 = arrayIn.GetLength(2);
        var arrayOut = new TOut[n1, n2, n3];

        for (var i = 0; i < n1; i++)
        for (var j = 0; j < n2; j++)
        for (var k = 0; k < n3; k++)
            arrayOut[i, j, k] = mapFunc(arrayIn[i, j, k]);

        return arrayOut;
    }
    
    /// <summary>
    /// Maps each item of the 2D array, together with its row and column indices, into a new array of the same shape.
    /// </summary>
    /// <typeparam name="TIn">The type of the source array items.</typeparam>
    /// <typeparam name="TOut">The type of the mapped items.</typeparam>
    /// <param name="array1">The source 2D array.</param>
    /// <param name="itemMapping">A function receiving the row index, column index and item.</param>
    /// <returns>A new 2D array containing the mapped items.</returns>
    public static TOut[,] MapItems<TIn, TOut>(this TIn[,] array1, Func<int, int, TIn, TOut> itemMapping)
    {
        var rowsCount = array1.GetLength(0);
        var colsCount = array1.GetLength(1);
        var newArray = new TOut[rowsCount, colsCount];

        for (var i = 0; i < rowsCount; i++)
            for (var j = 0; j < colsCount; j++)
                newArray[i, j] = itemMapping(i, j, array1[i, j]);

        return newArray;
    }

    /// <summary>
    /// Element-wise maps two 2D arrays into a new array of the maximum row and column counts; the arrays are padded with values produced by the corresponding init factories where out of range.
    /// </summary>
    /// <typeparam name="TIn1">The type of the first array items.</typeparam>
    /// <typeparam name="TIn2">The type of the second array items.</typeparam>
    /// <typeparam name="TOut">The type of the mapped items.</typeparam>
    /// <param name="array1">The first source array.</param>
    /// <param name="array2">The second source array.</param>
    /// <param name="initFunc1">Factory producing the padding value for <paramref name="array1" />.</param>
    /// <param name="initFunc2">Factory producing the padding value for <paramref name="array2" />.</param>
    /// <param name="itemMapping">The function combining corresponding items of the two arrays.</param>
    /// <returns>A new 2D array of the maximum dimensions containing the mapped items.</returns>
    public static TOut[,] MapItems<TIn1, TIn2, TOut>(this TIn1[,] array1, TIn2[,] array2, Func<TIn1> initFunc1, Func<TIn2> initFunc2, Func<TIn1, TIn2, TOut> itemMapping)
    {
        var rowCount1 = array1.GetLength(0);
        var colCount1 = array1.GetLength(1);

        var rowCount2 = array2.GetLength(0);
        var colCount2 = array2.GetLength(1);

        var rowCount = Math.Max(rowCount1, rowCount2);
        var colCount = Math.Max(colCount1, colCount2);

        var newArray = new TOut[rowCount, colCount];

        for (var j = 0; j < colCount; j++)
            for (var i = 0; i < rowCount; i++)
            {
                var s1 = i < rowCount1 && j < colCount1
                    ? array1[i, j]
                    : initFunc1();

                var s2 = i < rowCount2 && j < colCount2
                    ? array2[i, j]
                    : initFunc2();

                newArray[i, j] = itemMapping(s1, s2);
            }

        return newArray;
    }

    //public static T[,] MapItems(this T[,] array1, T[,] array2, T initItem, Func<T, T, T> accumulatorFunc)
    //{
    //    var rowsCount1 = array1.GetLength(0);
    //    var colsCount1 = array1.GetLength(1);

    //    var rowsCount2 = array2.GetLength(0);
    //    var colsCount2 = array2.GetLength(1);

    //    var innerCount = Math.Max(colsCount1, rowsCount2);

    //    var newArray = new T[rowsCount1, colsCount2];

    //    for (var i = 0; i < rowsCount1; i++)
    //    {
    //        for (var j = 0; j < colsCount2; j++)
    //        {
    //            var item = initItem;

    //            for (var k = 0; k < innerCount; k++)
    //            {
    //                var aik = i < rowsCount1 && k < colsCount1
    //                    ? array1[i, k]
    //                    : initItem;

    //                var bkj = k < rowsCount2 && j < colsCount2
    //                    ? array2[k, j]
    //                    : initItem;

    //                item = accumulatorFunc(item, aik, bkj);
    //            }

    //            newArray[i, j] = item;
    //        }
    //    }

    //    return newArray;
    //}

    /// <summary>
    /// Computes a general matrix product of two 2D arrays, like the corresponding <c>initItem</c>-based overload,
    /// but with the initial accumulator value produced by <paramref name="accumulatorInitFunc" /> and the padding values by the init factories.
    /// Each result item folds <paramref name="accumulatorFunc" /> over the inner dimension max(columns of array1, rows of array2).
    /// </summary>
    /// <typeparam name="TIn1">The type of the first array items.</typeparam>
    /// <typeparam name="TIn2">The type of the second array items.</typeparam>
    /// <typeparam name="TOut">The type of the result items.</typeparam>
    /// <param name="array1">The left (first) operand array.</param>
    /// <param name="array2">The right (second) operand array.</param>
    /// <param name="initFunc1">Factory producing the padding value for <paramref name="array1" />.</param>
    /// <param name="initFunc2">Factory producing the padding value for <paramref name="array2" />.</param>
    /// <param name="accumulatorInitFunc">Factory producing the initial accumulator value for each result cell.</param>
    /// <param name="accumulatorFunc">The function accumulating (current, array1[i, k], array2[k, j]) into the result.</param>
    /// <returns>A new 2D array of shape (rows of array1, columns of array2).</returns>
    public static TOut[,] MapItems<TIn1, TIn2, TOut>(this TIn1[,] array1, TIn2[,] array2, Func<TIn1> initFunc1, Func<TIn2> initFunc2, Func<TOut> accumulatorInitFunc, Func<TOut, TIn1, TIn2, TOut> accumulatorFunc)
    {
        var rowsCount1 = array1.GetLength(0);
        var colsCount1 = array1.GetLength(1);

        var rowsCount2 = array2.GetLength(0);
        var colsCount2 = array2.GetLength(1);

        var innerCount = Math.Max(colsCount1, rowsCount2);

        var newArray = new TOut[rowsCount1, colsCount2];

        for (var i = 0; i < rowsCount1; i++)
        {
            for (var j = 0; j < colsCount2; j++)
            {
                var accumulator = accumulatorInitFunc();

                for (var k = 0; k < innerCount; k++)
                {
                    var aik = i < rowsCount1 && k < colsCount1
                        ? array1[i, k]
                        : initFunc1();

                    var bkj = k < rowsCount2 && j < colsCount2
                        ? array2[k, j]
                        : initFunc2();

                    accumulator = accumulatorFunc(accumulator, aik, bkj);
                }

                newArray[i, j] = accumulator;
            }
        }

        return newArray;
    }
    

    /// <summary>
    /// Creates a by-value copy of the 2D array: a new array of the same dimensions with every element copied.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <returns>A new 2D array containing the copied items.</returns>
    public static T[,] GetArrayCopy<T>(this T[,] array)
    {
        var n1 = array.GetLength(0);
        var n2 = array.GetLength(1);
        var arrayOut = new T[n1, n2];

        for (var i = 0; i < n1; i++)
            for (var j = 0; j < n2; j++)
                arrayOut[i, j] = array[i, j];

        return arrayOut;
    }

    /// <summary>
    /// Creates a rectangular sub-array of the 2D array starting at the given (row, column) position.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <param name="row1">The starting row index.</param>
    /// <param name="col1">The starting column index.</param>
    /// <param name="rowCount">The number of rows of the sub-array.</param>
    /// <param name="colCount">The number of columns of the sub-array.</param>
    /// <returns>A new 2D array of the requested size.</returns>
    public static T[,] GetSubArray<T>(this T[,] array, int row1, int col1, int rowCount, int colCount)
    {
        var arrayOut = new T[rowCount, colCount];

        for (var i = 0; i < rowCount; i++)
            for (var j = 0; j < colCount; j++)
                arrayOut[i, j] = array[i + row1, j + col1];

        return arrayOut;
    }

    /// <summary>
    /// Computes the element-wise sum of two 2D arrays of the same shape.
    /// </summary>
    /// <param name="array1">The first operand array, which determines the result shape.</param>
    /// <param name="array2">The second operand array.</param>
    /// <returns>A new 2D array whose items are the sums of the corresponding items of the operands.</returns>
    public static double[,] Add(this double[,] array1, double[,] array2)
    {
        return array1.MapItems(array2, (a, b) => a + b);
    }

    /// <summary>
    /// Computes the element-wise difference of two 2D arrays of the same shape.
    /// </summary>
    /// <param name="array1">The first operand array, which determines the result shape.</param>
    /// <param name="array2">The second operand array.</param>
    /// <returns>A new 2D array whose items are the differences of the corresponding items of the operands.</returns>
    public static double[,] Subtract(this double[,] array1, double[,] array2)
    {
        return array1.MapItems(array2, (a, b) => a - b);
    }

    /// <summary>
    /// Creates a transposed copy of the 2D array, with rows and columns swapped.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The source 2D array.</param>
    /// <returns>A new 2D array whose item [i, j] is the source item [j, i].</returns>
    public static T[,] Transpose<T>(this T[,] array)
    {
        var n1 = array.GetLength(0);
        var n2 = array.GetLength(1);
        var arrayOut = new T[n2, n1];

        for (var i = 0; i < n1; i++)
            for (var j = 0; j < n2; j++)
                arrayOut[j, i] = array[i, j];

        return arrayOut;
    }


    /// <summary>
    /// Replaces each item of the 1D array in place with its mapped value.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The array to update in place.</param>
    /// <param name="mapFunc">A function applied to each item.</param>
    public static void SetItems<T>(this T[] array, Func<T, T> mapFunc)
    {
        var n1 = array.Length;

        for (var i = 0; i < n1; i++)
            array[i] = mapFunc(array[i]);
    }

    /// <summary>
    /// Replaces each item of the 2D array in place with its mapped value.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The array to update in place.</param>
    /// <param name="mapFunc">A function applied to each item.</param>
    public static void SetItems<T>(this T[,] array, Func<T, T> mapFunc)
    {
        var n1 = array.GetLength(0);
        var n2 = array.GetLength(1);

        for (var i = 0; i < n1; i++)
            for (var j = 0; j < n2; j++)
                array[i, j] = mapFunc(array[i, j]);
    }

    /// <summary>
    /// Replaces each item of the 3D array in place with its mapped value.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="array">The array to update in place.</param>
    /// <param name="mapFunc">A function applied to each item.</param>
    public static void SetItems<T>(this T[,,] array, Func<T, T> mapFunc)
    {
        var n1 = array.GetLength(0);
        var n2 = array.GetLength(1);
        var n3 = array.GetLength(2);

        for (var i = 0; i < n1; i++)
            for (var j = 0; j < n2; j++)
                for (var k = 0; k < n3; k++)
                    array[i, j, k] = mapFunc(array[i, j, k]);
    }


    /// <summary>
    /// Creates a copy of the 1D array; for reference element types the element references are copied.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="arrayIn">The source 1D array.</param>
    /// <returns>A new 1D array containing the copied items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T[] GetShallowCopy<T>(this T[] arrayIn)
    {
        var arrayOut = new T[arrayIn.Length];

        arrayIn.CopyTo(arrayOut, 0);

        return arrayOut;
    }

    /// <summary>
    /// Creates a copy of the items of the 1D array within the given inclusive index range.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="arrayIn">The source 1D array.</param>
    /// <param name="i1">The first index of the range (inclusive).</param>
    /// <param name="i2">The last index of the range (inclusive).</param>
    /// <returns>A new 1D array containing the copied items.</returns>
    public static T[] GetShallowCopy<T>(this T[] arrayIn, int i1, int i2)
    {
        var n1 = i2 - i1 + 1;
        var arrayOut = new T[n1];

        for (var i = 0; i < n1; i++)
            arrayOut[i] = arrayIn[i + i1];

        return arrayOut;
    }

    /// <summary>
    /// Creates a copy of the items of the 1D array selected by an index list.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="arrayIn">The source 1D array.</param>
    /// <param name="indicesList">The indices of the items to copy, in order.</param>
    /// <returns>A new 1D array containing the selected items.</returns>
    public static T[] GetShallowCopy<T>(this T[] arrayIn, IReadOnlyList<int> indicesList)
    {
        var n1 = indicesList.Count;
        var arrayOut = new T[n1];

        for (var i = 0; i < n1; i++)
        {
            var rowIndex = indicesList[i];

            arrayOut[i] = arrayIn[rowIndex];
        }

        return arrayOut;
    }

    /// <summary>
    /// Creates a copy of the items of the 2D array within the given inclusive row and column index ranges.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="arrayIn">The source 2D array.</param>
    /// <param name="i1">The first row index of the range (inclusive).</param>
    /// <param name="i2">The last row index of the range (inclusive).</param>
    /// <param name="j1">The first column index of the range (inclusive).</param>
    /// <param name="j2">The last column index of the range (inclusive).</param>
    /// <returns>A new 2D array containing the copied items.</returns>
    public static T[,] GetShallowCopy<T>(this T[,] arrayIn, int i1, int i2, int j1, int j2)
    {
        var n1 = i2 - i1 + 1;
        var n2 = j2 - j1 + 1;
        var arrayOut = new T[n1, n2];

        for (var i = 0; i < n1; i++)
            for (var j = 0; j < n2; j++)
                arrayOut[i, j] = arrayIn[i + i1, j + j1];

        return arrayOut;
    }

    /// <summary>
    /// Creates a copy of the items of the 2D array selected by row and column index lists.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="arrayIn">The source 2D array.</param>
    /// <param name="rowIndicesList">The indices of the rows to copy, in order.</param>
    /// <param name="colIndicesList">The indices of the columns to copy, in order.</param>
    /// <returns>A new 2D array containing the selected items.</returns>
    public static T[,] GetShallowCopy<T>(this T[,] arrayIn, IReadOnlyList<int> rowIndicesList, IReadOnlyList<int> colIndicesList)
    {
        var n1 = rowIndicesList.Count;
        var n2 = colIndicesList.Count;
        var arrayOut = new T[n1, n2];

        for (var i = 0; i < n1; i++)
        {
            var rowIndex = rowIndicesList[i];

            for (var j = 0; j < n2; j++)
            {
                var colIndex = colIndicesList[j];

                arrayOut[i, j] = arrayIn[rowIndex, colIndex];
            }
        }

        return arrayOut;
    }

    /// <summary>
    /// Creates a copy of the items of the 3D array within the given inclusive index ranges of each dimension.
    /// </summary>
    /// <typeparam name="T">The type of the array items.</typeparam>
    /// <param name="arrayIn">The source 3D array.</param>
    /// <param name="i1">The first index of the first dimension (inclusive).</param>
    /// <param name="i2">The last index of the first dimension (inclusive).</param>
    /// <param name="j1">The first index of the second dimension (inclusive).</param>
    /// <param name="j2">The last index of the second dimension (inclusive).</param>
    /// <param name="k1">The first index of the third dimension (inclusive).</param>
    /// <param name="k2">The last index of the third dimension (inclusive).</param>
    /// <returns>A new 3D array containing the copied items.</returns>
    public static T[,,] GetShallowCopy<T>(this T[,,] arrayIn, int i1, int i2, int j1, int j2, int k1, int k2)
    {
        var n1 = i2 - i1 + 1;
        var n2 = j2 - j1 + 1;
        var n3 = k2 - k1 + 1;
        var arrayOut = new T[n1, n2, n3];

        for (var i = 0; i < n1; i++)
            for (var j = 0; j < n2; j++)
                for (var k = 0; k < n3; k++)
                    arrayOut[i, j, k] = arrayIn[i + i1, j + j1, k + k1];

        return arrayOut;
    }

    //TODO: Complete this: GetRow, SetRow, GetColumn, SetColumn, SwapRows, SwapColumns, etc.



}