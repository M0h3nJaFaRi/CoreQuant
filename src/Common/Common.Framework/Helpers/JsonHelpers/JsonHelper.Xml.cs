using System.Xml.Linq;
using System.Text.Json;

namespace CsharpGalexy.LibraryExtention.Helpers.Json;
public static partial class JsonHelper
{
    /// <summary>
    /// Converts an XML string into a JSON representation.
    /// Returns a JSON error object if conversion fails.
    /// </summary>
    public static string XmlToJson(string xmlString)
    {
        try
        {
            var document = XDocument.Parse(xmlString);

            return JsonSerializer.Serialize(
                document,
                new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            return JsonSerializer.Serialize(new
            {
                Error = $"XML conversion failed: {ex.Message}"
            });
        }
    }

    /// <summary>
    /// Converts a JSON string into XML.
    /// This method is currently a placeholder and returns an empty string.
    /// </summary>
    public static string JsonToXml(string jsonString, string rootNodeName = "root")
    {
        return string.Empty;
    }
}