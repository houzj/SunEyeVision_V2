using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.Data.Common;

public class GroupIndexConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values.Length > 1 && values[1] is ListCollectionView listCollectionView)
		{
			return listCollectionView.Groups.IndexOf(values[0]);
		}
		return -1;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
