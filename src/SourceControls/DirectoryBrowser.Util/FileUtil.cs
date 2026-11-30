using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SunEyeVision.SourceCommon.DirectoryBrowser.Util;

internal class FileUtil
{
	public static string StringifyShort(long fileSize)
	{
		if ((double)fileSize > Math.Pow(1024.0, 2.0))
		{
			return (int)Math.Round((double)fileSize / Math.Pow(1024.0, 2.0)) + "MB";
		}
		if ((float)fileSize > 1024f)
		{
			return (int)Math.Round((float)fileSize / 1024f) + "MB";
		}
		return fileSize + "B";
	}

	public static ImageSource ToImageSource(Bitmap bitmap)
	{
		MemoryStream memoryStream = new MemoryStream();
		bitmap.Save(memoryStream, ImageFormat.Png);
		return BitmapFrame.Create(memoryStream);
	}

	public static ImageSource ToImageSource(Icon icon)
	{
		return ToImageSource(icon.ToBitmap());
	}
}
