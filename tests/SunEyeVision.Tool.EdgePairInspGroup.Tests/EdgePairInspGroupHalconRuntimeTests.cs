using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Data;
using SunEyeVision.Tool.EdgePairInspGroup;
using Xunit;
using LineEdgePairInspTypes = SunEyeVision.Tool.LineEdgePairInsp;

namespace SunEyeVision.Tool.EdgePairInspGroup.Tests;

/// <summary>
/// 真实 HALCON 运行链自测（本机许可走硬件加密狗）。
///
/// 合成图：320×240 灰度（白底 255），两段水平暗带（行 100..129，列 20..150 与 170..300），
/// 每个 LinePairIns 子项在自己的那一段上查找上下两条边（y≈99.5 / 129.5，宽度≈30）。
/// 期望：Edge0/Edge1 点数为两子项之和、标准直线每子项一条、宽度落在合格范围 [5,50] 内不报缺陷。
/// </summary>
public class EdgePairInspGroupHalconRuntimeTests
{
	[Fact]
	public void Run_TwoLinePairSubItems_MergesEdgesAndStatistics()
	{
		ImageData image = BuildTwoDarkBandsImage();
		List<EdgePairInspGroupItemOutcome> outcomes = new List<EdgePairInspGroupItemOutcome>
		{
			RunLinePairSubItem(image, "AAAAAAA1", 20, 150),
			RunLinePairSubItem(image, "BBBBBBB2", 170, 300)
		};

		EdgePairInspGroupAggregate aggregate = EdgePairInspGroupAggregator.Merge(outcomes);

		Assert.Equal(2, aggregate.Items.Count);
		Assert.Equal(40, aggregate.Edges.Count);        // 每子项 20 卡尺
		Assert.Equal(40, aggregate.CaliperPoints.Count);
		Assert.Equal(2, aggregate.Lines.Count);
		Assert.Empty(aggregate.MiddlePoints);           // MidPointEnable 默认 False
		Assert.Empty(aggregate.Defects);                 // 宽度在合格范围内
		Assert.Equal(2, aggregate.Statistics.Count);
		Assert.All(aggregate.Statistics, statistics =>
		{
			Assert.InRange(statistics.MinWidth, 25.0, 35.0);
			Assert.InRange(statistics.MaxWidth, 25.0, 35.0);
		});
		// 两条边都命中时中点也应落在暗带中线附近（MidPointEnable=True 的口径）。
		EdgePairInspGroupItemOutcome withMidPoint = RunLinePairSubItem(image, "CCCCCCC3", 20, 150, midPointEnable: true);
		Assert.Equal(20, withMidPoint.MiddlePoints.Count);
		Assert.All(withMidPoint.MiddlePoints, point => Assert.InRange(point.Y, 110.0, 119.0));
	}

	private static EdgePairInspGroupItemOutcome RunLinePairSubItem(ImageData image, string hash,
		double startX, double endX, bool midPointEnable = false)
	{
		var strings = new Dictionary<string, string>
		{
			["StandardInput_" + hash] = "False",
			["roicenterx_" + hash] = ((startX + endX) / 2d).ToString("0.###"),
			["roicentery_" + hash] = "114.5",
			["roiwidth_" + hash] = (endX - startX).ToString("0.###"),
			["roiheight_" + hash] = "50",
			["roiangle_" + hash] = "0",
			// 与 AlgorithmTab.xml LinePairIns 默认一致。
			["HalfKernelSize_" + hash] = "0x1",
			["EdgeStrength_" + hash] = "0x19",
			["IdeaWidth_" + hash] = "40",
			["CaliperHeight_" + hash] = "50",
			["CaliperWidth_" + hash] = "5",
			["CaliperDistTraj_" + hash] = "0x5",
			["RoughMinDis_" + hash] = "5",
			["RoughMaxDis_" + hash] = "50",
			["LineCaliperNum_" + hash] = "20",
			["FitRejectNum_" + hash] = "0",
			["FitRejectDist_" + hash] = "20",
			["AngleTol_" + hash] = "50",
			["TrackDistTol_" + hash] = "0"
		};
		EdgePairInspGroupSubItemRef reference = EdgePairInspGroupParam.ParseList(hash + "_LinePairIns").Single();
		EdgePairInspGroupItem item = EdgePairInspGroupParam.ReadItem(reference,
			key => strings.TryGetValue(key, out string value) ? value : null, _ => null, _ => null,
			image.Width, image.Height);

		LineEdgePairInspTypes.LineEdgePairInspResultData result =
			LineEdgePairInspTypes.LineEdgePairInspAlgorithm.Run(image, item.StandardLine1, item.StandardLine2,
				item.Roi, item.LineOptions);
		return EdgePairInspGroupAggregator.FromLine(reference, result, midPointEnable);
	}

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
}
