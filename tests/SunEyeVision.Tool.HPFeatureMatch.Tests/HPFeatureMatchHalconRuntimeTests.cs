using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Tool.FeatureMatch;
using Xunit;

namespace SunEyeVision.Tool.HPFeatureMatch.Tests;

/// <summary>
/// 真实 HALCON 运行链自测（本机许可走硬件加密狗，运行时可用）。
///
/// 覆盖「训练产出的模型字节 → 反序列化 → 查找 → 轮廓/匹配框」这条真实执行链，
/// 而不是只测参数解析：
/// 1) 合成 128×128 灰度图（深底 + 亮矩形十字）建标准形状模型，
///    用 <see cref="FeatureMatchAlgorithm.DeserializeModel"/> 还原后在原图命中；
/// 2) 尺度范围 ≠[1,1]：按模型轮廓重建等比例缩放模型 → find_scaled_shape_model，
///    命中尺度必须是真实计算的 1.0 附近，而不是写死的 1；
/// 3) 各向异性：按模型轮廓重建 aniso 模型 → find_aniso_shape_model，X/Y 尺度分别输出。
/// </summary>
public class HPFeatureMatchHalconRuntimeTests
{
	[Fact]
	public void ShapeModel_RoundTripsThroughSerializeAndFindsSyntheticPattern()
	{
		byte[] modelBytes;
		using (HObject template = BuildTemplate())
		{
			HOperatorSet.CreateShapeModel(template, "auto", -0.35, 0.7, "auto", "auto",
				"use_polarity", "auto", "auto", out HTuple modelId);
			try
			{
				modelBytes = SerializeModel(modelId);
			}
			finally
			{
				HOperatorSet.ClearShapeModel(modelId);
			}
		}

		Assert.NotNull(modelBytes);
		Assert.True(modelBytes.Length > 1024, $"模型字节过小：{modelBytes.Length}");

		using HObject image = BuildSyntheticImage();
		HTuple restored = FeatureMatchAlgorithm.DeserializeModel(modelBytes);
		try
		{
			FeatureMatchSearch search = new FeatureMatchSearch
			{
				AngleStartDeg = -10,
				AngleEndDeg = 10,
				MinScore = 0.5,
				MaxMatches = 2,
				MaxOverlap = 0.5,
				SubPixel = "least_squares",
				NumLevels = 0,
				Greediness = 0.9
			};

			List<FeatureMatchItem> found = FeatureMatchAlgorithm.Find(image, restored, search);

			Assert.Single(found);
			FeatureMatchItem item = found[0];
			// 模板域是 40..87，像素中心为 63.5（HALCON 行列以像素中心计），不是 64。
			Assert.Equal(63.5, item.CenterX, 1);
			Assert.Equal(63.5, item.CenterY, 1);
			Assert.True(item.Score > 0.8, $"分数过低：{item.Score}");
			Assert.Equal(1.0, item.Scale, 9);

			FeatureMatchAlgorithm.AttachOutline(found, restored, false);
			Assert.NotEmpty(item.Outline);
			// 合成图案外接框 48×48（十字的最外沿），匹配框由命中轮廓算出，允许亚像素误差。
			Assert.Equal(48.0, item.Width, 1);
			Assert.Equal(48.0, item.Height, 1);
		}
		finally
		{
			HOperatorSet.ClearShapeModel(restored);
		}
	}

	[Fact]
	public void ScaledModel_IsRebuiltFromModelContoursAndReportsRealScale()
	{
		using HObject image = BuildSyntheticImage();
		HOperatorSet.CreateShapeModel(BuildTemplate(), "auto", -0.35, 0.7, "auto", "auto",
			"use_polarity", "auto", "auto", out HTuple baseModel);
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
				Greediness = 0.9,
				ScaleMin = 0.8,
				ScaleMax = 1.25
			};

			HTuple scaled = FeatureMatchAlgorithm.CreateScaledModel(baseModel, search);
			try
			{
				List<FeatureMatchItem> found = FeatureMatchAlgorithm.FindScaled(image, scaled, search);

				Assert.Single(found);
				// 同图同尺寸：真实命中尺度应为 1.0 附近（不是端口默认值）。
				// 重建模型是「模型轮廓 → 二值模板 → create_scaled_shape_model」，二值边缘与灰度边缘
				// 有半像素级差异，实测偏差约 0.25%（0.9975）；这里按 2% 兜住已知偏差。
				Assert.InRange(found[0].Scale, 0.98, 1.02);
				Assert.Equal(63.5, found[0].CenterX, 1);
				Assert.True(found[0].Score > 0.7, $"分数过低：{found[0].Score}");
			}
			finally
			{
				HOperatorSet.ClearShapeModel(scaled);
			}
		}
		finally
		{
			HOperatorSet.ClearShapeModel(baseModel);
		}
	}

	[Fact]
	public void AnisoModel_ReportsScaleXAndScaleYSeparately()
	{
		using HObject image = BuildSyntheticImage();
		HOperatorSet.CreateShapeModel(BuildTemplate(), "auto", -0.35, 0.7, "auto", "auto",
			"use_polarity", "auto", "auto", out HTuple baseModel);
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
				Greediness = 0.9,
				Aniso = true,
				ScaleRowMin = 0.9,
				ScaleRowMax = 1.1,
				ScaleColumnMin = 0.9,
				ScaleColumnMax = 1.1
			};

			HTuple aniso = FeatureMatchAlgorithm.CreateAnisoModel(baseModel, search);
			try
			{
				List<FeatureMatchItem> found = FeatureMatchAlgorithm.FindAniso(image, aniso, search);

				Assert.Single(found);
				// 各向异性 xld→栅格化后行/列尺度实测约 0.989（偏差 ≈1.1%，同上二值边缘口径），
				// 用 2% 区间断言「真实计算且接近 1」，而不是断言端口默认值。
				Assert.InRange(found[0].ScaleX, 0.97, 1.03);
				Assert.InRange(found[0].ScaleY, 0.97, 1.03);
				// MatchScale（单值）在各项异性下取 √(ScaleX·ScaleY)（面积等效），见 FeatureMatchScaleMapper.ToSingleScale。
				Assert.Equal(Math.Sqrt(found[0].ScaleX * found[0].ScaleY), found[0].Scale, 6);
			}
			finally
			{
				HOperatorSet.ClearShapeModel(aniso);
			}
		}
		finally
		{
			HOperatorSet.ClearShapeModel(baseModel);
		}
	}

	/// <summary>
	/// 合成测试图：128×128 深底（灰度 30），中心 48×48 亮块（灰度 200）叠加一个 16×48 暗槽，
	/// 让模板有横竖两类边缘，避免只用一条边导致形状模型退化。
	/// </summary>
	private static HObject BuildSyntheticImage()
	{
		HOperatorSet.GenImageConst(out HObject image, "byte", 128, 128);
		try
		{
			// PaintRegion 的返回值是新图像对象：必须逐次串起来，否则后续绘制都落在原图上被丢弃。
			HOperatorSet.GenRectangle1(out HObject background, 0, 0, 127, 127);
			try
			{
				HOperatorSet.PaintRegion(background, image, out HObject painted1, 30, "fill");
				image.Dispose();
				image = painted1;
			}
			finally
			{
				background.Dispose();
			}

			HOperatorSet.GenRectangle1(out HObject bright, 40, 40, 87, 87);
			try
			{
				HOperatorSet.PaintRegion(bright, image, out HObject painted2, 200, "fill");
				image.Dispose();
				image = painted2;
			}
			finally
			{
				bright.Dispose();
			}

			HOperatorSet.GenRectangle1(out HObject slot, 56, 52, 71, 75);
			try
			{
				HOperatorSet.PaintRegion(slot, image, out HObject painted3, 60, "fill");
				image.Dispose();
				image = painted3;
			}
			finally
			{
				slot.Dispose();
			}
			return image;
		}
		catch
		{
			image.Dispose();
			throw;
		}
	}

	/// <summary>建模输入：把域收缩到亮块外沿（40..87），避免把整幅图边界当成模板边缘。</summary>
	private static HObject BuildTemplate()
	{
		HObject image = BuildSyntheticImage();
		HOperatorSet.GenRectangle1(out HObject domain, 40, 40, 87, 87);
		try
		{
			HOperatorSet.ReduceDomain(image, domain, out HObject template);
			return template;
		}
		finally
		{
			domain.Dispose();
			image.Dispose();
		}
	}

	private static byte[] SerializeModel(HTuple modelId)
	{
		HOperatorSet.SerializeShapeModel(modelId, out HTuple item);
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
}
