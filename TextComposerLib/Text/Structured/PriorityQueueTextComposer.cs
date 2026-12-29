namespace TextComposerLib.Text.Structured;

/// <summary>
/// A structured text composer based on a priority queue of <see cref="StructuredTextItem"/>
/// objects. The final text contains the items in priority order (smallest priority first,
/// or largest first when <see cref="ReverseItems"/> is set) without consuming the queue.
/// Each item is rendered as prefix + text + suffix, items are separated by
/// <see cref="Separator"/>, and the whole result is wrapped in the final prefix/suffix.
/// </summary>
/// <typeparam name="TPriority">The type used to order the items</typeparam>
public sealed class PriorityQueueTextComposer<TPriority> : Structures.Queues.PriorityQueue<TPriority, StructuredTextItem>,
    IStructuredTextComposer, ITextComposer
{
    /// <summary>The text inserted between each two consecutive items</summary>
    public string Separator { get; set; }

    /// <summary>The prefix added to each item enqueued through the Enqueue methods</summary>
    public string ActiveItemPrefix { get; set; }

    /// <summary>The suffix added to each item enqueued through the Enqueue methods</summary>
    public string ActiveItemSuffix { get; set; }

    /// <summary>The text inserted once before all items in the final text</summary>
    public string FinalPrefix { get; set; }

    /// <summary>The text inserted once after all items in the final text</summary>
    public string FinalSuffix { get; set; }

    /// <summary>If true the items are combined from the largest priority to the smallest</summary>
    public bool ReverseItems { get; set; }


    /// <summary>
    /// Create an empty priority queue text composer with an empty separator and affixes
    /// </summary>
    public PriorityQueueTextComposer()
    {
        Separator = string.Empty;
        ActiveItemPrefix = string.Empty;
        ActiveItemSuffix = string.Empty;
        FinalPrefix = string.Empty;
        FinalSuffix = string.Empty;
    }

    /// <summary>
    /// Create an empty priority queue text composer with the given separator
    /// </summary>
    /// <param name="separator">The text inserted between each two consecutive items</param>
    public PriorityQueueTextComposer(string separator)
    {
        Separator = separator ?? string.Empty;
        ActiveItemPrefix = string.Empty;
        ActiveItemSuffix = string.Empty;
        FinalPrefix = string.Empty;
        FinalSuffix = string.Empty;
    }


    /// <summary>
    /// Enqueue a single empty item with the given priority
    /// </summary>
    /// <param name="priority">The priority of the item</param>
    /// <returns>This composer</returns>
    public PriorityQueueTextComposer<TPriority> Enqueue(TPriority priority)
    {
        base.Enqueue(priority, this.ToTextItem(string.Empty));

        return this;
    }

    /// <summary>
    /// Enqueue a single item wrapped with the active item prefix/suffix
    /// </summary>
    /// <param name="priority">The priority of the item</param>
    /// <param name="item">The item text</param>
    /// <returns>This composer</returns>
    public PriorityQueueTextComposer<TPriority> Enqueue(TPriority priority, string item)
    {
        base.Enqueue(priority, this.ToTextItem(item));

        return this;
    }

    /// <summary>
    /// Enqueue a single item, converted with ToString(), wrapped with the active item prefix/suffix
    /// </summary>
    /// <typeparam name="T">The item type</typeparam>
    /// <param name="priority">The priority of the item</param>
    /// <param name="item">The item</param>
    /// <returns>This composer</returns>
    public PriorityQueueTextComposer<TPriority> Enqueue<T>(TPriority priority, T item)
    {
        base.Enqueue(priority, this.ToTextItem(item));

        return this;
    }


    /// <summary>
    /// Generate the final text from all items in priority order (smallest priority first
    /// unless <see cref="ReverseItems"/> is set), separated by the separator and surrounded
    /// by the final prefix/suffix. The queue is not modified.
    /// </summary>
    /// <returns>The final text</returns>
    public string Generate()
    {
        var items = DequeueAllItems();

        return items.Concatenate(Separator, FinalPrefix, FinalSuffix);
    }

    /// <summary>
    /// Generate the final text by converting each item, in priority order, with the given
    /// function. The queue is not modified.
    /// </summary>
    /// <param name="itemFunc">A function that converts each item into its final text</param>
    /// <returns>The final text</returns>
    public string Generate(Func<StructuredTextItem, string> itemFunc)
    {
        var items = DequeueAllItems();

        return items.Select(itemFunc).Concatenate(Separator, FinalPrefix, FinalSuffix);
    }


    /// <summary>
    /// Dequeue all items of this composer in priority order (smallest priority first)
    /// into a list without modifying the contents of this composer
    /// </summary>
    /// <returns>A list of all items in priority order</returns>
    private List<StructuredTextItem> DequeueAllItems()
    {
        //Enumerating the composer directly yields the raw heap order, not the
        //priority order; drain a copy of the queue instead to keep this composer intact
        var itemsList = new List<StructuredTextItem>(Count);

        var queueCopy = new Structures.Queues.PriorityQueue<TPriority, StructuredTextItem>(this);

        while (queueCopy.IsEmpty == false)
            itemsList.Add(queueCopy.DequeueValue());

        if (ReverseItems)
            itemsList.Reverse();

        return itemsList;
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
    /// Remove all items from this composer (same as clearing the underlying priority
    /// queue), keeping the separator and affix configuration
    /// </summary>
    void ITextComposer.ClearText()
    {
        Clear();
    }
}