using System.Text;
using TextComposerLib.Text.Structured;

namespace TextComposerLib.Text;

/// <summary>
/// Text composition utilities: concatenating sequences of texts and items with
/// separators and affixes, and prefixing, suffixing, or mapping the lines and
/// items of texts
/// </summary>
public static class TextUtils
{
    /// <summary>
    /// Concatenate the given texts with no separator, for example a, b, c produce "abc"
    /// </summary>
    /// <param name="items">The texts to concatenate</param>
    /// <returns>The concatenated text</returns>
    public static string Concatenate(params string[] items)
    {
        var s = new StringBuilder();

        foreach (var item in items)
            s.Append(item);

        return s.ToString();
    }
        
    /// <summary>
    /// Concatenate the string representations of the given items with no separator
    /// </summary>
    /// <param name="items">The items to concatenate</param>
    /// <returns>The concatenated text</returns>
    public static string Concatenate<T>(params T[] items)
    {
        var s = new StringBuilder();

        foreach (var item in items)
            s.Append(item);

        return s.ToString();
    }

    /// <summary>
    /// Concatenate the given texts with no separator
    /// </summary>
    /// <param name="items">The texts to concatenate</param>
    /// <returns>The concatenated text</returns>
    public static string Concatenate(this IEnumerable<string> items)
    {
        var s = new StringBuilder();

        foreach (var item in items)
            s.Append(item);

        return s.ToString();
    }

    /// <summary>
    /// Concatenate the given items, each rendered as prefix + text + suffix, with no separator
    /// </summary>
    /// <param name="items">The items to concatenate</param>
    /// <returns>The concatenated text</returns>
    public static string Concatenate(this IEnumerable<StructuredTextItem> items)
    {
        var s = new StringBuilder();

        foreach (var item in items)
            s.Append(item.Prefix).Append(item.Text).Append(item.Suffix);

        return s.ToString();
    }

    /// <summary>
    /// Concatenate the string representations of the given items with no separator
    /// </summary>
    /// <param name="items">The items to concatenate</param>
    /// <returns>The concatenated text</returns>
    public static string Concatenate<T>(this IEnumerable<T> items)
    {
        var s = new StringBuilder();

        foreach (var item in items)
            s.Append(item);

        return s.ToString();
    }

    /// <summary>
    /// Concatenate the given texts inserting the separator between each two consecutive texts; for example a, b, c with separator ", " produce "a, b, c"
    /// </summary>
    /// <param name="items">The texts to concatenate</param>
    /// <param name="separator">The text inserted between each two consecutive items; null is treated as an empty string</param>
    /// <returns>The concatenated text</returns>
    public static string Concatenate(this IEnumerable<string> items, string separator)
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
    /// Concatenate the given texts inserting the separator between items and starting a new line whenever the current line grows beyond the given maximum length
    /// </summary>
    /// <param name="items">The texts to concatenate</param>
    /// <param name="separator">The text inserted between each two consecutive items</param>
    /// <param name="maxLineLength">The maximum length of each output line</param>
    /// <returns>The concatenated multi-line text</returns>
    public static string Concatenate(this IEnumerable<string> items, string separator, int maxLineLength)
    {
        var s = new StringBuilder();

        var itemSeparator = separator ?? string.Empty;

        var lineLength = 0;
        var flag = false;
        foreach (var item in items)
        {
            if (flag)
            {
                s.Append(itemSeparator);
                lineLength += itemSeparator.Length;
            }
            else
                flag = true;

            if (lineLength > maxLineLength)
            {
                lineLength = 0;
                s.AppendLine();
            }

            s.Append(item);

            lineLength += item.Length;
        }

        return s.ToString();
    }

    /// <summary>
    /// Concatenate the given items, each rendered as prefix + text + suffix, inserting the separator between each two consecutive items
    /// </summary>
    /// <param name="items">The items to concatenate</param>
    /// <param name="separator">The text inserted between each two consecutive items</param>
    /// <returns>The concatenated text</returns>
    public static string Concatenate(this IEnumerable<StructuredTextItem> items, string separator)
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

            s.Append(item.Prefix).Append(item.Text).Append(item.Suffix);
        }

        return s.ToString();
    }

    /// <summary>
    /// Concatenate the string representations of the given items inserting the separator between each two consecutive items
    /// </summary>
    /// <param name="items">The items to concatenate</param>
    /// <param name="separator">The text inserted between each two consecutive items</param>
    /// <returns>The concatenated text</returns>
    public static string Concatenate<T>(this IEnumerable<T> items, string separator)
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
    /// Concatenate the given texts inserting the separator between items and surrounding the whole result with the final prefix and suffix; for example a, b with separator ", " and affixes "(" and ")" produce "(a, b)"
    /// </summary>
    /// <param name="items">The texts to concatenate</param>
    /// <param name="separator">The text inserted between each two consecutive items</param>
    /// <param name="finalPrefix">The text inserted once before the result</param>
    /// <param name="finalSuffix">The text inserted once after the result</param>
    /// <returns>The concatenated text</returns>
    public static string Concatenate(this IEnumerable<string> items, string separator, string finalPrefix, string finalSuffix)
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
    /// Concatenate the given items, each rendered as prefix + text + suffix, inserting the separator between items and surrounding the whole result with the final prefix and suffix
    /// </summary>
    /// <param name="items">The items to concatenate</param>
    /// <param name="separator">The text inserted between each two consecutive items</param>
    /// <param name="finalPrefix">The text inserted once before the result</param>
    /// <param name="finalSuffix">The text inserted once after the result</param>
    /// <returns>The concatenated text</returns>
    public static string Concatenate(this IEnumerable<StructuredTextItem> items, string separator, string finalPrefix, string finalSuffix)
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

            s.Append(item.Prefix).Append(item.Text).Append(item.Suffix);
        }

        if (string.IsNullOrEmpty(finalSuffix) == false)
            s.Append(finalSuffix);

        return s.ToString();
    }

    /// <summary>
    /// Concatenate the string representations of the given items inserting the separator between items and surrounding the whole result with the final prefix and suffix
    /// </summary>
    /// <param name="items">The items to concatenate</param>
    /// <param name="separator">The text inserted between each two consecutive items</param>
    /// <param name="finalPrefix">The text inserted once before the result</param>
    /// <param name="finalSuffix">The text inserted once after the result</param>
    /// <returns>The concatenated text</returns>
    public static string Concatenate<T>(this IEnumerable<T> items, string separator, string finalPrefix, string finalSuffix)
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
    /// Concatenate the given texts wrapping each item with the item prefix/suffix, inserting the separator between items, and surrounding the whole result with the final prefix and suffix
    /// </summary>
    /// <param name="items">The texts to concatenate</param>
    /// <param name="separator">The text inserted between each two consecutive items</param>
    /// <param name="finalPrefix">The text inserted once before the result</param>
    /// <param name="finalSuffix">The text inserted once after the result</param>
    /// <param name="itemPrefix">The text inserted before each item</param>
    /// <param name="itemSuffix">The text inserted after each item</param>
    /// <returns>The concatenated text</returns>
    public static string Concatenate(this IEnumerable<string> items, string separator, string finalPrefix, string finalSuffix, string itemPrefix, string itemSuffix)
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

    /// <summary>
    /// Concatenate the string representations of the given items wrapping each item with the item prefix/suffix, inserting the separator between items, and surrounding the whole result with the final prefix and suffix
    /// </summary>
    /// <param name="items">The items to concatenate</param>
    /// <param name="separator">The text inserted between each two consecutive items</param>
    /// <param name="finalPrefix">The text inserted once before the result</param>
    /// <param name="finalSuffix">The text inserted once after the result</param>
    /// <param name="itemPrefix">The text inserted before each item</param>
    /// <param name="itemSuffix">The text inserted after each item</param>
    /// <returns>The concatenated text</returns>
    public static string Concatenate<T>(this IEnumerable<T> items, string separator, string finalPrefix, string finalSuffix, string itemPrefix, string itemSuffix)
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


    /// <summary>
    /// Join each text of the first sequence with the text at the same position of the second sequence
    /// </summary>
    /// <param name="first">The first sequence of texts</param>
    /// <param name="second">The second sequence of texts</param>
    /// <returns>The joined texts</returns>
    public static IEnumerable<string> JoinPairs(this IEnumerable<string> first, IEnumerable<string> second)
    {
        var text = new StringBuilder();

        return
            first.Zip(
                second,
                (f, s) =>
                    text
                        .Clear()
                        .Append(f)
                        .Append(s)
                        .ToString()
            );
    }

    /// <summary>
    /// Join each text of the first sequence with the text at the same position of the second sequence, separating the two with the given separator
    /// </summary>
    /// <param name="first">The first sequence of texts</param>
    /// <param name="second">The second sequence of texts</param>
    /// <param name="separator">The text inserted between the two joined texts</param>
    /// <returns>The joined texts</returns>
    public static IEnumerable<string> JoinPairs(this IEnumerable<string> first, IEnumerable<string> second, string separator)
    {
        var text = new StringBuilder();

        return 
            first.Zip(
                second, 
                (f, s) => 
                    text
                        .Clear()
                        .Append(f)
                        .Append(separator)
                        .Append(s)
                        .ToString()
            );
    }

    /// <summary>
    /// Join each text of the first sequence with the text at the same position of the second sequence, separating the two with the given separator and surrounding the result with the given prefix and suffix
    /// </summary>
    /// <param name="first">The first sequence of texts</param>
    /// <param name="second">The second sequence of texts</param>
    /// <param name="separator">The text inserted between the two joined texts</param>
    /// <param name="prefix">The text inserted before each joined text</param>
    /// <param name="suffix">The text inserted after each joined text</param>
    /// <returns>The joined texts</returns>
    public static IEnumerable<string> JoinPairs(this IEnumerable<string> first, IEnumerable<string> second, string separator, string prefix, string suffix)
    {
        var text = new StringBuilder();

        return
            first.Zip(
                second,
                (f, s) =>
                    text
                        .Clear()
                        .Append(prefix)
                        .Append(f)
                        .Append(separator)
                        .Append(s)
                        .Append(suffix)
                        .ToString()
            );
    }


    /// <summary>
    /// Prefix each line of the given text with the given prefix text, keeping the line breaks
    /// </summary>
    /// <param name="text">The multi-line text</param>
    /// <param name="prefixText">The text inserted before each line</param>
    /// <returns>The prefixed text</returns>
    public static string PrefixTextLines(this string text, string prefixText)
    {
        var textLines = text.SplitLines();

        var s = new StringBuilder();

        var flag = false;
        foreach (var line in textLines)
        {
            if (flag)
                s.AppendLine();
            else
                flag = true;

            s.Append(prefixText).Append(line);
        }

        return s.ToString();
    }

    /// <summary>
    /// Prefix each line of the given text with the given prefix character, keeping the line breaks
    /// </summary>
    /// <param name="text">The multi-line text</param>
    /// <param name="prefixChar">The character inserted before each line</param>
    /// <returns>The prefixed text</returns>
    public static string PrefixTextLines(this string text, char prefixChar)
    {
        var textLines = text.SplitLines();

        var s = new StringBuilder();

        var flag = false;
        foreach (var line in textLines)
        {
            if (flag)
                s.AppendLine();
            else
                flag = true;

            s.Append(prefixChar).Append(line);
        }

        return s.ToString();
    }

    /// <summary>
    /// Suffix each line of the given text with the given suffix text, keeping the line breaks
    /// </summary>
    /// <param name="text">The multi-line text</param>
    /// <param name="suffixText">The text inserted after each line</param>
    /// <returns>The suffixed text</returns>
    public static string SuffixTextLines(this string text, string suffixText)
    {
        var textLines = text.SplitLines();

        var s = new StringBuilder();

        var flag = false;
        foreach (var line in textLines)
        {
            if (flag)
                s.AppendLine();
            else
                flag = true;

            s.Append(line).Append(suffixText);
        }

        return s.ToString();
    }

    /// <summary>
    /// Suffix each line of the given text with the given suffix character, keeping the line breaks
    /// </summary>
    /// <param name="text">The multi-line text</param>
    /// <param name="suffixChar">The character inserted after each line</param>
    /// <returns>The suffixed text</returns>
    public static string SuffixTextLines(this string text, char suffixChar)
    {
        var textLines = text.SplitLines();

        var s = new StringBuilder();

        var flag = false;
        foreach (var line in textLines)
        {
            if (flag)
                s.AppendLine();
            else
                flag = true;

            s.Append(line).Append(suffixChar);
        }

        return s.ToString();
    }

    /// <summary>
    /// Wrap each line of the given text with the given prefix and suffix texts, keeping the line breaks
    /// </summary>
    /// <param name="text">The multi-line text</param>
    /// <param name="prefixText">The text inserted before each line</param>
    /// <param name="suffixText">The text inserted after each line</param>
    /// <returns>The wrapped text</returns>
    public static string PrefixSuffixTextLines(this string text, string prefixText, string suffixText)
    {
        var textLines = text.SplitLines();

        var s = new StringBuilder();

        var flag = false;
        foreach (var line in textLines)
        {
            if (flag)
                s.AppendLine();
            else
                flag = true;

            s.Append(prefixText).Append(line).Append(suffixText);
        }

        return s.ToString();
    }

    /// <summary>
    /// Wrap each line of the given text with the given prefix and suffix characters, keeping the line breaks
    /// </summary>
    /// <param name="text">The multi-line text</param>
    /// <param name="prefixChar">The character inserted before each line</param>
    /// <param name="suffixChar">The character inserted after each line</param>
    /// <returns>The wrapped text</returns>
    public static string PrefixSuffixTextLines(this string text, char prefixChar, char suffixChar)
    {
        var textLines = text.SplitLines();

        var s = new StringBuilder();

        var flag = false;
        foreach (var line in textLines)
        {
            if (flag)
                s.AppendLine();
            else
                flag = true;

            s.Append(prefixChar).Append(line).Append(suffixChar);
        }

        return s.ToString();
    }

    /// <summary>
    /// Apply the given function to each line of the given text, keeping the line breaks
    /// </summary>
    /// <param name="text">The multi-line text</param>
    /// <param name="mapFunc">The function applied to each line</param>
    /// <returns>The mapped text</returns>
    public static string MapTextLines(this string text, Func<string, string> mapFunc)
    {
        var textLines = text.SplitLines();

        var s = new StringBuilder();

        var flag = false;
        foreach (var line in textLines)
        {
            if (flag)
                s.AppendLine();
            else
                flag = true;

            s.Append(mapFunc(line));
        }

        return s.ToString();
    }


    /// <summary>
    /// Prefix each of the given texts with the given prefix text
    /// </summary>
    /// <param name="textItems">The texts</param>
    /// <param name="prefixText">The text inserted before each item</param>
    /// <returns>The prefixed texts</returns>
    public static IEnumerable<string> PrefixTextItems(this IEnumerable<string> textItems, string prefixText)
    {
        var s = new StringBuilder();

        foreach (var text in textItems)
        {
            s.Clear();

            s.Append(prefixText).Append(text);

            yield return s.ToString();
        }
    }

    /// <summary>
    /// Prefix each of the given texts with the given prefix character
    /// </summary>
    /// <param name="textItems">The texts</param>
    /// <param name="prefixChar">The character inserted before each item</param>
    /// <returns>The prefixed texts</returns>
    public static IEnumerable<string> PrefixTextItems(this IEnumerable<string> textItems, char prefixChar)
    {
        var s = new StringBuilder();

        foreach (var text in textItems)
        {
            s.Clear();

            s.Append(prefixChar).Append(text);

            yield return s.ToString();
        }
    }

    /// <summary>
    /// Suffix each of the given texts with the given suffix text
    /// </summary>
    /// <param name="textItems">The texts</param>
    /// <param name="suffixText">The text inserted after each item</param>
    /// <returns>The suffixed texts</returns>
    public static IEnumerable<string> SuffixTextItems(this IEnumerable<string> textItems, string suffixText)
    {
        var s = new StringBuilder();

        foreach (var text in textItems)
        {
            s.Clear();

            s.Append(text).Append(suffixText);

            yield return s.ToString();
        }
    }

    /// <summary>
    /// Suffix each of the given texts with the given suffix character
    /// </summary>
    /// <param name="textItems">The texts</param>
    /// <param name="suffixChar">The character inserted after each item</param>
    /// <returns>The suffixed texts</returns>
    public static IEnumerable<string> SuffixTextItems(this IEnumerable<string> textItems, char suffixChar)
    {
        var s = new StringBuilder();

        foreach (var text in textItems)
        {
            s.Clear();

            s.Append(text).Append(suffixChar);

            yield return s.ToString();
        }
    }

    /// <summary>
    /// Wrap each of the given texts with the given prefix and suffix texts
    /// </summary>
    /// <param name="textItems">The texts</param>
    /// <param name="prefixText">The text inserted before each item</param>
    /// <param name="suffixText">The text inserted after each item</param>
    /// <returns>The wrapped texts</returns>
    public static IEnumerable<string> PrefixSuffixTextItems(this IEnumerable<string> textItems, string prefixText, string suffixText)
    {
        var s = new StringBuilder();

        foreach (var text in textItems)
        {
            s.Clear();

            s.Append(prefixText).Append(text).Append(suffixText);

            yield return s.ToString();
        }
    }

    /// <summary>
    /// Wrap each of the given texts with the given prefix character and suffix text
    /// </summary>
    /// <param name="textItems">The texts</param>
    /// <param name="prefixChar">The character inserted before each item</param>
    /// <param name="suffixChar">The text inserted after each item</param>
    /// <returns>The wrapped texts</returns>
    public static IEnumerable<string> PrefixSuffixTextItems(this IEnumerable<string> textItems, char prefixChar, string suffixChar)
    {
        var s = new StringBuilder();

        foreach (var text in textItems)
        {
            s.Clear();

            s.Append(prefixChar).Append(text).Append(suffixChar);

            yield return s.ToString();
        }
    }
}