using System.Text.Json.Nodes;

namespace CsharpGalexy.LibraryExtention.Helpers.Json;
public static partial class JsonHelper
{
    /// <summary>
    /// Flattens nested JSON objects into a dictionary using dot-separated paths.
    /// Array elements are represented using indexed paths.
    /// </summary>
    public static Dictionary<string, JsonNode> FlattenJson(string jsonString)
    {
        if (!IsValidJson(jsonString))
            return [];

        var token = JsonNode.Parse(jsonString);
        return FlattenRecursive(token, string.Empty);
    }

    /// <summary>
    /// Rebuilds a nested JSON object from a dictionary of dot-separated paths.
    /// </summary>
    public static string UnflattenJson(Dictionary<string, JsonNode> flattenedMap)
    {
        var root = new JsonObject();

        if (flattenedMap == null)
            return root.ToJsonString(PrettyPrintOptions);

        foreach (var item in flattenedMap)
            DeepSet(root, item.Key, item.Value);

        return root.ToJsonString(PrettyPrintOptions);
    }
}