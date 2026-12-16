using System;

namespace VisionDesigner.PositionFix.Native;

/// <summary>
/// 统一接口：对应原厂 MVD_Algorithm_Process_NET（MvdAlgorithm 类，
/// 见 .tmp/red-retry/MVD_Algorithm.Net/MVD_Algorithm.Net.decompiled.cs:554）。
///
/// 五种 FIX 命令（BOX/ARC/ANNULUS/POLYGON/POINT）各自实现本接口，
/// 使 P1 的 CPositionFixTool 能把 MvdAlgorithm 占位实现替换为任一命令实现
/// （或由 PositionFixAlgorithmSet 统一装配后整体注入）。
///
/// 方法名/签名逐字照原厂，不改名、不压改设计。
/// </summary>
public interface IMvdPositionFixAlgorithm : IDisposable
{
	/// <summary>
	/// 原厂 MVD_Algorithm_Process_NET(uint processType, IntPtr inputPtr, IntPtr outputPtr)。
	/// 原厂实现：调 MVD_Algorithm_Process(_AlgorithmHandle, processType, inputPtr, outputPtr)，
	/// 返回非 MVD_OK 时抛 MvdException(MVD_MODULE_ALGOR, (MVD_ERROR_CODE)ret)。
	/// </summary>
	void MVD_Algorithm_Process_NET(uint processType, IntPtr pInput, IntPtr pOutput);

	/// <summary>
	/// 原厂 MVD_Algorithm_GetAlgorithmRunTime_NET()。
	/// </summary>
	double MVD_Algorithm_GetAlgorithmRunTime_NET();
}
