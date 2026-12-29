using System.Runtime.CompilerServices;

namespace TextComposerLib.Structures.Extensions;

/// <summary>
/// Extension methods for stacks.
/// </summary>
public static class StackExtensions
{
    /// <summary>
    /// Pushes every item of the sequence onto the stack.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="stack">The stack to push onto.</param>
    /// <param name="itemsList">The items to push.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Push<T>(this Stack<T> stack, IEnumerable<T> itemsList)
    {
        foreach (var item in itemsList)
            stack.Push(item);
    }
}