namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 轮廓点集接口
/// </summary>
public interface IVmContourPoints
{
	/// <summary>
	/// 等级点集
	/// </summary>
	IVmLevelPoint[] LevelPoint { get; }

	/// <summary>
	/// 数量
	/// </summary>
	int Num { get; }
}
