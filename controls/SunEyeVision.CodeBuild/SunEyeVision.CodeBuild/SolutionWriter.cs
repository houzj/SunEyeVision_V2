using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace SunEyeVision.CodeBuild;

internal sealed class SolutionWriter : IDisposable
{
	private readonly TextWriter writer;

	private readonly DirectoryName basePath;

	public SolutionWriter(TextWriter writer, DirectoryName basePath = null)
	{
		this.writer = writer;
		this.basePath = basePath;
	}

	public SolutionWriter(FileName fileName)
	{
		writer = new StreamWriter(fileName, append: false, Encoding.UTF8);
		basePath = fileName.GetParentDirectory();
	}

	public void Dispose()
	{
		writer.Dispose();
	}

	public void WriteFormatHeader(SolutionFormatVersion version)
	{
		writer.WriteLine();
		writer.WriteLine("Microsoft Visual Studio Solution File, Format Version " + (int)version + ".00");
		switch (version)
		{
		case SolutionFormatVersion.VS2005:
			writer.WriteLine("# Visual Studio 2005");
			break;
		case SolutionFormatVersion.VS2008:
			writer.WriteLine("# Visual Studio 2008");
			break;
		case SolutionFormatVersion.VS2010:
			writer.WriteLine("# Visual Studio 2010");
			break;
		case SolutionFormatVersion.VS2012:
			writer.WriteLine("# Visual Studio 2012");
			break;
		}
	}

	public void WriteSolutionVersionProperties(SolutionFormatVersion version, Version currVSVersion, Version minVSVersion)
	{
		if (version >= SolutionFormatVersion.VS2012)
		{
			writer.WriteLine("VisualStudioVersion = {0}", currVSVersion);
			writer.WriteLine("MinimumVisualStudioVersion = {0}", minVSVersion);
		}
	}

	public void WriteSectionEntries(SolutionSection section)
	{
		foreach (KeyValuePair<string, string> item in section)
		{
			writer.Write("\t\t");
			writer.Write(item.Key);
			writer.Write(" = ");
			writer.Write(item.Value);
			writer.WriteLine();
		}
	}

	public void WriteProjectSection(SolutionSection section)
	{
		if (section.Count != 0)
		{
			writer.WriteLine("\tProjectSection({0}) = {1}", section.SectionName, section.SectionType);
			WriteSectionEntries(section);
			writer.WriteLine("\tEndProjectSection");
		}
	}

	public void WriteGlobalSection(SolutionSection section)
	{
		if (section.Count != 0)
		{
			writer.WriteLine("\tGlobalSection({0}) = {1}", section.SectionName, section.SectionType);
			WriteSectionEntries(section);
			writer.WriteLine("\tEndGlobalSection");
		}
	}

	public void WriteSolutionItems(ISolution solution)
	{
		foreach (ISolutionItem allItem in solution.AllItems)
		{
			WriteSolutionItem(allItem);
		}
	}

	public void WriteSolutionItem(ISolutionItem item)
	{
		ISolutionFolder solutionFolder = item as ISolutionFolder;
		IProject project = item as IProject;
		if (solutionFolder != null)
		{
			WriteProjectHeader(ProjectTypeGuids.SolutionFolder, solutionFolder.Name, solutionFolder.Name, solutionFolder.IdGuid);
			SolutionSection solutionSection = new SolutionSection("SolutionItems", "preProject");
			foreach (ISolutionFileItem item2 in solutionFolder.Items.OfType<ISolutionFileItem>())
			{
				string relativePath = FileUtility.GetRelativePath(basePath, item2.FileName);
				solutionSection.Add(relativePath, relativePath);
			}
			WriteProjectSection(solutionSection);
			writer.WriteLine("EndProject");
		}
		else
		{
			if (project == null)
			{
				return;
			}
			string relativePath2 = FileUtility.GetRelativePath(basePath, project.FileName);
			WriteProjectHeader(project.TypeGuid, project.Name, relativePath2, project.IdGuid);
			foreach (SolutionSection projectSection in project.ProjectSections)
			{
				WriteProjectSection(projectSection);
			}
			writer.WriteLine("EndProject");
		}
	}

	private void WriteProjectHeader(Guid typeGuid, string name, string location, Guid idGuid)
	{
		writer.WriteLine("Project(\"{0}\") = \"{1}\", \"{2}\", \"{3}\"", GuidToString(typeGuid), name, location, GuidToString(idGuid));
	}

	private static string GuidToString(Guid guid)
	{
		return guid.ToString("B").ToUpperInvariant();
	}

	public void WriteGlobalSections(ISolution solution)
	{
		writer.WriteLine("Global");
		WriteGlobalSection(GenerateSolutionConfigurationSection(solution));
		WriteGlobalSection(GenerateProjectConfigurationSection(solution));
		foreach (SolutionSection globalSection in solution.GlobalSections)
		{
			WriteGlobalSection(globalSection);
		}
		WriteGlobalSection(GenerateNestingSection(solution));
		writer.WriteLine("EndGlobal");
	}

	private SolutionSection GenerateSolutionConfigurationSection(IConfigurable solution)
	{
		SolutionSection solutionSection = new SolutionSection("SolutionConfigurationPlatforms", "preSolution");
		foreach (string configurationName in solution.ConfigurationNames)
		{
			foreach (string platformName in solution.PlatformNames)
			{
				string text = configurationName + "|" + platformName;
				solutionSection.Add(text, text);
			}
		}
		return solutionSection;
	}

	private SolutionSection GenerateProjectConfigurationSection(ISolution solution)
	{
		SolutionSection solutionSection = new SolutionSection("ProjectConfigurationPlatforms", "postSolution");
		foreach (IProject item in solution.AllItems.OfType<IProject>())
		{
			foreach (string configurationName in solution.ConfigurationNames)
			{
				foreach (string platformName in solution.PlatformNames)
				{
					ConfigurationAndPlatform configurationAndPlatform = new ConfigurationAndPlatform(configurationName, platformName);
					ConfigurationAndPlatform projectConfiguration = item.ConfigurationMapping.GetProjectConfiguration(configurationAndPlatform);
					string text = GuidToString(item.IdGuid) + "." + configurationAndPlatform;
					string value = projectConfiguration.Configuration + "|" + MSBuildInternals.FixPlatformNameForSolution(projectConfiguration.Platform);
					solutionSection.Add(text + ".ActiveCfg", value);
					if (item.ConfigurationMapping.IsBuildEnabled(configurationAndPlatform))
					{
						solutionSection.Add(text + ".Build.0", value);
					}
					if (item.ConfigurationMapping.IsDeployEnabled(configurationAndPlatform))
					{
						solutionSection.Add(text + ".Deploy.0", value);
					}
				}
			}
		}
		return solutionSection;
	}

	private SolutionSection GenerateNestingSection(ISolution solution)
	{
		SolutionSection solutionSection = new SolutionSection("NestedProjects", "preSolution");
		foreach (ISolutionItem allItem in solution.AllItems)
		{
			if (!(allItem is ISolutionFileItem) && allItem.ParentFolder != solution)
			{
				solutionSection.Add(GuidToString(allItem.IdGuid), GuidToString(allItem.ParentFolder.IdGuid));
			}
		}
		return solutionSection;
	}
}
