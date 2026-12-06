using System;
using System.Runtime.InteropServices;
using System.Windows.Media;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.PolarUnwarp;

/// <summary>圆环展开参数快照（一次执行内不变）。</summary>
internal sealed class PolarOptions
{
	/// <summary>1 最邻近 / 2 双线性（IMVSPolarUnwarpModuAlgorithmTab.xml Interpolation）。</summary>
	public int Interpolation;

	/// <summary>1 逆时针 / 2 顺时针（AngleDirType）。</summary>
	public int AngleDirType;

	/// <summary>1 由内向外 / 2 由外向内（RadiusDirType）。</summary>
	public int RadiusDirType;

	/// <summary>圆环中心 X（像素）。</summary>
	public double CenterX;

	/// <summary>圆环中心 Y（像素）。</summary>
	public double CenterY;

	/// <summary>内径（像素）。</summary>
	public double InnerRadius;

	/// <summary>外径（像素）。</summary>
	public double OuterRadius;

	/// <summary>起始角度（度）。</summary>
	public double StartAngleDeg;

	/// <summary>角度范围（度，正数）。</summary>
	public double AngleExtendDeg;
}

/// <summary>
/// 圆环展开算法。
///
/// 原厂帮助（Applications/Help/CH/GUID-83F9B723-A625-4C9C-BE94-680128929A37.html「模块原理」）：
///   DstW = (PI * OutRadius + PI * InRadius) * 0.5，DstH = OutRadius - InRadius，
///   srcCol = centerX + rho * cosθ，srcRow = centerY - rho * sinθ，
///   rho 从 InRadius 起按步长 1 遍历 DstH 次；PI 为圆环角度范围（弧度）。
/// 展开方向与插值按 AngleDirType / RadiusDirType / Interpolation 参数：
///   由内向外时 rho = InRadius + i，由外向内时 rho = OutRadius - i；
///   逆时针时 θ = start + j * (extend / DstW)，顺时针时同式取负号方向。
/// 输出的方向约定与旋向在真机同图对照前属实现选择（与图像缩放旋向同一处理方式）。
/// </summary>
internal static class PolarUnwarpAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;

	public static ImageData Run(ImageData source, PolarOptions options)
	{
		if (source == null || source.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(source));
		}
		if (source.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"圆环展开当前只迁移了 Mono8 输入（输入像素格式 {source.DetailedPixelFormat}）");
		}
		if (options.OuterRadius <= options.InnerRadius)
		{
			throw new InvalidOperationException($"圆环展开外径 {options.OuterRadius} 不大于内径 {options.InnerRadius}");
		}
		double extendRadians = Math.Abs(options.AngleExtendDeg) * Math.PI / 180.0;
		if (extendRadians <= 1e-6)
		{
			throw new InvalidOperationException("圆环展开角度范围为 0，请在参数页绘制有效扇环 ROI");
		}

		int dstWidth = (int)Math.Round((extendRadians * options.OuterRadius + extendRadians * options.InnerRadius) * 0.5);
		int dstHeight = (int)Math.Round(options.OuterRadius - options.InnerRadius);
		if (dstWidth < 1 || dstHeight < 1)
		{
			throw new InvalidOperationException($"圆环展开目标尺寸非法（宽 {dstWidth}，高 {dstHeight}）");
		}

		byte[] input = source.ImageBuffer;
		int srcWidth = source.Width;
		int srcHeight = source.Height;
		byte[] output = new byte[dstWidth * dstHeight];

		double angleStep = extendRadians / dstWidth;
		bool clockwise = options.AngleDirType == 2;
		bool outerToInner = options.RadiusDirType == 2;
		for (int i = 0; i < dstHeight; i++)
		{
			double rho = outerToInner
				? options.OuterRadius - (i + 0.5)
				: options.InnerRadius + (i + 0.5);
			int rowOffset = i * dstWidth;
			for (int j = 0; j < dstWidth; j++)
			{
				double theta = options.StartAngleDeg * Math.PI / 180.0 + (clockwise ? -1 : 1) * (j + 0.5) * angleStep;
				double srcCol = options.CenterX + rho * Math.Cos(theta);
				double srcRow = options.CenterY - rho * Math.Sin(theta);
				output[rowOffset + j] = options.Interpolation == 1
					? SampleNearest(input, srcWidth, srcHeight, srcCol, srcRow)
					: SampleBilinear(input, srcWidth, srcHeight, srcCol, srcRow);
			}
		}

		return new ImageData
		{
			Width = dstWidth,
			Height = dstHeight,
			ImageBuffer = output,
			Size = output.Length,
			PixelFormat = PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
	}

	private static byte SampleNearest(byte[] input, int width, int height, double col, double row)
	{
		int x = (int)Math.Round(col);
		int y = (int)Math.Round(row);
		if (x < 0 || y < 0 || x >= width || y >= height)
		{
			return 0;
		}
		return input[y * width + x];
	}

	private static byte SampleBilinear(byte[] input, int width, int height, double col, double row)
	{
		double x0 = Math.Floor(col);
		double y0 = Math.Floor(row);
		double fx = col - x0;
		double fy = row - y0;
		int x = (int)x0;
		int y = (int)y0;
		if (x < 0 || y < 0 || x + 1 >= width || y + 1 >= height)
		{
			return SampleNearest(input, width, height, col, row);
		}
		double v00 = input[y * width + x];
		double v10 = input[y * width + x + 1];
		double v01 = input[(y + 1) * width + x];
		double v11 = input[(y + 1) * width + x + 1];
		double top = v00 + (v10 - v00) * fx;
		double bottom = v01 + (v11 - v01) * fx;
		double value = top + (bottom - top) * fy;
		return (byte)Math.Round(Math.Max(0, Math.Min(255, value)), MidpointRounding.AwayFromZero);
	}
}
