using System;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.InverseAffineTransform;

/// <summary>底图 ROI（像素中心 / 像素宽高 / 角度，角度按原厂口径顺时针为正）。</summary>
internal readonly struct RoiRect
{
	public RoiRect(double centerX, double centerY, double width, double height, double angleDeg)
	{
		CenterX = centerX;
		CenterY = centerY;
		Width = width;
		Height = height;
		AngleDeg = angleDeg;
	}

	public double CenterX { get; }
	public double CenterY { get; }
	public double Width { get; }
	public double Height { get; }
	public double AngleDeg { get; }
}

/// <summary>
/// 逆仿射变换（原厂 ImageProcessing/IMVSInverseAffineTransformModu）。
///
/// 原厂原理见帮助 Applications/Help/CH/GUID-93B178E3-8386-4C46-B675-1AA24A2435A7.html：
/// 由「输入小图矩形」与「底图 ROI 矩形」求出尺度、角度与偏移，把输入图像映射进 ROI；
/// ROI 内各点灰度取输入图像对应点的灰度，ROI 以外保持底图原样。
/// 这是仿射变换剪裁缩放的逆过程（把裁出的图放回原图对应位置）。
/// 插值方式原厂参数页未提供选择，按双线性采样。
/// </summary>
internal static class InverseAffineTransformAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;

	public static ImageData Run(ImageData input, ImageData background, RoiRect roi)
	{
		if (input == null || input.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(input));
		}
		if (background == null || background.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(background));
		}
		if (input.DetailedPixelFormat != Mono8PixelFormat || background.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException(
				$"逆仿射变换当前只迁移了 Mono8 输入（小图 {input.DetailedPixelFormat} / 底图 {background.DetailedPixelFormat}）");
		}
		if (roi.Width <= 0 || roi.Height <= 0)
		{
			throw new InvalidOperationException($"逆仿射变换 ROI 尺寸非法：{roi.Width}x{roi.Height}");
		}

		int bgWidth = background.Width;
		int bgHeight = background.Height;
		byte[] buffer = (byte[])background.ImageBuffer.Clone();
		byte[] src = input.ImageBuffer;
		int srcWidth = input.Width;
		int srcHeight = input.Height;

		double scaleX = roi.Width / srcWidth;
		double scaleY = roi.Height / srcHeight;
		double radians = roi.AngleDeg * Math.PI / 180.0;
		double cos = Math.Cos(radians);
		double sin = Math.Sin(radians);

		// ROI 四角（屏幕坐标，角度顺时针为正）→ 包围盒，只遍历可能落图的像素。
		double[] xs = new double[4];
		double[] ys = new double[4];
		double halfW = roi.Width / 2.0;
		double halfH = roi.Height / 2.0;
		double[][] corners =
		{
			new[] { -halfW, -halfH },
			new[] { halfW, -halfH },
			new[] { halfW, halfH },
			new[] { -halfW, halfH }
		};
		for (int i = 0; i < 4; i++)
		{
			xs[i] = roi.CenterX + cos * corners[i][0] - sin * corners[i][1];
			ys[i] = roi.CenterY + sin * corners[i][0] + cos * corners[i][1];
		}
		int minX = Math.Max(0, (int)Math.Floor(Min(xs)));
		int maxX = Math.Min(bgWidth - 1, (int)Math.Ceiling(Max(xs)));
		int minY = Math.Max(0, (int)Math.Floor(Min(ys)));
		int maxY = Math.Min(bgHeight - 1, (int)Math.Ceiling(Max(ys)));

		for (int y = minY; y <= maxY; y++)
		{
			double relY = y + 0.5 - roi.CenterY;
			int row = y * bgWidth;
			for (int x = minX; x <= maxX; x++)
			{
				double relX = x + 0.5 - roi.CenterX;
				// ROI 局部坐标：转正（顺时针 -angle）。
				double u = cos * relX + sin * relY;
				double v = -sin * relX + cos * relY;
				double srcX = u / scaleX + srcWidth / 2.0;
				double srcY = v / scaleY + srcHeight / 2.0;
				if (srcX < 0 || srcX > srcWidth || srcY < 0 || srcY > srcHeight)
				{
					continue;
				}
				buffer[row + x] = SampleBilinear(src, srcWidth, srcHeight, srcX, srcY);
			}
		}

		return new ImageData
		{
			Width = bgWidth,
			Height = bgHeight,
			ImageBuffer = buffer,
			Size = buffer.Length,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
	}

	/// <summary>按连续坐标（像素中心 i+0.5）双线性采样，边界外按最近像素复制。</summary>
	private static byte SampleBilinear(byte[] src, int width, int height, double x, double y)
	{
		double fx = x - 0.5;
		double fy = y - 0.5;
		int x0 = (int)Math.Floor(fx);
		int y0 = (int)Math.Floor(fy);
		double tx = fx - x0;
		double ty = fy - y0;
		double v00 = At(src, width, height, x0, y0);
		double v10 = At(src, width, height, x0 + 1, y0);
		double v01 = At(src, width, height, x0, y0 + 1);
		double v11 = At(src, width, height, x0 + 1, y0 + 1);
		double top = v00 + (v10 - v00) * tx;
		double bottom = v01 + (v11 - v01) * tx;
		return (byte)Math.Clamp((int)Math.Round(top + (bottom - top) * ty), 0, 255);
	}

	private static double At(byte[] src, int width, int height, int x, int y)
	{
		x = Math.Clamp(x, 0, width - 1);
		y = Math.Clamp(y, 0, height - 1);
		return src[y * width + x];
	}

	private static double Min(double[] values)
	{
		double min = values[0];
		for (int i = 1; i < values.Length; i++)
		{
			if (values[i] < min)
			{
				min = values[i];
			}
		}
		return min;
	}

	private static double Max(double[] values)
	{
		double max = values[0];
		for (int i = 1; i < values.Length; i++)
		{
			if (values[i] > max)
			{
				max = values[i];
			}
		}
		return max;
	}
}
