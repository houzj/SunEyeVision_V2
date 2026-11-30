namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 线信息接口
/// </summary>
public interface IVmLine
{
	/// <summary>
	/// 线起点
	/// </summary>
	IVmPoint StartPoint { get; }

	/// <summary>
	/// 线终点
	/// </summary>
	IVmPoint EndPoint { get; }
}
