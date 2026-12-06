using System;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace SunEyeVision.Frontend.Controls;

public class TrimmedTextBoxToolTipVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return Visibility.Collapsed;
		}
		try
		{
			bool flag = false;
			if (value is TextBox)
			{
				flag = IsTextTrimmed(value as TextBox);
			}
			if (flag)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
		catch
		{
			return Visibility.Visible;
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	private bool IsTextTrimmed(TextBox textBox)
	{
		if (textBox == null)
		{
			return true;
		}
		Typeface typeface = new Typeface(textBox.FontFamily, textBox.FontStyle, textBox.FontWeight, textBox.FontStretch);
		FormattedText formattedText = new FormattedText(textBox.Text, Thread.CurrentThread.CurrentCulture, textBox.FlowDirection, typeface, textBox.FontSize, textBox.Foreground);
		return formattedText.Width > textBox.Width;
	}
}
