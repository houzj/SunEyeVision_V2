namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class ImageBaseData_Base : IBaseData
{
	/// <param name="DataLen">图像数据长度</param>
	public uint DataLen { get; set; }

	/// <param name="Width">图像宽度</param>
	public int Width { get; set; }

	/// <param name="Height">图像高度</param>
	public int Height { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_BASE_TYPE_IMAGE_DATA;

	public ImageBaseData_Base()
	{
		DataLen = 0u;
		Width = 0;
		Height = 0;
	}

	public byte[] GetDataForMVDConvert()
	{
		return null;
	}

	public void SetDataForMVDConvert(byte[] inputCommon)
	{
	}

	public byte[][] GetDataForMVDConvertSC()
	{
		return null;
	}

	public void SetDataForMVDConvertSC(byte[][] inputCommon)
	{
	}
}
