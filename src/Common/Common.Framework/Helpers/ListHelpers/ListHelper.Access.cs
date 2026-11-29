namespace Common.Framework.Helpers.Lists;

/// <summary>
/// Provides safe access methods for list elements.
/// </summary>
public static partial class ListHelper
{
    /// <summary>
    /// Determines whether the specified list is null or empty.
    /// </summary>
    public static bool IsNullOrEmpty<T>(this IList<T> list)
        => list == null || list.Count == 0;

    /// <summary>
    /// Determines whether the specified list contains at least one element.
    /// </summary>
    public static bool IsNotEmpty<T>(this IList<T> list)
        => !list.IsNullOrEmpty();

    /// <summary>
    /// Gets the number of elements in the list.
    /// </summary>
    public static int SizeOf<T>(this IList<T> list)
        => list?.Count ?? 0;

    /// <summary>
    /// Gets the first element or the default value.
    /// </summary>
    public static T GetFirst<T>(this IList<T> list)
        => list.IsNullOrEmpty() ? default : list[0];

    /// <summary>
    /// Gets the last element or the default value.
    /// </summary>
    public static T GetLast<T>(this IList<T> list)
        => list.IsNullOrEmpty() ? default : list[list.Count - 1];

    /// <summary>
    /// Gets the element at the specified index or a default value.
    /// </summary>
    public static T GetOrElse<T>(this IList<T> list, int index, T defaultValue = default)
    {
        if (list != null && index >= 0 && index < list.Count)
            return list[index];

        return defaultValue;
    }

    private static readonly Random _random = new Random();

    /// <summary>
    /// Gets a random element from the list.
    /// </summary>
    public static T GetRandom<T>(this IList<T> list)
    {
        if (list.IsNullOrEmpty())
            return default;

        lock (_random)
            return list[_random.Next(list.Count)];
    }

    /// <summary>
    /// Gets the index of the first occurrence of an element.
    /// Returns -1 if the element is not found.
    /// </summary>
    public static int IndexOf<T>(this IList<T> source, T item)
        => source?.IndexOf(item) ?? -1;

    /// <summary>
    /// Gets the index of the last occurrence of an element.
    /// Returns -1 if the element is not found.
    /// </summary>
    public static int LastIndexOf<T>(this IList<T> source, T item)
    {
        if (source == null)
            return -1;

        for (int i = source.Count - 1; i >= 0; i--)
            if (EqualityComparer<T>.Default.Equals(source[i], item))
                return i;

        return -1;
    }

    /// <summary>
    /// Gets the index of the first element matching the specified predicate.
    /// </summary>
    public static int IndexOfFirst<T>(this IList<T> source, Func<T, bool> predicate)
    {
        if (source == null)
            return -1;

        for (int i = 0; i < source.Count; i++)
            if (predicate(source[i]))
                return i;

        return -1;
    }

    /// <summary>
    /// Gets the index of the last element matching the specified predicate.
    /// </summary>
    public static int IndexOfLast<T>(this IList<T> source, Func<T, bool> predicate)
    {
        if (source == null)
            return -1;

        for (int i = source.Count - 1; i >= 0; i--)
            if (predicate(source[i]))
                return i;

        return -1;
    }
}
