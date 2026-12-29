namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// This structure represents an immutable triplet of items of the same type
/// </summary>
/// <typeparam name="T"></typeparam>
public sealed record Triplet<T> : 
    ITriplet<T>
{
    /// <summary>
    /// The first item of the triplet.
    /// </summary>
    public T Item1 { get; }

    /// <summary>
    /// The second item of the triplet.
    /// </summary>
    public T Item2 { get; }

    /// <summary>
    /// The third item of the triplet.
    /// </summary>
    public T Item3 { get; }


    /// <summary>
    /// This structure represents an immutable triplet of items of the same type
    /// </summary>
    public Triplet(T item1, T item2, T item3)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
    }


    /// <summary>
    /// Deconstructs this triplet into its three items.
    /// </summary>
    /// <param name="item1">Receives the first item.</param>
    /// <param name="item2">Receives the second item.</param>
    /// <param name="item3">Receives the third item.</param>
    public void Deconstruct(out T item1, out T item2, out T item3)
    {
        item1 = Item1;
        item2 = Item2;
        item3 = Item3;
    }
}