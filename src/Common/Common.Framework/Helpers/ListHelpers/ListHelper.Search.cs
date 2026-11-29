namespace Common.Framework.Helpers.Lists;

/// <summary>
/// Provides searching and matching methods for collections.
/// </summary>
public static partial class ListHelper
{
    /// <summary>
    /// Returns all elements matching the specified predicate.
    /// </summary>
    public static List<T> FindAll<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        => source == null ? [] : [.. Enumerable.Where(source, predicate)];

    /// <summary>
    /// Determines whether any element matches the specified predicate.
    /// </summary>
    public static bool AnyMatch<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        => source != null && Enumerable.Any(source, predicate);

    /// <summary>
    /// Determines whether all elements match the specified predicate.
    /// </summary>
    public static bool AllMatch<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        => source != null && Enumerable.All(source, predicate);

    /// <summary>
    /// Determines whether no elements match the specified predicate.
    /// </summary>
    public static bool NoneMatch<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        => !source.AnyMatch(predicate);

    /// <summary>
    /// Determines whether the collection contains the specified element.
    /// </summary>
    public static bool Contains<T>(this IEnumerable<T> source, T item)
        => source != null && Enumerable.Contains(source, item);

    /// <summary>
    /// Determines whether the collection contains all specified elements.
    /// </summary>
    public static bool ContainsAll<T>(this IEnumerable<T> source, IEnumerable<T> others)
        => others != null && others.All(item => source.Contains(item));

    /// <summary>
    /// Determines whether the collection contains any of the specified elements.
    /// </summary>
    public static bool ContainsAny<T>(this IEnumerable<T> source, IEnumerable<T> others)
        => others != null && others.Any(item => source.Contains(item));
}