using System.Text;
using TextComposerLib.Files;

namespace TextComposerLib.Tests.Files;

/// <summary>
/// Validation tests for the default encodings and the default path separator
/// used by the file composers.
/// </summary>
public class EncodingDefaultsTests : IDisposable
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
    public void SaveToDisk_DefaultEncoding_IsUtf8WithoutBom()
    {
        var fc = new TextFileComposer("file.txt");
        fc.TextComposer.Append("héllo");
        fc.SaveToDisk(TempDir);

        var bytes = File.ReadAllBytes(Path.Combine(TempDir, "file.txt"));

        //Not UTF-16 LE (FF FE prefix)
        Assert.False(bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE);
        //No UTF-8 BOM (EF BB BF prefix)
        Assert.False(bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF);
        //Round-trips as plain UTF-8 bytes
        Assert.Equal(new UTF8Encoding(false).GetBytes("héllo"), bytes);
    }

    [Fact]
    public void GetFinalContents_AfterDefaultSave_RoundTripsAsUtf8()
    {
        var fc = new TextFileComposer("file.txt");
        fc.TextComposer.Append("wörld");
        fc.SaveToDisk(TempDir, true);

        Assert.Equal("wörld", fc.GetFinalContents(TempDir));
    }

    [Fact]
    public void TextFilesComposer_FilesEncoding_Default_IsUtf8WithoutBom()
    {
        var fc = new TextFilesComposer();

        Assert.Equal("utf-8", fc.FilesEncoding.WebName);
        Assert.Empty(fc.FilesEncoding.GetPreamble());
    }

    [Fact]
    public void TextFilesComposer_FilesEncoding_NullAssignment_FallsBackToUtf8WithoutBom()
    {
        var fc = new TextFilesComposer();

        fc.FilesEncoding = null!;

        Assert.Equal("utf-8", fc.FilesEncoding.WebName);
        Assert.Empty(fc.FilesEncoding.GetPreamble());
    }

    [Fact]
    public void SaveToFolder_DefaultEncoding_WritesUtf8WithoutBom()
    {
        var fc = new TextFilesComposer(Path.DirectorySeparatorChar.ToString());
        fc.InitializeFile("a.txt", "wörld");

        Assert.True(fc.SaveToFolder(TempDir));

        var bytes = File.ReadAllBytes(Path.Combine(TempDir, "a.txt"));

        Assert.False(bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF);
        Assert.Equal(
            new UTF8Encoding(false).GetBytes("wörld" + Environment.NewLine),
            bytes);
    }

    [Fact]
    public void ParameterlessConstructor_UsesPlatformDirectorySeparator()
    {
        var fc = new TextFilesComposer();

        Assert.Equal(Path.DirectorySeparatorChar.ToString(), fc.PathSeparator);
    }
}
