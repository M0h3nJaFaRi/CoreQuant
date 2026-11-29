using System.Text.Json;
using System.Text.Json.Nodes;

namespace CsharpGalexy.LibraryExtention.Helpers.Json;
public static partial class JsonHelper
{
    /// <summary>
    /// Serializes an object into a JSON string.
    /// Returns null if serialization fails.
    /// </summary>
    public static string ToJson(this object value, JsonSerializerOptions options = null)
    {
        if (value == null)
            return null;

        try
        {
            return JsonSerializer.Serialize(value, options ?? new JsonSerializerOptions());
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Deserializes a JSON string into the specified type using the supplied options.
    /// Returns the default value if deserialization fails.
    /// </summary>
    /// <remarks>
    /// The options parameter is required to avoid an overload ambiguity with
    /// the parameterless-options ParseTo overload.
    /// </remarks>
    public static T ParseTo<T>(this string str, JsonSerializerOptions options)
    {
        if (string.IsNullOrEmpty(str))
            return default(T);

        try
        {
            return JsonSerializer.Deserialize<T>(str, options);
        }
        catch
        {
            return default(T);
        }
    }

    /// <summary>
    /// Deserializes a JSON string into the specified type using default options.
    /// Writes the error message to the console if deserialization fails.
    /// </summary>
    public static T ParseTo<T>(this string str)
    {
        if (string.IsNullOrEmpty(str))
            return default(T);

        try
        {
            return JsonSerializer.Deserialize<T>(str);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ParseTo Error: {ex.Message}");
            return default(T);
        }
    }

    /// <summary>
    /// Serializes an enumerable into a JSON array string.
    /// </summary>
    public static string ArrayToJson<T>(IEnumerable<T> list, bool pretty = false)
    {
        return JsonSerializer.Serialize(
            list,
            pretty ? PrettyPrintOptions : MinifyOptions);
    }

    /// <summary>
    /// Deserializes a JSON array string into a list.
    /// Returns an empty list if deserialization fails.
    /// </summary>
    public static List<T> JsonToArray<T>(string jsonString)
    {
        try
        {
            return JsonSerializer.Deserialize<List<T>>(jsonString)
                   ?? new List<T>();
        }
        catch
        {
            return new List<T>();
        }
    }

    /// <summary>
    /// Deserializes a JSON object into a dictionary of JSON nodes.
    /// Returns an empty dictionary if parsing fails.
    /// </summary>
    public static Dictionary<string, JsonNode> JsonToMap(string jsonString)
    {
        try
        {
            var node = JsonNode.Parse(jsonString);

            return node is JsonObject obj
                ? obj.ToDictionary(property => property.Key, property => property.Value)
                : new Dictionary<string, JsonNode>();
        }
        catch
        {
            return new Dictionary<string, JsonNode>();
        }
    }

    /// <summary>
    /// Serializes an object into an indented JSON string.
    /// </summary>
    public static string ToPrettyJson<T>(T obj)
    {
        return JsonSerializer.Serialize(obj, PrettyPrintOptions);
    }

    /// <summary>
    /// Creates a deep copy of an object through JSON serialization and deserialization.
    /// </summary>
    public static T CloneJson<T>(T obj)
    {
        var jsonString = JsonSerializer.Serialize(obj);
        return JsonSerializer.Deserialize<T>(jsonString);
    }
}