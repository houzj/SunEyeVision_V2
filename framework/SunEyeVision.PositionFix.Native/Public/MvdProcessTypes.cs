using System;

namespace VisionDesigner.PositionFix.Native;

/// <summary>
/// 原厂 MVD_ALGORITHM_PROCESS_TYPES（真实数值取自
/// .tmp/red-retry/MVD_Algorithm.Net/MVD_Algorithm.Net.decompiled.cs:959-970）。
/// 五个 wrapper 调用点传入的命令号（0x1800020b0:4 / 0x180002870:5 /
/// 0x180002470:6 / 0x180003040:7 / 0x180002c70:10）与此表逐一对应。
///
/// 注意：P1 Dependencies/FixInteropTypes.cs 的同名枚举数值为占位值（1..5），
/// 与本表（原厂真值 4/5/6/7/10）不同；属 P1 文件的「停手补证项」，
/// 本工程不修改 P1 文件，仅在此保留原厂真值并提示差异。
/// </summary>
[Serializable]
public enum MvdProcessType
{
	MvdAlgAlignPrcImageFix = 1,
	MvdAlgAlignPrcLine = 2,
	MvdAlgAlignPrcRectFix = 3,
	MvdAlgAlignPrcBoxFix = 4,
	MvdAlgAlignPrcArcFix = 5,
	MvdAlgAlignPrcAnnulusFix = 6,
	MvdAlgAlignPrcPolygonFix = 7,
	MvdAlgAlignPrcPointSet = 8,
	MvdAlgAlignPrcSinglePoint = 9,
	MvdAlgAlignPrcPointFix = 10
}

/// <summary>
/// 原厂 MVD_POSFIX_MODE / MVD_IMGFIX_MODE（6 档，见 MVDPositionFix.Net.decompiled.cs:35-61
/// 与结论.md:24-34）。数值逐字照原厂：NONE=1 … HVAS=6。
/// </summary>
[Serializable]
public enum MvdPosFixMode
{
	MvdPosfixModeNone = 1,
	MvdPosfixModeHori = 2,
	MvdPosfixModeVert = 3,
	MvdPosfixModeHv = 4,
	MvdPosfixModeHva = 5,
	MvdPosfixModeHvas = 6
}

/// <summary>原厂模块类型（MvdException 第一参数，取自 MVD_ERROR_CODE.cs 同族）。</summary>
[Serializable]
public enum MvdModuleType
{
	MvdModuleAlg = 1,
	MvdModuleTool = 2
}

/// <summary>原厂错误码：仅列本迁移用得到的常量，数值取自 MVD_ERROR_CODE.cs。</summary>
[Serializable]
public enum MvdErrorCode
{
	MvdOk = 0,
	MvdESupport = -2146435071,
	MvdEPrecondition = -2146435068,
	MvdEParameterIllegal = -2146435066
}
