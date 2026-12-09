using System;
using System.Runtime.InteropServices;

using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.MarkInspUI;

/// <summary>
/// 原厂 <c>HikExternalCall.PatCreate.CREATE_PAT_INPUT_INFO</c> 的最小占位。
/// 字段名/类型按原厂保留，但本仓不加载原厂 PatCreate 原生库；调用在
/// <see cref="PatCreateManager.CreateDipolePatE"/> 处显式拒绝，不伪造建模结果。
/// 证据：decompiled/Managed/MVDSDK.VM.ExternalCall.Project/HikExternalCall.PatCreate/CREATE_PAT_INPUT_INFO.cs:1-30。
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

public struct FILTER_EDGEPOINT_INFO
{
	public float fPointX;
	public float fPointY;
	public int nScore;
	public int nWeight;
}

public struct FILTER_EDGEPOINT_LIST
{
	public int nPointNum;
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
	public FILTER_EDGEPOINT_INFO[] stEdgePointList;
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;
}

/// <summary>
/// 原厂 <c>HikExternalCall.PatCreate.CREATE_PAT_OUTPUT_INFO</c> 的最小占位。
/// 证据：同目录 CREATE_PAT_OUTPUT_INFO.cs:1-20、FILTER_EDGEPOINT_LIST.cs:1-15。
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

/// <summary>
/// 原厂 <c>HikExternalCall.PatCreate.PatCreateManager</c> 的训练入口占位。
///
/// 本仓未迁移原厂 PatCreate 原生建模库（HikExternalCall.PatCreate）。训练页仍按原厂流程调用，
/// 这里一律显式抛 <see cref="NotSupportedException"/>，不返回空模型冒充成功。
/// 需要原生建模时，接入点就是本类；MarkInsp 运行期算法不依赖它。
/// </summary>
public sealed class PatCreateManager
{
	private static readonly PatCreateManager instance = new PatCreateManager();

	public static PatCreateManager GetInstance() => instance;

	public int CreateDipolePatE(ref CREATE_PAT_INPUT_INFO inputInfo, IntPtr reserved)
	{
		throw new NotSupportedException(
			"字符缺陷检测的原厂 PatCreate 原生建模库未迁移：训练页不能生成定位模型。" +
			"运行期算法不依赖该原生库；如需训练，请接入 PatCreateManager.CreateDipolePatE 或使用本方 MarkInspTrainer 生成的模型。");
	}

	public void FreePatE(IntPtr modelData)
	{
	}

	public int GetPatAlgorithmVersionE() => 0;
}
