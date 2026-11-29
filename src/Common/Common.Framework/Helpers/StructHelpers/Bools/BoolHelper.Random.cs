namespace Common.Framework.Helpers.Structs.Bools;

/// <summary>
/// Provides helper methods for generating random boolean values.
/// </summary>
public static partial class BoolHelper
{
    /// <summary>
    /// Generates a random boolean value.
    /// </summary>
    public static bool Random()
    {
        lock (Rng)
        {
            return Rng.Next(2) == 1;
        }
    }

    /// <summary>
    /// Generates a random boolean value based on the specified probability.
    /// </summary>
    /// <param name="probability">
    /// The probability of returning true, in the range from 0 to 1.
    /// </param>
    public static bool RandomWithProbability(double probability)
    {
        if (probability <= 0.0)
            return false;

        if (probability >= 1.0)
            return true;

        lock (Rng)
        {
            return Rng.NextDouble() < probability;
        }
    }
}