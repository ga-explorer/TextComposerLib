using System.Runtime.CompilerServices;

namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// This structure represents an immutable pair of items of the same type
/// </summary>
/// <typeparam name="T"></typeparam>
public sealed record Pair<T> : 
    IPair<T>
{
    /// <summary>
    /// Implicitly converts a value tuple into an equivalent pair.
    /// </summary>
    /// <param name="tuple">The source value tuple.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Pair<T>((T, T) tuple)
    {
        return new Pair<T>(tuple.Item1, tuple.Item2);
    }


    /// <summary>
    /// The first item of the pair.
    /// </summary>
    public T Item1 { get; }

    /// <summary>
    /// The second item of the pair.
    /// </summary>
    public T Item2 { get; }


    /// <summary>
    /// This structure represents an immutable pair of items of the same type
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Pair(T item1, T item2)
    {
        Item1 = item1;
        Item2 = item2;
    }
    
    /// <summary>
    /// Initializes a new pair from the items of the given pair.
    /// </summary>
    /// <param name="pair">The source pair.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Pair(IPair<T> pair)
    {
        Item1 = pair.Item1;
        Item2 = pair.Item2;
    }


    /// <summary>
    /// Deconstructs this pair into its two items.
    /// </summary>
    /// <param name="item1">Receives the first item.</param>
    /// <param name="item2">Receives the second item.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Deconstruct(out T item1, out T item2)
    {
        item1 = Item1;
        item2 = Item2;
    }
}