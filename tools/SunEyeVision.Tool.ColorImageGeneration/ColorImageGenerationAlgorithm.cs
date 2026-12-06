using System;

namespace SunEyeVision.Tool.ColorImageGeneration;

/// <summary>
/// 彩图生成算法：三张灰度图分别作为 R/G/B 通道合成彩色图。
///
/// 已取证（帮助页 GUID-DB8D7B96）：输入 R/G/B 三张灰度图，输出图像格式可选 RGB P3 / RGB C3。
/// 字节排布按原厂协议码（VM.PlatformSDKCS.decompiled.cs:20466-20472、ImageSaveOpenCvHelper.RGB_C3ToRGB_P3）：
/// - RGB C3（35127316）：逐像素交错 R,G,B；
/// - RGB P3（35127329）：R 平面、G 平面、B 平面依次拼接。
/// 输出格式参数 ImageFormat：200 = RGB P3，201 = RGB C3。
/// </summary>
internal static class ColorImageGenerationAlgorithm
{
	public const uint Rgb24C3 = 35127316u;

	public const uint Rgb24P3 = 35127329u;

	public static byte[] Run(byte[] red, byte[] green, byte[] blue, int width, int height, int imageFormat, out uint detailedPixelFormat)
	{
		int pixels = width * height;
		if (red == null || green == null || blue == null || red.Length < pixels || green.Length < pixels || blue.Length < pixels)
		{
			throw new ArgumentException("彩图生成需要三张与输出尺寸一致的单通道灰度图");
		}

		byte[] buffer = new byte[pixels * 3];
		if (imageFormat == 200)
		{
			detailedPixelFormat = Rgb24P3;
			Array.Copy(red, 0, buffer, 0, pixels);
			Array.Copy(green, 0, buffer, pixels, pixels);
			Array.Copy(blue, 0, buffer, pixels * 2, pixels);
			return buffer;
		}
		if (imageFormat == 201)
		{
			detailedPixelFormat = Rgb24C3;
			for (int i = 0; i < pixels; i++)
			{
				buffer[i * 3] = red[i];
				buffer[i * 3 + 1] = green[i];
				buffer[i * 3 + 2] = blue[i];
			}
			return buffer;
		}
		throw new NotSupportedException($"彩图生成输出格式 {imageFormat} 不受支持（原厂取值 200/201）");
	}
}
