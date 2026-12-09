using System;
using System.Windows;

namespace SunEyeVision.PropertyGrid.Tools;

public class HResourceHelper
{
	private static ResourceDictionary _theme;

	public static T GetResource<T>(string key)
	{
		if (Application.Current.TryFindResource(key) is T result)
		{
			return result;
		}
		return default;
	}

	internal static T GetResourceInternal<T>(string key)
	{
		if (GetTheme()[key] is T result)
		{
			return result;
		}
		return default;
	}

	public static ResourceDictionary GetTheme()
	{
		return _theme ?? GetStandaloneTheme();
	}

	public static ResourceDictionary GetStandaloneTheme()
	{
		return new ResourceDictionary
		{
			Source = new Uri("pack://application:,,,/SunEyeVision.PropertyGrid;component/Themes/Theme.xaml")
		};
	}
}
