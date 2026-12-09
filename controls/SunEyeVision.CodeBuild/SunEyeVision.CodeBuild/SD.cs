namespace SunEyeVision.CodeBuild;

public static class SD
{
	public static MSBuildEngine sBuildEngine = new MSBuildEngine();

	public static IMessageLoop MainThread => GetRequiredService<IMessageLoop>();

	public static IResourceService ResourceService => GetRequiredService<IResourceService>();

	public static IAnalyticsMonitor AnalyticsMonitor => GetRequiredService<IAnalyticsMonitor>();

	public static IFileService FileService => GetRequiredService<IFileService>();

	public static IAddInTree AddInTree => GetRequiredService<IAddInTree>();

	public static IProjectService ProjectService => GetRequiredService<IProjectService>();

	public static IFileSystem FileSystem => GetRequiredService<IFileSystem>();

	public static T GetRequiredService<T>() where T : class
	{
		return ServiceSingleton.ServiceProvider.GetRequiredService<T>();
	}
}
