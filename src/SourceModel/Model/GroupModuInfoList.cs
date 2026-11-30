using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// CH: Group模块信息列表结构 | EN: Group module information list structure
/// </summary>
[Serializable]
public struct GroupModuInfoList
{
	/// <param name="nNum">CH: 模块个数 | EN: Number of modules in list</param>
	public uint nNum;

	/// <param name="astModuleInfo">CH: 模块信息列表 | EN: Information details of a module</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2064)]
	public GroupModuInfo[] astModuleInfo;

	/// <param name="nReserved">CH: 保留字段 | EN: Reserved</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;
}
