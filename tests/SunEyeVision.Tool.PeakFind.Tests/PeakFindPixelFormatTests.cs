using System;
using System.Collections.Generic;
using System.Windows.Media;
using HalconDotNet;
using SunEyeVision.Data;
using SunEyeVision.Tool.PeakFind;
using Xunit;

namespace SunEyeVision.Tool.PeakFind.Tests;

/// <summary>
/// 输入位深/彩色自测：工具只迁移了 Mono8 链路，16bit 与 RGB24 必须显式拒绝，
/// 不能按 8 位把 2/3 字节每像素的缓冲静默截断。证据：framework GetPixelFormatByProtocol
/// 会把未知协议码折叠成 Gray8（framework/SunEyeVision.Data/Apps.Data/ImageData.cs:466-478），
/// 因此必须看 DetailedPixelFormat；处置口径同 AffineTransform/BoxFilter 等已交付工具。
/// </summary>
public class PeakFindPixelFormatTests
{
	[Fact]
	public void Run_OnUInt16Input_IsRejected()
	{
		NotSupportedException ex = Assert.Throws<NotSupportedException>(() =>
			PeakFindAlgorithm.Run(UInt16Image(), null, new PeakFindBox(16, 16, 20, 20, 0), Options(), Blind()));
		Assert.Contains("Mono8", ex.Message);
	}

	[Fact]
	public void Run_OnRgb24Input_IsRejected()
	{
		NotSupportedException ex = Assert.Throws<NotSupportedException>(() =>
			PeakFindAlgorithm.Run(Rgb24Image(), null, new PeakFindBox(16, 16, 20, 20, 0), Options(), Blind()));
		Assert.Contains("Mono8", ex.Message);
	}

	[Fact]
	public void ToHImage_OnMono8_IsAccepted()
	{
		using HObject image = PeakFindAlgorithm.ToHImage(Mono8Image());
		Assert.NotNull(image);
	}

	private static List<(float[] Xs, float[] Ys)> Blind()
	{
		return new List<(float[] Xs, float[] Ys)>();
	}

	private static PeakFindOptions Options()
	{
		return new PeakFindOptions
		{
			HalfKernelSize = 1,
			ContrastTH = 30,
			EdgePolarity = 1,
			ScanWidth = 1,
			NumLimitEnable = false
		};
	}

	private static ImageData UInt16Image()
	{
		return new ImageData
		{
			Width = 32,
			Height = 32,
			Size = 32 * 32 * 2,
			ImageBuffer = new byte[32 * 32 * 2],
			PixelFormat = PixelFormats.Gray16,
			DetailedPixelFormat = 17825799u
		};
	}

	private static ImageData Rgb24Image()
	{
		return new ImageData(32, 32, new byte[32 * 32 * 3], "rgb24");
	}

	private static ImageData Mono8Image()
	{
		return new ImageData(32, 32, new byte[32 * 32], "gray8");
	}
}
