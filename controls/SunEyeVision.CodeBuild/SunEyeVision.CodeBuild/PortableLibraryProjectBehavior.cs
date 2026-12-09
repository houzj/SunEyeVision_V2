using System.Collections.Generic;
using System.Linq;

namespace SunEyeVision.CodeBuild;

public class PortableLibraryProjectBehavior : ProjectBehavior
{
	internal const string PortableTargetsPath = "$(MSBuildExtensionsPath32)\\Microsoft\\Portable\\$(TargetFrameworkVersion)\\";

	internal const string NormalTargetsPath = "$(MSBuildToolsPath)\\";

	internal const string PortableCSharpTargets = "Microsoft.Portable.CSharp.targets";

	internal const string NormalCSharpTargets = "Microsoft.CSharp.targets";

	internal const string PortableVBTargets = "Microsoft.Portable.VisualBasic.targets";

	internal const string NormalVBTargets = "Microsoft.VisualBasic.targets";

	public override TargetFramework CurrentTargetFramework
	{
		get
		{
			string targetFrameworkVersion = ((CompilableProject)Project).TargetFrameworkVersion;
			string targetFrameworkProfile = ((CompilableProject)Project).TargetFrameworkProfile;
			Profile profile = Profile.LoadProfile(targetFrameworkVersion, targetFrameworkProfile);
			if (profile != null)
			{
				return new PortableTargetFramework(profile);
			}
			return new PortableTargetFramework(targetFrameworkVersion, targetFrameworkProfile);
		}
	}

	public override IEnumerable<TargetFramework> GetAvailableTargetFrameworks()
	{
		TargetFramework[] array = new TargetFramework[2]
		{
			CurrentTargetFramework,
			new PickPortableTargetFramework()
		};
		if (Project.Language == "C#" || Project.Language == "VB")
		{
			return base.GetAvailableTargetFrameworks().Union(array);
		}
		return array;
	}
}
