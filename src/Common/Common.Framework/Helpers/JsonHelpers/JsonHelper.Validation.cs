using System.Text.Json;

namespace CsharpGalexy.LibraryExtention.Helpers.Json;
public static partial class JsonHelper
{
    /// <summary>
    /// Determines whether the supplied string contains a valid JSON object or array.
    /// </summary>
    public static bool IsValidJson(this string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return false;

        text = text.Trim();

        if (!((text.StartsWith('{') && text.EndsWith('}')) || (text.StartsWith('[') && text.EndsWith(']'))))
            return false;

        try
        {
            using var document = JsonDocument.Parse(text);
            return true;
        }
        catch
        {
            return false;
        }
    }
}