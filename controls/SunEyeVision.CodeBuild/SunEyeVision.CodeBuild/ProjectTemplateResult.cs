using System;
using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

public class ProjectTemplateResult
{
	private readonly ProjectTemplateOptions options;

	private readonly IList<IProject> newProjects = new List<IProject>();

	public ProjectTemplateOptions Options => options;

	public ProjectTemplateResult(ProjectTemplateOptions options)
	{
		if (options == null)
		{
			throw new ArgumentNullException("options");
		}
		this.options = options;
	}
}
