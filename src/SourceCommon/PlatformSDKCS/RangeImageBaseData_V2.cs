using System;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class RangeImageBaseData_V2 : ImageBaseData_Base
{
	/// <summary>
	/// 图像像素格式 可选参数:ImvsSdkDefine.IMVS_IMG_FORMAT_Coord3D_C16
	/// </summary>
	public VMPixelFormat Pixelformat { get; internal set; }

	/// <summary>
	/// 图像数据
	/// </summary>
	public IntPtr ImageData { get; internal set; }

	public ImageBaseData_V2 IntensityImageData { get; internal set; }

	public int Xoffset { get; internal set; }

	public int Yoffset { get; internal set; }

	public int Zoffset { get; internal set; }

	public float Xscale { get; internal set; }

	public float Yscale { get; internal set; }

	public float Zscale { get; internal set; }

	public RangeImageBaseData_V2()
	{
		ImageData = IntPtr.Zero;
		Pixelformat = VMPixelFormat.VM_PIXEL_MONO_08;
		IntensityImageData = null;
		Xoffset = 0;
		Yoffset = 0;
		Zoffset = 0;
		Xscale = 0f;
		Yscale = 0f;
		Zscale = 0f;
	}

	public RangeImageBaseData_V2(IntPtr rangeImage, uint rangeImageDataLen, ImageBaseData_V2 intensityImageData, int width, int height, VMPixelFormat pixelformat, int xoffset, int yoffset, int zoffset, float xscale, float yscale, float zscale)
	{
		ImageData = rangeImage;
		DataLen = rangeImageDataLen;
		IntensityImageData = intensityImageData;
		Width = width;
		Height = height;
		Pixelformat = pixelformat;
		Xoffset = xoffset;
		Yoffset = yoffset;
		Zoffset = zoffset;
		Xscale = xscale;
		Yscale = yscale;
		Zscale = zscale;
	}
}
