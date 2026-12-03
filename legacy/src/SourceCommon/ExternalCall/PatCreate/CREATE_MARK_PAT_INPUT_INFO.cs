using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.ExternalCall.PatCreate;

public struct CREATE_MARK_PAT_INPUT_INFO
{
	public uint nImageWidth;

	public uint nImageHeight;

	public uint nParamRotateAngle;

	public float nParamRotateStep;

	public uint nParamProjectOffset;

	public uint nParamMarkType;

	public FILTER_SIZE_I roi_size;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public FILTER_BOX_F[] box;

	public FILTER_EDGEPOINT_LIST stEdgePointList;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;
}
