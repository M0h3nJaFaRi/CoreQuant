using System.Xml;
using System.Xml.Xsl;

namespace Common.Framework.Helpers.XmlHelpers;
public static partial class XmlHelper
{
    /// <summary>
    /// Transforms an XML document using an XSLT stylesheet.
    /// </summary>
    /// <param name="doc">The source XML document.</param>
    /// <param name="xsltPath">The path to the XSLT stylesheet.</param>
    /// <returns>The transformation output as a string.</returns>
    public static string TransformXslt(XmlDocument doc, string xsltPath)
    {
        var xslt = new XslCompiledTransform();
        xslt.Load(xsltPath);

        using var stringWriter = new StringWriter();
        xslt.Transform(doc, null, stringWriter);
        return stringWriter.ToString();
    }

    /// <summary>
    /// Transforms an XML document into HTML using an XSLT stylesheet.
    /// </summary>
    /// <param name="doc">The source XML document.</param>
    /// <param name="xsltPath">The path to the XSLT stylesheet.</param>
    /// <returns>The generated HTML content.</returns>
    public static string TransformToHtml(XmlDocument doc, string xsltPath)
        => TransformXslt(doc, xsltPath);
}