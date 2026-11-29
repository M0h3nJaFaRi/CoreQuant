namespace Common.Framework.Extentions.Enums;
public static partial class EnumExtensions
{
    /// <summary>
    /// Determines whether the specified value is defined by the enum type.
    /// </summary>
    /// <typeparam name="T">The enum type.</typeparam>
    /// <param name="value">The value to validate.</param>
    /// <returns><see langword="true"/> when the value is defined; otherwise, <see langword="false"/>.</returns>
    public static bool IsValid<T>(this T value) where T : Enum => Enum.IsDefined(typeof(T), value);

    /// <summary>
    /// Determines whether the enum defines a member with the specified integer value.
    /// </summary>
    /// <param name="value">The enum instance used to identify the enum type.</param>
    /// <param name="numericValue">The integer value to check.</param>
    /// <returns><see langword="true"/> when the integer value is defined by the enum type.</returns>
    public static bool Has(this Enum value, int numericValue)
    {
        Type type = value.GetType();
        return Enum.IsDefined(type, numericValue);
    }

    /// <summary>
    /// Determines whether the enum defines a member with the specified name.
    /// </summary>
    /// <param name="value">The enum instance used to identify the enum type.</param>
    /// <param name="memberName">The enum member name to check.</param>
    /// <returns><see langword="true"/> when the member name is defined by the enum type.</returns>
    public static bool Has(this Enum value, string memberName)
    {
        Type type = value.GetType();
        return Enum.IsDefined(type, memberName);
    }
}