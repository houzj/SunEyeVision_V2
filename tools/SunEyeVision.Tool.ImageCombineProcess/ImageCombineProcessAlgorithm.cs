using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ImageCombineProcess;

/// <summary>检测区域（像素坐标；角度按原厂口径顺时针为正，与参数页绘制同套）。</summary>
internal readonly struct CombineRoi
{
	public double CenterX { get; init; }
	public double CenterY { get; init; }
	public double Width { get; init; }
	public double Height { get; init; }
	public double AngleDeg { get; init; }

	public bool IsFullImage => Width <= 0 || Height <= 0;
}

/// <summary>二值化段参数（索引 0x070501-0x07050D，声明缺项用 AlgorithmTab CurValue 默认）。</summary>
internal sealed class BinarySegOptions
{
	public int BinaryType;       // 1 硬阈值 2 均值 3 高斯 4 OTSU（Tab 枚举顺序）
	public int CompareType;      // 0 >= 1 <= 2 == 3 !=
	public double LowThreshold;
	public double HighThreshold;
	public double ThresholdOffset;
	public int KernelWidth;
	public int KernelHeight;
	public int GaussKernelSize;
	public double GaussSigma;
}

/// <summary>形态学段参数（0x070101-0x070105）。</summary>
internal sealed class MorphSegOptions
{
	public int MorphType;     // 1 膨胀 2 腐蚀 3 开 4 闭
	public int MorphShape;    // 0 矩形 1 椭圆 2 十字
	public int Iterations;
	public int KernelWidth;
	public int KernelHeight;
}

/// <summary>滤波段参数（0x070401-0x070407，边缘低=0x070407、高=0x070406）。</summary>
internal sealed class FilterSegOptions
{
	public int FilterType;       // 1 高斯 2 中值 3 均值 4 取反 5 边缘提取
	public int KernelWidth;
	public int KernelHeight;
	public int GaussKernelSize;
	public int EdgeLow;
	public int EdgeHigh;
}

/// <summary>增强段参数（0x070001-0x070005、0x070011-0x070012）。</summary>
internal sealed class EnhanceSegOptions
{
	public int EnhanceType;        // 1 锐化 2 对比度 3 Gamma 4 亮度
	public int SharpenStrength;    // 100 = 系数 1
	public int SharpenKernelSize;
	public int ContrastFactor;     // 100 = 不调节
	public double Gamma;
	public int BrightGain;         // 0~100，0 = 不变
	public int BrightOffset;       // -255~255
}

/// <summary>阴影校正段参数（0x07000C-0x070010）。</summary>
internal sealed class ShadeSegOptions
{
	public int Ratio;      // 1~50
	public int Gain;       // 0~100
	public int Offset;     // 0~255
	public int Noise;      // 0~255
	public int Direction;  // 1 X 2 Y 3 XY
}

/// <summary>
/// 图像组合算法（原厂 ImageProcessing/IMVSImageCombineProcessModu）。
///
/// 五类子处理的参数语义与对应单工具完全同源（同一套原厂参数名/枚举顺序，
/// AlgorithmTab ImageProcessCategory 全表取证）；HALCON/C# 链路与各单工具一致。
/// 区域口径：检测区域 = ROI（四角按「顺时针为正」图像坐标，与显示同套，不依赖 HALCON 角度方向）
/// − 屏蔽区（按手册「模块运行时不检测 ROI 区域中的屏蔽区域」）。
/// 差异清单（推断项，非原厂源码断言）：
/// 1) 检测区域外像素：二值化段输出 0（组合 Tab 无 NonROIPrcType 参数）；灰度段保持输入值；
/// 2) 形态学/增强/阴影校正按全帧计算后按区域掩膜回写（区域外不变）。
/// </summary>
internal static class ImageCombineProcessAlgorithm
{
	public const uint Mono8PixelFormat = 17301505u;

	/// <summary>
	/// 建立检测区域（HALCON region）：ROI ∩ 输入掩膜 − 屏蔽区；返回 null 表示整幅图。
	/// 四角按图像坐标「顺时针为正」算出（轮廓匹配已验证的同套口径）。
	/// </summary>
	public static HObject BuildDetectRegion(int width, int height, CombineRoi roi,
		List<List<(double X, double Y)>> blindPolygons, ImageData inputMask)
	{
		HObject region;
		if (roi.IsFullImage)
		{
			HOperatorSet.GenRectangle1(out region, 0, 0, height - 1, width - 1);
		}
		else
		{
			double rad = roi.AngleDeg * Math.PI / 180.0;
			double cos = Math.Cos(rad);
			double sin = Math.Sin(rad);
			double halfWidth = roi.Width / 2.0;
			double halfHeight = roi.Height / 2.0;
			double[] dx = { -halfWidth, halfWidth, halfWidth, -halfWidth };
			double[] dy = { -halfHeight, -halfHeight, halfHeight, halfHeight };
			double[] rows = new double[4];
			double[] columns = new double[4];
			for (int i = 0; i < 4; i++)
			{
				columns[i] = roi.CenterX + dx[i] * cos - dy[i] * sin;
				rows[i] = roi.CenterY + dx[i] * sin + dy[i] * cos;
			}
			HOperatorSet.GenRegionPolygonFilled(out region, new HTuple(rows), new HTuple(columns));
		}

		try
		{
			if (inputMask?.ImageBuffer != null)
			{
				HObject maskImage = ToHImage(inputMask);
				try
				{
					HOperatorSet.Threshold(maskImage, out HObject maskRegion, 1, 255);
					try
					{
						HOperatorSet.Intersection(region, maskRegion, out HObject clipped);
						region.Dispose();
						region = clipped;
					}
					finally
					{
						maskRegion.Dispose();
					}
				}
				finally
				{
					maskImage.Dispose();
				}
			}

			foreach (List<(double X, double Y)> polygon in blindPolygons)
			{
				if (polygon.Count < 3)
				{
					continue;
				}
				double[] rows = new double[polygon.Count];
				double[] columns = new double[polygon.Count];
				for (int i = 0; i < polygon.Count; i++)
				{
					rows[i] = polygon[i].Y;
					columns[i] = polygon[i].X;
				}
				HOperatorSet.GenRegionPolygonFilled(out HObject blindRegion, new HTuple(rows), new HTuple(columns));
				try
				{
					HOperatorSet.Difference(region, blindRegion, out HObject remain);
					region.Dispose();
					region = remain;
				}
				finally
				{
					blindRegion.Dispose();
				}
			}

			bool isFull = roi.IsFullImage && blindPolygons.Count == 0 && inputMask?.ImageBuffer == null;
			if (isFull)
			{
				return null; // region 由 finally 释放，不重复释放
			}
			HOperatorSet.CopyObj(region, out HObject copy, 1, -1);
			return copy;
		}
		finally
		{
			region.Dispose();
		}
	}

	/// <summary>把区域栅格化成掩膜字节（255 = 区域内），供缓冲类子处理回写用。</summary>
	public static byte[] MaskFromRegion(HObject region, int width, int height)
	{
		HOperatorSet.GenImageConst(out HObject canvas, "byte", width, height);
		try
		{
			HOperatorSet.PaintRegion(region, canvas, out HObject painted, 255, "fill");
			try
			{
				HOperatorSet.GetImagePointer1(painted, out HTuple pointer, out HTuple _, out HTuple w, out HTuple h);
				byte[] mask = new byte[w.I * h.I];
				Marshal.Copy(new IntPtr(pointer.L), mask, 0, mask.Length);
				return mask;
			}
			finally
			{
				painted.Dispose();
			}
		}
		finally
		{
			canvas.Dispose();
		}
	}

	/// <summary>输出掩膜：检测区域 − 屏蔽区 的二值图（手册「输出掩膜」）；region 为 null 表示整幅图。</summary>
	public static ImageData BuildOutputMask(HObject region, int width, int height)
	{
		HOperatorSet.GenImageConst(out HObject canvas, "byte", width, height);
		try
		{
			HObject source = region;
			HObject full = null;
			if (source == null)
			{
				HOperatorSet.GenRectangle1(out full, 0, 0, height - 1, width - 1);
				source = full;
			}
			try
			{
				HOperatorSet.PaintRegion(source, canvas, out HObject painted, 255, "fill");
				try
				{
					return ToImageData(painted);
				}
				finally
				{
					painted.Dispose();
				}
			}
			finally
			{
				full?.Dispose();
			}
		}
		finally
		{
			canvas.Dispose();
		}
	}

	// ================= 段 1：二值化 =================

	public static ImageData RunBinary(ImageData current, HObject detectRegion, BinarySegOptions options)
	{
		HObject full = ToHImage(current);
		try
		{
			HObject binarized = BinarizeRegion(full, current.Width, current.Height, options);
			HObject clipped;
			try
			{
				if (detectRegion != null)
				{
					HOperatorSet.Intersection(binarized, detectRegion, out HObject cut);
					clipped = cut;
				}
				else
				{
					HOperatorSet.CopyObj(binarized, out HObject copy, 1, -1);
					clipped = copy;
				}
			}
			finally
			{
				binarized.Dispose();
			}
			try
			{
				HOperatorSet.GenImageConst(out HObject canvas, "byte", current.Width, current.Height);
				try
				{
					HOperatorSet.PaintRegion(clipped, canvas, out HObject painted, 255, "fill");
					try
					{
						return ToImageData(painted);
					}
					finally
					{
						painted.Dispose();
					}
				}
				finally
				{
					canvas.Dispose();
				}
			}
			finally
			{
				clipped.Dispose();
			}
		}
		finally
		{
			full.Dispose();
		}
	}

	private static HObject BinarizeRegion(HObject image, int width, int height, BinarySegOptions options)
	{
		double low = options.LowThreshold + options.ThresholdOffset;
		double high = options.HighThreshold + options.ThresholdOffset;
		switch (options.BinaryType)
		{
			case 1:
				return HardThreshold(image, width, height, options.CompareType, low, high);
			case 2:
			{
				HOperatorSet.MeanImage(image, out HObject mean, Math.Max(1, options.KernelWidth), Math.Max(1, options.KernelHeight));
				try
				{
					// byte 相减会截断，先加 128 再比较，保证负差可见（与单工具实现一致）
					HOperatorSet.SubImage(image, mean, out HObject diff, 1.0, 128);
					try
					{
						return HardThreshold(diff, width, height, options.CompareType, 128 + options.ThresholdOffset, 255);
					}
					finally
					{
						diff.Dispose();
					}
				}
				finally
				{
					mean.Dispose();
				}
			}
			case 3:
			{
				HOperatorSet.GaussFilter(image, out HObject smoothed, options.GaussKernelSize);
				try
				{
					return HardThreshold(smoothed, width, height, options.CompareType, low, high);
				}
				finally
				{
					smoothed.Dispose();
				}
			}
			case 4:
				HOperatorSet.BinaryThreshold(image, out HObject otsu, "max_separability", "dark", out HTuple _);
				return otsu;
			default:
				throw new NotSupportedException($"图像组合二值化段类型 {options.BinaryType} 不受支持（组合声明取值 1-4）");
		}
	}

	private static HObject HardThreshold(HObject image, int width, int height, int compareType, double low, double high)
	{
		HOperatorSet.Threshold(image, out HObject inRange, low, high);
		try
		{
			switch (compareType)
			{
				case 0:
					HOperatorSet.CopyObj(inRange, out HObject copy, 1, -1);
					return copy;
				case 1:
				case 3:
				{
					HOperatorSet.GenRectangle1(out HObject domain, 0, 0, height - 1, width - 1);
					try
					{
						HOperatorSet.Difference(domain, inRange, out HObject outside);
						return outside;
					}
					finally
					{
						domain.Dispose();
					}
				}
				case 2:
					HOperatorSet.Threshold(image, out HObject equal, low, low);
					return equal;
				default:
					throw new NotSupportedException($"图像组合二值化段比较类型 {compareType} 不受支持（组合声明取值 0-3）");
			}
		}
		finally
		{
			inRange.Dispose();
		}
	}

	// ================= 段 2：形态学 =================

	public static ImageData RunMorph(ImageData current, byte[] mask, MorphSegOptions options)
	{
		if (options.KernelWidth < 1 || options.KernelHeight < 1)
		{
			throw new InvalidOperationException($"图像组合形态学段核尺寸非法：{options.KernelWidth}x{options.KernelHeight}");
		}
		if (options.Iterations < 0)
		{
			throw new InvalidOperationException($"图像组合形态学段迭代次数非法：{options.Iterations}");
		}
		byte[] buffer = (byte[])current.ImageBuffer.Clone();
		int width = current.Width;
		int height = current.Height;
		switch (options.MorphType)
		{
			case 1:
				for (int i = 0; i < options.Iterations; i++) Extremum(buffer, width, height, options, true);
				break;
			case 2:
				for (int i = 0; i < options.Iterations; i++) Extremum(buffer, width, height, options, false);
				break;
			case 3:
				for (int i = 0; i < options.Iterations; i++) { Extremum(buffer, width, height, options, false); Extremum(buffer, width, height, options, true); }
				break;
			case 4:
				for (int i = 0; i < options.Iterations; i++) { Extremum(buffer, width, height, options, true); Extremum(buffer, width, height, options, false); }
				break;
			default:
				throw new NotSupportedException($"图像组合形态学段类型 {options.MorphType} 不受支持（组合声明取值 1-4）");
		}
		return BlendByMask(current, buffer, mask);
	}

	private static void Extremum(byte[] buffer, int width, int height, MorphSegOptions options, bool isMax)
	{
		switch (options.MorphShape)
		{
			case 0:
				RectangleExtremum(buffer, width, height, options.KernelWidth, options.KernelHeight, isMax);
				break;
			case 1:
				EllipseExtremum(buffer, width, height, options.KernelWidth, options.KernelHeight, isMax);
				break;
			case 2:
				CrossExtremum(buffer, width, height, options.KernelWidth, options.KernelHeight, isMax);
				break;
			default:
				throw new NotSupportedException($"图像组合形态学段结构元形状 {options.MorphShape} 不受支持（组合声明取值 0-2）");
		}
	}

	/// <summary>矩形结构元＝先行后列两次一维极值（可分离；单工具同源实现）。</summary>
	private static void RectangleExtremum(byte[] buffer, int width, int height, int kernelWidth, int kernelHeight, bool isMax)
	{
		byte[] horizontal = new byte[buffer.Length];
		byte[] column = new byte[height];
		byte[] filtered = new byte[height];
		int[] deque = new int[Math.Max(width, height) + Math.Max(kernelWidth, kernelHeight) + 1];
		int radiusX = kernelWidth / 2;
		for (int y = 0; y < height; y++)
		{
			ExtremumRow(buffer, horizontal, y * width, width, radiusX, kernelWidth, isMax, deque);
		}
		int radiusY = kernelHeight / 2;
		for (int x = 0; x < width; x++)
		{
			for (int y = 0; y < height; y++)
			{
				column[y] = horizontal[y * width + x];
			}
			ExtremumRow(column, filtered, 0, height, radiusY, kernelHeight, isMax, deque);
			for (int y = 0; y < height; y++)
			{
				buffer[y * width + x] = filtered[y];
			}
		}
	}

	/// <summary>十字结构元＝横向与纵向线段分别取极值再合并（单工具同源实现）。</summary>
	private static void CrossExtremum(byte[] buffer, int width, int height, int kernelWidth, int kernelHeight, bool isMax)
	{
		byte[] horizontal = new byte[buffer.Length];
		byte[] vertical = new byte[buffer.Length];
		byte[] column = new byte[height];
		byte[] filtered = new byte[height];
		int[] deque = new int[Math.Max(width, height) + Math.Max(kernelWidth, kernelHeight) + 1];
		for (int y = 0; y < height; y++)
		{
			ExtremumRow(buffer, horizontal, y * width, width, kernelWidth / 2, kernelWidth, isMax, deque);
		}
		for (int x = 0; x < width; x++)
		{
			for (int y = 0; y < height; y++)
			{
				column[y] = buffer[y * width + x];
			}
			ExtremumRow(column, filtered, 0, height, kernelHeight / 2, kernelHeight, isMax, deque);
			for (int y = 0; y < height; y++)
			{
				vertical[y * width + x] = filtered[y];
			}
		}
		for (int i = 0; i < buffer.Length; i++)
		{
			byte a = horizontal[i];
			byte b = vertical[i];
			buffer[i] = isMax ? (a > b ? a : b) : (a < b ? a : b);
		}
	}

	/// <summary>椭圆结构元：逐行取横向极值，再按椭圆行的横向半径跨行合并（单工具同源实现）。</summary>
	private static void EllipseExtremum(byte[] buffer, int width, int height, int kernelWidth, int kernelHeight, bool isMax)
	{
		int radiusY = kernelHeight / 2;
		double halfHeight = kernelHeight / 2.0;
		if (radiusY == 0)
		{
			RectangleExtremum(buffer, width, height, kernelWidth, 1, isMax);
			return;
		}
		byte[] accumulated = isMax ? new byte[buffer.Length] : Filled(buffer.Length, 255);
		byte[] horizontal = new byte[buffer.Length];
		int[] deque = new int[width + kernelWidth + 1];
		for (int dy = -radiusY; dy <= radiusY; dy++)
		{
			double ratio = dy / halfHeight;
			double factor = Math.Sqrt(Math.Max(0.0, 1.0 - ratio * ratio));
			int widthAtRow = Math.Max(1, (int)Math.Round(kernelWidth * factor));
			if (kernelWidth % 2 == 0 && widthAtRow % 2 == 0)
			{
				widthAtRow = Math.Max(1, widthAtRow - 1);
			}
			int radiusAtRow = widthAtRow / 2;
			for (int y = 0; y < height; y++)
			{
				ExtremumRow(buffer, horizontal, y * width, width, radiusAtRow, widthAtRow, isMax, deque);
			}
			for (int y = 0; y < height; y++)
			{
				int sourceY = Math.Clamp(y + dy, 0, height - 1);
				int sourceRow = sourceY * width;
				int targetRow = y * width;
				for (int x = 0; x < width; x++)
				{
					byte value = horizontal[sourceRow + x];
					byte current = accumulated[targetRow + x];
					accumulated[targetRow + x] = isMax ? (value > current ? value : current) : (value < current ? value : current);
				}
			}
		}
		Array.Copy(accumulated, buffer, buffer.Length);
	}

	private static byte[] Filled(int length, byte value)
	{
		byte[] buffer = new byte[length];
		Array.Fill(buffer, value);
		return buffer;
	}

	private static void ExtremumRow(byte[] source, byte[] target, int offset, int length, int radius, int span, bool isMax, int[] deque)
	{
		int head = 0;
		int tail = 0;
		int start = -radius;
		for (int i = start; i < start + span; i++)
		{
			int index = Math.Clamp(i, 0, length - 1);
			byte value = source[offset + index];
			while (tail > head && Compare(source[offset + deque[tail - 1]], value, isMax) <= 0)
			{
				tail--;
			}
			deque[tail++] = index;
		}
		for (int x = 0; x < length; x++)
		{
			while (deque[head] < Math.Max(x - radius, 0))
			{
				head++;
			}
			target[offset + x] = source[offset + deque[head]];
			int addIndex = Math.Min(x + span - radius, length - 1);
			byte addValue = source[offset + addIndex];
			while (tail > head && Compare(source[offset + deque[tail - 1]], addValue, isMax) <= 0)
			{
				tail--;
			}
			deque[tail++] = addIndex;
		}
	}

	private static int Compare(byte left, byte right, bool isMax)
	{
		return isMax ? left.CompareTo(right) : right.CompareTo(left);
	}

	// ================= 段 3：滤波 =================

	public static ImageData RunFilter(ImageData current, HObject detectRegion, FilterSegOptions options)
	{
		HObject full = ToHImage(current);
		HObject work = full;
		try
		{
			if (detectRegion != null)
			{
				HOperatorSet.ReduceDomain(full, detectRegion, out HObject reduced);
				work = reduced;
			}
			HObject result = null;
			try
			{
				switch (options.FilterType)
				{
					case 1:
						HOperatorSet.GaussFilter(work, out result, options.GaussKernelSize);
						break;
					case 2:
						HOperatorSet.MedianRect(work, out result, OddKernel(options.KernelWidth), OddKernel(options.KernelHeight));
						break;
					case 3:
						HOperatorSet.MeanImage(work, out result, OddKernel(options.KernelWidth), OddKernel(options.KernelHeight));
						break;
					case 4:
						HOperatorSet.InvertImage(work, out result);
						break;
					case 5:
						result = ExtractEdges(work, options.EdgeLow, options.EdgeHigh);
						break;
					default:
						throw new NotSupportedException($"图像组合滤波段类型 {options.FilterType} 不受支持（组合声明取值 1-5）");
				}
				return ToImageData(result);
			}
			finally
			{
				result?.Dispose();
			}
		}
		finally
		{
			if (!ReferenceEquals(work, full))
			{
				work.Dispose();
			}
			full.Dispose();
		}
	}

	/// <summary>Canny 边缘：非极大值抑制 + 双阈值，边缘点 255、其余 0（单工具同源实现）。</summary>
	private static HObject ExtractEdges(HObject input, int low, int high)
	{
		int lowThreshold = Math.Clamp(low, 0, 255);
		int highThreshold = Math.Clamp(high, 0, 255);
		if (lowThreshold > highThreshold)
		{
			throw new InvalidOperationException($"图像组合滤波段边缘阈值非法：低阈值 {lowThreshold} 大于高阈值 {highThreshold}");
		}
		HOperatorSet.EdgesImage(input, out HObject amplitude, out HObject _, "canny", 1.0, "nms", lowThreshold, highThreshold);
		try
		{
			HOperatorSet.GetImageSize(amplitude, out HTuple width, out HTuple height);
			HOperatorSet.Threshold(amplitude, out HObject edges, 1, 255);
			try
			{
				HOperatorSet.RegionToBin(edges, out HObject binary, 255, 0, width, height);
				return binary;
			}
			finally
			{
				edges.Dispose();
			}
		}
		finally
		{
			amplitude.Dispose();
		}
	}

	private static int OddKernel(int value)
	{
		int size = Math.Max(1, value);
		return (size % 2 == 0) ? size + 1 : size;
	}

	// ================= 段 4：增强 =================

	public static ImageData RunEnhance(ImageData current, byte[] mask, EnhanceSegOptions options)
	{
		int width = current.Width;
		int height = current.Height;
		byte[] src = current.ImageBuffer;
		byte[] buffer = new byte[src.Length];
		switch (options.EnhanceType)
		{
			case 1:
			{
				double strength = options.SharpenStrength / 100.0;
				double[] mean = BoxMean(src, width, height, options.SharpenKernelSize);
				for (int i = 0; i < buffer.Length; i++)
				{
					buffer[i] = ClampByte(src[i] + (src[i] - mean[i]) * strength);
				}
				break;
			}
			case 2:
			{
				double factor = options.ContrastFactor / 100.0;
				for (int i = 0; i < buffer.Length; i++)
				{
					buffer[i] = ClampByte((src[i] - 128) * factor + 128);
				}
				break;
			}
			case 3:
			{
				for (int i = 0; i < buffer.Length; i++)
				{
					buffer[i] = ClampByte(255.0 * Math.Pow(src[i] / 255.0, options.Gamma));
				}
				break;
			}
			case 4:
			{
				double gain = 1.0 + options.BrightGain / 100.0;
				for (int i = 0; i < buffer.Length; i++)
				{
					buffer[i] = ClampByte(src[i] * gain + options.BrightOffset);
				}
				break;
			}
			default:
				throw new NotSupportedException($"图像组合增强段类型 {options.EnhanceType} 不受支持（组合声明取值 1-4）");
		}
		return BlendByMask(current, buffer, mask);
	}

	/// <summary>可分离盒式均值（边界复制），用于锐化的邻域均值（单工具同源实现）。</summary>
	private static double[] BoxMean(byte[] src, int width, int height, int kernelSize)
	{
		int size = Math.Max(1, kernelSize);
		int radius = (size - 1) / 2;
		double[] horizontal = new double[src.Length];
		for (int y = 0; y < height; y++)
		{
			int row = y * width;
			long sum = 0;
			for (int x = -radius; x <= radius; x++)
			{
				sum += src[row + Math.Clamp(x, 0, width - 1)];
			}
			for (int x = 0; x < width; x++)
			{
				horizontal[row + x] = sum / (double)size;
				sum += src[row + Math.Clamp(x + radius + 1, 0, width - 1)] - src[row + Math.Clamp(x - radius, 0, width - 1)];
			}
		}
		double[] result = new double[src.Length];
		for (int x = 0; x < width; x++)
		{
			double sum = 0;
			for (int y = -radius; y <= radius; y++)
			{
				sum += horizontal[Math.Clamp(y, 0, height - 1) * width + x];
			}
			for (int y = 0; y < height; y++)
			{
				result[y * width + x] = sum / size;
				sum += horizontal[Math.Clamp(y + radius + 1, 0, height - 1) * width + x]
					- horizontal[Math.Clamp(y - radius, 0, height - 1) * width + x];
			}
		}
		return result;
	}

	// ================= 段 5：阴影校正 =================

	public static ImageData RunShade(ImageData current, byte[] mask, ShadeSegOptions options)
	{
		if (options.Ratio < 1)
		{
			throw new InvalidOperationException($"图像组合阴影校正段滤波尺寸非法：{options.Ratio}");
		}
		int width = current.Width;
		int height = current.Height;
		byte[] sourceBuffer = current.ImageBuffer;
		double[] background = ShadeBackground(sourceBuffer, width, height, options);
		byte[] result = (byte[])sourceBuffer.Clone();
		double gain = 1.0 + options.Gain / 100.0;
		for (int y = 0; y < height; y++)
		{
			int row = y * width;
			for (int x = 0; x < width; x++)
			{
				int index = row + x;
				if (mask != null && mask[index] == 0)
				{
					continue;
				}
				double src = sourceBuffer[index];
				double back = background[index];
				double value = src > back
					? gain * (src - back - options.Noise) + options.Offset
					: gain * (src - back + options.Noise) + options.Offset;
				result[index] = ClampByte(value);
			}
		}
		return new ImageData
		{
			Width = width,
			Height = height,
			ImageBuffer = result,
			Size = result.Length,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
	}

	/// <summary>背景图：按方向做可分离均值滤波（X 横向、Y 纵向、XY 双向；单工具同源实现）。</summary>
	private static double[] ShadeBackground(byte[] source, int width, int height, ShadeSegOptions options)
	{
		int size = options.Ratio;
		bool horizontal = options.Direction == 1 || options.Direction == 3;
		bool vertical = options.Direction == 2 || options.Direction == 3;
		double[] current = new double[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			current[i] = source[i];
		}
		if (horizontal)
		{
			double[] next = new double[source.Length];
			for (int y = 0; y < height; y++)
			{
				MeanRow(current, next, y * width, width, size);
			}
			current = next;
		}
		if (vertical)
		{
			double[] next = new double[source.Length];
			double[] column = new double[height];
			double[] filtered = new double[height];
			for (int x = 0; x < width; x++)
			{
				for (int y = 0; y < height; y++)
				{
					column[y] = current[y * width + x];
				}
				MeanRow(column, filtered, 0, height, size);
				for (int y = 0; y < height; y++)
				{
					next[y * width + x] = filtered[y];
				}
			}
			current = next;
		}
		return current;
	}

	private static void MeanRow(double[] source, double[] target, int offset, int length, int size)
	{
		double sum = 0;
		int start = -(size / 2);
		for (int i = start; i < start + size; i++)
		{
			sum += source[offset + Math.Clamp(i, 0, length - 1)];
		}
		for (int x = 0; x < length; x++)
		{
			target[offset + x] = sum / size;
			sum += source[offset + Math.Min(x + size - size / 2, length - 1)]
				- source[offset + Math.Max(x - size / 2, 0)];
		}
	}

	// ================= 公共 =================

	/// <summary>缓冲类子处理结果按区域掩膜回写：掩膜外保持输入值。</summary>
	private static ImageData BlendByMask(ImageData original, byte[] modified, byte[] mask)
	{
		byte[] result = modified;
		if (mask != null)
		{
			for (int i = 0; i < result.Length; i++)
			{
				if (mask[i] == 0)
				{
					result[i] = original.ImageBuffer[i];
				}
			}
		}
		return new ImageData
		{
			Width = original.Width,
			Height = original.Height,
			ImageBuffer = result,
			Size = result.Length,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
	}

	private static byte ClampByte(double value)
	{
		return (byte)Math.Clamp((int)Math.Round(value), 0, 255);
	}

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

	public static ImageData ToImageData(HObject image)
	{
		HOperatorSet.GetImagePointer1(image, out HTuple pointer, out HTuple _, out HTuple width, out HTuple height);
		int w = width.I;
		int h = height.I;
		byte[] buffer = new byte[w * h];
		Marshal.Copy(new IntPtr(pointer.L), buffer, 0, buffer.Length);
		return new ImageData
		{
			Width = w,
			Height = h,
			ImageBuffer = buffer,
			Size = buffer.Length,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
	}
}
