using System;

namespace SunEyeVision.CodeBuild;

public static class ServiceSingleton
{
	private static readonly IServiceProvider fallbackServiceProvider = new FallbackServiceProvider();

	private static volatile IServiceProvider instance = fallbackServiceProvider;

	public static IServiceProvider ServiceProvider
	{
		get
		{
			return instance;
		}
		set
		{
			instance = value;
		}
	}

	public static T GetRequiredService<T>()
	{
		return (T)(instance.GetService(typeof(T)) ?? throw new ServiceNotFoundException(typeof(T)));
	}
}
