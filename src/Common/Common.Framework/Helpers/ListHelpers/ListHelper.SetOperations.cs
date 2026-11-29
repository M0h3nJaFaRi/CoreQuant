namespace Common.Framework.Helpers.Lists;

/// <summary>
/// Provides set operation methods for collections.
/// </summary>
public static partial class ListHelper
{
    /// <summary>
    /// Returns the intersection of two collections.
    /// </summary>
    public static List<T> Intersect<T>(this IEnumerable<T> first, IEnumerable<T> second)
        => first == null ? [] : [.. Enumerable.Intersect(first, second)];

    /// <summary>
    /// Returns the union of two collections.
    /// </summary>
    public static List<T> Union<T>(this IEnumerable<T> first, IEnumerable<T> second)
        => first == null ? [] : [.. Enumerable.Union(first, second)];

    /// <summary>
    /// Returns elements from the first collection that are not in the second.
    /// </summary>
    public static List<T> Subtract<T>(this IEnumerable<T> first, IEnumerable<T> second)
        => first == null ? [] : [.. Enumerable.Except(first, second)];

    /// <summary>
    /// Returns elements that exist in either collection but not both.
    /// </summary>
    public static List<T> SymmetricDiff<T>(this IEnumerable<T> first, IEnumerable<T> second)
    {
        if (first == null && second == null)
            return [];

        var firstOnly = first == null ? [] : Enumerable.Except(first, second ?? []).ToList();

        var secondOnly = second == null ? new List<T>() : [.. Enumerable.Except(second, first ?? [])];

        return [.. firstOnly, .. secondOnly];
    }
}
