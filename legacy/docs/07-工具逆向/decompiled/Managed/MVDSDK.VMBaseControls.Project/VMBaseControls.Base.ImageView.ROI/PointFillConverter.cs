using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace VMBaseControls.Base.ImageView.ROI;

public class PointFillConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		Point point = (Point)values[0];
		MoveAreaPage moveAreaPage = parameter as MoveAreaPage;
		return new Point(moveAreaPage.ActualWidth * (point.X - moveAreaPage.OriPoint.X) / moveAreaPage.PointsWidth, moveAreaPage.ActualHeight * (point.Y - moveAreaPage.OriPoint.Y) / moveAreaPage.PointsHeight);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
