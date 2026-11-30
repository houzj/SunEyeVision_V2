namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// ROI信息接口
/// </summary>
public interface IVmROIBox
{
	/// <summary>
	/// 坐标信息
	/// </summary>
	IVmPoint CenterPoint { get; }

	/// <summary>
	/// ROI宽度
	/// </summary>
	float Width { get; }

	/// <summary>
	/// ROI高度
	/// </summary>
	float Height { get; }

	/// <summary>
	/// ROI角度
	/// </summary>
	float Angle { get; }
}
