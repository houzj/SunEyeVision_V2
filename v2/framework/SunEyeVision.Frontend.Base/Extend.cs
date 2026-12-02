using System.Xml.Linq;

public static class Extend
{
	internal static string ElementName(this XElement element)
	{
		return element.Name.ToString();
	}

	internal static XAttribute GetAttribute(this XElement element, string name)
	{
		return element.Attribute(name);
	}
}
