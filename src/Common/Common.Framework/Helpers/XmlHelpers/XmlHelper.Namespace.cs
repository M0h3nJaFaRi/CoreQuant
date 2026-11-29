using System.Xml;

namespace Common.Framework.Helpers.XmlHelpers;
public static partial class XmlHelper
{
    /// <summary>
    /// Gets the namespace URI associated with an XML element.
    /// </summary>
    /// <param name="element">The XML element.</param>
    /// <returns>The element's namespace URI.</returns>
    public static string GetNamespace(XmlElement element) => element.NamespaceURI;

    /// <summary>
    /// Replaces an element with an equivalent element in the specified namespace.
    /// </summary>
    /// <param name="element">The element to update.</param>
    /// <param name="ns">The namespace URI.</param>
    public static void SetNamespace(XmlElement element, string ns)
    {
        var doc = element.OwnerDocument;
        var newElement = doc.CreateElement(element.Prefix, element.LocalName, ns);
        newElement.InnerXml = element.InnerXml;

        foreach (XmlAttribute attribute in element.Attributes)
        {
            var importedAttribute = (XmlAttribute)doc.ImportNode(attribute, true);
            newElement.Attributes.Append(importedAttribute);
        }

        element.ParentNode.ReplaceChild(newElement, element);
    }

    /// <summary>
    /// Adds a namespace declaration to the document's root element.
    /// </summary>
    /// <param name="doc">The XML document to update.</param>
    /// <param name="prefix">The namespace prefix.</param>
    /// <param name="ns">The namespace URI.</param>
    public static void AddNamespace(XmlDocument doc, string prefix, string ns)
        => doc.DocumentElement.SetAttribute($"xmlns:{prefix}", ns);
}