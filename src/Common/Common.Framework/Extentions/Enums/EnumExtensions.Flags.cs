namespace Common.Framework.Extentions.Enums;
public static partial class EnumExtensions
{
    /// <summary>
    /// Determines whether the specified flag is set on an enum value marked with <see cref="FlagsAttribute"/>.
    /// </summary>
    /// <param name="enumValue">The enum value to inspect.</param>
    /// <param name="flag">The flag to check.</param>
    /// <returns><see langword="true"/> when all bits in the specified flag are set; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException">The enum type is not marked with <see cref="FlagsAttribute"/>.</exception>
    public static bool Has(this Enum enumValue, Enum flag)
    {
        if (enumValue == null || flag == null)
            return false;

        var enumType = enumValue.GetType();
        
        if (!enumType.IsDefined(typeof(FlagsAttribute), false))
            throw new ArgumentException("Enum is not marked with [Flags] attribute.");

        var enumValueAsULong = Convert.ToUInt64(enumValue);
        var flagAsULong = Convert.ToUInt64(flag);

        return (enumValueAsULong & flagAsULong) == flagAsULong;
    }

    /// <summary>
    /// Adds the specified flag to an enum value marked with <see cref="FlagsAttribute"/>.
    /// </summary>
    /// <typeparam name="T">The enum type of the flag.</typeparam>
    /// <param name="enumValue">The enum value to update.</param>
    /// <param name="flag">The flag to add.</param>
    /// <returns>A new enum value with the specified flag added.</returns>
    /// <exception cref="ArgumentException">The enum type is not marked with <see cref="FlagsAttribute"/>.</exception>
    public static T Set<T>(this Enum enumValue, T flag) where T : Enum
    {
        var enumType = enumValue.GetType();
        
        if (!enumType.IsDefined(typeof(FlagsAttribute), false))
            throw new ArgumentException("Enum is not marked with [Flags] attribute.");

        var result = Convert.ToUInt64(enumValue) | Convert.ToUInt64(flag);
        return (T)Enum.ToObject(typeof(T), result);
    }

    /// <summary>
    /// Removes the specified flag from an enum value marked with <see cref="FlagsAttribute"/>.
    /// </summary>
    /// <typeparam name="T">The enum type of the flag.</typeparam>
    /// <param name="enumValue">The enum value to update.</param>
    /// <param name="flag">The flag to remove.</param>
    /// <returns>A new enum value with the specified flag cleared.</returns>
    /// <exception cref="ArgumentException">The enum type is not marked with <see cref="FlagsAttribute"/>.</exception>
    public static T Clear<T>(this Enum enumValue, T flag) where T : Enum
    {
        var enumType = enumValue.GetType();
        
        if (!enumType.IsDefined(typeof(FlagsAttribute), false))
            throw new ArgumentException("Enum is not marked with [Flags] attribute.");

        var result = Convert.ToUInt64(enumValue) & ~Convert.ToUInt64(flag);
        return (T)Enum.ToObject(typeof(T), result);
    }
}