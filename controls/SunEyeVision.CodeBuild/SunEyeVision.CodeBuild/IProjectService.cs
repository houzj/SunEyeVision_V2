using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

public interface IProjectService
{
	ISolution CurrentSolution { get; }

	IProject CurrentProject { get; set; }

	IReadOnlyList<TargetFramework> TargetFrameworks { get; }

	event PropertyChangedEventHandler<ISolution> CurrentSolutionChanged;

	event PropertyChangedEventHandler<IProject> CurrentProjectChanged;

	ISolution CreateEmptySolutionFile(FileName fileName);

	IProject FindProjectContainingFile(FileName fileName);
}
