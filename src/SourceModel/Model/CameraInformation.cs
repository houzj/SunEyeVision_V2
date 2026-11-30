using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// CH: 单个相机信息结构 | EN: Camera information structure
/// </summary>
[Serializable]
public struct CameraInformation
{
	/// <param name="strCameraName">CH: 相机名称 | EN: Camera Name</param>
	public string strCameraName;

	/// <param name="strCameraSN">CH: 相机SN | EN: Camera SN</param>
	public string strCameraSN;

	/// <param name="nReserved">CH: 保留字段 | EN: Reserved</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;
}
