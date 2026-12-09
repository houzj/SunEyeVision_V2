using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.ExternalCall.PatCreate;

/// <summary>
/// 特征建模入参（原厂 <c>HikExternalCall.PatCreate.CREATE_PAT_INPUT_INFO</c>，VM.ExternalCall.dll）。
/// 证据：decompiled/Managed/MVDSDK.VM.ExternalCall.Project/HikExternalCall.PatCreate/CREATE_PAT_INPUT_INFO.cs:1-30。
/// 字段顺序/类型按原生结构原样保留（PatCreate.dll 按 C 结构体读）。
/// </summary>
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

/// <summary>
/// 边缘点（原厂 <c>HikExternalCall.PatCreate.FILTER_EDGEPOINT_INFO</c>，VM.ExternalCall.dll）。
/// 证据：同目录 FILTER_EDGEPOINT_INFO.cs:1-12。注意 nWeight/nScore 是 <b>short</b>（各 2 字节），
/// 不是 int —— 按 int 读会让后续点整体错位。
/// </summary>
public struct FILTER_EDGEPOINT_INFO
{
	public float fPointX;

	public float fPointY;

	public short nWeight;

	public short nScore;
}

/// <summary>
/// 边缘点列表（原厂 <c>HikExternalCall.PatCreate.FILTER_EDGEPOINT_LIST</c>，VM.ExternalCall.dll）。
/// 证据：同目录 FILTER_EDGEPOINT_LIST.cs:1-15。原厂固定容量 100000 点，结构体约 1.2 MB，
/// 只在建模结果出参里按指针使用，不要按值频繁复制。
/// </summary>
public struct FILTER_EDGEPOINT_LIST
{
	public int nPointNum;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 100000)]
	public FILTER_EDGEPOINT_INFO[] stEdgePointList;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;
}

/// <summary>
/// 特征建模出参（原厂 <c>HikExternalCall.PatCreate.CREATE_PAT_OUTPUT_INFO</c>，VM.ExternalCall.dll）。
/// 证据：同目录 CREATE_PAT_OUTPUT_INFO.cs:1-20。
/// </summary>
public struct CREATE_PAT_OUTPUT_INFO
{
	public IntPtr pModelData;

	public uint nDataSize;

	public uint nModelSize;

	public FILTER_EDGEPOINT_LIST stEdgePointList;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;
}
