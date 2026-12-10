using System;

namespace SunEyeVision.CodeBuild;

public interface ISolutionItem
{
	ISolutionFolder ParentFolder { get; set; }

	ISolution ParentSolution { get; }

	Guid IdGuid { get; set; }

	Guid TypeGuid { get; }
}
