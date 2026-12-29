using System.Runtime.CompilerServices;

namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// An immutable record pairing a 64-bit unsigned integer index with a double-precision value,
/// with value equality.
/// </summary>
public sealed record UInt64IndexedFloat64 :
    IUInt64IndexedValue<double>
{
    /// <summary>
    /// The index of the value.
    /// </summary>
    public ulong Index { get; }

    /// <summary>
    /// The value stored at the index.
    /// </summary>
    public double Value { get; }


    /// <summary>
    /// Initializes an indexed value from its index and value.
    /// </summary>
    /// <param name="index">The index.</param>
    /// <param name="value">The value stored at the index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public UInt64IndexedFloat64(ulong index, double value)
    {
        Index = index;
        Value = value;
    }

    /// <summary>
    /// Initializes an indexed value from the index and value of another indexed value.
    /// </summary>
    /// <param name="indexedValue">The source indexed value.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public UInt64IndexedFloat64(IUInt64IndexedValue<double> indexedValue)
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
    public void Deconstruct(out ulong index, out double value)
    {
        index = Index;
        value = Value;
    }
}