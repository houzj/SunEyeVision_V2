using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SunEyeVision.CodeBuild;

public abstract class ProjectTemplate : TemplateBase
{
	public virtual IEnumerable<TargetFramework> SupportedTargetFrameworks => Enumerable.Empty<TargetFramework>();

	public virtual bool IsVisible(ISolution solution)
	{
		return true;
	}

	public abstract ProjectTemplateResult CreateProjects(ProjectTemplateOptions options);

	internal ProjectTemplateResult CreateAndOpenSolution(ProjectTemplateOptions options, string solutionDirectory, string solutionName)
	{
		FileName fileName = FileName.Create(Path.Combine(solutionDirectory, solutionName + ".sln"));
		bool flag = false;
		ISolution solution = SD.ProjectService.CreateEmptySolutionFile(fileName);
		try
		{
			options.Solution = solution;
			options.SolutionFolder = solution;
			ProjectTemplateResult projectTemplateResult = CreateProjects(options);
			if (projectTemplateResult == null)
			{
				return null;
			}
			solution.Save();
			return projectTemplateResult;
		}
		finally
		{
			if (!flag)
			{
				solution.Dispose();
			}
		}
	}

	public virtual void RunOpenActions(ProjectTemplateResult result)
	{
	}
}
