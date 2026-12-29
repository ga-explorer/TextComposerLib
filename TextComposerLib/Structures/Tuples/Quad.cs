namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// This structure represents an immutable quad of items of the same type
/// </summary>
/// <typeparam name="T"></typeparam>
public sealed record Quad<T> : 
    IQuad<T>
{
    /// <summary>
    /// The first item of the quad.
    /// </summary>
    public T Item1 { get; }

    /// <summary>
    /// The second item of the quad.
    /// </summary>
    public T Item2 { get; }

    /// <summary>
    /// The third item of the quad.
    /// </summary>
    public T Item3 { get; }

    /// <summary>
    /// The fourth item of the quad.
    /// </summary>
    public T Item4 { get; }


    /// <summary>
    /// This structure represents an immutable quad of items of the same type
    /// </summary>
    public Quad(T item1, T item2, T item3, T item4)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
    }


    /// <summary>
    /// Deconstructs this quad into its four items.
    /// </summary>
    /// <param name="item1">Receives the first item.</param>
    /// <param name="item2">Receives the second item.</param>
    /// <param name="item3">Receives the third item.</param>
    /// <param name="item4">Receives the fourth item.</param>
    public void Deconstruct(out T item1, out T item2, out T item3, out T item4)
    {
        item1 = Item1;
        item2 = Item2;
        item3 = Item3;
        item4 = Item4;
    }
}