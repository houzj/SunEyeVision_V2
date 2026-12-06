using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.ModuleParamTool;

public class TreeViewDeepthConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num = 0;
		if (value is SevIoTreeNode vmIoTreeNode)
		{
			SevIoTreeNode vmIoTreeNode2 = vmIoTreeNode;
			while (vmIoTreeNode2.ParentNode != null)
			{
				vmIoTreeNode2 = vmIoTreeNode2.ParentNode;
				num++;
			}
		}
		double num2 = 380 - num * 19;
		return num2;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
