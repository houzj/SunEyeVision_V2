using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SunEyeVision.SourceCommon.Xml;

namespace SunEyeVision.SourceCommon.Data;

public class ImageData : BaseNode
{
	public static ColorPalette tempPalette;

	public byte[] ImageBuffer;

	public string MemoryAddress;

	public int Width;

	public int Height;

	public int Size;

	public System.Windows.Media.PixelFormat PixelFormat = PixelFormats.Default;

	public const uint IMVS_PIX_MONO = 16777216u;

	public const uint IMVS_PIX_RGB = 33554432u;

	public const uint IMVS_PIX_COLOR = 33554432u;

	public const uint IMVS_PIX_CUSTOM = 2147483648u;

	public const uint IMVS_PIX_COLOR_MASK = 4278190080u;

	public const uint IMVS_PIX_OCCUPY1BIT = 65536u;

	public const uint IMVS_PIX_OCCUPY2BIT = 131072u;

	public const uint IMVS_PIX_OCCUPY4BIT = 262144u;

	public const uint IMVS_PIX_OCCUPY8BIT = 524288u;

	public const uint IMVS_PIX_OCCUPY12BIT = 786432u;

	public const uint IMVS_PIX_OCCUPY16BIT = 1048576u;

	public const uint IMVS_PIX_OCCUPY24BIT = 1572864u;

	public const uint IMVS_PIX_OCCUPY32BIT = 2097152u;

	public const uint IMVS_PIX_OCCUPY36BIT = 2359296u;

	public const uint IMVS_PIX_OCCUPY48BIT = 3145728u;

	public const uint IMVS_PIX_EFFECTIVE_PIXEL_SIZE_MASK = 16711680u;

	public const uint IMVS_PIX_EFFECTIVE_PIXEL_SIZE_SHIFT = 16u;

	public const uint IMVS_PIX_ID_MASK = 65535u;

	public const uint IMVS_PIX_COUNT = 70u;

	public const uint IMVS_PIX_MONO1P = 16842807u;

	public const uint IMVS_PIX_MONO2P = 16908344u;

	public const uint IMVS_PIX_MONO4P = 17039417u;

	public const uint IMVS_PIX_MONO8 = 17301505u;

	public const uint IMVS_PIX_MONO8_SIGNED = 17301506u;

	public const uint IMVS_PIX_MONO10 = 17825795u;

	public const uint IMVS_PIX_MONO10_PACKED = 17563652u;

	public const uint IMVS_PIX_MONO12 = 17825797u;

	public const uint IMVS_PIX_MONO12_PACKED = 17563654u;

	public const uint IMVS_PIX_MONO14 = 17825829u;

	public const uint IMVS_PIX_MONO16 = 17825799u;

	public const uint IMVS_PIX_BAYGR8 = 17301512u;

	public const uint IMVS_PIX_BAYRG8 = 17301513u;

	public const uint IMVS_PIX_BAYGB8 = 17301514u;

	public const uint IMVS_PIX_BAYBG8 = 17301515u;

	public const uint IMVS_PIX_BAYGR10 = 17825804u;

	public const uint IMVS_PIX_BAYRG10 = 17825805u;

	public const uint IMVS_PIX_BAYGB10 = 17825806u;

	public const uint IMVS_PIX_BAYBG10 = 17825807u;

	public const uint IMVS_PIX_BAYGR12 = 17825808u;

	public const uint IMVS_PIX_BAYRG12 = 17825809u;

	public const uint IMVS_PIX_BAYGB12 = 17825810u;

	public const uint IMVS_PIX_BAYBG12 = 17825811u;

	public const uint IMVS_PIX_BAYGR10_PACKED = 17563686u;

	public const uint IMVS_PIX_BAYRG10_PACKED = 17563687u;

	public const uint IMVS_PIX_BAYGB10_PACKED = 17563688u;

	public const uint IMVS_PIX_BAYBG10_PACKED = 17563689u;

	public const uint IMVS_PIX_BAYGR12_PACKED = 17563690u;

	public const uint IMVS_PIX_BAYRG12_PACKED = 17563691u;

	public const uint IMVS_PIX_BAYGB12_PACKED = 17563692u;

	public const uint IMVS_PIX_BAYBG12_PACKED = 17563693u;

	public const uint IMVS_PIX_BAYGR16 = 17825838u;

	public const uint IMVS_PIX_BAYRG16 = 17825839u;

	public const uint IMVS_PIX_BAYGB16 = 17825840u;

	public const uint IMVS_PIX_BAYBG16 = 17825841u;

	public const uint IMVS_PIX_RGB8_PACKED = 35127316u;

	public const uint IMVS_PIX_BGR8_PACKED = 35127317u;

	public const uint IMVS_PIX_RGBA8_PACKED = 35651606u;

	public const uint IMVS_PIX_BGRA8_PACKED = 35651607u;

	public const uint IMVS_PIX_RGB10_PACKED = 36700184u;

	public const uint IMVS_PIX_BGR10_PACKED = 36700185u;

	public const uint IMVS_PIX_RGB12_PACKED = 36700186u;

	public const uint IMVS_PIX_BGR12_PACKED = 36700187u;

	public const uint IMVS_PIX_RGB16_PACKED = 36700211u;

	public const uint IMVS_PIX_RGB10V1_PACKED = 35651612u;

	public const uint IMVS_PIX_RGB10V2_PACKED = 35651613u;

	public const uint IMVS_PIX_RGB12V1_PACKED = 35913780u;

	public const uint IMVS_PIX_RGB565_PACKED = 34603061u;

	public const uint IMVS_PIX_BGR565_PACKED = 34603062u;

	public const uint IMVS_PIX_YUV411_PACKED = 34340894u;

	public const uint IMVS_PIX_YUV422_PACKED = 34603039u;

	public const uint IMVS_PIX_YUV422_YUYV_PACKED = 34603058u;

	public const uint IMVS_PIX_YUV444_PACKED = 35127328u;

	public const uint IMVS_PIX_YCBCR8_CBYCR = 35127354u;

	public const uint IMVS_PIX_YCBCR422_8 = 34603067u;

	public const uint IMVS_PIX_YCBCR422_8_CBYCRY = 34603075u;

	public const uint IMVS_PIX_YCBCR411_8_CBYYCRYY = 34340924u;

	public const uint IMVS_PIX_YCBCR601_8_CBYCR = 35127357u;

	public const uint IMVS_PIX_YCBCR601_422_8 = 34603070u;

	public const uint IMVS_PIX_YCBCR601_422_8_CBYCRY = 34603076u;

	public const uint IMVS_PIX_YCBCR601_411_8_CBYYCRYY = 34340927u;

	public const uint IMVS_PIX_YCBCR709_8_CBYCR = 35127360u;

	public const uint IMVS_PIX_YCBCR709_422_8 = 34603073u;

	public const uint IMVS_PIX_YCBCR709_422_8_CBYCRY = 34603077u;

	public const uint IMVS_PIX_YCBCR709_411_8_CBYYCRYY = 34340930u;

	public const uint IMVS_PIX_RGB8_PLANAR = 35127329u;

	public const uint IMVS_PIX_RGB10_PLANAR = 36700194u;

	public const uint IMVS_PIX_RGB12_PLANAR = 36700195u;

	public const uint IMVS_PIX_RGB16_PLANAR = 36700196u;

	public const uint IMVS_PIX_Jpeg = 2149056513u;

	public const uint IMVS_PIX_Bmp = 2149580802u;

	static ImageData()
	{
		using (Bitmap bitmap = new Bitmap(1, 1, System.Drawing.Imaging.PixelFormat.Format8bppIndexed))
		{
			tempPalette = bitmap.Palette;
		}
		for (int i = 0; i < 256; i++)
		{
			tempPalette.Entries[i] = System.Drawing.Color.FromArgb(i, i, i);
		}
	}

	public static MPixelFormat GetPixelFormatCode(System.Windows.Media.PixelFormat pixelFormat)
	{
		if (PixelFormats.Gray8 == pixelFormat)
		{
			return MPixelFormat.Gray8;
		}
		if (PixelFormats.Rgb24 == pixelFormat)
		{
			return MPixelFormat.Rgb24;
		}
		return MPixelFormat.Unknow;
	}

	public static System.Windows.Media.PixelFormat GetPixelFormatByProtocol(uint pixelFormatCode)
	{
		return pixelFormatCode switch
		{
			17301505u => PixelFormats.Gray8, 
			35127316u => PixelFormats.Rgb24, 
			_ => PixelFormats.Gray8, 
		};
	}

	private static bool ThumbnailCallback()
	{
		return false;
	}

	public static BitmapImage CreateThumbnailLowMemory(string fileName, double panelWidth, double panelHeight)
	{
		Image image = null;
		Image image2 = null;
		try
		{
			Image.GetThumbnailImageAbort callback = ThumbnailCallback;
			image2 = Image.FromStream(new MemoryStream(File.ReadAllBytes(fileName)));
			if (image2 == null)
			{
				return null;
			}
			double val = panelWidth / (double)image2.Width;
			double val2 = panelHeight / (double)image2.Height;
			float num = (float)Math.Min(val, val2);
			int thumbWidth = image2.Width;
			int thumbHeight = image2.Height;
			if (num < 1f)
			{
				thumbWidth = (int)Math.Round((float)image2.Width * num);
				thumbHeight = (int)Math.Round((float)image2.Height * num);
			}
			MemoryStream memoryStream = new MemoryStream();
			image = image2.GetThumbnailImage(thumbWidth, thumbHeight, callback, IntPtr.Zero);
			using (Bitmap bitmap = new Bitmap(image.Width, image.Height))
			{
				bitmap.SetResolution(image.HorizontalResolution, image.VerticalResolution);
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					graphics.Clear(System.Drawing.Color.White);
					graphics.DrawImageUnscaled(image, 0, 0);
				}
				bitmap.Save(memoryStream, ImageFormat.Bmp);
			}
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.StreamSource = memoryStream;
			bitmapImage.DecodePixelHeight = (int)panelHeight;
			bitmapImage.CreateOptions = BitmapCreateOptions.DelayCreation;
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.EndInit();
			bitmapImage.Freeze();
			return bitmapImage;
		}
		catch
		{
			return null;
		}
		finally
		{
			image2?.Dispose();
			image?.Dispose();
		}
	}

	public static BitmapImage CreateThumbnail(string fileName, double panelWidth = 0.0, double panelHeight = 0.0)
	{
		try
		{
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			using (Stream streamSource = new MemoryStream(File.ReadAllBytes(fileName)))
			{
				bitmapImage.StreamSource = streamSource;
				bitmapImage.DecodePixelHeight = (int)panelHeight;
				bitmapImage.DecodePixelWidth = (int)panelWidth;
				bitmapImage.EndInit();
			}
			return bitmapImage;
		}
		catch
		{
			return null;
		}
	}

	private static void GetImageSize(string fileName, out int imageWidth, out int imageHeight)
	{
		using Stream bitmapStream = new MemoryStream(File.ReadAllBytes(fileName));
		BitmapFrame bitmapFrame = BitmapFrame.Create(bitmapStream, BitmapCreateOptions.DelayCreation, BitmapCacheOption.None);
		imageWidth = bitmapFrame.PixelWidth;
		imageHeight = bitmapFrame.PixelHeight;
	}

	public static BitmapImage CreateRoiThumbnail(string fileName, double panelWidth, double panelHeight, Int32Rect rect)
	{
		try
		{
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.SourceRect = rect;
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			using (Stream streamSource = new MemoryStream(File.ReadAllBytes(fileName)))
			{
				bitmapImage.StreamSource = streamSource;
				bitmapImage.DecodePixelHeight = (int)panelHeight;
				bitmapImage.DecodePixelWidth = (int)panelWidth;
				bitmapImage.EndInit();
			}
			return bitmapImage;
		}
		catch
		{
			return null;
		}
	}

	public void SaveGrayImage(string saveName)
	{
		if (ImageBuffer == null || ImageBuffer.Length == 0)
		{
			throw new Exception("保存图像：无图像数据");
		}
		if (Width * Height != ImageBuffer.Length)
		{
			throw new Exception("保存图像：图像数据长度错误");
		}
		Bitmap bitmap = null;
		try
		{
			bitmap = GetGrayBitmapFromGrayData(ImageBuffer, Width, Height);
			bitmap?.Save(saveName);
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			bitmap?.Dispose();
		}
	}

	public static Bitmap GetGrayBitmapFromGrayData(byte[] rawValues, int width, int height)
	{
		Bitmap bitmap = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format8bppIndexed);
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format8bppIndexed);
		int stride = bitmapData.Stride;
		IntPtr scan = bitmapData.Scan0;
		int num = 0;
		for (int i = 0; i < height; i++)
		{
			Marshal.Copy(rawValues, num, scan, width);
			num += width;
			scan += stride;
		}
		bitmap.UnlockBits(bitmapData);
		bitmap.Palette = tempPalette;
		return bitmap;
	}

	public static Bitmap ToGrayBitmap(byte[] rawValues, int width, int height)
	{
		Bitmap bitmap = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format8bppIndexed);
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format8bppIndexed);
		int stride = bitmapData.Stride;
		int num = stride - width;
		IntPtr scan = bitmapData.Scan0;
		int num2 = stride * height;
		int num3 = 0;
		int num4 = 0;
		byte[] array = new byte[num2];
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				array[num3++] = rawValues[num4++];
			}
			num3 += num;
		}
		Marshal.Copy(array, 0, scan, num2);
		bitmap.UnlockBits(bitmapData);
		ColorPalette palette;
		using (Bitmap bitmap2 = new Bitmap(1, 1, System.Drawing.Imaging.PixelFormat.Format8bppIndexed))
		{
			palette = bitmap2.Palette;
		}
		for (int k = 0; k < 256; k++)
		{
			palette.Entries[k] = System.Drawing.Color.FromArgb(k, k, k);
		}
		bitmap.Palette = palette;
		return bitmap;
	}

	public IntPtr GetImagePointer()
	{
		byte[] imageBuffer = ImageBuffer;
		int num = imageBuffer.Length;
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		try
		{
			Marshal.Copy(imageBuffer, 0, intPtr, num);
			return intPtr;
		}
		finally
		{
		}
	}
}
