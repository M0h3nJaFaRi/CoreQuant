using System.Text;

namespace Common.Framework.Extentions.Strings;

/// <summary>
/// Provides extension methods for common string conversions.
/// </summary>
public static partial class StringExtensions
{
    /// <summary>
    /// Converts the string to a boolean value.
    /// </summary>
    public static bool ToBoolean(this string input, bool defaultValue = false)
    {
        return bool.TryParse(input, out var result) ? result : defaultValue;
    }

    /// <summary>
    /// Determines whether the string represents a true value.
    /// </summary>
    public static bool IsTrue(this string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        return input.Equals("true", StringComparison.OrdinalIgnoreCase) ||
               input.Equals("1", StringComparison.OrdinalIgnoreCase) ||
               input.Equals("yes", StringComparison.OrdinalIgnoreCase) ||
               input.Equals("on", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Converts the string to UTF-8 encoded bytes.
    /// </summary>
    public static byte[] ToUtf8Bytes(this string input)
    {
        return Encoding.UTF8.GetBytes(input ?? string.Empty);
    }

    /// <summary>
    /// Attempts to parse the string using the specified parser.
    /// </summary>
    public static bool TryParse<T>(this string input, TryParseDelegate<T> parser, out T result)
    {
        if (parser == null)
            throw new ArgumentNullException(nameof(parser));

        return parser(input, out result);
    }

    /// <summary>
    /// Represents a parsing method that converts a string into a specified type.
    /// </summary>
    public delegate bool TryParseDelegate<T>(string input, out T result);
}