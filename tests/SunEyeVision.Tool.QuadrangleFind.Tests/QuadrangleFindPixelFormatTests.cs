using System;
using System.Windows.Media;
using HalconDotNet;
using SunEyeVision.Data;
using SunEyeVision.Tool.QuadrangleFind;
using Xunit;

namespace SunEyeVision.Tool.QuadrangleFind.Tests;

/// <summary>
/// 输入位深/彩色自测：工具只迁移了 Mono8 链路，16bit 与 RGB24 必须显式拒绝，
/// 不能按 8 位把 2/3 字节每像素的缓冲静默截断。证据：framework GetPixelFormatByProtocol
/// 会把未知协议码折叠成 Gray8（framework/SunEyeVision.Data/Apps.Data/ImageData.cs:466-478），
/// 因此必须看 DetailedPixelFormat；处置口径同 Caliper / RectFind 等已交付工具。
/// </summary>
public class QuadrangleFindPixelFormatTests
{
	[Fact]
	public void Run_OnUInt16Input_IsRejected()
	{
		NotSupportedException ex = Assert.Throws<NotSupportedException>(() =>
			QuadrangleFindAlgorithm.Run(UInt16Image(), Boxes(), Options()));
		Assert.Contains("Mono8", ex.Message);
	}

	[Fact]
	public void Run_OnRgb24Input_IsRejected()
	{
		NotSupportedException ex = Assert.Throws<NotSupportedException>(() =>
			QuadrangleFindAlgorithm.Run(Rgb24Image(), Boxes(), Options()));
		Assert.Contains("Mono8", ex.Message);
	}

	[Fact]
	public void ToHImage_OnMono8_IsAccepted()
	{
		using HObject image = QuadrangleFindAlgorithm.ToHImage(Mono8Image());
		Assert.NotNull(image);
	}

	private static QuadrangleFindBox[] Boxes()
	{
		return new[]
		{
			new QuadrangleFindBox(16, 8, 24, 8, 0),
			new QuadrangleFindBox(16, 24, 24, 8, 0),
			new QuadrangleFindBox(8, 16, 8, 24, 0),
			new QuadrangleFindBox(24, 16, 8, 24, 0)
		};
	}

	private static QuadrangleFindOptions Options()
	{
		QuadrangleFindOptions options = new QuadrangleFindOptions();
		for (int at = 0; at < 4; at++)
		{
			options.Lines[at] = new QuadrangleFindLineOptions
			{
				FindMode = 1,
				EdgePolarity = 3,
				EdgeThreshold = 15,
				KernelSize = 2,
				CaliperNum = 10,
				RejectNum = 0,
				RejectDist = 5,
				RegionWidth = 5,
				InitType = 2,
				FitFun = 2
			};
		}
		return options;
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
