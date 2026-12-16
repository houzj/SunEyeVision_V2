using System;
using System.Runtime.InteropServices;
using VisionDesigner.PositionFix.Native.Interop;
using VisionDesigner.PositionFix.Native.Kernel;

namespace VisionDesigner.PositionFix.Native.Algorithms;

/// <summary>
/// POINT FIX —— 原厂 0x180002c70 FUN_180002c70（143 行）。
/// 辨认证据：循环内 MVD_Algorithm_Process(..., 10, &local_1c8, &local_208)（:108）
///           且成功后 PointSet.AddPoint(out.x, out.y, 0xffffffff)（:132）。
/// 对应 .NET FixPointSet（decompiled.cs:528-560）：
///   对每个点调用一次 MVD_Algorithm_Process_NET(MVD_ALG_ALIGN_PRC_POINT_FIX)。
///
/// 函数体逐段迁移（保留逐点循环语义，不压改）：
///  :54-58   INPUT(local_1c8 起)/OUTPUT(local_208) 清零；
///  :59      plVar3 = GetInterface(+0x48)；
///  :60-83   GetBasePoint(+0x18) → basis_init；GetRunPoint(+0x28) → basis_run；
///  :84-90   GetMode(+0x38) → local_160；GetRunImageSize(+8) → local_168/164；
///  :91-100  CreatePointSetInstance(&local_res8)（失败 → 子码 3）；Clear()；
///  :101     puVar11=1, bVar10=1（输出有效标志，初值 1）；
///  :104-136 循环（plVar3 != null 且点数 != 0）：
///              getter(+0x90) 取点数、getter(+0xa0) 读点 → point_init；
///              MVD_Algorithm_Process(..., 10, &INPUT, &OUTPUT)（非 0 → 子码 7）；
///              new CPositionFixResultImpl；
///              if (local_200 == 0) puVar11=0（status 有效标志按点累积）；
///              AddPoint(out.x, out.y, 0xffffffff)；
///  :138-140 SetShape + DestroyPointSetInstance + 写 status=(uint)bVar10。
///
/// 停手补证：单点的几何变换在 MVD_Algorithm.dll 内，无公式可照搬；不自行实现。
/// 逐点循环由调用方（P1 CPositionFixTool.FixPointSet）执行——wrapper 的循环
/// 语义在 ReadOutputPoint 中体现为「一次处理一个点」。
/// </summary>
public sealed class PointFixAlgorithm : PositionFixWrapperBase
{
	public override uint CommandType => (uint)MvdProcessType.MvdAlgAlignPrcPointFix; // 10
	public override string NativeAddress => "0x180002c70";

	public PointFixAlgorithm(IPositionFixKernel kernel) : base(kernel) { }

	public override void MVD_Algorithm_Process_NET(uint processType, IntPtr pInput, IntPtr pOutput)
	{
		InvokeKernel((uint)MvdProcessType.MvdAlgAlignPrcPointFix, pInput, pOutput);
	}

	/// <summary>原厂 :60-90 INPUT 装配的等价 C# 视图。</summary>
	public static MvdAlignPointFixInput ReadInput(IntPtr pInput)
	{
		return Marshal.PtrToStructure<MvdAlignPointFixInput>(pInput);
	}

	/// <summary>原厂 :132 AddPoint(out.fX, out.fY, 0xffffffff) 的等价 C# 视图。</summary>
	public static (MvdPointF point, int status) ReadOutput(IntPtr pOutput)
	{
		MvdAlignPointFixOutput output = Marshal.PtrToStructure<MvdAlignPointFixOutput>(pOutput);
		return (output.out_point, output.status);
	}
}
