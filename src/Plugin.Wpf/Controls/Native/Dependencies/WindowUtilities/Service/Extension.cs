using System.Windows;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public abstract class Extension
{
	public static readonly DependencyProperty DisabledExtensionsProperty = DependencyProperty.RegisterAttached("DisabledExtensions", typeof(string), typeof(Extension), new PropertyMetadata(null));

	public static readonly DependencyProperty DisableMouseOverExtensionsProperty = DependencyProperty.RegisterAttached("DisableMouseOverExtensions", typeof(bool), typeof(Extension), new PropertyMetadata(false));

	public static string GetDisabledExtensions(DependencyObject obj)
	{
		if (obj != null)
		{
			return (string)obj.GetValue(DisabledExtensionsProperty);
		}
		return null;
	}

	public static void SetDisabledExtensions(DependencyObject obj, string value)
	{
		obj.SetValue(DisabledExtensionsProperty, value);
	}

	public static bool GetDisableMouseOverExtensions(DependencyObject obj)
	{
		return (bool)obj.GetValue(DisableMouseOverExtensionsProperty);
	}

	public static void SetDisableMouseOverExtensions(DependencyObject obj, bool value)
	{
		obj.SetValue(DisableMouseOverExtensionsProperty, value);
	}
}
