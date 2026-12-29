using System.Numerics;
using System.Text;
using TextComposerLib;

namespace TextComposerLib.Tests.Strings;

/// <summary>
/// Regression tests for StringBuilderExtensions complex-number formatting.
/// The Append/AppendLine extension overloads are invoked as static calls because
/// an applicable instance method (StringBuilder.Append(object)) would otherwise
/// take precedence over the extension method.
/// </summary>
public class StringBuilderExtensionsTests
{
    private static string Format(Complex c)
    {
        return StringBuilderExtensions.Append(new StringBuilder(), c).ToString();
    }

    private static string FormatWithLineBreak(Complex c)
    {
        return StringBuilderExtensions.AppendLine(new StringBuilder(), c).ToString();
    }

    [Fact]
    public void Append_Complex_BothParts()
    {
        Assert.Equal("1 + 2 i", Format(new Complex(1, 2)));
    }

    [Fact]
    public void Append_Complex_ImaginaryOnly()
    {
        Assert.Equal("2 i", Format(new Complex(0, 2)));
    }

    [Fact]
    public void Append_Complex_RealOnly()
    {
        Assert.Equal("3", Format(new Complex(3, 0)));
    }

    [Fact]
    public void Append_Complex_Zero()
    {
        Assert.Equal("0", Format(new Complex(0, 0)));
    }

    [Fact]
    public void Append_Complex_NegativeImaginary()
    {
        Assert.Equal("1 - 2 i", Format(new Complex(1, -2)));
    }

    [Fact]
    public void Append_Complex_NegativeRealAndImaginary()
    {
        Assert.Equal("-1.5 - 2.5 i", Format(new Complex(-1.5, -2.5)));
    }

    [Fact]
    public void Append_WithFormatString()
    {
        var sb = StringBuilderExtensions.Append(new StringBuilder(), new Complex(1.5, 2.5), "F1");

        Assert.Equal("1.5 + 2.5 i", sb.ToString());
    }

    [Fact]
    public void AppendComplexNumber_MatchesAppendExtension()
    {
        var sb1 = StringBuilderExtensions.Append(new StringBuilder(), new Complex(4, -5));
        var sb2 = new StringBuilder().AppendComplexNumber(4, -5);
        var sb3 = new StringBuilder().AppendComplexNumber(4, -5, "G");

        Assert.Equal("4 - 5 i", sb1.ToString());
        Assert.Equal(sb1.ToString(), sb2.ToString());
        Assert.Equal(sb1.ToString(), sb3.ToString());
    }

    [Fact]
    public void AppendLine_Complex_AppendsLineBreak()
    {
        // StringBuilder.AppendLine appends Environment.NewLine, which is
        // platform-dependent (\r\n on Windows, \n on Linux/macOS)
        Assert.Equal("1 + 2 i" + Environment.NewLine, FormatWithLineBreak(new Complex(1, 2)));
    }
}
