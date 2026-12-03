namespace SunEyeVision.Core;

/// <summary>
/// 姿态位置信息接口
/// </summary>
public interface ISevPosture
{
	/// <summary>
	/// 平面坐标
	/// </summary>
	ISevPointData Point { get; }

	/// <summary>
	/// R坐标
	/// </summary>
	float R { get; }
}
