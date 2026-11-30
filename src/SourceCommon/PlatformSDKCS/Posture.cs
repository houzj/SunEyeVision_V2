namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class Posture
{
	public PointF stPoint { get; set; }

	public float R { get; set; }

	public Posture()
	{
		stPoint = new PointF();
		R = 0f;
	}

	public Posture(PointF centerPoint, float r)
	{
		stPoint = centerPoint;
		R = r;
	}
}
