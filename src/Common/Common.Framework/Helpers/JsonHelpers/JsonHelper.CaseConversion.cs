using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace CsharpGalexy.LibraryExtention.Helpers.Json;
public static partial class JsonHelper
{
    /// <summary>
    /// Converts all JSON property names recursively to camelCase.
    /// </summary>
    public static string ConvertKeysToCamelCase(string jsonString)
    {
        if (!IsValidJson(jsonString))
            return jsonString;

        try
        {
            var root = JsonNode.Parse(jsonString);

            ConvertKeysRecursive(
                root,
                key => string.IsNullOrEmpty(key)
                    ? key
                    : char.ToLowerInvariant(key[0]) + key.Substring(1));

            return root?.ToJsonString(PrettyPrintOptions) ?? "null";
        }
        catch
        {
            return jsonString;
        }
    }

    /// <summary>
    /// Converts all JSON property names recursively to snake_case.
    /// </summary>
    public static string ConvertKeysToSnakeCase(string jsonString)
    {
        if (!IsValidJson(jsonString))
            return jsonString;

        try
        {
            var root = JsonNode.Parse(jsonString);

            ConvertKeysRecursive(root, key => Regex.Replace(key, "([a-z0-9])([A-Z])", "$1_$2").ToLowerInvariant());

            return root?.ToJsonString(PrettyPrintOptions) ?? "null";
        }
        catch
        {
            return jsonString;
        }
    }
}