using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HikUtil.SunEyeVision.SourceCommon.UtilSpace;

public static class ImageUtil
{
	[DllImport("gdi32.dll", SetLastError = true)]
	private static extern bool DeleteObject(IntPtr hObject);

	public static BitmapImage BitmapToBitmapImage(this Bitmap bitmap)
	{
		using MemoryStream memoryStream = new MemoryStream();
		bitmap.Save(memoryStream, ImageFormat.Png);
		memoryStream.Position = 0L;
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
		bitmapImage.StreamSource = memoryStream;
		bitmapImage.EndInit();
		bitmapImage.Freeze();
		return bitmapImage;
	}

	public static Bitmap BitmapImageToBitmap(this BitmapImage bitmapImage)
	{
		using MemoryStream stream = new MemoryStream();
		BitmapEncoder bitmapEncoder = new BmpBitmapEncoder();
		bitmapEncoder.Frames.Add(BitmapFrame.Create(bitmapImage));
		bitmapEncoder.Save(stream);
		Bitmap original = new Bitmap(stream);
		return new Bitmap(original);
	}

	public static BitmapImage ConvertRenderTargetBitmapToBitmapImage(this RenderTargetBitmap wbm)
	{
		BitmapImage bitmapImage = new BitmapImage();
		using (MemoryStream memoryStream = new MemoryStream())
		{
			BmpBitmapEncoder bmpBitmapEncoder = new BmpBitmapEncoder();
			bmpBitmapEncoder.Frames.Add(BitmapFrame.Create(wbm));
			bmpBitmapEncoder.Save(memoryStream);
			bitmapImage.BeginInit();
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.CreateOptions = BitmapCreateOptions.PreservePixelFormat;
			bitmapImage.StreamSource = new MemoryStream(memoryStream.ToArray());
			bitmapImage.EndInit();
			bitmapImage.Freeze();
		}
		return bitmapImage;
	}

	public static Bitmap ImageSourceToBitmap(this ImageSource imageSource)
	{
		BitmapSource bitmapSource = (BitmapSource)imageSource;
		Bitmap bitmap = new Bitmap(bitmapSource.PixelWidth, bitmapSource.PixelHeight, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(System.Drawing.Point.Empty, bitmap.Size), ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
		bitmapSource.CopyPixels(Int32Rect.Empty, bitmapData.Scan0, bitmapData.Height * bitmapData.Stride, bitmapData.Stride);
		bitmap.UnlockBits(bitmapData);
		return bitmap;
	}

	public static ImageSource BitmapToImageSource(this Bitmap bitmap)
	{
		IntPtr hbitmap = bitmap.GetHbitmap();
		ImageSource result = Imaging.CreateBitmapSourceFromHBitmap(hbitmap, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
		if (!DeleteObject(hbitmap))
		{
			throw new Win32Exception();
		}
		return result;
	}

	public static byte[] BitmapImageToByteArray(this BitmapImage bmp)
	{
		byte[] result = null;
		try
		{
			Stream streamSource = bmp.StreamSource;
			if (streamSource != null && streamSource.Length > 0)
			{
				streamSource.Position = 0L;
				using BinaryReader binaryReader = new BinaryReader(streamSource);
				result = binaryReader.ReadBytes((int)streamSource.Length);
			}
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
		}
		return result;
	}

	public static BitmapImage ByteArrayToBitmapImage(this byte[] array)
	{
		using MemoryStream streamSource = new MemoryStream(array);
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
		bitmapImage.StreamSource = streamSource;
		bitmapImage.EndInit();
		bitmapImage.Freeze();
		return bitmapImage;
	}

	public static Bitmap ConvertByteArrayToBitmap(this byte[] bytes)
	{
		Bitmap result = null;
		try
		{
			if (bytes != null && bytes.Length != 0)
			{
				MemoryStream stream = new MemoryStream(bytes);
				result = new Bitmap(stream);
			}
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
		}
		return result;
	}

	public static byte[] BitmapToByteArray(this Bitmap bitmap)
	{
		MemoryStream memoryStream = new MemoryStream();
		bitmap.Save(memoryStream, ImageFormat.Bmp);
		byte[] buffer = memoryStream.GetBuffer();
		memoryStream.Close();
		memoryStream.Dispose();
		return buffer;
	}
}
