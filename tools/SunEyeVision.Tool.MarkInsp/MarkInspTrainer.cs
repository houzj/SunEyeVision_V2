using System;
using System.Collections.Generic;
using System.Linq;

namespace SunEyeVision.Tool.MarkInsp;

/// <summary>
/// 字符缺陷检测训练器：在训练 ROI 内按当前参数做归一化/二值化/字符分割，生成
/// <see cref="MarkInspModel"/>（参考图 + 字符二值/灰度模板 + 分块均值方差）。
///
/// 原厂训练面板把训练图像与命令写入模块参数（SetTrainImage / SetTrainRoiData / TrainCurImage /
/// CharExtract / ExactMatchTrain），模块 Cs 侧生成模型并回填 GetModelImage / GetMarkStatus
/// （证据：OCRStatisticsTrainPage.xaml.cs:1375-1429、422-560；OCRDefectPanel.xaml.cs:348-372）。
/// 本训练器是这些命令的托管实现；不依赖原厂 PatCreate 原生建模。
/// </summary>
public static class MarkInspTrainer
{
	public static MarkInspModel Build(MarkInspGrayImage image, MarkInspRect roi, MarkInspOptions options)
	{
		if (image == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		options ??= new MarkInspOptions();
		options.Validate();
		MarkInspRect actualRoi = MarkInspImage.CropRect(image, roi);
		MarkInspGrayImage crop = MarkInspImage.Crop(image, actualRoi);
		byte[] normalized = MarkInspImage.Normalize(crop.Pixels, options.NormlizeType,
			options.NormLeftPercent, options.NormRightPercent);
		MarkInspGrayImage work = new MarkInspGrayImage(crop.Width, crop.Height, normalized);
		bool[] binary = MarkInspImage.BinarizeGlobal(work, options.GrayThresh, options.MarkPolar);
		List<MarkInspBlob> blobs = Segment(work, binary, options);
		if (blobs.Count == 0)
		{
			throw new InvalidOperationException(
				$"字符缺陷检测训练失败：ROI 内没有满足字符筛选条件的连通域（面积≥{options.MarkAreaMin}，" +
				$"宽 {options.MarkWidthMin}..{options.MarkWidthMax}，高 {options.MarkHeighthMin}..{options.MarkHeighthMax}）");
		}
		MarkInspModel model = new MarkInspModel
		{
			Kind = MarkInspKind.Legacy,
			ImageWidth = image.Width,
			ImageHeight = image.Height,
			RoiX = actualRoi.X,
			RoiY = actualRoi.Y,
			RoiWidth = actualRoi.Width,
			RoiHeight = actualRoi.Height,
			RoiAngle = actualRoi.Angle,
			ReferenceWidth = work.Width,
			ReferenceHeight = work.Height,
			ReferenceGray = work.Pixels
		};
		(double mean, double std) = MarkInspImage.Stats(work, new MarkInspRect(0, 0, work.Width, work.Height));
		model.BaselineMean = mean;
		model.BaselineStd = std;
		BuildBlocks(model, work, options.BlockNumX, options.BlockNumY);
		foreach (MarkInspBlob blob in SortByLine(blobs))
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

	/// <summary>按原厂字符过滤（面积 + 宽高）分割；MarkMergeFlag 打开时按 WidthInc/HeightInc 合并相邻框。</summary>
	public static List<MarkInspBlob> Segment(MarkInspGrayImage work, bool[] binary, MarkInspOptions options)
	{
		List<MarkInspBlob> blobs = MarkInspImage.ConnectedComponents(work, binary, options.MarkAreaMin);
		blobs = blobs.Where(blob =>
			blob.Width >= options.MarkWidthMin && blob.Width <= options.MarkWidthMax &&
			blob.Height >= options.MarkHeighthMin && blob.Height <= options.MarkHeighthMax).ToList();
		if (options.MarkMergeFlag && blobs.Count > 1)
		{
			blobs = Merge(work, binary, blobs, options.WidthIncVal, options.HeightIncVal, options.MarkAreaMin);
		}
		return blobs;
	}

	private static List<MarkInspBlob> Merge(MarkInspGrayImage work, bool[] binary, List<MarkInspBlob> blobs, int incWidth, int incHeight, int minArea)
	{
		List<MarkInspBlob> current = new List<MarkInspBlob>(blobs);
		bool merged = true;
		while (merged)
		{
			merged = false;
			for (int i = 0; i < current.Count && !merged; i++)
			{
				for (int j = i + 1; j < current.Count && !merged; j++)
				{
					MarkInspBlob a = current[i];
					MarkInspBlob b = current[j];
					if (!Intersects(a, b, incWidth, incHeight))
					{
						continue;
					}
					int left = Math.Min(a.X, b.X);
					int top = Math.Min(a.Y, b.Y);
					int right = Math.Max(a.X + a.Width, b.X + b.Width);
					int bottom = Math.Max(a.Y + a.Height, b.Y + b.Height);
					MarkInspBlob union = MaskFromRect(work, binary, left, top, right - left, bottom - top, minArea);
					current.RemoveAt(j);
					current.RemoveAt(i);
					current.Insert(i, union);
					merged = true;
				}
			}
		}
		return current;
	}

	private static bool Intersects(MarkInspBlob a, MarkInspBlob b, int incWidth, int incHeight)
	{
		return a.X - incWidth < b.X + b.Width && a.X + a.Width + incWidth > b.X &&
			a.Y - incHeight < b.Y + b.Height && a.Y + a.Height + incHeight > b.Y;
	}

	private static MarkInspBlob MaskFromRect(MarkInspGrayImage work, bool[] binary, int x, int y, int width, int height, int minArea)
	{
		int left = Math.Max(0, x);
		int top = Math.Max(0, y);
		int right = Math.Min(work.Width, x + width);
		int bottom = Math.Min(work.Height, y + height);
		int w = Math.Max(1, right - left);
		int h = Math.Max(1, bottom - top);
		bool[] mask = new bool[w * h];
		byte[] gray = new byte[w * h];
		int area = 0;
		double sum = 0;
		double sumSq = 0;
		for (int yy = top; yy < bottom; yy++)
		{
			for (int xx = left; xx < right; xx++)
			{
				if (!binary[yy * work.Width + xx])
				{
					continue;
				}
				int index = (yy - top) * w + xx - left;
				mask[index] = true;
				byte value = work.Pixels[yy * work.Width + xx];
				gray[index] = value;
				area++;
				sum += value;
				sumSq += value * value;
			}
		}
		if (area < minArea)
		{
			area = Math.Max(area, minArea);
		}
		double mean = area == 0 ? 0 : sum / Math.Max(1, area);
		return new MarkInspBlob
		{
			X = left,
			Y = top,
			Width = w,
			Height = h,
			Area = area,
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

	private static void BuildBlocks(MarkInspModel model, MarkInspGrayImage work, int blockNumX, int blockNumY)
	{
		int nx = Math.Clamp(blockNumX, 1, 5);
		int ny = Math.Clamp(blockNumY, 1, 5);
		double cellWidth = work.Width / (double)nx;
		double cellHeight = work.Height / (double)ny;
		for (int by = 0; by < ny; by++)
		{
			for (int bx = 0; bx < nx; bx++)
			{
				double x = bx * cellWidth;
				double y = by * cellHeight;
				double w = bx == nx - 1 ? work.Width - x : cellWidth;
				double h = by == ny - 1 ? work.Height - y : cellHeight;
				(double mean, double std) = MarkInspImage.Stats(work, new MarkInspRect(x, y, w, h));
				model.Blocks.Add(new MarkInspBlockStat
				{
					X = x,
					Y = y,
					Width = w,
					Height = h,
					Mean = mean,
					StdDev = std
				});
			}
		}
	}
}
