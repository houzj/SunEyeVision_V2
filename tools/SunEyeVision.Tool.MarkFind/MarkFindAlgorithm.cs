using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;
using MediaPixelFormats = System.Windows.Media.PixelFormats;

namespace SunEyeVision.Tool.MarkFind;

/// <summary>
/// 图形定位（固定形状 Mark 点）算法（HALCON 形状匹配链路）。
///
/// 原厂证据（可追溯，照搬接口形态）：
///   - 建模：MarkFindCpp.h:275-426 <c>IMarkFindPattern</c>（Train :362 / ImportPattern :370 / ExportPattern :378 /
///     GetPatternBuffer :386 / SetMaskImage :403）；本仓用 <see cref="MarkFindPattern"/> 不透明字节承载。
///   - 查找：MarkFindCpp.h:560-753 <c>IMarkFindTool</c>（SetInputImage :581 / SetROI :632 / Run :683 /
///     GetResult :588）；结果 MarkFindCpp.h:468-556 <c>IMarkFindResult</c>（GetMatchNum :540 / GetMatchInfo :547
///     含 MatchPoint/Score/MatchBox/ScaleX/ScaleY/OutputLine[0..3]）。
///   - 参数语义：IVmMarkFind.h:104-446（MinScore / MaxMatchNum / Polarity / AngleStart,End / MaxOverlap /
///     SortType / MatchThresholdFlag / 各 LimitEnable 判定）；默认值取 IMVSMarkFindModuAlgorithm.xml。
///   - MVS 采图层只喂图：MvCameraControl.h:649 / Form1.cs:416 → HImage；本层经 ImageData 承接，不自研采集。
///
/// 待补证（不自研糊过去，真机行为留用户验证）：
///   - 原厂 NCC/特征匹配的精确打分公式、模板二进制布局、边点/轮廓权重（MarkFindCpp.h:23-78）闭源，
///     头文件只给接口；本仓以 HALCON 标准 shape model（同族 ContourMatch/GrayMatch 已验证口径）执行，
///     <b>不声明与原厂逐像素/逐分数等价</b>；模型格式 T70 待补证。
/// </summary>
internal static class MarkFindAlgorithm
{
	internal const uint Mono8PixelFormat = 17301505u;
	internal const uint Rgb24PixelFormat = 35127316u;

	/// <summary>从模板图像建模：照搬原厂 Train 语义（MarkFindCpp.h:362）。极性影响 metric 编码。</summary>
	public static MarkFindPattern Train(ImageData template, PolarityEnum polarity)
	{
		byte[] gray = ToGrayBytes(template);
		int width = (int)template.Width;
		int height = (int)template.Height;
		GCHandle handle = GCHandle.Alloc(gray, GCHandleType.Pinned);
		try
		{
			HOperatorSet.GenImage1(out HObject image, "byte", width, height, handle.AddrOfPinnedObject());
			string metric = polarity == PolarityEnum.Polarity_Yes ? "use_polarity" : "ignore_global_polarity";
			HOperatorSet.CreateShapeModel(image, "auto", -Math.PI, 2 * Math.PI, "auto", metric,
				"auto", "auto", "auto", out HTuple modelId);
			try
			{
				return ExportShapeModel(modelId, width, height, polarity);
			}
			finally
			{
				HOperatorSet.ClearShapeModel(modelId);
				image.Dispose();
			}
		}
		finally
		{
			handle.Free();
		}
	}

	/// <summary>导出形状模型为不透明字节（HALCON SerializeShapeModel，非原厂格式）。</summary>
	private static MarkFindPattern ExportShapeModel(HTuple modelId, int width, int height, PolarityEnum polarity)
	{
		return new MarkFindPattern
		{
			TemplateWidth = width,
			TemplateHeight = height,
			CenterX = width / 2f,
			CenterY = height / 2f,
			PatternPolarity = polarity,
			Pixels = SerializeModel(modelId)
		};
	}

	/// <summary>模型句柄 → 可持久化字节（同族 ContourMatchAlgorithm.SerializeModel 口径）。</summary>
	private static byte[] SerializeModel(HTuple modelId)
	{
		HOperatorSet.SerializeShapeModel(modelId, out HTuple item);
		try
		{
			HOperatorSet.GetSerializedItemPtr(item, out HTuple pointer, out HTuple size);
			using (pointer)
			using (size)
			{
				int length = size.I;
				if (length <= 0)
				{
					throw new InvalidOperationException("图形定位形状模型序列化结果为空");
				}
				byte[] bytes = new byte[length];
				Marshal.Copy(pointer.IP, bytes, 0, length);
				return bytes;
			}
		}
		finally
		{
			HOperatorSet.ClearSerializedItem(item);
			item.Dispose();
		}
	}

	/// <summary>把不透明模型字节还原成 HALCON shape model 句柄。调用方负责 ClearShapeModel。</summary>
	private static HTuple ImportShapeModel(MarkFindPattern pattern)
	{
		if (pattern?.Pixels == null || pattern.Pixels.Length == 0)
		{
			throw new InvalidOperationException("图形定位没有模板：请先训练（Train）或导入模板（ImportPattern）");
		}
		IntPtr buffer = Marshal.AllocHGlobal(pattern.Pixels.Length);
		HTuple item = null;
		try
		{
			Marshal.Copy(pattern.Pixels, 0, buffer, pattern.Pixels.Length);
			using HTuple pointer = new HTuple(buffer);
			using HTuple size = new HTuple(pattern.Pixels.Length);
			HOperatorSet.CreateSerializedItemPtr(pointer, size, "true", out item);
			HOperatorSet.DeserializeShapeModel(item, out HTuple modelId);
			return modelId;
		}
		finally
		{
			if (item != null)
			{
				HOperatorSet.ClearSerializedItem(item);
				item.Dispose();
			}
			Marshal.FreeHGlobal(buffer);
		}
	}

	/// <summary>
	/// 执行查找：照搬原厂 IMarkFindTool.Run → GetResult → GetMatchInfo（MarkFindCpp.h:683/588/547）。
	/// </summary>
	public static MarkFindResult Run(ImageData source, MarkFindPattern pattern, MarkFindOptions opt,
		double roiX, double roiY, double roiWidth, double roiHeight)
	{
		MarkFindResult result = new MarkFindResult
		{
			RoiCenterX = (float)roiX,
			RoiCenterY = (float)roiY,
			RoiWidth = (float)roiWidth,
			RoiHeight = (float)roiHeight,
			RoiAngle = 0f
		};

		byte[] gray = ToGrayBytes(source);
		int width = (int)source.Width;
		int height = (int)source.Height;
		GCHandle handle = GCHandle.Alloc(gray, GCHandleType.Pinned);
		HTuple modelId = null;
		try
		{
			HOperatorSet.GenImage1(out HObject image, "byte", width, height, handle.AddrOfPinnedObject());
			modelId = ImportShapeModel(pattern);

			// 检测区域：矩形 ROI 用 ReduceDomain 作用到算法输入（技能铁律 13：区域必须作用到算法）。
			HObject searchImage = image;
			HObject reduced = null;
			if (roiWidth > 0 && roiHeight > 0 && (roiWidth < width || roiHeight < height))
			{
				HOperatorSet.GenRectangle1(out HObject rect,
					Math.Max(0, roiY - roiHeight / 2d), Math.Max(0, roiX - roiWidth / 2d),
					Math.Min(height - 1, roiY + roiHeight / 2d), Math.Min(width - 1, roiX + roiWidth / 2d));
				HOperatorSet.ReduceDomain(image, rect, out reduced);
				rect.Dispose();
				searchImage = reduced;
			}

			double angleStart = opt.AngleStart * Math.PI / 180d;
			double angleExtent = (opt.AngleEnd - opt.AngleStart) * Math.PI / 180d;
			if (angleExtent <= 0)
			{
				angleStart = -Math.PI;
				angleExtent = 2 * Math.PI;
			}
			double minScore = Math.Clamp(opt.MinScore, 0d, 1d);
			int numMatches = Math.Max(1, opt.MaxMatchNum);
			double maxOverlap = Math.Clamp(opt.MaxOverlap / 100d, 0d, 1d);

			HOperatorSet.FindShapeModel(searchImage, modelId, angleStart, angleExtent, minScore,
				numMatches, maxOverlap, "least_squares", 0, 0.8,
				out HTuple row, out HTuple col, out HTuple angle, out HTuple score);

			int count = row?.Length ?? 0;
			for (int i = 0; i < count; i++)
			{
				result.Matches.Add(new MarkFindMatch
				{
					Status = 1,
					MatchPointX = (float)col.DArr[i],
					MatchPointY = (float)row.DArr[i],
					CenterX = (float)col.DArr[i],
					CenterY = (float)row.DArr[i],
					Width = pattern.TemplateWidth,
					Height = pattern.TemplateHeight,
					Angle = (float)(angle.DArr[i] * 180d / Math.PI),
					LineAngle = (float)(angle.DArr[i] * 180d / Math.PI),
					Score = (float)score.DArr[i],
					ScaleX = 1f,
					ScaleY = 1f
				});
			}
			SortMatches(result.Matches, opt.SortType);
			ApplyLimits(result, opt);
			result.ModuStatus = 1;
			reduced?.Dispose();
			image.Dispose();
		}
		finally
		{
			if (modelId != null)
			{
				HOperatorSet.ClearShapeModel(modelId);
			}
			handle.Free();
		}
		return result;
	}

	private static void SortMatches(List<MarkFindMatch> matches, SortTypeEnum sort)
	{
		switch (sort)
		{
			case SortTypeEnum.SortType_Angle:
				matches.Sort((a, b) => b.Angle.CompareTo(a.Angle));
				break;
			case SortTypeEnum.SortType_X:
				matches.Sort((a, b) => a.MatchPointX.CompareTo(b.MatchPointX));
				break;
			case SortTypeEnum.SortType_Y:
				matches.Sort((a, b) => a.MatchPointY.CompareTo(b.MatchPointY));
				break;
			case SortTypeEnum.SortType_XY:
				matches.Sort((a, b) =>
				{
					int c = a.MatchPointX.CompareTo(b.MatchPointX);
					return c != 0 ? c : a.MatchPointY.CompareTo(b.MatchPointY);
				});
				break;
			case SortTypeEnum.SortType_YX:
				matches.Sort((a, b) =>
				{
					int c = a.MatchPointY.CompareTo(b.MatchPointY);
					return c != 0 ? c : a.MatchPointX.CompareTo(b.MatchPointX);
				});
				break;
			default: // SortType_Score 0x2：按分数降序
				matches.Sort((a, b) => b.Score.CompareTo(a.Score));
				break;
		}
	}

	private static void ApplyLimits(MarkFindResult result, MarkFindOptions opt)
	{
		result.Matches.RemoveAll(m =>
			(opt.ScoreLimitEnable && (m.Score < opt.ScoreLimitLow || m.Score > opt.ScoreLimitHigh))
			|| (opt.AngleLimitEnable && (m.Angle < opt.AngleLimitLow || m.Angle > opt.AngleLimitHigh))
			|| (opt.MatchPointXLimitEnable && (m.MatchPointX < opt.MatchPointXLimitLow || m.MatchPointX > opt.MatchPointXLimitHigh))
			|| (opt.MatchPointYLimitEnable && (m.MatchPointY < opt.MatchPointYLimitLow || m.MatchPointY > opt.MatchPointYLimitHigh))
			|| (opt.BoxPointXLimitEnable && (m.CenterX < opt.BoxPointXLimitLow || m.CenterX > opt.BoxPointXLimitHigh))
			|| (opt.BoxPointYLimitEnable && (m.CenterY < opt.BoxPointYLimitLow || m.CenterY > opt.BoxPointYLimitHigh)));
		result.MatchNum = result.Matches.Count;
		if (opt.NumLimitEnable && (result.MatchNum < opt.NumLimitLow || result.MatchNum > opt.NumLimitHigh))
		{
			result.ModuStatus = 0;
		}
	}

	internal static byte[] ToGrayBytes(ImageData image)
	{
		if (image.DetailedPixelFormat != 0
			&& image.DetailedPixelFormat != Mono8PixelFormat
			&& image.DetailedPixelFormat != Rgb24PixelFormat)
		{
			throw new NotSupportedException(
				$"图形定位不支持像素格式 {image.DetailedPixelFormat}（仅 Mono8 / 交织 RGB24 等 8 位格式）");
		}
		int width = (int)image.Width;
		int height = (int)image.Height;
		int pixels = width * height;
		byte[] source = image.ImageBuffer ?? throw new InvalidOperationException("图形定位输入图像缓冲为空");
		if (image.PixelFormat == MediaPixelFormats.Gray8)
		{
			if (source.Length < pixels)
			{
				throw new InvalidOperationException($"图形定位输入缓冲 {source.Length} 字节，不足 MONO8 {width}x{height}");
			}
			byte[] gray = new byte[pixels];
			Array.Copy(source, gray, pixels);
			return gray;
		}
		byte[] result = new byte[pixels];
		if (image.PixelFormat == MediaPixelFormats.Bgr24)
		{
			for (int i = 0; i < pixels; i++)
			{
				int o = i * 3;
				result[i] = (byte)((source[o] * 29 + source[o + 1] * 150 + source[o + 2] * 77) >> 8);
			}
			return result;
		}
		if (image.PixelFormat == MediaPixelFormats.Rgb24)
		{
			for (int i = 0; i < pixels; i++)
			{
				int o = i * 3;
				result[i] = (byte)((source[o] * 77 + source[o + 1] * 150 + source[o + 2] * 29) >> 8);
			}
			return result;
		}
		if (image.PixelFormat == MediaPixelFormats.Bgra32 || image.PixelFormat == MediaPixelFormats.Pbgra32)
		{
			for (int i = 0; i < pixels; i++)
			{
				int o = i * 4;
				result[i] = (byte)((source[o] * 29 + source[o + 1] * 150 + source[o + 2] * 77) >> 8);
			}
			return result;
		}
		throw new NotSupportedException($"图形定位不支持像素格式 {image.PixelFormat}");
	}
}
