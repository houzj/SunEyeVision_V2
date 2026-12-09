using System.ComponentModel;
using SunEyeVision.CodeBuild.Define;

namespace SunEyeVision.CodeBuild;

public static class PropertyService
{
	private static IPropertyService Service => ServiceSingleton.GetRequiredService<IPropertyService>();

	private static Properties properties => Service.MainPropertiesContainer;

	public static DirectoryName ConfigDirectory => Service.ConfigDirectory;

	public static DirectoryName DataDirectory => Service.DataDirectory;

	public static event PropertyChangedEventHandler PropertyChanged
	{
		add
		{
			properties.PropertyChanged += value;
		}
		remove
		{
			properties.PropertyChanged -= value;
		}
	}
}
