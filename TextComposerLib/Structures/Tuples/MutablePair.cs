using System.Text;

namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// This class represents a mutable pair of items of the same type
/// </summary>
/// <typeparam name="T"></typeparam>
public sealed class MutablePair<T> : 
    IPair<T>
{
    /// <summary>
    /// The first item of the pair.
    /// </summary>
    public T Item1 { get; set; } = default!;

    /// <summary>
    /// The second item of the pair.
    /// </summary>
    public T Item2 { get; set; } = default!;


    /// <summary>
    /// Initializes an empty mutable pair with both items set to their default value.
    /// </summary>
    public MutablePair()
    {
    }

    /// <summary>
    /// Initializes a mutable pair where both items are set to <paramref name="firstItem"/>.
    /// </summary>
    /// <param name="firstItem">The value assigned to both items.</param>
    public MutablePair(T firstItem)
    {
        Item1 = firstItem;
        Item2 = firstItem;
    }

    /// <summary>
    /// Initializes a mutable pair from its two items.
    /// </summary>
    /// <param name="firstItem">The first item.</param>
    /// <param name="secondItem">The second item.</param>
    public MutablePair(T firstItem, T secondItem)
    {
        Item1 = firstItem;
        Item2 = secondItem;
    }

    /// <summary>
    /// Initializes a mutable pair from the items of the given pair.
    /// </summary>
    /// <param name="pair">The source pair.</param>
    public MutablePair(IPair<T> pair)
    {
        Item1 = pair.Item1;
        Item2 = pair.Item2;
    }

    /// <summary>
    /// Initializes a mutable pair from the items of the given tuple.
    /// </summary>
    /// <param name="tuple">The source tuple.</param>
    public MutablePair(Tuple<T, T> tuple)
    {
        (Item1, Item2) = tuple;
    }


    /// <summary>
    /// Returns a shallow copy of this pair.
    /// </summary>
    /// <returns>A new mutable pair with the same items.</returns>
    public MutablePair<T> GetCopy()
    {
        return new MutablePair<T>(Item1, Item2);
    }

    /// <summary>
    /// Updates this pair to contain (this.Item2, nextItem)
    /// </summary>
    /// <param name="nextItem"></param>
    /// <returns></returns>
    public MutablePair<T> NextPair(T nextItem)
    {
        Item1 = Item2;
        Item2 = nextItem;

        return this;
    }

    /// <summary>
    /// Updates this pair to contain (previousItem, this.Item1)
    /// </summary>
    /// <param name="previousItem"></param>
    /// <returns></returns>
    public MutablePair<T> PreviousPair(T previousItem)
    {
        Item2 = Item1;
        Item1 = previousItem;

        return this;
    }

    /// <summary>
    /// Updates this pair to contain (this.Item2, this.Item1)
    /// </summary>
    /// <returns></returns>
    public MutablePair<T> SwapItems()
    {
        var a = Item2;
        Item2 = Item1;
        Item1 = a;

        return this;
    }

    /// <summary>
    /// Returns a multi-line text representation of the pair.
    /// </summary>
    /// <returns>The items of the pair formatted as "(\nItem1, Item2\n)".</returns>
    public override string ToString()
    {
        return new StringBuilder()
            .AppendLine("(")
            .Append(Item1)
            .Append(", ")
            .Append(Item2)
            .AppendLine(")")
            .ToString();
    }
}