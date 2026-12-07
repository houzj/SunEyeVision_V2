using System;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.AffineTransform;

/// <summary>仿射变换参数快照（一次执行内不变）。</summary>
internal sealed class AffineOptions
{
	public int TransformationType;   // 1 剪裁缩放 2 镜像 3 平移（IMVSAffineTransformModuAlgorithmTab.xml EnumEntrys）
	public double Scale;             // 尺度，仅在剪裁缩放生效
	public double Aspect;            // 宽高比，仅在剪裁缩放生效
	public int Interpolation;        // 1 最邻近 2 双线性
	public int ExtensionType;        // 1 常数 2 临近复制（仅剪裁缩放可见）
	public int ExtensionValue;       // 填充值（0..255）
	public int MirrorOrientation;    // 1 水平 2 垂直 3 水平垂直
	public int MoveX;                // 正数向左，负数向右
	public int MoveY;                // 正数向上，负数向下
	public bool LockOutputImageSize;
	public int Width;
	public int Height;
}

/// <summary>输入 ROI（像素中心 / 像素宽高 / 角度，角度按原厂口径顺时针为正）。</summary>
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
/// 仿射变换（原厂 ImageProcessing/IMVSAffineTransformModu）。
///
/// 原厂行为见帮助 Applications/Help/CH/GUID-D920C1E1-C9C2-4F1C-9EB6-55218D27430E.html：
/// - 剪裁缩放：先取 ROI 内目标的最小外接矩形并把该矩形转正裁出（矩形在图像外按填充方式补齐），
///   再按 DstH = CropH * scale、DstW = CropW * scale * aspect 缩放（图 3 公式原样）。
/// - 平移：像素矩阵整体平移，移动区域用 0 填充；X 正数向左、Y 正数向上。
/// - 镜像：水平＝左右翻转、垂直＝上下翻转、水平垂直＝两者先后各做一次。
/// 角度定义：检测区域角度顺时针为正、逆时针为负（帮助“模块结果”），故 ROI 转正为顺时针 -angle。
/// 参数键与原生 IMVSAffineTransformModu.dll 读取的字符串一致（TransformationType/Scale/Aspect/
/// Interpolation/ExtensionType/ExtensionValue/MirrorOrientation/MoveXValue/MoveYValue/
/// LockOutputImageSize/WidthValue/HeightValue）。RotateAngle 属原厂注释掉的 Rotation 类型，本轮不实现。
/// </summary>
internal static class AffineTransformAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;

	public static ImageData Run(ImageData source, RoiRect roi, AffineOptions options, out RoiRect outputRoi)
	{
		if (source == null || source.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(source));
		}
		if (source.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"仿射变换当前只迁移了 Mono8 输入（输入像素格式 {source.DetailedPixelFormat}）");
		}
		if (options.Interpolation != 1 && options.Interpolation != 2)
		{
			throw new NotSupportedException($"仿射变换插值方式 {options.Interpolation} 不受支持（原厂取值 1/2）");
		}
		if (options.ExtensionType != 1 && options.ExtensionType != 2)
		{
			throw new NotSupportedException($"仿射变换填充方式 {options.ExtensionType} 不受支持（原厂取值 1/2）");
		}

		int srcWidth = source.Width;
		int srcHeight = source.Height;
		int canvasWidth = options.LockOutputImageSize ? options.Width : srcWidth;
		int canvasHeight = options.LockOutputImageSize ? options.Height : srcHeight;
		if (canvasWidth <= 0 || canvasHeight <= 0)
		{
			throw new InvalidOperationException($"仿射变换输出尺寸非法：{canvasWidth}x{canvasHeight}");
		}

		byte[] buffer = new byte[canvasWidth * canvasHeight];
		byte[] src = source.ImageBuffer;
		bool copyBorder = options.ExtensionType == 2;
		byte fill = (byte)Math.Clamp(options.ExtensionValue, 0, 255);
		int interpolation = options.Interpolation;

		switch (options.TransformationType)
		{
			case 1:
			{
				// 剪裁缩放：ROI 转正裁出 CropW×CropH，再按 scale/aspect 缩放到输出尺寸。
				double cropWidth = Math.Max(1.0, roi.Width);
				double cropHeight = Math.Max(1.0, roi.Height);
				int dstWidth = canvasWidth;
				int dstHeight = canvasHeight;
				if (!options.LockOutputImageSize)
				{
					dstWidth = Math.Max(1, (int)Math.Round(cropWidth * options.Scale * options.Aspect));
					dstHeight = Math.Max(1, (int)Math.Round(cropHeight * options.Scale));
				}
				canvasWidth = dstWidth;
				canvasHeight = dstHeight;
				buffer = new byte[canvasWidth * canvasHeight];

				double scaleX = dstWidth / cropWidth;
				double scaleY = dstHeight / cropHeight;
				double radians = roi.AngleDeg * Math.PI / 180.0;
				double cos = Math.Cos(radians);
				double sin = Math.Sin(radians);
				double outCenterX = dstWidth / 2.0;
				double outCenterY = dstHeight / 2.0;
				for (int y = 0; y < dstHeight; y++)
				{
					double v = (y + 0.5 - outCenterY) / scaleY;
					int row = y * dstWidth;
					for (int x = 0; x < dstWidth; x++)
					{
						double u = (x + 0.5 - outCenterX) / scaleX;
						double srcX = roi.CenterX + cos * u - sin * v;
						double srcY = roi.CenterY + sin * u + cos * v;
						buffer[row + x] = Sample(src, srcWidth, srcHeight, srcX, srcY, interpolation, copyBorder, fill);
					}
				}
				outputRoi = new RoiRect(dstWidth / 2.0, dstHeight / 2.0, dstWidth, dstHeight, 0);
				break;
			}
			case 2:
			{
				bool horizontal = options.MirrorOrientation == 1 || options.MirrorOrientation == 3;
				bool vertical = options.MirrorOrientation == 2 || options.MirrorOrientation == 3;
				if (!horizontal && !vertical)
				{
					throw new NotSupportedException($"仿射变换镜像方向 {options.MirrorOrientation} 不受支持（原厂取值 1/2/3）");
				}
				for (int y = 0; y < canvasHeight; y++)
				{
					double srcY = vertical ? srcHeight - (y + 0.5) : y + 0.5;
					int row = y * canvasWidth;
					for (int x = 0; x < canvasWidth; x++)
					{
						double srcX = horizontal ? srcWidth - (x + 0.5) : x + 0.5;
						buffer[row + x] = Sample(src, srcWidth, srcHeight, srcX, srcY, interpolation, copyBorder, fill);
					}
				}
				double angle = horizontal ^ vertical ? -roi.AngleDeg : roi.AngleDeg;
				outputRoi = new RoiRect(
					horizontal ? srcWidth - roi.CenterX : roi.CenterX,
					vertical ? srcHeight - roi.CenterY : roi.CenterY,
					roi.Width,
					roi.Height,
					angle);
				break;
			}
			case 3:
			{
				for (int y = 0; y < canvasHeight; y++)
				{
					double srcY = y + 0.5 + options.MoveY;
					int row = y * canvasWidth;
					for (int x = 0; x < canvasWidth; x++)
					{
						double srcX = x + 0.5 + options.MoveX;
						buffer[row + x] = Sample(src, srcWidth, srcHeight, srcX, srcY, interpolation, copyBorder, fill);
					}
				}
				outputRoi = new RoiRect(roi.CenterX - options.MoveX, roi.CenterY - options.MoveY, roi.Width, roi.Height, roi.AngleDeg);
				break;
			}
			default:
				throw new NotSupportedException($"仿射变换类型 {options.TransformationType} 不受支持（原厂取值 1/2/3）");
		}

		return new ImageData
		{
			Width = canvasWidth,
			Height = canvasHeight,
			ImageBuffer = buffer,
			Size = buffer.Length,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
	}

	/// <summary>按连续坐标（像素中心 i+0.5）采样；图像外按填充方式取填充值或复制最近边界。</summary>
	private static byte Sample(byte[] src, int width, int height, double x, double y, int interpolation, bool copyBorder, byte fill)
	{
		bool outside = x < 0 || x > width || y < 0 || y > height;
		if (outside)
		{
			if (!copyBorder)
			{
				return fill;
			}
			x = Math.Clamp(x, 0, width);
			y = Math.Clamp(y, 0, height);
		}
		if (interpolation == 1)
		{
			int ix = Math.Clamp((int)Math.Floor(x), 0, width - 1);
			int iy = Math.Clamp((int)Math.Floor(y), 0, height - 1);
			return src[iy * width + ix];
		}
		double fx = x - 0.5;
		double fy = y - 0.5;
		int x0 = (int)Math.Floor(fx);
		int y0 = (int)Math.Floor(fy);
		double tx = fx - x0;
		double ty = fy - y0;
		double v00 = At(src, width, height, x0, y0, copyBorder, fill);
		double v10 = At(src, width, height, x0 + 1, y0, copyBorder, fill);
		double v01 = At(src, width, height, x0, y0 + 1, copyBorder, fill);
		double v11 = At(src, width, height, x0 + 1, y0 + 1, copyBorder, fill);
		double top = v00 + (v10 - v00) * tx;
		double bottom = v01 + (v11 - v01) * tx;
		return (byte)Math.Clamp((int)Math.Round(top + (bottom - top) * ty), 0, 255);
	}

	private static double At(byte[] src, int width, int height, int x, int y, bool copyBorder, byte fill)
	{
		if (copyBorder)
		{
			x = Math.Clamp(x, 0, width - 1);
			y = Math.Clamp(y, 0, height - 1);
			return src[y * width + x];
		}
		if (x < 0 || x >= width || y < 0 || y >= height)
		{
			return fill;
		}
		return src[y * width + x];
	}
}
