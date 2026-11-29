namespace Common.Framework.Helpers.Structs.Numeric;

/// <summary>
/// Provides checked arithmetic operations for integer values.
/// </summary>
public static partial class IntHelper
{
    /// <summary>
    /// Adds two integers and throws an exception if the result overflows.
    /// </summary>
    public static int SafeAdd(int a, int b) => checked(a + b);

    /// <summary>
    /// Multiplies two integers and throws an exception if the result overflows.
    /// </summary>
    public static int SafeMultiply(int a, int b) => checked(a * b);

    /// <summary>
    /// Subtracts two integers and throws an exception if the result overflows.
    /// </summary>
    public static int SafeSubtract(int a, int b) => checked(a - b);
}