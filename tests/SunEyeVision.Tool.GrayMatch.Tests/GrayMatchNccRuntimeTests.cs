using System;
using System.Collections.Generic;
using HalconDotNet;
using SunEyeVision.FeatureMatch.Ncc;
using SunEyeVision.Tool.FeatureMatch;
using Xunit;

namespace SunEyeVision.Tool.GrayMatch.Tests;

/// <summary>
/// 真实 HALCON NCC 运行链自测（本机许可走硬件加密狗）：
/// 合成图建 NCC 模型 → 序列化成容器 → 容器解析/反序列化 → find_ncc_model 命中。
/// 覆盖本工具执行期实际走的动作：容器识别、几何还原、极性与角度步长校验、多边形检测域。
/// </summary>
public class GrayMatchNccRuntimeTests
{
	[Fact]
	public void NccModel_RoundTripsAndFindsSyntheticPattern()
	{
		using HObject image = BuildSyntheticImage();
		using HObject template = BuildTemplate(image);

		// 非 VA 版训练设置：手动 5 层（GrayMatchDialogData.cs:9）、角度 -45..45 / 步长 8
		// （IMVSGrayMatchModuAlgorithm.xml:72-74/:48-50/:52-54）、极性 1（:68-70）。
		byte[] container = HalconNccMatchModel.Create(template, new HalconNccMatchModel.NccTrainOptions
		{
			AutoPyramidLevel = false,
			PyramidLevel = 5,
			AngleStartDeg = -45,
			AngleEndDeg = 45,
			AngleStepDeg = 8,
			MatchingPolarity = 1
		}, out HalconNccMatchModel.NccPatternGeometry geometry);

		Assert.True(HalconNccMatchModel.IsContainer(container));
		Assert.Equal(48.0, geometry.BoxWidth, 6);
		Assert.Equal(48.0, geometry.BoxHeight, 6);

		HTuple modelId = HalconNccMatchModel.Deserialize(container, out HalconNccMatchModel.NccPatternGeometry parsed);
		try
		{
			Assert.Equal(48.0, parsed.BoxWidth, 6);
			HalconNccMatchModel.ValidateMetric(modelId, 1);
			HalconNccMatchModel.ValidateAngleStep(modelId, 8);

			List<HalconNccMatchModel.NccMatchResult> found = HalconNccMatchModel.Find(
				image, modelId, -10, 10, 0.5, 1, 0.8, 0, 0);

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
	public void NccModel_RejectsAngleStepAndPolarityThatDifferFromTraining()
	{
		using HObject image = BuildSyntheticImage();
		using HObject template = BuildTemplate(image);
		byte[] container = HalconNccMatchModel.Create(template, new HalconNccMatchModel.NccTrainOptions
		{
			AutoPyramidLevel = false,
			PyramidLevel = 5,
			AngleStepDeg = 8,
			MatchingPolarity = 1
		}, out _);

		HTuple modelId = HalconNccMatchModel.Deserialize(container, out _);
		try
		{
			// 运行页把 AngleStep 改成 4 / Polarity 改成 0：都是建模期属性，必须显式要求重新训练。
			InvalidOperationException step = Assert.Throws<InvalidOperationException>(
				() => HalconNccMatchModel.ValidateAngleStep(modelId, 4));
			Assert.Contains("角度步长", step.Message);
			Assert.Throws<InvalidOperationException>(() => HalconNccMatchModel.ValidateMetric(modelId, 0));
			Assert.Throws<InvalidOperationException>(() => HalconNccMatchModel.ValidateAngleStep(modelId, 0));

			// 步长/极性校验通过后仍可正常命中（同一条运行链）。
			List<HalconNccMatchModel.NccMatchResult> found = HalconNccMatchModel.Find(
				image, modelId, -10, 10, 0.5, 1, 0.8, 0, 0);
			Assert.Single(found);
			Assert.True(found[0].Score > 0.9, $"NCC 分数过低：{found[0].Score}");
		}
		finally
		{
			HOperatorSet.ClearNccModel(modelId);
		}
	}

	[Fact]
	public void DetectRegion_WithPolygonRoiCropsImageToPolygon()
	{
		using HObject image = BuildSyntheticImage();
		List<List<(double X, double Y)>> polygons = new List<List<(double X, double Y)>>
		{
			new List<(double X, double Y)> { (0, 0), (63, 0), (63, 63), (0, 63) }
		};

		using HObject cropped = FeatureMatchAlgorithm.ApplyDetectRegion(
			image, 128, 128, 0, 0, 0, 0, 0, polygons,
			new List<List<(double X, double Y)>>(), null);

		Assert.NotNull(cropped);
		HOperatorSet.GetDomain(cropped, out HObject domain);
		try
		{
			HOperatorSet.AreaCenter(domain, out HTuple area, out _, out _);
			try
			{
				// 64×64 的轴对齐多边形，面积误差允许 1 个像素。
				Assert.InRange(area.D, 64.0 * 64.0 - 1, 64.0 * 64.0 + 1);
			}
			finally
			{
				area.Dispose();
			}
		}
		finally
		{
			domain.Dispose();
		}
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
