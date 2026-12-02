namespace SunEyeVision.Core;

/// <summary>
/// 圆信息接口
/// </summary>
public interface ISevCircle
{
	/// <summary>
	/// 圆心坐标信息
	/// </summary>
	ISevPointData CenterPoint { get; }

	/// <summary>
	/// 半径
	/// </summary>
	float Radius { get; }
}
