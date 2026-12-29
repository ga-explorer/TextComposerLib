using System.Text.RegularExpressions;

namespace TextComposerLib.Text.Region;

/// <summary>
/// This class represents a starting marker for a text line
/// </summary>
public sealed class RcLineMarker
{
    private string _markerText = string.Empty;

    //Null when the marker is not ready (IsReady is false); the null-forgiving
    //initializer keeps the public MarkerRegex property non-nullable
    private Regex _markerRegex = null!;


    /// <summary>
    /// The descriptive name of this marker
    /// </summary>
    public string MarkerName { get; private set; }

    /// <summary>
    /// Get or set the marker parts that should be separated by spaces
    /// </summary>
    public string MarkerText
    {
        get => _markerText;
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                Reset();
                return;
            }

            var markerTextParts = 
                value
                    .ToLower()
                    .Trim()
                    .Split(new []{' '}, StringSplitOptions.RemoveEmptyEntries);

            if (markerTextParts.Length <= 0)
            {
                Reset();
                return;
            }

            _markerText = markerTextParts.Concatenate(" ");

            _markerRegex = new Regex(
                markerTextParts.Select(Regex.Escape).Concatenate(@"\s*", @"^\s*", @"\s?")
            );
        }
    }

    /// <summary>
    /// The Regex object of this marker
    /// </summary>
    internal Regex MarkerRegex => _markerRegex;

    /// <summary>
    /// True if this marker contains useful information
    /// </summary>
    public bool IsReady => _markerRegex != null;


    internal RcLineMarker(string markerName)
    {
        MarkerName = markerName;
        Reset();
    }


    /// <summary>
    /// Clear marker text
    /// </summary>
    public void Reset()
    {
        _markerText = string.Empty;
        _markerRegex = null!;
    }

    /// <summary>
    /// Get the marker text of this line marker
    /// </summary>
    /// <returns>The marker text</returns>
    public override string ToString()
    {
        return _markerText;
    }
}