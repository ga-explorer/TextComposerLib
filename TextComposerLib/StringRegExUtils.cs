using System.Collections.Concurrent;
using System.Text.RegularExpressions;

namespace TextComposerLib;

/// <summary>
/// Extension methods for regular-expression based string replacement and removal.
/// </summary>
public static class StringRegExUtils
{
    /// <summary>
    /// A cache of compiled regular expressions keyed by the pattern and its options,
    /// so repeated calls with the same pattern reuse the compiled <see cref="Regex"/>.
    /// </summary>
    private static readonly ConcurrentDictionary<string, Regex> CompiledRegexCache =
        new ConcurrentDictionary<string, Regex>();

    private static Regex GetCompiledRegex(string regExString, RegexOptions options)
    {
        var cacheKey = ((int)options).ToString() + ":" + regExString;

        return CompiledRegexCache.GetOrAdd(
            cacheKey,
            _ => new Regex(regExString, options)
        );
    }

    /// <summary>
    /// Remove all substrings of this string that match the given regular expression.
    /// </summary>
    /// <param name="inputString">The input text.</param>
    /// <param name="regExString">The regular expression pattern.</param>
    /// <param name="options">Optional regular expression options.</param>
    /// <returns>The input text with all matches removed.</returns>
    public static string RegExRemoveAll(this string inputString, string regExString, RegexOptions options = RegexOptions.None)
    {
        return inputString.RegExReplaceAll(
            regExString,
            string.Empty,
            options
        );
    }

    /// <summary>
    /// Replace all substrings of this string that match the given regular expression with a
    /// fixed replacement string.
    /// </summary>
    /// <param name="inputString">The input text.</param>
    /// <param name="regExString">The regular expression pattern.</param>
    /// <param name="replaceString">The replacement text.</param>
    /// <param name="options">Optional regular expression options.</param>
    /// <returns>The input text with all matches replaced.</returns>
    public static string RegExReplaceAll(this string inputString, string regExString, string replaceString, RegexOptions options = RegexOptions.None)
    {
        return GetCompiledRegex(regExString, options).Replace(
            inputString,
            replaceString
        );
    }

    /// <summary>
    /// Replace all substrings of this string that match the given regular expression using a
    /// function that computes the replacement text from each matched substring.
    /// </summary>
    /// <param name="inputString">The input text.</param>
    /// <param name="regExString">The regular expression pattern.</param>
    /// <param name="replaceStringFunc">A function mapping each matched text to its replacement.</param>
    /// <param name="options">Optional regular expression options.</param>
    /// <returns>The input text with all matches replaced.</returns>
    public static string RegExReplaceAll(this string inputString, string regExString, Func<string, string> replaceStringFunc, RegexOptions options = RegexOptions.None)
    {
        string MatchEvalFunc(Match match)
        {
            return replaceStringFunc(match.Value);
        }

        return GetCompiledRegex(regExString, options).Replace(
            inputString,
            new MatchEvaluator(MatchEvalFunc)
        );
    }
}