using System;
using System.Collections.Generic;
using System.Linq;

namespace SunEyeVision.Tool.MarkInsp;

/// <summary>
/// 旧版字符/标记缺陷检测算法（原厂 DefectDetection/IMVSMarkInspModu）。
///
/// 链路：ROI 裁剪 → 按 NormlizeType 归一化 → GrayThresh/MarkPolar 全局二值化 →
/// 字符 Blob 过滤（面积/宽高）→ 可选粗定位（NCC）→ 逐字符精确匹配 →
/// 分块/逐像素亮度-方差判据（HighScale/Offset、LowScale/Offset、FlawType）→
/// 缺陷连通域（AreaThresh）→ 缺陷框 / 缺陷图。
///
/// 无模型、模型变体不符或模型无字符模板时显式抛错，不空跑成功。
/// 参数默认值证据：IMVSMarkInspModuAlgorithm.xml:3-202；枚举值域证据：IMVSMarkInspModuAlgorithmTab.xml:79-99、559-600、761-774、860-888。
/// </summary>
public static class MarkInspAlgorithm
{
	public static MarkInspResult Run(MarkInspGrayImage image, MarkInspRect roi, MarkInspModel model, MarkInspOptions options)
	{
		if (image == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		if (model == null)
		{
			throw new InvalidOperationException("字符缺陷检测没有模型：请先在训练页创建字符模型（MarkInspModel 为空）");
		}
		if (model.Kind != MarkInspKind.Legacy)
		{
			throw new InvalidOperationException($"字符缺陷检测模型变体不匹配：模型={model.Kind}，模块=Legacy");
		}
		options ??= new MarkInspOptions();
		options.Validate();
		if (model.Characters.Count == 0)
		{
			throw new InvalidOperationException("字符缺陷检测模型没有字符模板：训练未完成或模型损坏");
		}
		if (Math.Abs(options.MatchScaleStart - 1) > 1e-9 || Math.Abs(options.MatchScaleEnd - 1) > 1e-9)
		{
			throw new NotSupportedException(
				$"字符缺陷检测的尺度搜索（MatchScaleStart/End={options.MatchScaleStart}/{options.MatchScaleEnd}）未迁移；" +
				"本实现只支持 1/1（原厂默认值，IMVSMarkInspModuAlgorithm.xml:76-82）。");
		}
		if (!IsDefaultAngleRange(options.MatchAngleStart, options.MatchAngleEnd))
		{
			throw new NotSupportedException(
				$"字符缺陷检测的粗定位角度搜索（MatchAngleStart/End={options.MatchAngleStart}/{options.MatchAngleEnd}）未迁移；" +
				"本实现只支持默认 -180/180（按不旋转处理）。");
		}

		MarkInspRect actualRoi = MarkInspImage.CropRect(image, roi);
		MarkInspGrayImage crop = MarkInspImage.Crop(image, actualRoi);
		byte[] normalized = MarkInspImage.Normalize(crop.Pixels, options.NormlizeType,
			options.NormLeftPercent, options.NormRightPercent);
		MarkInspGrayImage work = new MarkInspGrayImage(crop.Width, crop.Height, normalized);
		MarkInspResult result = new MarkInspResult
		{
			Roi = actualRoi,
			MatchRect = actualRoi,
			MatchStatus = 1,
			MatchScore = 1
		};

		if (options.MatchRoughFlag)
		{
			MarkInspGrayImage reference = new MarkInspGrayImage(model.ReferenceWidth, model.ReferenceHeight,
				model.ReferenceGray ?? Array.Empty<byte>());
			if (reference.Width <= work.Width && reference.Height <= work.Height)
			{
				int radiusX = Math.Max(1, (int)Math.Round(options.MatchToleranceX));
				int radiusY = Math.Max(1, (int)Math.Round(options.MatchToleranceY));
				result.MatchScore = MarkInspImage.NccSearch(work, reference, radiusX, radiusY, out int bestX, out int bestY);
				double threshold = options.MatchThresholdFlag == 1
					? options.MatchThreshold
					: (options.MatchRoughFlag ? options.MatchRoughThresh : options.MatchMinScore);
				if (result.MatchScore < threshold)
				{
					result.MatchStatus = 0;
				}
				else
				{
					result.MatchRect = new MarkInspRect(actualRoi.X + bestX, actualRoi.Y + bestY,
						reference.Width, reference.Height);
				}
			}
		}
		else
		{
			double threshold = options.MatchThresholdFlag == 1 ? options.MatchThreshold : options.MatchMinScore;
			if (threshold > 1)
			{
				throw new NotSupportedException($"字符缺陷检测 MatchThreshold={threshold} > 1，粗定位分数阈值无效");
			}
		}

		if (result.MatchStatus == 0)
		{
			result.FlawImage = new byte[image.Width * image.Height];
			result.FlawImageWidth = image.Width;
			result.FlawImageHeight = image.Height;
			return result;
		}

		MarkInspGrayImage matchCrop = MarkInspImage.Crop(image, result.MatchRect);
		byte[] matchNormalized = MarkInspImage.Normalize(matchCrop.Pixels, options.NormlizeType,
			options.NormLeftPercent, options.NormRightPercent);
		MarkInspGrayImage matchWork = new MarkInspGrayImage(matchCrop.Width, matchCrop.Height, matchNormalized);
		bool[] binary = MarkInspImage.BinarizeGlobal(matchWork, options.GrayThresh, options.MarkPolar);
		List<MarkInspBlob> blobs = MarkInspTrainer.Segment(matchWork, binary, options);
		List<MarkInspBlob> ordered = MarkInspTrainer.SortByLine(blobs);
		bool[] used = new bool[ordered.Count];
		double matchThreshold = options.MarkModelType == 2
			? Math.Max(options.MatchMarkMinScore, options.CorreScore / 100d)
			: options.MatchMarkMinScore;
		double toleranceX = Math.Max(1d, options.MatchToleranceX);
		double toleranceY = Math.Max(1d, options.MatchToleranceY);
		List<int> status = new List<int>();
		List<MarkInspRect> markBoxes = new List<MarkInspRect>();
		List<double> charScores = new List<double>();

		foreach (MarkInspCharModel character in model.Characters)
		{
			double expectedX = result.MatchRect.X + character.CenterX;
			double expectedY = result.MatchRect.Y + character.CenterY;
			int bestIndex = -1;
			double bestDistance = double.MaxValue;
			for (int i = 0; i < ordered.Count; i++)
			{
				if (used[i])
				{
					continue;
				}
				MarkInspBlob blob = ordered[i];
				double cx = result.MatchRect.X + blob.X + blob.Width / 2d;
				double cy = result.MatchRect.Y + blob.Y + blob.Height / 2d;
				double distance = Math.Sqrt((cx - expectedX) * (cx - expectedX) + (cy - expectedY) * (cy - expectedY));
				if (distance < bestDistance)
				{
					bestDistance = distance;
					bestIndex = i;
				}
			}
			double score = 0;
			MarkInspRect box = new MarkInspRect(expectedX - character.Width / 2d, expectedY - character.Height / 2d,
				character.Width, character.Height);
			if (bestIndex >= 0 && bestDistance <= Math.Max(toleranceX, toleranceY))
			{
				used[bestIndex] = true;
				MarkInspBlob blob = ordered[bestIndex];
				box = new MarkInspRect(result.MatchRect.X + blob.X, result.MatchRect.Y + blob.Y, blob.Width, blob.Height);
				score = ScaledMaskScore(character, blob);
			}
			bool ok = bestIndex >= 0 && bestDistance <= Math.Max(toleranceX, toleranceY) && score >= matchThreshold;
			if (options.ToleranceFlag)
			{
				double sizeDelta = bestIndex >= 0
					? Math.Abs(ordered[bestIndex].Width - character.Width) + Math.Abs(ordered[bestIndex].Height - character.Height)
					: double.MaxValue;
				double allowedSize = Math.Max(1d, options.ToleranceValue) * 2d;
				ok = ok && sizeDelta <= allowedSize;
			}
			status.Add(ok ? 1 : 0);
			markBoxes.Add(box);
			charScores.Add(score);
		}
		// 多检出的字符：计入 MarkBox 且状态为缺陷（0）。
		for (int i = 0; i < ordered.Count; i++)
		{
			if (used[i])
			{
				continue;
			}
			MarkInspBlob blob = ordered[i];
			status.Add(0);
			markBoxes.Add(new MarkInspRect(result.MatchRect.X + blob.X, result.MatchRect.Y + blob.Y, blob.Width, blob.Height));
			charScores.Add(0);
		}

		// 亮度/方差判据：逐像素差 + 分块方差尺度；FlawType 决定亮/暗/亮暗。
		bool[] defectMask = new bool[matchWork.Width * matchWork.Height];
		bool referenceUsable = model.ReferenceGray != null && model.ReferenceGray.Length == model.ReferenceWidth * model.ReferenceHeight
			&& model.ReferenceWidth == matchWork.Width && model.ReferenceHeight == matchWork.Height;
		if (referenceUsable)
		{
			for (int y = 0; y < matchWork.Height; y++)
			{
				for (int x = 0; x < matchWork.Width; x++)
				{
					int index = y * matchWork.Width + x;
					double current = matchWork.Pixels[index];
					double reference = model.ReferenceGray[index];
					double diff = current - reference;
					double localStd = LocalStd(model, x, y, matchWork.Width, matchWork.Height);
					double high = Math.Min(245d, Math.Max(options.HighOffset, options.HighScale * localStd));
					double low = Math.Min(245d, Math.Max(options.LowOffset, options.LowScale * localStd));
					bool bright = diff > high && (options.FlawType == 1 || options.FlawType == 3);
					bool dark = diff < -low && (options.FlawType == 2 || options.FlawType == 3);
					defectMask[index] = bright || dark;
				}
			}
		}
		else
		{
			// 参考图不可用（分辨率变化）：退回分块均值/方差判据。
			for (int by = 0; by < options.BlockNumY; by++)
			{
				for (int bx = 0; bx < options.BlockNumX; bx++)
				{
					MarkInspRect block = BlockRect(matchWork.Width, matchWork.Height, options.BlockNumX, options.BlockNumY, bx, by);
					(double mean, double std) = MarkInspImage.Stats(matchWork, block);
					MarkInspBlockStat modelBlock = FindBlock(model, block);
					double refMean = modelBlock?.Mean ?? model.BaselineMean;
					double refStd = modelBlock?.StdDev ?? model.BaselineStd;
					double diff = mean - refMean;
					double high = Math.Min(245d, Math.Max(options.HighOffset, options.HighScale * refStd));
					double low = Math.Min(245d, Math.Max(options.LowOffset, options.LowScale * refStd));
					bool bright = diff > high && (options.FlawType == 1 || options.FlawType == 3);
					bool dark = diff < -low && (options.FlawType == 2 || options.FlawType == 3);
					if (!bright && !dark)
					{
						continue;
					}
					for (int y = (int)block.Y; y < Math.Min(matchWork.Height, block.Y + block.Height); y++)
					{
						for (int x = (int)block.X; x < Math.Min(matchWork.Width, block.X + block.Width); x++)
						{
							defectMask[y * matchWork.Width + x] = true;
						}
					}
				}
			}
		}

		List<MarkInspBlob> defects = MarkInspImage.ConnectedComponents(matchWork, defectMask,
			Math.Max(1, (int)Math.Round(options.AreaThresh)));
		foreach (MarkInspBlob defect in defects)
		{
			result.FlawBoxes.Add(new MarkInspRect(result.MatchRect.X + defect.X, result.MatchRect.Y + defect.Y,
				defect.Width, defect.Height));
		}
		// 缺陷框覆盖到的字符判为 NG。
		for (int i = 0; i < markBoxes.Count; i++)
		{
			if (status[i] == 0)
			{
				continue;
			}
			if (result.FlawBoxes.Any(flaw => Intersects(flaw, markBoxes[i])))
			{
				status[i] = 0;
			}
		}
		result.MarkStatus = status.ToArray();
		foreach (MarkInspRect box in markBoxes)
		{
			result.MarkBoxes.Add(box);
		}
		// 缺陷图按整幅图坐标写入。
		result.FlawImage = new byte[image.Width * image.Height];
		int offsetX = (int)Math.Round(result.MatchRect.X);
		int offsetY = (int)Math.Round(result.MatchRect.Y);
		for (int y = 0; y < matchWork.Height; y++)
		{
			int targetY = offsetY + y;
			if (targetY < 0 || targetY >= image.Height)
			{
				continue;
			}
			for (int x = 0; x < matchWork.Width; x++)
			{
				int targetX = offsetX + x;
				if (targetX < 0 || targetX >= image.Width)
				{
					continue;
				}
				if (defectMask[y * matchWork.Width + x])
				{
					result.FlawImage[targetY * image.Width + targetX] = 255;
				}
			}
		}
		result.FlawImageWidth = image.Width;
		result.FlawImageHeight = image.Height;
		return result;
	}

	private static bool IsDefaultAngleRange(double start, double end)
	{
		return Math.Abs(start + 180) < 1e-9 && Math.Abs(end - 180) < 1e-9;
	}

	private static double LocalStd(MarkInspModel model, int x, int y, int width, int height)
	{
		foreach (MarkInspBlockStat block in model.Blocks)
		{
			if (x >= block.X && x < block.X + block.Width && y >= block.Y && y < block.Y + block.Height)
			{
				return block.StdDev;
			}
		}
		return model.BaselineStd;
	}

	private static MarkInspBlockStat FindBlock(MarkInspModel model, MarkInspRect rect)
	{
		return model.Blocks.FirstOrDefault(block =>
			Math.Abs(block.X - rect.X) < 0.5 && Math.Abs(block.Y - rect.Y) < 0.5);
	}

	private static MarkInspRect BlockRect(int width, int height, int nx, int ny, int bx, int by)
	{
		double cellWidth = width / (double)Math.Max(1, nx);
		double cellHeight = height / (double)Math.Max(1, ny);
		double x = bx * cellWidth;
		double y = by * cellHeight;
		double w = bx == nx - 1 ? width - x : cellWidth;
		double h = by == ny - 1 ? height - y : cellHeight;
		return new MarkInspRect(x, y, w, h);
	}

	private static bool Intersects(MarkInspRect a, MarkInspRect b)
	{
		return a.X < b.X + b.Width && a.X + a.Width > b.X && a.Y < b.Y + b.Height && a.Y + a.Height > b.Y;
	}

	/// <summary>按字符模板尺寸缩放采样，计算二值重叠率（IoU）。</summary>
	private static double ScaledMaskScore(MarkInspCharModel character, MarkInspBlob blob)
	{
		if (character.Mask.Length == 0 || blob.Mask.Length == 0)
		{
			return 0;
		}
		int tw = Math.Max(1, (int)Math.Round(character.Width));
		int th = Math.Max(1, (int)Math.Round(character.Height));
		int bw = blob.Width;
		int bh = blob.Height;
		int intersection = 0;
		int union = 0;
		for (int y = 0; y < th; y++)
		{
			int by = Math.Min(bh - 1, y * bh / th);
			for (int x = 0; x < tw; x++)
			{
				int bx = Math.Min(bw - 1, x * bw / tw);
				bool left = character.Mask[y * tw + x];
				bool right = blob.Mask[by * bw + bx];
				if (left && right)
				{
					intersection++;
				}
				if (left || right)
				{
					union++;
				}
			}
		}
		return union == 0 ? 0 : (double)intersection / union;
	}
}
