using System.Collections;

namespace TextComposerLib.Structures.Lists
{
    /// <summary>
    /// A list that stores only non-default values in a sorted index dictionary.
    /// Unset positions read as <see cref="DefaultValue"/>; <see cref="Count"/> is the logical length.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    public sealed class SparseList<T> :
        IReadOnlyList<T> where T : IEquatable<T>
    {
        private readonly SortedDictionary<int, T> _indexValueDictionary
            = new SortedDictionary<int, T>();


        /// <summary>
        /// The value returned for positions that have not been set. Never null.
        /// </summary>
        public T DefaultValue { get; }

        /// <summary>
        /// The number of stored (non-default) entries.
        /// </summary>
        public int SparseCount
            => _indexValueDictionary.Count;

        /// <summary>
        /// The sorted indices of the stored (non-default) entries.
        /// </summary>
        public SortedDictionary<int, T>.KeyCollection Indices
            => _indexValueDictionary.Keys;

        /// <summary>
        /// The stored (non-default) values, in index order.
        /// </summary>
        public SortedDictionary<int, T>.ValueCollection Items
            => _indexValueDictionary.Values;

        /// <summary>
        /// The stored (index, value) entries, in index order.
        /// </summary>
        public IEnumerable<KeyValuePair<int, T>> IndexItemPairs
            => _indexValueDictionary;

        /// <summary>
        /// The smallest stored index, or -1 when the list stores no entries.
        /// </summary>
        public int FirstIndex
            => _indexValueDictionary.Count > 0 ?_indexValueDictionary.Keys.First() : -1;

        /// <summary>
        /// The largest stored index, or -1 when the list stores no entries.
        /// </summary>
        public int LastIndex
            => _indexValueDictionary.Count > 0 ?_indexValueDictionary.Keys.Last() : -1;

        /// <summary>
        /// The logical length of the list (high-water mark); it grows when writing past the end.
        /// </summary>
        public int Count { get; private set; }

        /// <summary>
        /// Gets or sets the value at the given index. The getter returns <see cref="DefaultValue"/>
        /// for unset indices; the setter stores non-default values and removes the entry when the
        /// value equals <see cref="DefaultValue"/>.
        /// </summary>
        /// <param name="index">The index; must be non-negative.</param>
        /// <exception cref="IndexOutOfRangeException">Thrown when the index is negative.</exception>
        /// <exception cref="ArgumentNullException">Thrown when setting a null value.</exception>
        public T this[int index]
        {
            get
            {
                if (index < 0)
                    throw new IndexOutOfRangeException();

                return _indexValueDictionary.GetValueOrDefault(index, DefaultValue);
            }
            set
            {
                if (index < 0)
                    throw new IndexOutOfRangeException();

                if (value is null) 
                    throw new ArgumentNullException(nameof(value));

                if (DefaultValue.Equals(value))
                {
                    _indexValueDictionary.Remove(index);
                }
                else
                {
                    if (_indexValueDictionary.ContainsKey(index))
                        _indexValueDictionary[index] = value;
                    else
                        _indexValueDictionary.Add(index, value);

                    if (index + 1 > Count)
                        Count = index + 1;
                }
            }
        }


        /// <summary>
        /// Initializes an empty sparse list with the given default value.
        /// </summary>
        /// <param name="defaultValue">The value returned for unset positions; must be non-null.</param>
        /// <exception cref="ArgumentNullException">Thrown when the default value is null.</exception>
        public SparseList(T defaultValue)
        {
            if (defaultValue is null)
                throw new ArgumentNullException(nameof(defaultValue));

            DefaultValue = defaultValue;
        }


        /// <summary>
        /// Removes all stored entries and resets <see cref="Count"/> to zero.
        /// </summary>
        public void Clear()
        {
            _indexValueDictionary.Clear();
            Count = 0;
        }

        /// <summary>
        /// Shrinks <see cref="Count"/> to one past the largest stored index (or 0 when empty).
        /// </summary>
        /// <returns>The new logical length.</returns>
        public int ResetCount()
        {
            Count = _indexValueDictionary.Count == 0
                ? 0 
                : _indexValueDictionary.Keys.Last() + 1;

            return Count;
        }

        /// <summary>
        /// Appends a value at the current <see cref="Count"/>. Default values only advance
        /// <see cref="Count"/> without being stored.
        /// </summary>
        /// <param name="value">The value to append; must be non-null.</param>
        /// <exception cref="ArgumentNullException">Thrown when the value is null.</exception>
        public void Add(T value)
        {
            if (value is null) 
                throw new ArgumentNullException(nameof(value));

            if (!DefaultValue.Equals(value))
                _indexValueDictionary.Add(Count, value);

            Count++;
        }

        /// <summary>
        /// Enumerates all logical items from index 0 to <see cref="Count"/> - 1, filling gaps
        /// with <see cref="DefaultValue"/>.
        /// </summary>
        /// <returns>An enumerator over the logical items.</returns>
        public IEnumerator<T> GetEnumerator()
        {
            var index1 = -1;
            foreach (var (index2, value2) in _indexValueDictionary)
            {
                var n = index2 - index1 - 1;

                for (var i = 0; i < n; i++)
                    yield return DefaultValue;

                yield return value2;
                index1 = index2;
            }

            {
                var n = Count - index1 - 1;

                for (var i = 0; i < n; i++)
                    yield return DefaultValue;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
