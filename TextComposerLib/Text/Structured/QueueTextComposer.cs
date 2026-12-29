namespace TextComposerLib.Text.Structured;

/// <summary>
/// A structured text composer based on a queue of <see cref="StructuredTextItem"/> objects.
/// Items are generated in FIFO order; use <see cref="ReverseItems"/> to reverse that order.
/// Each item is rendered as prefix + text + suffix, items are separated by
/// <see cref="Separator"/>, and the whole result is wrapped in the final prefix/suffix.
/// </summary>
public sealed class QueueTextComposer : Queue<StructuredTextItem>, IStructuredTextComposer, ITextComposer
{
    /// <summary>The text inserted between each two consecutive items</summary>
    public string Separator { get; set; }

    /// <summary>The prefix added to each item enqueued through the Enqueue/EnqueueRange methods</summary>
    public string ActiveItemPrefix { get; set; }

    /// <summary>The suffix added to each item enqueued through the Enqueue/EnqueueRange methods</summary>
    public string ActiveItemSuffix { get; set; }

    /// <summary>The text inserted once before all items in the final text</summary>
    public string FinalPrefix { get; set; }

    /// <summary>The text inserted once after all items in the final text</summary>
    public string FinalSuffix { get; set; }

    /// <summary>If true the items are combined in reverse queue order</summary>
    public bool ReverseItems { get; set; }


    /// <summary>
    /// Create an empty queue text composer with an empty separator and affixes
    /// </summary>
    public QueueTextComposer()
    {
        Separator = string.Empty;
        ActiveItemPrefix = string.Empty;
        ActiveItemSuffix = string.Empty;
        FinalPrefix = string.Empty;
        FinalSuffix = string.Empty;
    }

    /// <summary>
    /// Create an empty queue text composer with the given separator
    /// </summary>
    /// <param name="separator">The text inserted between each two consecutive items</param>
    public QueueTextComposer(string separator)
    {
        Separator = separator ?? string.Empty;
        ActiveItemPrefix = string.Empty;
        ActiveItemSuffix = string.Empty;
        FinalPrefix = string.Empty;
        FinalSuffix = string.Empty;
    }


    /// <summary>
    /// Enqueue a single empty item
    /// </summary>
    /// <returns>This composer</returns>
    public QueueTextComposer Enqueue()
    {
        base.Enqueue(this.ToTextItem(string.Empty));

        return this;
    }

    /// <summary>
    /// Enqueue a single item wrapped with the active item prefix/suffix
    /// </summary>
    /// <param name="item">The item text</param>
    /// <returns>This composer</returns>
    public QueueTextComposer Enqueue(string item)
    {
        base.Enqueue(this.ToTextItem(item));

        return this;
    }

    /// <summary>
    /// Enqueue a single item, converted with ToString(), wrapped with the active item prefix/suffix
    /// </summary>
    /// <typeparam name="T">The item type</typeparam>
    /// <param name="item">The item</param>
    /// <returns>This composer</returns>
    public QueueTextComposer Enqueue<T>(T item)
    {
        base.Enqueue(this.ToTextItem(item));

        return this;
    }

    /// <summary>
    /// Enqueue all the given items wrapped with the active item prefix/suffix
    /// </summary>
    /// <param name="items">The items texts</param>
    /// <returns>This composer</returns>
    public QueueTextComposer EnqueueRange(IEnumerable<string> items)
    {
        foreach (var item in items)
            base.Enqueue(this.ToTextItem(item));

        return this;
    }

    /// <summary>
    /// Enqueue all the given items, converted with ToString(), wrapped with the active item prefix/suffix
    /// </summary>
    /// <typeparam name="T">The items type</typeparam>
    /// <param name="items">The items</param>
    /// <returns>This composer</returns>
    public QueueTextComposer EnqueueRange<T>(IEnumerable<T> items)
    {
        foreach (var item in items)
            base.Enqueue(this.ToTextItem(item));

        return this;
    }

    /// <summary>
    /// Enqueue all the given items wrapped with the active item prefix/suffix
    /// </summary>
    /// <param name="items">The items texts</param>
    /// <returns>This composer</returns>
    public QueueTextComposer EnqueueRange(params string[] items)
    {
        foreach (var item in items)
            base.Enqueue(this.ToTextItem(item));

        return this;
    }

    /// <summary>
    /// Enqueue all the given items, converted with ToString(), wrapped with the active item prefix/suffix
    /// </summary>
    /// <typeparam name="T">The items type</typeparam>
    /// <param name="items">The items</param>
    /// <returns>This composer</returns>
    public QueueTextComposer EnqueueRange<T>(params T[] items)
    {
        foreach (var item in items)
            base.Enqueue(this.ToTextItem(item));

        return this;
    }

    /// <summary>
    /// Dequeue up to n items from the head of the queue
    /// </summary>
    /// <param name="n">The maximum number of items to dequeue</param>
    /// <returns>This composer</returns>
    public QueueTextComposer Dequeue(int n)
    {
        while (n > 0 && Count > 0)
        {
            base.Dequeue();
            n--;
        }

        return this;
    }


    /// <summary>
    /// Generate the final text from all items in queue order (unless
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
    /// Remove all items from this composer (same as <see cref="Queue{T}.Clear"/>),
    /// keeping the separator and affix configuration
    /// </summary>
    void ITextComposer.ClearText()
    {
        Clear();
    }
}