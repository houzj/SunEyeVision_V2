using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace SunEyeVision.CodeBuild;

public class DotNetStartBehavior : ProjectBehavior
{
	protected new CompilableProject Project => (CompilableProject)base.Project;

	public override TargetFramework CurrentTargetFramework
	{
		get
		{
			string text = Project.TargetFrameworkVersion ?? string.Empty;
			string text2 = Project.TargetFrameworkProfile ?? string.Empty;
			foreach (TargetFramework targetFramework in SD.ProjectService.TargetFrameworks)
			{
				if (targetFramework.TargetFrameworkVersion == text && targetFramework.TargetFrameworkProfile == text2)
				{
					return targetFramework;
				}
			}
			return null;
		}
	}

	public string StartProgram
	{
		get
		{
			return Project.GetEvaluatedProperty("StartProgram") ?? "";
		}
		set
		{
			Project.SetProperty("StartProgram", string.IsNullOrEmpty(value) ? null : value);
		}
	}

	public string StartUrl
	{
		get
		{
			return Project.GetEvaluatedProperty("StartURL") ?? "";
		}
		set
		{
			Project.SetProperty("StartURL", string.IsNullOrEmpty(value) ? null : value);
		}
	}

	public StartAction StartAction
	{
		get
		{
			if (Enum.TryParse<StartAction>(Project.GetEvaluatedProperty("StartAction") ?? "Project", out var result))
			{
				return result;
			}
			return StartAction.Project;
		}
		set
		{
			Project.SetProperty("StartAction", value.ToString());
		}
	}

	public string StartArguments
	{
		get
		{
			return Project.GetEvaluatedProperty("StartArguments") ?? "";
		}
		set
		{
			Project.SetProperty("StartArguments", string.IsNullOrEmpty(value) ? null : value);
		}
	}

	public string StartWorkingDirectory
	{
		get
		{
			return Project.GetEvaluatedProperty("StartWorkingDirectory") ?? "";
		}
		set
		{
			Project.SetProperty("StartWorkingDirectory", string.IsNullOrEmpty(value) ? null : value);
		}
	}

	private static string RemoveQuotes(string text)
	{
		if (text.StartsWith("\"") && text.EndsWith("\""))
		{
			return text.Substring(1, text.Length - 2);
		}
		return text;
	}

	public DotNetStartBehavior(CompilableProject project, ProjectBehavior next = null)
		: base(project, next)
	{
	}

	public static ProcessStartInfo CreateStartInfo(string program, string projectDirectory, string startWorkingDirectory, string startArguments)
	{
		program = RemoveQuotes(program);
		if (!FileUtility.IsValidPath(program))
		{
			throw new ProjectStartException(program + " is not a valid path; the process cannot be started.");
		}
		ProcessStartInfo processStartInfo = new ProcessStartInfo();
		processStartInfo.FileName = Path.Combine(projectDirectory, program);
		string text = StringParser.Parse(startWorkingDirectory);
		if (text.Length == 0)
		{
			processStartInfo.WorkingDirectory = Path.GetDirectoryName(processStartInfo.FileName);
		}
		else
		{
			text = RemoveQuotes(text);
			if (!FileUtility.IsValidPath(text))
			{
				throw new ProjectStartException("Working directory '" + text + "' is invalid; the process cannot be started. You can specify the working directory in the project options.");
			}
			processStartInfo.WorkingDirectory = Path.Combine(projectDirectory, text);
		}
		processStartInfo.Arguments = StringParser.Parse(startArguments);
		if (!File.Exists(processStartInfo.FileName))
		{
			throw new ProjectStartException(processStartInfo.FileName + " does not exist and cannot be started.");
		}
		if (!Directory.Exists(processStartInfo.WorkingDirectory))
		{
			throw new ProjectStartException("Working directory " + processStartInfo.WorkingDirectory + " does not exist; the process cannot be started. You can specify the working directory in the project options.");
		}
		return processStartInfo;
	}

	public override void ProjectCreationComplete()
	{
		TargetFramework currentTargetFramework = Project.CurrentTargetFramework;
		if (currentTargetFramework != null && currentTargetFramework.Version >= Versions.V3_5)
		{
			AddDotnet35References();
		}
		if (currentTargetFramework != null && currentTargetFramework.Version >= Versions.V4_0)
		{
			AddDotnet40References();
		}
		if (currentTargetFramework != null)
		{
			UpdateAppConfig(currentTargetFramework);
		}
		if (Project.OutputType != OutputType.Library)
		{
			if (currentTargetFramework != null && currentTargetFramework.Supports32BitPreferredOption)
			{
				Project.SetProperty(null, Project.ActiveConfiguration.Platform, "Prefer32Bit", "True", PropertyStorageLocations.PlatformSpecific, treatPropertyValueAsLiteral: true);
			}
			else
			{
				Project.SetProperty(null, Project.ActiveConfiguration.Platform, "PlatformTarget", "x86", PropertyStorageLocations.PlatformSpecific, treatPropertyValueAsLiteral: true);
			}
		}
		base.ProjectCreationComplete();
	}

	public override ItemType GetDefaultItemType(string fileName)
	{
		string extension = Path.GetExtension(fileName);
		if (".resx".Equals(extension, StringComparison.OrdinalIgnoreCase) || ".resources".Equals(extension, StringComparison.OrdinalIgnoreCase))
		{
			return ItemType.EmbeddedResource;
		}
		return base.GetDefaultItemType(fileName);
	}

	public override IEnumerable<TargetFramework> GetAvailableTargetFrameworks()
	{
		return SD.ProjectService.TargetFrameworks.Where((TargetFramework fx) => fx.IsAvailable());
	}

	private void AddDotnet35References()
	{
		AddReferenceIfNotExists("System.Core", "3.5");
		if (Project.GetItemsOfType(ItemType.Reference).Any((ProjectItem r) => string.Equals(r.Include, "System.Data", StringComparison.OrdinalIgnoreCase)))
		{
			AddReferenceIfNotExists("System.Data.DataSetExtensions", "3.5");
		}
		if (Project.GetItemsOfType(ItemType.Reference).Any((ProjectItem r) => string.Equals(r.Include, "System.Xml", StringComparison.OrdinalIgnoreCase)))
		{
			AddReferenceIfNotExists("System.Xml.Linq", "3.5");
		}
	}

	private void RemoveDotnet35References()
	{
		RemoveReference("System.Core");
		RemoveReference("System.Data.DataSetExtensions");
		RemoveReference("System.Xml.Linq");
	}

	private void AddDotnet40References()
	{
		AddReferenceIfNotExists("Microsoft.CSharp", "4.0");
		if (Project.GetItemsOfType(ItemType.Reference).Any((ProjectItem r) => string.Equals(r.Include, "WindowsBase", StringComparison.OrdinalIgnoreCase)))
		{
			AddReferenceIfNotExists("System.Xaml", "4.0");
		}
	}

	private void RemoveDotnet40References()
	{
		RemoveReference("Microsoft.CSharp");
		RemoveReference("System.Xaml");
	}

	private void AddReferenceIfNotExists(string name, string requiredTargetFramework)
	{
		if (!Project.GetItemsOfType(ItemType.Reference).Any((ProjectItem r) => string.Equals(r.Include, name, StringComparison.OrdinalIgnoreCase)))
		{
			ReferenceProjectItem referenceProjectItem = new ReferenceProjectItem(Project, name);
			if (requiredTargetFramework != null)
			{
				referenceProjectItem.SetMetadata("RequiredTargetFramework", requiredTargetFramework);
			}
			ProjectService.AddProjectItem(Project, referenceProjectItem);
		}
	}

	private void RemoveReference(string name)
	{
		ProjectItem projectItem = Project.GetItemsOfType(ItemType.Reference).FirstOrDefault((ProjectItem r) => string.Equals(r.Include, name, StringComparison.OrdinalIgnoreCase));
		if (projectItem != null)
		{
			ProjectService.RemoveProjectItem(Project, projectItem);
		}
	}

	private void UpdateAppConfig(TargetFramework newFramework)
	{
		bool createIfNotExists = newFramework.RequiresAppConfigEntry && Project.OutputType != OutputType.Library && Project.OutputType != OutputType.Module;
		string text = CompilableProject.GetAppConfigFile(Project, createIfNotExists);
		if (text == null)
		{
			return;
		}
		using FakeXmlViewContent fakeXmlViewContent = new FakeXmlViewContent(text);
		if (fakeXmlViewContent.Document == null)
		{
			return;
		}
		XElement root = fakeXmlViewContent.Document.Root;
		XElement xElement = root.Element("startup");
		if (xElement == null)
		{
			xElement = new XElement("startup");
			if (root.HasElements && root.Elements().First().Name == "configSections")
			{
				root.Elements().First().AddAfterSelf(xElement);
			}
			else
			{
				xElement = root.AddFirstWithIndentation(xElement);
			}
		}
		XElement xElement2 = xElement.Element("supportedRuntime");
		if (xElement2 == null)
		{
			xElement2 = xElement.AddFirstWithIndentation(new XElement("supportedRuntime"));
		}
		xElement2.SetAttributeValue("version", newFramework.SupportedRuntimeVersion);
		xElement2.SetAttributeValue("sku", newFramework.SupportedSku);
	}

	protected virtual void AddOrRemoveExtensions()
	{
	}

	public override ProjectItem CreateProjectItem(IProjectItemBackendStore item)
	{
		switch (item.ItemType.ItemName)
		{
		case "Reference":
			return new ReferenceProjectItem(Project, item);
		case "ProjectReference":
			return new ProjectReferenceProjectItem(Project, item);
		case "COMReference":
			return new ComReferenceProjectItem(Project, item);
		case "Import":
			return new ImportProjectItem(Project, item);
		case "None":
		case "Compile":
		case "EmbeddedResource":
		case "Resource":
		case "Content":
		case "Folder":
			return new FileProjectItem(Project, item);
		default:
			if (Project.AvailableFileItemTypes.Contains(item.ItemType) || SafeFileExists(Project.Directory, item.EvaluatedInclude))
			{
				return new FileProjectItem(Project, item);
			}
			return base.CreateProjectItem(item);
		}
	}

	private static bool SafeFileExists(string directory, string fileName)
	{
		try
		{
			return File.Exists(Path.Combine(directory, fileName));
		}
		catch (Exception)
		{
			return false;
		}
	}
}
