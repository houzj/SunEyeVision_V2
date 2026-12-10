using System;

namespace SunEyeVision.CodeBuild;

public class ProjectCreateInformation : ProjectInformation
{
	public string RootNamespace { get; set; }

	public TargetFramework TargetFramework { get; set; }

	public ProjectCreateInformation(ISolution solution, FileName outputFileName)
		: base(solution, outputFileName)
	{
		IdGuid = Guid.NewGuid();
		RootNamespace = string.Empty;
	}
}
