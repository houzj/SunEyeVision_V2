using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// CH: Group模块信息结构 | EN: Group module information structure
/// </summary>
[Serializable]
public struct GroupModuInfo
{
	/// <param name="nModuleID">CH: 模块ID | EN: Module ID</param>
	public uint nModuleID;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
	public string strDisplayName;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
	public string strModuleName;

	/// <param name="nReserved">CH: 保留字段 | EN: Reserved</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
	public uint[] nReserved;
}
