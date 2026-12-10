using System;
using System.Diagnostics;

namespace SunEyeVision.CodeBuild;

public static class ProjectService
{
	public static ISolution OpenSolution
	{
		[DebuggerStepThrough]
		get
		{
			return SD.ProjectService.CurrentSolution;
		}
	}

	public static IProject CurrentProject
	{
		[DebuggerStepThrough]
		get
		{
			return SD.ProjectService.CurrentProject;
		}
		set
		{
			SD.ProjectService.CurrentProject = value;
		}
	}

	public static void AddProjectItem(IProject project, ProjectItem item)
	{
		if (project == null)
		{
			throw new ArgumentNullException("project");
		}
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		project.Items.Add(item);
	}

	public static void RemoveProjectItem(IProject project, ProjectItem item)
	{
		if (project == null)
		{
			throw new ArgumentNullException("project");
		}
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		project.Items.Remove(item);
	}
}
