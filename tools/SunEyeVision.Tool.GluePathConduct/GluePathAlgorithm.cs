using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.GluePathConduct;

/// <summary>
/// 路径提取算法（原厂 Location/IMVSGluePathConductModu）。
///
/// 原厂原生算法体不可反编译（工具卡库 algorithm-semantics.md: inventory-only，
/// 该口径只接受原厂反编译/资源/ABI 证据）。本实现严格沿用原厂公开接口的参数语义与
/// 数据结构，计算后端用 HALCON（四类豁免之 "Halcon 后端"）：
///   - 输入图像：MVS SDK → HImage（MvCameraControl.h:649 + Raw2Himage_CSharp/Form1.cs:416/468）；
///   - 轨迹模型：照搬原厂反编译 PathDrawAlgorithmDef.cs 的 EDGEINSP_TRAJ_LIST /
///     MVBEDGEINSP_TRAJ_GEO_ELEM（line + arc，≤10 条轨迹、每条 ≤2048 段）；
///   - 取点方式：ModPointMode=Best 等间隔取点 / First 沿卡尺找边缘点（IVmGluePathConduct.h:24-32）；
///   - 卡尺参数：AlgorithmTab.xml 的 ModEdgeStrength/ModCaliperHeight/ModCaliperWidth/
///     ModHalfKernelSize/ModMaxPointNum/ModPointOffsetLen/ModEdgePointPolarity；
///   - 边点状态：MVD_AlgoParamDefine.h:108-122。
/// 亚像素评分等未取到原厂数值内核的部分按 HALCON measure_pos 语义落地，
/// 如实标注为 HALCON 后端重建，不冒充"逐字原厂算法"。
/// 证据：IVmGluePathConduct.h:24-32/52-63/:117-239（10 条路径点/状态）；
/// BeadGuideCpp.h:85-120（采样点数/偏移/模式）、:183-206（边点/卡尺结果）。
/// </summary>
internal static class GluePathAlgorithm
{
	private const int MaxTrajectories = 10;
	private const int MaxSegments = 2048;

	// EDGEINSP_TRAJ_GEO_ELEM.elem_type（PathDrawAlgorithmDef.cs:7-13）
	private const int ElemLine = 1;
	private const int ElemArc = 2;

	// 轨迹结构的本地镜像（字段逐字照搬 PathDrawAlgorithmDef.cs:15-80）。
	[StructLayout(LayoutKind.Sequential)]
	private struct PointF
	{
		public float x;
		public float y;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct LineF
	{
		public PointF pointStart;
		public PointF pointEnd;
		public float angle;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct ArcF
	{
		public PointF center;
		public float radius;
		public float startAngle;
		public float angleRange;
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct TrajUnion
	{
		[FieldOffset(0)]
		public LineF line;
		[FieldOffset(0)]
		public ArcF arc;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct GeoElem
	{
		public TrajUnion traj;
		public int elemType;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct Traj
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = MaxSegments)]
		public GeoElem[] elems;
		public int elemNum;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct TrajList
	{
		public int trajNum;
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = MaxTrajectories)]
		public Traj[] trajs;
	}

	public static HObject ToHImage(ImageData image)
	{
		GCHandle handle = GCHandle.Alloc(image.ImageBuffer, GCHandleType.Pinned);
		try
		{
			HOperatorSet.GenImage1(out HObject himage, "byte", image.Width, image.Height, handle.AddrOfPinnedObject());
			return himage;
		}
		finally
		{
			handle.Free();
		}
	}

	/// <summary>
	/// 解析模型轨迹二进制 ModelTranj（EDGEINSP_TRAJ_LIST）。
	/// </summary>
	private static List<List<GeoElem>> ParseTrajectories(byte[] modelTranj)
	{
		var result = new List<List<GeoElem>>();
		if (modelTranj == null || modelTranj.Length < Marshal.SizeOf(typeof(TrajList)))
		{
			return result;
		}
		IntPtr buffer = Marshal.AllocHGlobal(modelTranj.Length);
		try
		{
			Marshal.Copy(modelTranj, 0, buffer, modelTranj.Length);
			TrajList list = (TrajList)Marshal.PtrToStructure(buffer, typeof(TrajList));
			int count = Math.Min(Math.Max(0, list.trajNum), MaxTrajectories);
			for (int t = 0; t < count; t++)
			{
				var segs = new List<GeoElem>();
				int segCount = Math.Min(Math.Max(0, list.trajs[t].elemNum), MaxSegments);
				for (int s = 0; s < segCount; s++)
				{
					segs.Add(list.trajs[t].elems[s]);
				}
				result.Add(segs);
			}
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
		return result;
	}

	/// <summary>沿一条轨迹按弧长等距采样 pointNum 个点，返回 (x, y, 切线角弧度)。</summary>
	private static List<(double X, double Y, double Tangent)> SamplePath(
		List<GeoElem> segments, int pointNum, double pointOffset)
	{
		var polyline = new List<(double X, double Y)>();
		foreach (GeoElem elem in segments)
		{
			if (elem.elemType == ElemLine)
			{
				polyline.Add((elem.traj.line.pointStart.x, elem.traj.line.pointStart.y));
				polyline.Add((elem.traj.line.pointEnd.x, elem.traj.line.pointEnd.y));
			}
			else if (elem.elemType == ElemArc)
			{
				ArcF arc = elem.traj.arc;
				int steps = Math.Max(8, (int)(Math.Abs(arc.angleRange) / 5d));
				for (int i = 0; i <= steps; i++)
				{
					double a = (arc.startAngle + arc.angleRange * i / steps) * Math.PI / 180d;
					polyline.Add((arc.center.x + arc.radius * Math.Cos(a), arc.center.y + arc.radius * Math.Sin(a)));
				}
			}
		}

		var sampled = new List<(double X, double Y, double Tangent)>();
		if (polyline.Count < 2 || pointNum <= 0)
		{
			return sampled;
		}
		var cumulative = new double[polyline.Count];
		for (int i = 1; i < polyline.Count; i++)
		{
			double dx = polyline[i].X - polyline[i - 1].X;
			double dy = polyline[i].Y - polyline[i - 1].Y;
			cumulative[i] = cumulative[i - 1] + Math.Sqrt(dx * dx + dy * dy);
		}
		double total = cumulative[polyline.Count - 1];
		if (!(total > 0))
		{
			return sampled;
		}
		int n = Math.Max(1, pointNum);
		for (int k = 0; k < n; k++)
		{
			double target = total * k / (double)n + pointOffset;
			if (target < 0) target = 0;
			if (target > total) target = total;
			int seg = 1;
			while (seg < polyline.Count - 1 && cumulative[seg] < target)
			{
				seg++;
			}
			double segLen = cumulative[seg] - cumulative[seg - 1];
			double ratio = segLen > 0 ? (target - cumulative[seg - 1]) / segLen : 0d;
			double x = polyline[seg - 1].X + (polyline[seg].X - polyline[seg - 1].X) * ratio;
			double y = polyline[seg - 1].Y + (polyline[seg].Y - polyline[seg - 1].Y) * ratio;
			double tangent = Math.Atan2(polyline[seg].Y - polyline[seg - 1].Y,
				polyline[seg].X - polyline[seg - 1].X);
			sampled.Add((x, y, tangent));
		}
		return sampled;
	}

	/// <summary>
	/// 执行路径提取：Best 模式直接返回等间隔采样点（Used）；First 模式在每个采样点放卡尺找边缘点。
	/// </summary>
	public static GluePathOutcome Run(ImageData image, byte[] modelTranj,
		int pointMode, int polarity, int edgeStrength, int caliperHeight, int caliperWidth,
		int halfKernelSize, int maxPointNum, double pointOffset)
	{
		var outcome = new GluePathOutcome();
		List<List<GeoElem>> trajectories = ParseTrajectories(modelTranj);
		using HObject himage = ToHImage(image);

		for (int t = 0; t < Math.Min(trajectories.Count, MaxTrajectories); t++)
		{
			List<(double X, double Y, double Tangent)> samples =
				SamplePath(trajectories[t], maxPointNum > 0 ? maxPointNum : 25, pointOffset);
			foreach ((double x, double y, double tangent) in samples)
			{
				if (pointMode == 0) // Best：等间隔取点，直接采用采样点
				{
					AddPoint(outcome, t, x, y, EdgePointStatus.Used);
					continue;
				}
				// First：沿卡尺（垂直于路径切线）找边缘点。
				FindEdgeAt(himage, image, x, y, tangent, polarity, edgeStrength,
					caliperHeight, caliperWidth, halfKernelSize, outcome, t);
			}
		}
		outcome.ModuStatus = outcome.AllPoints.Count > 0 ? 1 : 0;
		return outcome;
	}

	private static void FindEdgeAt(HObject himage, ImageData image, double x, double y, double tangent,
		int polarity, int edgeStrength, int caliperHeight, int caliperWidth, int halfKernelSize,
		GluePathOutcome outcome, int trajIndex)
	{
		if (!(caliperHeight > 0) || !(caliperWidth > 0))
		{
			AddPoint(outcome, trajIndex, x, y, EdgePointStatus.NoFind);
			return;
		}
		// 卡尺矩形：长轴沿切线（扫查方向），投影宽度为垂直方向。phi = -切线角（HALCON row 向下）。
		double phi = -tangent;
		double halfLong = Math.Max(0.5, caliperHeight / 2d);
		double halfProjection = Math.Max(0.5, caliperWidth / 2d);
		double sigma = Math.Clamp(Math.Max(0.4, halfKernelSize), 0.4, Math.Max(0.4, (2d * halfProjection - 1) / 6d));
		string transition = polarity == 1 ? "negative" : polarity == 2 ? "positive" : "all";
		double threshold = Math.Clamp(edgeStrength, 1, 255);

		try
		{
			HOperatorSet.GenMeasureRectangle2(y, x, phi, halfLong, halfProjection,
				image.Width, image.Height, "bilinear", out HTuple measure);
			try
			{
				HOperatorSet.MeasurePos(himage, measure, sigma, threshold, transition, "first",
					out HTuple rows, out HTuple columns, out HTuple _, out HTuple _);
				try
				{
					if (rows.Length > 0)
					{
						AddPoint(outcome, trajIndex, columns.DArr[0], rows.DArr[0], EdgePointStatus.Used);
					}
					else
					{
						AddPoint(outcome, trajIndex, x, y, EdgePointStatus.NoFind);
					}
				}
				finally
				{
					rows.Dispose(); columns.Dispose();
				}
			}
			finally
			{
				measure.Dispose();
			}
		}
		catch (HalconException)
		{
			AddPoint(outcome, trajIndex, x, y, EdgePointStatus.NoFind);
		}
	}

	private static void AddPoint(GluePathOutcome outcome, int trajIndex, double x, double y, EdgePointStatus status)
	{
		var point = new GlueEdgePoint { X = x, Y = y, Status = status, Type = trajIndex + 1 };
		outcome.AllPoints.Add(point);
		outcome.Paths[trajIndex].Add(point);
	}
}
