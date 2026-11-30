namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 矩形数据接口
/// </summary>
public interface IVmRect
{
	/// <summary>
	/// 坐标信息
	/// </summary>
	IVmPoint CenterPoint { get; }

	/// <summary>
	/// 宽度
	/// </summary>
	float Width { get; }

	/// <summary>
	/// 高度
	/// </summary>
	float Height { get; }
}
