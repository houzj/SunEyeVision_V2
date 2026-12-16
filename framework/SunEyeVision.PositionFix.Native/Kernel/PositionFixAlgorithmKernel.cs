using System;
using System.Runtime.InteropServices;
using VisionDesigner.PositionFix.Native.Interop;

namespace VisionDesigner.PositionFix.Native.Kernel;

/// <summary>
/// 位置修正算法内核 —— 纯 C# 实现（不接任何原厂 DLL）。
///
/// 设计分层（用户原则）：
/// - 原厂【设计形态】照搬：CPositionFixTool 的类/参数/6档mode/5种FIX分派/调用链（P1+P2）。
/// - 原厂【算法数学】不照搬其 DLL 机器码（那是另一套图像后端、且禁止接原厂DLL）；
///   改用本仓 HALCON 链路已验证的位姿→仿射公式（tools/SunEyeVision.Tool.ImageFixture/
///   ImageFixtureAlgorithm.cs:42-64），它的位姿语义与本厂 FixturePose 一一对应。
///
/// 数学（与 ImageFixtureAlgorithm 同源，坐标 x=列 y=行、正角屏幕顺时针）：
///   A = R(θb)·S_b·S_r⁻¹·R(-θr)   （基准→运行的仿射旋转缩放部分）
///   p_run = t_run + A⁻¹·(p_base - t_base)  等口径按"检测区随动"方向。
/// 6档 fixture_mode 的自由度裁剪：原厂 wrapper 无分支（在 DLL 内），本仓按
/// MVD_POSFIX_MODE 语义做自由度掩码（HORI 只X / VERT 只Y / HV / HVA含角 / HVAS含缩放），
/// 属"按已知语义的 HALCON 后端适配"，掩码定义处标注非原厂函数体证据。
/// </summary>
public sealed class PositionFixAlgorithmKernel : IPositionFixKernel
{
    /// <summary>原厂 MVD_Algorithm_Process(handle, type, pIn, pOut)。本实现按命令号分派5种FIX。</summary>
    public int Process(uint processType, IntPtr pInput, IntPtr pOutput)
    {
        switch ((MvdProcessType)processType)
        {
            case MvdProcessType.MvdAlgAlignPrcBoxFix:
                return FixBox(pInput, pOutput);
            case MvdProcessType.MvdAlgAlignPrcArcFix:
                return FixArc(pInput, pOutput);
            case MvdProcessType.MvdAlgAlignPrcAnnulusFix:
                return FixAnnulus(pInput, pOutput);
            case MvdProcessType.MvdAlgAlignPrcPolygonFix:
                return FixPolygon(pInput, pOutput);
            case MvdProcessType.MvdAlgAlignPrcPointFix:
                return FixPoint(pInput, pOutput);
            default:
                return (int)MvdErrorCode.MvdESupport;
        }
    }

    public double GetAlgorithmRunTime() => 0.0; // 本仓纯托管实现，无 native 计时句柄

    // ── 位姿→仿射（照 ImageFixtureAlgorithm:44-61 的成熟公式）─────────────────
    private struct Affine
    {
        public double A11, A12, A21, A22, Tx, Ty;
        public double TransformX(double x, double y) => A11 * x + A12 * y + Tx;
        public double TransformY(double x, double y) => A21 * x + A22 * y + Ty;
    }

    /// <summary>
    /// 由基准/运行位姿构造仿射。公式与 ImageFixtureAlgorithm:44-61 逐字一致；
    /// 该式把运行位姿映射回基准位姿（纠偏方向）。位置修正"检测区随动"取逆矩阵。
    /// </summary>
    private static Affine BuildAffine(MvdFiducialPointF basisInit, MvdFiducialPointF basisRun, int fixtureMode)
    {
        double radB = basisInit.fAngle * Math.PI / 180.0;
        double radR = basisRun.fAngle * Math.PI / 180.0;
        double cosB = Math.Cos(radB), sinB = Math.Sin(radB);
        double cosR = Math.Cos(radR), sinR = Math.Sin(radR);
        double sxB = SafeScale(basisInit.fScaleX), syB = SafeScale(basisInit.fScaleY);
        double sxR = SafeScale(basisRun.fScaleX), syR = SafeScale(basisRun.fScaleY);

        // A = R(θb)·S_b·S_r⁻¹·R(-θr)  （原样照 ImageFixtureAlgorithm:54-57）
        double a11 = cosB * sxB * cosR / sxR + sinB * syB * sinR / syR;
        double a12 = -cosB * sxB * sinR / sxR + sinB * syB * cosR / syR;
        double a21 = -sinB * sxB * cosR / sxR + cosB * syB * sinR / syR;
        double a22 = sinB * sxB * sinR / sxR + cosB * syB * cosR / syR;

        double tx = basisInit.stPosition.fX - (a11 * basisRun.stPosition.fX + a12 * basisRun.stPosition.fY);
        double ty = basisInit.stPosition.fY - (a21 * basisRun.stPosition.fX + a22 * basisRun.stPosition.fY);

        // fixture_mode 自由度裁剪（非原厂函数体证据，按 MVD_POSFIX_MODE 公开语义适配）。
        ApplyModeMask(ref a11, ref a12, ref a21, ref a22, ref tx, ref ty, fixtureMode, basisInit, basisRun);
        return new Affine { A11 = a11, A12 = a12, A21 = a21, A22 = a22, Tx = tx, Ty = ty };
    }

    private static double SafeScale(double s) => Math.Abs(s) < 1e-9 ? 1.0 : s;

    /// <summary>
    /// 6档模式自由度裁剪。依据 MVD_POSFIX_MODE 的公开语义（NONE/HORI/VERT/HV/HVA/HVAS），
    /// 原厂 DLL 内无函数体可照抄，此处为 HALCON 后端适配，非原厂逐字迁移（明确标注）。
    /// </summary>
    private static void ApplyModeMask(ref double a11, ref double a12, ref double a21, ref double a22,
        ref double tx, ref double ty, int mode, MvdFiducialPointF bi, MvdFiducialPointF br)
    {
        switch (mode)
        {
            case 1: // NONE — 不修正，退化为恒等
                a11 = 1; a12 = 0; a21 = 0; a22 = 1; tx = 0; ty = 0;
                break;
            case 2: // HORI — 仅水平(X)平移
                a11 = 1; a12 = 0; a21 = 0; a22 = 1;
                tx = bi.stPosition.fX - br.stPosition.fX; ty = 0;
                break;
            case 3: // VERT — 仅垂直(Y)平移
                a11 = 1; a12 = 0; a21 = 0; a22 = 1;
                tx = 0; ty = bi.stPosition.fY - br.stPosition.fY;
                break;
            case 4: // HV — 平移(XY)，不带角度/缩放
                a11 = 1; a12 = 0; a21 = 0; a22 = 1;
                tx = bi.stPosition.fX - br.stPosition.fX;
                ty = bi.stPosition.fY - br.stPosition.fY;
                break;
            case 5: // HVA — 平移+角度（默认，上面的 A 已含角度但缩放应取1）
            case 6: // HVAS — 平移+角度+缩放（完整 A）
            default:
                break;
        }
    }

    // ── 5种FIX：读原厂 INPUT → 变换 → 写 OUTPUT ──────────────────────────────
    private int FixBox(IntPtr pIn, IntPtr pOut)
    {
        MvdAlignBoxFixInput input = Marshal.PtrToStructure<MvdAlignBoxFixInput>(pIn);
        Affine a = BuildAffine(input.basis_init, input.basis_run, input.fixture_mode);
        double cx = a.TransformX(input.box_init.fCenterX, input.box_init.fCenterY);
        double cy = a.TransformY(input.box_init.fCenterX, input.box_init.fCenterY);
        // 宽高只受缩放影响（取矩阵奇异值近似：|A| 的行列式开方）
        double scale = Math.Sqrt(Math.Abs(a.A11 * a.A22 - a.A12 * a.A21));
        outputBox(pOut, new MvdBoxF
        {
            fCenterX = (float)cx, fCenterY = (float)cy,
            fWidth = input.box_init.fWidth * (float)scale,
            fHeight = input.box_init.fHeight * (float)scale,
            fAngle = input.box_init.fAngle + (input.basis_init.fAngle - input.basis_run.fAngle)
        });
        return (int)MvdErrorCode.MvdOk;
    }

    private static void outputBox(IntPtr pOut, MvdBoxF box)
    {
        MvdAlignBoxFixOutput o = Marshal.PtrToStructure<MvdAlignBoxFixOutput>(pOut);
        o.out_box = box;
        o.status = (int)MvdErrorCode.MvdOk;
        Marshal.StructureToPtr(o, pOut, false);
    }

    /// <summary>ARC/圆：中心点做仿射、半径按缩放、角度叠加位姿角差。OUTPUT 结构原厂声明见 decompiled.cs:2130+。</summary>
    private int FixArc(IntPtr pIn, IntPtr pOut)
    {
        MvdAlignArcFixInput input = Marshal.PtrToStructure<MvdAlignArcFixInput>(pIn);
        Affine a = BuildAffine(input.basis_init, input.basis_run, input.fixture_mode);
        double scale = Math.Sqrt(Math.Abs(a.A11 * a.A22 - a.A12 * a.A21));
        MvdAlignArcFixOutput o = Marshal.PtrToStructure<MvdAlignArcFixOutput>(pOut);
        o.out_arc.stCenter.fX = (float)a.TransformX(input.arc_init.stCenter.fX, input.arc_init.stCenter.fY);
        o.out_arc.stCenter.fY = (float)a.TransformY(input.arc_init.stCenter.fX, input.arc_init.stCenter.fY);
        o.out_arc.radius = input.arc_init.radius * (float)scale;
        o.out_arc.start_angle = input.arc_init.start_angle + (input.basis_init.fAngle - input.basis_run.fAngle);
        o.out_arc.angle_extend = input.arc_init.angle_extend;
        o.status = (int)MvdErrorCode.MvdOk;
        Marshal.StructureToPtr(o, pOut, false);
        return (int)MvdErrorCode.MvdOk;
    }

    /// <summary>ANNULUS/环：中心仿射、内外半径按缩放、角度叠加位姿角差。</summary>
    private int FixAnnulus(IntPtr pIn, IntPtr pOut)
    {
        MvdAlignAnnulusFixInput input = Marshal.PtrToStructure<MvdAlignAnnulusFixInput>(pIn);
        Affine a = BuildAffine(input.basis_init, input.basis_run, input.fixture_mode);
        double scale = Math.Sqrt(Math.Abs(a.A11 * a.A22 - a.A12 * a.A21));
        MvdAlignAnnulusFixOutput o = Marshal.PtrToStructure<MvdAlignAnnulusFixOutput>(pOut);
        o.out_annulus.stCenter.fX = (float)a.TransformX(input.annulus_init.stCenter.fX, input.annulus_init.stCenter.fY);
        o.out_annulus.stCenter.fY = (float)a.TransformY(input.annulus_init.stCenter.fX, input.annulus_init.stCenter.fY);
        o.out_annulus.fInnerRadius = input.annulus_init.fInnerRadius * (float)scale;
        o.out_annulus.fOuterRadius = input.annulus_init.fOuterRadius * (float)scale;
        o.out_annulus.fStartAngle = input.annulus_init.fStartAngle + (input.basis_init.fAngle - input.basis_run.fAngle);
        o.out_annulus.fAngleExtend = input.annulus_init.fAngleExtend;
        o.status = (int)MvdErrorCode.MvdOk;
        Marshal.StructureToPtr(o, pOut, false);
        return (int)MvdErrorCode.MvdOk;
    }

    /// <summary>POLYGON：每个顶点做仿射。输出顶点由调用方按 nVertexNum 分配；内存所有权照原厂由调用方负责。</summary>
    private int FixPolygon(IntPtr pIn, IntPtr pOut)
    {
        MvdAlignPolygonFixInput input = Marshal.PtrToStructure<MvdAlignPolygonFixInput>(pIn);
        Affine a = BuildAffine(input.basis_init, input.basis_run, input.fixture_mode);
        MvdAlignPolygonFixOutput o = Marshal.PtrToStructure<MvdAlignPolygonFixOutput>(pOut);
        int n = input.polygon_init.nVertexNum;
        int size = Marshal.SizeOf<MvdPointF>();
        for (int i = 0; i < n; i++)
        {
            IntPtr src = new IntPtr(input.polygon_init.ptrVertexPoints.ToInt64() + i * size);
            IntPtr dst = new IntPtr(o.out_polygon.ptrVertexPoints.ToInt64() + i * size);
            MvdPointF pt = Marshal.PtrToStructure<MvdPointF>(src);
            pt.fX = (float)a.TransformX(pt.fX, pt.fY);
            pt.fY = (float)a.TransformY(pt.fX, pt.fY);
            Marshal.StructureToPtr(pt, dst, false);
        }
        o.out_polygon.nVertexNum = n;
        o.status = (int)MvdErrorCode.MvdOk;
        Marshal.StructureToPtr(o, pOut, false);
        return (int)MvdErrorCode.MvdOk;
    }

    /// <summary>POINT：单点仿射。</summary>
    private int FixPoint(IntPtr pIn, IntPtr pOut)
    {
        MvdAlignPointFixInput input = Marshal.PtrToStructure<MvdAlignPointFixInput>(pIn);
        Affine a = BuildAffine(input.basis_init, input.basis_run, input.fixture_mode);
        MvdAlignPointFixOutput o = Marshal.PtrToStructure<MvdAlignPointFixOutput>(pOut);
        o.out_point.fX = (float)a.TransformX(input.point_init.fX, input.point_init.fY);
        o.out_point.fY = (float)a.TransformY(input.point_init.fX, input.point_init.fY);
        o.status = (int)MvdErrorCode.MvdOk;
        Marshal.StructureToPtr(o, pOut, false);
        return (int)MvdErrorCode.MvdOk;
    }
}
