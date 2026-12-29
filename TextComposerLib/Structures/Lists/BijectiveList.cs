using System.Collections;

namespace TextComposerLib.Structures.Lists
{
    /// <summary>
    /// A read-only list wrapper in which each value maps to a unique key through the
    /// <see cref="ValueToKeyMap"/> function, giving O(1) key- and value-based lookups.
    /// </summary>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    public sealed class BijectiveList<TKey, TValue> :
        IReadOnlyList<TValue> where TKey : IEquatable<TKey>
    {
        private readonly IReadOnlyList<TValue> _valueList;
        private readonly Dictionary<TKey, int> _keyIndexDictionary
            = new Dictionary<TKey, int>();


        /// <summary>
        /// The number of values in the list.
        /// </summary>
        public int Count
            => _valueList.Count;

        /// <summary>
        /// The function mapping each value to its unique key.
        /// </summary>
        public Func<TValue, TKey> ValueToKeyMap { get; }

        /// <summary>
        /// The keys of the values in the list.
        /// </summary>
        public IEnumerable<TKey> Keys
            => _keyIndexDictionary.Keys;

        /// <summary>
        /// The values in the list.
        /// </summary>
        public IEnumerable<TValue> Values
            => _valueList;

        /// <summary>
        /// Gets the value at the given position.
        /// </summary>
        /// <param name="index">The zero-based position in the list.</param>
        public TValue this[int index]
            => _valueList[index];


        /// <summary>
        /// Constructs a bijective list from a read-only value list and a key-mapping function.
        /// </summary>
        /// <param name="valueList">The underlying list of values.</param>
        /// <param name="valueToKeyMap">The function mapping each value to its unique key.</param>
        /// <exception cref="ArgumentException">Thrown when two values map to the same key.</exception>
        public BijectiveList(IReadOnlyList<TValue> valueList, Func<TValue, TKey> valueToKeyMap)
        {
            _valueList = valueList;
            ValueToKeyMap = valueToKeyMap;

            var index = 0;
            foreach (var value in _valueList)
                _keyIndexDictionary.Add(ValueToKeyMap(value), index++);
        }
        
        
        /// <summary>
        /// Determines whether the given position is within the list.
        /// </summary>
        /// <param name="index">The zero-based position to test.</param>
        /// <returns>True when the position holds a value.</returns>
        public bool ContainsIndex(int index)
        {
            return index >= 0 && index < _valueList.Count;
        }

        /// <summary>
        /// Determines whether the list contains a value with the given key.
        /// </summary>
        /// <param name="key">The key to locate.</param>
        /// <returns>True when the key is present.</returns>
        public bool ContainsKey(TKey key)
        {
            return _keyIndexDictionary.ContainsKey(key);
        }

        /// <summary>
        /// Determines whether the list contains the given value, by testing its mapped key.
        /// </summary>
        /// <param name="value">The value to locate.</param>
        /// <returns>True when the value's key is present.</returns>
        public bool ContainsValue(TValue value)
        {
            var key = ValueToKeyMap(value);

            return _keyIndexDictionary.ContainsKey(key);
        }


        /// <summary>
        /// Gets the key of the value at the given position.
        /// </summary>
        /// <param name="index">The zero-based position in the list.</param>
        /// <returns>The key of the value at that position.</returns>
        public TKey GetKeyByIndex(int index)
        {
            var value = _valueList[index];

            return ValueToKeyMap(value);
        }

        /// <summary>
        /// Gets the value at the given position.
        /// </summary>
        /// <param name="index">The zero-based position in the list.</param>
        /// <returns>The value at that position.</returns>
        public TValue GetValueByIndex(int index)
        {
            return _valueList[index];
        }

        /// <summary>
        /// Gets the key-value pair at the given position.
        /// </summary>
        /// <param name="index">The zero-based position in the list.</param>
        /// <returns>The key-value pair at that position.</returns>
        public KeyValuePair<TKey, TValue> GetKeyValueByIndex(int index)
        {
            var value = _valueList[index];

            return new KeyValuePair<TKey, TValue>(ValueToKeyMap(value), value);
        }


        /// <summary>
        /// Gets the position of the value with the given key.
        /// </summary>
        /// <param name="key">The key to locate.</param>
        /// <returns>The zero-based position of the value.</returns>
        /// <exception cref="KeyNotFoundException">Thrown when the key is not present.</exception>
        public int GetIndexByKey(TKey key)
        {
            return _keyIndexDictionary[key];
        }

        /// <summary>
        /// Gets the value with the given key.
        /// </summary>
        /// <param name="key">The key to locate.</param>
        /// <returns>The value mapped to the key.</returns>
        /// <exception cref="KeyNotFoundException">Thrown when the key is not present.</exception>
        public TValue GetValueByKey(TKey key)
        {
            var index = _keyIndexDictionary[key];

            return _valueList[index];
        }

        /// <summary>
        /// Gets the position and value with the given key.
        /// </summary>
        /// <param name="key">The key to locate.</param>
        /// <returns>A pair of the zero-based position and the value mapped to the key.</returns>
        /// <exception cref="KeyNotFoundException">Thrown when the key is not present.</exception>
        public KeyValuePair<int, TValue> GetIndexValueByKey(TKey key)
        {
            var index = _keyIndexDictionary[key];

            return new KeyValuePair<int, TValue>(index, _valueList[index]);
        }


        /// <summary>
        /// Gets the key of the given value by applying <see cref="ValueToKeyMap"/>.
        /// </summary>
        /// <param name="value">The value to map to a key.</param>
        /// <returns>The key of the value.</returns>
        public TKey GetKeyByValue(TValue value)
        {
            return ValueToKeyMap(value);
        }

        /// <summary>
        /// Gets the position of the given value by applying <see cref="ValueToKeyMap"/>.
        /// </summary>
        /// <param name="value">The value to locate.</param>
        /// <returns>The zero-based position of the value.</returns>
        /// <exception cref="KeyNotFoundException">Thrown when the value's key is not present.</exception>
        public int GetIndexByValue(TValue value)
        {
            var key = ValueToKeyMap(value);

            return _keyIndexDictionary[key];
        }

        /// <summary>
        /// Gets the position and key of the given value by applying <see cref="ValueToKeyMap"/>.
        /// </summary>
        /// <param name="value">The value to locate.</param>
        /// <returns>A pair of the zero-based position and the key of the value.</returns>
        /// <exception cref="KeyNotFoundException">Thrown when the value's key is not present.</exception>
        public KeyValuePair<int, TKey> GetIndexKeyByValue(TValue value)
        {
            var key = ValueToKeyMap(value);

            return new KeyValuePair<int, TKey>(_keyIndexDictionary[key], key);
        }
        

        /// <summary>
        /// Attempts to get the key of the value at the given position.
        /// </summary>
        /// <param name="index">The zero-based position in the list.</param>
        /// <returns>A tuple whose Item1 is true on success; Item2 is the key, or the default on failure.</returns>
        public Tuple<bool, TKey?> TryGetKeyByIndex(int index)
        {
            if (index >= 0 && index < _valueList.Count)
            {
                var value = _valueList[index];

                var key = ValueToKeyMap(value);

                return new Tuple<bool, TKey?>(true, key);
            }

            return new Tuple<bool, TKey?>(false, default);
        }
        
        /// <summary>
        /// Attempts to get the value at the given position.
        /// </summary>
        /// <param name="index">The zero-based position in the list.</param>
        /// <returns>A tuple whose Item1 is true on success; Item2 is the value, or the default on failure.</returns>
        public Tuple<bool, TValue?> TryGetValueByIndex(int index)
        {
            if (index >= 0 && index < _valueList.Count)
            {
                var value = _valueList[index];

                return new Tuple<bool, TValue?>(true, value);
            }

            return new Tuple<bool, TValue?>(false, default);
        }
        
        /// <summary>
        /// Attempts to get the key-value pair at the given position.
        /// </summary>
        /// <param name="index">The zero-based position in the list.</param>
        /// <returns>A tuple whose Item1 is true on success; Item2 is the key and Item3 the value, or defaults on failure.</returns>
        public Tuple<bool, TKey?, TValue?> TryGetKeyValueByIndex(int index)
        {
            if (index >= 0 && index < _valueList.Count)
            {
                var value = _valueList[index];

                var key = ValueToKeyMap(value);

                return new Tuple<bool, TKey?, TValue?>(true, key, value);
            }

            return new Tuple<bool, TKey?, TValue?>(false, default, default);
        }

        
        /// <summary>
        /// Attempts to get the position of the value with the given key.
        /// </summary>
        /// <param name="key">The key to locate.</param>
        /// <returns>A tuple whose Item1 is true on success; Item2 is the position, or -1 on failure.</returns>
        public Tuple<bool, int> TryGetIndexByKey(TKey key)
        {
            return _keyIndexDictionary.TryGetValue(key, out var index) 
                ? new Tuple<bool, int>(true, index) 
                : new Tuple<bool, int>(false, -1);
        }

        /// <summary>
        /// Attempts to get the value with the given key.
        /// </summary>
        /// <param name="key">The key to locate.</param>
        /// <returns>A tuple whose Item1 is true on success; Item2 is the value, or the default on failure.</returns>
        public Tuple<bool, TValue?> TryGetValueByKey(TKey key)
        {
            return _keyIndexDictionary.TryGetValue(key, out var index) 
                ? new Tuple<bool, TValue?>(true, _valueList[index]) 
                : new Tuple<bool, TValue?>(false, default);
        }

        /// <summary>
        /// Attempts to get the position and value with the given key.
        /// </summary>
        /// <param name="key">The key to locate.</param>
        /// <returns>A tuple whose Item1 is true on success; Item2 is the position (or -1) and Item3 the value (or default) on failure.</returns>
        public Tuple<bool, int, TValue?> TryGetIndexValueByKey(TKey key)
        {
            return _keyIndexDictionary.TryGetValue(key, out var index) 
                ? new Tuple<bool, int, TValue?>(true, index, _valueList[index]) 
                : new Tuple<bool, int, TValue?>(false, -1, default);
        }

        
        /// <summary>
        /// Attempts to get the position of the given value by applying <see cref="ValueToKeyMap"/>.
        /// </summary>
        /// <param name="value">The value to locate.</param>
        /// <returns>A tuple whose Item1 is true on success; Item2 is the position, or -1 on failure.</returns>
        public Tuple<bool, int> TryGetIndexByValue(TValue value)
        {
            var key = ValueToKeyMap(value);

            return _keyIndexDictionary.TryGetValue(key, out var index) 
                ? new Tuple<bool, int>(true, index) 
                : new Tuple<bool, int>(false, -1);
        }

        /// <summary>
        /// Attempts to get the key of the given value by applying <see cref="ValueToKeyMap"/>.
        /// </summary>
        /// <param name="value">The value to locate.</param>
        /// <returns>A tuple whose Item1 is true when the value's key is present; Item2 is the key, or the default on failure.</returns>
        public Tuple<bool, TKey?> TryGetKeyByValue(TValue value)
        {
            var key = ValueToKeyMap(value);

            return _keyIndexDictionary.ContainsKey(key) 
                ? new Tuple<bool, TKey?>(true, key) 
                : new Tuple<bool, TKey?>(false, default);
        }

        /// <summary>
        /// Attempts to get the position and key of the given value by applying <see cref="ValueToKeyMap"/>.
        /// </summary>
        /// <param name="value">The value to locate.</param>
        /// <returns>A tuple whose Item1 is true on success; Item2 is the position (or -1) and Item3 the key (or default) on failure.</returns>
        public Tuple<bool, int, TKey?> TryGetIndexKeyByValue(TValue value)
        {
            var key = ValueToKeyMap(value);

            return _keyIndexDictionary.TryGetValue(key, out var index) 
                ? new Tuple<bool, int, TKey?>(true, index, key) 
                : new Tuple<bool, int, TKey?>(false, -1, default);
        }


        /// <summary>
        /// Enumerates the values in the list.
        /// </summary>
        /// <returns>An enumerator over the values.</returns>
        public IEnumerator<TValue> GetEnumerator()
        {
            return _valueList.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
