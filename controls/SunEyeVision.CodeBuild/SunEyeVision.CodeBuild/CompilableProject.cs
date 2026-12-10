using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;

namespace SunEyeVision.CodeBuild;

public abstract class CompilableProject : MSBuildBasedProject
{
	protected readonly ISet<string> reparseReferencesSensitiveProperties = new SortedSet<string>();

	protected readonly ISet<string> reparseCodeSensitiveProperties = new SortedSet<string>();

	private const string OBJ_TARGET_DIR = "..\\Public_Release\\tempObj";

	[Browsable(false)]
	public DirectoryName IntermediateOutputFullPath
	{
		get
		{
			string text = GetEvaluatedProperty("IntermediateOutputPath");
			if (string.IsNullOrEmpty(text))
			{
				text = GetEvaluatedProperty("BaseIntermediateOutputPath");
				if (string.IsNullOrEmpty(text))
				{
					text = "obj";
				}
				text = Path.Combine(text, ActiveConfiguration.Configuration);
			}
			return Directory.CombineDirectory(text);
		}
	}

	[Browsable(false)]
	public string TargetFrameworkVersion
	{
		get
		{
			return GetEvaluatedProperty("TargetFrameworkVersion") ?? "v2.0";
		}
		set
		{
			SetProperty("TargetFrameworkVersion", value);
		}
	}

	[Browsable(false)]
	public string TargetFrameworkProfile
	{
		get
		{
			return GetEvaluatedProperty("TargetFrameworkProfile");
		}
		set
		{
			SetProperty("TargetFrameworkProfile", value);
		}
	}

	[Browsable(false)]
	public OutputType OutputType
	{
		get
		{
			try
			{
				return (OutputType)Enum.Parse(typeof(OutputType), GetEvaluatedProperty("OutputType") ?? "Exe", ignoreCase: true);
			}
			catch (ArgumentException)
			{
				return OutputType.Exe;
			}
		}
		set
		{
			SetProperty("OutputType", value.ToString());
		}
	}

	public virtual TargetFramework CurrentTargetFramework => GetOrCreateBehavior().CurrentTargetFramework;

	public override SolutionFormatVersion MinimumSolutionVersion
	{
		get
		{
			SolutionFormatVersion minimumSolutionVersion = base.MinimumSolutionVersion;
			TargetFramework currentTargetFramework = CurrentTargetFramework;
			if (currentTargetFramework != null && currentTargetFramework.MinimumSolutionVersion > minimumSolutionVersion)
			{
				minimumSolutionVersion = currentTargetFramework.MinimumSolutionVersion;
			}
			return minimumSolutionVersion;
		}
	}

	protected CompilableProject(ProjectCreateInformation information)
		: base(information)
	{
		SetProperty("RootNamespace", information.RootNamespace);
		SetProperty("AssemblyName", information.ProjectName);
		SetProperty("IntermediateOutputPath", "..\\Public_Release\\tempObj");
		if (information.TargetFramework != null)
		{
			SetProperty(null, null, "TargetFrameworkVersion", information.TargetFramework.TargetFrameworkVersion, PropertyStorageLocations.Base, treatPropertyValueAsLiteral: true);
			if (!string.IsNullOrEmpty(information.TargetFramework.TargetFrameworkProfile))
			{
				SetProperty(null, null, "TargetFrameworkProfile", information.TargetFramework.TargetFrameworkProfile, PropertyStorageLocations.Base, treatPropertyValueAsLiteral: true);
			}
		}
		SetProperty("Debug", null, "OutputPath", "..\\Public_Release\\", PropertyStorageLocations.ConfigurationSpecific, treatPropertyValueAsLiteral: true);
		SetProperty("Release", null, "OutputPath", "..\\Public_Release\\", PropertyStorageLocations.ConfigurationSpecific, treatPropertyValueAsLiteral: true);
		LoadConfigurationPlatformNamesFromMSBuild();
		SetProperty("Debug", null, "DebugSymbols", "True", PropertyStorageLocations.ConfigurationSpecific, treatPropertyValueAsLiteral: true);
		SetProperty("Release", null, "DebugSymbols", "False", PropertyStorageLocations.ConfigurationSpecific, treatPropertyValueAsLiteral: true);
		SetProperty("Debug", null, "DebugType", "Full", PropertyStorageLocations.ConfigurationSpecific, treatPropertyValueAsLiteral: true);
		SetProperty("Release", null, "DebugType", "None", PropertyStorageLocations.ConfigurationSpecific, treatPropertyValueAsLiteral: true);
		SetProperty("Debug", null, "Optimize", "False", PropertyStorageLocations.ConfigurationSpecific, treatPropertyValueAsLiteral: true);
		SetProperty("Release", null, "Optimize", "True", PropertyStorageLocations.ConfigurationSpecific, treatPropertyValueAsLiteral: true);
	}

	public static FileName GetAppConfigFile(IProject project, bool createIfNotExists)
	{
		FileName fileName = FileName.Create(Path.Combine(project.Directory, "app.config"));
		if (!File.Exists(fileName))
		{
			if (!createIfNotExists)
			{
				return null;
			}
			string contents = StringParser.Parse("<?xml version=\"1.0\"?>" + Environment.NewLine + "<configuration>" + Environment.NewLine + "${App_Config}</configuration>");
			File.WriteAllText(fileName, contents);
		}
		if (!project.IsFileInProject(fileName))
		{
			FileProjectItem item = new FileProjectItem(project, ItemType.None, "app.config");
			ProjectService.AddProjectItem(project, item);
			FileService.FireFileCreated(fileName, isDirectory: false);
		}
		return fileName;
	}
}
