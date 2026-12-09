using System;
using System.Collections.Generic;
using SunEyeVision.Data;
using SunEyeVision.Tool.CircleFind;
using Xunit;

namespace SunEyeVision.Tool.MatrixCircleFind.Tests;

/// <summary>
/// 真实 HALCON 运行链自测（本机许可走硬件加密狗，运行时可用）。
///
/// 合成图（640×480 灰度，白底 255、目标黑 0）：按阵列 ROI 的换算口径在格心画 12 个半径 30 的实心圆
/// （M=4 横向、N=3 纵向，矩形中心 (320,240)、560×400、角度 0 ⇒ 格心 x=40+col*560/3、y=40+row*200）。
/// 覆盖：格数 / 每格圆心与半径 / 状态 / 未找到格的处理 / 找圆参数（卡尺数量、边缘阈值）/
/// 「输出圆个数」判据 / 阵列格换算（含旋转）。
/// </summary>
public class MatrixCircleFindHalconRuntimeTests
{
	private const int ImageWidth = 640;
	private const int ImageHeight = 480;

	[Fact]
	public void Run_TwelveDiskArray_FindsAllCellsWithCenterRadiusAndStatus()
	{
		ImageData image = BuildDiskArrayImage(skipCellIndex: -1);

		MatrixCircleFindResult result = MatrixCircleFindAlgorithm.Run(
			image, DiskGrid(0d), Options(), new MatrixCircleCountLimit(false, 1, 25));

		Assert.Equal(12, result.Cells.Count);
		Assert.Equal(12, result.FoundCount);
		Assert.True(result.Passed);
		foreach (MatrixCircleCellResult cell in result.Cells)
		{
			Assert.Equal(1, cell.Status);
			(double expectedX, double expectedY) = DiskGrid(0d).CellCenter(cell.Col, cell.Row);
			Assert.True(Math.Abs(cell.Outcome.CircleCenterX - expectedX) <= 1.0,
				$"格 {cell.Index} 圆心 X 期望 {expectedX:F2}，实际 {cell.Outcome.CircleCenterX:F2}");
			Assert.True(Math.Abs(cell.Outcome.CircleCenterY - expectedY) <= 1.0,
				$"格 {cell.Index} 圆心 Y 期望 {expectedY:F2}，实际 {cell.Outcome.CircleCenterY:F2}");
			Assert.True(Math.Abs(cell.Outcome.CircleRadius - 30d) <= 1.0,
				$"格 {cell.Index} 半径期望 30，实际 {cell.Outcome.CircleRadius:F2}");
			Assert.True(cell.Outcome.FitError < 0.5, $"格 {cell.Index} 拟合误差过大：{cell.Outcome.FitError}");
			Assert.Equal(30, cell.Outcome.CaliperBoxes.Count);
		}
		// 格序 = row*M + col：第 2 行第 1 个（index 4）应在 (40,240)。
		Assert.Equal(4, result.Cells[4].Index);
		Assert.Equal(0, result.Cells[4].Col);
		Assert.Equal(1, result.Cells[4].Row);
	}

	[Fact]
	public void Run_OneCellWithoutCircle_ReportsZeroStatusAndKeepsOtherCells()
	{
		// 去掉 index 5（row=1,col=1）的圆：该格状态 0，其余 11 格仍然找到，整体判 NG。
		ImageData image = BuildDiskArrayImage(skipCellIndex: 5);

		MatrixCircleFindResult result = MatrixCircleFindAlgorithm.Run(
			image, DiskGrid(0d), Options(), new MatrixCircleCountLimit(false, 1, 25));

		Assert.Equal(0, result.Cells[5].Status);
		Assert.Null(result.Cells[5].Outcome);
		Assert.False(string.IsNullOrEmpty(result.Cells[5].FailureReason));
		Assert.Equal(11, result.FoundCount);
		Assert.False(result.Passed);
		for (int at = 0; at < result.Cells.Count; at++)
		{
			if (at != 5)
			{
				Assert.Equal(1, result.Cells[at].Status);
			}
		}
	}

	[Fact]
	public void Run_WithFewerCalipersAndHigherThreshold_UsesRadNumPerCell()
	{
		ImageData image = BuildDiskArrayImage(skipCellIndex: -1);

		MatrixCircleFindResult result = MatrixCircleFindAlgorithm.Run(
			image, DiskGrid(0d), Options(radNum: 12, edgeThresh: 30), new MatrixCircleCountLimit(false, 1, 25));

		Assert.True(result.Passed);
		foreach (MatrixCircleCellResult cell in result.Cells)
		{
			Assert.Equal(1, cell.Status);
			Assert.Equal(12, cell.Outcome.CaliperBoxes.Count);
			Assert.InRange(cell.Outcome.ContourPoints.Count, 10, 12);
			Assert.True(Math.Abs(cell.Outcome.CircleRadius - 30d) <= 1.0,
				$"格 {cell.Index} 半径期望 30，实际 {cell.Outcome.CircleRadius:F2}");
		}
	}

	[Fact]
	public void Run_OutputCircleNumLimit_OverridesFoundCount()
	{
		ImageData image = BuildDiskArrayImage(skipCellIndex: -1);

		MatrixCircleFindResult inside = MatrixCircleFindAlgorithm.Run(
			image, DiskGrid(0d), Options(), new MatrixCircleCountLimit(true, 12, 12));
		Assert.Equal(12, inside.FoundCount);
		Assert.True(inside.Passed);

		MatrixCircleFindResult outside = MatrixCircleFindAlgorithm.Run(
			image, DiskGrid(0d), Options(), new MatrixCircleCountLimit(true, 13, 20));
		Assert.Equal(12, outside.FoundCount);
		Assert.False(outside.Passed);
	}

	[Fact]
	public void Run_RotatedGrid_PlacesCellsAroundRectangleCenter()
	{
		// 90° 顺时针：格心应按矩形中心旋转（矩形 200×120、中心 (240,240)、2×2）。
		ImageData image = BuildRotatedDiskImage(cellCenters: RotatedGrid().Cells());

		MatrixCircleFindResult result = MatrixCircleFindAlgorithm.Run(
			image, RotatedGrid(), Options(), new MatrixCircleCountLimit(false, 1, 25));

		Assert.Equal(4, result.Cells.Count);
		Assert.Equal(4, result.FoundCount);
		foreach (MatrixCircleCellResult cell in result.Cells)
		{
			Assert.True(Math.Abs(cell.Outcome.CircleCenterX - cell.CenterX) <= 1.0,
				$"格 {cell.Index} 圆心 X 期望 {cell.CenterX:F2}，实际 {cell.Outcome.CircleCenterX:F2}");
			Assert.True(Math.Abs(cell.Outcome.CircleCenterY - cell.CenterY) <= 1.0,
				$"格 {cell.Index} 圆心 Y 期望 {cell.CenterY:F2}，实际 {cell.Outcome.CircleCenterY:F2}");
		}
	}

	/// <summary>12 格阵列 ROI：中心 (320,240)、560×400、角度 0、M=4/N=3、外径 34、内径 28。</summary>
	private static MatrixCircleGrid DiskGrid(double angleDegrees)
	{
		return new MatrixCircleGrid
		{
			CenterX = 320,
			CenterY = 240,
			Width = 560,
			Height = 400,
			AngleDegrees = angleDegrees,
			M = 4,
			N = 3,
			Radius = 34,
			MinRadius = 28
		};
	}

	/// <summary>2×2 阵列 ROI：中心 (240,240)、200×120、顺时针 90°、外径 34、内径 28。</summary>
	private static MatrixCircleGrid RotatedGrid()
	{
		return new MatrixCircleGrid
		{
			CenterX = 240,
			CenterY = 240,
			Width = 200,
			Height = 120,
			AngleDegrees = 90,
			M = 2,
			N = 2,
			Radius = 34,
			MinRadius = 28
		};
	}

	private static CircleFindOptions Options(int radNum = 30, int edgeThresh = 15, int edgePolarity = 3, int findMode = 1)
	{
		return new CircleFindOptions
		{
			FindMode = findMode,
			EdgePolarity = edgePolarity,
			EdgeThresh = edgeThresh,
			EdgeWidth = 2,
			RadNum = radNum,
			RejectNum = 0,
			CoarseDetectFlag = false,
			CCDSampleScale = 8,
			CCDCircleThresh = 10,
			RejectDist = 5,
			ProLength = 5,
			InitType = 2,
			FitFun = 2,
			RadiusLimitEnable = false,
			RadiusLimitLow = 0,
			RadiusLimitHigh = 99999,
			FitErrorLimitEnable = false,
			FitErrorLimitLow = 0,
			FitErrorLimitHigh = 100,
			FitPointsLimitEnable = false,
			FitPointsLimitLow = 3,
			FitPointsLimitHigh = 200
		};
	}

	/// <summary>白底 + 12 个黑色实心圆（半径 30）；<paramref name="skipCellIndex"/> 指定要留空的格。</summary>
	private static ImageData BuildDiskArrayImage(int skipCellIndex)
	{
		MatrixCircleGrid grid = DiskGrid(0d);
		List<(double X, double Y)> centers = new List<(double X, double Y)>();
		for (int row = 0; row < grid.N; row++)
		{
			for (int col = 0; col < grid.M; col++)
			{
				int index = (int)(row * grid.M + col);
				if (index == skipCellIndex)
				{
					continue;
				}
				centers.Add(grid.CellCenter(col, row));
			}
		}
		return BuildDiskImage(centers, 30);
	}

	private static ImageData BuildRotatedDiskImage(List<(double X, double Y)> cellCenters)
	{
		return BuildDiskImage(cellCenters, 30);
	}

	private static ImageData BuildDiskImage(List<(double X, double Y)> centers, double radius)
	{
		byte[] buffer = new byte[ImageWidth * ImageHeight];
		for (int at = 0; at < buffer.Length; at++)
		{
			buffer[at] = 255;
		}
		for (int y = 0; y < ImageHeight; y++)
		{
			for (int x = 0; x < ImageWidth; x++)
			{
				double px = x + 0.5;
				double py = y + 0.5;
				foreach ((double cx, double cy) in centers)
				{
					double dx = px - cx;
					double dy = py - cy;
					if (dx * dx + dy * dy <= radius * radius)
					{
						buffer[y * ImageWidth + x] = 0;
						break;
					}
				}
			}
		}
		return new ImageData(ImageWidth, ImageHeight, buffer, "gray8");
	}
}

internal static class MatrixCircleGridExtensions
{
	public static List<(double X, double Y)> Cells(this MatrixCircleGrid grid)
	{
		List<(double X, double Y)> centers = new List<(double X, double Y)>();
		for (int row = 0; row < grid.N; row++)
		{
			for (int col = 0; col < grid.M; col++)
			{
				centers.Add(grid.CellCenter(col, row));
			}
		}
		return centers;
	}
}
