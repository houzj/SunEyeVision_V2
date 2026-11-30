namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class Annulus : IBaseData
{
	public PointF CenterPoint { get; set; }

	public float InnerRadius { get; set; }

	public float OuterRadius { get; set; }

	public float StartAngle { get; set; }

	public float AngleExtend { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_ANNULUS;

	public Annulus()
	{
		CenterPoint = new PointF();
		InnerRadius = 0f;
		OuterRadius = 0f;
		StartAngle = 0f;
		AngleExtend = 0f;
	}

	public Annulus(PointF centerPoint, float innerRadius, float outerRadius, float startAngle, float angleExtend)
	{
		CenterPoint = centerPoint;
		InnerRadius = innerRadius;
		OuterRadius = outerRadius;
		StartAngle = startAngle;
		AngleExtend = angleExtend;
	}
}
