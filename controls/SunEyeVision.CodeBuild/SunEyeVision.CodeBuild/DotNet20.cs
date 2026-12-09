using System;
using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

internal sealed class DotNet20 : DotNet2x
{
	public override string TargetFrameworkVersion => "v2.0";

	public override string DisplayName => ".NET Framework 2.0";

	public override Version Version => Versions.V2_0;

	public override Version MinimumMSBuildVersion => Versions.V2_0;

	public override IReadOnlyList<DomAssemblyName> ReferenceAssemblies => RedistLists.Net20;
}
