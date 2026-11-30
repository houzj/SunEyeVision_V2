namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 整型矩形框
/// </summary>
public class RectI : IBaseData
{
	/// <param name="RectPoint">中心点</param>
	public PointI RectPoint { get; set; }

	/// <param name="RectWidth">宽</param>
	public int RectWidth { get; set; }

	/// <param name="RectHeight">高</param>
	public int RectHeight { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_RECT_I;

	public RectI()
	{
		RectPoint = new PointI();
		RectWidth = 0;
		RectHeight = 0;
	}

	public RectI(PointI rectPoint, int rectWidth, int rectHeight)
	{
		RectPoint = rectPoint;
		RectWidth = rectWidth;
		RectHeight = rectHeight;
	}

	/// <summary>
	/// 该数据类型不支持该互换接口
	/// </summary>
	public byte[] GetDataForMVDConvert()
	{
		return null;
	}

	/// <summary>
	/// 该数据类型不支持该互换接口
	/// </summary>
	public void SetDataForMVDConvert(byte[] inputRectICommon)
	{
	}
}
