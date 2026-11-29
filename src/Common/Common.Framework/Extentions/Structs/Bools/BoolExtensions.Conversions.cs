using System.Runtime.CompilerServices;

namespace Common.Framework.Extentions.Structs;

/// <summary>
/// Provides extension methods for converting boolean values into other representations.
/// </summary>
public static partial class BoolExtensions
{
    /// <summary>
    /// Converts true to 1 and false to 0.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToInt(this bool value) => value ? 1 : 0;

    /// <summary>
    /// Converts the boolean value to "Y" or "N".
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string ToStringYN(this bool value) => value ? "Y" : "N";

    /// <summary>
    /// Converts the boolean value to "1" or "0".
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string ToString10(this bool value) => value ? "1" : "0";

    /// <summary>
    /// Converts the boolean value to "ON" or "OFF".
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string ToStringOnOff(this bool value) => value ? "ON" : "OFF";

    /// <summary>
    /// Converts the boolean value to its Persian text representation.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string ToStringOnOffPersian(this bool value) => value ? "فعال" : "غیرفعال";

    /// <summary>
    /// Converts the boolean value to "Yes" or "No".
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string ToStringYesNo(this bool value) => value ? "Yes" : "No";
}