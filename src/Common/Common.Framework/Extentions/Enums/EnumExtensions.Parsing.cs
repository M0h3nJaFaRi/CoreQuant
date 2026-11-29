namespace Common.Framework.Extentions.Enums;
public static partial class EnumExtensions
{
    /// <summary>
    /// Attempts to parse a string into an enum value.
    /// Returns the default enum value when parsing fails or the input is empty.
    /// </summary>
    /// <typeparam name="T">The enum type.</typeparam>
    /// <param name="value">The string to parse.</param>
    /// <param name="ignoreCase">Specifies whether the comparison is case-insensitive. Defaults to <see langword="true"/>.</param>
    /// <returns>The parsed enum value, or the default value of the enum type.</returns>
    public static T ToEnum<T>(this string value, bool ignoreCase = true) where T : struct, IConvertible
    {
        if (string.IsNullOrWhiteSpace(value))
            return default;

        return Enum.TryParse(value, ignoreCase, out T result) ? result : default;
    }

    /// <summary>
    /// Attempts to parse a string into an enum value and returns the supplied fallback when parsing fails.
    /// </summary>
    /// <typeparam name="T">The enum type.</typeparam>
    /// <param name="value">The string to parse.</param>
    /// <param name="defaultValue">The value to return when parsing fails.</param>
    /// <param name="ignoreCase">Specifies whether the comparison is case-insensitive. Defaults to <see langword="true"/>.</param>
    /// <returns>The parsed enum value, or <paramref name="defaultValue"/> when parsing fails.</returns>
    public static T ToEnum<T>(this string value, T defaultValue, bool ignoreCase = true) where T : struct, IConvertible
    {
        return Enum.TryParse(value, ignoreCase, out T result) ? result : defaultValue;
    }

    /// <summary>
    /// Parses a string into an enum value.
    /// Throws an exception when the string cannot be parsed.
    /// </summary>
    /// <typeparam name="T">The enum type.</typeparam>
    /// <param name="enumString">The string representation of the enum value.</param>
    /// <returns>The parsed enum value.</returns>
    public static T ToEnum<T>(this string enumString) => (T)Enum.Parse(typeof(T), enumString);

    /// <summary>
    /// Converts an integer to its enum member name when the value is defined.
    /// Returns the integer as a string when no matching enum member exists.
    /// </summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <param name="enumValue">The integer value to convert.</param>
    /// <returns>The enum member name, or the original integer as a string.</returns>
    public static string? ToEnumString<TEnum>(this int enumValue)
    {
        var enumString = enumValue.ToString();
        if (!Enum.IsDefined(typeof(TEnum), enumValue)) return enumString;

        enumString = ((TEnum)Enum.ToObject(typeof(TEnum), enumValue)).ToString();
        return enumString;
    }
}