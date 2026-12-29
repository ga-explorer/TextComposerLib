using System.Globalization;

namespace TextComposerLib.Structures;

/// <summary>
/// A thread-unsafe generator of monotonically increasing integer identifiers, optionally
/// formatted as strings using a template with a count placeholder.
/// </summary>
public sealed class IntegerSequenceGenerator
{
    private readonly int _initialValue;

    private int _increment = 1;

    /// <summary>
    /// The template used by <see cref="GetNewStringId()"/>, containing the
    /// <see cref="StringIdCountPlaceholder"/> to be replaced by the formatted count.
    /// </summary>
    public string StringIdTemplate = "#";

    /// <summary>
    /// The placeholder inside <see cref="StringIdTemplate"/> that is replaced by the
    /// formatted count when generating string IDs.
    /// </summary>
    public string StringIdCountPlaceholder = "#";

    /// <summary>
    /// The .NET numeric format string applied (using the invariant culture) to the count
    /// when generating string IDs; an empty string means no formatting.
    /// </summary>
    public string StringIdCountFomatting = "";


    /// <summary>
    /// The next value returned by <see cref="GetNewCountId"/>.
    /// </summary>
    public int NextCountValue { get; private set; }

    /// <summary>
    /// The amount added to <see cref="NextCountValue"/> after each generated ID.
    /// </summary>
    public int IncrementValue => _increment;


    /// <summary>
    /// Create a generator starting at 0 with an increment of 1.
    /// </summary>
    public IntegerSequenceGenerator()
    {
        _initialValue = 0;
    }

    /// <summary>
    /// Create a generator with the given initial value and increment.
    /// </summary>
    /// <param name="initialValue">The first generated count value.</param>
    /// <param name="increment">The amount added after each generated value.</param>
    public IntegerSequenceGenerator(int initialValue, int increment)
    {
        _initialValue = initialValue;
        NextCountValue = initialValue;
        _increment = increment;
    }

    /// <summary>
    /// Create a generator with the given string-ID template, count placeholder, and
    /// count formatting; counting starts at 0 with an increment of 1.
    /// </summary>
    /// <param name="template"></param>
    /// <param name="templatePlaceholder"></param>
    /// <param name="integerFormatting"></param>
    public IntegerSequenceGenerator(string template, string templatePlaceholder, string integerFormatting)
    {
        _initialValue = 0;

        SetStringIdTemplate(template, templatePlaceholder, integerFormatting);
    }

    /// <summary>
    /// Return the current count value and advance the counter by the increment.
    /// </summary>
    /// <returns>The count value before advancing.</returns>
    public int GetNewCountId()
    {
        var value = NextCountValue;
        NextCountValue += _increment;
        return value;
    }

    /// <summary>
    /// Generate a new string ID from the given prefix followed by the formatted new count value.
    /// The count value is formatted using the invariant culture.
    /// </summary>
    /// <param name="prefix"></param>
    /// <returns></returns>
    public string GetNewStringId(string prefix)
    {
        var newCount = GetNewCountId();

        var newCountStr = (StringIdCountFomatting == "")
            ? newCount.ToString(CultureInfo.InvariantCulture)
            : newCount.ToString(StringIdCountFomatting, CultureInfo.InvariantCulture);

        return prefix + newCountStr;
    }

    /// <summary>
    /// Generate a new string ID by replacing the count placeholder inside
    /// <see cref="StringIdTemplate"/> with the formatted new count value.
    /// The count value is formatted using the invariant culture.
    /// </summary>
    /// <returns></returns>
    public string GetNewStringId()
    {
        var newCount = GetNewCountId();

        var newCountStr = (StringIdCountFomatting == "")
            ? newCount.ToString(CultureInfo.InvariantCulture)
            : newCount.ToString(StringIdCountFomatting, CultureInfo.InvariantCulture);

        return StringIdTemplate.Replace(StringIdCountPlaceholder, newCountStr);
    }

    /// <summary>
    /// Reset the counter to the initial value this generator was created with.
    /// </summary>
    public void ResetCounter()
    {
        NextCountValue = _initialValue;
    }

    /// <summary>
    /// Reset the counter to the given value.
    /// </summary>
    /// <param name="value"></param>
    public void ResetCounter(int value)
    {
        NextCountValue = value;
    }

    /// <summary>
    /// Change the increment added to the counter after each generated value.
    /// </summary>
    /// <param name="value"></param>
    public void SetIncrement(int value)
    {
        _increment = value;
    }

    /// <summary>
    /// Set the string-ID template, count placeholder, and count formatting used by
    /// <see cref="GetNewStringId()"/>.
    /// </summary>
    /// <param name="template"></param>
    /// <param name="templatePlaceholder"></param>
    /// <param name="integerFormatting"></param>
    public void SetStringIdTemplate(string template, string templatePlaceholder, string integerFormatting)
    {
        StringIdTemplate = template;
        StringIdCountPlaceholder = templatePlaceholder;
        StringIdCountFomatting = integerFormatting;
    }
}