using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;
using Xunit;

namespace SunEyeVision.Tool.Inspect.Tests;

/// <summary>
/// 真实 HALCON 运行用例（加密狗在位，本机可跑）：训练参考块 → 分块比对 → 分数/标签/缺陷框，
/// 以及非 Mono8、无 ROI、无模型、尺度请求等显式拒绝路径。
/// </summary>
public class InspectRuntimeTests
{
	private const int Width = 160;
	private const int Height = 120;

	/// <summary>合成一张有结构（非纯色）的 Mono8 图：灰度渐变 + 棋盘 + 圆，保证边缘/灰度块都有区分度。</summary>
	private static byte[] SyntheticImage(out int width, out int height)
	{
		width = Width;
		height = Height;
		byte[] pixels = new byte[Width * Height];
		for (int y = 0; y < Height; y++)
		{
			for (int x = 0; x < Width; x++)
			{
				int value = 40 + (x * 60 / Width) + ((x / 10 + y / 10) % 2 == 0 ? 40 : 0);
				double dx = x - 80;
				double dy = y - 60;
				if (dx * dx + dy * dy < 20 * 20)
				{
					value += 50;
				}
				pixels[y * Width + x] = (byte)Math.Min(255, value);
			}
		}
		return pixels;
	}

	private static InspectTrainImages.Frame Frame(byte[] pixels)
	{
		return new InspectTrainImages.Frame { Width = Width, Height = Height, Pixels = pixels };
	}

	private static InspectModel TrainFullFrameModel(int frameCount = 3)
	{
		byte[] pixels = SyntheticImage(out int width, out int height);
		List<InspectTrainImages.Frame> frames = new List<InspectTrainImages.Frame>();
		for (int index = 0; index < frameCount; index++)
		{
			frames.Add(Frame((byte[])pixels.Clone()));
		}
		InspectRect roi = new InspectRect(width / 2.0, height / 2.0, width, height, 0);
		return InspectTrainer.Build(frames, roi, null, 0, 0, null, 1, roi.CenterX, roi.CenterY);
	}

	private static InspectRect? FullRoi()
	{
		return new InspectRect(Width / 2.0, Height / 2.0, Width, Height, 0);
	}

	private static ImageData ToImage(byte[] pixels, uint detailedPixelFormat = InspectImageOps.Mono8PixelFormat)
	{
		bool gray = detailedPixelFormat == InspectImageOps.Mono8PixelFormat;
		return new ImageData
		{
			Width = Width,
			Height = Height,
			ImageBuffer = pixels,
			PixelFormat = gray ? System.Windows.Media.PixelFormats.Gray8 : System.Windows.Media.PixelFormats.Rgb24,
			DetailedPixelFormat = detailedPixelFormat
		};
	}

	[Fact]
	public void IdenticalImage_ScoresOneAndPasses()
	{
		InspectModel model = TrainFullFrameModel();
		byte[] pixels = SyntheticImage(out _, out _);
		InspectOptions options = new InspectOptions
		{
			AutoBlockFlag = 1,
			FeatureType = InspectFeatureType.Both,
			InspectScore = 0.5,
			BGNoiseRestrainType = 0,
			RestrainThreshold = 0.01
		};

		InspectRunResult result = InspectAlgorithm.Run(ToImage(pixels), model, options, FullRoi(), null, 0, 0);

		Assert.Equal(1, result.InspectStatus);
		Assert.Equal("OK", result.Label);
		Assert.Equal(1.0, result.Score, 3);
		Assert.True(result.DetectRoiNum > 1);
		// 自动分块：块边长 6 → 160/6≈27 列、120/6=20 行，块数按格数计。
		Assert.Equal(27 * 20, result.DetectRoiNum);
	}

	[Fact]
	public void BrightPatch_ProducesNgWithDefectBoxes()
	{
		InspectModel model = TrainFullFrameModel();
		byte[] pixels = SyntheticImage(out _, out _);
		// 在 (120,40) 处加一块 12×12 的亮斑：应落在某几块内并把这些块判 NG。
		for (int y = 34; y < 46; y++)
		{
			for (int x = 114; x < 126; x++)
			{
				pixels[y * Width + x] = 250;
			}
		}
		InspectOptions options = new InspectOptions
		{
			AutoBlockFlag = 1,
			FeatureType = InspectFeatureType.Gray,
			InspectScore = 0.5,
			BGNoiseRestrainType = 0,
			RestrainThreshold = 0.01
		};

		InspectRunResult result = InspectAlgorithm.Run(ToImage(pixels), model, options, FullRoi(), null, 0, 0);

		Assert.Equal(0, result.InspectStatus);
		Assert.Equal("NG", result.Label);
		Assert.True(result.Score < 0.5, $"最差块分数应低于阈值，实际 {result.Score}");
		int defectCount = result.Blocks.FindAll(block => block.Score < result.NgThreshold).Count;
		Assert.InRange(defectCount, 1, 12);
	}

	[Fact]
	public void ManualBlockNum_ChangesBlockCount()
	{
		InspectModel model = TrainFullFrameModel();
		byte[] pixels = SyntheticImage(out _, out _);
		InspectOptions options = new InspectOptions { AutoBlockFlag = 0, BlockNum = 20, FeatureType = InspectFeatureType.Gray };

		InspectRunResult result = InspectAlgorithm.Run(ToImage(pixels), model, options, FullRoi(), null, 0, 0);

		// 块边长 20 → 8 列 × 6 行。
		Assert.Equal(8 * 6, result.DetectRoiNum);
	}

	[Fact]
	public void DownSampleRate_StillRunsAndKeepsStatus()
	{
		InspectModel model = TrainFullFrameModel();
		byte[] pixels = SyntheticImage(out _, out _);
		InspectOptions options = new InspectOptions
		{
			FeatureType = InspectFeatureType.Edge,
			DownSampleRate = 50
		};

		InspectRunResult result = InspectAlgorithm.Run(ToImage(pixels), model, options, FullRoi(), null, 0, 0);

		Assert.Equal(1, result.InspectStatus);
		// 下采样只改比对分辨率：块框按 1/factor 还原后仍约等于最小缺陷尺寸 6 像素。
		Assert.InRange(result.Blocks[0].Rect.Width, 5.0, 7.0);
		Assert.Equal(27 * 20, result.DetectRoiNum);
	}

	[Fact]
	public void NonMono8_IsRejected()
	{
		InspectModel model = TrainFullFrameModel();
		byte[] pixels = SyntheticImage(out _, out _);
		ImageData rgb = ToImage(pixels, 35127316u);
		NotSupportedException error = Assert.Throws<NotSupportedException>(
			() => InspectAlgorithm.Run(rgb, model, new InspectOptions(), null, null, 0, 0));
		Assert.Contains("Mono8", error.Message);
	}

	[Fact]
	public void NoMatchModelAndNoRoi_IsRejected()
	{
		InspectModel model = TrainFullFrameModel();
		byte[] pixels = SyntheticImage(out _, out _);
		InvalidOperationException error = Assert.Throws<InvalidOperationException>(
			() => InspectAlgorithm.Run(ToImage(pixels), model, new InspectOptions(), null, null, 0, 0));
		Assert.Contains("InputROI", error.Message);
	}

	[Fact]
	public void InputRoi_IsUsedWhenNoMatchModel()
	{
		InspectModel model = TrainFullFrameModel();
		// 参考块只覆盖左半幅：训练区域改为左半幅，再用 InputROI 指到左半幅，应与参考一致 → OK。
		byte[] pixels = SyntheticImage(out _, out _);
		InspectRect roi = new InspectRect(40, 60, 80, 120, 0);
		InspectModel half = InspectTrainer.Build(
			new List<InspectTrainImages.Frame> { Frame(pixels) }, roi, null, 0, 0, null, 1, roi.CenterX, roi.CenterY);
		Assert.NotEqual(model.RefWidth, half.RefWidth);

		InspectRunResult result = InspectAlgorithm.Run(
			ToImage((byte[])pixels.Clone()), half, new InspectOptions { FeatureType = InspectFeatureType.Gray },
			new InspectRect(40, 60, 80, 120, 0), null, 0, 0);

		Assert.Equal(1, result.InspectStatus);
		Assert.Equal(80, (int)Math.Round(result.InspRoi.Width));
	}

	[Fact]
	public void ScaleRequest_IsRejected()
	{
		InspectModel model = TrainFullFrameModel();
		byte[] pixels = SyntheticImage(out _, out _);
		NotSupportedException error = Assert.Throws<NotSupportedException>(() => InspectAlgorithm.Run(
			ToImage(pixels),
			model,
			new InspectOptions { MatchScaleStart = 0.8, MatchScaleEnd = 1.2 },
			new InspectRect(80, 60, 160, 120, 0), null, 0, 0));
		Assert.Contains("尺度", error.Message);
	}

	[Fact]
	public void Mask_ExcludingWholeArea_IsRejected()
	{
		InspectModel model = TrainFullFrameModel();
		byte[] pixels = SyntheticImage(out _, out _);
		// 训练掩膜全 0 = 全部不参与检测 → 有效块为 0，显式报错。
		InspectModel masked = InspectModel.Deserialize(model.Serialize());
		masked.Mask = new byte[masked.RefWidth * masked.RefHeight];
		InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => InspectAlgorithm.Run(
			ToImage(pixels), masked, new InspectOptions { FeatureType = InspectFeatureType.Gray },
			new InspectRect(80, 60, 160, 120, 0), null, 0, 0));
		Assert.Contains("有效块为 0", error.Message);
	}

	[Fact]
	public void MatchModel_LocalizesAndMapsRoi()
	{
		byte[] pixels = SyntheticImage(out int width, out int height);
		// 用 HALCON 在左半幅建一个 NCC 模板（模拟 FeaturepatMatchCompatible 的 CreateModel 产物）。
		byte[] matchModel = CreateNccModel(pixels, width, height, 40, 60, 80, 120, 60, 60);
		InspectRect roi = new InspectRect(60, 60, 60, 60, 0);
		InspectModel model = InspectTrainer.Build(
			new List<InspectTrainImages.Frame> { Frame(pixels) }, roi, null, 0, 0, matchModel, 1, 60, 60);
		Assert.True(model.HasMatchModel);

		InspectRunResult result = InspectAlgorithm.Run(
			ToImage((byte[])pixels.Clone()), model, new InspectOptions { FeatureType = InspectFeatureType.Gray },
			null, null, 0, 0);

		Assert.Equal(1, result.MatchStatus);
		Assert.True(result.HasMatchBox);
		Assert.Equal(1, result.InspectStatus);
		Assert.InRange(result.MatchBox.CenterX, 30, 50);
		Assert.InRange(result.MatchBox.CenterY, 50, 70);
	}

	private static byte[] CreateNccModel(byte[] pixels, int width, int height,
		int roiCenterX, int roiCenterY, int roiWidth, int roiHeight, double fixX, double fixY)
	{
		GCHandle handle = GCHandle.Alloc(pixels, GCHandleType.Pinned);
		HObject image;
		try
		{
			HOperatorSet.GenImage1(out image, "byte", width, height, handle.AddrOfPinnedObject());
		}
		finally
		{
			handle.Free();
		}
		try
		{
			HOperatorSet.GenRectangle2(out HObject region, roiCenterY, roiCenterX, 0, roiWidth / 2.0, roiHeight / 2.0);
			try
			{
				HOperatorSet.ReduceDomain(image, region, out HObject reduced);
				try
				{
					HOperatorSet.CreateNccModel(reduced, "auto", -0.1, 0.2, 0.01, "use_polarity", out HTuple modelId);
					try
					{
						HOperatorSet.SetNccModelOrigin(modelId, fixY - roiCenterY, fixX - roiCenterX);
						HOperatorSet.SerializeNccModel(modelId, out HTuple item);
						try
						{
							HOperatorSet.GetSerializedItemPtr(item, out HTuple pointer, out HTuple size);
							try
							{
								byte[] bytes = new byte[size.I];
								Marshal.Copy(pointer.IP, bytes, 0, bytes.Length);
								return bytes;
							}
							finally
							{
								pointer.Dispose();
								size.Dispose();
							}
						}
						finally
						{
							HOperatorSet.ClearSerializedItem(item);
							item.Dispose();
						}
					}
					finally
					{
						HOperatorSet.ClearNccModel(modelId);
						modelId.Dispose();
					}
				}
				finally
				{
					reduced.Dispose();
				}
			}
			finally
			{
				region.Dispose();
			}
		}
		finally
		{
			image.Dispose();
		}
	}
}
