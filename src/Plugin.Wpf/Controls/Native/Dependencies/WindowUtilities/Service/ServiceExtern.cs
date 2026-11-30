using System;
using System.ComponentModel.Design;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public static class ServiceExtern
{
	public static ExtensionManager ExtensionManager(this ServiceContainer serviceContainer)
	{
		return GetRequiredService<ExtensionManager>(serviceContainer);
	}

	public static T GetRequiredService<T>(ServiceContainer serviceContainer) where T : class
	{
		T val = (T)serviceContainer.GetService(typeof(T));
		if (val == null)
		{
			throw new ArgumentNullException(typeof(T).ToString());
		}
		return val;
	}

	public static T GetService<T>(this ServiceContainer serviceContainer) where T : class
	{
		return (T)serviceContainer.GetService(typeof(T));
	}
}
