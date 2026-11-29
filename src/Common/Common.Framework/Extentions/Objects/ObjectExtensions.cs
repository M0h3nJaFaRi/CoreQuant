namespace Common.Framework.Extentions.Objects;
public static class ObjectExtensions
{
    /// <summary>
    /// Determines whether the specified object is null.
    /// </summary>
    /// <param name="obj">The object to check.</param>
    /// <returns><see langword="true"/> if the object is null; otherwise, <see langword="false"/>.</returns>
    public static bool IsNull(this object obj) => obj is null;

    /// <summary>
    /// Determines whether the specified object is not null.
    /// </summary>
    /// <param name="obj">The object to check.</param>
    /// <returns><see langword="true"/> if the object is not null; otherwise, <see langword="false"/>.</returns>
    public static bool IsNotNull(this object obj) => obj is not null;

    /// <summary>
    /// Safely evaluates a selector against the specified object and checks whether the result is not null.
    /// Returns false if the source object is null or a <see cref="NullReferenceException"/> occurs.
    /// </summary>
    /// <typeparam name="T">The source object type.</typeparam>
    /// <param name="obj">The source object.</param>
    /// <param name="selector">A function that selects a value from the source object.</param>
    /// <returns>
    /// <see langword="true"/> if the source object and selected value are not null;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool IsSafe<T>(this T obj, Func<T, object> selector)
    {
        if (obj == null) return false;

        try
        {
            var value = selector(obj);
            return value != null;
        }
        catch (NullReferenceException)
        {
            return false;
        }
    }

    /// <summary>
    /// Safely retrieves a value from the specified source object.
    /// Returns the default value of the result type when the source is null.
    /// </summary>
    /// <typeparam name="TSource">The source object type.</typeparam>
    /// <typeparam name="TResult">The selected result type.</typeparam>
    /// <param name="source">The source object.</param>
    /// <param name="selector">A function that retrieves a value from the source object.</param>
    /// <returns>
    /// The selected value when the source is not null;
    /// otherwise, the default value of <typeparamref name="TResult"/>.
    /// </returns>
    public static TResult SafeGet<TSource, TResult>(this TSource source, Func<TSource, TResult> selector)
    where TSource : class
    {
        return source == null ? default : selector(source);
    }
}