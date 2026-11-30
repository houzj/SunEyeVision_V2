namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class ImageBaseData_Base : IBaseData
{
	public uint DataLen { get; set; }

	public int Width { get; set; }

	public int Height { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_BASE_TYPE_IMAGE_DATA;

	public ImageBaseData_Base()
	{
		DataLen = 0u;
		Width = 0;
		Height = 0;
	}
}
