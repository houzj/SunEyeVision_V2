using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.ExternalCall.PatCreate;

public struct CREATE_MARK_PAT_OUTPUT_INFO
{
	public IntPtr pModelData;

	public uint nDataSize;

	public FILTER_POINT_F center_point;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public FILTER_LINE_I[] out_put_line;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;
}
