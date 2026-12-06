using System;
using System.Globalization;
using System.Windows.Data;

namespace ICSharpCode.WpfDesign.Designer.Services;

public class ClassNameConverter : IValueConverter
{
	public static ClassNameConverter Instance = new ClassNameConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		Type type = value as Type;
		if (type == null)
		{
			return value;
		}
		return type.Name + " (" + type.Namespace + ")";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
