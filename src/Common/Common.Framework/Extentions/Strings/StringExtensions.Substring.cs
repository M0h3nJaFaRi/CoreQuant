namespace Common.Framework.Extentions.Strings;

/// <summary>
/// Provides extension methods for extracting and modifying string segments.
/// </summary>
public static partial class StringExtensions
{
    /// <summary>
    /// Returns the leftmost specified number of characters.
    /// </summary>
    public static string Left(this string input, int length)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        return input.Substring(0, Math.Min(length, input.Length));
    }

    /// <summary>
    /// Returns the rightmost specified number of characters.
    /// </summary>
    public static string Right(this string input, int length)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        return input.Substring(Math.Max(0, input.Length - length));
    }

    /// <summary>
    /// Removes the specified number of characters from the right side.
    /// </summary>
    public static string TruncFromRight(this string input, int length)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        return input.Substring(0, Math.Max(0, input.Length - length));
    }

    /// <summary>
    /// Removes the specified number of characters from the left side.
    /// </summary>
    public static string TruncFromLeft(this string input, int length)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        return input.Substring(Math.Min(length, input.Length));
    }

    /// <summary>
    /// Returns the substring before the first occurrence of the specified string.
    /// </summary>
    public static string CopyUntil(this string input, string value)
    {
        if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(value))
            return input;

        var index = input.IndexOf(value, StringComparison.Ordinal);

        return index < 0 ? input : input.Substring(0, index);
    }

    /// <summary>
    /// Returns the substring before the first occurrence of the specified character.
    /// </summary>
    public static string CopyUntilChar(this string input, char value)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        var index = input.IndexOf(value);

        return index < 0 ? input : input.Substring(0, index);
    }

    /// <summary>
    /// Returns the substring starting from the first occurrence of the specified character.
    /// </summary>
    public static string CopyFromChar(this string input, char value)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        var index = input.IndexOf(value);

        return index < 0 ? input : input.Substring(index);
    }

    /// <summary>
    /// Replaces a character at the specified index.
    /// </summary>
    public static string ReplaceAt(this string input, int index, char value)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        if (index < 0 || index >= input.Length)
            throw new ArgumentOutOfRangeException(nameof(index));

        var characters = input.ToCharArray();
        characters[index] = value;

        return new string(characters);
    }
}