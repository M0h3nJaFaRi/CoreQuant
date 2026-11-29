namespace Common.Framework.Extentions.Enums;
public static partial class EnumExtensions
{
    /// <summary>
    /// Converts an enum value to its underlying 32-bit integer representation.
    /// </summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <param name="value">The enum value to convert.</param>
    /// <returns>The enum value as a 32-bit integer.</returns>
    public static int ToInt<TEnum>(this TEnum value) where TEnum : Enum => Convert.ToInt32(value);

    /// <summary>
    /// Gets the string representation of an enum value.
    /// </summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <param name="value">The enum value.</param>
    /// <returns>The enum member name or numeric representation.</returns>
    public static string ToStringValue<TEnum>(this TEnum value) where TEnum : Enum => value.ToString();

    /// <summary>
    /// Converts an enum value to its underlying integer representation by parsing its name.
    /// </summary>
    /// <param name="value">The enum value to convert.</param>
    /// <returns>The enum value as a 32-bit integer.</returns>
    public static int AsValue(this Enum value)
    {
        Type type = value.GetType();
        return (int)Enum.Parse(type, value.ToString());
    }
}