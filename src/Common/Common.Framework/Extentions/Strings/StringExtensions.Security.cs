using System.Net;
using System.Text.RegularExpressions;

namespace Common.Framework.Extentions.Strings;
public static partial class StringExtensions
{
    /// <summary>
    /// Sanitizes untrusted HTML for safe display as text inside an HTML page.
    /// </summary>
    /// <param name="value">The input HTML.</param>
    /// <returns>A string with dangerous markup removed and the remainder HTML-encoded.</returns>
    /// <remarks>
    /// Removes common dangerous elements and inline event handlers, then HTML-encodes the remainder.
    /// For rich HTML that must preserve markup, use a dedicated HTML sanitization library.
    /// </remarks>
    public static string SanitizeHtml(this string value)
    {
        if (value.IsEmpty())
            return value;

        var withoutDangerousBlocks = DangerousHtmlBlockRegex().Replace(value, string.Empty);
        withoutDangerousBlocks = SelfClosingDangerousHtmlTagRegex().Replace(withoutDangerousBlocks, string.Empty);
        withoutDangerousBlocks = OnEventHandlerAttributeRegex().Replace(withoutDangerousBlocks, string.Empty);

        return WebUtility.HtmlEncode(withoutDangerousBlocks);
    }

    [GeneratedRegex(@"<(script|iframe|object|embed|style)[^>]*>[\s\S]*?</\1>", RegexOptions.IgnoreCase)]
    private static partial Regex DangerousHtmlBlockRegex();

    [GeneratedRegex(@"<(script|iframe|object|embed|style)\b[^>]*/>", RegexOptions.IgnoreCase)]
    private static partial Regex SelfClosingDangerousHtmlTagRegex();

    [GeneratedRegex(@"\s+on[a-z]+\s*=\s*(""[^""]*""|'[^']*'|[^\s>]+)", RegexOptions.IgnoreCase)]
    private static partial Regex OnEventHandlerAttributeRegex();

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