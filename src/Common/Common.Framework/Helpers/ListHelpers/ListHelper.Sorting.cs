namespace Common.Framework.Helpers.Lists;

/// <summary>
/// Provides sorting methods for lists.
/// </summary>
public static partial class ListHelper
{
    /// <summary>
    /// Sorts the list in ascending natural order.
    /// </summary>
    public static void SortNatural<T>(this IList<T> list)
    where T : IComparable<T>
    {
        if (list is List<T> concreteList)
            concreteList.Sort();
        else
            throw new NotSupportedException("SortNatural only supports List<T>.");
    }

    /// <summary>
    /// Sorts the list in descending order.
    /// </summary>
    public static void SortReverse<T>(this IList<T> list)
    where T : IComparable<T>
    {
        if (list is List<T> concreteList)
            concreteList.Sort((x, y) => y.CompareTo(x));
        else
            throw new NotSupportedException("SortReverse only supports List<T>.");
    }

    /// <summary>
    /// Sorts the list using the specified comparison delegate.
    /// </summary>
    public static void SortBy<T>(this IList<T> list,Comparison<T> comparison)
    {
        if (list is List<T> concreteList)
            concreteList.Sort(comparison);
        else
            throw new NotSupportedException("SortBy only supports List<T>.");
    }
}