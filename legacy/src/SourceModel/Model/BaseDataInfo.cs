using System;
using System.Runtime.InteropServices;
using System.Text;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// CH: 基本数据类型 | EN: Base data structure
/// </summary>
[Serializable]
public struct BaseDataInfo
{
	/// <param name="pData">CH: 实际数据 | EN: Actual data</param>
	public byte[] pData;

	/// <param name="nLen">CH: 实际数据长度 | EN: Actual data size</param>
	public uint nLen;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 260)]
	private byte[] btReserved;

	/// <param name="nReserved">CH: 保留字段 | EN: Reserved</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;

	/// <param name="strReserved">CH: 保留字段 | EN: Reserved</param>
	public string strReserved
	{
		get
		{
			string result = null;
			if (btReserved != null)
			{
				result = Encoding.UTF8.GetString(btReserved).TrimEnd(default(char));
			}
			return result;
		}
	}
}
