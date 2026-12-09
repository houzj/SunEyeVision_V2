using System;
using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

internal class DotNet4xClient : DotNet4x
{
	public override string DisplayName => base.DisplayName + " Client Profile";

	public override string TargetFrameworkProfile => "Client";

	public DotNet4xClient(Version version, IReadOnlyList<DomAssemblyName> redistList, Func<bool> isAvailable)
		: base(version, redistList, isAvailable)
	{
	}

	public override bool IsBasedOn(TargetFramework fx)
	{
		if (fx != null && fx.IsDesktopFramework && fx.TargetFrameworkProfile == "Client")
		{
			return fx.Version <= Version;
		}
		return false;
	}
}
