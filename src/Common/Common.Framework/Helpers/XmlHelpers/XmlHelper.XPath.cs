using System.Xml;

namespace Common.Framework.Helpers.XmlHelpers;
public static partial class XmlHelper
{
    /// <summary>
    /// Evaluates an XPath expression and converts the result to a number.
    /// </summary>
    /// <param name="doc">The XML document to query.</param>
    /// <param name="xpath">The XPath expression.</param>
    /// <returns>The numeric XPath result.</returns>
    public static double XPathEvaluateNumber(XmlDocument doc, string xpath)
    {
        var navigator = doc.CreateNavigator();
        return (double)navigator.Evaluate(xpath);
    }

    /// <summary>
    /// Evaluates an XPath expression and converts the result to a string.
    /// </summary>
    /// <param name="doc">The XML document to query.</param>
    /// <param name="xpath">The XPath expression.</param>
    /// <returns>The string XPath result.</returns>
    public static string XPathEvaluateString(XmlDocument doc, string xpath)
    {
        var navigator = doc.CreateNavigator();
        return (string)navigator.Evaluate(xpath);
    }
}