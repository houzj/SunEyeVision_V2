using System;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 点云数据获取参数
/// </summary>
public class GetIOPointCloudDataParam
{
	/// <summary>
	/// 3D 点云
	/// </summary>
	public string PcdInputImageData { get; set; }

	/// <summary>
	/// 法向量+曲率
	/// </summary>
	public string NormalsInputImageData { get; set; }

	/// <summary>
	/// rgb 数据
	/// </summary>
	public string ColorsInputImageData { get; set; }

	/// <summary>
	/// 扩展信息
	/// </summary>
	public string ExtInfo { get; set; }

	/// <summary>
	/// 点云扩展信息
	/// </summary>
	public PcdExtinfoF32 PcdExtInfo { get; set; }

	/// <summary>
	/// 点云指针
	/// </summary>
	public IntPtr PointMemoryPtr { get; set; }

	/// <summary>
	///
	/// </summary>
	public IntPtr NormalMemoryPtr { get; set; }
}
