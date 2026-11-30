using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using SunEyeVision.SourceCommon.DirectoryBrowser.Model;

namespace SunEyeVision.SourceCommon.DirectoryBrowser;

public class Type2VisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return Visibility.Collapsed;
		}
		try
		{
			if ((DirectoryItem.ItemType)value == DirectoryItem.ItemType.Directory)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
		catch
		{
			return Visibility.Collapsed;
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
