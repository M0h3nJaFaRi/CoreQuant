namespace Common.Framework.Extentions.Enums;
public static partial class EnumExtensions
{
    /// <summary>
    /// Converts the values of an enum type into key-value pairs suitable for dropdown lists.
    /// </summary>
    /// <typeparam name="T">The enum type.</typeparam>
    /// <returns>A sequence containing each enum's integer value and display name.</returns>
    public static IEnumerable<KeyValuePair<int, string>> ToList<T>() where T : Enum
    {
        return Enum.GetValues(typeof(T)).Cast<T>().Select(e => new KeyValuePair<int, string>(Convert.ToInt32(e), e.GetDisplayName()));
    }

    /// <summary>
    /// Converts the values of an enum type into value-text tuples suitable for selection lists.
    /// </summary>
    /// <typeparam name="T">The enum type.</typeparam>
    /// <returns>A sequence containing each enum's integer value and display name.</returns>
    public static IEnumerable<(int Value, string Text)> ToSelectList<T>() where T : Enum
    {
        return Enum.GetValues(typeof(T))
                   .Cast<T>()
                   .Select(e => (Value: Convert.ToInt32(e), Text: e.GetDisplayName()));
    }

    /// <summary>
    /// Gets all values defined by the specified enum type.
    /// </summary>
    /// <typeparam name="T">The enum type.</typeparam>
    /// <returns>An array containing all enum values.</returns>
    public static T[] GetValues<T>() where T : Enum
    {
        return (T[])Enum.GetValues(typeof(T));
    }

    /// <summary>
    /// Gets all member names defined by the specified enum type.
    /// </summary>
    /// <typeparam name="T">The enum type.</typeparam>
    /// <returns>An array containing all enum member names.</returns>
    public static string[] GetNames<T>() where T : Enum
    {
        return Enum.GetNames(typeof(T));
    }

    /// <summary>
    /// Joins all values of an enum type into a comma-separated string.
    /// </summary>
    /// <typeparam name="T">The enum type.</typeparam>
    /// <returns>A comma-separated string containing the enum values.</returns>
    public static string EnumJoin<T>()
    {
        var values = (T[])Enum.GetValues(typeof(T));
        return string.Join(",", values.Select(x => x));
    }

    /// <summary>
    /// Converts the enum members into a dictionary keyed by their integer values.
    /// </summary>
    /// <param name="theEnum">An enum value used to identify the enum type.</param>
    /// <returns>A dictionary mapping integer enum values to their string representations.</returns>
    public static Dictionary<int, string> ToDict(this Enum theEnum)
    {
        return Enum.GetValues(theEnum.GetType())
                   .Cast<int>()
                   .ToDictionary(enumValue => enumValue, enumValue => enumValue.ToString());
    }
}