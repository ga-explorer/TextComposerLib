namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// Read-only covariant interface for four items of the same type arranged as a 2x2 grid.
/// The first digit of each item name is the row and the second is the column.
/// </summary>
/// <typeparam name="TValue">The item type.</typeparam>
public interface IPair2D<out TValue>
{
    /// <summary>
    /// The item at row 1, column 1 of the 2x2 grid.
    /// </summary>
    TValue Item11 { get; }

    /// <summary>
    /// The item at row 1, column 2 of the 2x2 grid.
    /// </summary>
    TValue Item12 { get; }

    /// <summary>
    /// The item at row 2, column 1 of the 2x2 grid.
    /// </summary>
    TValue Item21 { get; }

    /// <summary>
    /// The item at row 2, column 2 of the 2x2 grid.
    /// </summary>
    TValue Item22 { get; }
}