using System.Collections;

namespace Common.Framework.Helpers.Lists;

/// <summary>
/// Provides conversion and formatting methods for collections.
/// </summary>
public static partial class ListHelper
{
    /// <summary>
    /// Converts the collection into an array.
    /// </summary>
    public static T[] ToArray<T>(this IEnumerable<T> source)
        => source == null ? [] : Enumerable.ToArray(source);

    /// <summary>
    /// Converts the collection into a hash set.
    /// </summary>
    public static HashSet<T> ToSet<T>(this IEnumerable<T> source)
        => source == null ? [] : [.. source];

    /// <summary>
    /// Converts the collection into a dictionary using the specified key selector.
    /// </summary>
    public static Dictionary<TKey, T> ToMap<T, TKey>(this IEnumerable<T> source, Func<T, TKey> keySelector)
        => source == null ? [] : Enumerable.ToDictionary(source, keySelector);

    /// <summary>
    /// Converts the collection into a read-only list.
    /// </summary>
    public static IReadOnlyList<T> ToImmutableList<T>(this IEnumerable<T> source)
        => source?.ToList().AsReadOnly() ?? new List<T>().AsReadOnly();

    /// <summary>
    /// Creates a synchronized copy of the specified list.
    /// </summary>
    public static IList<T>? Synchronize<T>(this IList<T> list)
    {
        if (list == null)
            return null;

        var synchronizedList = ArrayList.Synchronized(
            new ArrayList(list.Cast<object>().ToArray()));

        return synchronizedList.Cast<T>().ToList();
    }

    /// <summary>
    /// Converts a list of integers into a comma-separated string.
    /// </summary>
    public static string ToCommaSeparated(this List<int> list)
        => list == null ? string.Empty : string.Join(",", list);

    /// <summary>
    /// Converts a list of integers into a list of strings.
    /// </summary>
    public static List<string> ToStringList(this List<int> list)
        => list?.Select(i => i.ToString()).ToList() ?? [];

    /// <summary>
    /// Converts valid integer strings into a list of integers.
    /// Invalid values are ignored.
    /// </summary>
    public static List<int> ToIntListSafe(this List<string> list)
        => list == null ? [] : [.. list.Where(s => int.TryParse(s, out _)).Select(int.Parse)];

    /// <summary>
    /// Converts integers into formatted strings using the specified formatter.
    /// </summary>
    public static List<string> ToFormattedStringList(this List<int> list, Func<int, string> formatter)
        => list?.Select(formatter).ToList() ?? [];
}