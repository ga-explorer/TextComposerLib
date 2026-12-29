namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// This structure represents an immutable quint of items of the same type
/// </summary>
/// <typeparam name="T"></typeparam>
public sealed record Quint<T> : 
    IQuint<T>
{
    /// <summary>
    /// The first item of the quint.
    /// </summary>
    public T Item1 { get; }

    /// <summary>
    /// The second item of the quint.
    /// </summary>
    public T Item2 { get; }

    /// <summary>
    /// The third item of the quint.
    /// </summary>
    public T Item3 { get; }

    /// <summary>
    /// The fourth item of the quint.
    /// </summary>
    public T Item4 { get; }

    /// <summary>
    /// The fifth item of the quint.
    /// </summary>
    public T Item5 { get; }


    /// <summary>
    /// This structure represents an immutable quint of items of the same type
    /// </summary>
    public Quint(T item1, T item2, T item3, T item4, T item5)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
    }


    /// <summary>
    /// Deconstructs this quint into its five items.
    /// </summary>
    /// <param name="item1">Receives the first item.</param>
    /// <param name="item2">Receives the second item.</param>
    /// <param name="item3">Receives the third item.</param>
    /// <param name="item4">Receives the fourth item.</param>
    /// <param name="item5">Receives the fifth item.</param>
    public void Deconstruct(out T item1, out T item2, out T item3, out T item4, out T item5)
    {
        item1 = Item1;
        item2 = Item2;
        item3 = Item3;
        item4 = Item4;
        item5 = Item5;
    }
}