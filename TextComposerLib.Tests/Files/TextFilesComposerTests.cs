using System.Text;
using TextComposerLib.Files;

namespace TextComposerLib.Tests.Files;

/// <summary>
/// Validation tests for <see cref="TextFilesComposer"/>: folder navigation,
/// file selection and initialization, saving to disk, and the
/// <see cref="IDictionary{TKey,TValue}"/> contract.
/// </summary>
public class TextFilesComposerTests : IDisposable
{
    private static string Sep => Path.DirectorySeparatorChar.ToString();

    private readonly string _tempDir =
        Path.Combine(Path.GetTempPath(), "tcl-tests-" + Guid.NewGuid().ToString("N"));

    private readonly TextFilesComposer _fc = new(Path.DirectorySeparatorChar.ToString());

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
    public void SelectFolder_TracksActiveFolderLevel()
    {
        _fc.SelectFolder();

        Assert.Equal(0, _fc.ActiveFolderLevel);

        _fc.DownFolder("a").DownFolder("b");

        Assert.Equal(2, _fc.ActiveFolderLevel);
        Assert.Equal($"a{Sep}b", _fc.ActiveFolder);

        _fc.UpFolder();

        Assert.Equal(1, _fc.ActiveFolderLevel);

        _fc.SelectFolder("x/y");

        Assert.Equal(2, _fc.ActiveFolderLevel);
    }

    [Fact]
    public void UpFolder_BeyondTop_IsClamped()
    {
        _fc.SelectFolder("a");
        _fc.UpFolder(5);

        Assert.Equal(0, _fc.ActiveFolderLevel);
        Assert.Equal(string.Empty, _fc.ActiveFolder);
    }

    [Fact]
    public void SelectFile_CreatesFileUnderActiveFolder()
    {
        _fc.SelectFolder("src").SelectFile("main.js");

        Assert.True(_fc.HasActiveFile);
        Assert.Equal("main.js", _fc.ActiveFileName);
        Assert.Equal($"src{Sep}main.js", _fc.ActiveFilePath);
        Assert.Contains($"src{Sep}main.js", _fc.FilePaths);
    }

    [Fact]
    public void SelectFile_SameFileTwice_DoesNotDuplicate()
    {
        _fc.SelectFile("a.txt");
        _fc.SelectFile("a.txt");

        Assert.Single(_fc.Files);
    }

    [Fact]
    public void InitializeFile_ClearsPreviousContents()
    {
        _fc.InitializeFile("a.txt", "old contents");
        _fc.InitializeFile("a.txt", "new contents");
        _fc.FinalizeActiveFile();

        Assert.Equal("new contents" + Environment.NewLine, _fc.ActiveFileFinalText);
    }

    [Fact]
    public void InitializeFile_WithAction_ExecutesAction()
    {
        _fc.InitializeFile("a.txt", c => c.TextComposer.Append("via action"));
        _fc.FinalizeActiveFile();

        Assert.Equal("via action", _fc.ActiveFileFinalText);
    }

    [Fact]
    public void ActiveFileTextComposer_AppendsToActiveFile()
    {
        _fc.SelectFile("a.txt");

        _fc.ActiveFileTextComposer.Append("part 1");
        _fc.ActiveFileTextComposer.Append(" part 2");
        _fc.FinalizeActiveFile();

        Assert.Equal("part 1 part 2", _fc.ActiveFileFinalText);
    }

    [Fact]
    public void FinalizeAllFiles_FinalizesEveryFile()
    {
        _fc.InitializeFile("a.txt", "A");
        _fc.InitializeFile("b.txt", "B");
        _fc.SelectFolder("sub").InitializeFile("c.txt", "C");

        _fc.FinalizeAllFiles();

        Assert.True(_fc.AreAllFilesFinalized);
        Assert.False(_fc.AreSomeFilesNotFinalized);
        Assert.Contains("A", _fc.FirstFileFinalText);
    }

    [Fact]
    public void SaveToFolder_WritesAllFilesWithFolderStructure()
    {
        _fc.InitializeFile("a.txt", "root file");
        _fc.SelectFolder("sub").InitializeFile("b.txt", "sub file");
        _fc.SelectFolder();

        Assert.True(_fc.SaveToFolder(TempDir));

        //The default files encoding is UTF-8 without BOM
        Assert.Equal(
            "root file" + Environment.NewLine,
            File.ReadAllText(Path.Combine(TempDir, "a.txt"), Encoding.UTF8));
        Assert.Equal(
            "sub file" + Environment.NewLine,
            File.ReadAllText(Path.Combine(TempDir, "sub", "b.txt"), Encoding.UTF8));
    }

    [Fact]
    public void SaveToFolder_ReportsFailureInLog()
    {
        _fc.InitializeFile("a.txt", "contents");

        //An invalid root folder path (null chars in name) makes the write fail
        var ok = _fc.SaveToFolder(TempDir + "\0invalid");

        Assert.False(ok);
        Assert.Contains("Error saving file", _fc.ComposerLog);
    }

    [Fact]
    public void SaveFile_SavesSingleFileByName()
    {
        _fc.InitializeFile("a.txt", "solo");
        _fc.InitializeFile("b.txt", "other");

        Assert.True(_fc.SaveFile(TempDir, "a.txt"));

        Assert.True(File.Exists(Path.Combine(TempDir, "a.txt")));
        Assert.False(File.Exists(Path.Combine(TempDir, "b.txt")));
    }

    [Fact]
    public void SaveToSingleFile_CombinesAllFiles()
    {
        _fc.InitializeFile("a.txt", "AAA");
        _fc.InitializeFile("b.txt", "BBB");

        var target = Path.Combine(TempDir, "combined.txt");
        Assert.True(_fc.SaveToSingleFile(target));

        var combined = File.ReadAllText(target, Encoding.UTF8);
        Assert.Contains("AAA", combined);
        Assert.Contains("BBB", combined);
    }

    [Fact]
    public void DictionaryContract_CopyTo_CopiesAllEntries()
    {
        _fc.InitializeFile("a.txt", "A");
        _fc.InitializeFile("b.txt", "B");

        var array = new KeyValuePair<string, TextFileComposer>[_fc.Count];
        _fc.CopyTo(array, 0);

        Assert.Equal(_fc.Count, array.Length);
        Assert.Contains(array, p => p.Key == "a.txt");
        Assert.Contains(array, p => p.Key == "b.txt");
    }

    [Fact]
    public void DictionaryContract_RemoveKeyValuePair_RemovesOnMatch()
    {
        _fc.InitializeFile("a.txt", "A");
        var pair = new KeyValuePair<string, TextFileComposer>("a.txt", _fc["a.txt"]);

        Assert.True(((ICollection<KeyValuePair<string, TextFileComposer>>)_fc).Contains(pair));
        Assert.True(_fc.Remove(pair));
        Assert.False(_fc.ContainsKey("a.txt"));
    }

    [Fact]
    public void DictionaryContract_Remove_NonMatchingValue_DoesNotRemove()
    {
        _fc.InitializeFile("a.txt", "A");
        var pair = new KeyValuePair<string, TextFileComposer>("a.txt", new TextFileComposer("a.txt"));

        Assert.False(((IDictionary<string, TextFileComposer>)_fc).Remove(pair));
        Assert.True(_fc.ContainsKey("a.txt"));
    }

    [Fact]
    public void Clear_RemovesAllFilesAndResetsState()
    {
        _fc.SelectFolder("x").InitializeFile("a.txt", "A");

        _fc.Clear();

        Assert.Empty(_fc.Files);
        Assert.Equal(0, _fc.ActiveFolderLevel);
        Assert.False(_fc.HasActiveFile);
    }

    [Fact]
    public void GenerateStatistics_ReportsTotalCounts()
    {
        _fc.InitializeFile("a.txt", "line 1");
        _fc.FinalizeAllFiles();

        var stats = _fc.GenerateStatistics();

        Assert.Contains("Total Files: 1", stats);
        //One AppendLine => one newline => LinesCount reports 2
        Assert.Contains("Total Lines: 2", stats);
    }
}
