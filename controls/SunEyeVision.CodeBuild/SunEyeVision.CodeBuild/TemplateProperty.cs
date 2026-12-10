using System.Xml;

namespace SunEyeVision.CodeBuild;

internal class TemplateProperty
{
	private string name;

	private string localizedName;

	private string type;

	private string category;

	private string description;

	private string defaultValue;

	public TemplateProperty(XmlElement propertyElement)
	{
		name = propertyElement.GetAttribute("name");
		localizedName = propertyElement.GetAttribute("localizedName");
		type = propertyElement.GetAttribute("type");
		category = propertyElement.GetAttribute("category");
		description = propertyElement.GetAttribute("description");
		defaultValue = propertyElement.GetAttribute("defaultValue");
	}
}
