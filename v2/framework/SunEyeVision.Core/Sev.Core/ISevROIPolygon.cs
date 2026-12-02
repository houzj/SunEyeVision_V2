namespace SunEyeVision.Core;

/// <summary>
/// 多边形ROI信息接口
/// </summary>
public interface ISevROIPolygon
{
	/// <summary>
	/// 数量
	/// </summary>
	int Num { get; }

	/// <summary>
	/// 点集
	/// </summary>
	ISevPointData[] Points { get; }
}
