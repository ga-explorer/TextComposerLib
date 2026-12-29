using System.Text;

namespace TextComposerLib.Text.Linear.LineHeader;

/// <summary>
/// A line header object that renders a stack of indentation strings as its header text.
/// The indentation of each level is prepended bottom-of-stack first, and the default
/// indentation (four spaces) is used when pushing a level without an explicit string.
/// </summary>
public sealed class LtcStackIndentation : LtcLineHeader
{
    private readonly Stack<string> _indentationStack = new Stack<string>();


    /// <summary>
    /// The indentation string used when pushing a level without an explicit string
    /// </summary>
    public string DefaultIndentation { get; set; } = "    ";

    /// <summary>
    /// The current number of indentation levels
    /// </summary>
    public int IndentationLevel => _indentationStack.Count;

    /// <summary>
    /// The total number of characters of all indentation levels
    /// </summary>
    public int IndentationWidth
    {
        get
        {
            return _indentationStack.Sum(indent => indent.Length);
        }
    }

    /// <summary>
    /// The full indentation string combining all levels from outermost to innermost
    /// </summary>
    public string IndentationString
    {
        get
        {
            var s = new StringBuilder();

            foreach (var indent in _indentationStack.Reverse())
                s.Append(indent);

            return s.ToString();
        }
    }


    /// <summary>
    /// Push a new indentation level using the default indentation string
    /// </summary>
    public void PushIndentation()
    {
        _indentationStack.Push(DefaultIndentation);
    }

    /// <summary>
    /// Push a new indentation level using the given indentation string
    /// </summary>
    /// <param name="indent">The indentation string of the new level</param>
    public void PushIndentation(string indent)
    {
        _indentationStack.Push(indent);
    }

    /// <summary>
    /// Pop the innermost indentation level, if any
    /// </summary>
    public void PopIndentation()
    {
        if (_indentationStack.Count > 0)
            _indentationStack.Pop();
    }

    /// <summary>
    /// Remove all indentation levels
    /// </summary>
    public override void Reset()
    {
        _indentationStack.Clear();
    }

    /// <summary>
    /// Get the current full indentation string
    /// </summary>
    /// <returns>The full indentation string</returns>
    public override string GetHeaderText()
    {
        return IndentationString;
    }

    /// <summary>
    /// Get the current full indentation string (same as GetHeaderText)
    /// </summary>
    /// <returns>The full indentation string</returns>
    public override string ToString()
    {
        return IndentationString;
    }
}