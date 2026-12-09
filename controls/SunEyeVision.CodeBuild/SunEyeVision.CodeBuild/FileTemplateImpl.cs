using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;

namespace SunEyeVision.CodeBuild;

internal class FileTemplateImpl : TemplateBase, ICategory
{
	private string author;

	private string name;

	private string category;

	private string languagename;

	private IImage icon;

	private string description;

	private string wizardpath;

	private string defaultName;

	private string subcategory;

	private bool newFileDialogVisible = true;

	private List<FileDescriptionTemplate> files = new List<FileDescriptionTemplate>();

	private List<TemplateProperty> properties = new List<TemplateProperty>();

	private List<TemplateType> customTypes = new List<TemplateType>();

	private List<ReferenceProjectItem> requiredAssemblyReferences = new List<ReferenceProjectItem>();

	private XmlElement fileoptions;

	private Action<FileTemplateResult> createActions;

	private Action<FileTemplateResult> openActions;

	public override string Name => name;

	public override string DisplayName => StringParser.Parse(name);

	public string Category => category;

	public string Subcategory => subcategory;

	public override IImage Icon => icon;

	public override string Description => description;

	public FileTemplateImpl(XmlDocument doc, IReadOnlyFileSystem fileSystem)
	{
		author = doc.DocumentElement.GetAttribute("author");
		XmlElement xmlElement = doc.DocumentElement["Config"];
		name = xmlElement.GetAttribute("name");
		icon = TemplateIconLoader.GetImage(xmlElement.GetAttribute("icon"));
		category = xmlElement.GetAttribute("category");
		defaultName = xmlElement.GetAttribute("defaultname");
		languagename = xmlElement.GetAttribute("language");
		if (xmlElement.HasAttribute("subcategory"))
		{
			subcategory = xmlElement.GetAttribute("subcategory");
		}
		string attribute = xmlElement.GetAttribute("newfiledialogvisible");
		if (attribute != null && attribute.Length != 0 && attribute.Equals("false", StringComparison.OrdinalIgnoreCase))
		{
			newFileDialogVisible = false;
		}
		if (doc.DocumentElement["Description"] != null)
		{
			description = doc.DocumentElement["Description"].InnerText;
		}
		if (xmlElement["Wizard"] != null)
		{
			wizardpath = xmlElement["Wizard"].Attributes["path"].InnerText;
		}
		if (doc.DocumentElement["Properties"] != null)
		{
			foreach (XmlElement item in doc.DocumentElement["Properties"].SelectNodes("Property"))
			{
				properties.Add(new TemplateProperty(item));
			}
		}
		if (doc.DocumentElement["Types"] != null)
		{
			foreach (XmlElement item2 in doc.DocumentElement["Types"].SelectNodes("Type"))
			{
				customTypes.Add(new TemplateType(item2));
			}
		}
		if (doc.DocumentElement["References"] != null)
		{
			foreach (XmlElement item3 in doc.DocumentElement["References"].SelectNodes("Reference"))
			{
				if (!item3.HasAttribute("include"))
				{
					throw new InvalidDataException("Reference without 'include' attribute!");
				}
				ReferenceProjectItem referenceProjectItem = new ReferenceProjectItem(null, item3.GetAttribute("include"));
				referenceProjectItem.SetMetadata("HintPath", item3.GetAttribute("hintPath"));
				XmlElement xmlElement3 = item3.GetElementsByTagName("RequiredTargetFramework").OfType<XmlElement>().FirstOrDefault();
				if (xmlElement3 != null)
				{
					referenceProjectItem.SetMetadata("RequiredTargetFramework", xmlElement3.Value);
				}
				requiredAssemblyReferences.Add(referenceProjectItem);
			}
		}
		if (doc.DocumentElement["CreateActions"] != null)
		{
			foreach (XmlElement item4 in doc.DocumentElement["CreateActions"])
			{
				Action<FileTemplateResult> action = ReadAction(item4);
				if (action != null)
				{
					createActions = (Action<FileTemplateResult>)Delegate.Combine(createActions, action);
				}
			}
		}
		if (doc.DocumentElement["Actions"] != null)
		{
			foreach (XmlElement item5 in doc.DocumentElement["Actions"])
			{
				Action<FileTemplateResult> action2 = ReadAction(item5);
				if (action2 != null)
				{
					openActions = (Action<FileTemplateResult>)Delegate.Combine(openActions, action2);
				}
			}
		}
		fileoptions = doc.DocumentElement["AdditionalOptions"];
		foreach (XmlNode childNode in doc.DocumentElement["Files"].ChildNodes)
		{
			if (childNode is XmlElement)
			{
				files.Add(new FileDescriptionTemplate((XmlElement)childNode, fileSystem));
			}
		}
	}

	private static Action<FileTemplateResult> ReadAction(XmlElement el)
	{
		return null;
	}
}
