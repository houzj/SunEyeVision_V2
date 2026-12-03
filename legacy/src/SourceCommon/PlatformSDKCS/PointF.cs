namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 浮点型点
/// </summary>
public class PointF : IBaseData
{
	/// <param name="X">X</param>
	public float X { get; set; }

	/// <param name="Y">Y</param>
	public float Y { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_POINT_F;

	public PointF()
	{
		X = 0f;
		Y = 0f;
	}

	public PointF(float x, float y)
	{
		X = x;
		Y = y;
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
	public void SetDataForMVDConvert(byte[] inputPointFCommon)
	{
	}
}
