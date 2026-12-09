using System;
using System.Collections.Generic;
using HalconDotNet;
using SunEyeVision.FeatureMatch.Ncc;
using Xunit;

namespace SunEyeVision.Tool.GrayMatchVA.Tests;

/// <summary>
/// 真实 HALCON NCC 运行链自测（本机许可走硬件加密狗）：
/// 合成图建 NCC 模型 → 序列化成容器 → 容器解析/反序列化 → find_ncc_model 命中。
/// 覆盖本工具执行期实际走的四个动作：容器识别、几何还原、极性校验、金字塔结束层校验。
/// </summary>
public class GrayMatchVANccRuntimeTests
{
	[Fact]
	public void NccModel_RoundTripsAndFindsSyntheticPattern()
	{
		using HObject image = BuildSyntheticImage();
		using HObject template = BuildTemplate(image);

		byte[] container = HalconNccMatchModel.Create(template, new HalconNccMatchModel.NccTrainOptions(),
			out HalconNccMatchModel.NccPatternGeometry geometry);

		Assert.True(HalconNccMatchModel.IsContainer(container));
		Assert.Equal(48.0, geometry.BoxWidth, 6);
		Assert.Equal(48.0, geometry.BoxHeight, 6);
		Assert.Equal(0.0, geometry.OffsetRow, 6);
		Assert.Equal(0.0, geometry.OffsetColumn, 6);

		HTuple modelId = HalconNccMatchModel.Deserialize(container, out HalconNccMatchModel.NccPatternGeometry parsed);
		try
		{
			Assert.Equal(48.0, parsed.BoxWidth, 6);
			HalconNccMatchModel.ValidateMetric(modelId, 1);

			List<HalconNccMatchModel.NccMatchResult> found = HalconNccMatchModel.Find(
				image, modelId, -10, 10, 0.5, 1, 0.4, 0, 0);

			Assert.Single(found);
			// 参考点取模板区域重心：40..87 的像素中心是 63.5。
			Assert.Equal(63.5, found[0].Column, 1);
			Assert.Equal(63.5, found[0].Row, 1);
			Assert.Equal(0.0, found[0].AngleDeg, 1);
			Assert.True(found[0].Score > 0.9, $"NCC 分数过低：{found[0].Score}");
		}
		finally
		{
			HOperatorSet.ClearNccModel(modelId);
		}
	}

	[Fact]
	public void NccModel_UsesManualPyramidLevelAndRejectsOutOfRange()
	{
		using HObject image = BuildSyntheticImage();
		using HObject template = BuildTemplate(image);

		byte[] container = HalconNccMatchModel.Create(template, new HalconNccMatchModel.NccTrainOptions
		{
			AutoPyramidLevel = false,
			PyramidLevel = 3
		}, out _);

		HTuple modelId = HalconNccMatchModel.Deserialize(container, out _);
		try
		{
			HOperatorSet.GetNccModelParams(modelId, out HTuple levels, out HTuple angleStart,
				out HTuple angleExtent, out HTuple angleStep, out HTuple metric);
			try
			{
				// 手动 3 层：HALCON 侧层数不超过 3（具体层数由图像尺寸决定，可能有上限裁剪）。
				Assert.InRange(levels.I, 1, 3);
				Assert.Equal("use_polarity", metric.S);
			}
			finally
			{
				levels.Dispose();
				angleStart.Dispose();
				angleExtent.Dispose();
				angleStep.Dispose();
				metric.Dispose();
			}

			// 结束层 >= 模型层数：显式拒绝，不静默截断。
			Assert.Throws<InvalidOperationException>(() => HalconNccMatchModel.Find(
				image, modelId, -10, 10, 0.5, 1, 0.4, 8, 0));
			Assert.Throws<InvalidOperationException>(() => HalconNccMatchModel.ValidateMetric(modelId, 0));
		}
		finally
		{
			HOperatorSet.ClearNccModel(modelId);
		}
	}

	[Fact]
	public void NccFind_WithConfiguredTimeout_IsAcceptedOrRejectedLoudly()
	{
		using HObject image = BuildSyntheticImage();
		using HObject template = BuildTemplate(image);
		byte[] container = HalconNccMatchModel.Create(template, new HalconNccMatchModel.NccTrainOptions(), out _);
		HTuple modelId = HalconNccMatchModel.Deserialize(container, out _);
		try
		{
			// 原厂 TimeOut>0 时按模型参数下发；HALCON 若不支持该键必须显式报错，不能静默忽略。
			List<HalconNccMatchModel.NccMatchResult> found = HalconNccMatchModel.Find(
				image, modelId, -10, 10, 0.5, 1, 0.4, 0, 50);
			Assert.Single(found);
		}
		finally
		{
			HOperatorSet.ClearNccModel(modelId);
		}
	}

	[Fact]
	public void NccModel_RejectsForeignBytes()
	{
		byte[] shapeModelLike = new byte[64];
		Assert.False(HalconNccMatchModel.IsContainer(shapeModelLike));
		Assert.Throws<InvalidOperationException>(() =>
			HalconNccMatchModel.Deserialize(shapeModelLike, out _));
	}

	private static HObject BuildSyntheticImage()
	{
		HOperatorSet.GenImageConst(out HObject image, "byte", 128, 128);
		HOperatorSet.GenRectangle1(out HObject background, 0, 0, 127, 127);
		HOperatorSet.PaintRegion(background, image, out HObject p1, 30, "fill");
		HOperatorSet.GenRectangle1(out HObject bright, 40, 40, 87, 87);
		HOperatorSet.PaintRegion(bright, p1, out HObject p2, 200, "fill");
		HOperatorSet.GenRectangle1(out HObject slot, 56, 52, 71, 75);
		HOperatorSet.PaintRegion(slot, p2, out HObject p3, 60, "fill");
		background.Dispose();
		bright.Dispose();
		slot.Dispose();
		p1.Dispose();
		p2.Dispose();
		return p3;
	}

	private static HObject BuildTemplate(HObject image)
	{
		HOperatorSet.GenRectangle1(out HObject domain, 40, 40, 87, 87);
		try
		{
			HOperatorSet.ReduceDomain(image, domain, out HObject template);
			return template;
		}
		finally
		{
			domain.Dispose();
		}
	}
}
