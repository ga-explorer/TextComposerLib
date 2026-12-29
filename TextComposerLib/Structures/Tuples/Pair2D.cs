namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// An immutable record of four items of the same type arranged as a 2x2 grid.
/// The first digit of each item name is the row and the second is the column.
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
public sealed record Pair2D<T> : 
    IPair2D<T>
{
    /// <summary>
    /// The item at row 1, column 1 of the 2x2 grid.
    /// </summary>
    public T Item11 { get; }

    /// <summary>
    /// The item at row 1, column 2 of the 2x2 grid.
    /// </summary>
    public T Item12 { get; }

    /// <summary>
    /// The item at row 2, column 1 of the 2x2 grid.
    /// </summary>
    public T Item21 { get; }

    /// <summary>
    /// The item at row 2, column 2 of the 2x2 grid.
    /// </summary>
    public T Item22 { get; }


    /// <summary>
    /// Initializes a new 2x2 pair from its four items.
    /// </summary>
    /// <param name="item11">The item at row 1, column 1.</param>
    /// <param name="item12">The item at row 1, column 2.</param>
    /// <param name="item21">The item at row 2, column 1.</param>
    /// <param name="item22">The item at row 2, column 2.</param>
    public Pair2D(T item11, T item12, T item21, T item22)
    {
        Item11 = item11;
        Item12 = item12;
        Item21 = item21;
        Item22 = item22;
    }


    /// <summary>
    /// Deconstructs this 2x2 pair into its four items.
    /// </summary>
    /// <param name="item11">Receives the item at row 1, column 1.</param>
    /// <param name="item12">Receives the item at row 1, column 2.</param>
    /// <param name="item21">Receives the item at row 2, column 1.</param>
    /// <param name="item22">Receives the item at row 2, column 2.</param>
    public void Deconstruct(out T item11, out T item12, out T item21, out T item22)
    {
        item11 = Item11;
        item12 = Item12;
        item21 = Item21;
        item22 = Item22;
    }
}