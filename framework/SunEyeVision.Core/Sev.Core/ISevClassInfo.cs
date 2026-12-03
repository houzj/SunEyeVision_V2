namespace SunEyeVision.Core;

/// <summary>
/// 类别信息接口
/// </summary>
public interface ISevClassInfo
{
	/// <summary>
	/// 分类名称
	/// </summary>
	string ClassName { get; }

	/// <summary>
	/// 灰度值
	/// </summary>
	int GrayValue { get; }
}
