using System.Collections.Generic;
using System.Xml;

namespace SunEyeVision.CodeBuild;

internal class SolutionDescriptor
{
	private class SolutionFolderDescriptor
	{
		internal string name;

		internal List<ProjectDescriptor> projectDescriptors = new List<ProjectDescriptor>();

		internal List<SolutionFolderDescriptor> solutionFoldersDescriptors = new List<SolutionFolderDescriptor>();

		internal void Read(XmlElement element, IReadOnlyFileSystem fileSystem)
		{
			name = element.GetAttribute("name");
			foreach (XmlNode childNode in element.ChildNodes)
			{
				string text = childNode.Name;
				if (!(text == "Project"))
				{
					if (text == "SolutionFolder")
					{
						solutionFoldersDescriptors.Add(new SolutionFolderDescriptor((XmlElement)childNode, fileSystem));
					}
				}
				else
				{
					projectDescriptors.Add(new ProjectDescriptor((XmlElement)childNode, fileSystem));
				}
			}
		}

		internal bool AddContents(ISolutionFolder parentFolder, ProjectTemplateResult templateResult, string defaultLanguage)
		{
			foreach (SolutionFolderDescriptor solutionFoldersDescriptor in solutionFoldersDescriptors)
			{
				ISolutionFolder parentFolder2 = parentFolder.CreateFolder(solutionFoldersDescriptor.name);
				if (!solutionFoldersDescriptor.AddContents(parentFolder2, templateResult, defaultLanguage))
				{
					return false;
				}
			}
			foreach (ProjectDescriptor projectDescriptor in projectDescriptors)
			{
				if (!projectDescriptor.CreateProject(templateResult, defaultLanguage, parentFolder))
				{
					return false;
				}
			}
			return true;
		}

		public SolutionFolderDescriptor(XmlElement element, IReadOnlyFileSystem fileSystem)
		{
			Read(element, fileSystem);
		}

		public SolutionFolderDescriptor(string name)
		{
			this.name = name;
		}
	}

	private SolutionFolderDescriptor mainFolder = new SolutionFolderDescriptor("");

	private string name;

	private string startupProject;

	protected SolutionDescriptor(string name)
	{
		this.name = name;
	}

	public static SolutionDescriptor CreateSolutionDescriptor(XmlElement element, IReadOnlyFileSystem fileSystem)
	{
		SolutionDescriptor solutionDescriptor = new SolutionDescriptor(element.Attributes["name"].InnerText);
		if (element["Options"] != null && element["Options"]["StartupProject"] != null)
		{
			solutionDescriptor.startupProject = element["Options"]["StartupProject"].InnerText;
		}
		solutionDescriptor.mainFolder.Read(element, fileSystem);
		return solutionDescriptor;
	}
}
