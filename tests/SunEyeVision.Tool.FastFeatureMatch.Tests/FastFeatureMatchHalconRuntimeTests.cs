using System;
using System.Collections.Generic;
using HalconDotNet;
using SunEyeVision.Tool.FeatureMatch;
using Xunit;

namespace SunEyeVision.Tool.FastFeatureMatch.Tests;

/// <summary>
/// 快速特征匹配真实 HALCON 运行链自测：合成图建标准形状模型 → 序列化 →
/// <see cref="FeatureMatchAlgorithm.DeserializeModel"/> 还原 → 原图命中。
/// Fast 的执行链与 HP 共用同一份实现，这里验证「Fast 编译进去的这一份」也能真跑。
/// </summary>
public class FastFeatureMatchHalconRuntimeTests
{
	[Fact]
	public void ShapeModel_RoundTripsAndFindsSyntheticPattern()
	{
		using HObject image = BuildSyntheticImage();
		HOperatorSet.CreateShapeModel(BuildTemplate(image), "auto", -0.35, 0.7, "auto", "auto",
			"use_polarity", "auto", "auto", out HTuple model);
		try
		{
			HOperatorSet.SerializeShapeModel(model, out HTuple item);
			byte[] bytes;
			try
			{
				HOperatorSet.GetSerializedItemPtr(item, out HTuple pointer, out HTuple size);
				try
				{
					bytes = new byte[size.I];
					System.Runtime.InteropServices.Marshal.Copy(pointer.IP, bytes, 0, bytes.Length);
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

			HTuple restored = FeatureMatchAlgorithm.DeserializeModel(bytes);
			try
			{
				FeatureMatchSearch search = new FeatureMatchSearch
				{
					AngleStartDeg = -10,
					AngleEndDeg = 10,
					MinScore = 0.5,
					MaxMatches = 1,
					MaxOverlap = 0.5,
					SubPixel = "least_squares",
					NumLevels = 0,
					Greediness = 0.9
				};

				List<FeatureMatchItem> found = FeatureMatchAlgorithm.Find(image, restored, search);

				Assert.Single(found);
				// 模板域 40..87 的像素中心是 63.5（HALCON 行列以像素中心计）。
				Assert.Equal(63.5, found[0].CenterX, 1);
				Assert.True(found[0].Score > 0.8, $"分数过低：{found[0].Score}");
				Assert.Equal(1.0, found[0].Scale, 9);

				FeatureMatchAlgorithm.AttachOutline(found, restored, false);
				Assert.NotEmpty(found[0].Outline);
			}
			finally
			{
				HOperatorSet.ClearShapeModel(restored);
			}
		}
		finally
		{
			HOperatorSet.ClearShapeModel(model);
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
