namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class Line : IBaseData
{
	public PointF StartPoint { get; set; }

	public PointF EndPoint { get; set; }

	public float Angle { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_LINE;

	public Line()
	{
		StartPoint = new PointF();
		EndPoint = new PointF();
		Angle = 0f;
	}

	public Line(PointF startPoint, PointF endPoint, float angle)
	{
		StartPoint = startPoint;
		EndPoint = endPoint;
		Angle = angle;
	}
}
