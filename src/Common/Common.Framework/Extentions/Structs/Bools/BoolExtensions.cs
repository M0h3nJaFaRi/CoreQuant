using System.Runtime.CompilerServices;

namespace Common.Framework.Extentions.Structs;

/// <summary>
/// Provides extension methods for boolean operations and conversions.
/// </summary>
public static partial class BoolExtensions
{
    /// <summary>
    /// Returns the logical negation of the specified value.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Not(this bool value) => !value;

    /// <summary>
    /// Toggles the boolean value.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Toggle(this bool value) => !value;

    /// <summary>
    /// Returns the logical negation of the specified value.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Negate(this bool value) => !value;
}