using System;
using System.IO;
using System.Windows.Forms;

namespace SunEyeVision.CodeBuild;

public class SharpDevelopStringTagProvider : IStringTagProvider
{
	private string GetCurrentTargetPath()
	{
		if (ProjectService.CurrentProject != null)
		{
			return ProjectService.CurrentProject.OutputAssemblyFullPath;
		}
		return string.Empty;
	}

	public string ProvideString(string tag, StringTagPair[] customTags)
	{
		return ProvideString(tag);
	}

	public string ProvideString(string tag)
	{
		if (tag == "CurrentProjectName")
		{
			if (ProjectService.CurrentProject == null)
			{
				return "<no current project>";
			}
			return ProjectService.CurrentProject.Name;
		}
		switch (tag.ToUpperInvariant())
		{
		case "TARGETPATH":
			try
			{
				return GetCurrentTargetPath() ?? string.Empty;
			}
			catch (Exception)
			{
			}
			return string.Empty;
		case "TARGETDIR":
			try
			{
				return Path.GetDirectoryName(GetCurrentTargetPath()) ?? string.Empty;
			}
			catch (Exception)
			{
			}
			return string.Empty;
		case "TARGETNAME":
			try
			{
				return Path.GetFileName(GetCurrentTargetPath()) ?? string.Empty;
			}
			catch (Exception)
			{
			}
			return string.Empty;
		case "TARGETEXT":
			try
			{
				return Path.GetExtension(GetCurrentTargetPath()) ?? string.Empty;
			}
			catch (Exception)
			{
			}
			return string.Empty;
		case "PROJECTDIR":
			if (ProjectService.CurrentProject != null)
			{
				return ProjectService.CurrentProject.Directory;
			}
			return string.Empty;
		case "PROJECTFILENAME":
			if (ProjectService.CurrentProject != null)
			{
				try
				{
					return Path.GetFileName(ProjectService.CurrentProject.FileName);
				}
				catch (Exception)
				{
				}
			}
			return string.Empty;
		case "COMBINEDIR":
		case "SOLUTIONDIR":
			return Path.GetDirectoryName(ProjectService.OpenSolution.FileName);
		case "SOLUTIONFILENAME":
		case "COMBINEFILENAME":
			try
			{
				return Path.GetFileName(ProjectService.OpenSolution.FileName);
			}
			catch (Exception)
			{
			}
			return string.Empty;
		case "SHARPDEVELOPBINPATH":
			return Path.GetDirectoryName(typeof(SharpDevelopStringTagProvider).Assembly.Location);
		case "STARTUPPATH":
			return Application.StartupPath;
		default:
			return null;
		}
	}
}
