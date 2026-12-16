using System;
using System.Runtime.InteropServices;
using VisionDesigner.PositionFix.Native.Interop;
using VisionDesigner.PositionFix.Native.Kernel;

namespace VisionDesigner.PositionFix.Native.Algorithms;

/// <summary>
/// ARC FIX（整圆）—— 原厂 0x180002870 FUN_180002870（149 行）。
/// 辨认证据：MVD_Algorithm_Process(..., 5, &local_1b8, &local_208)（:111）
///           且 local_154=0 / local_150=0x43b40000(=360.0f)（:109-110，整圆）
///           且成功后 CreateCircleInstance(cx, cy, radius)（:135）。
/// 与 .NET FixCircle 对应：arc_init.start_angle=0f / angle_extend=360f，
/// 命令 MVD_ALG_ALIGN_PRC_ARC_FIX（decompiled.cs:578-582）。
///
/// 函数体逐段迁移：
///  :56-63   INPUT/OUTPUT 清零；
///  :64-73   GetInterface(+0x48) 判空（空 → 异常 0x80100006，子码 7）；
///  :74-85   GetBasePoint(+0x18) → basis_init；
///  :86-97   GetRunPoint(+0x28) → basis_run；
///  :98      GetMode(+0x38) → local_144；GetRunImageSize(+8) → local_14c/148；
///  :104-107 plVar2 getter(+0x90/+0xa0) → arc_init.stCenter.x/y（+0xb0 → radius）；
///  :109-110 arc_init.start_angle=0（local_154），angle_extend=360（local_150=0x43b40000）；
///  :111     MVD_Algorithm_Process(..., 5, &INPUT, &OUTPUT)；非 0 → 子码 7；
///  :121-131 new CPositionFixResultImpl；
///  :132-140 CreateCircleInstance(out_arc.center, radius) → 写 status=local_1f4；失败 → 子码 3。
///
/// 停手补证：几何变换在 MVD_Algorithm.dll 内，无公式可照搬；不自行实现。
/// </summary>
public sealed class ArcFixAlgorithm : PositionFixWrapperBase
{
	public override uint CommandType => (uint)MvdProcessType.MvdAlgAlignPrcArcFix; // 5
	public override string NativeAddress => "0x180002870";

	public ArcFixAlgorithm(IPositionFixKernel kernel) : base(kernel) { }

	public override void MVD_Algorithm_Process_NET(uint processType, IntPtr pInput, IntPtr pOutput)
	{
		InvokeKernel((uint)MvdProcessType.MvdAlgAlignPrcArcFix, pInput, pOutput);
	}

	/// <summary>
	/// 原厂 :109-110 整圆常量：start_angle=0f，angle_extend=360f（0x43b40000）。
	/// 与 .NET FixCircle（decompiled.cs:578-579）完全一致。
	/// </summary>
	public static MvdArcF BuildWholeCircleInputShape(MvdPointF center, float radius)
	{
		return new MvdArcF
		{
			stCenter = center,
			radius = radius,
			start_angle = 0f,
			angle_extend = 360f
		};
	}

	public static MvdAlignArcFixInput ReadInput(IntPtr pInput)
	{
		return Marshal.PtrToStructure<MvdAlignArcFixInput>(pInput);
	}

	public static (MvdArcF shape, int status) ReadOutput(IntPtr pOutput)
	{
		MvdAlignArcFixOutput output = Marshal.PtrToStructure<MvdAlignArcFixOutput>(pOutput);
		return (output.out_arc, output.status);
	}
}
