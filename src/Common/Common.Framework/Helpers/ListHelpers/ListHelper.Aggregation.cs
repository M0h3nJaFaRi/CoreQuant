namespace Common.Framework.Helpers.Lists;

/// <summary>
/// Provides aggregation and counting methods for collections.
/// </summary>
public static partial class ListHelper
{
    /// <summary>
    /// Returns the minimum element or the default value.
    /// </summary>
    public static T? Min<T>(this IEnumerable<T> source) where T : IComparable<T> => source == null ? default : Enumerable.Min(source);

    /// <summary>
    /// Returns the maximum element or the default value.
    /// </summary>
    public static T? Max<T>(this IEnumerable<T> source) where T : IComparable<T> => source == null ? default : Enumerable.Max(source);

    /// <summary>
    /// Calculates the sum of integer values.
    /// </summary>
    public static int SumInt(this IEnumerable<int> source) => source == null ? 0 : Enumerable.Sum(source);

    /// <summary>
    /// Calculates the sum of long values.
    /// </summary>
    public static long SumLong(this IEnumerable<long> source) => source == null ? 0L : Enumerable.Sum(source);

    /// <summary>
    /// Calculates the sum of double values.
    /// </summary>
    public static double SumDouble(this IEnumerable<double> source) => source == null ? 0.0 : Enumerable.Sum(source);

    /// <summary>
    /// Calculates the average of double values.
    /// Returns zero when the collection is empty or null.
    /// </summary>
    public static double Average(this IEnumerable<double> source) => source == null || !source.Any() ? 0.0 : Enumerable.Average(source);

    /// <summary>
    /// Counts the elements matching the specified predicate.
    /// </summary>
    public static int Count<T>(this IEnumerable<T> source, Func<T, bool> predicate) => source == null ? 0 : Enumerable.Count(source, predicate);

    /// <summary>
    /// Counts the number of distinct elements.
    /// </summary>
    public static int CountDistinct<T>(this IEnumerable<T> source) => source == null ? 0 : Enumerable.Distinct(source).Count();
}