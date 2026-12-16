using System;
using System.Runtime.InteropServices;
using VisionDesigner.PositionFix.Native.Interop;
using VisionDesigner.PositionFix.Native.Kernel;

namespace VisionDesigner.PositionFix.Native.Algorithms;

/// <summary>
/// ANNULUS FIX（环形扇区）—— 原厂 0x180002470 FUN_180002470（143 行）。
/// 辨认证据：MVD_Algorithm_Process(..., 6, &local_1b8, &local_208)（:104）
///           且成功后 CreateAnnularSectorInstance(center.x/y, inner, outer, start, extend)（:127-129）。
/// 对应 .NET FixAnnularSector（decompiled.cs:455-481）。
///
/// 函数体逐段迁移：
///  :56-64   INPUT(local_1b8)/OUTPUT(local_208) 清零 + memset(0x78)；
///  :65-77   GetBasePoint(+0x18) → basis_init{5 字段}；
///  :78-89   GetRunPoint(+0x28) → basis_run{5 字段}；
///  :90      GetMode(+0x38) → local_144；
///  :91-95   GetRunImageSize(+8) → local_148/144；
///  :96-103  GetInterface(+0x48) 的 getter(+0x90..+0xd0) → annulus_init{stCenter,
///           fInnerRadius, fOuterRadius, fStartAngle, fAngleExtend}；
///  :104     MVD_Algorithm_Process(..., 6, &INPUT, &OUTPUT)；非 0 → 子码 7；
///  :113-123 new CPositionFixResultImpl；
///  :124-134 CreateAnnularSectorInstance → Destroy → 写 status=local_1f0；失败 → 子码 3。
///
/// 停手补证：几何变换在 MVD_Algorithm.dll 内，无公式可照搬；不自行实现。
/// </summary>
public sealed class AnnulusFixAlgorithm : PositionFixWrapperBase
{
	public override uint CommandType => (uint)MvdProcessType.MvdAlgAlignPrcAnnulusFix; // 6
	public override string NativeAddress => "0x180002470";

	public AnnulusFixAlgorithm(IPositionFixKernel kernel) : base(kernel) { }

	public override void MVD_Algorithm_Process_NET(uint processType, IntPtr pInput, IntPtr pOutput)
	{
		InvokeKernel((uint)MvdProcessType.MvdAlgAlignPrcAnnulusFix, pInput, pOutput);
	}

	public static MvdAlignAnnulusFixInput ReadInput(IntPtr pInput)
	{
		return Marshal.PtrToStructure<MvdAlignAnnulusFixInput>(pInput);
	}

	public static (MvdAnnulusF shape, int status) ReadOutput(IntPtr pOutput)
	{
		MvdAlignAnnulusFixOutput output = Marshal.PtrToStructure<MvdAlignAnnulusFixOutput>(pOutput);
		return (output.out_annulus, output.status);
	}
}
