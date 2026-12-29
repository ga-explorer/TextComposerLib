using System.Runtime.CompilerServices;

namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// This structure represents an immutable hexad of items of the same type
/// </summary>
/// <typeparam name="T"></typeparam>
public sealed record Hexad<T> : IHexad<T>
{
    /// <summary>
    /// The first item of the hexad.
    /// </summary>
    public T Item1 { get; }

    /// <summary>
    /// The second item of the hexad.
    /// </summary>
    public T Item2 { get; }

    /// <summary>
    /// The third item of the hexad.
    /// </summary>
    public T Item3 { get; }

    /// <summary>
    /// The fourth item of the hexad.
    /// </summary>
    public T Item4 { get; }

    /// <summary>
    /// The fifth item of the hexad.
    /// </summary>
    public T Item5 { get; }

    /// <summary>
    /// The sixth item of the hexad.
    /// </summary>
    public T Item6 { get; }


    /// <summary>
    /// This structure represents an immutable hexad of items of the same type
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Hexad(T item1, T item2, T item3, T item4, T item5, T item6)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
        Item6 = item6;
    }


    /// <summary>
    /// Deconstructs this hexad into its six items.
    /// </summary>
    /// <param name="item1">Receives the first item.</param>
    /// <param name="item2">Receives the second item.</param>
    /// <param name="item3">Receives the third item.</param>
    /// <param name="item4">Receives the fourth item.</param>
    /// <param name="item5">Receives the fifth item.</param>
    /// <param name="item6">Receives the sixth item.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Deconstruct(out T item1, out T item2, out T item3, out T item4, out T item5, out T item6)
    {
        item1 = Item1;
        item2 = Item2;
        item3 = Item3;
        item4 = Item4;
        item5 = Item5;
        item6 = Item6;
    }
}