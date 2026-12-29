using System.Collections;

namespace TextComposerLib.Text.Structured;

/// <summary>
/// A structured text composer based on a lazily evaluated sequence of strings.
/// Each item is wrapped with the active item prefix/suffix, items are separated by
/// <see cref="Separator"/>, and the whole result is wrapped in the final prefix/suffix.
/// For example items a,b,c with Separator ", " and active affixes "["/"]" produce "[a], [b], [c]".
/// </summary>
public sealed class SequenceTextComposer : IEnumerable<string>, IStructuredTextComposer, ITextComposer
{
    private IEnumerable<string> _sequence = Enumerable.Empty<string>();


    /// <summary>The text inserted between each two consecutive items</summary>
    public string Separator { get; set; } = string.Empty;

    /// <summary>The prefix added to each item in the final text</summary>
    public string ActiveItemPrefix { get; set; } = string.Empty;

    /// <summary>The suffix added to each item in the final text</summary>
    public string ActiveItemSuffix { get; set; } = string.Empty;

    /// <summary>The text inserted once before all items in the final text</summary>
    public string FinalPrefix { get; set; } = string.Empty;

    /// <summary>The text inserted once after all items in the final text</summary>
    public string FinalSuffix { get; set; } = string.Empty;

    /// <summary>If true the items are combined in reverse order in the final text</summary>
    public bool ReverseItems { get; set; }


    /// <summary>
    /// Create an empty sequence text composer
    /// </summary>
    public SequenceTextComposer()
    {
    }

    /// <summary>
    /// Create an empty sequence text composer with the given separator
    /// </summary>
    /// <param name="separator">The text inserted between each two consecutive items</param>
    public SequenceTextComposer(string separator)
    {
        Separator = separator ?? string.Empty;
    }


    /// <summary>
    /// Remove all items from this composer
    /// </summary>
    /// <returns>This composer</returns>
    public SequenceTextComposer Clear()
    {
        _sequence = Enumerable.Empty<string>();

        return this;
    }

    /// <summary>
    /// Append the given items to the sequence
    /// </summary>
    /// <param name="sequence">The items texts</param>
    /// <returns>This composer</returns>
    public SequenceTextComposer Append(IEnumerable<string> sequence)
    {
        _sequence = _sequence.Concat(sequence);

        return this;
    }

    /// <summary>
    /// Append the given items to the sequence
    /// </summary>
    /// <param name="sequence">The items texts</param>
    /// <returns>This composer</returns>
    public SequenceTextComposer Append(params string[] sequence)
    {
        _sequence = _sequence.Concat(sequence);

        return this;
    }

    /// <summary>
    /// Append the given items, converted with ToString(), to the sequence. Null items become empty strings.
    /// </summary>
    /// <typeparam name="T">The items type</typeparam>
    /// <param name="sequence">The items</param>
    /// <returns>This composer</returns>
    public SequenceTextComposer Append<T>(IEnumerable<T> sequence)
    {
        _sequence = _sequence.Concat(sequence.Select(item => item?.ToString() ?? string.Empty));

        return this;
    }

    /// <summary>
    /// Append the given items, converted with ToString(), to the sequence. Null items become empty strings.
    /// </summary>
    /// <typeparam name="T">The items type</typeparam>
    /// <param name="sequence">The items</param>
    /// <returns>This composer</returns>
    public SequenceTextComposer Append<T>(params T[] sequence)
    {
        _sequence = _sequence.Concat(sequence.Select(item => item?.ToString() ?? string.Empty));

        return this;
    }


    /// <summary>
    /// Get an enumerator over the items of this composer
    /// </summary>
    /// <returns>The items enumerator</returns>
    public IEnumerator<string> GetEnumerator()
    {
        return _sequence.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return _sequence.GetEnumerator();
    }


    /// <summary>
    /// Generate the final text from all items, each wrapped with the active item
    /// prefix/suffix, separated by the separator, and surrounded by the final prefix/suffix
    /// </summary>
    /// <returns>The final text</returns>
    public string Generate()
    {
        var items = ReverseItems ? this.Reverse() : this;

        return
            items
                .Select(item => new StructuredTextItem(ActiveItemPrefix, item, ActiveItemSuffix))
                .Concatenate(Separator, FinalPrefix, FinalSuffix);
    }

    /// <summary>
    /// Generate the final text by passing each item, wrapped with the active item
    /// prefix/suffix, to the given function
    /// </summary>
    /// <param name="itemFunc">A function that converts each item into its final text</param>
    /// <returns>The final text</returns>
    public string Generate(Func<StructuredTextItem, string> itemFunc)
    {
        var items = ReverseItems ? this.Reverse() : this;

        return
            items
                .Select(
                    item => itemFunc(new StructuredTextItem(ActiveItemPrefix, item, ActiveItemSuffix))
                )
                .Concatenate(Separator, FinalPrefix, FinalSuffix);
    }

    /// <summary>
    /// Generate the final text by transforming each item's text with the given function
    /// and wrapping the result with the active item prefix/suffix
    /// </summary>
    /// <param name="itemFunc">A function that transforms each item text</param>
    /// <returns>The final text</returns>
    public string Generate(Func<string, string> itemFunc)
    {
        var items = ReverseItems ? this.Reverse() : this;

        return
            items
                .Select(item => new StructuredTextItem(ActiveItemPrefix, itemFunc(item ?? string.Empty), ActiveItemSuffix))
                .Concatenate(Separator, FinalPrefix, FinalSuffix);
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
    /// Remove all items from this composer (same as <see cref="Clear"/>), keeping the
    /// separator and affix configuration
    /// </summary>
    void ITextComposer.ClearText()
    {
        Clear();
    }
}