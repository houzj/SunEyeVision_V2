using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Tool.MarkInsp;

namespace SunEyeVision.Tool.MarkInspVA;

/// <summary>
/// VA 字符缺陷检测训练器：局部二值化 + 字符分割（按行/词/字符）→ MarkInspModel（Kind=VA）。
/// 训练命令与旧版一致（SetTrainImage / SetTrainRoiData / TrainCurImage / CharExtract / ExactMatchTrain），
/// 证据：IMVSMarkInspModuVAControl/OCRStatisticsTrainPage.xaml.cs:615-981、OCRDefectPanel.xaml.cs:418-475。
/// </summary>
public static class MarkInspVATrainer
{
	public static MarkInspModel Build(MarkInspGrayImage image, MarkInspRect roi, MarkInspVAOptions options, MarkInspGrayImage inputMask = null,
		IReadOnlyList<(int X, int Y, int Width, int Height)> blindAreas = null)
	{
		if (image == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		options ??= new MarkInspVAOptions();
		options.Validate();
		MarkInspRect actualRoi = MarkInspImage.CropRect(image, roi);
		MarkInspGrayImage crop = MarkInspImage.Crop(image, actualRoi);
		bool[] binary = Binarize(crop, options);
		ApplyMask(crop, binary, inputMask, actualRoi, blindAreas);
		List<MarkInspBlob> blobs = Segment(crop, binary, options);
		if (blobs.Count == 0)
		{
			throw new InvalidOperationException(
				$"VA 字符缺陷检测训练失败：ROI 内没有满足条件的字符（面积≥{options.MinCharArea}，宽≥{options.MinCharWidth}）");
		}
		MarkInspModel model = new MarkInspModel
		{
			Kind = MarkInspKind.VA,
			ImageWidth = image.Width,
			ImageHeight = image.Height,
			RoiX = actualRoi.X,
			RoiY = actualRoi.Y,
			RoiWidth = actualRoi.Width,
			RoiHeight = actualRoi.Height,
			RoiAngle = actualRoi.Angle,
			ReferenceWidth = crop.Width,
			ReferenceHeight = crop.Height,
			ReferenceGray = crop.Pixels
		};
		(double mean, double std) = MarkInspImage.Stats(crop, new MarkInspRect(0, 0, crop.Width, crop.Height));
		model.BaselineMean = mean;
		model.BaselineStd = std;
		model.Blocks.Add(new MarkInspBlockStat
		{
			X = 0,
			Y = 0,
			Width = crop.Width,
			Height = crop.Height,
			Mean = mean,
			StdDev = std
		});
		foreach (MarkInspBlob blob in MarkInspVATrainer.SortByLine(blobs))
		{
			model.Characters.Add(new MarkInspCharModel
			{
				CenterX = blob.X + blob.Width / 2d,
				CenterY = blob.Y + blob.Height / 2d,
				Width = blob.Width,
				Height = blob.Height,
				Mean = blob.Mean,
				StdDev = blob.StdDev,
				Area = blob.Area,
				Mask = blob.Mask,
				Gray = blob.Gray
			});
		}
		return model;
	}

	public static bool[] Binarize(MarkInspGrayImage crop, MarkInspVAOptions options)
	{
		int polarity = options.TextPolarity == 1 ? 1 : 0;
		return MarkInspImage.BinarizeLocal(crop, options.BinarizeWinSize, options.BinarizeScale, polarity, options.HardThreshold);
	}

	public static List<MarkInspBlob> Segment(MarkInspGrayImage crop, bool[] binary, MarkInspVAOptions options)
	{
		List<MarkInspBlob> blobs = MarkInspImage.ConnectedComponents(crop, binary, Math.Max(1, options.MinCharArea));
		blobs = blobs.Where(blob => blob.Width >= options.MinCharWidth).ToList();
		switch (options.SegmentMode)
		{
			case 0:
				blobs = MergeLines(crop, binary, blobs, options);
				break;
			case 1:
				blobs = MergeWords(crop, binary, blobs, options);
				break;
			case 2:
				break;
			default:
				throw new NotSupportedException($"VA 字符缺陷检测 SegmentMode={options.SegmentMode} 不受支持");
		}
		return blobs;
	}

	private static List<MarkInspBlob> MergeLines(MarkInspGrayImage crop, bool[] binary, List<MarkInspBlob> blobs, MarkInspVAOptions options)
	{
		List<List<MarkInspBlob>> lines = new List<List<MarkInspBlob>>();
		foreach (MarkInspBlob blob in blobs.OrderBy(b => b.Y + b.Height / 2d))
		{
			double cy = blob.Y + blob.Height / 2d;
			List<MarkInspBlob> line = lines.FirstOrDefault(l =>
			{
				double lc = l.Average(b => b.Y + b.Height / 2d);
				double lh = l.Average(b => (double)b.Height);
				return Math.Abs(lc - cy) <= Math.Max(4d, lh / 2d);
			});
			if (line == null)
			{
				line = new List<MarkInspBlob>();
				lines.Add(line);
			}
			line.Add(blob);
		}
		List<MarkInspBlob> result = new List<MarkInspBlob>();
		foreach (List<MarkInspBlob> line in lines)
		{
			result.Add(Merge(crop, binary, line, options));
		}
		return result;
	}

	private static List<MarkInspBlob> MergeWords(MarkInspGrayImage crop, bool[] binary, List<MarkInspBlob> blobs, MarkInspVAOptions options)
	{
		List<MarkInspBlob> ordered = MarkInspVATrainer.SortByLine(blobs);
		List<MarkInspBlob> result = new List<MarkInspBlob>();
		List<MarkInspBlob> current = new List<MarkInspBlob>();
		double previousRight = double.NegativeInfinity;
		foreach (MarkInspBlob blob in ordered)
		{
			double gap = blob.X - previousRight;
			double threshold = Math.Max(4d, blob.Height * 0.8);
			if (current.Count > 0 && gap > threshold)
			{
				result.Add(Merge(crop, binary, current, options));
				current = new List<MarkInspBlob>();
			}
			current.Add(blob);
			previousRight = blob.X + blob.Width;
		}
		if (current.Count > 0)
		{
			result.Add(Merge(crop, binary, current, options));
		}
		return result;
	}

	private static MarkInspBlob Merge(MarkInspGrayImage crop, bool[] binary, List<MarkInspBlob> group, MarkInspVAOptions options)
	{
		if (group.Count == 1)
		{
			return group[0];
		}
		int left = group.Min(b => b.X);
		int top = group.Min(b => b.Y);
		int right = group.Max(b => b.X + b.Width);
		int bottom = group.Max(b => b.Y + b.Height);
		int width = Math.Max(1, right - left);
		int height = Math.Max(1, bottom - top);
		bool[] mask = new bool[width * height];
		byte[] gray = new byte[width * height];
		int area = 0;
		double sum = 0;
		double sumSq = 0;
		for (int y = top; y < bottom; y++)
		{
			for (int x = left; x < right; x++)
			{
				if (!binary[y * crop.Width + x])
				{
					continue;
				}
				int index = (y - top) * width + x - left;
				mask[index] = true;
				byte value = crop.Pixels[y * crop.Width + x];
				gray[index] = value;
				area++;
				sum += value;
				sumSq += value * value;
			}
		}
		double mean = area == 0 ? 0 : sum / area;
		return new MarkInspBlob
		{
			X = left,
			Y = top,
			Width = width,
			Height = height,
			Area = Math.Max(area, Math.Max(1, options.MinCharArea)),
			Mean = mean,
			StdDev = Math.Sqrt(Math.Max(0, sumSq / Math.Max(1, area) - mean * mean)),
			Mask = mask,
			Gray = gray
		};
	}

	public static List<MarkInspBlob> SortByLine(List<MarkInspBlob> blobs)
	{
		List<MarkInspBlob> sorted = blobs.OrderBy(b => b.Y + b.Height / 2d).ThenBy(b => b.X).ToList();
		List<List<MarkInspBlob>> lines = new List<List<MarkInspBlob>>();
		foreach (MarkInspBlob blob in sorted)
		{
			double centerY = blob.Y + blob.Height / 2d;
			List<MarkInspBlob> line = lines.FirstOrDefault(candidate =>
			{
				double lineCenter = candidate.Average(b => b.Y + b.Height / 2d);
				double lineHeight = candidate.Average(b => (double)b.Height);
				return Math.Abs(lineCenter - centerY) <= Math.Max(4d, lineHeight / 2d);
			});
			if (line == null)
			{
				line = new List<MarkInspBlob>();
				lines.Add(line);
			}
			line.Add(blob);
		}
		List<MarkInspBlob> result = new List<MarkInspBlob>();
		foreach (List<MarkInspBlob> line in lines.OrderBy(l => l.Average(b => b.Y + b.Height / 2d)))
		{
			result.AddRange(line.OrderBy(b => b.X));
		}
		return result;
	}

	public static void ApplyMask(MarkInspGrayImage crop, bool[] binary, MarkInspGrayImage inputMask, MarkInspRect actualRoi,
		IReadOnlyList<(int X, int Y, int Width, int Height)> blindAreas)
	{
		if (inputMask != null)
		{
			if (inputMask.Width != crop.Width || inputMask.Height != crop.Height)
			{
				throw new NotSupportedException(
					$"VA 字符缺陷检测输入掩膜尺寸 {inputMask.Width}x{inputMask.Height} 与训练 ROI {crop.Width}x{crop.Height} 不一致");
			}
			for (int i = 0; i < binary.Length; i++)
			{
				if (inputMask.Pixels[i] == 0)
				{
					binary[i] = false;
				}
			}
		}
		if (blindAreas != null)
		{
			MarkInspImage.RemoveMask(binary, crop.Width, blindAreas);
		}
	}
}
