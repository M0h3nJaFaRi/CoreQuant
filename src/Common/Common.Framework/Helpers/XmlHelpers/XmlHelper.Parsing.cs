using System.Xml;

namespace Common.Framework.Helpers.XmlHelpers;
public static partial class XmlHelper
{
    /// <summary>
    /// Parses an XML string into an <see cref="XmlDocument"/>.
    /// </summary>
    /// <param name="xml">The XML content to parse.</param>
    /// <returns>The parsed XML document.</returns>
    public static XmlDocument Parse(string xml)
    {
        var doc = new XmlDocument();
        doc.LoadXml(xml);
        return doc;
    }

    /// <summary>
    /// Converts an <see cref="XmlDocument"/> to its XML string representation.
    /// </summary>
    /// <param name="doc">The XML document to convert.</param>
    /// <returns>The document's XML content.</returns>
    public static string ToXml(XmlDocument doc) => doc.OuterXml;
}