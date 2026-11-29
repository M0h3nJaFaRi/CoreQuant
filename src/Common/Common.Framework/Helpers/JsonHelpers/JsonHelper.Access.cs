using System.Text.Json;
using System.Text.Json.Nodes;

namespace CsharpGalexy.LibraryExtention.Helpers.Json;
public static partial class JsonHelper
{
    /// <summary>
    /// Retrieves a nested JSON value using a dot-separated property path.
    /// </summary>
    public static JsonNode DeepGet(string jsonString, string path)
    {
        if (!IsValidJson(jsonString))
            return null;

        try
        {
            var root = JsonNode.Parse(jsonString);
            return DeepGetNode(root, path);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Retrieves a string value at the specified path or returns the default value.
    /// </summary>
    public static string GetString(string jsonString, string path, string defaultValue = null)
    {
        var node = DeepGet(jsonString, path);

        return node?.GetValueKind() == JsonValueKind.String
            ? node.GetValue<string>()
            : defaultValue;
    }

    /// <summary>
    /// Retrieves an integer value at the specified path or returns the default value.
    /// </summary>
    public static int GetInt(string jsonString, string path, int defaultValue = 0)
    {
        var node = DeepGet(jsonString, path);

        if (node?.GetValueKind() != JsonValueKind.Number)
            return defaultValue;

        try
        {
            return node.GetValue<int>();
        }
        catch
        {
            return defaultValue;
        }
    }

    /// <summary>
    /// Retrieves a double value at the specified path or returns the default value.
    /// </summary>
    public static double GetDouble(string jsonString, string path, double defaultValue = 0.0)
    {
        var node = DeepGet(jsonString, path);

        if (node?.GetValueKind() != JsonValueKind.Number)
            return defaultValue;

        try
        {
            return node.GetValue<double>();
        }
        catch
        {
            return defaultValue;
        }
    }

    /// <summary>
    /// Retrieves a boolean value at the specified path or returns the default value.
    /// </summary>
    public static bool GetBoolean(string jsonString, string path, bool defaultValue = false)
    {
        var node = DeepGet(jsonString, path);

        return node?.GetValueKind() is JsonValueKind.True or JsonValueKind.False
            ? node.GetValue<bool>()
            : defaultValue;
    }

    /// <summary>
    /// Determines whether a value exists at the specified path.
    /// </summary>
    public static bool HasKey(string jsonString, string path)
    {
        return DeepGet(jsonString, path) != null;
    }

    /// <summary>
    /// Retrieves a JSON array at the specified path or returns an empty array.
    /// </summary>
    public static JsonArray GetJsonArray(string jsonString, string path)
    {
        var node = DeepGet(jsonString, path);
        return node as JsonArray ?? new JsonArray();
    }

    /// <summary>
    /// Retrieves a JSON object at the specified path or returns an empty object.
    /// </summary>
    public static JsonObject GetJsonObject(string jsonString, string path)
    {
        var node = DeepGet(jsonString, path);
        return node as JsonObject ?? new JsonObject();
    }
}