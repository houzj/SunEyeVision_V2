using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace SunEyeVision.Tool.Inspect.Tests;

/// <summary>模型容器与训练图列表的往返/拒绝用例（纯逻辑，不依赖 HALCON）。</summary>
public class InspectModelTests
{
	private static InspectModel SampleModel()
	{
		return new InspectModel
		{
			TrainingWidth = 64,
			TrainingHeight = 32,
			RoiCenterX = 32,
			RoiCenterY = 16,
			RoiWidth = 40,
			RoiHeight = 20,
			RoiAngleDeg = 0,
			FixPointX = 32,
			FixPointY = 16,
			MatchBoxWidth = 0,
			MatchBoxHeight = 0,
			MatchPolarity = 1,
			RefWidth = 40,
			RefHeight = 20,
			RefPixels = new byte[40 * 20],
			Mask = Array.Empty<byte>()
		};
	}

	[Fact]
	public void Model_RoundTripsThroughContainer()
	{
		InspectModel original = SampleModel();
		for (int index = 0; index < original.RefPixels.Length; index++)
		{
			original.RefPixels[index] = (byte)(index % 251);
		}
		original.Mask = new byte[original.RefPixels.Length];
		original.Mask[3] = 1;

		byte[] bytes = original.Serialize();
		Assert.True(InspectModel.IsContainer(bytes));
		InspectModel restored = InspectModel.Deserialize(bytes);
		Assert.Equal(original.TrainingWidth, restored.TrainingWidth);
		Assert.Equal(original.RoiWidth, restored.RoiWidth);
		Assert.Equal(original.RoiAngleDeg, restored.RoiAngleDeg);
		Assert.Equal(original.FixPointX, restored.FixPointX);
		Assert.Equal(original.RefWidth, restored.RefWidth);
		Assert.Equal(original.RefPixels, restored.RefPixels);
		Assert.Equal(original.Mask, restored.Mask);
		Assert.False(restored.HasMatchModel);
	}

	[Fact]
	public void Model_RejectsForeignBytes()
	{
		byte[] garbage = Encoding.ASCII.GetBytes("SEVENOTX" + new string('0', 64));
		Assert.False(InspectModel.IsContainer(garbage));
		InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => InspectModel.Deserialize(garbage));
		Assert.Contains("SEVEINS1", error.Message);
	}

	[Fact]
	public void Model_RejectsTruncatedContainer()
	{
		byte[] bytes = SampleModel().Serialize();
		byte[] truncated = new byte[16];
		Array.Copy(bytes, truncated, truncated.Length);
		InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => InspectModel.Deserialize(truncated));
		Assert.Contains("截断", error.Message);
	}

	[Fact]
	public void Model_ValidateRejectsPixelCountMismatch()
	{
		InspectModel model = SampleModel();
		model.RefPixels = new byte[10];
		InvalidOperationException error = Assert.Throws<InvalidOperationException>(model.Validate);
		Assert.Contains("参考图字节数不匹配", error.Message);
	}

	private static InspectTrainImages SampleImages(int count)
	{
		InspectTrainImages images = new InspectTrainImages();
		for (int index = 0; index < count; index++)
		{
			byte[] pixels = new byte[16 * 8];
			for (int i = 0; i < pixels.Length; i++)
			{
				pixels[i] = (byte)((i + index) % 200);
			}
			images.Frames.Add(new InspectTrainImages.Frame { Width = 16, Height = 8, Pixels = pixels });
		}
		return images;
	}

	[Fact]
	public void TrainImages_RoundTrip()
	{
		InspectTrainImages original = SampleImages(3);
		byte[] bytes = original.Serialize();
		Assert.True(InspectTrainImages.IsContainer(bytes));
		InspectTrainImages restored = InspectTrainImages.Deserialize(bytes);
		Assert.Equal(3, restored.Frames.Count);
		Assert.Equal(original.Frames[2].Pixels, restored.Frames[2].Pixels);
	}

	[Fact]
	public void TrainImages_RejectForeignBytes()
	{
		Assert.False(InspectTrainImages.IsContainer(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 }));
		InvalidOperationException error = Assert.Throws<InvalidOperationException>(
			() => InspectTrainImages.Deserialize(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }));
		Assert.Contains("SEVEITR1", error.Message);
	}

	[Fact]
	public void Options_AutoBlockUsesSixAndManualUsesBlockNum()
	{
		InspectOptions options = new InspectOptions { AutoBlockFlag = 1, BlockNum = 17 };
		Assert.Equal(InspectOptions.AutoBlockNum, options.EffectiveBlockSize);

		options = new InspectOptions { AutoBlockFlag = 0, BlockNum = 17 };
		Assert.Equal(17, options.EffectiveBlockSize);

		options = new InspectOptions { AutoBlockFlag = 0, BlockNum = 999 };
		Assert.Equal(InspectOptions.BlockNumMax, options.EffectiveBlockSize);
	}

	[Fact]
	public void Options_ValidateRejectsOutOfRange()
	{
		Assert.Throws<InvalidOperationException>(() => new InspectOptions { InspectScore = 1.0 }.Validate());
		Assert.Throws<InvalidOperationException>(() => new InspectOptions { MatchMinScore = 0.05 }.Validate());
		Assert.Throws<InvalidOperationException>(() => new InspectOptions { FeatureType = (InspectFeatureType)9 }.Validate());
		Assert.Throws<InvalidOperationException>(() => new InspectOptions { DownSampleRate = 5 }.Validate());
		Assert.Throws<InvalidOperationException>(() => new InspectOptions { AutoBlockFlag = 2 }.Validate());
	}
}
