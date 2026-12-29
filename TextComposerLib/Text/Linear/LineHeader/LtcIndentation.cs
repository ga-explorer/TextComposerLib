namespace TextComposerLib.Text.Linear.LineHeader;

/// <summary>
/// A line header object that renders a fixed-width, character-based indentation
/// (IndentationLevel x IndentationWidth characters) as its header text
/// </summary>
public sealed class LtcIndentation : LtcLineHeader
{
    private int _indentationWidth = 3;
        
    private int _indentationLevel;
        
    private char _indentationCharacter = ' ';
        
    private string _indentationString = "";


    /// <summary>
    /// The number of characters of each indentation level (1 to 10)
    /// </summary>
    public int IndentationWidth
    {
        get => _indentationWidth;
        set
        {
            if (value > 0 && value < 11)
            {
                _indentationWidth = value;

                UpdateIndentationString();
            }
            else
                throw new InvalidOperationException("Indentation width must be a number between 2 and 10");
        }
    }

    /// <summary>
    /// The number of indentation levels (negative values are ignored)
    /// </summary>
    public int IndentationLevel
    {
        get => _indentationLevel;
        set
        {
            if (value < 0) 
                return;

            _indentationLevel = value;

            UpdateIndentationString();
        }
    }

    /// <summary>
    /// The character used for each indentation position
    /// </summary>
    public char IndentationCharacter
    {
        get => _indentationCharacter;
        set
        {
            _indentationCharacter = value;

            UpdateIndentationString();
        }
    }

    /// <summary>
    /// The full indentation string (IndentationLevel x IndentationWidth characters)
    /// </summary>
    public string IndentationString => _indentationString;


    private void UpdateIndentationString()
    {
        _indentationString = "".PadLeft(_indentationLevel * _indentationWidth, _indentationCharacter);
    }


    /// <summary>
    /// Get the current full indentation string
    /// </summary>
    /// <returns>The full indentation string</returns>
    public override string GetHeaderText()
    {
        return _indentationString;
    }

    /// <summary>
    /// Reset the indentation level to zero
    /// </summary>
    public override void Reset()
    {
        IndentationLevel = 0;
    }
}