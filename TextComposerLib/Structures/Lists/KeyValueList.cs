using System.Collections;

namespace TextComposerLib.Structures.Lists
{
    /// <summary>
    /// An ordered list of key-value pairs with O(1) key-based lookup. Keys must be unique.
    /// </summary>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    public class KeyValueList<TKey, TValue> :
        IReadOnlyList<TValue>
        where TKey : IEquatable<TKey>
    {
        private readonly List<TKey> _keyList;
        private readonly List<TValue> _valueList;
        private readonly Dictionary<TKey, int> _keyIndexDictionary;

        /// <summary>
        /// The number of key-value pairs in the list.
        /// </summary>
        public int Count
            => _valueList.Count;

        /// <summary>
        /// The keys in the list, in insertion order.
        /// </summary>
        public IReadOnlyList<TKey> Keys
            => _keyList;

        /// <summary>
        /// The values in the list, in insertion order.
        /// </summary>
        public IReadOnlyList<TValue> Values
            => _valueList;

        /// <summary>
        /// Enumerates all key-value pairs in the list, in insertion order.
        /// </summary>
        public IEnumerable<KeyValuePair<TKey, TValue>> KeyValuePairs
        {
            get
            {
                for (var i = 0; i < Count; i++)
                    yield return new KeyValuePair<TKey, TValue>(
                        _keyList[i], 
                        _valueList[i]
                    );
            }
        }

        /// <summary>
        /// Gets or sets the value stored at the given position. The key at that position is not changed.
        /// </summary>
        /// <param name="index">The zero-based position in the list.</param>
        public TValue this[int index]
        {
            get => _valueList[index];
            set => _valueList[index] = value;
        }


        /// <summary>
        /// Initializes an empty <see cref="KeyValueList{TKey,TValue}"/>.
        /// </summary>
        public KeyValueList()
        {
            _keyList = new List<TKey>();
            _valueList = new List<TValue>();
            _keyIndexDictionary = new Dictionary<TKey, int>();
        }

        /// <summary>
        /// Initializes an empty <see cref="KeyValueList{TKey,TValue}"/> with the given initial capacity.
        /// </summary>
        /// <param name="capacity">The initial capacity of the internal lists.</param>
        public KeyValueList(int capacity)
        {
            _keyList = new List<TKey>(capacity);
            _valueList = new List<TValue>(capacity);
            _keyIndexDictionary = new Dictionary<TKey, int>();
        }
        
        /// <summary>
        /// Initializes a <see cref="KeyValueList{TKey,TValue}"/> from a sequence of key-value pairs.
        /// </summary>
        /// <param name="keyValuePairs">The key-value pairs to store. Keys must be unique.</param>
        public KeyValueList(IEnumerable<KeyValuePair<TKey, TValue>> keyValuePairs)
        {
            _keyList = new List<TKey>();
            _valueList = new List<TValue>();
            _keyIndexDictionary = new Dictionary<TKey, int>();

            var index = 0;

            foreach (var (key, value) in keyValuePairs)
            {
                _keyIndexDictionary.Add(key, index);
                _keyList.Add(key);
                _valueList.Add(value);
                
                index++;
            }
        }


        /// <summary>
        /// Removes all key-value pairs from the list.
        /// </summary>
        /// <returns>This list, for chaining.</returns>
        public KeyValueList<TKey, TValue> Clear()
        {
            _keyList.Clear();
            _valueList.Clear();
            _keyIndexDictionary.Clear();

            return this;
        }

        /// <summary>
        /// Removes the key-value pair at the given position and re-indexes the remaining keys.
        /// </summary>
        /// <param name="index">The zero-based position to remove.</param>
        /// <returns>True if a pair was removed; false when the index is out of range.</returns>
        public bool RemoveByIndex(int index)
        {
            if (index < 0 || index >= Count)
                return false;

            var key = _keyList[index];

            _keyList.RemoveAt(index);
            _valueList.RemoveAt(index);
            _keyIndexDictionary.Remove(key);

            //Re-index the keys that followed the removed position
            for (var i = index; i < _keyList.Count; i++)
                _keyIndexDictionary[_keyList[i]] = i;

            return true;
        }

        /// <summary>
        /// Removes the key-value pair with the given key and re-indexes the remaining keys.
        /// </summary>
        /// <param name="key">The key of the pair to remove.</param>
        /// <returns>True if a pair was removed; false when the key is not found.</returns>
        public bool RemoveByKey(TKey key)
        {
            if (!_keyIndexDictionary.TryGetValue(key, out var index))
                return false;

            _keyList.RemoveAt(index);
            _valueList.RemoveAt(index);
            _keyIndexDictionary.Remove(key);

            //Re-index the keys that followed the removed position
            for (var i = index; i < _keyList.Count; i++)
                _keyIndexDictionary[_keyList[i]] = i;

            return true;
        }


        /// <summary>
        /// Determines whether the given position is within the list.
        /// </summary>
        /// <param name="index">The zero-based position to test.</param>
        /// <returns>True when the position holds a key-value pair.</returns>
        public bool ContainsIndex(int index)
        {
            return index >= 0 && index < Count;
        }

        /// <summary>
        /// Determines whether the list contains a pair with the given key.
        /// </summary>
        /// <param name="key">The key to locate.</param>
        /// <returns>True when the key is present.</returns>
        public bool ContainsKey(TKey key)
        {
            return _keyIndexDictionary.ContainsKey(key);
        }


        /// <summary>
        /// Gets the key stored at the given position.
        /// </summary>
        /// <param name="index">The zero-based position in the list.</param>
        /// <returns>The key at that position.</returns>
        public TKey GetKeyByIndex(int index)
        {
            return _keyList[index];
        }

        /// <summary>
        /// Gets the value stored at the given position.
        /// </summary>
        /// <param name="index">The zero-based position in the list.</param>
        /// <returns>The value at that position.</returns>
        public TValue GetValueByIndex(int index)
        {
            return _valueList[index];
        }

        /// <summary>
        /// Gets the key-value pair stored at the given position.
        /// </summary>
        /// <param name="index">The zero-based position in the list.</param>
        /// <returns>The key-value pair at that position.</returns>
        public KeyValuePair<TKey, TValue> GetKeyValueByIndex(int index)
        {
            return new KeyValuePair<TKey, TValue>(
                _keyList[index],
                _valueList[index]
            );
        }
        

        /// <summary>
        /// Gets the position of the pair with the given key.
        /// </summary>
        /// <param name="key">The key to locate.</param>
        /// <returns>The zero-based position of the pair.</returns>
        /// <exception cref="KeyNotFoundException">Thrown when the key is not present.</exception>
        public int GetIndexByKey(TKey key)
        {
            return _keyIndexDictionary[key];
        }

        /// <summary>
        /// Gets the value stored under the given key.
        /// </summary>
        /// <param name="key">The key to locate.</param>
        /// <returns>The value stored under the key.</returns>
        /// <exception cref="KeyNotFoundException">Thrown when the key is not present.</exception>
        public TValue GetValueByKey(TKey key)
        {
            return _valueList[_keyIndexDictionary[key]];
        }

        /// <summary>
        /// Gets the position and value stored under the given key.
        /// </summary>
        /// <param name="key">The key to locate.</param>
        /// <returns>A pair of the zero-based position and the value stored under the key.</returns>
        /// <exception cref="KeyNotFoundException">Thrown when the key is not present.</exception>
        public KeyValuePair<int, TValue> GetIndexValueByKey(TKey key)
        {
            var index = _keyIndexDictionary[key];

            return new KeyValuePair<int, TValue>(
                index,
                _valueList[index]
            );
        }


        /// <summary>
        /// Attempts to find the position of the pair with the given key.
        /// </summary>
        /// <param name="key">The key to locate.</param>
        /// <param name="index">When successful, the zero-based position of the pair; otherwise 0.</param>
        /// <returns>True when the key is present; otherwise false.</returns>
        public bool TryGetIndex(TKey key, out int index)
        {
            return _keyIndexDictionary.TryGetValue(key, out index);
        }

        /// <summary>
        /// Attempts to get the value stored under the given key.
        /// </summary>
        /// <param name="key">The key to locate.</param>
        /// <param name="value">When successful, the stored value; otherwise the default for <typeparamref name="TValue"/>.</param>
        /// <returns>True when the key is present; otherwise false.</returns>
        public bool TryGetValue(TKey key, out TValue value)
        {
            if (_keyIndexDictionary.TryGetValue(key, out var index))
            {
                value = _valueList[index];
                return true;
            }

            value = default!;
            return false;
        }
        
        /// <summary>
        /// Attempts to get both the position and the value stored under the given key.
        /// </summary>
        /// <param name="key">The key to locate.</param>
        /// <param name="index">When successful, the zero-based position of the pair; otherwise 0.</param>
        /// <param name="value">When successful, the stored value; otherwise the default for <typeparamref name="TValue"/>.</param>
        /// <returns>True when the key is present; otherwise false.</returns>
        public bool TryGetIndexValue(TKey key, out int index, out TValue value)
        {
            if (_keyIndexDictionary.TryGetValue(key, out index))
            {
                value = _valueList[index];
                return true;
            }

            value = default!;
            return false;
        }


        /// <summary>
        /// Appends a key-value pair at the end of the list.
        /// </summary>
        /// <param name="key">The unique key of the new pair.</param>
        /// <param name="value">The value to store under the key.</param>
        /// <returns>This list, for chaining.</returns>
        /// <exception cref="ArgumentException">Thrown when the key is already present.</exception>
        public KeyValueList<TKey, TValue> Append(TKey key, TValue value)
        {
            var index = Count;

            _keyIndexDictionary.Add(key, index);
            _keyList.Add(key);
            _valueList.Add(value);

            return this;
        }
        
        /// <summary>
        /// Appends a sequence of key-value pairs at the end of the list.
        /// </summary>
        /// <param name="keyValuePairs">The pairs to append. All keys, including existing ones, must be unique.</param>
        /// <returns>This list, for chaining.</returns>
        /// <exception cref="ArgumentException">Thrown when a key is already present.</exception>
        public KeyValueList<TKey, TValue> Append(IEnumerable<KeyValuePair<TKey, TValue>> keyValuePairs)
        {
            var index = Count;

            foreach (var (key, value) in keyValuePairs)
            {
                _keyIndexDictionary.Add(key, index);
                _keyList.Add(key);
                _valueList.Add(value);
                
                index++;
            }

            return this;
        }


        /// <summary>
        /// Enumerates the values in the list, in insertion order.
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
