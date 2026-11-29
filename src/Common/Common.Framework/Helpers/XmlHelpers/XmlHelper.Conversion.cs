using System.Xml;

namespace Common.Framework.Helpers.XmlHelpers;
public static partial class XmlHelper
{
    /// <summary>
    /// Converts an XML element into a dictionary representation.
    /// Attributes are stored with an '@' prefix, text content under '#text', and repeated child elements as lists.
    /// </summary>
    /// <param name="element">The XML element to convert.</param>
    /// <returns>A dictionary containing the element's attributes and child elements.</returns>
    public static Dictionary<string, object> ToMap(XmlElement element)
    {
        var dictionary = new Dictionary<string, object>();

        foreach (XmlAttribute attribute in element.Attributes)
            dictionary[$"@{attribute.Name}"] = attribute.Value;

        foreach (XmlNode node in element.ChildNodes)
        {
            if (node is XmlElement child)
            {
                var value = ToMap(child);

                if (dictionary.TryGetValue(child.Name, out var existingValue))
                {
                    if (existingValue is List<Dictionary<string, object>> list)
                    {
                        list.Add(value);
                    }
                    else
                    {
                        dictionary[child.Name] = new List<Dictionary<string, object>>
                        {
                            (Dictionary<string, object>)existingValue,
                            value
                        };
                    }
                }
                else
                {
                    dictionary[child.Name] = value;
                }
            }
            else if (node is XmlText text)
            {
                dictionary["#text"] = text.Value;
            }
        }

        return dictionary;
    }
}