using System.Xml;
using System.Text;

namespace Common.Framework.Helpers.XmlHelpers;
public static partial class XmlHelper
{
    /// <summary>
    /// Formats an XML document with indentation.
    /// </summary>
    /// <param name="doc">The XML document to format.</param>
    /// <returns>Indented XML content.</returns>
    public static string ToPrettyXml(XmlDocument doc)
    {
        using var stringWriter = new StringWriter();
        using var xmlTextWriter = new XmlTextWriter(stringWriter)
        {
            Formatting = Formatting.Indented
        };

        doc.WriteTo(xmlTextWriter);
        return stringWriter.ToString();
    }

    /// <summary>
    /// Removes formatting whitespace from an XML string.
    /// </summary>
    /// <param name="xml">The XML content to minify.</param>
    /// <returns>Minified XML content.</returns>
    public static string Minify(string xml)
    {
        var doc = new XmlDocument();
        doc.LoadXml(xml);

        using var stringWriter = new StringWriter();
        using var xmlTextWriter = new XmlTextWriter(stringWriter)
        {
            Formatting = Formatting.None
        };

        doc.WriteTo(xmlTextWriter);
        return stringWriter.ToString();
    }

    /// <summary>
    /// Serializes an XML document to UTF-8 text.
    /// </summary>
    /// <param name="doc">The XML document to serialize.</param>
    /// <returns>The serialized XML content.</returns>
    /// <remarks>
    /// This method serializes the document but does not implement standards-compliant XML canonicalization.
    /// </remarks>
    public static string Canonicalize(XmlDocument doc)
    {
        using var memoryStream = new MemoryStream();
        doc.Save(memoryStream);
        return Encoding.UTF8.GetString(memoryStream.ToArray());
    }
}