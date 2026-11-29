using System.Globalization;
using System.Text.RegularExpressions;

namespace Common.Framework.Extentions.Strings;

/// <summary>
/// Provides extension methods for numeric conversion and normalization.
/// </summary>
public static partial class StringExtensions
{
    /// <summary>
    /// Converts an integer string to its hexadecimal representation.
    /// </summary>
    public static string ToHex(this string input) => Convert.ToInt32(input).ToString("X");

    /// <summary>
    /// Converts the string to a decimal value.
    /// </summary>
    public static decimal ToDecimal(this string input, decimal defaultValue = 0) => decimal.TryParse(input, out var result) ? result : defaultValue;

    /// <summary>
    /// Converts the string to a double value.
    /// </summary>
    public static double ToDouble(this string input, double defaultValue = 0) => double.TryParse(input, out var result) ? result : defaultValue;

    /// <summary>
    /// Converts the string to a long value.
    /// </summary>
    public static long ToLong(this string input, long defaultValue = 0) => long.TryParse(input, out var result) ? result : defaultValue;

    /// <summary>
    /// Converts the string to an integer value.
    /// </summary>
    public static int ToInt(this string input, int defaultValue = 0) => int.TryParse(input, out var result) ? result : defaultValue;

    /// <summary>
    /// Removes non-numeric characters and converts the result to an integer.
    /// </summary>
    public static int CleanAsInt(this string input, int defaultValue = 0)
    {
        if (string.IsNullOrWhiteSpace(input))
            return defaultValue;

        var cleaned = Regex.Replace(input, @"[^\d]", string.Empty);

        return cleaned.ToInt(0);
    }

    /// <summary>
    /// Removes characters other than digits and commas, then converts the result to decimal.
    /// </summary>
    public static decimal CleanAsDecimal(this string input, decimal defaultValue = 0)
    {
        if (string.IsNullOrWhiteSpace(input))
            return defaultValue;

        var cleaned = Regex.Replace(input, @"[^\d,]", string.Empty);

        return cleaned.ToDecimal(defaultValue);
    }

    /// <summary>
    /// Removes non-numeric characters from the string.
    /// </summary>
    public static string CleanAsString(this string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return input;

        return Regex.Replace(input, @"[^\d]", string.Empty);
    }

    /// <summary>
    /// Extracts numeric characters from the string and converts them to a double value.
    /// </summary>
    public static double Val(this string input)
    {
        if (string.IsNullOrEmpty(input))
            return 0;

        var numericValue = new string([.. input.Where(c => char.IsDigit(c) || c == '.' || c == '-')]);

        return double.TryParse(numericValue, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) ? result : 0;
    }
}