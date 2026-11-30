namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 位置修正接口
/// </summary>
public interface IVmFixture
{
	/// <summary>
	/// 基准点信息
	/// </summary>
	IVmFixturePointInfo FixtureInfo { get; }

	/// <summary>
	/// 运行点信息
	/// </summary>
	IVmFixturePointInfo UnFixtureInfo { get; }
}
