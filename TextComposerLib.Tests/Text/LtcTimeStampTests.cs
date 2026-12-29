using System.Globalization;
using TextComposerLib.Text.Linear.LineHeader;

namespace TextComposerLib.Tests.Text.Linear;

/// <summary>
/// Validation tests for <see cref="LtcTimeStamp"/>: the rendered time stamp format
/// must not depend on the current culture.
/// </summary>
public class LtcTimeStampTests
{
    [Fact]
    public void GetHeaderText_CustomFormat_IsCultureInvariant()
    {
        var header = new LtcTimeStamp("yyyy-MM-dd HH:mm:ss");

        var previousCulture = CultureInfo.CurrentCulture;

        try
        {
            //de-DE uses '.' as the date separator and different AM/PM rules, so a
            //culture-dependent format would not contain '-' separators
            CultureInfo.CurrentCulture = CultureInfo.CreateSpecificCulture("de-DE");

            var text = header.GetHeaderText();

            //4-digit year, '-' date separators, ':' time separators
            Assert.Matches(
                @"^\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}$",
                text
            );
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }

    [Fact]
    public void GetHeaderText_DefaultFormat_IsCultureInvariant()
    {
        var header = new LtcTimeStamp();

        var previousCulture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = CultureInfo.CreateSpecificCulture("de-DE");

            var text = header.GetHeaderText();

            //Default format "hh:mm:ss.fffffff": ':' time separator and '.' fraction
            //separator regardless of culture
            Assert.Matches(
                @"^\d{2}:\d{2}:\d{2}\.\d{7}$",
                text
            );
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }
}
