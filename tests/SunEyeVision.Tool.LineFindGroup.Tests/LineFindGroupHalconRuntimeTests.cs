using System;
using System.Collections.Generic;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Tool.LineFindGroup;
using Xunit;

namespace SunEyeVision.Tool.LineFindGroup.Tests;

/// <summary>
/// 真实 HALCON 运行链自测（本机许可走硬件加密狗）。
///
/// 合成图：320×240 灰度（白底 255）。同一水平线上两段暗带（行 100..129，列 20..150 与 170..300），
/// 上沿形成一条中间断开的边 y≈99.5；两个子项的线卡尺分别覆盖 x=40..140 与 x=180..280，
/// 合并点集后应拟合出同一条水平线（声明包 OutputLine 为单值，不是多线数组）。
/// </summary>
public class LineFindGroupHalconRuntimeTests
{
	[Fact]
	public void Run_TwoDarkBandsEachWithCaliper_MergesIntoOneLine()
	{
		ImageData image = BuildTwoDarkBandsImage();
		List<LineFindGroupItem> items = new List<LineFindGroupItem>
		{
			BuildItem("AAAAAAA1_LineFind", 40, 140, 99.5),
			BuildItem("BBBBBBB2_LineFind", 180, 280, 99.5)
		};
		LineFindGroupOptions options = new LineFindGroupOptions
		{
			RejectNum = 0,
			RejectDist = 5,
			InitType = 2,
			WeightFunc = 2,
			MaxIters = 20
		};

		LineFindGroupOutcome outcome = LineFindGroupAlgorithm.Run(image, items, options);

		Assert.Equal(1, outcome.FitStatus);
		Assert.True(outcome.UsedPointCount >= 30, $"内群点过少：{outcome.UsedPointCount}/{outcome.TotalPointCount}");
		// 两个子项都应有内群点 → 两个最小外接矩形。
		Assert.Equal(2, outcome.MinBoundingRects.Count);
		// 合并拟合出的是一条水平线：两端 y 都锁定在主边缘 y≈99.5。
		Assert.InRange(outcome.StartY, 98.0, 101.0);
		Assert.InRange(outcome.EndY, 98.0, 101.0);
		Assert.InRange(Math.Abs(outcome.AngleDegrees), 0.0, 2.0);
		Assert.InRange(outcome.FitError, 0.0, 1.0);
		// 输出线覆盖两个子项的 ROI 跨度（x 从 40 到 280 附近）。
		Assert.InRange(outcome.StartX, 39.0, 42.0);
		Assert.InRange(outcome.EndX, 278.0, 281.0);
		Assert.NotEmpty(outcome.DetectCaliperBoxes);
	}

	[Fact]
	public void Run_OutlierSubItem_IsRejectedByDistanceAndCount()
	{
		ImageData image = BuildMainEdgeWithDistractorImage();
		List<LineFindGroupItem> items = new List<LineFindGroupItem>
		{
			BuildItem("AAAAAAA1_LineFind", 40, 140, 99.5),
			BuildItem("BBBBBBB2_LineFind", 180, 280, 99.5),
			// 第三个子项压在下方的干扰暗条上（x=140..180、y≈180..220），只取暗→亮的下沿 y≈220.5，
			// 点集在 x 方向居中而 y 明显偏离，放开剔除后会把直线整体拉低。
			BuildItem("CCCCCCC3_LineFind", 140, 180, 200.0, height: 60, edgePolarity: 1)
		};

		LineFindGroupOptions rejecting = new LineFindGroupOptions
		{
			RejectNum = 0,
			RejectDist = 5,
			InitType = 2,
			WeightFunc = 2,
			MaxIters = 20
		};
		LineFindGroupOutcome rejected = LineFindGroupAlgorithm.Run(image, items, rejecting);

		Assert.True(rejected.UsedPointCount < rejected.TotalPointCount,
			$"未剔除任何干扰点：{rejected.UsedPointCount}/{rejected.TotalPointCount}");
		Assert.InRange(rejected.StartY, 98.0, 101.0);
		Assert.InRange(rejected.EndY, 98.0, 101.0);
		Assert.InRange(Math.Abs(rejected.AngleDegrees), 0.0, 2.0);

		// 放开剔除距离后，干扰点全部进入拟合，直线被拉离主边缘（同输入不同参数结果必须不同）。
		LineFindGroupOptions keeping = new LineFindGroupOptions
		{
			RejectNum = 0,
			RejectDist = 1000,
			InitType = 2,
			WeightFunc = 2,
			MaxIters = 20
		};
		LineFindGroupOutcome kept = LineFindGroupAlgorithm.Run(image, items, keeping);
		Assert.Equal(kept.TotalPointCount, kept.UsedPointCount);
		double rejectedMidY = (rejected.StartY + rejected.EndY) / 2d;
		double keptMidY = (kept.StartY + kept.EndY) / 2d;
		Assert.True(keptMidY > rejectedMidY + 5.0,
			$"放开剔除后直线应被干扰点拉低：rejectMidY={rejectedMidY:F2} keepMidY={keptMidY:F2}");

		// RejectNum 限制单轮剔除数：只跑 1 轮时，RejectNum=3 的剔除量必须少于 0（全部）。
		LineFindGroupOptions limited = new LineFindGroupOptions
		{
			RejectNum = 3,
			RejectDist = 5,
			InitType = 2,
			WeightFunc = 2,
			MaxIters = 1
		};
		LineFindGroupOutcome limitedOutcome = LineFindGroupAlgorithm.Run(image, items, limited);
		Assert.InRange(rejected.TotalPointCount - limitedOutcome.UsedPointCount, 1, 3);
	}

	[Theory]
	[InlineData(1)] // 最小二乘（按 InitType 走 algebraic/geometric）
	[InlineData(2)] // Huber
	[InlineData(3)] // Tukey
	public void Run_AllWeightFunctions_FitSameEdge(int weightFunc)
	{
		ImageData image = BuildTwoDarkBandsImage();
		List<LineFindGroupItem> items = new List<LineFindGroupItem>
		{
			BuildItem("AAAAAAA1_LineFind", 40, 140, 99.5),
			BuildItem("BBBBBBB2_LineFind", 180, 280, 99.5)
		};
		LineFindGroupOptions options = new LineFindGroupOptions
		{
			RejectNum = 0,
			RejectDist = 5,
			InitType = 2,
			WeightFunc = weightFunc,
			MaxIters = 20
		};

		LineFindGroupOutcome outcome = LineFindGroupAlgorithm.Run(image, items, options);

		Assert.Equal(1, outcome.FitStatus);
		Assert.InRange(outcome.StartY, 98.0, 101.0);
		Assert.InRange(outcome.EndY, 98.0, 101.0);
		Assert.InRange(Math.Abs(outcome.AngleDegrees), 0.0, 2.0);
	}

	[Fact]
	public void Run_NonMono8Image_IsRejected()
	{
		ImageData image = new ImageData(16, 16, new byte[16 * 16 * 2], "gray16");
		Assert.Throws<NotSupportedException>(() => LineFindGroupAlgorithm.Run(image,
			new List<LineFindGroupItem> { BuildItem("AAAAAAA1_LineFind", 2, 14, 8.0) },
			new LineFindGroupOptions()));
	}

	/// <summary>
	/// 320×240：白底 + 同一条水平线上两段暗带（行 100..129，列 20..150 与 170..300），
	/// 形成一条中间断开的边（上沿 y≈99.5，两个子项各压一段）。声明包只有一个 OutputLine 端口，
	/// 因此“组合”的语义是：两段点集合并后拟合出同一条直线。
	/// </summary>
	private static ImageData BuildTwoDarkBandsImage()
	{
		const int width = 320;
		const int height = 240;
		byte[] buffer = new byte[width * height];
		for (int i = 0; i < buffer.Length; i++)
		{
			buffer[i] = 255;
		}
		for (int y = 100; y <= 129; y++)
		{
			for (int x = 20; x <= 150; x++)
			{
				buffer[y * width + x] = 0;
			}
			for (int x = 170; x <= 300; x++)
			{
				buffer[y * width + x] = 0;
			}
		}
		return new ImageData(width, height, buffer, "gray8");
	}

	/// <summary>主边缘图 + 下方干扰暗条（行 180..220 / 列 140..180），用于剔除参数用例。</summary>
	private static ImageData BuildMainEdgeWithDistractorImage()
	{
		ImageData image = BuildTwoDarkBandsImage();
		const int width = 320;
		for (int y = 180; y <= 220; y++)
		{
			for (int x = 140; x <= 180; x++)
			{
				image.ImageBuffer[y * width + x] = 0;
			}
		}
		return image;
	}

	/// <summary>
	/// 构造一个子项：水平线卡尺（角度 0），检测区中心在 <paramref name="y"/>，
	/// 搜索长度 <paramref name="height"/> 像素。参数页默认检测参数（6 卡尺 → 这里用 20 卡尺提高密度）。
	/// </summary>
	private static LineFindGroupItem BuildItem(string name, double startX, double endX, double y, int height = 20,
		int edgePolarity = 3)
	{
		const int imageWidth = 320;
		const int imageHeight = 240;
		var roi = new RoiLineCaliper
		{
			bRoiType = (byte)RoiType.ROI_TYPE_LINECALIPER,
			fStartX = (float)(startX / imageWidth),
			fStartY = (float)(y / imageHeight),
			fEndX = (float)(endX / imageWidth),
			fEndY = (float)(y / imageHeight),
			fWidth = 0f,
			fHeight = (float)(height / (double)imageHeight),
			fAngle = 0f,
			nNum = 0
		};
		return new LineFindGroupItem(name, roi, new LineFindGroupSubOptions
		{
			FindMode = 1,
			EdgePolarity = edgePolarity,
			EdgeStrength = 5,
			KernelSize = 1,
			RayNum = 20,
			RegionWidth = 5
		});
	}
}
