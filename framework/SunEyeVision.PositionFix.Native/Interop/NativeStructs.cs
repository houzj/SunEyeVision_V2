using System;
using System.Runtime.InteropServices;

// ============================================================================
// 原厂 native 交互结构：字段顺序/语义逐字照原厂结构定义，不按赋值顺序推断。
//
// 权威来源（结构定义，非赋值点）：
//   .tmp/red-retry/MVD_Algorithm.Net/MVD_Algorithm.Net.decompiled.cs:2042-2160
//   原厂 DLL 反编译得到的结构声明，Marshal.StructureToPtr 依声明顺序排布内存。
// 基础类型来源：
//   docs/.../MVDPositionFix.Net.decompiled.cs:62-91（MVD_FIDUCIAL_POINT_F，
//   位置修正专用版只有 4 字段，无 nReserved）
//   framework/SunEyeVision.VisionSdk/MVDCore.Net/VisionDesigner/MVD_*.cs（形状结构）
//
// 注意（跨队差异，停手补证项）：P1 Dependencies/FixInteropTypes.cs 的
// MVDALIGN_*_INPUT 字段顺序按「调用点赋值顺序」推断为
//   basis_init, basis_run, run_img_size, fixture_mode, shape_init
// 而原厂结构声明是
//   basis_init, basis_run, shape_init, run_img_size, fixture_mode
// Sequential 布局下两者内存偏移不同。本工程采用原厂结构声明顺序，
// 不修改 P1 文件；差异记入 README 交由主控协调。
// ============================================================================

namespace VisionDesigner.PositionFix.Native.Interop;

/// <summary>MVD_POINT_F：X/Y 点（原厂 MVDCore.Net/VisionDesigner/MVD_POINT_F.cs）。</summary>
[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MvdPointF
{
	public float fX;
	public float fY;
}

/// <summary>MVD_SIZE_I：图像宽高（原厂 MVD_SIZE_I.cs）。</summary>
[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MvdSizeI
{
	public int nWidth;
	public int nHeight;
}

/// <summary>
/// MVD_FIDUCIAL_POINT_F：基准/运行位姿（位置+角度+scaleX/Y）。
/// 位置修正专用版，见 MVDPositionFix.Net.decompiled.cs:66-91（4 字段）。
/// </summary>
[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MvdFiducialPointF
{
	public MvdPointF stPosition;
	public float fAngle;
	public float fScaleX;
	public float fScaleY;
}

/// <summary>MVD_BOX_F（原厂 MVD_BOX_F.cs）：cx, cy, width, height, angle。</summary>
[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MvdBoxF
{
	public float fCenterX;
	public float fCenterY;
	public float fWidth;
	public float fHeight;
	public float fAngle;
}

/// <summary>MVD_ARC_F（原厂 MVD_ARC_F.cs）：center + radius + start/extend。</summary>
[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MvdArcF
{
	public MvdPointF stCenter;
	public float radius;
	public float start_angle;
	public float angle_extend;
}

/// <summary>MVD_ANNULUS_F（原厂 MVD_ANNULUS_F.cs）。</summary>
[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MvdAnnulusF
{
	public MvdPointF stCenter;
	public float fInnerRadius;
	public float fOuterRadius;
	public float fStartAngle;
	public float fAngleExtend;
}

/// <summary>MVD_POLYGON_F（原厂 MVD_POLYGON_F.cs）：点数 + 点数组指针。</summary>
[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MvdPolygonF
{
	public int nVertexNum;
	public IntPtr ptrVertexPoints;
}

// ---------- 5 种 FIX 的 INPUT / OUTPUT（字段顺序照原厂结构声明） ----------

/// <summary>MVDALIGN_BOX_FIX_INPUT（原厂 decompiled.cs:2142-2153）。</summary>
[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MvdAlignBoxFixInput
{
	public MvdFiducialPointF basis_init;
	public MvdFiducialPointF basis_run;
	public MvdBoxF box_init;
	public MvdSizeI run_img_size;
	public int fixture_mode;
}

[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MvdAlignBoxFixOutput
{
	public MvdBoxF out_box;
	public int status;
}

/// <summary>MVDALIGN_ARC_FIX_INPUT（原厂 decompiled.cs:2102-2113）。</summary>
[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MvdAlignArcFixInput
{
	public MvdFiducialPointF basis_init;
	public MvdFiducialPointF basis_run;
	public MvdArcF arc_init;
	public MvdSizeI run_img_size;
	public int fixture_mode;
}

[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MvdAlignArcFixOutput
{
	public MvdArcF out_arc;
	public int status;
}

/// <summary>MVDALIGN_ANNULUS_FIX_INPUT（原厂 decompiled.cs:2042-2053）。</summary>
[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MvdAlignAnnulusFixInput
{
	public MvdFiducialPointF basis_init;
	public MvdFiducialPointF basis_run;
	public MvdAnnulusF annulus_init;
	public MvdSizeI run_img_size;
	public int fixture_mode;
}

[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MvdAlignAnnulusFixOutput
{
	public MvdAnnulusF out_annulus;
	public int status;
}

/// <summary>MVDALIGN_POLYGON_FIX_INPUT（原厂 decompiled.cs:2062-2073）。</summary>
[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MvdAlignPolygonFixInput
{
	public MvdFiducialPointF basis_init;
	public MvdFiducialPointF basis_run;
	public MvdPolygonF polygon_init;
	public MvdSizeI run_img_size;
	public int fixture_mode;
}

[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MvdAlignPolygonFixOutput
{
	public MvdPolygonF out_polygon;
	public int status;
}

/// <summary>MVDALIGN_POINT_FIX_INPUT（原厂 decompiled.cs:2082-2093）。</summary>
[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MvdAlignPointFixInput
{
	public MvdFiducialPointF basis_init;
	public MvdFiducialPointF basis_run;
	public MvdPointF point_init;
	public MvdSizeI run_img_size;
	public int fixture_mode;
}

[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MvdAlignPointFixOutput
{
	public MvdPointF out_point;
	public int status;
}
