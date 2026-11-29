namespace Common.Framework.Helpers.Lists;

/// <summary>
/// Provides grouping and partitioning methods for collections.
/// </summary>
public static partial class ListHelper
{
    /// <summary>
    /// Splits elements into two lists based on the specified predicate.
    /// </summary>
    /// <returns>
    /// A tuple containing elements matching the predicate and elements that do not.
    /// </returns>
    public static (List<T> True, List<T> False) Partition<T>(this IEnumerable<T> source, Func<T, bool> predicate)
    {
        var trueList = new List<T>();
        var falseList = new List<T>();

        if (source != null)
        {
            foreach (var item in source)
            {
                if (predicate(item))
                    trueList.Add(item);
                else
                    falseList.Add(item);
            }
        }

        return (trueList, falseList);
    }

    /// <summary>
    /// Combines two collections element by element into tuples.
    /// </summary>
    public static List<(T1, T2)> Zip<T1, T2>(this IEnumerable<T1> first, IEnumerable<T2> second)
        => first == null ? [] : [.. Enumerable.Zip(first, second, (a, b) => (a, b))];

    /// <summary>
    /// Creates pairs from each element and its next element.
    /// </summary>
    public static List<(T, T)> ZipWithNext<T>(this IEnumerable<T> source)
    {
        if (source == null)
            return [];

        var list = source.ToList();
        var result = new List<(T, T)>();

        for (int i = 0; i < list.Count - 1; i++)
            result.Add((list[i], list[i + 1]));

        return result;
    }

    /// <summary>
    /// Splits a collection of tuples into two separate lists.
    /// </summary>
    public static (List<T1>, List<T2>) Unzip<T1, T2>(this IEnumerable<(T1, T2)> source)
    {
        var list1 = new List<T1>();
        var list2 = new List<T2>();

        if (source != null)
        {
            foreach (var (first, second) in source)
            {
                list1.Add(first);
                list2.Add(second);
            }
        }

        return (list1, list2);
    }
}