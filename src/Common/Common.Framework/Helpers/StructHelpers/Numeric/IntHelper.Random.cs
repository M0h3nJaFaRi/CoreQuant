namespace Common.Framework.Helpers.Structs.Numeric;

/// <summary>
/// Provides random integer generation helper methods.
/// </summary>
public static partial class IntHelper
{
    /// <summary>
    /// Generates a random integer within the specified inclusive range.
    /// </summary>
    public static int NextRandomInt(int min, int max) => Rng.Next(min, max + 1);
}