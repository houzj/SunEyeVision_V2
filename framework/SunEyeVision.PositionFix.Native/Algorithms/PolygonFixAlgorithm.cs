using System;
using System.Runtime.InteropServices;
using VisionDesigner.PositionFix.Native.Interop;
using VisionDesigner.PositionFix.Native.Kernel;

namespace VisionDesigner.PositionFix.Native.Algorithms;

/// <summary>
/// POLYGON FIX —— 原厂 0x180003040 FUN_180003040（196 行，最长）。
/// 辨认证据：MVD_Algorithm_Process(..., 7, &local_1d8, local_228)（:133）
///           且成功后 CreatePolygonInstance + 逐点 AddVertex（:163-175）。
/// 对应 .NET FixPolygon（decompiled.cs:483-526）。
///
/// 函数体逐段迁移（保留点数组 malloc/拷贝语义，不压改设计）：
///  :54-59   INPUT(local_1d8 起)/OUTPUT 清零 + memset(0x74)；
///  :60-72   GetBasePoint(+0x18) → basis_init；
///  :73-84   GetRunPoint(+0x28) → basis_run；
///  :85      GetMode(+0x38) → local_168；GetRunImageSize(+8) → local_170/16c；
///  :86-90   plVar3 getter(+0x90) 取顶点数 local_180；
///  :91-118  按顶点数 malloc(uVar1&lt;&lt;3)；逐点 getter(+0xa0) 读 (x,y) 拷入数组；
///  :119-132 local_228[0]=n 作为 OUTPUT 的顶点数；再 malloc 输出点数组并 memset；
///  :133     MVD_Algorithm_Process(..., 7, &INPUT, OUTPUT)；非 0 先 free 两数组 → 子码 7；
///  :151-161 new CPositionFixResultImpl；
///  :162-175 CreatePolygonInstance → 逐点 AddVertex(out[i].x, out[i].y, 0xffffffff)
///           → Destroy → 写 status=local_218；malloc 失败 → 子码 4，造形状失败 → 子码 3。
///
/// 停手补证：顶点坐标的几何变换在 MVD_Algorithm.dll 内，无公式可照搬；不自行实现。
/// 输出点数/点数组的所有权与释放规则需真库取证（见 README 停手补证项）。
/// </summary>
public sealed class PolygonFixAlgorithm : PositionFixWrapperBase
{
	public override uint CommandType => (uint)MvdProcessType.MvdAlgAlignPrcPolygonFix; // 7
	public override string NativeAddress => "0x180003040";

	public PolygonFixAlgorithm(IPositionFixKernel kernel) : base(kernel) { }

	public override void MVD_Algorithm_Process_NET(uint processType, IntPtr pInput, IntPtr pOutput)
	{
		InvokeKernel((uint)MvdProcessType.MvdAlgAlignPrcPolygonFix, pInput, pOutput);
	}

	public static MvdAlignPolygonFixInput ReadInput(IntPtr pInput)
	{
		return Marshal.PtrToStructure<MvdAlignPolygonFixInput>(pInput);
	}

	public static (MvdPolygonF shape, int status) ReadOutput(IntPtr pOutput)
	{
		MvdAlignPolygonFixOutput output = Marshal.PtrToStructure<MvdAlignPolygonFixOutput>(pOutput);
		return (output.out_polygon, output.status);
	}

	/// <summary>
	/// 原厂 :168-174 的 AddVertex 循环：把 OUTPUT 点数组逐点读出。
	/// pPoints 为 MVD_POINT_F 连续数组（8 字节/点），count 取 OUTPUT.nVertexNum。
	/// </summary>
	public static MvdPointF[] ReadOutputVertices(IntPtr pPoints, int count)
	{
		if (pPoints == IntPtr.Zero || count <= 0)
		{
			return Array.Empty<MvdPointF>();
		}

		MvdPointF[] vertices = new MvdPointF[count];
		for (int i = 0; i < count; i++)
		{
			IntPtr item = new IntPtr(pPoints.ToInt64() + i * Marshal.SizeOf<MvdPointF>());
			vertices[i] = Marshal.PtrToStructure<MvdPointF>(item);
		}
		return vertices;
	}
}
