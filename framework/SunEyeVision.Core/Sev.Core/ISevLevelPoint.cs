namespace SunEyeVision.Core;

/// <summary>
/// 等级点
/// </summary>
public interface ISevLevelPoint
{
	/// <summary>
	/// 位置
	/// </summary>
	ISevPointData Point { get; }

	/// <summary>
	/// 等级
	/// </summary>
	SevLevelEnum SevLevelEnum { get; }
}
