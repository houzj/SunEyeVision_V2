using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Input;

namespace SunEyeVision.CodeBuild;

internal sealed class SDProjectService : IProjectService
{
	private static volatile ISolution currentSolution;

	private readonly SimpleModelCollection<ISolution> allSolutions;

	private readonly IModelCollection<IProject> allProjects;

	private static volatile IProject currentProject;

	private readonly IReadOnlyList<TargetFramework> targetFrameworks;

	public ISolution CurrentSolution
	{
		[DebuggerStepThrough]
		get
		{
			return currentSolution;
		}
		private set
		{
			SD.MainThread.VerifyAccess();
			ISolution solution = currentSolution;
			if (solution != value)
			{
				currentSolution = value;
				if (solution != null)
				{
					allSolutions.Remove(solution);
				}
				CurrentSolutionChanged(this, new PropertyChangedEventArgs<ISolution>(solution, value));
				if (value != null)
				{
					allSolutions.Add(value);
				}
				CommandManager.InvalidateRequerySuggested();
			}
		}
	}

	public IProject CurrentProject
	{
		[DebuggerStepThrough]
		get
		{
			return currentProject;
		}
		set
		{
			SD.MainThread.VerifyAccess();
			IProject project = currentProject;
			if (project != value)
			{
				currentProject = value;
				CurrentProjectChanged(this, new PropertyChangedEventArgs<IProject>(project, value));
				CommandManager.InvalidateRequerySuggested();
			}
		}
	}

	public IReadOnlyList<TargetFramework> TargetFrameworks => targetFrameworks;

	public event PropertyChangedEventHandler<ISolution> CurrentSolutionChanged = delegate
	{
	};

	public event PropertyChangedEventHandler<IProject> CurrentProjectChanged = delegate
	{
	};

	public SDProjectService()
	{
		allSolutions = new NullSafeSimpleModelCollection<ISolution>();
		allProjects = allSolutions.SelectMany((ISolution s) => s.Projects);
		targetFrameworks = SD.AddInTree.BuildItems<TargetFramework>("/SharpDevelop/TargetFrameworks", null);
	}

	public ISolution CreateEmptySolutionFile(FileName fileName)
	{
		if (fileName == null)
		{
			throw new ArgumentNullException("fileName");
		}
		if (fileName.IsRelative)
		{
			throw new ArgumentException("Path must be rooted!");
		}
		Solution solution = new Solution(fileName, null, SD.FileService);
		solution.LoadPreferences();
		return solution;
	}

	public IProject FindProjectContainingFile(FileName fileName)
	{
		if (fileName == null)
		{
			throw new ArgumentNullException("fileName");
		}
		IProject project = CurrentProject;
		if (project != null && project.IsFileInProject(fileName))
		{
			return project;
		}
		ISolution solution = CurrentSolution;
		if (solution == null)
		{
			return null;
		}
		IProject result = null;
		foreach (IProject project2 in solution.Projects)
		{
			FileProjectItem fileProjectItem = project2.FindFile(fileName);
			if (fileProjectItem != null)
			{
				if (!fileProjectItem.IsLink)
				{
					return project2;
				}
				result = project2;
			}
		}
		return result;
	}
}
