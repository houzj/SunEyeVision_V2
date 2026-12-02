namespace SunEyeVision.Core;

/// <summary>
/// 基准信息接口
/// </summary>
public interface ISevFixturePointInfo
{
	/// <summary>
	/// 点
	/// </summary>
	ISevPointData Point { get; }

	/// <summary>
	/// 角度
	/// </summary>
	float Angle { get; }

	/// <summary>
	/// 尺度X
	/// </summary>
	float ScaleX { get; }

	/// <summary>
	/// 尺度Y
	/// </summary>
	float ScaleY { get; }
}
