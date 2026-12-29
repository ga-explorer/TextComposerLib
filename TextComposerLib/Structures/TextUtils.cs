using System.Text;

namespace TextComposerLib.Structures;

/// <summary>
/// Extension methods for concatenating sequences of strings with optional separators
/// and affixes.
/// </summary>
public static class TextUtils
{
    /// <summary>
    /// Concatenate the given items into a single string with no separator.
    /// </summary>
    /// <param name="items"></param>
    /// <returns></returns>
    public static string ConcatenateText(this IEnumerable<string> items)
    {
        var s = new StringBuilder();

        foreach (var item in items)
            s.Append(item);

        return s.ToString();
    }

    /// <summary>
    /// Concatenate the given items into a single string, placing the separator between
    /// consecutive items. A null separator is treated as the empty string.
    /// </summary>
    /// <param name="items"></param>
    /// <param name="separator"></param>
    /// <returns></returns>
    public static string ConcatenateText(this IEnumerable<string> items, string separator)
    {
        var s = new StringBuilder();

        var itemSeparator = separator ?? string.Empty;

        var flag = false;
        foreach (var item in items)
        {
            if (flag)
                s.Append(itemSeparator);
            else
                flag = true;

            s.Append(item);
        }

        return s.ToString();
    }

    /// <summary>
    /// Concatenate the given items into a single string with a separator between consecutive
    /// items, framed by a prefix before the first item and a suffix after the last item.
    /// Empty prefix/suffix and a null separator are ignored.
    /// </summary>
    /// <param name="items"></param>
    /// <param name="separator"></param>
    /// <param name="finalPrefix"></param>
    /// <param name="finalSuffix"></param>
    /// <returns></returns>
    public static string ConcatenateText(this IEnumerable<string> items, string separator, string finalPrefix, string finalSuffix)
    {
        var s = new StringBuilder();

        if (string.IsNullOrEmpty(finalPrefix) == false)
            s.Append(finalPrefix);

        var itemSeparator = separator ?? string.Empty;

        var flag = false;
        foreach (var item in items)
        {
            if (flag)
                s.Append(itemSeparator);
            else
                flag = true;

            s.Append(item);
        }

        if (string.IsNullOrEmpty(finalSuffix) == false)
            s.Append(finalSuffix);

        return s.ToString();
    }

    /// <summary>
    /// Concatenate the given items into a single string with a separator between consecutive
    /// items, framed by a prefix and suffix, where each item is additionally wrapped in an
    /// item prefix and item suffix. Empty affixes and a null separator are ignored.
    /// </summary>
    /// <param name="items"></param>
    /// <param name="separator"></param>
    /// <param name="finalPrefix"></param>
    /// <param name="finalSuffix"></param>
    /// <param name="itemPrefix"></param>
    /// <param name="itemSuffix"></param>
    /// <returns></returns>
    public static string ConcatenateText(this IEnumerable<string> items, string separator, string finalPrefix, string finalSuffix, string itemPrefix, string itemSuffix)
    {
        var s = new StringBuilder();

        if (string.IsNullOrEmpty(finalPrefix) == false)
            s.Append(finalPrefix);

        var itemSeparator = separator ?? string.Empty;

        var flag = false;
        foreach (var item in items)
        {
            if (flag)
                s.Append(itemSeparator);
            else
                flag = true;

            s.Append(itemPrefix).Append(item).Append(itemSuffix);
        }

        if (string.IsNullOrEmpty(finalSuffix) == false)
            s.Append(finalSuffix);

        return s.ToString();
    }
}