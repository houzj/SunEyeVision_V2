using System;
using System.IO;

namespace SunEyeVision.CodeBuild;

public class CSharpProjectBehavior : ProjectBehavior
{
	public CSharpProjectBehavior(CSharpProject project, ProjectBehavior next = null)
		: base(project, next)
	{
	}

	public override ItemType GetDefaultItemType(string fileName)
	{
		if (string.Equals(Path.GetExtension(fileName), ".cs", StringComparison.OrdinalIgnoreCase))
		{
			return ItemType.Compile;
		}
		return base.GetDefaultItemType(fileName);
	}
}
