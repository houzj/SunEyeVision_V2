namespace SunEyeVision.Core;

/// <summary>
/// 圆环信息接口
/// </summary>
public interface ISevROIAnnulus
{
	/// <summary>
	/// 中心坐标
	/// </summary>
	ISevPointData CenterPoint { get; }

	/// <summary>
	/// 内圆半径
	/// </summary>
	float InnerRadius { get; }

	/// <summary>
	/// 外圆半径
	/// </summary>
	float OuterRadius { get; }

	/// <summary>
	/// 起始角度
	/// </summary>
	float StartAngle { get; }

	/// <summary>
	/// 角度范围
	/// </summary>
	float AngleExtend { get; }
}
