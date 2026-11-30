using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.ExternalCall.PatCreate;

public struct FILTER_EDGEPOINT_LIST
{
	public int nPointNum;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 100000)]
	public FILTER_EDGEPOINT_INFO[] stEdgePointList;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;
}
