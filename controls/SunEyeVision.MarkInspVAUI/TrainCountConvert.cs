using System;
using System.Globalization;
using System.Windows.Data;

using SunEyeVision.MarkInspUI;
using SunEyeVision.XmlUi;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.MarkInspVAUI;

public class TrainCountConvert : IValueConverter
{
	public object Convert(object value, Type type, object param, CultureInfo c)
	{
		int num = (int)value;
		return num > 0;
	}

	public object ConvertBack(object value, Type type, object param, CultureInfo c)
	{
		throw new NotImplementedException();
	}
}
