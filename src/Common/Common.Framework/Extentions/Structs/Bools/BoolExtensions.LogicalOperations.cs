using System.Runtime.CompilerServices;

namespace Common.Framework.Extentions.Structs;

/// <summary>
/// Provides extension methods for binary boolean and logical operations.
/// </summary>
public static partial class BoolExtensions
{
    /// <summary>
    /// Performs an exclusive OR operation between two boolean values.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Xor(this bool a, bool b) => a ^ b;

    /// <summary>
    /// Performs a NOT AND operation between two boolean values.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Nand(this bool a, bool b) => !(a && b);

    /// <summary>
    /// Performs a NOT OR operation between two boolean values.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Nor(this bool a, bool b) => !(a || b);

    /// <summary>
    /// Performs an exclusive NOR operation between two boolean values.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Xnor(this bool a, bool b) => a == b;

    /// <summary>
    /// Evaluates the logical implication A implies B.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Implies(this bool a, bool b) => !a || b;

    /// <summary>
    /// Checks whether two boolean values are logically equivalent.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Iff(this bool a, bool b) => a == b;

    /// <summary>
    /// Checks whether two boolean values are equal.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Equals(this bool a, bool b) => a == b;

    /// <summary>
    /// Compares two boolean values, where false is less than true.
    /// Returns -1, 0, or 1.
    /// </summary>
    public static int Compare(this bool a, bool b) => a.CompareTo(b);
}