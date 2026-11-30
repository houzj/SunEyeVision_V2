using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.ExternalCall.PatCreate;

public struct CREATE_PAT_OUTPUT_INFO
{
	public IntPtr pModelData;

	public uint nDataSize;

	public uint nModelSize;

	public FILTER_EDGEPOINT_LIST stEdgePointList;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;
}
