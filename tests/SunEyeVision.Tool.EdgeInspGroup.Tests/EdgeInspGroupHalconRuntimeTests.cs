using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Data;
using SunEyeVision.Tool.EdgeInspGroup;
using Xunit;
using LineEdgeInspTypes = SunEyeVision.Tool.LineEdgeInsp;

namespace SunEyeVision.Tool.EdgeInspGroup.Tests;

/// <summary>
/// 真实 HALCON 运行链自测（本机许可走硬件加密狗）。
///
/// 合成图：320×240 灰度（白底 255），同一水平线上两段暗带（行 100..129，列 20..150 与 170..300），
/// 上沿形成一条中间断开的边 y≈99.5。两个 LineEdgeIns 子项各取自己那一段，
/// 合并后 EdgePointNum / Caliper 点数应为两子项之和，标准直线每个子项一条。
/// </summary>
public class EdgeInspGroupHalconRuntimeTests
{
	[Fact]
	public void Run_TwoLineSubItems_MergesEdgePointsAndStandardLines()
	{
		ImageData image = BuildTwoDarkBandsImage();
		List<EdgeInspGroupItemOutcome> outcomes = new List<EdgeInspGroupItemOutcome>
		{
			RunLineSubItem(image, "AAAAAAA1", 20, 150),
			RunLineSubItem(image, "BBBBBBB2", 170, 300)
		};

		EdgeInspGroupAggregate aggregate = EdgeInspGroupAggregator.Merge(outcomes);

		Assert.Equal(2, aggregate.Items.Count);
		Assert.Equal(40, aggregate.EdgePoints.Count);   // 每子项 20 卡尺
		Assert.Equal(40, aggregate.CaliperPoints.Count);
		Assert.Equal(2, aggregate.Lines.Count);
		Assert.All(aggregate.Lines, line =>
		{
			Assert.InRange(line.StartY, 98.0, 101.0);
			Assert.InRange(line.EndY, 98.0, 101.0);
		});
		// 上沿是一条完整直线，两个子项都不应报位置偏移/断裂缺陷。
		Assert.Empty(aggregate.Defects);
	}

	private static EdgeInspGroupItemOutcome RunLineSubItem(ImageData image, string hash, double startX, double endX)
	{
		var strings = new Dictionary<string, string>
		{
			["StandardInput_" + hash] = "False",
			["roicenterx_" + hash] = ((startX + endX) / 2d).ToString("0.###"),
			["roicentery_" + hash] = "99.5",
			["roiwidth_" + hash] = (endX - startX).ToString("0.###"),
			["roiheight_" + hash] = "20",
			["roiangle_" + hash] = "0",
			// 与 AlgorithmTab.xml LineEdgeIns 默认一致，卡尺数提高到 20 以覆盖整段。
			["HalfKernelSize_" + hash] = "0x1",
			["EdgeStrength_" + hash] = "0x19",
			["CaliperHeight_" + hash] = "20",
			["CaliperWidth_" + hash] = "5",
			["CaliperDistTraj_" + hash] = "0x5",
			["RoughMinDis_" + hash] = "5",
			["LineCaliperNum_" + hash] = "20",
			["FitRejectNum_" + hash] = "0",
			["FitRejectDist_" + hash] = "20",
			["TrackDistTol_" + hash] = "0"
		};
		EdgeInspGroupSubItemRef reference = EdgeInspGroupParam.ParseList(hash + "_LineEdgeIns").Single();
		EdgeInspGroupItem item = EdgeInspGroupParam.ReadItem(reference,
			key => strings.TryGetValue(key, out string value) ? value : null, _ => null, _ => null,
			image.Width, image.Height);

		LineEdgeInspTypes.LineEdgeInspResultData result = LineEdgeInspTypes.LineEdgeInspAlgorithm.Run(
			image, item.StandardLine, item.Roi, item.LineOptions);
		return EdgeInspGroupAggregator.FromLine(reference, result);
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
