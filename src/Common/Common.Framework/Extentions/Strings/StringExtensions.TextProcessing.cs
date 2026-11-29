using System.Text.RegularExpressions;

namespace Common.Framework.Extentions.Strings;
public static partial class StringExtensions
{
    /// <summary>
    /// Truncates the string to the specified maximum length and appends the provided suffix.
    /// </summary>
    /// <param name="value">The input string.</param>
    /// <param name="maxLength">The maximum number of characters to retain.</param>
    /// <param name="suffix">The suffix appended when truncation occurs.</param>
    /// <returns>The original string or its truncated version with the suffix.</returns>
    public static string Truncate(this string value, int maxLength, string suffix = "...")
    {
        if (value.IsEmpty() || value.Length <= maxLength)
            return value;

        var trimmed = value.Substring(0, maxLength);
        return trimmed + suffix;
    }

    /// <summary>
    /// Converts the string into a URL-friendly slug.
    /// </summary>
    /// <param name="value">The input string.</param>
    /// <returns>A lowercase slug containing letters, digits, and hyphens.</returns>
    public static string ToSlug(this string value)
    {
        if (value.IsEmpty())
            return value;

        value = value.RemoveDiacritics()
                     .ToLowerInvariant()
                     .CleanSpaces()
                     .Replace(" ", "-")
                     .Replace("--", "-");

        value = Regex.Replace(value, @"[^a-z0-9\-]", "");

        return value.Trim('-');
    }

    /// <summary>
    /// Counts the number of whitespace-separated words in the string.
    /// </summary>
    /// <param name="value">The input string.</param>
    /// <returns>The number of words, or zero when the input is empty.</returns>
    public static int WordCount(this string value)
    {
        if (value.IsEmpty())
            return 0;

        return Regex.Matches(value.Trim(), @"\S+").Count;
    }

    /// <summary>
    /// Repeats the specified string a given number of times.
    /// </summary>
    /// <param name="value">The string to repeat.</param>
    /// <param name="count">The number of repetitions.</param>
    /// <returns>The repeated string, or an empty string when the input is empty or the count is invalid.</returns>
    public static string Repeat(this string value, int count)
    {
        if (value.IsEmpty() || count <= 0)
            return string.Empty;

        return string.Concat(Enumerable.Repeat(value, count));
    }

    /// <summary>
    /// Gets the number of UTF-16 code units in the specified string.
    /// </summary>
    /// <param name="text">The input string.</param>
    /// <returns>The string length, or zero when the input is null or empty.</returns>
    public static int GetCharacterCount(string text)
    {
        return string.IsNullOrEmpty(text) ? 0 : text.Length;
    }

    /// <summary>
    /// Estimates the reading time based on a rate of 200 characters per minute.
    /// </summary>
    /// <param name="text">The input text.</param>
    /// <returns>The estimated reading time in minutes and seconds.</returns>
    public static string CalculateReadTime(this string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return "0:00";

        int textLength = text.Length;
        double rawMinutes = (double)textLength / 200;

        int minutes = (int)rawMinutes;
        int seconds = (int)Math.Round((rawMinutes - minutes) * 60);

        return $"{minutes}:{seconds:D2}";
    }

    /// <summary>
    /// Reverses the characters in the input string.
    /// </summary>
    /// <param name="source">The input string.</param>
    /// <returns>The reversed string, or the original value when it is null or empty.</returns>
    public static string Reverse(this string source)
    {
        if (string.IsNullOrEmpty(source))
            return source;

        return new string(source.Reverse().ToArray());
    }
}