using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// CH: 流程信息列表结构 | EN: Process information list structure
/// </summary>
[Serializable]
public struct ProcessInfoList
{
	/// <param name="nNum">CH: 流程个数 | EN: The number of processes in the list</param>
	public uint nNum;

	/// <param name="astProcessInfo">CH: 流程信息列表 | EN: Process information</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public ProcessInfo[] astProcessInfo;

	/// <param name="nReserved">CH: 保留字段 | EN: Reserved</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;
}
