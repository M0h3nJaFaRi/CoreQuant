namespace Common.Framework.Helpers.Lists;

/// <summary>
/// Provides methods for modifying and manipulating lists.
/// </summary>
public static partial class ListHelper
{
    /// <summary>
    /// Sets an element at the specified index, expanding the list when necessary.
    /// </summary>
    public static void SetSafe<T>(this List<T> list, int index, T value)
    {
        if (list == null)
            throw new ArgumentNullException(nameof(list));

        if (index < 0)
            throw new ArgumentOutOfRangeException(nameof(index));

        while (list.Count <= index)
            list.Add(default);

        list[index] = value;
    }

    /// <summary>
    /// Adds an element only if it does not already exist.
    /// </summary>
    public static bool AddIfAbsent<T>(this List<T> list, T item)
    {
        if (list == null)
            throw new ArgumentNullException(nameof(list));

        if (!list.Contains(item))
        {
            list.Add(item);
            return true;
        }

        return false;
    }

    /// <summary>
    /// Adds multiple elements that do not already exist in the list.
    /// </summary>
    public static void AddAllIfAbsent<T>(
        this List<T> list,
        IEnumerable<T> items)
    {
        if (list == null || items == null)
            return;

        foreach (var item in items)
            list.AddIfAbsent(item);
    }

    /// <summary>
    /// Removes and returns the first element.
    /// </summary>
    public static T RemoveFirst<T>(this List<T> list)
    {
        if (list.IsNullOrEmpty())
            return default;

        var first = list[0];
        list.RemoveAt(0);

        return first;
    }

    /// <summary>
    /// Removes and returns the last element.
    /// </summary>
    public static T RemoveLast<T>(this List<T> list)
    {
        if (list.IsNullOrEmpty())
            return default;

        var last = list[list.Count - 1];
        list.RemoveAt(list.Count - 1);

        return last;
    }

    /// <summary>
    /// Removes all null elements from the list.
    /// </summary>
    public static void RemoveNulls<T>(this List<T> list)
        where T : class
    {
        list?.RemoveAll(item => item == null);
    }

    /// <summary>
    /// Removes duplicate elements while preserving the first occurrence.
    /// </summary>
    public static void RemoveDuplicates<T>(this List<T> list)
    {
        if (list == null)
            return;

        var seen = new HashSet<T>();
        list.RemoveAll(item => !seen.Add(item));
    }

    /// <summary>
    /// Removes elements at the specified indexes.
    /// </summary>
    public static void RemoveByIndex<T>(this List<T> list, params int[] indices)
    {
        if (list == null || indices == null || indices.Length == 0)
            return;

        var sortedIndices = indices.Where(i => i >= 0 && i < list.Count)
                                   .Distinct()
                                   .OrderByDescending(i => i);

        foreach (var index in sortedIndices)
            list.RemoveAt(index);
    }

    /// <summary>
    /// Retains only elements contained in the specified collection.
    /// </summary>
    public static void RetainAll<T>(this List<T> list, IEnumerable<T> toKeep)
    {
        if (list == null || toKeep == null)
            return;

        var set = new HashSet<T>(toKeep);
        list.RemoveAll(item => !set.Contains(item));
    }

    /// <summary>
    /// Swaps two elements in the list.
    /// </summary>
    public static void Swap<T>(this IList<T> list, int i, int j)
    {
        if (list == null || i < 0 || j < 0 || i >= list.Count || j >= list.Count)
            return;

        (list[i], list[j]) = (list[j], list[i]);
    }

    /// <summary>
    /// Reverses the elements of the list in place.
    /// </summary>
    public static void Reverse<T>(this IList<T> list)
    {
        if (list.IsNullOrEmpty())
            return;

        var count = list.Count;

        for (int i = 0; i < count / 2; i++)
            list.Swap(i, count - 1 - i);
    }

    /// <summary>
    /// Randomly shuffles the elements of the list using the Fisher-Yates algorithm.
    /// </summary>
    public static void Shuffle<T>(this IList<T> list)
    {
        if (list.IsNullOrEmpty())
            return;

        lock (_random)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                list.Swap(i, j);
            }
        }
    }

    /// <summary>
    /// Rotates the elements of the list to the left.
    /// </summary>
    public static void RotateLeft<T>(this IList<T> list, int n)
    {
        if (list.IsNullOrEmpty())
            return;

        n = (n % list.Count + list.Count) % list.Count;

        if (n == 0)
            return;

        var temp = new T[n];

        for (int i = 0; i < n; i++)
            temp[i] = list[i];

        for (int i = n; i < list.Count; i++)
            list[i - n] = list[i];

        for (int i = 0; i < n; i++)
            list[list.Count - n + i] = temp[i];
    }

    /// <summary>
    /// Rotates the elements of the list to the right.
    /// </summary>
    public static void RotateRight<T>(this IList<T> list, int n)
    {
        if (list.IsNullOrEmpty())
            return;

        n = (n % list.Count + list.Count) % list.Count;

        if (n == 0)
            return;

        list.RotateLeft(list.Count - n);
    }
}
