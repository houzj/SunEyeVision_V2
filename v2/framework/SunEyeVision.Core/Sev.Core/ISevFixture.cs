namespace SunEyeVision.Core;

/// <summary>
/// 位置修正接口
/// </summary>
public interface ISevFixture
{
	/// <summary>
	/// 基准点信息
	/// </summary>
	ISevFixturePointInfo FixtureInfo { get; }

	/// <summary>
	/// 运行点信息
	/// </summary>
	ISevFixturePointInfo UnFixtureInfo { get; }
}
