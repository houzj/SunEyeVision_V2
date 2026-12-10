namespace SunEyeVision.CodeBuild;

public class ProjectTemplateOptions
{
	public DirectoryName ProjectBasePath { get; set; }

	public ISolution Solution { get; set; }

	public ISolutionFolder SolutionFolder { get; set; }

	public string ProjectName { get; set; }

	public TargetFramework TargetFramework { get; set; }
}
