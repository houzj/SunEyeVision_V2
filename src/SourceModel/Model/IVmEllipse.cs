namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 椭圆信息接口
/// </summary>
public interface IVmEllipse
{
	/// <summary>
	/// 椭圆心坐标信息
	/// </summary>
	IVmPoint CenterPoint { get; }

	/// <summary>
	/// 长半轴
	/// </summary>
	float MajorRadius { get; }

	/// <summary>
	/// 短半轴
	/// </summary>
	float MinorRadius { get; }

	/// <summary>
	/// 角度
	/// </summary>
	float Angle { get; }
}
