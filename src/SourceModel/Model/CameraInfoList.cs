using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// CH: 相机列表信息结构 | EN: Camera information list structure
/// </summary>
[Serializable]
public struct CameraInfoList
{
	/// <param name="nNum">CH: 相机数量 | EN: Camera Number</param>
	public uint nNum;

	/// <param name="astCameraInfo">CH: 相机信息 | EN: Camera Info</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
	public CameraInformation[] astCameraInfo;

	/// <param name="nReserved">CH: 保留字段 | EN: Reserved</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;
}
