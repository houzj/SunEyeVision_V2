using System;
using System.Collections.Generic;
using System.Linq;

namespace SunEyeVision.Tool.MarkInsp;

/// <summary>字符缺陷检测使用的灰度图（逐行、MONO8）。</summary>
public sealed class MarkInspGrayImage
{
	public int Width { get; }

	public int Height { get; }

	public byte[] Pixels { get; }

	public MarkInspGrayImage(int width, int height, byte[] pixels)
	{
		if (width <= 0 || height <= 0)
		{
			throw new ArgumentOutOfRangeException(nameof(width), $"图像尺寸非法：{width}x{height}");
		}
		if (pixels == null || pixels.Length < width * height)
		{
			throw new ArgumentException($"灰度缓冲不足：需要 {width * height}，实际 {pixels?.Length ?? 0}", nameof(pixels));
		}
		Width = width;
		Height = height;
		Pixels = pixels;
	}

	public byte this[int x, int y] => Pixels[y * Width + x];
}

public readonly struct MarkInspRect
{
	public MarkInspRect(double x, double y, double width, double height, double angle = 0)
	{
		X = x;
		Y = y;
		Width = width;
		Height = height;
		Angle = angle;
	}

	public double X { get; }

	public double Y { get; }

	public double Width { get; }

	public double Height { get; }

	public double Angle { get; }

	public double CenterX => X + Width / 2d;

	public double CenterY => Y + Height / 2d;
}

public sealed class MarkInspBlob
{
	public int X { get; set; }

	public int Y { get; set; }

	public int Width { get; set; }

	public int Height { get; set; }

	public int Area { get; set; }

	public double Mean { get; set; }

	public double StdDev { get; set; }

	public bool[] Mask { get; set; } = Array.Empty<bool>();

	public byte[] Gray { get; set; } = Array.Empty<byte>();

	public MarkInspRect ToRect() => new MarkInspRect(X, Y, Width, Height);
}

/// <summary>
/// 字符缺陷检测的纯托管图像算子：裁剪 / 归一化 / 全局与局部二值化 / 连通域 / NCC 粗定位 / 二值 IoU。
/// 只消费 MarkInspGrayImage，不依赖 HALCON / WPF / 宿主。
/// </summary>
public static class MarkInspImage
{
	public static MarkInspGrayImage FromBuffer(int width, int height, byte[] buffer)
	{
		if (buffer == null || buffer.Length < width * height)
		{
			throw new InvalidOperationException($"灰度图像缓冲不足：{width}x{height} 需要 {width * height}，实际 {buffer?.Length ?? 0}");
		}
		byte[] pixels = buffer.Length == width * height ? buffer : buffer.Take(width * height).ToArray();
		return new MarkInspGrayImage(width, height, pixels);
	}

	/// <summary>按 ROI 裁剪；ROI 为空或越界时夹到图像内，裁剪结果至少 1×1。</summary>
	public static MarkInspGrayImage Crop(MarkInspGrayImage image, MarkInspRect roi)
	{
		int left = (int)Math.Round(roi.Width > 0 ? roi.X : 0);
		int top = (int)Math.Round(roi.Height > 0 ? roi.Y : 0);
		int width = (int)Math.Round(roi.Width > 0 ? roi.Width : image.Width);
		int height = (int)Math.Round(roi.Height > 0 ? roi.Height : image.Height);
		left = Math.Clamp(left, 0, image.Width - 1);
		top = Math.Clamp(top, 0, image.Height - 1);
		width = Math.Clamp(width, 1, image.Width - left);
		height = Math.Clamp(height, 1, image.Height - top);
		byte[] pixels = new byte[width * height];
		for (int y = 0; y < height; y++)
		{
			Array.Copy(image.Pixels, (top + y) * image.Width + left, pixels, y * width, width);
		}
		return new MarkInspGrayImage(width, height, pixels);
	}

	/// <summary>裁剪并返回实际生效的整型 ROI。</summary>
	public static MarkInspRect CropRect(MarkInspGrayImage image, MarkInspRect roi)
	{
		MarkInspGrayImage cropped = Crop(image, roi);
		int left = (int)Math.Round(roi.Width > 0 ? roi.X : 0);
		int top = (int)Math.Round(roi.Height > 0 ? roi.Y : 0);
		left = Math.Clamp(left, 0, image.Width - 1);
		top = Math.Clamp(top, 0, image.Height - 1);
		return new MarkInspRect(left, top, cropped.Width, cropped.Height, roi.Angle);
	}

	/// <summary>旧版归一化：0 不处理 / 1 直方图均衡 / 2 直方图归一化 / 3 均值标准差归一化。</summary>
	public static byte[] Normalize(byte[] pixels, int type, double leftPercent, double rightPercent)
	{
		switch (type)
		{
			case 0:
				return pixels;
			case 1:
				return HistogramEqualize(pixels);
			case 2:
				return HistogramNormalize(pixels, leftPercent, rightPercent);
			case 3:
				return StdDevNormalize(pixels);
			default:
				throw new NotSupportedException($"字符缺陷检测归一化类型 {type} 不在 0..3（NormlizeType）");
		}
	}

	public static byte[] HistogramEqualize(byte[] pixels)
	{
		int[] histogram = new int[256];
		foreach (byte value in pixels)
		{
			histogram[value]++;
		}
		int total = pixels.Length;
		int[] mapping = new int[256];
		long sum = 0;
		for (int i = 0; i < 256; i++)
		{
			sum += histogram[i];
			mapping[i] = (int)Math.Round(sum * 255d / total);
		}
		byte[] output = new byte[total];
		for (int i = 0; i < total; i++)
		{
			output[i] = (byte)mapping[pixels[i]];
		}
		return output;
	}

	public static byte[] HistogramNormalize(byte[] pixels, double leftPercent, double rightPercent)
	{
		int[] histogram = new int[256];
		foreach (byte value in pixels)
		{
			histogram[value]++;
		}
		double leftRatio = Math.Clamp(leftPercent, 0d, 0.5d);
		double rightRatio = Math.Clamp(rightPercent, 0d, 0.5d);
		int leftCount = (int)(pixels.Length * leftRatio);
		int rightCount = (int)(pixels.Length * rightRatio);
		int low = 0;
		int high = 255;
		int accumulated = 0;
		for (int i = 0; i < 256; i++)
		{
			accumulated += histogram[i];
			if (accumulated > leftCount)
			{
				low = i;
				break;
			}
		}
		accumulated = 0;
		for (int i = 255; i >= 0; i--)
		{
			accumulated += histogram[i];
			if (accumulated > rightCount)
			{
				high = i;
				break;
			}
		}
		if (high <= low)
		{
			return pixels;
		}
		double scale = 255d / (high - low);
		byte[] output = new byte[pixels.Length];
		for (int i = 0; i < pixels.Length; i++)
		{
			output[i] = (byte)Math.Clamp((pixels[i] - low) * scale, 0d, 255d);
		}
		return output;
	}

	public static byte[] StdDevNormalize(byte[] pixels)
	{
		double mean = 0;
		foreach (byte value in pixels)
		{
			mean += value;
		}
		mean /= pixels.Length;
		double variance = 0;
		foreach (byte value in pixels)
		{
			double diff = value - mean;
			variance += diff * diff;
		}
		double std = Math.Sqrt(variance / pixels.Length);
		if (std < 1e-6)
		{
			return pixels;
		}
		byte[] output = new byte[pixels.Length];
		for (int i = 0; i < pixels.Length; i++)
		{
			output[i] = (byte)Math.Clamp((pixels[i] - mean) * 50d / std + 128d, 0d, 255d);
		}
		return output;
	}

	/// <summary>全局阈值二值化。polarity：1 亮前景（&gt; threshold），2 暗前景（&lt; threshold）。</summary>
	public static bool[] BinarizeGlobal(MarkInspGrayImage image, int threshold, int polarity)
	{
		bool[] mask = new bool[image.Pixels.Length];
		for (int i = 0; i < image.Pixels.Length; i++)
		{
			mask[i] = polarity == 1 ? image.Pixels[i] > threshold : image.Pixels[i] < threshold;
		}
		return mask;
	}

	/// <summary>
	/// 局部均值/方差二值化（VA）。polarity 0 暗前景（mean - scale·std），1 亮前景（mean + scale·std）；
	/// 局部方差不足时退回 <paramref name="hardThreshold"/> 全局阈值。
	/// 依据：BinarizeScale=0.4、BinarizeWinSize=15、HardThreshold=128（IMVSMarkInspModuVAAlgorithm.xml:11-29），
	/// TextPolarity 0/1（IMVSMarkInspModuVAAlgorithmTab.xml:267-286）。
	/// </summary>
	public static bool[] BinarizeLocal(MarkInspGrayImage image, int window, double scale, int polarity, int hardThreshold)
	{
		int width = image.Width;
		int height = image.Height;
		int win = Math.Clamp(window, 3, 51);
		if (win % 2 == 0)
		{
			win++;
		}
		double[] sum = new double[(width + 1) * (height + 1)];
		double[] sumSq = new double[sum.Length];
		for (int y = 0; y < height; y++)
		{
			double rowSum = 0;
			double rowSq = 0;
			for (int x = 0; x < width; x++)
			{
				double value = image.Pixels[y * width + x];
				rowSum += value;
				rowSq += value * value;
				int index = (y + 1) * (width + 1) + x + 1;
				sum[index] = sum[y * (width + 1) + x + 1] + rowSum;
				sumSq[index] = sumSq[y * (width + 1) + x + 1] + rowSq;
			}
		}
		int radius = win / 2;
		bool[] mask = new bool[image.Pixels.Length];
		for (int y = 0; y < height; y++)
		{
			int y0 = Math.Max(0, y - radius);
			int y1 = Math.Min(height - 1, y + radius);
			for (int x = 0; x < width; x++)
			{
				int x0 = Math.Max(0, x - radius);
				int x1 = Math.Min(width - 1, x + radius);
				double area = (x1 - x0 + 1) * (y1 - y0 + 1);
				double s = BoxSum(sum, width, x0, y0, x1, y1);
				double sq = BoxSum(sumSq, width, x0, y0, x1, y1);
				double mean = s / area;
				double variance = Math.Max(0, sq / area - mean * mean);
				double std = Math.Sqrt(variance);
				double threshold = std < 0.5
					? hardThreshold
					: (polarity == 1 ? mean + scale * std : mean - scale * std);
				double value = image.Pixels[y * width + x];
				mask[y * width + x] = polarity == 1 ? value > threshold : value < threshold;
			}
		}
		return mask;
	}

	private static double BoxSum(double[] integral, int width, int x0, int y0, int x1, int y1)
	{
		int stride = width + 1;
		return integral[(y1 + 1) * stride + x1 + 1]
			- integral[y0 * stride + x1 + 1]
			- integral[(y1 + 1) * stride + x0]
			+ integral[y0 * stride + x0];
	}

	public static void RemoveMask(bool[] mask, int width, IReadOnlyList<(int X, int Y, int Width, int Height)> blindAreas)
	{
		if (blindAreas == null || blindAreas.Count == 0)
		{
			return;
		}
		int height = mask.Length / width;
		foreach ((int x, int y, int w, int h) in blindAreas)
		{
			for (int yy = Math.Max(0, y); yy < Math.Min(height, y + h); yy++)
			{
				for (int xx = Math.Max(0, x); xx < Math.Min(width, x + w); xx++)
				{
					mask[yy * width + xx] = false;
				}
			}
		}
	}

	/// <summary>8 邻域连通域。返回按面积降序的 Blob；mask 为整幅 ROI 的布尔图。</summary>
	public static List<MarkInspBlob> ConnectedComponents(MarkInspGrayImage image, bool[] mask, int minArea, int maxArea = int.MaxValue)
	{
		int width = image.Width;
		int height = image.Height;
		bool[] visited = new bool[mask.Length];
		List<MarkInspBlob> blobs = new List<MarkInspBlob>();
		int[] stack = new int[mask.Length];
		for (int start = 0; start < mask.Length; start++)
		{
			if (!mask[start] || visited[start])
			{
				continue;
			}
			int top = 0;
			stack[top++] = start;
			visited[start] = true;
			int minX = width;
			int minY = height;
			int maxX = -1;
			int maxY = -1;
			int area = 0;
			double sum = 0;
			double sumSq = 0;
			List<int> points = new List<int>();
			while (top > 0)
			{
				int index = stack[--top];
				int x = index % width;
				int y = index / width;
				area++;
				points.Add(index);
				minX = Math.Min(minX, x);
				minY = Math.Min(minY, y);
				maxX = Math.Max(maxX, x);
				maxY = Math.Max(maxY, y);
				double value = image.Pixels[index];
				sum += value;
				sumSq += value * value;
				for (int dy = -1; dy <= 1; dy++)
				{
					int ny = y + dy;
					if (ny < 0 || ny >= height)
					{
						continue;
					}
					for (int dx = -1; dx <= 1; dx++)
					{
						if (dx == 0 && dy == 0)
						{
							continue;
						}
						int nx = x + dx;
						if (nx < 0 || nx >= width)
						{
							continue;
						}
						int next = ny * width + nx;
						if (mask[next] && !visited[next])
						{
							visited[next] = true;
							stack[top++] = next;
						}
					}
				}
			}
			if (area < minArea || area > maxArea)
			{
				continue;
			}
			int bw = maxX - minX + 1;
			int bh = maxY - minY + 1;
			bool[] blobMask = new bool[bw * bh];
			byte[] gray = new byte[bw * bh];
			foreach (int index in points)
			{
				int x = index % width - minX;
				int y = index / width - minY;
				blobMask[y * bw + x] = true;
				gray[y * bw + x] = image.Pixels[index];
			}
			double mean = sum / area;
			double std = Math.Sqrt(Math.Max(0, sumSq / area - mean * mean));
			blobs.Add(new MarkInspBlob
			{
				X = minX,
				Y = minY,
				Width = bw,
				Height = bh,
				Area = area,
				Mean = mean,
				StdDev = std,
				Mask = blobMask,
				Gray = gray
			});
		}
		blobs.Sort((a, b) => b.Area.CompareTo(a.Area));
		return blobs;
	}

	/// <summary>灰度均值/标准差（整幅或指定像素集合）。</summary>
	public static (double Mean, double StdDev) Stats(MarkInspGrayImage image, MarkInspRect rect)
	{
		int left = Math.Clamp((int)Math.Round(rect.X), 0, image.Width - 1);
		int top = Math.Clamp((int)Math.Round(rect.Y), 0, image.Height - 1);
		int right = Math.Clamp((int)Math.Round(rect.X + rect.Width), left + 1, image.Width);
		int bottom = Math.Clamp((int)Math.Round(rect.Y + rect.Height), top + 1, image.Height);
		double sum = 0;
		double sumSq = 0;
		int count = 0;
		for (int y = top; y < bottom; y++)
		{
			for (int x = left; x < right; x++)
			{
				double value = image.Pixels[y * image.Width + x];
				sum += value;
				sumSq += value * value;
				count++;
			}
		}
		double mean = sum / count;
		return (mean, Math.Sqrt(Math.Max(0, sumSq / count - mean * mean)));
	}

	/// <summary>在搜索窗口内按归一化互相关定位模板；返回匹配得分（-1..1）。</summary>
	public static double NccSearch(MarkInspGrayImage search, MarkInspGrayImage templateImage, int searchRadiusX, int searchRadiusY, out int bestX, out int bestY)
	{
		bestX = 0;
		bestY = 0;
		int tw = templateImage.Width;
		int th = templateImage.Height;
		if (tw > search.Width || th > search.Height)
		{
			return -1;
		}
		int centerX = (search.Width - tw) / 2;
		int centerY = (search.Height - th) / 2;
		double templateMean = Mean(templateImage.Pixels);
		double templateStd = Std(templateImage.Pixels, templateMean);
		if (templateStd < 1e-6)
		{
			return -1;
		}
		double best = double.NegativeInfinity;
		int maxDx = Math.Min(searchRadiusX, Math.Max(0, search.Width - tw) / 2);
		int maxDy = Math.Min(searchRadiusY, Math.Max(0, search.Height - th) / 2);
		for (int dy = -maxDy; dy <= maxDy; dy++)
		{
			for (int dx = -maxDx; dx <= maxDx; dx++)
			{
				int ox = centerX + dx;
				int oy = centerY + dy;
				if (ox < 0 || oy < 0 || ox + tw > search.Width || oy + th > search.Height)
				{
					continue;
				}
				double sum = 0;
				double sumSq = 0;
				double cross = 0;
				for (int y = 0; y < th; y++)
				{
					for (int x = 0; x < tw; x++)
					{
						double a = search.Pixels[(oy + y) * search.Width + ox + x];
						double b = templateImage.Pixels[y * tw + x] - templateMean;
						sum += a;
						sumSq += a * a;
						cross += a * b;
					}
				}
				int count = tw * th;
				double mean = sum / count;
				double variance = sumSq / count - mean * mean;
				if (variance <= 1e-6)
				{
					continue;
				}
				double score = cross / (count * Math.Sqrt(variance) * templateStd);
				if (score > best)
				{
					best = score;
					bestX = ox;
					bestY = oy;
				}
			}
		}
		return best;
	}

	public static double Iou(bool[] a, bool[] b, int width, int height, int shiftX, int shiftY)
	{
		int intersection = 0;
		int union = 0;
		for (int y = 0; y < height; y++)
		{
			int by = y + shiftY;
			if (by < 0 || by >= height)
			{
				continue;
			}
			for (int x = 0; x < width; x++)
			{
				bool left = a[y * width + x];
				int bx = x + shiftX;
				bool right = bx >= 0 && bx < width && b[by * width + bx];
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

	/// <summary>自动阈值（Otsu），供 ExactThresholdFlag=Auto 与低对比退回使用。</summary>
	public static int Otsu(byte[] pixels)
	{
		int[] histogram = new int[256];
		foreach (byte value in pixels)
		{
			histogram[value]++;
		}
		int total = pixels.Length;
		double sumAll = 0;
		for (int i = 0; i < 256; i++)
		{
			sumAll += i * histogram[i];
		}
		double sumBackground = 0;
		int weightBackground = 0;
		double bestVariance = -1;
		int bestThreshold = 127;
		for (int t = 0; t < 256; t++)
		{
			weightBackground += histogram[t];
			if (weightBackground == 0)
			{
				continue;
			}
			int weightForeground = total - weightBackground;
			if (weightForeground == 0)
			{
				break;
			}
			sumBackground += t * histogram[t];
			double meanBackground = sumBackground / weightBackground;
			double meanForeground = (sumAll - sumBackground) / weightForeground;
			double variance = (double)weightBackground * weightForeground * (meanBackground - meanForeground) * (meanBackground - meanForeground);
			if (variance > bestVariance)
			{
				bestVariance = variance;
				bestThreshold = t;
			}
		}
		return bestThreshold;
	}

	public static double Mean(byte[] pixels)
	{
		double sum = 0;
		foreach (byte value in pixels)
		{
			sum += value;
		}
		return pixels.Length == 0 ? 0 : sum / pixels.Length;
	}

	public static double Std(byte[] pixels, double mean)
	{
		double sum = 0;
		foreach (byte value in pixels)
		{
			double diff = value - mean;
			sum += diff * diff;
		}
		return pixels.Length == 0 ? 0 : Math.Sqrt(sum / pixels.Length);
	}

	/// <summary>把二值缺陷掩膜转成 MONO8 图像（缺陷 255，背景 0）。</summary>
	public static byte[] ToGrayMask(bool[] mask)
	{
		byte[] pixels = new byte[mask.Length];
		for (int i = 0; i < mask.Length; i++)
		{
			pixels[i] = mask[i] ? (byte)255 : (byte)0;
		}
		return pixels;
	}
}
