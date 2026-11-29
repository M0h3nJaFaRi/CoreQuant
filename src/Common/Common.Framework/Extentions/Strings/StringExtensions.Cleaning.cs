using System.Text;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Common.Framework.Extentions.Strings;
public static partial class StringExtensions
{
    /// <summary>
    /// Truncates the string to the specified maximum length and appends an ellipsis.
    /// </summary>
    /// <param name="text">The input string.</param>
    /// <param name="maxLength">The maximum number of characters to retain.</param>
    /// <returns>The truncated string, or an empty string when the input is empty or the length is invalid.</returns>
    public static string TruncateMore(this string text, int maxLength)
    {
        if (string.IsNullOrEmpty(text) || maxLength <= 0)
            return string.Empty;

        if (text.Length <= maxLength)
            return text;

        return string.Concat(text.AsSpan(0, maxLength), "...");
    }

    /// <summary>
    /// Truncates the string to the specified maximum number of words.
    /// </summary>
    /// <param name="text">The input string.</param>
    /// <param name="maxWords">The maximum number of words to retain.</param>
    /// <returns>The truncated string, or an empty string when the input is empty or the word count is invalid.</returns>
    public static string TruncateWords(this string text, int maxWords)
    {
        if (string.IsNullOrEmpty(text) || maxWords <= 0)
            return string.Empty;

        var words = text.Split([' '], StringSplitOptions.RemoveEmptyEntries);

        if (words.Length <= maxWords)
            return text;

        return string.Join(" ", words.Take(maxWords)) + "...";
    }

    /// <summary>
    /// Removes spaces, tabs, line feeds, and carriage returns from the string.
    /// </summary>
    /// <param name="value">The input string.</param>
    /// <returns>The string without the specified whitespace characters, or null when the input is null.</returns>
    public static string? RemoveWhitespace(this string value)
    {
        return value?.Replace(" ", "")
                     .Replace("\t", "")
                     .Replace("\n", "")
                     .Replace("\r", "");
    }

    /// <summary>
    /// Replaces consecutive whitespace characters with a single space and trims the result.
    /// </summary>
    /// <param name="value">The input string.</param>
    /// <returns>The normalized string, or the original value when it is null, empty, or whitespace.</returns>
    public static string CleanSpaces(this string value)
    {
        if (value.IsEmpty())
            return value;

        return Regex.Replace(value, @"\s+", " ").Trim();
    }

    /// <summary>
    /// Removes Unicode diacritical marks from the string.
    /// </summary>
    /// <param name="value">The input string.</param>
    /// <returns>The normalized string without non-spacing marks.</returns>
    public static string RemoveDiacritics(this string value)
    {
        if (value.IsEmpty())
            return value;

        var normalized = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder();

        foreach (var character in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(character);

            if (category != UnicodeCategory.NonSpacingMark)
                builder.Append(character);
        }

        return builder
            .ToString()
            .Normalize(NormalizationForm.FormC);
    }

    /// <summary>
    /// Removes forward and backward slash characters from the string.
    /// </summary>
    /// <param name="input">The input string.</param>
    /// <returns>The string without slash characters, or an empty string when the input is null or empty.</returns>
    public static string RemoveSlashes(this string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        return input.Replace("/", "")
                    .Replace("\\", "");
    }
}