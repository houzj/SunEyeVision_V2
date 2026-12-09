using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using SunEyeVision.CodeBuild.Define;

namespace SunEyeVision.CodeBuild;

public sealed class AddIn
{
	private IAddInTree addInTree;

	private Properties properties = new Properties();

	private List<Runtime> runtimes = new List<Runtime>();

	private List<string> bitmapResources = new List<string>();

	private List<string> stringResources = new List<string>();

	internal string addInFileName;

	private AddInManifest manifest = new AddInManifest();

	private Dictionary<string, ExtensionPath> paths = new Dictionary<string, ExtensionPath>();

	private AddInAction action = AddInAction.Disable;

	private bool enabled;

	private static bool hasShownErrorMessage;

	private string customErrorMessage;

	public IAddInTree AddInTree => addInTree;

	public string CustomErrorMessage
	{
		get
		{
			return customErrorMessage;
		}
		internal set
		{
			if (value != null)
			{
				Enabled = false;
			}
			customErrorMessage = value;
		}
	}

	public AddInAction Action
	{
		get
		{
			return action;
		}
		set
		{
			action = value;
		}
	}

	public IReadOnlyList<Runtime> Runtimes => runtimes;

	public string FileName
	{
		get
		{
			return addInFileName;
		}
		set
		{
			addInFileName = value;
		}
	}

	public string Name => properties["name"];

	public AddInManifest Manifest => manifest;

	public Dictionary<string, ExtensionPath> Paths => paths;

	public List<string> BitmapResources
	{
		get
		{
			return bitmapResources;
		}
		set
		{
			bitmapResources = value;
		}
	}

	public List<string> StringResources
	{
		get
		{
			return stringResources;
		}
		set
		{
			stringResources = value;
		}
	}

	public bool Enabled
	{
		get
		{
			return enabled;
		}
		set
		{
			enabled = value;
			Action = ((!value) ? AddInAction.Disable : AddInAction.Enable);
		}
	}

	internal AddIn(IAddInTree addInTree)
	{
		if (addInTree == null)
		{
			throw new ArgumentNullException("addInTree");
		}
		this.addInTree = addInTree;
	}

	public object CreateObject(string className)
	{
		Type type = FindType(className);
		if (type != null)
		{
			return Activator.CreateInstance(type);
		}
		return null;
	}

	public Type FindType(string className)
	{
		foreach (Runtime runtime in runtimes)
		{
			_ = runtime.IsHostApplicationAssembly;
			Type type = runtime.FindType(className);
			if (type != null)
			{
				return type;
			}
		}
		if (!hasShownErrorMessage)
		{
			hasShownErrorMessage = true;
		}
		return null;
	}

	public override string ToString()
	{
		return "[AddIn: " + Name + "]";
	}

	private static void SetupAddIn(XmlReader reader, AddIn addIn, string hintPath)
	{
		while (reader.Read())
		{
			if (reader.NodeType != XmlNodeType.Element || !reader.IsStartElement())
			{
				continue;
			}
			switch (reader.LocalName)
			{
			case "StringResources":
			case "BitmapResources":
			{
				if (reader.AttributeCount != 1)
				{
					throw new AddInLoadException("BitmapResources requires ONE attribute.");
				}
				string item = StringParser.Parse(reader.GetAttribute("file"));
				if (reader.LocalName == "BitmapResources")
				{
					addIn.BitmapResources.Add(item);
				}
				else
				{
					addIn.StringResources.Add(item);
				}
				break;
			}
			case "Runtime":
				if (!reader.IsEmptyElement)
				{
					addIn.runtimes.AddRange(Runtime.ReadSection(reader, addIn, hintPath));
				}
				break;
			case "Include":
			{
				if (reader.AttributeCount != 1)
				{
					throw new AddInLoadException("Include requires ONE attribute.");
				}
				if (!reader.IsEmptyElement)
				{
					throw new AddInLoadException("Include nodes must be empty!");
				}
				if (hintPath == null)
				{
					throw new AddInLoadException("Cannot use include nodes when hintPath was not specified (e.g. when AddInManager reads a .addin file)!");
				}
				string text = Path.Combine(hintPath, reader.GetAttribute(0));
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.NameTable = reader.NameTable;
				xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
				using (XmlReader reader2 = XmlReader.Create(text, xmlReaderSettings))
				{
					SetupAddIn(reader2, addIn, Path.GetDirectoryName(text));
				}
				break;
			}
			case "Path":
			{
				if (reader.AttributeCount != 1)
				{
					throw new AddInLoadException("Import node requires ONE attribute.");
				}
				string attribute = reader.GetAttribute(0);
				ExtensionPath extensionPath = addIn.GetExtensionPath(attribute);
				if (!reader.IsEmptyElement)
				{
					ExtensionPath.SetUp(extensionPath, reader, "Path");
				}
				break;
			}
			case "Manifest":
				addIn.Manifest.ReadManifestSection(reader, hintPath);
				break;
			default:
				throw new AddInLoadException("Unknown root path node:" + reader.LocalName);
			}
		}
	}

	public ExtensionPath GetExtensionPath(string pathName)
	{
		if (!paths.ContainsKey(pathName))
		{
			return paths[pathName] = new ExtensionPath(pathName, this);
		}
		return paths[pathName];
	}

	public static AddIn Load(IAddInTree addInTree, TextReader textReader, string hintPath = null, XmlNameTable nameTable = null)
	{
		if (nameTable == null)
		{
			nameTable = new NameTable();
		}
		try
		{
			AddIn addIn = new AddIn(addInTree);
			using (XmlTextReader xmlTextReader = new XmlTextReader(textReader, nameTable))
			{
				while (xmlTextReader.Read())
				{
					if (xmlTextReader.IsStartElement())
					{
						string localName = xmlTextReader.LocalName;
						if (!(localName == "AddIn"))
						{
							throw new AddInLoadException("Unknown add-in file.");
						}
						addIn.properties = Properties.ReadFromAttributes(xmlTextReader);
						SetupAddIn(xmlTextReader, addIn, hintPath);
					}
				}
			}
			return addIn;
		}
		catch (XmlException ex)
		{
			throw new Exception(ex.Message, ex);
		}
	}

	public static AddIn Load(IAddInTree addInTree, string fileName, XmlNameTable nameTable = null)
	{
		try
		{
			using TextReader textReader = File.OpenText(fileName);
			AddIn addIn = Load(addInTree, textReader, Path.GetDirectoryName(fileName), nameTable);
			addIn.addInFileName = fileName;
			return addIn;
		}
		catch
		{
			throw;
		}
	}
}
