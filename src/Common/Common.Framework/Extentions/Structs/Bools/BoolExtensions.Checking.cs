using System.Runtime.CompilerServices;

namespace Common.Framework.Extentions.Structs;

/// <summary>
/// Provides extension methods for checking boolean values.
/// </summary>
public static partial class BoolExtensions
{
    /// <summary>
    /// Determines whether the value is true.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsTrue(this bool value) => value;

    /// <summary>
    /// Determines whether the value is false.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsFalse(this bool value) => !value;
}