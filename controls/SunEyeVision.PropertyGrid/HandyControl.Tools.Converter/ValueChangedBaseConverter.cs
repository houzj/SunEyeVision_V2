using System;
using System.Globalization;
using System.Windows.Data;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.PropertyGrid.EventArgs;
using SunEyeVision.PropertyGrid.Tools.Helper;

namespace SunEyeVision.PropertyGrid.Tools.Converter;

public class ValueChangedBaseConverter : IValueConverter
{
	public PropertyItem PropertyItemA { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (PropertyItemA != null)
		{
			object propertyValue = ReflectionHelper.GetPropertyValue(PropertyItemA.DataSourceObj, PropertyItemA.PropertyDescriptorA.Name);
			PropertyValueChangedEventArgs e = new PropertyValueChangedEventArgs(PropertyItemA.DataSourceObj, PropertyItemA.PropertyDescriptorA, propertyValue, value);
			PropertyItemA.PropertyValueChangedA?.NotifyPropertyChanged(e);
		}
		return value;
	}
}
