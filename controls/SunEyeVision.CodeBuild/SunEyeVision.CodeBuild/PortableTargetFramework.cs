using System;
using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

public class PortableTargetFramework : TargetFramework
{
	private readonly string targetFrameworkVersion;

	private readonly string targetFrameworkProfile;

	private readonly string displayName;

	private readonly IReadOnlyList<DomAssemblyName> redistList;

	public override string TargetFrameworkVersion => targetFrameworkVersion;

	public override string TargetFrameworkProfile => targetFrameworkProfile;

	public override string DisplayName => displayName;

	public override Version Version
	{
		get
		{
			string text = targetFrameworkVersion;
			if (!(text == "v4.0"))
			{
				if (!(text == "v4.5"))
				{
				}
				return Versions.V4_5;
			}
			return Versions.V4_0;
		}
	}

	public override Version MinimumMSBuildVersion => new Version(4, 0);

	public PortableTargetFramework(Profile profile)
	{
		targetFrameworkVersion = profile.TargetFrameworkVersion;
		targetFrameworkProfile = profile.TargetFrameworkProfile;
		displayName = profile.DisplayName;
		redistList = profile.ReferenceAssemblies;
	}

	public PortableTargetFramework(string targetFrameworkVersion, string targetFrameworkProfile)
	{
		this.targetFrameworkVersion = targetFrameworkVersion;
		this.targetFrameworkProfile = targetFrameworkProfile;
		displayName = Profile.PortableSubsetDisplayName + " (" + targetFrameworkVersion + "-" + targetFrameworkProfile + ")";
		redistList = EmptyList<DomAssemblyName>.Instance;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is PortableTargetFramework portableTargetFramework))
		{
			return false;
		}
		if (TargetFrameworkVersion == portableTargetFramework.TargetFrameworkVersion)
		{
			return TargetFrameworkProfile == portableTargetFramework.TargetFrameworkProfile;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return TargetFrameworkVersion.GetHashCode() ^ TargetFrameworkProfile.GetHashCode();
	}
}
