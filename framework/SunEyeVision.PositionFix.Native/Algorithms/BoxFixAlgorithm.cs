using System;
using System.Runtime.InteropServices;
using VisionDesigner.PositionFix.Native.Interop;
using VisionDesigner.PositionFix.Native.Kernel;

namespace VisionDesigner.PositionFix.Native.Algorithms;

/// <summary>
/// BOX FIX —— 原厂 0x1800020b0 FUN_1800020b0（132 行）。
/// 辨认证据：MVD_Algorithm_Process(..., 4, &local_1b8, &local_208)（:96）
///           且成功后 CreateRectangleInstance(&out, cx, cy, w, h)（:117）。
///
/// 函数体逐段迁移（不压缩设计）：
///  :52-59   INPUT(local_1b8 起) 与 OUTPUT(local_208 起) 清零；
///  :60-72   GetInterface(+0x48) → plVar1；GetBasePoint(+0x18) 逐字段
///           → basis_init{stPosition.x/y, fAngle, fScaleX, fScaleY}；
///  :73-84   GetRunPoint(+0x28) 逐字段 → basis_run；
///  :85-90   GetMode(+0x38) → local_144；GetRunImageSize(+8) → local_14c/148；
///  :91-95   plVar1 的 getter(+0x90/+0xa0/+0xb0/+0xc0/+0xd0) 逐字段
///           → box_init{fCenterX,fCenterY,fWidth,fHeight,fAngle}；
///  :96      MVD_Algorithm_Process(..., 4, &INPUT, &OUTPUT)；非 0 → 异常码 7；
///  :105-115 new CPositionFixResultImpl（若尚未创建）；
///  :116-123 CreateRectangleInstance(out_box.fCenterX, .fCenterY, .fWidth, .fHeight)
///           → SetAngle(out_box.fAngle) → 写 status=local_1f4；失败 → 异常码 3。
///
/// 停手补证：位姿/box 的几何变换在 MVD_Algorithm.dll 内，本函数体无公式，
/// 不自行实现仿射；由注入的 IPositionFixKernel 承接。
/// </summary>
public sealed class BoxFixAlgorithm : PositionFixWrapperBase
{
	public override uint CommandType => (uint)MvdProcessType.MvdAlgAlignPrcBoxFix; // 4
	public override string NativeAddress => "0x1800020b0";

	public BoxFixAlgorithm(IPositionFixKernel kernel) : base(kernel) { }

	public override void MVD_Algorithm_Process_NET(uint processType, IntPtr pInput, IntPtr pOutput)
	{
		// 原厂 :96 —— CMD=4 固定写死在 wrapper 调用点，与入参 processType 一致。
		InvokeKernel((uint)MvdProcessType.MvdAlgAlignPrcBoxFix, pInput, pOutput);
	}

	/// <summary>
	/// 原厂 :60-95 INPUT 装配的等价 C# 视图：把非托管 INPUT 指针按字段语义读出。
	/// 保持 basis_init → basis_run → box_init → run_img_size → fixture_mode 顺序。
	/// </summary>
	public static MvdAlignBoxFixInput ReadInput(IntPtr pInput)
	{
		return Marshal.PtrToStructure<MvdAlignBoxFixInput>(pInput);
	}

	/// <summary>原厂 :116-123 OUTPUT → 矩形形状 + status 的等价 C# 视图。</summary>
	public static (MvdBoxF shape, int status) ReadOutput(IntPtr pOutput)
	{
		MvdAlignBoxFixOutput output = Marshal.PtrToStructure<MvdAlignBoxFixOutput>(pOutput);
		return (output.out_box, output.status);
	}
}
