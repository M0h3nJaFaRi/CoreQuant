using System.Text.RegularExpressions;

namespace Common.Framework.Extentions.Strings;
public static partial class StringExtensions
{
    /// <summary>
    /// Removes script elements from the specified HTML string.
    /// </summary>
    /// <param name="value">The input HTML.</param>
    /// <returns>The HTML string with matching script elements removed.</returns>
    /// <remarks>
    /// This method is not a complete HTML sanitizer.
    /// Use a dedicated HTML sanitization library for untrusted HTML.
    /// </remarks>
    public static string SanitizeHtml(this string value)
    {
        if (value.IsEmpty())
            return value;

        return Regex.Replace(value, @"<script[^>]*>[\s\S]*?</script>", "", RegexOptions.IgnoreCase)
                    .Replace("<", "<")
                    .Replace(">", ">");
    }

    /// <summary>
    /// Masks the middle portion of a string while preserving the specified leading and trailing characters.
    /// </summary>
    /// <param name="value">The value to mask.</param>
    /// <param name="unmaskedStart">The number of leading characters to preserve.</param>
    /// <param name="unmaskedEnd">The number of trailing characters to preserve.</param>
    /// <returns>The masked value.</returns>
    public static string? Mask(this string value, int unmaskedStart = 4, int unmaskedEnd = 3)
    {
        if (value.IsEmpty() || value.Length <= unmaskedStart + unmaskedEnd)
            return value?.MaskAll();

        var start = value.Substring(0, unmaskedStart);
        var end = value.Substring(value.Length - unmaskedEnd);

        var masked = "*".Repeat(
            value.Length - unmaskedStart - unmaskedEnd);

        return start + masked + end;
    }

    /// <summary>
    /// Replaces every character in the string with an asterisk.
    /// </summary>
    /// <param name="value">The value to mask.</param>
    /// <returns>A string of asterisks with the same length.</returns>
    public static string? MaskAll(this string value) => value?.Any() == true ? "*".Repeat(value.Length) : value;
}