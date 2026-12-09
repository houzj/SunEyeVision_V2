using System;
using System.Windows.Media;
using SunEyeVision.Data;
using SunEyeVision.Tool.ColorSegment;
using Xunit;

namespace SunEyeVision.Tool.ColorSegment.Tests;

/// <summary>
/// 非 8 位/平面格式输入自测，核对与声明一致：
/// - 16bit 灰度不是 RGB，被现有 Rgb24 检查显式拒绝；
/// - RGB24_P3 是三平面，却与交织 RGB24 同为 PixelFormat=Rgb24，按交织读取会静默错位，必须显式拒绝。
/// 证据：framework GetPixelFormatByProtocol 把未知码折叠成 Gray8 / P3 折叠成 Rgb24（ImageData.cs:466-478）。
/// </summary>
public class ColorSegmentPixelFormatTests
{
	[Fact]
	public void Run_OnUInt16Input_IsRejected()
	{
		Assert.Throws<NotSupportedException>(() =>
			ColorSegmentAlgorithm.Run(UInt16Image(), ColorSegmentRoi.FullFrame(), new ColorSegmentOptions()));
	}

	[Fact]
	public void Run_OnRgb24Planar_IsRejected()
	{
		NotSupportedException ex = Assert.Throws<NotSupportedException>(() =>
			ColorSegmentAlgorithm.Run(Rgb24PlanarImage(), ColorSegmentRoi.FullFrame(), new ColorSegmentOptions()));
		Assert.Contains("RGB24_P3", ex.Message);
	}

	private static ImageData UInt16Image()
	{
		return new ImageData
		{
			Width = 16,
			Height = 16,
			Size = 16 * 16 * 2,
			ImageBuffer = new byte[16 * 16 * 2],
			PixelFormat = PixelFormats.Gray16,
			DetailedPixelFormat = 17825799u
		};
	}

	private static ImageData Rgb24PlanarImage()
	{
		return new ImageData
		{
			Width = 8,
			Height = 8,
			Size = 8 * 8 * 3,
			ImageBuffer = new byte[8 * 8 * 3],
			PixelFormat = PixelFormats.Rgb24,
			DetailedPixelFormat = ColorSegmentAlgorithm.Rgb24P3PixelFormat
		};
	}
}
