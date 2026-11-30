using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// CH: 字符串数据 | EN: String data
/// </summary>
[Serializable]
public struct StringValueInfo
{
	/// <param name="strValue">CH: 字符串数据类型 | EN: String data structure</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
	public string strValue;

	/// <param name="nReserved">CH: 保留字段 | EN: Reserved</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;
}
