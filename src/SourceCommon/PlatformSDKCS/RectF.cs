namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class RectF : IBaseData
{
	public PointF RectPoint { get; set; }

	public float RectWidth { get; set; }

	public float RectHeight { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_RECT_F;

	public RectF()
	{
		RectPoint = new PointF();
		RectWidth = 0f;
		RectHeight = 0f;
	}

	public RectF(PointF rectPoint, float rectWidth, float rectHeight)
	{
		RectPoint = rectPoint;
		RectWidth = rectWidth;
		RectHeight = rectHeight;
	}
}
