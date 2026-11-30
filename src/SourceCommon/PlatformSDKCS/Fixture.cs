namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class Fixture : IBaseData
{
	public PointF stInitPoint { get; set; }

	public float fInitAngle { get; set; }

	public float fInitScaleX { get; set; }

	public float fInitScaleY { get; set; }

	public PointF stRunPoint { get; set; }

	public float fRunAngle { get; set; }

	public float fRunScaleX { get; set; }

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
}
