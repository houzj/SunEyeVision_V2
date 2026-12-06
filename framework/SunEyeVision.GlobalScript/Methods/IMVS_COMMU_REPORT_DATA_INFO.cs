using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.GlobalScript.Methods;

public struct IMVS_COMMU_REPORT_DATA_INFO
{
	public int nType;

	public IntPtr pData;

	public int nLen;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
