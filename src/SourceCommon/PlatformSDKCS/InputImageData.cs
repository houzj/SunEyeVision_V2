using System;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 图像数据类型
/// </summary>
public class InputImageData
{
	public IntPtr Data;

	public uint DataLen;

	public int Width;

	public int Height;

	public ImagePixelFormat Pixelformat;

	public ImageName Names;

	public InputImageData()
	{
		Data = IntPtr.Zero;
		DataLen = 0u;
		Width = 0;
		Height = 0;
		Pixelformat = ImagePixelFormat.IMAGE_PIXEL_FORMAT_NULL;
		Names = new ImageName();
	}

	public InputImageData(ImageBaseData imageData)
	{
		InitImageData(imageData);
		Names = new ImageName();
	}

	public InputImageData(ImageBaseData imageData, ImageName imageName)
	{
		InitImageData(imageData);
		Names = imageName;
	}

	private void InitImageData(ImageBaseData imageData)
	{
		Data = imageData.ImageDataPtr;
		DataLen = imageData.DataLen;
		Width = imageData.Width;
		Height = imageData.Height;
		Pixelformat = ImagePixelFormat.IMAGE_PIXEL_FORMAT_MONO8;
		if (35127316 == imageData.Pixelformat)
		{
			Pixelformat = ImagePixelFormat.IMAGE_PIXEL_FORMAT_RGB24;
		}
		else if (35127329 == imageData.Pixelformat)
		{
			Pixelformat = ImagePixelFormat.IMAGE_PIXEL_FORMAT_RGB24_P3;
		}
	}
}
