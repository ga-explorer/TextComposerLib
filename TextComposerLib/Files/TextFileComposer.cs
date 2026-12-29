using System.Text;
using TextComposerLib.Text.Linear;

namespace TextComposerLib.Files;

/// <summary>
/// This composer class uses an internal linear composer to create text in memory. After the text is complete
/// the method FinalizeText() can be called to set the final text member and remove the linear composer from 
/// memory. Also the SaveText() method can be called to finalize the text and save it into a file on disk
/// </summary>
public sealed class TextFileComposer
{
    /// <summary>
    /// The default text encoding (UTF-8 without BOM) used when saving or reading
    /// files without an explicit encoding
    /// </summary>
    public static readonly Encoding Utf8NoBom = new UTF8Encoding(false);

    private LinearTextComposer? _textComposer;

    /// <summary>
    /// The path of this file
    /// </summary>
    public string FilePath { get; }

    /// <summary>
    /// The final text of this file composer
    /// </summary>
    public string FinalText { get; private set; }

    /// <summary>
    /// True if the contents of this file are saved to disk.
    /// The Clear() method resets this to false
    /// </summary>
    public bool IsSavedToDisk { get; private set; }

    /// <summary>
    /// True if the contents of this file are finalized.
    /// The Clear() method resets this to false
    /// </summary>
    public bool IsFinalized { get; private set; }

    /// <summary>
    /// The number of lines in the final text of this composer
    /// </summary>
    public int FinalTextLinesCount => FinalText.LinesCount();

    /// <summary>
    /// The number of characters in the final text of this composer
    /// </summary>
    public int FinalTextCharactersCount => FinalText.Length;

    /// <summary>
    /// The linear composer used in creating the final text for this file before it's
    /// finalized
    /// </summary>
    public LinearTextComposer TextComposer
    {
        get
        {
            if (IsFinalized)
                throw new InvalidOperationException("File contents already finalized");

            if (ReferenceEquals(_textComposer, null))
                _textComposer = new LinearTextComposer();

            return _textComposer;
        }
    }


    //True if the final text is ready
    //public bool IsFinalTextReady => _textComposer == null;
    /// <summary>
    /// Initializes a file composer for the given file path with an empty final text.
    /// </summary>
    /// <param name="filePath">The path of the composed file, relative to its root folder.</param>
    public TextFileComposer(string filePath)
    {
        FilePath = filePath;
        FinalText = string.Empty;
    }


    /// <summary>
    /// Clear the final text and the linear text composer
    /// </summary>
    /// <returns></returns>
    public TextFileComposer Clear()
    {
        _textComposer = null;

        FinalText = string.Empty;

        IsFinalized = false;

        IsSavedToDisk = false;

        return this;
    }

    /// <summary>
    /// Set final text to the text generated from the linear composer and clear the linear composer
    /// </summary>
    /// <returns></returns>
    public TextFileComposer FinalizeText()
    {
        if (IsFinalized) return this;

        FinalText = _textComposer?.ToString() ?? string.Empty;

        _textComposer = null;

        IsFinalized = true;

        return this;
    }
        
    /// <summary>
    /// Set final text to the text generated from the linear composer and clear the linear composer
    /// </summary>
    /// <returns></returns>
    public TextFileComposer FinalizeText(Func<string, string> textMapping)
    {
        if (IsFinalized) return this;

        FinalText = textMapping(_textComposer?.ToString() ?? string.Empty);

        _textComposer = null;

        IsFinalized = true;

        return this;
    }

    /// <summary>
    /// Set final text to the text generated from the linear composer and clear the linear composer and
    /// save the final text to disk
    /// </summary>
    /// <param name="rootFolder">The root folder to save the file under.</param>
    /// <param name="clearFlag">True to clear the final text after saving.</param>
    /// <param name="encoding">The encoding to use; the default is UTF-8 without BOM.</param>
    /// <returns></returns>
    internal TextFileComposer SaveToDisk(string rootFolder, bool clearFlag = false, Encoding? encoding = null)
    {
        if (IsSavedToDisk)
        {
            if (clearFlag) FinalText = string.Empty;
            return this;
        }

        FinalizeText();

        var fullFilePath = Path.Combine(rootFolder, FilePath);

        var folderPath = Path.GetDirectoryName(fullFilePath);

        if (folderPath != null && Directory.Exists(folderPath) == false)
            Directory.CreateDirectory(folderPath);

        File.WriteAllText(fullFilePath, FinalText, encoding ?? Utf8NoBom);

        IsSavedToDisk = true;

        if (clearFlag) FinalText = string.Empty;

        return this;
    }

    /// <summary>
    /// If this file is finalized but not saved this method returns the FinalText
    /// property. If the file is already saved, this returns the contents from disk
    /// only if the FinalText property is empty
    /// </summary>
    /// <param name="rootFolder">The root folder the file path is relative to.</param>
    /// <param name="encoding">The encoding used to read the file; the default is UTF-8 without BOM.</param>
    /// <returns></returns>
    internal string GetFinalContents(string rootFolder, Encoding? encoding = null)
    {
        if (!IsFinalized)
            return $"File <{FilePath}>: Contents not finalized yet";

        if (!IsSavedToDisk || !string.IsNullOrEmpty(FinalText))
            return FinalText;

        var fullFilePath = Path.Combine(rootFolder, FilePath);

        if (File.Exists(fullFilePath) == false)
            return $"File <{fullFilePath}>: Path not found on disk!";

        try
        {
            return File.ReadAllText(fullFilePath, encoding ?? Utf8NoBom);
        }
        catch (Exception ex)
        {
            return new StringBuilder()
                .AppendLine($"File <{fullFilePath}>: Error while reading contents from disk!")
                .AppendLine(ex.Message)
                .ToString();
        }
    }

    /// <summary>
    /// Get a string describing some statistics about the final text of this composer
    /// </summary>
    /// <returns></returns>
    public string GenerateStatistics()
    {
        if (!IsFinalized)
            return $"File <{FilePath}>: Contents not finalized yet";

        if (IsSavedToDisk)
            return $"File <{FilePath}>: Contents saved to disk";

        var s = new StringBuilder();

        s
            .Append("File <")
            .Append(FilePath)
            .AppendLine(">:")
            .Append("    Lines: ")
            .AppendLine(FinalTextLinesCount.ToString("###,###,###,###"))
            .Append("    Characters: ")
            .AppendLine(FinalTextCharactersCount.ToString("###,###,###,###"))
            .Append("    Is Finalized: ")
            .AppendLine(IsFinalized ? "Yes" : "No")
            .Append("    Is Saved to Disk: ")
            .AppendLine(IsSavedToDisk ? "Yes" : "No")
            .Append("    Is Final Text Empty: ")
            .AppendLine(string.IsNullOrEmpty(FinalText) ? "Yes" : "No");

        return s.ToString();
    }

    /// <summary>
    /// Generates a statistics report for the file's final contents, also returning the line and character counts.
    /// </summary>
    /// <param name="rootFolder">The root folder the file path is relative to.</param>
    /// <param name="encoding">The encoding used to read the final contents.</param>
    /// <param name="linesCount">Receives the number of lines of the final contents.</param>
    /// <param name="charsCount">Receives the number of characters of the final contents.</param>
    /// <returns>The statistics report text.</returns>
    internal string GenerateStatistics(string rootFolder, Encoding encoding, out int linesCount, out int charsCount)
    {
        if (!IsFinalized)
        {
            linesCount = 0;
            charsCount = 0;
            return $"File <{FilePath}>: Contents not finalized yet";
        }

        var text = GetFinalContents(rootFolder, encoding);

        linesCount = text.LinesCount();
        charsCount = text.Length;

        var s = new StringBuilder();

        s
            .Append("File <")
            .Append(FilePath)
            .AppendLine(">:")
            .Append("    Lines: ")
            .AppendLine(linesCount.ToString("###,###,###,###"))
            .Append("    Characters: ")
            .AppendLine(charsCount.ToString("###,###,###,###"))
            .Append("    Is Finalized: ")
            .AppendLine(IsFinalized ? "Yes" : "No")
            .Append("    Is Saved to Disk: ")
            .AppendLine(IsSavedToDisk ? "Yes" : "No")
            .Append("    Is Final Text Empty: ")
            .AppendLine(string.IsNullOrEmpty(FinalText) ? "Yes" : "No");

        return s.ToString();
    }

    /// <summary>
    /// Returns the final text, or a placeholder message when the contents are not finalized yet or already saved to disk.
    /// </summary>
    /// <returns>The final text or a status message.</returns>
    public override string ToString()
    {
        if (!IsFinalized)
            return $"File <{FilePath}>: Contents not finalized yet";

        if (IsSavedToDisk)
            return $"File <{FilePath}>: Contents saved to disk";

        return FinalText;
    }
}