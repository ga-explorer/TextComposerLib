using System.Runtime.CompilerServices;

namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// An immutable record pairing a 32-bit integer index with a value of type T,
/// with value equality.
/// </summary>
/// <typeparam name="T">The value type.</typeparam>
public sealed record Int32IndexedValue<T> :
    IInt32IndexedValue<T>
{
    /// <summary>
    /// The index of the value.
    /// </summary>
    public int Index { get; }

    /// <summary>
    /// The value stored at the index.
    /// </summary>
    public T Value { get; }


    /// <summary>
    /// Initializes an indexed value from its index and value.
    /// </summary>
    /// <param name="index">The index.</param>
    /// <param name="value">The value stored at the index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Int32IndexedValue(int index, T value)
    {
        Index = index;
        Value = value;
    }

    /// <summary>
    /// Initializes an indexed value from the index and value of another indexed value.
    /// </summary>
    /// <param name="indexedValue">The source indexed value.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Int32IndexedValue(IInt32IndexedValue<T> indexedValue)
    {
        Index = indexedValue.Index;
        Value = indexedValue.Value;
    }


    /// <summary>
    /// Deconstructs this indexed value into its index and value.
    /// </summary>
    /// <param name="index">Receives the index.</param>
    /// <param name="value">Receives the value stored at the index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Deconstruct(out int index, out T value)
    {
        index = Index;
        value = Value;
    }
}