using System;
using VisionDesigner.PositionFix.Native.Kernel;

namespace VisionDesigner.PositionFix.Native.Algorithms;

/// <summary>
/// 统一调度器：实现 IMvdPositionFixAlgorithm，按原厂 processType 命令号
/// 分派到五种命令实现之一，供 P1 的 CPositionFixTool 一次性注入
/// （替换其 MvdAlgorithm 占位实现）。
///
/// 分派表来源：原厂五个 wrapper 调用点写死的命令号 + 原厂
/// MVD_ALGORITHM_PROCESS_TYPES 枚举真值：
///   4 → BoxFixAlgorithm    （0x1800020b0）
///   5 → ArcFixAlgorithm    （0x180002870）
///   6 → AnnulusFixAlgorithm（0x180002470）
///   7 → PolygonFixAlgorithm（0x180003040）
///  10 → PointFixAlgorithm  （0x180002c70）
///
/// 不支持的命令号 → MVD_E_SUPPORT（照原厂 CPositionFixTool.Run 的 default 分支：
/// decompiled.cs:399-400 抛 MVD_E_SUPPORT "MVD_SHAPE_TYPE IS OUT OF RANGE"）。
/// </summary>
public sealed class PositionFixAlgorithmSet : IMvdPositionFixAlgorithm
{
	private readonly IPositionFixKernel _kernel;

	public BoxFixAlgorithm Box { get; }
	public ArcFixAlgorithm Arc { get; }
	public AnnulusFixAlgorithm Annulus { get; }
	public PolygonFixAlgorithm Polygon { get; }
	public PointFixAlgorithm Point { get; }

	public PositionFixAlgorithmSet(IPositionFixKernel kernel)
	{
		_kernel = kernel ?? throw new MvdPositionFixException(
			MvdModuleType.MvdModuleTool, PositionFixWrapperBase.AlgorithmFailureCode,
			"position-fix kernel is required.");

		Box = new BoxFixAlgorithm(kernel);
		Arc = new ArcFixAlgorithm(kernel);
		Annulus = new AnnulusFixAlgorithm(kernel);
		Polygon = new PolygonFixAlgorithm(kernel);
		Point = new PointFixAlgorithm(kernel);
	}

	public void MVD_Algorithm_Process_NET(uint processType, IntPtr pInput, IntPtr pOutput)
	{
		IMvdPositionFixAlgorithm algorithm = Select(processType);
		algorithm.MVD_Algorithm_Process_NET(processType, pInput, pOutput);
	}

	/// <summary>按原厂命令号选择 wrapper 实现。</summary>
	public IMvdPositionFixAlgorithm Select(uint processType)
	{
		switch ((MvdProcessType)processType)
		{
			case MvdProcessType.MvdAlgAlignPrcBoxFix: return Box;
			case MvdProcessType.MvdAlgAlignPrcArcFix: return Arc;
			case MvdProcessType.MvdAlgAlignPrcAnnulusFix: return Annulus;
			case MvdProcessType.MvdAlgAlignPrcPolygonFix: return Polygon;
			case MvdProcessType.MvdAlgAlignPrcPointFix: return Point;
			default:
				throw new MvdPositionFixException(
					MvdModuleType.MvdModuleTool, (int)MvdErrorCode.MvdESupport,
					"MVD_SHAPE_TYPE IS OUT OF RANGE. processType=" + processType);
		}
	}

	public double MVD_Algorithm_GetAlgorithmRunTime_NET()
	{
		return _kernel.GetAlgorithmRunTime();
	}

	public void Dispose()
	{
		Box.Dispose();
		Arc.Dispose();
		Annulus.Dispose();
		Polygon.Dispose();
		Point.Dispose();
	}
}
