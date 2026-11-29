using System.Globalization;
using System.Text.RegularExpressions;

namespace Common.Framework.Extentions.Strings;

/// <summary>
/// Provides extension methods for string casing and formatting.
/// </summary>
public static partial class StringExtensions
{
    /// <summary>
    /// Converts the first character of the string to uppercase.
    /// </summary>
    public static string FirstCharToUpper(this string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        return char.ToUpper(input[0]) + input.Substring(1);
    }

    /// <summary>
    /// Converts the string to title case.
    /// </summary>
    public static string ToTitleCase(this string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(input);
    }

    /// <summary>
    /// Validates a 24-character hexadecimal string or generates a new one.
    /// </summary>
    public static string ValidateOrGenerateHex24(this string input)
    {
        if (!string.IsNullOrWhiteSpace(input) && Regex.IsMatch(input, @"\A\b[0-9a-fA-F]{24}\b\Z"))
            return input;

        return Guid.NewGuid().ToString("N").Substring(0, 24);
    }

    /// <summary>
    /// Trims all specified characters from both ends of the string.
    /// </summary>
    public static string? TrimAll(this string input, params char[] trimChars) => input?.Trim(trimChars);

    /// <summary>
    /// Trims all specified characters from the beginning of the string.
    /// </summary>
    public static string? TrimStartAll(this string input, params char[] trimChars) => input?.TrimStart(trimChars);

    /// <summary>
    /// Trims all specified characters from the end of the string.
    /// </summary>
    public static string? TrimEndAll(this string input, params char[] trimChars) => input?.TrimEnd(trimChars);

    /// <summary>
    /// Compares two strings without considering case differences.
    /// </summary>
    public static bool EqualsIgnoreCase(this string input, string value) => string.Equals(input, value, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Compares two strings using invariant culture rules.
    /// </summary>
    public static bool EqualsInvariant(this string input, string value) => string.Equals(input, value, StringComparison.InvariantCulture);
}