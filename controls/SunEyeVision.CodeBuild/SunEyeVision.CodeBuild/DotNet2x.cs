namespace SunEyeVision.CodeBuild;

internal abstract class DotNet2x : TargetFramework
{
	public override bool IsDesktopFramework => true;

	public override string SupportedRuntimeVersion => "v2.0.50727";

	public override bool IsAvailable()
	{
		return DotnetDetection.IsDotnet35SP1Installed();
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
