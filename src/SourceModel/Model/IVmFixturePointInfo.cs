namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 基准信息接口
/// </summary>
public interface IVmFixturePointInfo
{
	/// <summary>
	/// 点
	/// </summary>
	IVmPoint Point { get; }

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
