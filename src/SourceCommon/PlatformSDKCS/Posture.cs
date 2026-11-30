namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class Posture
{
	/// <param name="stPoint">PointF</param>
	public PointF stPoint { get; set; }

	/// <param name="stPoint">X</param>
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
