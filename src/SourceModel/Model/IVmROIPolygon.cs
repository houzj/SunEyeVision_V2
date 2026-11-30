namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 多边形ROI信息接口
/// </summary>
public interface IVmROIPolygon
{
	/// <summary>
	/// 数量
	/// </summary>
	int Num { get; }

	/// <summary>
	/// 点集
	/// </summary>
	IVmPoint[] Points { get; }
}
