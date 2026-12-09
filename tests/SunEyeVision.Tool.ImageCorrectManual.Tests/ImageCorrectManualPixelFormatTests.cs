using System;
using System.Windows.Media;
using SunEyeVision.Data;
using SunEyeVision.Tool.ImageCorrectManual;
using Xunit;

namespace SunEyeVision.Tool.ImageCorrectManual.Tests;

/// <summary>
/// 非 8 位输入自测：本工具支持 Mono8 与交织 RGB24（转灰）；16bit（2 字节/像素）会被 framework
/// 折叠成 Gray8 后在 Gray8 分支静默截断，RGB24_P3（三平面）与交织 RGB24 共用 PixelFormat，
/// 两者都必须按 DetailedPixelFormat 显式拒绝（证据：ImageData.cs:466-478 的协议码折叠）。
/// </summary>
public class ImageCorrectManualPixelFormatTests
{
	[Fact]
	public void Run_OnUInt16Input_IsRejected()
	{
		NotSupportedException ex = Assert.Throws<NotSupportedException>(() =>
			ImageCorrectManualAlgorithm.Run(UInt16Image(), 0, 0));
		Assert.Contains("16bit", ex.Message);
	}

	[Fact]
	public void Run_OnRgb24Planar_IsRejected()
	{
		NotSupportedException ex = Assert.Throws<NotSupportedException>(() =>
			ImageCorrectManualAlgorithm.Run(Rgb24PlanarImage(), 0, 0));
		Assert.Contains("RGB24_P3", ex.Message);
	}

	[Fact]
	public void ToGrayBytes_OnInterleavedRgb24_IsAccepted()
	{
		// 2 像素交织 RGB：红、绿。应正常转成 2 个灰度值而非被拒绝。
		ImageData image = new ImageData(2, 1, new byte[] { 255, 0, 0, 0, 255, 0 }, "rgb24");

		byte[] gray = ImageCorrectManualAlgorithm.ToGrayBytes(image);

		Assert.Equal(2, gray.Length);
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
			Width = 16,
			Height = 16,
			Size = 16 * 16 * 3,
			ImageBuffer = new byte[16 * 16 * 3],
			PixelFormat = PixelFormats.Rgb24,
			DetailedPixelFormat = 35127329u
		};
	}
}
