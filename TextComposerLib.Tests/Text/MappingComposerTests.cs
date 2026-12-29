using TextComposerLib.Text.Mapped;

namespace TextComposerLib.Tests.Text.Mapped;

/// <summary>
/// Validation tests for <see cref="MappingComposer"/> and
/// <see cref="MappingComposerSegment"/>: delimiter parsing, segment transforms,
/// and segment de-duplication.
/// </summary>
public class MappingComposerTests
{
    [Fact]
    public void SetIdentifiedText_MultiCharDelimiter_FindsMarkedSegments()
    {
        //Regression: the identifier scan used to start at leftDelIndex + 1 instead
        //of skipping the full left delimiter, so multi-character delimiters
        //like '#{' never matched
        var composer = new MappingComposer();

        composer.SetIdentifiedText("Hello #{name} and #{age}!", "#{");

        Assert.Equal(2, composer.UniqueMarkedSegmentsCount);
        //The three unmarked pieces: "Hello ", " and ", "!"
        Assert.Equal(3, composer.UniqueUnmarkedSegmentsCount);

        var markedTexts = composer.UniqueMarkedSegments
            .Select(s => s.InitialText)
            .OrderBy(t => t)
            .ToArray();

        Assert.Equal(new[] { "age", "name" }, markedTexts);
    }

    [Fact]
    public void SetIdentifiedText_SingleCharDelimiter()
    {
        var composer = new MappingComposer();

        composer.SetIdentifiedText("Hello $name!", "$");

        Assert.Equal(1, composer.UniqueMarkedSegmentsCount);
        Assert.Equal("name", composer.UniqueMarkedSegments.Single().InitialText);
        //The delimiters are markup, not content: an untransformed marked segment
        //contributes only its inner text to FinalText
        Assert.Equal("Hello name!", composer.FinalText);
    }

    [Fact]
    public void SetDelimitedText_FindsMarkedAndUnmarkedSegments()
    {
        var composer = new MappingComposer();

        composer.SetDelimitedText("Hello #name#!", "#", "#");

        Assert.Equal(1, composer.UniqueMarkedSegmentsCount);
        Assert.Equal(2, composer.UniqueUnmarkedSegmentsCount);
        Assert.Equal(3, composer.UniqueSegmentsCount);
        Assert.Equal("Hello name!", composer.FinalText);
    }

    [Fact]
    public void SetDelimitedText_TransformUsingFunction()
    {
        var composer = new MappingComposer();

        composer.SetDelimitedText("Hello #name#!", "#", "#");

        foreach (var segment in composer.UniqueMarkedSegments)
            segment.TransformUsing(text => text == "name" ? "World" : text);

        Assert.True(composer.HasTransformedSegments);
        Assert.Equal("Hello World!", composer.FinalText);
    }

    [Fact]
    public void SetDelimitedText_TransformUsingTable()
    {
        var composer = new MappingComposer();

        composer.SetDelimitedText("#a# + #b#", "#", "#");

        foreach (var segment in composer.UniqueMarkedSegments)
            segment.TransformUsing(
                new Dictionary<string, string> { ["a"] = "1", ["b"] = "2" }
            );

        Assert.Equal("1 + 2", composer.FinalText);
    }

    [Fact]
    public void SetDelimitedText_RepeatedMarkedSegments_ShareOneUniqueSegment()
    {
        var composer = new MappingComposer();

        composer.SetDelimitedText("#x# #x# #x#", "#", "#");

        Assert.Equal(1, composer.UniqueMarkedSegmentsCount);
        Assert.Equal(1, composer.UniqueUnmarkedSegmentsCount);
        //Three marked repetitions separated by two identical unmarked segments
        Assert.Equal(5, composer.Segments.Count());

        foreach (var segment in composer.UniqueMarkedSegments)
            segment.TransformUsing(text => text.ToUpper());

        //All repetitions of the same segment are transformed together
        Assert.Equal("X X X", composer.FinalText);
    }

    [Fact]
    public void SetDelimitedText_NonAsciiSegments_DoNotCollide()
    {
        //Regression: segments used to be de-duplicated by an ASCII SHA-256 hash,
        //so distinct non-ASCII texts collided through '?' substitution
        var composer = new MappingComposer();

        composer.SetDelimitedText("αβ#c#αγ", "#", "#");

        Assert.Equal(2, composer.UniqueUnmarkedSegmentsCount);
        Assert.Equal(3, composer.UniqueSegmentsCount);
        //Delimiters are markup: FinalText contains the inner texts only
        Assert.Equal("αβcαγ", composer.FinalText);
    }

    [Fact]
    public void SetIdentifiedText_NonAsciiSegments_DoNotCollide()
    {
        var composer = new MappingComposer();

        composer.SetIdentifiedText("αβ#{c}αγ", "#{");

        Assert.Equal(1, composer.UniqueMarkedSegmentsCount);
        Assert.Equal(2, composer.UniqueUnmarkedSegmentsCount);
        Assert.Equal(3, composer.UniqueSegmentsCount);
    }

    [Fact]
    public void SetDelimitedText_MultiCharDelimiters()
    {
        var composer = new MappingComposer();

        composer.SetDelimitedText("<x> + <y>", "<", ">");

        Assert.Equal(2, composer.UniqueMarkedSegmentsCount);

        foreach (var segment in composer.UniqueMarkedSegments)
            segment.TransformUsing(text => text == "x" ? "1" : "2");

        Assert.Equal("1 + 2", composer.FinalText);
    }

    [Fact]
    public void SetDelimitedText_NoDelimiters_AllTextIsUnmarked()
    {
        var composer = new MappingComposer();

        composer.SetDelimitedText("plain text", "#", "#");

        Assert.Equal(0, composer.UniqueMarkedSegmentsCount);
        Assert.Equal(1, composer.UniqueUnmarkedSegmentsCount);
        Assert.Equal("plain text", composer.FinalText);
        Assert.True(composer.HasFixedSegments);
        Assert.False(composer.HasTransformedSegments);
    }
}
