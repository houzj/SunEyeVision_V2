namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class Circle : IBaseData
{
	public PointF CenterPoint { get; set; }

	public float Radius { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_CIRCLE;

	public Circle()
	{
		CenterPoint = new PointF();
		Radius = 0f;
	}

	public Circle(PointF centerPoint, float radius)
	{
		CenterPoint = centerPoint;
		Radius = radius;
	}
}
