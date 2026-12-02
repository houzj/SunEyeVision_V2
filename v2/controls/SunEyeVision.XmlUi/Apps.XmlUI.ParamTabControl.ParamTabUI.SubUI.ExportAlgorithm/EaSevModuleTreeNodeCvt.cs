using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.XmlUi.ParamTabControl.ParamTabUI.SubUI.ExportAlgorithm;

public class EaSevModuleTreeNodeCvt : IValueConverter
{
	public static EaSevModuleTreeNodeCvt Cvt = new EaSevModuleTreeNodeCvt();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is EaSevModuleTreeNode node)
		{
			return node.IsEnableBySevModule();
		}
		return true;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
