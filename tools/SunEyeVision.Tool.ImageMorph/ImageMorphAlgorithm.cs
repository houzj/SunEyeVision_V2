using System;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ImageMorph;

/// <summary>输入 ROI（像素中心 / 像素宽高 / 角度，角度按原厂口径顺时针为正）。</summary>
internal readonly struct RoiRect
{
	public RoiRect(double centerX, double centerY, double width, double height, double angleDeg)
		: this(centerX, centerY, width, height, angleDeg, false, 0, 0, 0, 0)
	{
	}

	private RoiRect(double centerX, double centerY, double width, double height, double angleDeg,
		bool isAnnulus, double innerRadius, double outerRadius, double startAngleDeg, double angleExtentDeg)
	{
		CenterX = centerX;
		CenterY = centerY;
		Width = width;
		Height = height;
		AngleDeg = angleDeg;
		IsAnnulus = isAnnulus;
		InnerRadius = innerRadius;
		OuterRadius = outerRadius;
		StartAngleDeg = startAngleDeg;
		AngleExtentDeg = angleExtentDeg;
	}

	/// <summary>
	/// 扇环 ROI（圆心/内外半径像素、角度为度）。口径同原厂 IMVSBinaryModu.dll
	/// FUN_18001bed0 @0x18001bed0：圆心与外半径必填，内半径缺省 0、起始角缺省 0（归一到 ±180）、张角缺省 360。
	/// </summary>
	public static RoiRect CreateAnnulus(double centerX, double centerY, double innerRadius, double outerRadius,
		double startAngleDeg, double angleExtentDeg)
	{
		return new RoiRect(centerX, centerY, 0, 0, 0, true, innerRadius, outerRadius, startAngleDeg, angleExtentDeg);
	}

	public double CenterX { get; }
	public double CenterY { get; }
	public double Width { get; }
	public double Height { get; }
	public double AngleDeg { get; }
	public bool IsAnnulus { get; }
	public double InnerRadius { get; }
	public double OuterRadius { get; }
	public double StartAngleDeg { get; }
	public double AngleExtentDeg { get; }
	public bool IsFullImage => !IsAnnulus && (Width <= 0 || Height <= 0);
}

/// <summary>形态学处理参数快照（一次执行内不变）。</summary>
internal sealed class MorphOptions
{
	public int MorphType;     // 1 膨胀 2 腐蚀 3 开 4 闭
	public int MorphShape;    // 0 矩形 1 椭圆 2 十字
	public int Iterations;    // 0 ~ 10
	public int KernelWidth;   // 1 ~ 51
	public int KernelHeight;  // 1 ~ 51
}

/// <summary>
/// 形态学处理（原厂 ImageProcessing/IMVSImageMorphModu）。
///
/// 原厂行为见帮助 Applications/Help/CH/GUID-40515844-A143-4A39-A671-B12A9FF42A24.html：
/// 图像形态学按集合运算作用在结构元上，二值图与灰度图原理一致——
/// 腐蚀取结构元覆盖范围内的灰度极小值、膨胀取极大值（帮助“灰度图像形态学处理/平坦结构元”一节
/// 明确为“与特殊形状模板的极小值/极大值滤波等价”），开＝先腐蚀后膨胀，闭＝先膨胀后腐蚀。
///
/// 实现说明（本实现的选择，非原厂源码断言）：
/// 1) 统一按平坦结构元做字节级极小/极大滤波，0/255 二值输入与集合形态学结果一致；
/// 2) 结构元形状：矩形＝行列可分离；十字＝横向段与纵向段取极值再合并（可分离）；
///    椭圆＝逐行横向极小/极大后跨行合并，行内用单调队列，复杂度 O(W·H·KernelHeight)；
/// 3) 边界按复制最近像素处理（clamp），避免图像边缘被结构元外部值污染；
/// 4) 核尺寸为偶数时窗口起点取“中心 - K/2”、跨度 K 像素。
/// 参数键与原生 dll 字符串一致：MorphType / MorphShape / MorphIterNum / KernelWidth / KernelHeight。
/// </summary>
internal static class ImageMorphAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;

	public static ImageData Run(ImageData source, MorphOptions options)
	{
		if (source?.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(source));
		}
		if (source.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"形态学处理当前只迁移了 Mono8 输入（输入像素格式 {source.DetailedPixelFormat}）");
		}
		if (options.KernelWidth < 1 || options.KernelHeight < 1)
		{
			throw new InvalidOperationException($"形态学处理核尺寸非法：{options.KernelWidth}x{options.KernelHeight}");
		}
		if (options.Iterations < 0)
		{
			throw new InvalidOperationException($"形态学处理迭代次数非法：{options.Iterations}");
		}

		byte[] buffer = (byte[])source.ImageBuffer.Clone();
		int width = source.Width;
		int height = source.Height;

		switch (options.MorphType)
		{
			case 1:
				Dilate(buffer, width, height, options);
				break;
			case 2:
				Erode(buffer, width, height, options);
				break;
			case 3:
				Erode(buffer, width, height, options);
				Dilate(buffer, width, height, options);
				break;
			case 4:
				Dilate(buffer, width, height, options);
				Erode(buffer, width, height, options);
				break;
			default:
				throw new NotSupportedException($"形态学处理类型 {options.MorphType} 不在膨胀/腐蚀/开/闭之内");
		}

		return new ImageData
		{
			Width = width,
			Height = height,
			ImageBuffer = buffer,
			Size = buffer.Length,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
	}

	private static void Dilate(byte[] buffer, int width, int height, MorphOptions options)
	{
		for (int i = 0; i < options.Iterations; i++)
		{
			Extremum(buffer, width, height, options, true);
		}
	}

	private static void Erode(byte[] buffer, int width, int height, MorphOptions options)
	{
		for (int i = 0; i < options.Iterations; i++)
		{
			Extremum(buffer, width, height, options, false);
		}
	}

	private static void Extremum(byte[] buffer, int width, int height, MorphOptions options, bool isMax)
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
				throw new NotSupportedException($"形态学处理结构元形状 {options.MorphShape} 不在矩形/椭圆/十字之内");
		}
	}

	/// <summary>矩形结构元＝先行后列两次一维极值（可分离）。</summary>
	private static void RectangleExtremum(byte[] buffer, int width, int height, int kernelWidth, int kernelHeight, bool isMax)
	{
		byte[] horizontal = new byte[buffer.Length];
		byte[] column = new byte[height];
		byte[] filtered = new byte[height];
		int[] deque = new int[Math.Max(width, height) + Math.Max(kernelWidth, kernelHeight) + 1];
		int radiusX = kernelWidth / 2;
		int spanX = kernelWidth;
		for (int y = 0; y < height; y++)
		{
			ExtremumRow(buffer, horizontal, y * width, width, radiusX, spanX, isMax, deque);
		}
		int radiusY = kernelHeight / 2;
		int spanY = kernelHeight;
		for (int x = 0; x < width; x++)
		{
			for (int y = 0; y < height; y++)
			{
				column[y] = horizontal[y * width + x];
			}
			ExtremumRow(column, filtered, 0, height, radiusY, spanY, isMax, deque);
			for (int y = 0; y < height; y++)
			{
				buffer[y * width + x] = filtered[y];
			}
		}
	}

	/// <summary>十字结构元＝横向线段与纵向线段分别取极值再合并（线段为结构元的两个臂）。</summary>
	private static void CrossExtremum(byte[] buffer, int width, int height, int kernelWidth, int kernelHeight, bool isMax)
	{
		byte[] horizontal = new byte[buffer.Length];
		byte[] vertical = new byte[buffer.Length];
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
				column[y] = buffer[y * width + x];
			}
			ExtremumRow(column, filtered, 0, height, radiusY, kernelHeight, isMax, deque);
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

	/// <summary>椭圆结构元：逐行取横向极值，再按椭圆行的横向半径跨行合并。</summary>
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
		for (int i = 0; i < length; i++)
		{
			buffer[i] = value;
		}
		return buffer;
	}

	/// <summary>单行一维极值（窗口起点 = 中心 - span/2，跨度 span 像素，越界取最近像素）。</summary>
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

	/// <summary>单调队列比较：极大值时小值出队（&lt;=0 弹出），极小值时大值出队。</summary>
	private static int Compare(byte left, byte right, bool isMax)
	{
		return isMax ? left.CompareTo(right) : right.CompareTo(left);
	}
}
