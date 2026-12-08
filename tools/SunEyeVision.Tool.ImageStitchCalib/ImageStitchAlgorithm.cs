using System;
using System.Collections.Generic;
using System.Windows.Media;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ImageStitchCalib;

/// <summary>
/// 硬拼接单帧输入：图像 + 可选 ROI（像素口径，与原厂 GetHardStitchRoi 一致）。
/// </summary>
public sealed class StitchFrame
{
	public ImageData Image { get; set; }

	/// <summary>是否带有效 ROI；false 表示按整图拼接（原厂 ROI 未连接时的比例默认 0.5/0.5/1/1）。</summary>
	public bool HasRoi { get; set; }

	public double CenterX { get; set; }

	public double CenterY { get; set; }

	public double Width { get; set; }

	public double Height { get; set; }

	public double AngleDeg { get; set; }
}

/// <summary>
/// 硬拼接算法（原厂 StitchType=2 路径）。
///
/// 证据（原生 IMVSImgStitchCalibModu.dll SHA256 7389b09c399a3834f2f0f0969934a1359f61a84024d0029dc86862dbdf295712）：
/// <list type="bullet">
/// <item>GetHardStitchRoi @0x18000c680：ROI 中心/宽高换算落点，
///   左边界 = (int)(centerX - width * 0.5f)（常量 0x18001ed60 = 0.5f 实测）；左边界为负时裁掉，
///   最终宽度 = (int)(left + width)（对应 c680:282-301）；角度非 0 返回 0xe0000001（不支持旋转）。</item>
/// <item>ProcessHard @0x18000cde0：StitchDirection=1(X) 要求各图高度一致、总宽为各有效宽之和、逐行拷贝
///   （cde0:388-427，行内列偏移 local_158 每图累加 width*bpp）；StitchDirection=2(Y) 要求各图宽字节一致、
///   总高为各有效高之和（cde0:362-386 整块路径与 388-427 逐行路径等价）。</item>
/// <item>像素格式：灰度 1 字节/像素、24 位 3 字节/像素（Process 0x18000e6c0:151/188 两条分支）；
///   混用返回 0xe0000503（e6c0:163），尺寸不一致返回 0xe0000502，角度非 0 返回 0xe0000001。</item>
/// </list>
/// 本方把原厂错误码转成异常（报错优先，不静默降级）。
/// </summary>
public static class ImageStitchAlgorithm
{
	public const int DirectionX = 1;

	public const int DirectionY = 2;

	/// <summary>原厂 IMVSImgStitchCalibModu.xml 声明 OutputImage 的像素格式常量（0x01080001）。</summary>
	public const uint Mono8PixelFormat = 17301505u;

	private const int BytesPerChannel = 3;

	/// <summary>
	/// 按方向把多帧顺序拼成一张图。帧数必须 ≥ 2（原厂参数 MinValue=2），
	/// 每帧按 ROI 取有效区域（无 ROI 即整图），不支持带角度 ROI（原厂同样拒绝）。
	/// </summary>
	public static ImageData Stitch(List<StitchFrame> frames, int direction)
	{
		if (frames == null || frames.Count < 2)
		{
			throw new InvalidOperationException($"硬拼接至少需要 2 帧图像（实际 {frames?.Count ?? 0} 帧）");
		}
		if (direction != DirectionX && direction != DirectionY)
		{
			throw new InvalidOperationException($"硬拼接方向取值非法：{direction}（原厂枚举 1=X方向、2=Y方向）");
		}

		for (int i = 0; i < frames.Count; i++)
		{
			if (frames[i]?.Image?.ImageBuffer == null)
			{
				throw new InvalidOperationException($"图像拼接第 {i + 1} 帧图像为空");
			}
		}

		bool isColor = frames[0].Image.PixelFormat == PixelFormats.Rgb24;
		if (!isColor && frames[0].Image.PixelFormat != PixelFormats.Gray8)
		{
			throw new NotSupportedException($"图像拼接当前只迁移了 Gray8 / Rgb24 像素格式（输入 {frames[0].Image.PixelFormat}）");
		}
		int bytesPerPixel = isColor ? BytesPerChannel : 1;

		Rect[] rects = new Rect[frames.Count];
		for (int i = 0; i < frames.Count; i++)
		{
			StitchFrame frame = frames[i];
			if ((frame.Image.PixelFormat == PixelFormats.Rgb24) != isColor)
			{
				throw new InvalidOperationException("图像拼接要求所有输入图像像素格式一致（原厂返回 0xe0000503）");
			}
			rects[i] = ComputeEffectiveRect(frame);
			if (rects[i].Width < 1 || rects[i].Height < 1)
			{
				throw new InvalidOperationException(
					$"图像拼接第 {i + 1} 帧 ROI 有效区域为空（原厂 GetHardStitchRoi 返回 0xe0000001）");
			}
		}

		int width;
		int height;
		int step;
		if (direction == DirectionX)
		{
			int firstHeight = frames[0].Image.Height;
			for (int i = 1; i < frames.Count; i++)
			{
				if (frames[i].Image.Height != firstHeight)
				{
					throw new InvalidOperationException(
						$"X 方向硬拼接要求各图高度一致（第 {i + 1} 帧高 {frames[i].Image.Height}，首帧 {firstHeight}；原厂返回 0xe0000502）");
				}
			}
			height = firstHeight;
			width = 0;
			for (int i = 0; i < rects.Length; i++)
			{
				width += rects[i].Width;
			}
			step = width * bytesPerPixel;
		}
		else
		{
			int firstWidth = frames[0].Image.Width;
			for (int i = 1; i < frames.Count; i++)
			{
				if (frames[i].Image.Width != firstWidth)
				{
					throw new InvalidOperationException(
						$"Y 方向硬拼接要求各图宽度一致（第 {i + 1} 帧宽 {frames[i].Image.Width}，首帧 {firstWidth}；原厂返回 0xe0000502）");
				}
			}
			width = firstWidth;
			height = 0;
			for (int i = 0; i < rects.Length; i++)
			{
				height += rects[i].Height;
			}
			step = width * bytesPerPixel;
		}

		byte[] buffer = new byte[checked(step * height)];
		int rowOffset = 0;
		int columnOffset = 0;
		for (int i = 0; i < frames.Count; i++)
		{
			ImageData image = frames[i].Image;
			Rect rect = rects[i];
			int imageStep = image.Width * bytesPerPixel;
			int copyWidthBytes = rect.Width * bytesPerPixel;
			int sourceColumn = rect.X * bytesPerPixel;
			for (int row = 0; row < rect.Height; row++)
			{
				int source = (rect.Y + row) * imageStep + sourceColumn;
				int target = (direction == DirectionX)
					? (rowOffset + row) * step + columnOffset
					: (rowOffset + row) * step;
				Buffer.BlockCopy(image.ImageBuffer, source, buffer, target, copyWidthBytes);
			}
			if (direction == DirectionX)
			{
				columnOffset += copyWidthBytes;
			}
			else
			{
				rowOffset += rect.Height;
			}
		}

		return new ImageData
		{
			Width = width,
			Height = height,
			ImageBuffer = buffer,
			Size = buffer.Length,
			PixelFormat = isColor ? PixelFormats.Rgb24 : PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
	}

	/// <summary>
	/// 有效区域（原厂 c680:282-301）：左/上 = (int)(center - size * 0.5)，越界裁到 0 并收缩尺寸。
	/// 无 ROI 即整图；带角度直接拒绝（原厂 c680:278-280 返回 0xe0000001）。
	/// </summary>
	private static Rect ComputeEffectiveRect(StitchFrame frame)
	{
		ImageData image = frame.Image;
		double centerX;
		double centerY;
		double width;
		double height;
		if (frame.HasRoi)
		{
			if (frame.AngleDeg != 0)
			{
				throw new NotSupportedException("图像拼接尚未迁移带角度 ROI 的硬拼接（原厂返回 0xe0000001）");
			}
			centerX = frame.CenterX;
			centerY = frame.CenterY;
			width = frame.Width;
			height = frame.Height;
		}
		else
		{
			centerX = image.Width * 0.5;
			centerY = image.Height * 0.5;
			width = image.Width;
			height = image.Height;
		}

		int left = (int)(centerX - width * 0.5);
		int effectiveWidth;
		if (left < 0)
		{
			effectiveWidth = (int)(width + left);
			left = 0;
		}
		else
		{
			effectiveWidth = (int)width;
		}
		int top = (int)(centerY - height * 0.5);
		int effectiveHeight;
		if (top < 0)
		{
			effectiveHeight = (int)(height + top);
			top = 0;
		}
		else
		{
			effectiveHeight = (int)height;
		}

		effectiveWidth = Math.Min(effectiveWidth, image.Width - left);
		effectiveHeight = Math.Min(effectiveHeight, image.Height - top);
		return new Rect(left, top, Math.Max(0, effectiveWidth), Math.Max(0, effectiveHeight));
	}

	/// <summary>整块矩形（像素口径）。</summary>
	private readonly struct Rect
	{
		public Rect(int x, int y, int width, int height)
		{
			X = x;
			Y = y;
			Width = width;
			Height = height;
		}

		public int X { get; }

		public int Y { get; }

		public int Width { get; }

		public int Height { get; }
	}
}
