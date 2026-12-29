using TextComposerLib.Text.Parametric;

namespace TextComposerLib.Tests.Text.Parametric;

/// <summary>
/// Validation tests for <see cref="ParametricTextComposerCollection"/>: template
/// file parsing, sub-collection creation, and dictionary behaviors.
/// </summary>
public class ParametricTextComposerCollectionTests
{
    private const string TwoTemplatesText =
        "delimiters # #" + "\n" +
        "begin t1" + "\n" +
        "Hello #n#!" + "\n" +
        "end t1" + "\n" +
        "begin t2" + "\n" +
        "Bye #m#!" + "\n" +
        "end t2";


    [Fact]
    public void Parse_BasicTemplates()
    {
        var collection = new ParametricTextComposerCollection();

        collection.Parse(TwoTemplatesText);

        Assert.Equal(2, collection.Count);
        Assert.True(collection.ContainsKey("t1"));
        Assert.True(collection.ContainsKey("t2"));

        Assert.Contains("n", collection["t1"].Parameters);
        Assert.Contains("m", collection["t2"].Parameters);
    }

    [Fact]
    public void Parse_Template_GenerateText()
    {
        var collection = new ParametricTextComposerCollection();

        collection.Parse(
            "delimiters # #" + "\n" +
            "// a comment" + "\n" +
            "" + "\n" +
            "begin greeting" + "\n" +
            "Hello #name#!" + "\n" +
            "end greeting"
        );

        collection["greeting"]["name"] = "World";

        Assert.Equal("Hello World!", collection["greeting"].GenerateText());
    }

    [Fact]
    public void Parse_SingleCharacterLine_DoesNotThrow()
    {
        //Regression: comment detection used Substring(0, 2), which threw
        //ArgumentOutOfRangeException on one-character lines
        var collection = new ParametricTextComposerCollection();

        collection.Parse(
            "delimiters # #" + "\n" +
            "begin t1" + "\n" +
            "A" + "\n" +
            "end t1" + "\n" +
            "x" + "\n" +
            "begin t2" + "\n" +
            "B #m#" + "\n" +
            "end t2"
        );

        Assert.Equal(2, collection.Count);
        Assert.True(collection.ContainsKey("t1"));
        Assert.True(collection.ContainsKey("t2"));
    }

    [Fact]
    public void Parse_SingleCharacterLine_BeforeDelimiters_DoesNotThrow()
    {
        var collection = new ParametricTextComposerCollection();

        collection.Parse("x" + "\n" + "delimiters # #");

        Assert.Equal(0, collection.Count);
    }

    [Fact]
    public void SubCollection_CopiesAlignMultiLineParameterValuesFlag()
    {
        //Regression: the sub-collection used to copy the IgnoreUndefinedParameters
        //value into the AlignMultiLineParameterValues field
        var collection = new ParametricTextComposerCollection();
        collection.Parse(TwoTemplatesText);

        collection.AlignMultiLineParameterValues = false;

        var subCollection = collection.SubCollection("t1", "t2");

        Assert.False(subCollection.AlignMultiLineParameterValues);
        Assert.True(subCollection.IgnoreUndefinedParameters);
    }

    [Fact]
    public void SubCollection_CopiesIgnoreUndefinedParametersFlag()
    {
        var collection = new ParametricTextComposerCollection();
        collection.Parse(TwoTemplatesText);

        collection.IgnoreUndefinedParameters = false;

        var subCollection = collection.SubCollection("t1");

        Assert.True(subCollection.AlignMultiLineParameterValues);
        Assert.False(subCollection.IgnoreUndefinedParameters);
    }

    [Fact]
    public void SubCollection_ContainsSameTemplateInstances()
    {
        var collection = new ParametricTextComposerCollection();
        collection.Parse(TwoTemplatesText);

        var subCollection = collection.SubCollection("t1");

        Assert.Single(subCollection);
        Assert.Same(collection["t1"], subCollection["t1"]);
    }

    [Fact]
    public void SubCollection_IgnoresUnknownAndDuplicateNames()
    {
        var collection = new ParametricTextComposerCollection();
        collection.Parse(TwoTemplatesText);

        var subCollection = collection.SubCollection("t1", "t1", "missing");

        Assert.Single(subCollection);
        Assert.True(subCollection.ContainsKey("t1"));
    }

    [Fact]
    public void CollectionProperties_PropagateToTemplates()
    {
        var collection = new ParametricTextComposerCollection();
        collection.Parse(TwoTemplatesText);

        collection.AlignMultiLineParameterValues = false;
        collection.IgnoreUndefinedParameters = false;

        Assert.False(collection["t1"].AlignMultiLineParameterValues);
        Assert.False(collection["t1"].IgnoreUndefinedParameters);
        Assert.False(collection["t2"].AlignMultiLineParameterValues);
    }

    [Fact]
    public void KeyValuePairMembers_AreImplemented()
    {
        //Regression: Contains/CopyTo/Remove(KeyValuePair) used to throw NotImplementedException
        var collection = new ParametricTextComposerCollection();
        var template = new ParametricTextComposer("text");
        collection.Add("a", template);

        var pair = new KeyValuePair<string, ParametricTextComposer>("a", template);

        Assert.True(collection.Contains(pair));
        Assert.False(collection.Contains(
            new KeyValuePair<string, ParametricTextComposer>("a", new ParametricTextComposer())
        ));

        var array = new KeyValuePair<string, ParametricTextComposer>[2];
        collection.CopyTo(array, 1);
        Assert.Equal(pair, array[1]);

        Assert.True(collection.Remove(pair));
        Assert.Equal(0, collection.Count);
    }

    [Fact]
    public void Remove_And_Clear()
    {
        var collection = new ParametricTextComposerCollection();
        collection.Parse(TwoTemplatesText);

        Assert.True(collection.Remove("t1"));
        Assert.Single(collection);

        collection.Clear();
        Assert.Equal(0, collection.Count);
    }
}
