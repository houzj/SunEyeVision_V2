using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Input;
using System.Xml;
using Microsoft.Build.Construction;
using Microsoft.Build.Exceptions;

namespace SunEyeVision.CodeBuild;

internal sealed class ProjectDescriptor
{
	public delegate void AfterProjectCreationDelegate(IProject project);

	private class ProjectProperty
	{
		public string Name;

		public string Value;

		public string Configuration;

		public string Platform;

		public PropertyStorageLocations Location;

		public bool ValueIsLiteral;

		public ProjectProperty(string name, string value, string configuration, string platform, PropertyStorageLocations location)
		{
			Name = name;
			Value = value;
			Configuration = configuration;
			Platform = platform;
			Location = location;
		}
	}

	private string name;

	private string defaultPlatform;

	private string relativePath;

	private string languageName;

	private bool clearExistingImports;

	private List<KeyValuePair<string, string>> projectImports = new List<KeyValuePair<string, string>>();

	private string importsFailureMessage;

	private List<FileDescriptionTemplate> files = new List<FileDescriptionTemplate>();

	private List<ProjectItem> projectItems = new List<ProjectItem>();

	private List<ProjectProperty> projectProperties = new List<ProjectProperty>();

	private List<Action<IProject>> createActions = new List<Action<IProject>>();

	private List<Action<ProjectCreateInformation>> preCreateActions = new List<Action<ProjectCreateInformation>>();

	public event AfterProjectCreationDelegate AfterProjectCreationComplete;

	public ProjectDescriptor(XmlElement element, IReadOnlyFileSystem fileSystem)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		if (fileSystem == null)
		{
			throw new ArgumentNullException("fileSystem");
		}
		if (element.HasAttribute("name"))
		{
			name = element.GetAttribute("name");
		}
		else
		{
			name = "${ProjectName}";
		}
		if (element.HasAttribute("directory"))
		{
			relativePath = element.GetAttribute("directory");
		}
		languageName = element.GetAttribute("language");
		if (string.IsNullOrEmpty(languageName))
		{
			ProjectTemplateImpl.WarnAttributeMissing(element, "language");
		}
		defaultPlatform = element.GetAttribute("defaultPlatform");
		LoadElementChildren(element, fileSystem);
	}

	private void LoadElementChildren(XmlElement parentElement, IReadOnlyFileSystem fileSystem)
	{
		foreach (XmlElement item in ChildElements(parentElement))
		{
			LoadElement(item, fileSystem);
		}
	}

	private static IEnumerable<XmlElement> ChildElements(XmlElement parentElement)
	{
		return parentElement.ChildNodes.OfType<XmlElement>();
	}

	private void LoadElement(XmlElement node, IReadOnlyFileSystem fileSystem)
	{
		switch (node.Name)
		{
		case "Options":
			ProjectTemplateImpl.WarnObsoleteNode(node, "Options are no longer supported, use properties instead.");
			break;
		case "CreateActions":
			LoadCreateActions(node);
			break;
		case "PreCreateActions":
			LoadPreCreateActions(node);
			break;
		case "ProjectItems":
			LoadProjectItems(node);
			break;
		case "Files":
			LoadFiles(node, fileSystem);
			break;
		case "Imports":
			LoadImports(node);
			break;
		case "PropertyGroup":
			LoadPropertyGroup(node);
			break;
		default:
			throw new TemplateLoadException("Unknown node in <Project>: " + node.Name);
		case "Include":
			break;
		}
	}

	private void LoadCreateActions(XmlElement createActionsElement)
	{
		foreach (XmlElement item in createActionsElement)
		{
			Action<IProject> action = ReadAction(item);
			if (action != null)
			{
				createActions.Add(action);
			}
		}
	}

	private void LoadPreCreateActions(XmlElement preCreateActionsElement)
	{
		foreach (XmlElement item in preCreateActionsElement)
		{
			Action<ProjectCreateInformation> action = ReadAction(item);
			if (action != null)
			{
				preCreateActions.Add(action);
			}
		}
	}

	private static Action<object> ReadAction(XmlElement el)
	{
		string text = el.Name;
		if (text == "RunCommand")
		{
			if (el.HasAttribute("path"))
			{
				string path = el.GetAttribute("path");
				return (object project) =>
				{
					((ICommand)SD.AddInTree.BuildItem(path, null))?.Execute(project);
				};
			}
			ProjectTemplateImpl.WarnAttributeMissing(el, "path");
			return null;
		}
		throw new TemplateLoadException("Unknown node in <CreateActions>: " + el.Name);
	}

	private void LoadProjectItems(XmlElement projectItemsElement)
	{
		bool treatIncludeAsLiteral = string.Equals(projectItemsElement.GetAttribute("escapeValue"), "false", StringComparison.OrdinalIgnoreCase);
		foreach (XmlElement item in ChildElements(projectItemsElement))
		{
			ProjectItem projectItem = new UnknownProjectItem(null, item.Name, item.GetAttribute("Include"), treatIncludeAsLiteral);
			foreach (XmlElement item2 in ChildElements(item))
			{
				projectItem.SetMetadata(item2.Name, item2.InnerText);
			}
			projectItems.Add(projectItem);
		}
	}

	private void LoadPropertyGroup(XmlElement propertyGroupElement)
	{
		string attribute = propertyGroupElement.GetAttribute("configuration");
		string attribute2 = propertyGroupElement.GetAttribute("platform");
		PropertyStorageLocations propertyStorageLocations;
		if (string.IsNullOrEmpty(attribute) && string.IsNullOrEmpty(attribute2))
		{
			propertyStorageLocations = PropertyStorageLocations.Base;
		}
		else
		{
			propertyStorageLocations = PropertyStorageLocations.Unchanged;
			if (!string.IsNullOrEmpty(attribute))
			{
				propertyStorageLocations |= PropertyStorageLocations.ConfigurationSpecific;
			}
			if (!string.IsNullOrEmpty(attribute2))
			{
				propertyStorageLocations |= PropertyStorageLocations.PlatformSpecific;
			}
		}
		if (string.Equals(propertyGroupElement.GetAttribute("userFile"), "true", StringComparison.OrdinalIgnoreCase))
		{
			propertyStorageLocations |= PropertyStorageLocations.UserFile;
		}
		foreach (XmlElement item in ChildElements(propertyGroupElement))
		{
			ProjectProperty projectProperty = new ProjectProperty(item.Name, item.InnerText, attribute, attribute2, propertyStorageLocations);
			if (string.Equals(propertyGroupElement.GetAttribute("escapeValue"), "false", StringComparison.OrdinalIgnoreCase))
			{
				projectProperty.ValueIsLiteral = false;
			}
			else
			{
				projectProperty.ValueIsLiteral = true;
			}
			projectProperties.Add(projectProperty);
		}
	}

	private void LoadImports(XmlElement importsElement)
	{
		if (string.Equals(importsElement.GetAttribute("clear"), "true", StringComparison.OrdinalIgnoreCase))
		{
			clearExistingImports = true;
		}
		if (importsElement.HasAttribute("failureMessage"))
		{
			importsFailureMessage = importsElement.GetAttribute("failureMessage");
		}
		foreach (XmlElement item in ChildElements(importsElement))
		{
			TemplateLoadException.AssertAttributeExists(item, "Project");
			projectImports.Add(new KeyValuePair<string, string>(item.GetAttribute("Project"), item.HasAttribute("Condition") ? item.GetAttribute("Condition") : null));
		}
	}

	private void LoadFiles(XmlElement filesElement, IReadOnlyFileSystem fileSystem)
	{
		foreach (XmlElement item in ChildElements(filesElement))
		{
			files.Add(new FileDescriptionTemplate(item, fileSystem));
		}
	}

	public bool CreateProject(ProjectTemplateResult templateResults, string defaultLanguage, ISolutionFolder target)
	{
		ProjectTemplateOptions options = templateResults.Options;
		ISolution solution = templateResults.Options.Solution;
		IProject project = null;
		if (!string.IsNullOrEmpty(languageName))
		{
			_ = languageName;
		}
		ProjectBindingDescriptor projectBindingDescriptor = new ProjectBindingDescriptor(new CSharpProjectBinding(), "c#", ".csproj", Guid.Parse("fae04ec0-301f-11d3-bf4b-00c04f79efbc"), new string[1] { ".cs" });
		IProjectBinding projectBinding = projectBindingDescriptor?.Binding;
		if (projectBinding == null)
		{
			return false;
		}
		DirectoryName projectBasePath = GetProjectBasePath(options);
		string projectName = options.ProjectName;
		Directory.CreateDirectory(projectBasePath);
		FileName fileName = projectBasePath.CombineFile(projectName + projectBindingDescriptor.ProjectFileExtension);
		ProjectCreateInformation projectCreateInformation = new ProjectCreateInformation(solution, fileName);
		projectCreateInformation.TargetFramework = options.TargetFramework;
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(projectName))
		{
			char c = '.';
			for (int i = 0; i < projectName.Length; i++)
			{
				if (c == '.')
				{
					c = projectName[i];
					if (!char.IsLetter(c))
					{
						stringBuilder.Append('_');
					}
					else
					{
						stringBuilder.Append(c);
					}
				}
				else
				{
					c = projectName[i];
					if (!char.IsLetterOrDigit(c) && c != '.')
					{
						stringBuilder.Append('_');
					}
					else
					{
						stringBuilder.Append(c);
					}
				}
			}
		}
		projectCreateInformation.TypeGuid = projectBindingDescriptor.TypeGuid;
		projectCreateInformation.RootNamespace = stringBuilder.ToString();
		projectCreateInformation.ProjectName = projectName;
		RunPreCreateActions(projectCreateInformation);
		StringParserPropertyContainer.FileCreation["StandardNamespace"] = projectCreateInformation.RootNamespace;
		File.Exists(fileName);
		StringBuilder stringBuilder2 = new StringBuilder();
		foreach (FileDescriptionTemplate file in files)
		{
			string path = Path.Combine(projectBasePath, StringParser.Parse(file.Name, new StringTagPair("ProjectName", projectCreateInformation.ProjectName)));
			if (File.Exists(path))
			{
				if (stringBuilder2.Length > 0)
				{
					stringBuilder2.Append(", ");
				}
				stringBuilder2.Append(Path.GetFileName(path));
			}
		}
		bool flag = true;
		foreach (FileDescriptionTemplate file2 in files)
		{
			string text = Path.Combine(projectBasePath, StringParser.Parse(file2.Name, new StringTagPair("ProjectName", projectCreateInformation.ProjectName)));
			if (File.Exists(text) && !flag)
			{
				continue;
			}
			try
			{
				if (!Directory.Exists(Path.GetDirectoryName(text)))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(text));
				}
				if (!string.IsNullOrEmpty(file2.BinaryFileName))
				{
					File.Copy(file2.BinaryFileName, text, overwrite: true);
					continue;
				}
				StreamWriter streamWriter = new StreamWriter(File.Create(text), Encoding.GetEncoding(65001));
				try
				{
					string input = StringParser.Parse(file2.Content, new StringTagPair("ProjectName", options.ProjectName), new StringTagPair("SolutionName", "ere"), new StringTagPair("FileName", text));
					input = StringParser.Parse(input);
					streamWriter.Write(input);
				}
				catch
				{
				}
				finally
				{
					streamWriter.Close();
					streamWriter.Dispose();
				}
			}
			catch (Exception)
			{
			}
		}
		projectCreateInformation.InitializeTypeSystem = false;
		project = projectBinding.CreateProject(projectCreateInformation);
		if (!project.Items.IsReadOnly)
		{
			foreach (ProjectItem projectItem2 in projectItems)
			{
				ProjectItem projectItem = new UnknownProjectItem(project, StringParser.Parse(projectItem2.ItemType.ItemName), StringParser.Parse(projectItem2.Include, new StringTagPair("ProjectName", options.ProjectName), new StringTagPair("SolutionName", "ere")));
				foreach (string metadataName in projectItem2.MetadataNames)
				{
					string metadata = projectItem2.GetMetadata(metadataName);
					if (metadata.Contains("$(") || metadata.Contains("%"))
					{
						projectItem.SetMetadata(StringParser.Parse(metadataName), StringParser.Parse(metadata));
					}
					else
					{
						projectItem.SetEvaluatedMetadata(StringParser.Parse(metadataName), StringParser.Parse(metadata));
					}
				}
				project.Items.Add(projectItem);
			}
		}
		if (projectProperties.Count > 0)
		{
			if (!(project is MSBuildBasedProject))
			{
				throw new Exception("<PropertyGroup> may be only used in project templates for MSBuildBasedProjects");
			}
			foreach (ProjectProperty projectProperty in projectProperties)
			{
				((MSBuildBasedProject)project).SetProperty(StringParser.Parse(projectProperty.Configuration), StringParser.Parse(projectProperty.Platform), StringParser.Parse(projectProperty.Name), StringParser.Parse(projectProperty.Value), projectProperty.Location, projectProperty.ValueIsLiteral);
			}
		}
		if (clearExistingImports || projectImports.Count > 0)
		{
			MSBuildBasedProject msbuildProject = project as MSBuildBasedProject;
			if (msbuildProject == null)
			{
				throw new Exception("<Imports> may be only used in project templates for MSBuildBasedProjects");
			}
			try
			{
				msbuildProject.PerformUpdateOnProjectFile(() =>
				{
					ProjectRootElement mSBuildProjectFile = msbuildProject.MSBuildProjectFile;
					if (clearExistingImports)
					{
						ProjectImportElement[] array = mSBuildProjectFile.Imports.ToArray();
						foreach (ProjectImportElement child in array)
						{
							mSBuildProjectFile.RemoveChild(child);
						}
					}
					foreach (KeyValuePair<string, string> projectImport in projectImports)
					{
						mSBuildProjectFile.AddImport(projectImport.Key).Condition = projectImport.Value;
					}
				});
			}
			catch (InvalidProjectFileException ex2)
			{
				string message = ((!string.IsNullOrEmpty(importsFailureMessage)) ? (importsFailureMessage + "\n\n" + ex2.Message) : ("Error creating project:\n" + ex2.Message));
				throw new Exception(message, ex2);
			}
		}
		if (!project.Items.IsReadOnly)
		{
			foreach (FileDescriptionTemplate file3 in files)
			{
				string text2 = Path.Combine(projectBasePath, StringParser.Parse(file3.Name, new StringTagPair("ProjectName", options.ProjectName)));
				FileProjectItem fileProjectItem = new FileProjectItem(project, project.GetDefaultItemType(text2));
				fileProjectItem.Include = FileUtility.GetRelativePath(project.Directory, text2);
				file3.SetProjectItemProperties(fileProjectItem);
				project.Items.Add(fileProjectItem);
				FileService.FireFileCreated(text2, isDirectory: false);
			}
		}
		project.ProjectCreationComplete();
		if (AfterProjectCreationComplete != null)
		{
			AfterProjectCreationComplete(project);
		}
		project.Save();
		target.Items.Add(project);
		return true;
	}

	private DirectoryName GetProjectBasePath(ProjectTemplateOptions projectCreateOptions)
	{
		if (string.IsNullOrEmpty(relativePath))
		{
			return projectCreateOptions.ProjectBasePath;
		}
		string relativeDirectoryName = StringParser.Parse(relativePath, new StringTagPair("ProjectName", projectCreateOptions.ProjectName));
		return projectCreateOptions.ProjectBasePath.CombineDirectory(relativeDirectoryName);
	}

	private void RunPreCreateActions(ProjectCreateInformation projectCreateInformation)
	{
		foreach (Action<ProjectCreateInformation> preCreateAction in preCreateActions)
		{
			preCreateAction(projectCreateInformation);
		}
	}
}
