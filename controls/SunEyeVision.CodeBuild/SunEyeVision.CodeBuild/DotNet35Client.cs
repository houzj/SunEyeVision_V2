using System;
using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

internal sealed class DotNet35Client : DotNet2x
{
	public override string TargetFrameworkVersion => "v3.5";

	public override string TargetFrameworkProfile => "Client";

	public override string DisplayName => ".NET Framework 3.5 Client Profile";

	public override string SupportedSku => "Client";

	public override bool RequiresAppConfigEntry => true;

	public override Version Version => Versions.V3_5;

	public override Version MinimumMSBuildVersion => Versions.V3_5;

	public override IReadOnlyList<DomAssemblyName> ReferenceAssemblies => RedistLists.Net35Client;

	public override bool IsBasedOn(TargetFramework fx)
	{
		return fx == this;
	}
}
