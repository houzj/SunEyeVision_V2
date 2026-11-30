using System;
using System.Runtime.InteropServices;
using System.Text;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// CH: 流程信息结构 | EN: Process information structure
/// </summary>
[Serializable]
public struct ProcessInfo
{
	/// <param name="nProcessID">CH: 流程ID | EN: Process ID</param>
	public uint nProcessID;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
	internal byte[] pProcessName;

	/// <param name="nReserved">CH: 保留字段 | EN: Reserved</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;

	/// <param name="strProcessName">CH: 流程名称 | EN: Process name</param>
	public string strProcessName
	{
		get
		{
			string result = null;
			if (pProcessName != null)
			{
				result = Encoding.UTF8.GetString(pProcessName).TrimEnd(default(char));
			}
			return result;
		}
	}
}
