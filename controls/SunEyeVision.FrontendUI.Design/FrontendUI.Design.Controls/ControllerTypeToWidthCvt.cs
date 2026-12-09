using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class ControllerTypeToWidthCvt : IValueConverter
{
	public const string RunOnce = "RunOnce";

	public const string Boder = "Boder";

	public const string ContinueAndStop = "ContinueAndStop";

	public static ControllerTypeToWidthCvt Cvt = new ControllerTypeToWidthCvt();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is ControllerType controllerType)
		{
			switch (controllerType)
			{
			case ControllerType.OnlyRunOnce:
				return (parameter?.ToString() == "RunOnce") ? "*" : "0";
			case ControllerType.OnlyContinueAndStop:
				return (parameter?.ToString() == "ContinueAndStop") ? "*" : "0";
			case ControllerType.Both:
				if (parameter?.ToString() == "RunOnce")
				{
					return "*";
				}
				if (parameter?.ToString() == "ContinueAndStop")
				{
					return "*";
				}
				return "0.1*";
			}
		}
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
