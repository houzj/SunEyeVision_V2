using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Core;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ContourMatch;

/// <summary>
/// 轮廓匹配算法（HALCON 链路，不经 CvEngine）。
///
/// 原厂由原生 IMVSContourMatchModu.dll + PatCreate 完成建模/匹配；本产品用 HALCON 形状模板：
/// 建模 CreateShapeModel、匹配 FindShapeModel，参数语义对齐原厂（角度范围、最小分数、最大匹配数、最大重叠）。
/// </summary>
internal sealed class ContourMatchAlgorithm
{
	/// <summary>把 MONO8 图像数据转成 HALCON 图像；调用方负责释放返回对象。</summary>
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

	/// <summary>按 ROI 矩形 / 整幅图创建形状模板。</summary>
	public static HTuple CreateModel(HObject image, double centerX, double centerY, double width, double height,
		double angleStartDeg, double angleEndDeg)
	{
		HObject domain = null;
		try
		{
			if (width > 1 && height > 1)
			{
				HOperatorSet.GenRectangle1(out domain, centerY - height / 2.0, centerX - width / 2.0,
					centerY + height / 2.0, centerX + width / 2.0);
				HOperatorSet.ReduceDomain(image, domain, out HObject reduced);
				HOperatorSet.CreateShapeModel(reduced, "auto", (angleStartDeg * Math.PI) / 180.0,
					((angleEndDeg - angleStartDeg) * Math.PI) / 180.0, "auto", "auto", "use_polarity", "auto", "auto",
					out HTuple modelId);
				reduced.Dispose();
				return modelId;
			}

			HOperatorSet.CreateShapeModel(image, "auto", (angleStartDeg * Math.PI) / 180.0,
				((angleEndDeg - angleStartDeg) * Math.PI) / 180.0, "auto", "auto", "use_polarity", "auto", "auto",
				out HTuple modelId2);
			return modelId2;
		}
		finally
		{
			domain?.Dispose();
		}
	}

	/// <summary>在图像中查找模板，返回按分数排序的匹配结果。</summary>
	public static List<ContourMatchResult> Find(HObject image, HTuple modelId, double angleStartDeg, double angleEndDeg,
		double minScore, int maxMatches, double maxOverlap)
	{
		HOperatorSet.FindShapeModel(image, modelId, (angleStartDeg * Math.PI) / 180.0,
			((angleEndDeg - angleStartDeg) * Math.PI) / 180.0, minScore, maxMatches, maxOverlap,
			"least_squares", 0, 0.9, out HTuple rows, out HTuple columns, out HTuple angles, out HTuple scores);

		List<ContourMatchResult> results = new List<ContourMatchResult>();
		if (rows == null || rows.Length == 0)
		{
			return results;
		}
		// 模板外接框尺寸：用于结果里的匹配框宽高（按模板轮廓求最小外接矩形）
		HOperatorSet.GetShapeModelContours(out HObject contours, modelId, 1);
		HOperatorSet.SmallestRectangle1Xld(contours, out HTuple rectRow1, out HTuple rectCol1, out HTuple rectRow2, out HTuple rectCol2);
		contours.Dispose();
		double modelWidth = Math.Abs(rectCol2[0].D - rectCol1[0].D);
		double modelHeight = Math.Abs(rectRow2[0].D - rectRow1[0].D);

		for (int i = 0; i < rows.Length; i++)
		{
			results.Add(new ContourMatchResult
			{
				CenterX = columns[i].D,
				CenterY = rows[i].D,
				AngleDeg = (angles[i].D * 180.0) / Math.PI,
				Score = scores[i].D,
				Scale = 1.0,
				Width = modelWidth,
				Height = modelHeight
			});
		}
		return results;
	}
}

/// <summary>单次匹配结果（像素坐标、角度、分数、尺度）。</summary>
internal sealed class ContourMatchResult
{
	public double CenterX;
	public double CenterY;
	public double AngleDeg;
	public double Score;
	public double Scale;
	public double Width;
	public double Height;
}
