using System;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class ImageBaseData_V2 : ImageBaseData_Base
{
	public VMPixelFormat Pixelformat { get; set; }

	public IntPtr ImageData { get; set; }

	public ImageBaseData_V2()
	{
		ImageData = IntPtr.Zero;
		Pixelformat = VMPixelFormat.VM_PIXEL_MONO_08;
	}

	public ImageBaseData_V2(IntPtr imageData, uint dataLen, int width, int height, VMPixelFormat pixelformat)
	{
		ImageData = imageData;
		DataLen = dataLen;
		Width = width;
		Height = height;
		Pixelformat = pixelformat;
	}
}
