using System.Text.Json;
using System.Text.Json.Nodes;

namespace CsharpGalexy.LibraryExtention.Helpers.Json;
public static partial class JsonHelper
{
    /// <summary>
    /// Formats a valid JSON string using indentation.
    /// Returns the original string if parsing or formatting fails.
    /// </summary>
    public static string FormatJson(string jsonString)
    {
        if (!IsValidJson(jsonString))
            return jsonString;

        try
        {
            var node = JsonNode.Parse(jsonString);
            return node.ToJsonString(PrettyPrintOptions);
        }
        catch
        {
            return jsonString;
        }
    }

    /// <summary>
    /// Removes unnecessary whitespace from a valid JSON string.
    /// Returns the original string if parsing or formatting fails.
    /// </summary>
    public static string MinifyJson(string jsonString)
    {
        if (!IsValidJson(jsonString))
            return jsonString;

        try
        {
            var node = JsonNode.Parse(jsonString);
            return node.ToJsonString(MinifyOptions);
        }
        catch
        {
            return jsonString;
        }
    }

    /// <summary>
    /// Escapes a string so that it can safely be represented as a JSON string value.
    /// </summary>
    public static string EscapeJsonString(string rawString)
    {
        return JsonSerializer.Serialize(rawString);
    }
}