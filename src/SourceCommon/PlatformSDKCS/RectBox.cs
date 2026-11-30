namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class RectBox : IBaseData
{
	public PointF CenterPoint { get; set; }

	public float BoxWidth { get; set; }

	public float BoxHeight { get; set; }

	public float Angle { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_RECT_BOX;

	public RectBox()
	{
		CenterPoint = new PointF();
		BoxWidth = 0f;
		BoxHeight = 0f;
		Angle = 0f;
	}

	public RectBox(PointF centerPoint, float boxWidth, float boxHeight, float angle)
	{
		CenterPoint = centerPoint;
		BoxWidth = boxWidth;
		BoxHeight = boxHeight;
		Angle = angle;
	}
}
