namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 齐次矩阵
/// 4
/// </summary>
public class RtmatF32
{
	/// <summary>
	///
	/// </summary>
	public float[] RtmatX { get; set; }

	/// <summary>
	///
	/// </summary>
	public RtmatF32()
	{
		RtmatX = new float[4];
	}
}
