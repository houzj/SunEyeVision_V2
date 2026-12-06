using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SunEyeVision.Frontend.Controls;

public class VisibilityToBoolConverter : IValueConverter
{
	private bool _inverted;

	private bool _not;

	public bool Inverted
	{
		get
		{
			return _inverted;
		}
		set
		{
			_inverted = value;
		}
	}

	public bool Not
	{
		get
		{
			return _not;
		}
		set
		{
			_not = value;
		}
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Inverted ? BoolToVisibility(value) : VisibilityToBool(value);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Inverted ? VisibilityToBool(value) : BoolToVisibility(value);
	}

	private object VisibilityToBool(object value)
	{
		return ((Visibility)value == Visibility.Visible) ^ Not;
	}

	private object BoolToVisibility(object value)
	{
		return (!((bool)value ^ Not)) ? Visibility.Collapsed : Visibility.Visible;
	}
}
