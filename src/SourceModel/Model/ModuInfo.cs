using System;
using System.Runtime.InteropServices;
using System.Text;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// CH: 单个模块信息结构 | EN: Module information structure
/// </summary>
[Serializable]
public struct ModuInfo
{
	/// <param name="nModuleID">CH: 模块ID | EN: Module ID</param>
	public uint nModuleID;

	/// <param name="nProcessID">CH: 流程ID | EN: Process ID</param>
	public uint nProcessID;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
	internal byte[] pDisplayName;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
	internal byte[] pModuleName;

	/// <param name="nReserved">CH: 保留字段 | EN: Reserved</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
	public uint[] nReserved;

	/// <param name="strDisplayName">CH: 界面显示名称 | EN: Displayed module name</param>
	public string strDisplayName
	{
		get
		{
			string result = null;
			if (pDisplayName != null)
			{
				result = Encoding.UTF8.GetString(pDisplayName).TrimEnd(default(char));
			}
			return result;
		}
	}

	/// <param name="strModuleName">CH: 模块名称 | EN: Module name</param>
	public string strModuleName
	{
		get
		{
			string result = null;
			if (pModuleName != null)
			{
				result = Encoding.UTF8.GetString(pModuleName).TrimEnd(default(char));
			}
			return result;
		}
	}
}
