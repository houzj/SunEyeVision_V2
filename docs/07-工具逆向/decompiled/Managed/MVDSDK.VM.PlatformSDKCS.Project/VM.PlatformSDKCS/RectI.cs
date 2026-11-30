namespace VM.PlatformSDKCS;

public class RectI : IBaseData
{
	public PointI RectPoint { get; set; }

	public int RectWidth { get; set; }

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
}
