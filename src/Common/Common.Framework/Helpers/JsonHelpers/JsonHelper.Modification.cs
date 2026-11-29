using System.Text.Json;
using System.Text.Json.Nodes;

namespace CsharpGalexy.LibraryExtention.Helpers.Json;
public static partial class JsonHelper
{
    /// <summary>
    /// Sets a nested JSON value using a dot-separated property path.
    /// Intermediate objects are created when they do not exist.
    /// </summary>
    public static JsonObject DeepSet(JsonObject jObject, string path, JsonNode value)
    {
        if (jObject == null || string.IsNullOrWhiteSpace(path))
            return jObject;

        var parts = path.Split('.');
        if (parts.Any(string.IsNullOrWhiteSpace))
            return jObject;

        JsonObject current = jObject;

        for (var i = 0; i < parts.Length; i++)
        {
            var key = parts[i];

            if (i == parts.Length - 1)
            {
                current[key] = value?.DeepClone();
            }
            else
            {
                if (current[key] is not JsonObject nextObject)
                {
                    nextObject = new JsonObject();
                    current[key] = nextObject;
                }

                current = nextObject;
            }
        }

        return jObject;
    }

    /// <summary>
    /// Adds or updates a value at the specified dot-separated path.
    /// Returns the original JSON string if the operation fails.
    /// </summary>
    public static string UpdateKey(string jsonString, string path, object newValue)
    {
        if (!IsValidJson(jsonString))
            return jsonString;

        try
        {
            var root = JsonNode.Parse(jsonString);

            if (root is not JsonObject jsonObject)
                return jsonString;

            var newNodeValue = JsonSerializer.SerializeToNode(newValue);

            DeepSet(jsonObject, path, newNodeValue);
            return jsonObject.ToJsonString(PrettyPrintOptions);
        }
        catch
        {
            return jsonString;
        }
    }

    /// <summary>
    /// Removes a property at the specified dot-separated path.
    /// Returns the original JSON string if the operation fails.
    /// </summary>
    public static string RemoveKey(string jsonString, string path)
    {
        if (!IsValidJson(jsonString) || string.IsNullOrWhiteSpace(path))
            return jsonString;

        try
        {
            var root = JsonNode.Parse(jsonString);

            if (root is not JsonObject jsonObject)
                return jsonString;

            var parts = path.Split('.');

            if (parts.Length == 1)
            {
                jsonObject.Remove(path);
            }
            else
            {
                var parentPath = string.Join(".", parts.Take(parts.Length - 1));
                var keyToRemove = parts[^1];

                if (DeepGetNode(jsonObject, parentPath) is JsonObject parentObject)
                    parentObject.Remove(keyToRemove);
            }

            return jsonObject.ToJsonString(PrettyPrintOptions);
        }
        catch
        {
            return jsonString;
        }
    }

    /// <summary>
    /// Removes all properties with null values recursively.
    /// Returns the original JSON string if the operation fails.
    /// </summary>
    public static string RemoveNulls(string jsonString)
    {
        if (!IsValidJson(jsonString))
            return jsonString;

        try
        {
            var root = JsonNode.Parse(jsonString);
            RemoveNullsRecursive(root);
            return root?.ToJsonString(PrettyPrintOptions) ?? "null";
        }
        catch
        {
            return jsonString;
        }
    }
}