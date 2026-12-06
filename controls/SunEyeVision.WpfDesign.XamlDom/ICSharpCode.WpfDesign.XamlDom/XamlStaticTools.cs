using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// Static methods to help with designer operations which require access to internal Xaml elements.
/// </summary>
public static class XamlStaticTools
{
	/// <summary>
	/// Gets the Xaml string of the <paramref name="xamlObject" />
	/// </summary>
	/// <param name="xamlObject">The object whose Xaml is requested.</param>
	public static string GetXaml(XamlObject xamlObject)
	{
		if (xamlObject != null)
		{
			XmlNode xmlNode = xamlObject.XmlElement.CloneNode(deep: true);
			Dictionary<string, XmlAttribute> dictionary = xmlNode.Attributes.Cast<XmlAttribute>().ToDictionary((XmlAttribute x) => x.Name);
			List<XmlAttribute> list = new List<XmlAttribute>();
			for (XamlObject parentObject = xamlObject.ParentObject; parentObject != null; parentObject = parentObject.ParentObject)
			{
				foreach (XmlAttribute attribute in parentObject.XmlElement.Attributes)
				{
					if (attribute.Name.StartsWith("xmlns:") && !dictionary.ContainsKey(attribute.Name))
					{
						xmlNode.Attributes.Append((XmlAttribute)attribute.CloneNode(deep: false));
						dictionary.Add(attribute.Name, attribute);
					}
				}
			}
			return xmlNode.OuterXml;
		}
		return null;
	}
}
