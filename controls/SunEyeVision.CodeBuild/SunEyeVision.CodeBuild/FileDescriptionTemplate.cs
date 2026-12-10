using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace SunEyeVision.CodeBuild;

internal class FileDescriptionTemplate
{
	private string name;

	private string language;

	private string content;

	private FileName binaryFileName;

	private string itemType;

	private Dictionary<string, string> metadata = new Dictionary<string, string>();

	private static readonly string[] knownAttributes = new string[5] { "name", "language", "buildAction", "src", "binary" };

	internal readonly IReadOnlyFileSystem FileSystem;

	public string Name => name;

	public string Content => content;

	public FileName BinaryFileName => binaryFileName;

	public FileDescriptionTemplate(XmlElement xml, IReadOnlyFileSystem fileSystem)
	{
		FileSystem = fileSystem;
		name = xml.GetAttribute("name");
		language = xml.GetAttribute("language");
		if (xml.HasAttribute("buildAction"))
		{
			itemType = xml.GetAttribute("buildAction");
		}
		foreach (XmlAttribute attribute in xml.Attributes)
		{
			string text = attribute.Name;
			if (!knownAttributes.Contains(text))
			{
				metadata[text] = attribute.Value;
			}
		}
		if (!xml.HasAttribute("src"))
		{
			content = xml.InnerText;
		}
	}

	public bool SetProjectItemProperties(ProjectItem projectItem)
	{
		if (projectItem == null)
		{
			throw new ArgumentNullException("projectItem");
		}
		if (itemType != null)
		{
			projectItem.ItemType = new ItemType(itemType);
		}
		foreach (KeyValuePair<string, string> item in metadata)
		{
			projectItem.SetMetadata(item.Key, StringParser.Parse(item.Value));
		}
		if (itemType == null)
		{
			return metadata.Count > 0;
		}
		return true;
	}
}
