using TextComposerLib.Text.Region;
using TextComposerLib.Text;

namespace TextComposerLib.Tests.Text.Region;

/// <summary>
/// Validation tests for <see cref="RegionComposer"/> and <see cref="RcTemplate"/>:
/// template parsing (including empty slot regions), tag generation, and copies.
/// </summary>
public class RegionComposerTests
{
    private static string JoinLines(params string[] lines)
    {
        return lines.Concatenate(Environment.NewLine);
    }

    private static RegionComposer CreateComposerWithMarkers()
    {
        //ParseTemplate requires all six markers to be defined
        var composer = new RegionComposer();
        composer.Template.RegionBeginMarker.MarkerText = "begin slot region";
        composer.Template.RegionEndMarker.MarkerText = "end slot region";
        composer.Template.SlotTagMarker.MarkerText = "slot tag";
        composer.Template.FixedTagMarker.MarkerText = "fixed tag";
        composer.Template.JoinSlotTagsBeginMarker.MarkerText = "begin join slot tags";
        composer.Template.JoinSlotTagsEndMarker.MarkerText = "end join slot tags";
        return composer;
    }


    [Fact]
    public void ParseTemplate_EmptySlotRegion_HasNoTagsAndKeepsMarkerLines()
    {
        //Regression: an empty slot region body used to create a REVERSED sub-array
        //of the marker lines, leaking them into the region's fixed tag content
        var composer = CreateComposerWithMarkers();

        var text = JoinLines(
            "header",
            "begin slot region body",
            "end slot region",
            "footer"
        );

        composer.UpdateTemplate(text);

        var slotRegion = composer.Template.SlotRegions.Single();

        Assert.Equal(0, slotRegion.TagsCount);
        Assert.Empty(slotRegion.FixedTags);
        Assert.Empty(slotRegion.SlotTags);

        //The template text round-trips exactly; no marker lines are duplicated
        Assert.Equal(text, composer.Template.GetText());
    }

    [Fact]
    public void ParseTemplate_SlotRegionWithOnlyBeginLine_HasNoTags()
    {
        var composer = CreateComposerWithMarkers();

        composer.UpdateTemplate("begin slot region body");

        var slotRegion = composer.Template.SlotRegions.Single();

        Assert.Equal(0, slotRegion.TagsCount);
        Assert.Equal("body", slotRegion.TagString);
    }

    [Fact]
    public void ParseTemplate_SlotTags_AreParsed()
    {
        var composer = CreateComposerWithMarkers();

        composer.UpdateTemplate(
            JoinLines(
                "begin slot region items",
                "slot tag first",
                "slot tag second",
                "end slot region"
            )
        );

        var slotRegion = composer.Template.SlotRegions.Single();

        Assert.Equal(2, slotRegion.TagsCount);
        Assert.Equal(
            new[] { "first", "second" },
            slotRegion.SlotTags.Select(t => t.TagString).ToArray()
        );
    }

    [Fact]
    public void GenerateText_TransformsSlotTags()
    {
        var composer = CreateComposerWithMarkers();

        composer.UpdateTemplate(
            JoinLines(
                "begin slot region items",
                "slot tag first",
                "slot tag second",
                "end slot region"
            )
        );

        var result = composer.GenerateText(tag => "<" + tag + ">");

        Assert.Equal(
            JoinLines(
                "begin slot region items",
                "slot tag first",
                "<first>",
                "slot tag second",
                "<second>",
                "end slot region"
            ),
            result
        );
    }

    [Fact]
    public void GenerateText_WithDictionary_TransformsSlotTags()
    {
        var composer = CreateComposerWithMarkers();

        composer.UpdateTemplate(
            JoinLines(
                "begin slot region items",
                "slot tag first",
                "end slot region"
            )
        );

        var result = composer.GenerateText(
            new Dictionary<string, string> { ["first"] = "ONE" }
        );

        Assert.Equal(
            JoinLines(
                "begin slot region items",
                "slot tag first",
                "ONE",
                "end slot region"
            ),
            result
        );
    }

    [Fact]
    public void ParseTemplate_FixedTextAroundRegions_IsPreserved()
    {
        var composer = CreateComposerWithMarkers();

        composer.UpdateTemplate(
            JoinLines(
                "line1",
                "line2",
                "begin slot region r",
                "slot tag t",
                "end slot region",
                "line3"
            )
        );

        var template = composer.Template;

        Assert.Equal(3, template.RegionsCount);
        Assert.Equal(2, template.FixedRegions.Count());
        Assert.Single(template.SlotRegions);

        Assert.Equal(
            JoinLines("line1", "line2"),
            template.FixedRegions.First().GetText()
        );
        Assert.Equal(
            "line3",
            template.FixedRegions.Last().GetText()
        );
    }

    [Fact]
    public void RcTemplate_CreateCopy_PreservesSlotRegionTagAndPrefix()
    {
        //Regression: RcSlotRegion.CreateCopy used to drop TagString and LinePrefix
        var template = new RcTemplate();

        template.AddSlotRegion("mytag", "  ");
        template.AddFixedRegionLines("line1");

        var copy = template.CreateCopy();

        Assert.Equal(2, copy.RegionsCount);

        var slotRegion = copy.SlotRegions.Single();
        Assert.Equal("mytag", slotRegion.TagString);
        Assert.Equal("  ", slotRegion.LinePrefix);
        Assert.Equal(0, slotRegion.TagsCount);
    }

    [Fact]
    public void RcTemplate_CreateCopy_PreservesMarkersAndFixedRegions()
    {
        var template = new RcTemplate();
        template.AddFixedRegionLines("line1", "line2");

        var copy = template.CreateCopy();

        Assert.Equal(
            JoinLines("line1", "line2"),
            copy.FixedRegions.Single().GetText()
        );
        Assert.Equal(template.RegionBeginMarker.MarkerText, copy.RegionBeginMarker.MarkerText);
    }

    [Fact]
    public void RcSlotRegion_AddSlotTag_UsesRegionLinePrefixByDefault()
    {
        var template = new RcTemplate();
        var region = template.AddSlotRegion("r", ">>");

        var tag = region.AddSlotTag("t");

        Assert.Equal(">>", tag.LinePrefix);
        Assert.Equal("t", tag.TagString);
    }

    [Fact]
    public void RcSlotRegion_GeneratedText_IsPrefixedByTagLinePrefix()
    {
        var template = new RcTemplate();
        var region = template.AddSlotRegion("r");

        var tag = region.AddSlotTag("t", "..");
        tag.SetGeneratedText("a" + Environment.NewLine + "b");

        Assert.Equal(
            new[] { "..a", "..b" },
            tag.GeneratedTextLines.ToArray()
        );
    }
}
