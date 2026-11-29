using System.Xml;

namespace Common.Framework.Helpers.XmlHelpers;
public static partial class XmlHelper
{
    /// <summary>
    /// Gets the combined text content of an XML element.
    /// </summary>
    /// <param name="element">The XML element.</param>
    /// <returns>The element's inner text.</returns>
    public static string GetText(XmlElement element) => element.InnerText;

    /// <summary>
    /// Replaces the inner text of an XML element.
    /// </summary>
    /// <param name="element">The XML element to update.</param>
    /// <param name="value">The new text value.</param>
    public static void SetText(XmlElement element, string value) => element.InnerText = value;

    /// <summary>
    /// Creates and appends a child element.
    /// </summary>
    /// <param name="parent">The parent element.</param>
    /// <param name="name">The child element name.</param>
    /// <param name="innerText">Optional child text content.</param>
    /// <returns>The newly created child element.</returns>
    public static XmlElement AddElement(XmlElement parent, string name, string innerText = null)
    {
        var child = parent.OwnerDocument.CreateElement(name);
        if (!string.IsNullOrEmpty(innerText))
            child.InnerText = innerText;

        parent.AppendChild(child);
        return child;
    }

    /// <summary>
    /// Removes the first direct child element with the specified name.
    /// </summary>
    /// <param name="parent">The parent element.</param>
    /// <param name="childName">The child element name.</param>
    public static void RemoveElement(XmlElement parent, string childName)
    {
        var child = parent[childName];
        if (child != null)
            parent.RemoveChild(child);
    }

    /// <summary>
    /// Replaces an element, optionally changing its name and text.
    /// </summary>
    /// <param name="element">The element to update.</param>
    /// <param name="newName">Optional replacement element name.</param>
    /// <param name="newText">Optional replacement text content.</param>
    /// <remarks>
    /// When the name changes, the original node is replaced in its parent.
    /// The caller's reference continues to point to the original detached node.
    /// </remarks>
    public static void UpdateElement(XmlElement element, string newName = null, string newText = null)
    {
        if (!string.IsNullOrEmpty(newName))
        {
            var doc = element.OwnerDocument;
            var newElement = doc.CreateElement(newName);
            newElement.InnerXml = element.InnerXml;

            foreach (XmlAttribute attribute in element.Attributes)
                newElement.SetAttribute(attribute.Name, attribute.Value);

            element.ParentNode.ReplaceChild(newElement, element);
            element = newElement;
        }

        if (newText != null)
            element.InnerText = newText;
    }

    /// <summary>
    /// Creates a deep copy of an XML element.
    /// </summary>
    /// <param name="element">The element to copy.</param>
    /// <returns>A deep copy of the element.</returns>
    public static XmlElement CopyElement(XmlElement element)
        => (XmlElement)element.CloneNode(true);

    /// <summary>
    /// Moves an element under a new parent element.
    /// </summary>
    /// <param name="element">The element to move.</param>
    /// <param name="newParent">The destination parent element.</param>
    public static void MoveElement(XmlElement element, XmlElement newParent)
    {
        var copy = (XmlElement)element.CloneNode(true);
        newParent.AppendChild(copy);
        element.ParentNode.RemoveChild(element);
    }

    /// <summary>
    /// Renames an XML element while preserving its content and attributes.
    /// </summary>
    /// <param name="element">The element to rename.</param>
    /// <param name="newName">The new element name.</param>
    public static void RenameElement(XmlElement element, string newName)
    {
        var doc = element.OwnerDocument;
        var newElement = doc.CreateElement(newName);
        newElement.InnerXml = element.InnerXml;

        foreach (XmlAttribute attribute in element.Attributes)
            newElement.SetAttribute(attribute.Name, attribute.Value);

        element.ParentNode.ReplaceChild(newElement, element);
    }
}