using System;
using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

internal class DotNet4x : TargetFramework
{
	private readonly Version version;

	private readonly string targetFrameworkVersion;

	private readonly string displayName;

	private readonly IReadOnlyList<DomAssemblyName> redistList;

	private readonly Func<bool> isAvailable;

	public override string TargetFrameworkVersion => targetFrameworkVersion;

	public override string DisplayName => displayName;

	public override Version Version => version;

	public override Version MinimumMSBuildVersion => Versions.V4_0;

	public override string SupportedRuntimeVersion => "v4.0";

	public override string SupportedSku
	{
		get
		{
			string text = ".NETFramework,Version=" + TargetFrameworkVersion;
			if (!string.IsNullOrEmpty(TargetFrameworkProfile))
			{
				text = text + ",Profile=" + TargetFrameworkProfile;
			}
			return text;
		}
	}

	public override bool RequiresAppConfigEntry => true;

	public override bool IsDesktopFramework => true;

	public override IReadOnlyList<DomAssemblyName> ReferenceAssemblies => redistList;

	public override SolutionFormatVersion MinimumSolutionVersion
	{
		get
		{
			if (Version <= Versions.V4_0)
			{
				return SolutionFormatVersion.VS2010;
			}
			return SolutionFormatVersion.VS2012;
		}
	}

	public DotNet4x(Version version, IReadOnlyList<DomAssemblyName> redistList, Func<bool> isAvailable)
	{
		this.version = version;
		targetFrameworkVersion = "v" + version;
		displayName = ".NET Framework " + version;
		this.redistList = redistList;
		this.isAvailable = isAvailable;
	}

	public override bool IsAvailable()
	{
		return isAvailable();
	}

	public override bool IsBasedOn(TargetFramework fx)
	{
		if (fx != null && fx.IsDesktopFramework)
		{
			return fx.Version <= Version;
		}
		return false;
	}
}
