using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.ExternalCall.PatCreate;

public struct CREATE_PAT_INPUT_INFO
{
	public IntPtr pImageData;

	public IntPtr pMaskData;

	public uint nWidth;

	public uint nHeight;

	public float fFixPointX;

	public float fFixPointY;

	public uint nParamGranularityMode;

	public float fParamCoarseGranularity;

	public uint nParamFineGranularity;

	public uint nParamGranularity;

	public uint nParamHighThreshold;

	public uint nParamLowThreshold;

	public uint nParamAngleStep;

	public uint nParamNumLevel;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;
}
