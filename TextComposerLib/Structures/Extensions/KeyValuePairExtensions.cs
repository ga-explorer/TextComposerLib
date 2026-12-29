using System.Runtime.CompilerServices;

namespace TextComposerLib.Structures.Extensions
{
    /// <summary>
    /// Extension methods for key-value pairs and their conversions.
    /// </summary>
    public static class KeyValuePairExtensions
    {
        /// <summary>
        /// Converts the key-value pair to a 2-tuple.
        /// </summary>
        /// <typeparam name="TKey">The key type.</typeparam>
        /// <typeparam name="TValue">The value type.</typeparam>
        /// <param name="keyValuePair">The pair to convert.</param>
        /// <returns>The equivalent (key, value) tuple.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Tuple<TKey, TValue> ToTuple<TKey, TValue>(this KeyValuePair<TKey, TValue> keyValuePair)
        {
            return new Tuple<TKey, TValue>(
                keyValuePair.Key,
                keyValuePair.Value
            );
        }

        /// <summary>
        /// Converts each key-value pair of the sequence to a 2-tuple.
        /// </summary>
        /// <typeparam name="TKey">The key type.</typeparam>
        /// <typeparam name="TValue">The value type.</typeparam>
        /// <param name="keyValuePairList">The pairs to convert.</param>
        /// <returns>The equivalent (key, value) tuples.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<Tuple<TKey, TValue>> ToTuples<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> keyValuePairList)
        {
            return keyValuePairList.Select(keyValuePair => 
                new Tuple<TKey, TValue>(
                    keyValuePair.Key,
                    keyValuePair.Value
                )
            );
        }
        
        /// <summary>
        /// Builds a dictionary from a sequence of key-value pairs.
        /// </summary>
        /// <typeparam name="TKey">The key type.</typeparam>
        /// <typeparam name="TValue">The value type.</typeparam>
        /// <param name="keyValuePairList">The source pairs.</param>
        /// <returns>The newly created dictionary.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Dictionary<TKey, TValue> ToDictionary<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> keyValuePairList) where TKey : notnull
        {
            return keyValuePairList.ToDictionary(
                keyValuePair => keyValuePair.Key,
                keyValuePair => keyValuePair.Value
            );
        }


        /// <summary>
        /// Converts the 2-tuple to a key-value pair.
        /// </summary>
        /// <typeparam name="TKey">The key type.</typeparam>
        /// <typeparam name="TValue">The value type.</typeparam>
        /// <param name="tuple">The (key, value) tuple to convert.</param>
        /// <returns>The equivalent key-value pair.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static KeyValuePair<TKey, TValue> ToKeyValuePair<TKey, TValue>(this Tuple<TKey, TValue> tuple)
        {
            return new KeyValuePair<TKey, TValue>(
                tuple.Item1,
                tuple.Item2
            );
        }
        
        /// <summary>
        /// Converts each 2-tuple of the sequence to a key-value pair.
        /// </summary>
        /// <typeparam name="TKey">The key type.</typeparam>
        /// <typeparam name="TValue">The value type.</typeparam>
        /// <param name="tupleList">The (key, value) tuples to convert.</param>
        /// <returns>The equivalent key-value pairs.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<KeyValuePair<TKey, TValue>> ToKeyValuePairs<TKey, TValue>(this IEnumerable<Tuple<TKey, TValue>> tupleList)
        {
            return tupleList.Select(keyValuePair => 
                new KeyValuePair<TKey, TValue>(
                    keyValuePair.Item1,
                    keyValuePair.Item2
                )
            );
        }
        
        /// <summary>
        /// Builds a dictionary from a sequence of (key, value) tuples.
        /// </summary>
        /// <typeparam name="TKey">The key type.</typeparam>
        /// <typeparam name="TValue">The value type.</typeparam>
        /// <param name="keyValuePairList">The source (key, value) tuples.</param>
        /// <returns>The newly created dictionary.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Dictionary<TKey, TValue> ToDictionary<TKey, TValue>(this IEnumerable<Tuple<TKey, TValue>> keyValuePairList) where TKey : notnull
        {
            return keyValuePairList.ToDictionary(
                keyValuePair => keyValuePair.Item1,
                keyValuePair => keyValuePair.Item2
            );
        }


    }
}
