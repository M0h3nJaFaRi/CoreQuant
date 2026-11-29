using System.Text;
using System.Collections;
using System.Text.RegularExpressions;

namespace Common.Framework.Extentions.Strings;

/// <summary>
/// Provides extension methods for collections, encoding, and string joining.
/// </summary>
public static partial class StringExtensions
{
    /// <summary>
    /// Searches an ArrayList for a string value, ignoring case differences.
    /// </summary>
    public static int ArraySearch(this ArrayList array, string value)
    {
        if (array == null)
            return -1;

        for (var i = 0; i < array.Count; i++)
            if (string.Equals(array[i]?.ToString(), value, StringComparison.OrdinalIgnoreCase))
                return i;

        return -1;
    }

    /// <summary>
    /// Wraps a value in single quotes.
    /// </summary>
    public static string Apostrophe<T>(this T value) => $"'{value?.ToString()?.Replace("'", "''")}'";

    /// <summary>
    /// Determines whether the specified value exists in the collection.
    /// </summary>
    public static bool In<T>(this T value, params T[] values) => values != null && values.Contains(value);

    /// <summary>
    /// Returns a string containing the specified number of spaces.
    /// </summary>
    public static string Space(this int count) => new(' ', Math.Max(0, count));

    /// <summary>
    /// Encodes the string as a Base64 string using UTF-8.
    /// </summary>
    public static string EncodeToBase64(this string input) => Convert.ToBase64String(Encoding.UTF8.GetBytes(input ?? string.Empty));

    /// <summary>
    /// Decodes a Base64 string using UTF-8.
    /// </summary>
    public static string DecodeFromBase64(this string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        return Encoding.UTF8.GetString(Convert.FromBase64String(input));
    }

    /// <summary>
    /// Converts the string to its Base64 representation.
    /// </summary>
    public static string ToBase64String(this string input) => input.EncodeToBase64();

    /// <summary>
    /// Converts the string to a byte array using the specified encoding.
    /// </summary>
    public static byte[] GetBytes(this string input, Encoding encoding = null) => (encoding ?? Encoding.UTF8).GetBytes(input ?? string.Empty);

    /// <summary>
    /// Counts the words in the string.
    /// </summary>
    public static int WordsCount(this string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return 0;

        return Regex.Matches(input.Trim(), @"\S+").Count;
    }

    /// <summary>
    /// Replaces occurrences of a pattern using the specified regular expression options.
    /// </summary>
    public static string? Replace(this string input, string pattern, string replacement, RegexOptions options)
    {
        if (input == null)
            return null;

        return Regex.Replace(input, pattern, replacement, options);
    }

    /// <summary>
    /// Converts a delimited string into a list of integers.
    /// </summary>
    public static List<int> ToIntList(this string input, char separator = ',')
    {
        if (string.IsNullOrWhiteSpace(input))
            return [];

        return [.. input.Split(separator, StringSplitOptions.RemoveEmptyEntries)
                        .Select(value => value.Trim())
                        .Where(value => int.TryParse(value, out _))
                        .Select(int.Parse)];
    }

    /// <summary>
    /// Joins a collection of strings using the specified separator.
    /// </summary>
    public static string JoinWith(this IEnumerable<string> values, string separator) => string.Join(separator, values ?? []);

    /// <summary>
    /// Joins a collection of values using the specified separator.
    /// </summary>
    public static string JoinWith<T>(this IEnumerable<T> values, string separator) => string.Join(separator, values ?? []);
}