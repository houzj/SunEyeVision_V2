using System;
using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

internal sealed class DotNet35 : DotNet2x
{
	public override string TargetFrameworkVersion => "v3.5";

	public override string DisplayName => ".NET Framework 3.5";

	public override Version Version => Versions.V3_5;

	public override Version MinimumMSBuildVersion => Versions.V3_5;

	public override IReadOnlyList<DomAssemblyName> ReferenceAssemblies => RedistLists.Net35;
}
