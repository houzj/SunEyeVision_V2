namespace SunEyeVision.Core;

/// <summary>
/// 轮廓点集接口
/// </summary>
public interface ISevContourPoints
{
	/// <summary>
	/// 等级点集
	/// </summary>
	ISevLevelPoint[] LevelPoint { get; }

	/// <summary>
	/// 数量
	/// </summary>
	int Num { get; }
}
