using System;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace SunEyeVision.Frontend.Controls;

public class StringToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is TextBox)
		{
			bool flag = false;
			flag = IsTextTrimmed(value as TextBox);
			string text = ((TextBox)value).Text;
			return (!(text != "") || text == null || !flag) ? Visibility.Collapsed : Visibility.Visible;
		}
		return Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}

	private bool IsTextTrimmed(TextBox textBox)
	{
		if (textBox == null)
		{
			return true;
		}
		Typeface typeface = new Typeface(textBox.FontFamily, textBox.FontStyle, textBox.FontWeight, textBox.FontStretch);
		FormattedText formattedText = new FormattedText(textBox.Text, Thread.CurrentThread.CurrentCulture, textBox.FlowDirection, typeface, textBox.FontSize, textBox.Foreground);
		return formattedText.Width + 35.0 > textBox.ActualWidth;
	}
}
