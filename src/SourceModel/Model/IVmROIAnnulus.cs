namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 圆环信息接口
/// </summary>
public interface IVmROIAnnulus
{
	/// <summary>
	/// 中心坐标
	/// </summary>
	IVmPoint CenterPoint { get; }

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
