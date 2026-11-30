namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 缺陷综合信息
/// </summary>
public class Fixture : IBaseData
{
	/// <param name="MinWidth">最小宽度</param>
	public PointF stInitPoint { get; set; }

	/// <param name="MaxWidth">最大宽度</param>
	public float fInitAngle { get; set; }

	/// <param name="AverageWidth">平均宽度</param>
	public float fInitScaleX { get; set; }

	/// <param name="ApproximateArea">近似面积</param>
	public float fInitScaleY { get; set; }

	/// <param name="ApproximateArea">近似面积</param>
	public PointF stRunPoint { get; set; }

	/// <param name="MaxWidth">最大宽度</param>
	public float fRunAngle { get; set; }

	/// <param name="AverageWidth">平均宽度</param>
	public float fRunScaleX { get; set; }

	/// <param name="ApproximateArea">近似面积</param>
	public float fRunScaleY { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_FIXTURE;

	public Fixture()
	{
		stInitPoint = new PointF();
		fInitAngle = 0f;
		fInitScaleX = 0f;
		fInitScaleY = 0f;
		stRunPoint = new PointF();
		fRunAngle = 0f;
		fRunScaleX = 0f;
		fRunScaleY = 0f;
	}

	public Fixture(PointF InitPoint, float InitAngle, float InitScaleX, float InitScaleY, PointF RunPoint, float RunAngle, float RunScaleX, float RunScaleY)
	{
		stInitPoint = InitPoint;
		fInitAngle = InitAngle;
		fInitScaleX = InitScaleX;
		fInitScaleY = InitScaleY;
		stRunPoint = RunPoint;
		fRunAngle = RunAngle;
		fRunScaleX = RunScaleX;
		fRunScaleY = RunScaleY;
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
	public void SetDataForMVDConvert(byte[] inputFixtureCommon)
	{
	}
}
