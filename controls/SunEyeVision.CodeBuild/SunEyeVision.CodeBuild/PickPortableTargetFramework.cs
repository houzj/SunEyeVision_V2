using System;

namespace SunEyeVision.CodeBuild;

internal sealed class PickPortableTargetFramework : TargetFramework
{
	public override string TargetFrameworkVersion => "PickPortableTargetFramework";

	public override string DisplayName => Profile.PortableSubsetDisplayName + StringParser.Parse(" (${res:PortableLibrary.ChooseTargetFrameworks})");

	public override Version Version => new Version(4, 0);

	public override Version MinimumMSBuildVersion => new Version(4, 0);

	public override bool Equals(object obj)
	{
		return obj is PickPortableTargetFramework;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
