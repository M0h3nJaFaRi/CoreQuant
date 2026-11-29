using System.Xml;

namespace Common.Framework.Helpers.XmlHelpers;
public static partial class XmlHelper
{
    /// <summary>
    /// Validates an XML document against an XSD schema file.
    /// </summary>
    /// <param name="doc">The XML document to validate.</param>
    /// <param name="xsdPath">The path to the XSD schema file.</param>
    /// <returns><see langword="true"/> if validation succeeds; otherwise, <see langword="false"/>.</returns>
    public static bool ValidateXsd(XmlDocument doc, string xsdPath)
    {
        var isValid = true;
        doc.Schemas.Add(null, xsdPath);
        doc.Validate((_, _) => isValid = false);
        return isValid;
    }

    /// <summary>
    /// Attempts validation using schemas already associated with the XML document.
    /// </summary>
    /// <param name="doc">The XML document to validate.</param>
    /// <returns><see langword="true"/> if validation succeeds; otherwise, <see langword="false"/>.</returns>
    /// <remarks>
    /// Despite the original method name, <see cref="XmlDocument.Validate(System.Xml.Schema.ValidationEventHandler)"/>
    /// performs XSD schema validation; it does not validate a DTD. The method name is retained for API compatibility.
    /// </remarks>
    public static bool ValidateDtd(XmlDocument doc)
    {
        var isValid = true;
        doc.Validate((_, _) => isValid = false);
        return isValid;
    }
}