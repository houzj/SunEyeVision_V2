using System.Collections.Generic;
using System.Linq;

namespace VM.CodeBuild;

public class ConvertToPortableLibraryProjectBehavior : ProjectBehavior
{
	public override IEnumerable<TargetFramework> GetAvailableTargetFrameworks()
	{
		return base.GetAvailableTargetFrameworks().Concat(new PickPortableTargetFramework[1]
		{
			new PickPortableTargetFramework()
		});
	}
}
