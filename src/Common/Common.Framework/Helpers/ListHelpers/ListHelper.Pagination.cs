namespace Common.Framework.Helpers.Lists;

/// <summary>
/// Provides pagination, slicing, and windowing methods for collections.
/// </summary>
public static partial class ListHelper
{
    /// <summary>
    /// Returns the first specified number of elements.
    /// </summary>
    public static List<T> Take<T>(this IEnumerable<T> source, int count)
        => source == null ? [] : [.. Enumerable.Take(source, count)];

    /// <summary>
    /// Returns elements while the specified predicate is true.
    /// </summary>
    public static List<T> TakeWhile<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        => source == null ? [] : [.. Enumerable.TakeWhile(source, predicate)];

    /// <summary>
    /// Skips the specified number of elements.
    /// </summary>
    public static List<T> Drop<T>(this IEnumerable<T> source, int count)
        => source == null ? [] : [.. Enumerable.Skip(source, count)];

    /// <summary>
    /// Drops the specified number of elements from the end.
    /// </summary>
    public static List<T> DropLast<T>(this IEnumerable<T> source, int count)
    {
        if (source == null)
            return [];

        var list = source.ToList();

        int remaining = Math.Max(0, list.Count - count);

        return [.. list.Take(remaining)];
    }

    /// <summary>
    /// Skips elements while the specified predicate is true.
    /// </summary>
    public static List<T> DropWhile<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        => source == null ? [] : [.. Enumerable.SkipWhile(source, predicate)];

    /// <summary>
    /// Returns a portion of the list between the specified indexes.
    /// Negative indexes are counted from the end of the list.
    /// </summary>
    public static List<T> Slice<T>(this IList<T> source, int start, int? end = null)
    {
        if (source == null)
            return [];

        end ??= source.Count;

        if (start < 0)
            start = Math.Max(0, source.Count + start);

        if (end < 0)
            end = Math.Max(0, source.Count + end.Value);

        if (start >= source.Count || start >= end)
            return [];

        int count = Math.Min(end.Value - start, source.Count - start);

        return [.. Enumerable.Skip(source, start).Take(count)];
    }

    /// <summary>
    /// Splits the collection into chunks of the specified size.
    /// </summary>
    public static List<List<T>> Chunked<T>(this IEnumerable<T> source, int size)
    {
        if (source == null || size <= 0)
            return [];

        return [.. source.Select((item, index) => new { item, index })
                         .GroupBy(x => x.index / size)
                         .Select(g => g.Select(x => x.item).ToList())];
    }

    /// <summary>
    /// Creates overlapping or non-overlapping windows of the specified size.
    /// </summary>
    public static List<List<T>> Windowed<T>(this IEnumerable<T> source, int size, int step = 1)
    {
        if (source == null || size <= 0 || step <= 0)
            return [];

        var list = source.ToList();
        var result = new List<List<T>>();

        for (int i = 0; i <= list.Count - size; i += step)
            result.Add(list.GetRange(i, size));

        return result;
    }

    /// <summary>
    /// Returns a sublist between the specified start and end indexes.
    /// The end index is exclusive.
    /// </summary>
    public static List<T> SubList<T>(this IList<T> source, int start, int end)
        => source == null ? [] : [.. Enumerable.Skip(source, start).Take(end - start)];
}