using System.Xml;

namespace Common.Framework.Helpers.XmlHelpers;
public static partial class XmlHelper
{
    /// <summary>
    /// Gets the value of an attribute.
    /// </summary>
    /// <param name="element">The XML element.</param>
    /// <param name="attributeName">The attribute name.</param>
    /// <returns>The attribute value, or an empty string if the attribute does not exist.</returns>
    public static string GetAttribute(XmlElement element, string attributeName)
        => element.GetAttribute(attributeName);

    /// <summary>
    /// Sets or adds an attribute on an XML element.
    /// </summary>
    /// <param name="element">The XML element to update.</param>
    /// <param name="attributeName">The attribute name.</param>
    /// <param name="value">The attribute value.</param>
    public static void SetAttribute(XmlElement element, string attributeName, string value)
        => element.SetAttribute(attributeName, value);

    /// <summary>
    /// Removes an attribute from an XML element.
    /// </summary>
    /// <param name="element">The XML element to update.</param>
    /// <param name="attributeName">The attribute name.</param>
    public static void RemoveAttribute(XmlElement element, string attributeName)
        => element.RemoveAttribute(attributeName);
}