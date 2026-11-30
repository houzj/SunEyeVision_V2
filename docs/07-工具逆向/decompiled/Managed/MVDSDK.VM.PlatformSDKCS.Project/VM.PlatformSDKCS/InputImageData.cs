using System;

namespace VM.PlatformSDKCS;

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
}
