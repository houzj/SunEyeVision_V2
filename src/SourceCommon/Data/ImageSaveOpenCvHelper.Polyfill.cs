using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using OpenCvSharp;

namespace SunEyeVision.SourceCommon.Data.Common;

/// <summary>
/// 原厂 <c>Cv2.PutTextZh</c> 由定制 OpenCvSharp 原生导出（OpenCvSharpExtern）提供，托管 OpenCvSharp 无此算子。
/// 本文件以 WPF 文字渲染补齐同一调用语义，供原厂 <see cref="ImageSaveOpenCvHelper"/> 原样调用。
/// </summary>
public static partial class ImageSaveOpenCvHelper
{
	private static void PutTextZh(Mat img, string text, OpenCvSharp.Point org, int fontHeight, Scalar color, string typeface, bool italic, bool underline)
	{
		if (img == null || string.IsNullOrEmpty(text))
		{
			return;
		}
		if (img.Depth() != MatType.CV_8U)
		{
			throw new NotSupportedException($"PutTextZh 仅支持 8 位图像，当前深度: {img.Depth()}");
		}
		double emSize = Math.Max(1.0, fontHeight / 1.3333333);
		FontFamily family = new FontFamily(string.IsNullOrWhiteSpace(typeface) ? "微软雅黑" : typeface);
		Typeface face = new Typeface(family, italic ? FontStyles.Italic : FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		byte blue = (byte)Math.Clamp(color.Val0, 0.0, 255.0);
		byte green = (byte)Math.Clamp(color.Val1, 0.0, 255.0);
		byte red = (byte)Math.Clamp(color.Val2, 0.0, 255.0);
		SolidColorBrush brush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(red, green, blue));
		brush.Freeze();
		FormattedText formatted = new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, face, emSize, brush, 1.0);
		if (underline)
		{
			formatted.SetTextDecorations(TextDecorations.Underline);
		}
		int textWidth = (int)Math.Ceiling(formatted.Width);
		int textHeight = (int)Math.Ceiling(formatted.Height);
		if (textWidth <= 0 || textHeight <= 0)
		{
			return;
		}
		RenderTargetBitmap bitmap = new RenderTargetBitmap(textWidth, textHeight, 96.0, 96.0, PixelFormats.Pbgra32);
		DrawingVisual visual = new DrawingVisual();
		using (DrawingContext context = visual.RenderOpen())
		{
			context.DrawText(formatted, new System.Windows.Point(0.0, 0.0));
		}
		bitmap.Render(visual);
		int stride = textWidth * 4;
		byte[] pixels = new byte[stride * textHeight];
		bitmap.CopyPixels(pixels, stride, 0);
		int originX = (int)Math.Round((double)org.X);
		int originY = (int)Math.Round((double)org.Y);
		int imageWidth = img.Width;
		int imageHeight = img.Height;
		int channels = img.Channels();
		unsafe
		{
			byte* imageData = (byte*)img.Data.ToPointer();
			long step = img.Step();
			for (int row = 0; row < textHeight; row++)
			{
				int targetY = originY + row;
				if (targetY < 0 || targetY >= imageHeight)
				{
					continue;
				}
				byte* targetRow = imageData + targetY * step;
				int sourceRow = row * stride;
				for (int column = 0; column < textWidth; column++)
				{
					int targetX = originX + column;
					if (targetX < 0 || targetX >= imageWidth)
					{
						continue;
					}
					int sourceIndex = sourceRow + column * 4;
					int alpha = pixels[sourceIndex + 3];
					if (alpha == 0)
					{
						continue;
					}
					byte* target = targetRow + targetX * channels;
					byte sourceBlue = pixels[sourceIndex];
					byte sourceGreen = pixels[sourceIndex + 1];
					byte sourceRed = pixels[sourceIndex + 2];
					if (channels == 1)
					{
						byte luminance = (byte)((sourceBlue * 114 + sourceGreen * 587 + sourceRed * 299) / 1000);
						target[0] = Blend(luminance, target[0], alpha);
						continue;
					}
					if (alpha == 255)
					{
						target[0] = sourceBlue;
						target[1] = sourceGreen;
						target[2] = sourceRed;
					}
					else
					{
						target[0] = Blend(sourceBlue, target[0], alpha);
						target[1] = Blend(sourceGreen, target[1], alpha);
						target[2] = Blend(sourceRed, target[2], alpha);
					}
					if (channels == 4)
					{
						target[3] = Blend((byte)alpha, target[3], alpha);
					}
				}
			}
		}
	}

	private static byte Blend(byte source, byte destination, int alpha)
	{
		int value = source + destination * (255 - alpha) / 255;
		return (byte)(value > 255 ? 255 : value);
	}
}
