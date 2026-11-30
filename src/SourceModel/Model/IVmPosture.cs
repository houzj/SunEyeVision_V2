namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 姿态位置信息接口
/// </summary>
public interface IVmPosture
{
	/// <summary>
	/// 平面坐标
	/// </summary>
	IVmPoint Point { get; }

	/// <summary>
	/// R坐标
	/// </summary>
	float R { get; }
}
