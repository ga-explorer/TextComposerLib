using System.Globalization;
using TextComposerLib.Structures;

namespace TextComposerLib.Tests.Structures;

/// <summary>
/// Validation tests for <see cref="IntegerSequenceGenerator"/>: counter reset
/// semantics and culture-invariant formatted ID output.
/// </summary>
public class SequenceGeneratorTests
{
    [Fact]
    public void ResetCounter_ReturnsToConfiguredInitialValue()
    {
        var gen = new IntegerSequenceGenerator(100, 5);

        Assert.Equal(100, gen.GetNewCountId());
        Assert.Equal(105, gen.GetNewCountId());

        gen.ResetCounter();

        Assert.Equal(100, gen.NextCountValue);
        Assert.Equal(100, gen.GetNewCountId());
    }

    [Fact]
    public void ResetCounter_ParameterlessCtor_ResetsToZero()
    {
        var gen = new IntegerSequenceGenerator();

        gen.GetNewCountId();
        gen.GetNewCountId();

        gen.ResetCounter();

        Assert.Equal(0, gen.NextCountValue);
    }

    [Fact]
    public void ResetCounter_ExplicitValue_ResetsToGivenValue()
    {
        var gen = new IntegerSequenceGenerator(100, 5);

        gen.ResetCounter(7);

        Assert.Equal(7, gen.NextCountValue);
        Assert.Equal(7, gen.GetNewCountId());
    }

    [Fact]
    public void ResetCounter_TemplateCtor_ResetsToZeroAndReusesTemplate()
    {
        var gen = new IntegerSequenceGenerator("id-#", "#", "");

        Assert.Equal("id-0", gen.GetNewStringId());
        Assert.Equal("id-1", gen.GetNewStringId());

        gen.ResetCounter();

        Assert.Equal("id-0", gen.GetNewStringId());
    }

    [Fact]
    public void GetNewStringId_FormattedCount_IsCultureInvariant()
    {
        var originalCulture = CultureInfo.CurrentCulture;
        try
        {
            //de-DE uses '.' as the digit-group separator; the invariant culture uses ','
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");

            var gen = new IntegerSequenceGenerator(1234566, 1)
            {
                StringIdCountFomatting = "###,###"
            };

            Assert.Equal("item1,234,566", gen.GetNewStringId("item"));
            Assert.Equal("1,234,567", gen.GetNewStringId());
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }
}
