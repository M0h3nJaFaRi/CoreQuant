namespace Common.Framework.Helpers.Lists;

/// <summary>
/// Provides filtering and projection methods for collections.
/// </summary>
public static partial class ListHelper
{
    /// <summary>
    /// Filters elements using the specified predicate.
    /// </summary>
    public static List<T> Filter<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        => source == null ? [] : [.. Enumerable.Where(source, predicate)];

    /// <summary>
    /// Filters elements that do not match the specified predicate.
    /// </summary>
    public static List<T> FilterNot<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        => source == null ? [] : [.. Enumerable.Where(source, x => !predicate(x))];

    /// <summary>
    /// Filters out null reference elements.
    /// </summary>
    public static List<T> FilterNotNull<T>(this IEnumerable<T> source)
    where T : class => source == null ? [] : [.. Enumerable.Where(source, x => x != null)];

    /// <summary>
    /// Projects each element into a new form.
    /// </summary>
    public static List<TResult> Map<T, TResult>(this IEnumerable<T> source, Func<T, TResult> selector)
        => source == null ? [] : [.. Enumerable.Select(source, selector)];

    /// <summary>
    /// Projects each element into a new form while providing its index.
    /// </summary>
    public static List<TResult> MapIndexed<T, TResult>(this IEnumerable<T> source, Func<int, T, TResult> selector)
    {
        var result = new List<TResult>();

        if (source == null)
            return result;

        int index = 0;

        foreach (var item in source)
            result.Add(selector(index++, item));

        return result;
    }

    /// <summary>
    /// Projects elements and removes null results.
    /// </summary>
    public static List<TResult> MapNotNull<T, TResult>(this IEnumerable<T> source, Func<T, TResult> selector)
    where TResult : class => source == null ? [] : [.. Enumerable.Where(Enumerable.Select(source, selector), x => x != null)];

    /// <summary>
    /// Projects each element into a collection and flattens the results.
    /// </summary>
    public static List<TResult> FlatMap<T, TResult>(this IEnumerable<T> source, Func<T, IEnumerable<TResult>> selector)
        => source == null ? [] : [.. Enumerable.SelectMany(source, selector)];

    /// <summary>
    /// Returns distinct elements as a list.
    /// </summary>
    public static List<T> Distinct<T>(this IEnumerable<T> source)
        => source == null ? [] : [.. Enumerable.Distinct(source)];

    /// <summary>
    /// Returns distinct elements based on the specified key selector.
    /// The first occurrence of each key is preserved.
    /// </summary>
    public static List<T> DistinctBy<T, TKey>(this IEnumerable<T> source, Func<T, TKey> keySelector)
        => source == null ? [] : [.. Enumerable.GroupBy(source, keySelector).Select(g => g.First())];
}
