namespace TextComposerLib.Text.Structured;

/// <summary>
/// A structured text composer based on a stack of <see cref="StructuredTextItem"/> objects.
/// Items are generated top-of-stack first (LIFO order); use <see cref="ReverseItems"/> to
/// generate them bottom-first. Each item is rendered as prefix + text + suffix, items are
/// separated by <see cref="Separator"/>, and the whole result is wrapped in the final
/// prefix/suffix.
/// </summary>
public sealed class StackTextComposer : Stack<StructuredTextItem>, IStructuredTextComposer, ITextComposer
{
    /// <summary>The text inserted between each two consecutive items</summary>
    public string Separator { get; set; }

    /// <summary>The prefix added to each item pushed through the Push/PushRange methods</summary>
    public string ActiveItemPrefix { get; set; }

    /// <summary>The suffix added to each item pushed through the Push/PushRange methods</summary>
    public string ActiveItemSuffix { get; set; }

    /// <summary>The text inserted once before all items in the final text</summary>
    public string FinalPrefix { get; set; }

    /// <summary>The text inserted once after all items in the final text</summary>
    public string FinalSuffix { get; set; }

    /// <summary>If true the items are combined in reverse stack order (bottom first)</summary>
    public bool ReverseItems { get; set; }


    /// <summary>
    /// Create an empty stack text composer with an empty separator and affixes
    /// </summary>
    public StackTextComposer()
    {
        Separator = string.Empty;
        ActiveItemPrefix = string.Empty;
        ActiveItemSuffix = string.Empty;
        FinalPrefix = string.Empty;
        FinalSuffix = string.Empty;
    }

    /// <summary>
    /// Create an empty stack text composer with the given separator
    /// </summary>
    /// <param name="separator">The text inserted between each two consecutive items</param>
    public StackTextComposer(string separator)
    {
        Separator = separator ?? string.Empty;
        ActiveItemPrefix = string.Empty;
        ActiveItemSuffix = string.Empty;
        FinalPrefix = string.Empty;
        FinalSuffix = string.Empty;
    }


    /// <summary>
    /// Push a single empty item onto the stack
    /// </summary>
    /// <returns>This composer</returns>
    public StackTextComposer Push()
    {
        base.Push(this.ToTextItem(string.Empty));

        return this;
    }

    /// <summary>
    /// Push a single item wrapped with the active item prefix/suffix
    /// </summary>
    /// <param name="item">The item text</param>
    /// <returns>This composer</returns>
    public StackTextComposer Push(string item)
    {
        base.Push(this.ToTextItem(item));

        return this;
    }

    /// <summary>
    /// Push a single item, converted with ToString(), wrapped with the active item prefix/suffix
    /// </summary>
    /// <typeparam name="T">The item type</typeparam>
    /// <param name="item">The item</param>
    /// <returns>This composer</returns>
    public StackTextComposer Push<T>(T item)
    {
        base.Push(this.ToTextItem(item));

        return this;
    }

    /// <summary>
    /// Push all the given items wrapped with the active item prefix/suffix
    /// </summary>
    /// <param name="items">The items texts</param>
    /// <returns>This composer</returns>
    public StackTextComposer PushRange(IEnumerable<string> items)
    {
        foreach (var item in items)
            base.Push(this.ToTextItem(item));

        return this;
    }

    /// <summary>
    /// Push all the given items, converted with ToString(), wrapped with the active item prefix/suffix
    /// </summary>
    /// <typeparam name="T">The items type</typeparam>
    /// <param name="items">The items</param>
    /// <returns>This composer</returns>
    public StackTextComposer PushRange<T>(IEnumerable<T> items)
    {
        foreach (var item in items)
            base.Push(this.ToTextItem(item));

        return this;
    }

    /// <summary>
    /// Push all the given items, converted with ToString(), wrapped with the active item prefix/suffix
    /// </summary>
    /// <typeparam name="T">The items type</typeparam>
    /// <param name="items">The items</param>
    /// <returns>This composer</returns>
    public StackTextComposer PushRange<T>(params T[] items)
    {
        foreach (var item in items)
            base.Push(this.ToTextItem(item));

        return this;
    }

    /// <summary>
    /// Push all the given items wrapped with the active item prefix/suffix
    /// </summary>
    /// <param name="items">The items texts</param>
    /// <returns>This composer</returns>
    public StackTextComposer PushRange(params string[] items)
    {
        foreach (var item in items)
            base.Push(this.ToTextItem(item));

        return this;
    }

    /// <summary>
    /// Pop up to n items from the top of the stack
    /// </summary>
    /// <param name="n">The maximum number of items to pop</param>
    /// <returns>This composer</returns>
    public StackTextComposer Pop(int n)
    {
        while (n > 0 && Count > 0)
        {
            Pop();
            n--;
        }

        return this;
    }


    /// <summary>
    /// Generate the final text from all items in stack order (top first unless
    /// <see cref="ReverseItems"/> is set), separated by the separator and
    /// surrounded by the final prefix/suffix
    /// </summary>
    /// <returns>The final text</returns>
    public string Generate()
    {
        var items = ReverseItems ? this.Reverse() : this;

        return items.Concatenate(Separator, FinalPrefix, FinalSuffix);
    }

    /// <summary>
    /// Generate the final text by converting each item with the given function
    /// </summary>
    /// <param name="itemFunc">A function that converts each item into its final text</param>
    /// <returns>The final text</returns>
    public string Generate(Func<StructuredTextItem, string> itemFunc)
    {
        var items = ReverseItems ? this.Reverse() : this;

        return items.Select(itemFunc).Concatenate(Separator, FinalPrefix, FinalSuffix);
    }

    /// <summary>
    /// Get the final text of this composer (same as <see cref="Generate()"/>)
    /// </summary>
    /// <returns>The final text</returns>
    public override string ToString()
    {
        return Generate();
    }

    /// <summary>
    /// Generate the final text of this composer (same as <see cref="Generate()"/>)
    /// without clearing its items
    /// </summary>
    /// <returns>The final text</returns>
    string ITextComposer.GenerateText()
    {
        return Generate();
    }

    /// <summary>
    /// Remove all items from this composer (same as <see cref="Stack{T}.Clear"/>),
    /// keeping the separator and affix configuration
    /// </summary>
    void ITextComposer.ClearText()
    {
        Clear();
    }
}