using System.Collections;
using System.Xml;

namespace SunEyeVision.CodeBuild;

internal class TemplateType
{
	private string name;

	private Hashtable pairs = new Hashtable();

	public TemplateType(XmlElement enumType)
	{
		name = enumType.GetAttribute("name");
		foreach (XmlElement childNode in enumType.ChildNodes)
		{
			pairs[childNode.GetAttribute("name")] = childNode.GetAttribute("value");
		}
	}
}
