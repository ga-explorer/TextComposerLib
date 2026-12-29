namespace TextComposerLib.Text.Structured;

/// <summary>
/// A structured text composer based on a list of <see cref="StructuredTextItem"/> objects.
/// The final text is FinalPrefix followed by the items (each rendered as prefix + text + suffix)
/// separated by <see cref="Separator"/>, followed by FinalSuffix. For example items a,b,c with
/// Separator ", " produce "a, b, c".
/// </summary>
public sealed class ListTextComposer : List<StructuredTextItem>, IStructuredTextComposer, ITextComposer
{
    /// <summary>The text inserted between each two consecutive items</summary>
    public string Separator { get; set; }

    /// <summary>The prefix added to each item added through the Add/AddRange methods</summary>
    public string ActiveItemPrefix { get; set; }

    /// <summary>The suffix added to each item added through the Add/AddRange methods</summary>
    public string ActiveItemSuffix { get; set; }

    /// <summary>The text inserted once before all items in the final text</summary>
    public string FinalPrefix { get; set; }

    /// <summary>The text inserted once after all items in the final text</summary>
    public string FinalSuffix { get; set; }

    /// <summary>If true the items are combined in reverse order in the final text</summary>
    public bool ReverseItems { get; set; }


    /// <summary>
    /// Create an empty list text composer with an empty separator and affixes
    /// </summary>
    public ListTextComposer()
    {
        Separator = string.Empty;
        ActiveItemPrefix = string.Empty;
        ActiveItemSuffix = string.Empty;
        FinalPrefix = string.Empty;
        FinalSuffix = string.Empty;
    }

    /// <summary>
    /// Create an empty list text composer with the given separator
    /// </summary>
    /// <param name="separator">The text inserted between each two consecutive items</param>
    public ListTextComposer(string separator)
    {
        Separator = separator ?? string.Empty;
        ActiveItemPrefix = string.Empty;
        ActiveItemSuffix = string.Empty;
        FinalPrefix = string.Empty;
        FinalSuffix = string.Empty;
    }


    /// <summary>
    /// Add a single empty item to the list
    /// </summary>
    /// <returns>This composer</returns>
    public ListTextComposer Add()
    {
        base.Add(this.ToTextItem(string.Empty));

        return this;
    }

    /// <summary>
    /// Add a single item wrapped with the active item prefix/suffix
    /// </summary>
    /// <param name="item">The item text</param>
    /// <returns>This composer</returns>
    public ListTextComposer Add(string item)
    {
        base.Add(this.ToTextItem(item));

        return this;
    }

    /// <summary>
    /// Add a single pre-built item as-is: the item keeps its own prefix/suffix
    /// and the active item prefix/suffix are not applied to it. This method hides the
    /// inherited <see cref="List{T}.Add"/> method but still adds the item to the list
    /// </summary>
    /// <param name="item">The pre-built text item</param>
    /// <returns>This composer</returns>
    public new ListTextComposer Add(StructuredTextItem item)
    {
        base.Add(item ?? new StructuredTextItem(string.Empty));

        return this;
    }

    /// <summary>
    /// Add a single non-empty item wrapped with the active item prefix/suffix
    /// </summary>
    /// <param name="item">The item text</param>
    /// <returns>This composer</returns>
    public ListTextComposer AddIfNotEmpty(string item)
    {
        if (!string.IsNullOrEmpty(item))
            base.Add(this.ToTextItem(item));

        return this;
    }

    /// <summary>
    /// Add a single item, converted with ToString(), wrapped with the active item prefix/suffix
    /// </summary>
    /// <typeparam name="T">The item type</typeparam>
    /// <param name="item">The item</param>
    /// <returns>This composer</returns>
    public ListTextComposer Add<T>(T item)
    {
        base.Add(this.ToTextItem(item));

        return this;
    }

    /// <summary>
    /// Add a single non-empty item, converted with ToString(), wrapped with the active item prefix/suffix
    /// </summary>
    /// <typeparam name="T">The item type</typeparam>
    /// <param name="item">The item</param>
    /// <returns>This composer</returns>
    public ListTextComposer AddIfNotEmpty<T>(T item)
    {
        var itemText = this.ToTextItem(item);

        if (!string.IsNullOrEmpty(itemText.Text))
            base.Add(itemText);

        return this;
    }

    /// <summary>
    /// Add all the given items wrapped with the active item prefix/suffix
    /// </summary>
    /// <param name="items">The items texts</param>
    /// <returns>This composer</returns>
    public ListTextComposer AddRange(IEnumerable<string> items)
    {
        base.AddRange(items.Select(this.ToTextItem));

        return this;
    }

    /// <summary>
    /// Add all the given non-empty items wrapped with the active item prefix/suffix
    /// </summary>
    /// <param name="items">The items texts</param>
    /// <returns>This composer</returns>
    public ListTextComposer AddRangeIfNotEmpty(IEnumerable<string> items)
    {
        base.AddRange(
            items
                .Where(t => !string.IsNullOrEmpty(t))
                .Select(this.ToTextItem)
        );

        return this;
    }

    /// <summary>
    /// Add all the given items, converted with ToString(), wrapped with the active item prefix/suffix
    /// </summary>
    /// <typeparam name="T">The items type</typeparam>
    /// <param name="items">The items</param>
    /// <returns>This composer</returns>
    public ListTextComposer AddRange<T>(IEnumerable<T> items)
    {
        base.AddRange(items.Select(this.ToTextItem));

        return this;
    }

    /// <summary>
    /// Add all the given non-empty items, converted with ToString(), wrapped with the active item prefix/suffix
    /// </summary>
    /// <typeparam name="T">The items type</typeparam>
    /// <param name="items">The items</param>
    /// <returns>This composer</returns>
    public ListTextComposer AddRangeIfNotEmpty<T>(IEnumerable<T> items)
    {
        base.AddRange(
            items
                .Select(this.ToTextItem)
                .Where(t => !string.IsNullOrEmpty(t.Text))
        );

        return this;
    }

    /// <summary>
    /// Add all the given items wrapped with the active item prefix/suffix
    /// </summary>
    /// <param name="items">The items texts</param>
    /// <returns>This composer</returns>
    public ListTextComposer AddRange(params string[] items)
    {
        base.AddRange(items.Select(this.ToTextItem));

        return this;
    }

    /// <summary>
    /// Add all the given non-empty items wrapped with the active item prefix/suffix
    /// </summary>
    /// <param name="items">The items texts</param>
    /// <returns>This composer</returns>
    public ListTextComposer AddRangeIfNotEmpty(params string[] items)
    {
        base.AddRange(
            items
                .Where(t => !string.IsNullOrEmpty(t))
                .Select(this.ToTextItem)
        );

        return this;
    }

    /// <summary>
    /// Add all the given items, converted with ToString(), wrapped with the active item prefix/suffix
    /// </summary>
    /// <typeparam name="T">The items type</typeparam>
    /// <param name="items">The items</param>
    /// <returns>This composer</returns>
    public ListTextComposer AddRange<T>(params T[] items)
    {
        base.AddRange(items.Select(this.ToTextItem));

        return this;
    }

    /// <summary>
    /// Add all the given non-empty items, converted with ToString(), wrapped with the active item prefix/suffix
    /// </summary>
    /// <typeparam name="T">The items type</typeparam>
    /// <param name="items">The items</param>
    /// <returns>This composer</returns>
    public ListTextComposer AddRangeIfNotEmpty<T>(params T[] items)
    {
        base.AddRange(
            items
                .Select(this.ToTextItem)
                .Where(t => !string.IsNullOrEmpty(t.Text))
        );

        return this;
    }


    /// <summary>
    /// Generate the final text from all items, each rendered as prefix + text + suffix,
    /// separated by the separator and surrounded by the final prefix/suffix
    /// </summary>
    /// <returns>The final text</returns>
    public string Generate()
    {
        var items =
            ReverseItems
                ? ((IEnumerable<StructuredTextItem>)this).Reverse()
                : this;

        return items.Concatenate(Separator, FinalPrefix, FinalSuffix);
    }

    /// <summary>
    /// Generate the final text by converting each item with the given function,
    /// separating the results with the separator and surrounding them with the final prefix/suffix
    /// </summary>
    /// <param name="itemFunc">A function that converts each item into its final text</param>
    /// <returns>The final text</returns>
    public string Generate(Func<StructuredTextItem, string> itemFunc)
    {
        var items =
            ReverseItems
                ? ((IEnumerable<StructuredTextItem>)this).Reverse()
                : this;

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
    /// Remove all items from this composer (same as <see cref="List{T}.Clear"/>),
    /// keeping the separator and affix configuration
    /// </summary>
    void ITextComposer.ClearText()
    {
        Clear();
    }
}