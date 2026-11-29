namespace Common.Framework.Extentions.Strings;
public static partial class StringExtensions
{
    /// <summary>
    /// Determines whether the string is null, empty, or consists only of whitespace characters.
    /// </summary>
    /// <param name="value">The string to check.</param>
    /// <returns>
    /// True if the string is null, empty, or whitespace; otherwise, false.
    /// </returns>
    public static bool IsEmpty(this string value) => string.IsNullOrWhiteSpace(value);

    /// <summary>
    /// Determines whether the string contains a non-whitespace value.
    /// </summary>
    /// <param name="value">The string to check.</param>
    /// <returns>
    /// True if the string contains at least one non-whitespace character; otherwise, false.
    /// </returns>
    public static bool HasValue(this string value) => !string.IsNullOrWhiteSpace(value);

    /// <summary>
    /// Returns the specified default value when the string is null, empty, or whitespace.
    /// </summary>
    /// <param name="value">The source string.</param>
    /// <param name="defaultValue">The fallback value.</param>
    /// <returns>The original string if it has a value; otherwise, the default value.</returns>
    public static string OrDefault(this string value, string defaultValue) => value.HasValue() ? value : defaultValue;

    /// <summary>
    /// Returns an empty string when the source string is null.
    /// </summary>
    /// <param name="value">The source string.</param>
    /// <returns>The original string or an empty string.</returns>
    public static string OrEmpty(this string value) => value ?? string.Empty;

    /// <summary>
    /// Determines whether the string is null or empty.
    /// </summary>
    /// <param name="value">The string to check.</param>
    /// <returns>True if the string is null or empty; otherwise, false.</returns>
    public static bool IsNullOrEmptyEx(this string value) => string.IsNullOrEmpty(value);

    /// <summary>
    /// Determines whether the string is null, empty, or whitespace.
    /// </summary>
    /// <param name="value">The string to check.</param>
    /// <returns>True if the string is null, empty, or whitespace; otherwise, false.</returns>
    public static bool IsNullOrWhiteSpaceEx(this string value) => string.IsNullOrWhiteSpace(value);
}