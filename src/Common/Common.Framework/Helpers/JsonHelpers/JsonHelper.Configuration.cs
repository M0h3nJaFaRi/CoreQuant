using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Encodings.Web;

namespace CsharpGalexy.LibraryExtention.Helpers.Json;

public static partial class JsonHelper
{
    /// <summary>
    /// Gets the default JSON serialization options used for formatted output.
    /// </summary>
    private static readonly JsonSerializerOptions PrettyPrintOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    /// <summary>
    /// Gets the default JSON serialization options used for compact output.
    /// </summary>
    private static readonly JsonSerializerOptions MinifyOptions = new()
    {
        WriteIndented = false
    };

    /// <summary>
    /// Retrieves a JSON node by a dot-separated property path.
    /// </summary>
    private static JsonNode DeepGetNode(JsonNode root, string path)
    {
        if (root == null || string.IsNullOrWhiteSpace(path))
            return null;

        var parts = path.Split('.');
        JsonNode currentNode = root;

        foreach (var part in parts)
        {
            if (currentNode is not JsonObject obj ||
                !obj.TryGetPropertyValue(part, out currentNode))
            {
                return null;
            }
        }

        return currentNode;
    }

    /// <summary>
    /// Removes properties with null values recursively from JSON objects and arrays.
    /// </summary>
    private static void RemoveNullsRecursive(JsonNode node)
    {
        if (node is JsonObject obj)
        {
            var keysToRemove = obj
                .Where(property => property.Value == null ||
                                   property.Value.GetValueKind() == JsonValueKind.Null)
                .Select(property => property.Key)
                .ToList();

            foreach (var key in keysToRemove)
                obj.Remove(key);

            foreach (var property in obj)
                RemoveNullsRecursive(property.Value);
        }
        else if (node is JsonArray array)
        {
            foreach (var item in array)
                RemoveNullsRecursive(item);
        }
    }

    /// <summary>
    /// Converts JSON object property names recursively using the supplied converter.
    /// </summary>
    private static void ConvertKeysRecursive(JsonNode node, Func<string, string> keyConverter)
    {
        if (node is JsonObject obj)
        {
            var properties = obj.ToList();
            obj.Clear();

            foreach (var property in properties)
            {
                var newName = keyConverter(property.Key);
                ConvertKeysRecursive(property.Value, keyConverter);
                obj.Add(newName, property.Value);
            }
        }
        else if (node is JsonArray array)
        {
            foreach (var item in array)
                ConvertKeysRecursive(item, keyConverter);
        }
    }

    /// <summary>
    /// Flattens a JSON node recursively into a dot-separated dictionary.
    /// </summary>
    private static Dictionary<string, JsonNode> FlattenRecursive(JsonNode node, string path)
    {
        var result = new Dictionary<string, JsonNode>();

        if (node is JsonObject obj)
        {
            foreach (var property in obj)
            {
                var newPath = string.IsNullOrEmpty(path)
                    ? property.Key
                    : $"{path}.{property.Key}";

                foreach (var item in FlattenRecursive(property.Value, newPath))
                    result.Add(item.Key, item.Value);
            }
        }
        else if (node is JsonArray array)
        {
            for (var i = 0; i < array.Count; i++)
            {
                var newPath = $"{path}[{i}]";

                if (array[i] is JsonValue)
                {
                    result.Add(newPath, array[i]);
                }
                else
                {
                    foreach (var item in FlattenRecursive(array[i], newPath))
                        result.Add(item.Key, item.Value);
                }
            }
        }
        else if (node is JsonValue)
        {
            result.Add(path, node);
        }

        return result;
    }
}
