using System.Collections;
using System.Runtime.CompilerServices;
using TextComposerLib.Structures.Tuples;

namespace TextComposerLib.Structures.Lists
{
    /// <summary>
    /// A read-only list view over selected cells of a 2D array. Each view index is mapped
    /// to a (row, column) pair by <see cref="IndexToIndexPairMap"/>.
    /// </summary>
    /// <typeparam name="T">The item type of the underlying array.</typeparam>
    public class Array2DAsReadOnlyList<T> :
        IReadOnlyList<T>
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Array2DAsReadOnlyList<T> Row(T[,] baseArray, int rowIndex)
        {
            var count = baseArray.GetLength(1);

            return new Array2DAsReadOnlyList<T>(
                baseArray,
                count,
                index => new Pair<int>(rowIndex, index)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Array2DAsReadOnlyList<T> Column(T[,] baseArray, int colIndex)
        {
            var count = baseArray.GetLength(0);

            return new Array2DAsReadOnlyList<T>(
                baseArray,
                count,
                index => new Pair<int>(index, colIndex)
            );
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Array2DAsReadOnlyList<T> Diagonal(T[,] baseArray)
        {
            var count = Math.Min(
                baseArray.GetLength(0), 
                baseArray.GetLength(1)
            );

            return new Array2DAsReadOnlyList<T>(
                baseArray,
                count,
                index => new Pair<int>(index, index)
            );
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Array2DAsReadOnlyList<T> SubDiagonal(T[,] baseArray, int offset)
        {
            var rows = baseArray.GetLength(0);
            var cols = baseArray.GetLength(1);

            // Compute starting position of diagonal
            var startRow = offset >= 0 ? offset : 0;
            var startCol = offset >= 0 ? 0 : -offset;

            // Check if start is out of bounds
            if (startRow >= rows || startCol >= cols)
                return new Array2DAsReadOnlyList<T>(
                    baseArray, 
                    0, 
                    _ => new Pair<int>(0, 0)
                );

            // Number of elements on this diagonal
            var count = Math.Min(rows - startRow, cols - startCol);

            return new Array2DAsReadOnlyList<T>(
                baseArray, 
                count, 
                index => new Pair<int>(startRow + index, startCol + index)
            );
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Array2DAsReadOnlyList<T> FullRowMajor(T[,] baseArray)
        {
            var rows = baseArray.GetLength(0);
            var cols = baseArray.GetLength(1);
            var count = rows * cols;

            return new Array2DAsReadOnlyList<T>(
                baseArray, 
                count, 
                IndexToIndexPairFunc
            );

            Pair<int> IndexToIndexPairFunc(int index)
            {
                var i = index / cols; // row index
                var j = index % cols; // column index
                return new Pair<int>(i, j);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Array2DAsReadOnlyList<T> FullColumnMajor(T[,] baseArray)
        {
            var rows = baseArray.GetLength(0);
            var cols = baseArray.GetLength(1);
            var count = rows * cols;

            return new Array2DAsReadOnlyList<T>(
                baseArray, 
                count, 
                IndexToIndexPairFunc
            );

            Pair<int> IndexToIndexPairFunc(int index)
            {
                var j = index / rows; // column index
                var i = index % rows; // row index
                return new Pair<int>(i, j);
            }
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Array2DAsReadOnlyList<T> Create(T[,] baseArray, params (int, int)[] indexPairs)
        {
            var count = indexPairs.Length;

            return new Array2DAsReadOnlyList<T>(
                baseArray, 
                count, 
                index => indexPairs[index]
            );
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Array2DAsReadOnlyList<T> Create(T[,] baseArray, IReadOnlyList<IPair<int>> indexPairList)
        {
            var count = indexPairList.Count;

            return new Array2DAsReadOnlyList<T>(
                baseArray, 
                count, 
                index => indexPairList[index].ToPair()
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Array2DAsReadOnlyList<T> Create(T[,] baseArray, int count, Func<int, Pair<int>> indexToIndexPairMap)
        {
            return new Array2DAsReadOnlyList<T>(
                baseArray, 
                count, 
                indexToIndexPairMap
            );
        }


        /// <summary>
        /// The underlying 2D array.
        /// </summary>
        public T[,] BaseArray { get; }

        /// <summary>
        /// The number of cells visible through this view.
        /// </summary>
        public int Count { get; }

        /// <summary>
        /// The function mapping each view index to its (row, column) pair in the base array.
        /// </summary>
        public Func<int, Pair<int>> IndexToIndexPairMap { get; }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private Array2DAsReadOnlyList(T[,] baseArray, int count, Func<int, Pair<int>> indexToIndexPairMap)
        {
            BaseArray = baseArray;
            Count = count;
            IndexToIndexPairMap = indexToIndexPairMap;
        }


        /// <summary>
        /// Gets the base-array cell selected by <see cref="IndexToIndexPairMap"/> for the given view index.
        /// </summary>
        /// <param name="index">The view index.</param>
        /// <exception cref="IndexOutOfRangeException">Thrown when the index is outside [0, <see cref="Count"/>).</exception>
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= Count)
                    throw new IndexOutOfRangeException();

                var (i, j) = IndexToIndexPairMap(index);

                return BaseArray[i, j];
            }
        }

        /// <summary>
        /// Enumerates the visible cells in view-index order.
        /// </summary>
        /// <returns>An enumerator over the visible cells.</returns>
        public IEnumerator<T> GetEnumerator()
        {
            for (var index = 0; index < Count; index++)
            {
                var (i, j) = IndexToIndexPairMap(index);

                yield return BaseArray[i, j];
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    /// <summary>
    /// A read-only list view over selected cells of a 2D array, with an item-mapping function
    /// applied to each cell. Each view index is mapped to a (row, column) pair by
    /// <see cref="IndexToIndexPairMap"/> and the cell value is transformed by <see cref="ItemMap"/>.
    /// </summary>
    /// <typeparam name="TIn">The item type of the underlying array.</typeparam>
    /// <typeparam name="TOut">The item type of the view after mapping.</typeparam>
    public class Array2DAsReadOnlyList<TIn, TOut> :
        IReadOnlyList<TOut>
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Array2DAsReadOnlyList<TIn, TOut> Row(TIn[,] baseArray, Func<TIn, TOut> itemMap, int rowIndex)
        {
            var count = baseArray.GetLength(1);

            return new Array2DAsReadOnlyList<TIn, TOut>(
                baseArray,
                itemMap,
                count,
                index => new Pair<int>(rowIndex, index)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Array2DAsReadOnlyList<TIn, TOut> Column(TIn[,] baseArray, Func<TIn, TOut> itemMap, int colIndex)
        {
            var count = baseArray.GetLength(0);

            return new Array2DAsReadOnlyList<TIn, TOut>(
                baseArray,
                itemMap,
                count,
                index => new Pair<int>(index, colIndex)
            );
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Array2DAsReadOnlyList<TIn, TOut> Diagonal(TIn[,] baseArray, Func<TIn, TOut> itemMap)
        {
            var count = Math.Min(
                baseArray.GetLength(0), 
                baseArray.GetLength(1)
            );

            return new Array2DAsReadOnlyList<TIn, TOut>(
                baseArray,
                itemMap,
                count,
                index => new Pair<int>(index, index)
            );
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Array2DAsReadOnlyList<TIn, TOut> SubDiagonal(TIn[,] baseArray, Func<TIn, TOut> itemMap, int offset)
        {
            var rows = baseArray.GetLength(0);
            var cols = baseArray.GetLength(1);

            // Compute starting position of diagonal
            var startRow = offset >= 0 ? offset : 0;
            var startCol = offset >= 0 ? 0 : -offset;

            // Check if start is out of bounds
            if (startRow >= rows || startCol >= cols)
                return new Array2DAsReadOnlyList<TIn, TOut>(
                    baseArray, 
                    itemMap,
                    0, 
                    _ => new Pair<int>(0, 0)
                );

            // Number of elements on this diagonal
            var count = Math.Min(rows - startRow, cols - startCol);

            return new Array2DAsReadOnlyList<TIn, TOut>(
                baseArray, 
                itemMap,
                count, 
                index => new Pair<int>(startRow + index, startCol + index)
            );
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Array2DAsReadOnlyList<TIn, TOut> FullRowMajor(TIn[,] baseArray, Func<TIn, TOut> itemMap)
        {
            var rows = baseArray.GetLength(0);
            var cols = baseArray.GetLength(1);
            var count = rows * cols;

            return new Array2DAsReadOnlyList<TIn, TOut>(
                baseArray, 
                itemMap,
                count, 
                IndexToIndexPairFunc
            );

            Pair<int> IndexToIndexPairFunc(int index)
            {
                var i = index / cols; // row index
                var j = index % cols; // column index
                return new Pair<int>(i, j);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Array2DAsReadOnlyList<TIn, TOut> FullColumnMajor(TIn[,] baseArray, Func<TIn, TOut> itemMap)
        {
            var rows = baseArray.GetLength(0);
            var cols = baseArray.GetLength(1);
            var count = rows * cols;

            return new Array2DAsReadOnlyList<TIn, TOut>(
                baseArray, 
                itemMap,
                count, 
                IndexToIndexPairFunc
            );

            Pair<int> IndexToIndexPairFunc(int index)
            {
                var j = index / rows; // column index
                var i = index % rows; // row index
                return new Pair<int>(i, j);
            }
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Array2DAsReadOnlyList<TIn, TOut> Create(TIn[,] baseArray, Func<TIn, TOut> itemMap, params (int, int)[] indexPairs)
        {
            var count = indexPairs.Length;

            return new Array2DAsReadOnlyList<TIn, TOut>(
                baseArray, 
                itemMap,
                count, 
                index => indexPairs[index]
            );
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Array2DAsReadOnlyList<TIn, TOut> Create(TIn[,] baseArray, Func<TIn, TOut> itemMap, IReadOnlyList<IPair<int>> indexPairList)
        {
            var count = indexPairList.Count;

            return new Array2DAsReadOnlyList<TIn, TOut>(
                baseArray, 
                itemMap,
                count, 
                index => indexPairList[index].ToPair()
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Array2DAsReadOnlyList<TIn, TOut> Create(TIn[,] baseArray, Func<TIn, TOut> itemMap, int count, Func<int, Pair<int>> indexToIndexPairMap)
        {
            return new Array2DAsReadOnlyList<TIn, TOut>(
                baseArray, 
                itemMap,
                count, 
                indexToIndexPairMap
            );
        }


        /// <summary>
        /// The underlying 2D array.
        /// </summary>
        public TIn[,] BaseArray { get; }

        /// <summary>
        /// The number of cells visible through this view.
        /// </summary>
        public int Count { get; }

        /// <summary>
        /// The function mapping each view index to its (row, column) pair in the base array.
        /// </summary>
        public Func<int, Pair<int>> IndexToIndexPairMap { get; }

        /// <summary>
        /// The function transforming each selected cell value into a view item.
        /// </summary>
        public Func<TIn, TOut> ItemMap { get; }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private Array2DAsReadOnlyList(TIn[,] baseArray, Func<TIn, TOut> itemMap, int count, Func<int, Pair<int>> indexToIndexPairMap)
        {
            BaseArray = baseArray;
            Count = count;
            IndexToIndexPairMap = indexToIndexPairMap;
            ItemMap = itemMap;
        }


        /// <summary>
        /// Gets the item obtained by applying <see cref="ItemMap"/> to the base-array cell selected
        /// by <see cref="IndexToIndexPairMap"/> for the given view index.
        /// </summary>
        /// <param name="index">The view index.</param>
        /// <exception cref="IndexOutOfRangeException">Thrown when the index is outside [0, <see cref="Count"/>).</exception>
        public TOut this[int index]
        {
            get
            {
                if (index < 0 || index >= Count)
                    throw new IndexOutOfRangeException();

                var (i, j) = IndexToIndexPairMap(index);

                return ItemMap(BaseArray[i, j]);
            }
        }

        /// <summary>
        /// Enumerates the mapped items of the visible cells in view-index order.
        /// </summary>
        /// <returns>An enumerator over the mapped items.</returns>
        public IEnumerator<TOut> GetEnumerator()
        {
            for (var index = 0; index < Count; index++)
            {
                var (i, j) = IndexToIndexPairMap(index);

                yield return ItemMap(BaseArray[i, j]);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
