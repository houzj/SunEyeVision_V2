namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class ImageBaseData : ImageBaseData_Base
{
	public int Pixelformat { get; set; }

	public byte[] ImageData { get; set; }

	public ImageBaseData()
	{
		ImageData = null;
		Pixelformat = 17301505;
	}

	public ImageBaseData(byte[] imageData, uint dataLen, int width, int height, int pixelformat)
	{
		ImageData = imageData;
		DataLen = dataLen;
		Width = width;
		Height = height;
		Pixelformat = pixelformat;
	}
}
