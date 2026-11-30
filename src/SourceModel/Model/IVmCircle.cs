namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 圆信息接口
/// </summary>
public interface IVmCircle
{
	/// <summary>
	/// 圆心坐标信息
	/// </summary>
	IVmPoint CenterPoint { get; }

	/// <summary>
	/// 半径
	/// </summary>
	float Radius { get; }
}
