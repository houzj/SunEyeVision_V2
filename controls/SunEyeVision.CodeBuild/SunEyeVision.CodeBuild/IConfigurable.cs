namespace SunEyeVision.CodeBuild;

public interface IConfigurable
{
	IConfigurationOrPlatformNameCollection ConfigurationNames { get; }

	IConfigurationOrPlatformNameCollection PlatformNames { get; }

	ConfigurationAndPlatform ActiveConfiguration { get; set; }
}
