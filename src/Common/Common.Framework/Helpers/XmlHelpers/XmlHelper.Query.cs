using System.Xml;

namespace Common.Framework.Helpers.XmlHelpers;
public static partial class XmlHelper
{
    /// <summary>
    /// Gets the document's root element.
    /// </summary>
    /// <param name="doc">The XML document.</param>
    /// <returns>The root element, or <see langword="null"/> if the document has no root element.</returns>
    public static XmlElement GetRoot(XmlDocument doc) => doc.DocumentElement;

    /// <summary>
    /// Selects a single element using an XPath expression.
    /// </summary>
    /// <param name="doc">The XML document to query.</param>
    /// <param name="xpath">The XPath expression.</param>
    /// <returns>The selected element, or <see langword="null"/> if no matching element exists.</returns>
    public static XmlElement GetElement(XmlDocument doc, string xpath)
        => doc.SelectSingleNode(xpath) as XmlElement;

    /// <summary>
    /// Selects all elements matching an XPath expression.
    /// </summary>
    /// <param name="doc">The XML document to query.</param>
    /// <param name="xpath">The XPath expression.</param>
    /// <returns>A list of matching elements.</returns>
    public static List<XmlElement> GetElements(XmlDocument doc, string xpath)
        => doc.SelectNodes(xpath)?.OfType<XmlElement>().ToList() ?? new List<XmlElement>();

    /// <summary>
    /// Determines whether an XPath expression matches any node.
    /// </summary>
    /// <param name="doc">The XML document to query.</param>
    /// <param name="xpath">The XPath expression.</param>
    /// <returns><see langword="true"/> if a matching node exists; otherwise, <see langword="false"/>.</returns>
    public static bool XPathExists(XmlDocument doc, string xpath)
        => doc.SelectSingleNode(xpath) != null;

    /// <summary>
    /// Selects the first node matching an XPath expression.
    /// </summary>
    /// <param name="doc">The XML document to query.</param>
    /// <param name="xpath">The XPath expression.</param>
    /// <returns>The matching node, or <see langword="null"/> if no match exists.</returns>
    public static XmlNode XPathSelect(XmlDocument doc, string xpath)
        => doc.SelectSingleNode(xpath);

    /// <summary>
    /// Selects all nodes matching an XPath expression.
    /// </summary>
    /// <param name="doc">The XML document to query.</param>
    /// <param name="xpath">The XPath expression.</param>
    /// <returns>A list of matching nodes.</returns>
    public static List<XmlNode> XPathSelectAll(XmlDocument doc, string xpath)
        => doc.SelectNodes(xpath)?.Cast<XmlNode>().ToList() ?? new List<XmlNode>();
}