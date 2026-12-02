namespace SunEyeVision.Core;

/// <summary>
/// 线信息接口
/// </summary>
public interface ISevLineData
{
	/// <summary>
	/// 线起点
	/// </summary>
	ISevPointData StartPoint { get; }

	/// <summary>
	/// 线终点
	/// </summary>
	ISevPointData EndPoint { get; }
}
