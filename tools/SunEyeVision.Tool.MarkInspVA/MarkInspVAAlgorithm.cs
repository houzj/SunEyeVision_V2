using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Tool.MarkInsp;

namespace SunEyeVision.Tool.MarkInspVA;

/// <summary>
/// VA 字符缺陷检测算法（原厂 DefectDetection/IMVSMarkInspModuVA）。
///
/// 链路：ROI/掩膜/屏蔽区 → 局部均值-方差二值化（BinarizeScale/WinSize/HardThreshold/TextPolarity）→
/// 字符分割（SegmentMode 按行/词/字符，MinCharArea/MinCharWidth）→ 粗匹配（RoughMatch*）→
/// 精确匹配（ExactMatch*）→ 亮/暗阈值 + 方差尺度（Bright/DarkThreshold、Bright/DarkVarScale、FlawType）→
/// 缺陷连通域（BlobMinArea）→ 缺陷框/缺陷图。无模型显式抛错。
/// </summary>
public static class MarkInspVAAlgorithm
{
	public static MarkInspResult Run(MarkInspGrayImage image, MarkInspRect roi, MarkInspModel model, MarkInspVAOptions options,
		MarkInspGrayImage inputMask = null, IReadOnlyList<(int X, int Y, int Width, int Height)> blindAreas = null)
	{
		if (image == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		if (model == null)
		{
			throw new InvalidOperationException("VA 字符缺陷检测没有模型：请先在训练页创建字符模型（MarkInspModel 为空）");
		}
		if (model.Kind != MarkInspKind.VA)
		{
			throw new InvalidOperationException($"VA 字符缺陷检测模型变体不匹配：模型={model.Kind}，模块=VA");
		}
		options ??= new MarkInspVAOptions();
		options.Validate();
		if (model.Characters.Count == 0)
		{
			throw new InvalidOperationException("VA 字符缺陷检测模型没有字符模板：训练未完成或模型损坏");
		}

		MarkInspRect actualRoi = MarkInspImage.CropRect(image, roi);
		MarkInspGrayImage crop = MarkInspImage.Crop(image, actualRoi);
		MarkInspResult result = new MarkInspResult
		{
			Roi = actualRoi,
			MatchRect = actualRoi,
			MatchStatus = 1,
			MatchScore = 1
		};
		double roughThreshold = options.RoughMatchMatchThresholdFlag == 1
			? options.RoughMatchMatchThresholdHigh / 100d
			: options.RoughMatchMinScore;
		if (model.ReferenceGray != null && model.ReferenceGray.Length == model.ReferenceWidth * model.ReferenceHeight
			&& model.ReferenceWidth <= crop.Width && model.ReferenceHeight <= crop.Height)
		{
			MarkInspGrayImage reference = new MarkInspGrayImage(model.ReferenceWidth, model.ReferenceHeight, model.ReferenceGray);
			int radiusX = Math.Max(1, (int)Math.Round(Math.Max(2d, options.ExactMatchToleranceX)));
			int radiusY = Math.Max(1, (int)Math.Round(Math.Max(2d, options.ExactMatchToleranceY)));
			result.MatchScore = MarkInspImage.NccSearch(crop, reference, radiusX, radiusY, out int bestX, out int bestY);
			if (result.MatchScore < roughThreshold)
			{
				result.MatchStatus = 0;
			}
			else
			{
				result.MatchRect = new MarkInspRect(actualRoi.X + bestX, actualRoi.Y + bestY, reference.Width, reference.Height);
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
		bool[] binary = MarkInspVATrainer.Binarize(matchCrop, options);
		MarkInspVATrainer.ApplyMask(matchCrop, binary, inputMask, result.MatchRect, blindAreas);
		List<MarkInspBlob> blobs = MarkInspVATrainer.Segment(matchCrop, binary, options);
		List<MarkInspBlob> ordered = MarkInspVATrainer.SortByLine(blobs);
		bool[] used = new bool[ordered.Count];
		double exactThreshold = options.ExactMatchMatchThresholdFlag == 1
			? options.ExactMatchMatchThresholdHigh / 100d
			: options.ExactMatchMinScore;
		double tolerance = Math.Max(2d, Math.Max(options.EdgeTolerance, Math.Max(options.ExactMatchToleranceX, options.ExactMatchToleranceY)));
		List<int> status = new List<int>();
		List<MarkInspRect> markBoxes = new List<MarkInspRect>();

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
				double cx = result.MatchRect.X + ordered[i].X + ordered[i].Width / 2d;
				double cy = result.MatchRect.Y + ordered[i].Y + ordered[i].Height / 2d;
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
			if (bestIndex >= 0 && bestDistance <= tolerance)
			{
				used[bestIndex] = true;
				MarkInspBlob blob = ordered[bestIndex];
				box = new MarkInspRect(result.MatchRect.X + blob.X, result.MatchRect.Y + blob.Y, blob.Width, blob.Height);
				score = ScaledMaskScore(character, blob);
			}
			bool ok = bestIndex >= 0 && bestDistance <= tolerance && score >= exactThreshold;
			status.Add(ok ? 1 : 0);
			markBoxes.Add(box);
		}
		for (int i = 0; i < ordered.Count; i++)
		{
			if (used[i])
			{
				continue;
			}
			MarkInspBlob blob = ordered[i];
			status.Add(0);
			markBoxes.Add(new MarkInspRect(result.MatchRect.X + blob.X, result.MatchRect.Y + blob.Y, blob.Width, blob.Height));
		}

		// 缺陷判据：亮/暗阈值 + 方差尺度；FlawType 控制亮/暗/亮暗。
		bool[] defectMask = new bool[matchCrop.Width * matchCrop.Height];
		bool referenceUsable = model.ReferenceGray != null && model.ReferenceGray.Length == model.ReferenceWidth * model.ReferenceHeight
			&& model.ReferenceWidth == matchCrop.Width && model.ReferenceHeight == matchCrop.Height;
		if (referenceUsable)
		{
			for (int y = 0; y < matchCrop.Height; y++)
			{
				for (int x = 0; x < matchCrop.Width; x++)
				{
					int index = y * matchCrop.Width + x;
					int maskIndex = index;
					if (inputMask != null && maskIndex < inputMask.Pixels.Length && inputMask.Pixels[maskIndex] == 0)
					{
						continue;
					}
					double diff = matchCrop.Pixels[index] - model.ReferenceGray[index];
					double localStd = model.Blocks.Count > 0 ? model.Blocks[0].StdDev : model.BaselineStd;
					double brightDelta = Math.Max(options.BrightThreshold, options.BrightVarScale * localStd);
					double darkDelta = Math.Max(options.DarkThreshold, options.DarkVarScale * localStd);
					bool bright = diff > brightDelta && (options.FlawType == 1 || options.FlawType == 3);
					bool dark = diff < -darkDelta && (options.FlawType == 2 || options.FlawType == 3);
					defectMask[index] = bright || dark;
				}
			}
		}
		else
		{
			(double mean, double std) = MarkInspImage.Stats(matchCrop, new MarkInspRect(0, 0, matchCrop.Width, matchCrop.Height));
			double diff = mean - model.BaselineMean;
			double brightDelta = Math.Max(options.BrightThreshold, options.BrightVarScale * model.BaselineStd);
			double darkDelta = Math.Max(options.DarkThreshold, options.DarkVarScale * model.BaselineStd);
			bool bright = diff > brightDelta && (options.FlawType == 1 || options.FlawType == 3);
			bool dark = diff < -darkDelta && (options.FlawType == 2 || options.FlawType == 3);
			if (bright || dark)
			{
				for (int i = 0; i < defectMask.Length; i++)
				{
					defectMask[i] = true;
				}
			}
		}
		List<MarkInspBlob> defects = MarkInspImage.ConnectedComponents(matchCrop, defectMask, Math.Max(1, (int)Math.Round(options.BlobMinArea)));
		foreach (MarkInspBlob defect in defects)
		{
			result.FlawBoxes.Add(new MarkInspRect(result.MatchRect.X + defect.X, result.MatchRect.Y + defect.Y,
				defect.Width, defect.Height));
		}
		for (int i = 0; i < markBoxes.Count; i++)
		{
			if (status[i] == 1 && result.FlawBoxes.Any(flaw => Intersects(flaw, markBoxes[i])))
			{
				status[i] = 0;
			}
		}
		result.MarkStatus = status.ToArray();
		result.MarkBoxes.AddRange(markBoxes);
		result.FlawImage = new byte[image.Width * image.Height];
		int offsetX = (int)Math.Round(result.MatchRect.X);
		int offsetY = (int)Math.Round(result.MatchRect.Y);
		for (int y = 0; y < matchCrop.Height; y++)
		{
			int targetY = offsetY + y;
			if (targetY < 0 || targetY >= image.Height)
			{
				continue;
			}
			for (int x = 0; x < matchCrop.Width; x++)
			{
				int targetX = offsetX + x;
				if (targetX < 0 || targetX >= image.Width)
				{
					continue;
				}
				if (defectMask[y * matchCrop.Width + x])
				{
					result.FlawImage[targetY * image.Width + targetX] = 255;
				}
			}
		}
		result.FlawImageWidth = image.Width;
		result.FlawImageHeight = image.Height;
		return result;
	}

	private static bool Intersects(MarkInspRect a, MarkInspRect b)
	{
		return a.X < b.X + b.Width && a.X + a.Width > b.X && a.Y < b.Y + b.Height && a.Y + a.Height > b.Y;
	}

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
