using System.Xml.Serialization;

namespace SunEyeVision.FrontendUI.Wpf.Localized;

public class MappingItem
{
	[XmlAttribute("Category")]
	public string Category { get; set; }

	[XmlAttribute("Name")]
	public string Name { get; set; }

	[XmlAttribute("Display")]
	public string DisplayName { get; set; }
}
