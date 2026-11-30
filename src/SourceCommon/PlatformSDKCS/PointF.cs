namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class PointF : IBaseData
{
	public float X { get; set; }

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
}
