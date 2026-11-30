using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class DataTemplateConverter : IValueConverter
{
	private static ResourceDictionary _ResourceDictionary;

	public ResourceDictionary ResourceDictionary
	{
		get
		{
			if (_ResourceDictionary == null)
			{
				_ResourceDictionary = (ResourceDictionary)Application.LoadComponent(new Uri("/GateWayFrameworkMain;component/EventConfigUI/EventConfigDataTemplate.xaml", UriKind.Relative));
			}
			return _ResourceDictionary;
		}
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (ResourceDictionary == null)
		{
			return null;
		}
		if (ResourceDictionary.Contains((string)value))
		{
			return ResourceDictionary[(string)value] as DataTemplate;
		}
		return ResourceDictionary["Default"] as DataTemplate;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
