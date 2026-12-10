using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Design.Convert;

public class ImageConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is string @base))
		{
			return null;
		}
		byte[] array = @base.Base64ToBytes();
		if (array == null)
		{
			return null;
		}
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		bitmapImage.StreamSource = new MemoryStream(array);
		bitmapImage.EndInit();
		return bitmapImage;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
