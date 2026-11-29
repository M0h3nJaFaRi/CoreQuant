namespace Common.Framework.Helpers.Structs.Bools;

/// <summary>
/// Provides helper methods for performing boolean operations on collections.
/// </summary>
public static partial class BoolHelper
{
    /// <summary>
    /// Performs a logical AND operation on multiple boolean values.
    /// Returns true for an empty collection.
    /// </summary>
    public static bool And(params bool[] values)
    {
        if (values == null || values.Length == 0)
            return true;

        return values.All(value => value);
    }

    /// <summary>
    /// Performs a logical OR operation on multiple boolean values.
    /// Returns false for an empty collection.
    /// </summary>
    public static bool Or(params bool[] values)
    {
        if (values == null || values.Length == 0)
            return false;

        return values.Any(value => value);
    }

    /// <summary>
    /// Determines whether all values in the collection are true.
    /// </summary>
    public static bool AllTrue(IEnumerable<bool> values)
    {
        if (values == null)
            return false;

        return values.All(value => value);
    }

    /// <summary>
    /// Determines whether all values in the collection are false.
    /// </summary>
    public static bool AllFalse(IEnumerable<bool> values)
    {
        if (values == null)
            return false;

        return values.All(value => !value);
    }

    /// <summary>
    /// Determines whether the collection contains at least one true value.
    /// </summary>
    public static bool AnyTrue(IEnumerable<bool> values)
    {
        if (values == null)
            return false;

        return values.Any(value => value);
    }

    /// <summary>
    /// Determines whether the collection contains at least one false value.
    /// </summary>
    public static bool AnyFalse(IEnumerable<bool> values)
    {
        if (values == null)
            return false;

        return values.Any(value => !value);
    }

    /// <summary>
    /// Counts the number of true values in the collection.
    /// </summary>
    public static int CountTrue(IEnumerable<bool> values)
    {
        if (values == null)
            return 0;

        return values.Count(value => value);
    }

    /// <summary>
    /// Counts the number of false values in the collection.
    /// </summary>
    public static int CountFalse(IEnumerable<bool> values)
    {
        if (values == null)
            return 0;

        return values.Count(value => !value);
    }
}