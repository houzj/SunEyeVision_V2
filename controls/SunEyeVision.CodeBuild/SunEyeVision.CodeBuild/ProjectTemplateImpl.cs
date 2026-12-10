using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;

namespace SunEyeVision.CodeBuild;

internal class ProjectTemplateImpl : ProjectTemplate, ICategory
{
	private string originator;

	private string created;

	private string lastmodified;

	private string name;

	private string category;

	private string languagename;

	private string description;

	private IImage icon;

	private string subcategory;

	private TargetFramework[] supportedTargetFrameworks;

	private bool newProjectDialogVisible = true;

	private List<Action<ProjectTemplateResult>> openActions = new List<Action<ProjectTemplateResult>>();

	private SolutionDescriptor solutionDescriptor;

	private ProjectDescriptor _projectDescriptor;

	public override IEnumerable<TargetFramework> SupportedTargetFrameworks => supportedTargetFrameworks;

	private ProjectDescriptor projectDescriptor
	{
		get
		{
			return _projectDescriptor;
		}
		set
		{
			_projectDescriptor = value;
			if (_projectDescriptor != null)
			{
				Console.WriteLine(_projectDescriptor.GetHashCode());
			}
		}
	}

	public override string Name => name;

	public override string DisplayName => StringParser.Parse(name);

	public string Category => category;

	public string Subcategory => subcategory;

	public override string Description => description;

	public override IImage Icon => icon;

	[Browsable(false)]
	public ProjectDescriptor ProjectDescriptor => projectDescriptor;

	public override bool IsVisible(ISolution solution)
	{
		if (newProjectDialogVisible)
		{
			if (solution != null)
			{
				return projectDescriptor != null;
			}
			return true;
		}
		return false;
	}

	public ProjectTemplateImpl(XmlDocument doc, IReadOnlyFileSystem fileSystem)
	{
		XmlElement documentElement = doc.DocumentElement;
		originator = documentElement.GetAttribute("originator");
		created = documentElement.GetAttribute("created");
		lastmodified = documentElement.GetAttribute("lastModified");
		if (string.Equals(documentElement.GetAttribute("newprojectdialogvisible"), "false", StringComparison.OrdinalIgnoreCase))
		{
			newProjectDialogVisible = false;
		}
		XmlElement xmlElement = documentElement["TemplateConfiguration"];
		name = xmlElement["Name"].InnerText;
		category = xmlElement["Category"].InnerText;
		if (xmlElement["LanguageName"] != null)
		{
			languagename = xmlElement["LanguageName"].InnerText;
			WarnObsoleteNode(xmlElement["LanguageName"], "use language attribute on the project node instead");
		}
		if (xmlElement["Subcategory"] != null)
		{
			subcategory = xmlElement["Subcategory"].InnerText;
		}
		if (xmlElement["Description"] != null)
		{
			description = xmlElement["Description"].InnerText;
		}
		if (xmlElement["Icon"] != null)
		{
			icon = TemplateIconLoader.GetImage(xmlElement["Icon"].InnerText);
		}
		if (xmlElement["SupportedTargetFrameworks"] != null)
		{
			xmlElement["SupportedTargetFrameworks"].InnerText.Split(';').Select(TargetFramework.GetByName).ToArray();
		}
		else
		{
			supportedTargetFrameworks = new TargetFramework[0];
		}
		if (documentElement["Solution"] != null)
		{
			solutionDescriptor = SolutionDescriptor.CreateSolutionDescriptor(documentElement["Solution"], fileSystem);
		}
		else if (documentElement["Combine"] != null)
		{
			solutionDescriptor = SolutionDescriptor.CreateSolutionDescriptor(documentElement["Combine"], fileSystem);
			WarnObsoleteNode(documentElement["Combine"], "Use <Solution> instead!");
		}
		if (documentElement["Project"] != null)
		{
			projectDescriptor = new ProjectDescriptor(documentElement["Project"], fileSystem);
		}
		if ((solutionDescriptor == null && projectDescriptor == null) || (solutionDescriptor != null && projectDescriptor != null))
		{
			throw new TemplateLoadException("Template must contain either Project or Solution node!");
		}
		if (documentElement["Actions"] == null)
		{
			return;
		}
		foreach (XmlElement item in documentElement["Actions"])
		{
			Action<ProjectTemplateResult> action = ReadAction(item);
			if (action != null)
			{
				openActions.Add(action);
			}
		}
	}

	private static Action<ProjectTemplateResult> ReadAction(XmlElement el)
	{
		switch (el.Name)
		{
		case "Open":
			if (el.HasAttribute("filename"))
			{
				string fileName = el.GetAttribute("filename");
				return (ProjectTemplateResult projectTemplateResult) =>
				{
					ProjectTemplateOptions options = projectTemplateResult.Options;
					string path = StringParser.Parse(fileName, new StringTagPair("ProjectName", options.ProjectName));
					Path.Combine(options.ProjectBasePath, path);
				};
			}
			WarnAttributeMissing(el, "filename");
			return null;
		case "CopyFile":
			if (el.HasAttribute("src") && el.HasAttribute("name"))
			{
				string srcName2 = el.GetAttribute("src");
				string Name2 = el.GetAttribute("name");
				return (ProjectTemplateResult projectTemplateResult) =>
				{
					ProjectTemplateOptions options = projectTemplateResult.Options;
					string sourceFileName = Path.Combine(Path.GetDirectoryName(typeof(CodeCreateManager).Assembly.Location), srcName2);
					string text = Path.Combine(options.ProjectBasePath, Name2);
					try
					{
						string directoryName = Path.GetDirectoryName(text);
						if (!Directory.Exists(directoryName))
						{
							Directory.CreateDirectory(directoryName);
						}
						File.Copy(sourceFileName, text, overwrite: true);
					}
					catch
					{
					}
				};
			}
			WarnAttributeMissing(el, "filename");
			return null;
		case "CopyDir":
			if (el.HasAttribute("src") && el.HasAttribute("name"))
			{
				string srcName = el.GetAttribute("src");
				string Name = el.GetAttribute("name");
				Assembly exe = typeof(CodeCreateManager).Assembly;
				List<string> excludeDirSrcNames = null;
				List<string> excludeFileSrcNames = null;
				if (el.HasChildNodes)
				{
					excludeDirSrcNames = (from p in el.ChildNodes.OfType<XmlElement>()
						where p.Name == "ExcludeDir"
						select Path.Combine(Path.GetDirectoryName(exe.Location), p.GetAttribute("src"))).ToList();
					excludeFileSrcNames = (from p in el.ChildNodes.OfType<XmlElement>()
						where p.Name == "ExcludeFile"
						select Path.Combine(Path.GetDirectoryName(exe.Location), p.GetAttribute("src"))).ToList();
				}
				return (ProjectTemplateResult projectTemplateResult) =>
				{
					ProjectTemplateOptions options = projectTemplateResult.Options;
					string text = Path.Combine(Path.GetDirectoryName(exe.Location), srcName);
					string text2 = Path.Combine(options.ProjectBasePath, Name);
					try
					{
						string directoryName = Path.GetDirectoryName(text2);
						if (!Directory.Exists(directoryName))
						{
							Directory.CreateDirectory(directoryName);
						}
						CopyFolder(text, text2, excludeDirSrcNames, excludeFileSrcNames);
					}
					catch
					{
					}
				};
			}
			WarnAttributeMissing(el, "filename");
			return null;
		default:
			WarnObsoleteNode(el, "Unknown action element is interpreted as <Open>");
			goto case "Open";
		}
	}

	internal static void CopyFolder(string from, string to, List<string> excludePaths = null, List<string> excludeFileSrcNames = null)
	{
		if (excludePaths != null && excludePaths.Contains(from))
		{
			return;
		}
		if (!Directory.Exists(to))
		{
			Directory.CreateDirectory(to);
		}
		if (!Directory.Exists(from))
		{
			return;
		}
		string[] directories = Directory.GetDirectories(from);
		foreach (string text in directories)
		{
			CopyFolder(text, to + "\\" + Path.GetFileName(text), excludePaths);
		}
		directories = Directory.GetFiles(from);
		foreach (string text2 in directories)
		{
			if ((excludeFileSrcNames == null || !excludeFileSrcNames.Contains(text2)) && !text2.Contains(".svn") && !text2.Contains(".pdb"))
			{
				File.Copy(text2, to + "\\" + Path.GetFileName(text2), overwrite: true);
			}
		}
	}

	internal static void WarnObsoleteNode(XmlElement element, string message)
	{
	}

	internal static void WarnAttributeMissing(XmlElement element, string attribute)
	{
	}

	public override ProjectTemplateResult CreateProjects(ProjectTemplateOptions options)
	{
		ProjectTemplateResult projectTemplateResult = new ProjectTemplateResult(options);
		StandardHeader.SetHeaders();
		if (projectDescriptor != null && !projectDescriptor.CreateProject(projectTemplateResult, languagename, options.SolutionFolder))
		{
			return null;
		}
		return projectTemplateResult;
	}

	public override void RunOpenActions(ProjectTemplateResult result)
	{
		foreach (Action<ProjectTemplateResult> openAction in openActions)
		{
			openAction(result);
		}
	}
}
