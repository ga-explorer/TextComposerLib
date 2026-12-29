using System.Text;
using TextComposerLib.Files;

namespace TextComposerLib.Tests.Files;

/// <summary>
/// Validation tests for <see cref="TextFileComposer"/>: text composition,
/// finalization semantics, and saving/reading back from disk.
/// </summary>
public class TextFileComposerTests : IDisposable
{
    private readonly string _tempDir =
        Path.Combine(Path.GetTempPath(), "tcl-tests-" + Guid.NewGuid().ToString("N"));

    private string TempDir
    {
        get
        {
            Directory.CreateDirectory(_tempDir);
            return _tempDir;
        }
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, true);
    }

    [Fact]
    public void NewComposer_IsNotFinalizedAndNotSaved()
    {
        var fc = new TextFileComposer("file.txt");

        Assert.False(fc.IsFinalized);
        Assert.False(fc.IsSavedToDisk);
        Assert.Equal(string.Empty, fc.FinalText);
        Assert.Equal("file.txt", fc.FilePath);
    }

    [Fact]
    public void FinalizeText_WithoutAppending_DoesNotThrowAndIsEmpty()
    {
        var fc = new TextFileComposer("file.txt");

        fc.FinalizeText();

        Assert.True(fc.IsFinalized);
        Assert.Equal(string.Empty, fc.FinalText);
    }

    [Fact]
    public void FinalizeText_AfterAppending_ContainsComposedText()
    {
        var fc = new TextFileComposer("file.txt");

        fc.TextComposer
            .AppendLine("line 1")
            .AppendLine("line 2");

        fc.FinalizeText();

        Assert.True(fc.IsFinalized);
        Assert.Contains("line 1", fc.FinalText);
        Assert.Contains("line 2", fc.FinalText);
        //LinesCount counts newlines + 1, so a trailing newline yields one extra line
        Assert.Equal(3, fc.FinalTextLinesCount);
    }

    [Fact]
    public void FinalizeText_IsIdempotent()
    {
        var fc = new TextFileComposer("file.txt");

        fc.TextComposer.Append("value");
        fc.FinalizeText();
        var first = fc.FinalText;

        //Second finalize must not throw (text composer is gone) and not change text
        fc.FinalizeText();

        Assert.Equal(first, fc.FinalText);
    }

    [Fact]
    public void FinalizeText_WithMapping_AppliesMapping()
    {
        var fc = new TextFileComposer("file.txt");

        fc.TextComposer.Append("raw");
        fc.FinalizeText(t => t.ToUpperInvariant());

        Assert.Equal("RAW", fc.FinalText);
    }

    [Fact]
    public void Clear_ResetsState()
    {
        var fc = new TextFileComposer("file.txt");

        fc.TextComposer.Append("text");
        fc.FinalizeText();
        fc.Clear();

        Assert.False(fc.IsFinalized);
        Assert.False(fc.IsSavedToDisk);
        Assert.Equal(string.Empty, fc.FinalText);
    }

    [Fact]
    public void TextComposer_AfterFinalize_Throws()
    {
        var fc = new TextFileComposer("file.txt");
        fc.FinalizeText();

        Assert.Throws<InvalidOperationException>(() => fc.TextComposer);
    }

    [Fact]
    public void SaveToDisk_WritesFileUnderRootFolder()
    {
        var fc = new TextFileComposer("sub/file.txt");

        fc.TextComposer.Append("hello disk");
        fc.SaveToDisk(TempDir, false, Encoding.UTF8);

        var fullPath = Path.Combine(TempDir, "sub", "file.txt");
        Assert.True(File.Exists(fullPath));
        Assert.Equal("hello disk", File.ReadAllText(fullPath, Encoding.UTF8));
        Assert.True(fc.IsSavedToDisk);
    }

    [Fact]
    public void SaveToDisk_SecondCall_DoesNotRewriteFile()
    {
        var fc = new TextFileComposer("file.txt");
        fc.TextComposer.Append("first");
        fc.SaveToDisk(TempDir, false, Encoding.UTF8);

        //Change the file on disk; a second save must be a no-op
        var fullPath = Path.Combine(TempDir, "file.txt");
        File.WriteAllText(fullPath, "tampered", Encoding.UTF8);

        fc.SaveToDisk(TempDir, false, Encoding.UTF8);

        Assert.Equal("tampered", File.ReadAllText(fullPath, Encoding.UTF8));
    }

    [Fact]
    public void GetFinalContents_AfterSaveWithClearFlag_ReadsFromDisk()
    {
        var fc = new TextFileComposer("file.txt");

        fc.TextComposer.Append("persisted");
        fc.SaveToDisk(TempDir, true, Encoding.UTF8);

        Assert.Equal(string.Empty, fc.FinalText);
        Assert.Equal("persisted", fc.GetFinalContents(TempDir, Encoding.UTF8));
    }

    [Fact]
    public void GenerateStatistics_ForFinalizedFile_ContainsCounts()
    {
        var fc = new TextFileComposer("file.txt");

        fc.TextComposer.AppendLine("a").AppendLine("b");
        fc.FinalizeText();

        var stats = fc.GenerateStatistics();

        //Two AppendLine calls produce two newlines; LinesCount = newlines + 1
        Assert.Contains("Lines: 3", stats);
        Assert.Contains("Is Finalized: Yes", stats);
    }
}
