namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 3D坐标点(F32)
/// </summary>
public class PointF32
{
	/// <summary>
	/// 空间x坐标
	/// </summary>
	public float X { get; set; }

	/// <summary>
	/// 空间y坐标
	/// </summary>
	public float Y { get; set; }

	/// <summary>
	/// 空间z坐标
	/// </summary>
	public float Z { get; set; }

	/// <summary>
	///
	/// </summary>
	public PointF32()
	{
		X = 0f;
		Y = 0f;
		Z = 0f;
	}
}
