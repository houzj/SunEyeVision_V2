using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Media;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Tool.CircleFind;
using Xunit;

namespace SunEyeVision.Tool.MatrixCircleFind.Tests;

/// <summary>
/// 不依赖 HALCON 运行时的自测：
///   · 阵列格换算（步距 / 起点 / 旋转 / 序号）——原厂画布口径；
///   · 位深守卫（非 Mono8 显式拒绝，且不被逐格失败吞掉）；
///   · <see cref="RoiMatrixCircle"/> 二进制解码（字段顺序与载荷长度）。
/// </summary>
public class MatrixCircleFindLogicTests
{
	[Fact]
	public void CellCenter_UnrotatedGrid_StartsAtRectangleTopLeftAndEndsAtBottomRight()
	{
		MatrixCircleGrid grid = new MatrixCircleGrid
		{
			CenterX = 100,
			CenterY = 100,
			Width = 100,
			Height = 60,
			AngleDegrees = 0,
			M = 2,
			N = 2,
			Radius = 10,
			MinRadius = 5
		};

		// 步距 = 宽/(M-1)、高/(N-1)；同心点从左上角开始（原厂画布把圆心摆在矩形角上）。
		AssertPoint(50, 70, grid.CellCenter(0, 0));
		AssertPoint(150, 70, grid.CellCenter(1, 0));
		AssertPoint(50, 130, grid.CellCenter(0, 1));
		AssertPoint(150, 130, grid.CellCenter(1, 1));
		Assert.Equal(4, grid.CellCount);
	}

	[Fact]
	public void CellCenter_Rotated90_KeepsCellOffsetsAroundRectangleCenter()
	{
		MatrixCircleGrid grid = new MatrixCircleGrid
		{
			CenterX = 100,
			CenterY = 100,
			Width = 100,
			Height = 60,
			AngleDegrees = 90,
			M = 2,
			N = 2,
			Radius = 10,
			MinRadius = 5
		};

		// 相对矩形中心 (100,100) 的偏移 (-50,-30) 顺时针 90° → (30,-50)。
		AssertPoint(130, 50, grid.CellCenter(0, 0));
		AssertPoint(130, 150, grid.CellCenter(1, 0));
		AssertPoint(70, 50, grid.CellCenter(0, 1));
		AssertPoint(70, 150, grid.CellCenter(1, 1));
	}

	[Fact]
	public void CellCenter_SingleColumnAndSingleRow_CollapseToStartEdge()
	{
		MatrixCircleGrid grid = new MatrixCircleGrid
		{
			CenterX = 100,
			CenterY = 100,
			Width = 40,
			Height = 20,
			AngleDegrees = 0,
			M = 1,
			N = 1,
			Radius = 5,
			MinRadius = 2
		};

		// M/N 为 1 时步距 0（画布口径：Height/(N-1) 只在 N>1 时计算），圆心落在左上角。
		AssertPoint(80, 90, grid.CellCenter(0, 0));
	}

	[Fact]
	public void Run_OnUInt16Input_IsRejected()
	{
		NotSupportedException ex = Assert.Throws<NotSupportedException>(() =>
			MatrixCircleFindAlgorithm.Run(UInt16Image(), Grid(), Options(), new MatrixCircleCountLimit(false, 1, 25)));
		Assert.Contains("Mono8", ex.Message);
	}

	[Fact]
	public void Run_OnRgb24Input_IsRejected()
	{
		// 守卫在逐格循环之前，不会被「单格失败继续」的分支吞掉。
		NotSupportedException ex = Assert.Throws<NotSupportedException>(() =>
			MatrixCircleFindAlgorithm.Run(Rgb24Image(), Grid(), Options(), new MatrixCircleCountLimit(false, 1, 25)));
		Assert.Contains("Mono8", ex.Message);
	}

	[Fact]
	public void EnsureMono8_OnMono8_IsAccepted()
	{
		MatrixCircleFindAlgorithm.EnsureMono8(Mono8Image());
	}

	[Fact]
	public void Run_ZeroCellCount_IsRejected()
	{
		MatrixCircleGrid grid = new MatrixCircleGrid
		{
			CenterX = 16,
			CenterY = 16,
			Width = 16,
			Height = 16,
			AngleDegrees = 0,
			M = 0,
			N = 1,
			Radius = 5,
			MinRadius = 2
		};

		InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() =>
			MatrixCircleFindAlgorithm.Run(Mono8Image(), grid, Options(), new MatrixCircleCountLimit(false, 1, 25)));
		Assert.Contains("M=0", ex.Message);
	}

	/// <summary>
	/// 阵列圆 ROI 二进制：bRoiType + bVersion + CenterX/CenterY/Width/Height/Angle + M/N + Radius/MinRadius
	/// （写侧 RoiParamExtern.cs:143-159，载荷 0x24 = 36 字节，SevRoiCodec.cs:58）；整条 38 字节。
	/// </summary>
	[Fact]
	public void RoiMatrixCircle_StructureLayout_MatchesParameterBytes()
	{
		Assert.Equal(38, Marshal.SizeOf<RoiMatrixCircle>());

		byte[] entry = new byte[38];
		entry[0] = (byte)RoiType.ROI_TYPE_MATRIXCIRCLE;
		entry[1] = 0;
		Buffer.BlockCopy(BitConverter.GetBytes(0.25f), 0, entry, 2, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(0.75f), 0, entry, 6, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(0.5f), 0, entry, 10, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(0.4f), 0, entry, 14, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(12.5f), 0, entry, 18, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(4u), 0, entry, 22, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(3u), 0, entry, 26, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(0.05f), 0, entry, 30, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(0.02f), 0, entry, 34, 4);

		RoiMatrixCircle roi = SevRoiCodec.ToStructure<RoiMatrixCircle>(entry);

		Assert.Equal((byte)RoiType.ROI_TYPE_MATRIXCIRCLE, roi.bRoiType);
		Assert.Equal(0.25f, roi.fCenterX);
		Assert.Equal(0.75f, roi.fCenterY);
		Assert.Equal(0.5f, roi.fWidth);
		Assert.Equal(0.4f, roi.fHeight);
		Assert.Equal(12.5f, roi.fAngle);
		Assert.Equal(4u, roi.nM);
		Assert.Equal(3u, roi.nN);
		Assert.Equal(0.05f, roi.fRadius);
		Assert.Equal(0.02f, roi.fMinRadius);
	}

	private static void AssertPoint(double expectedX, double expectedY, (double X, double Y) actual)
	{
		Assert.Equal(expectedX, actual.X, 6);
		Assert.Equal(expectedY, actual.Y, 6);
	}

	private static MatrixCircleGrid Grid()
	{
		return new MatrixCircleGrid
		{
			CenterX = 16,
			CenterY = 16,
			Width = 16,
			Height = 16,
			AngleDegrees = 0,
			M = 2,
			N = 2,
			Radius = 5,
			MinRadius = 2
		};
	}

	private static CircleFindOptions Options()
	{
		return new CircleFindOptions
		{
			FindMode = 1,
			EdgePolarity = 3,
			EdgeThresh = 15,
			EdgeWidth = 2,
			RadNum = 10,
			RejectNum = 0,
			RejectDist = 5,
			ProLength = 5,
			InitType = 2,
			FitFun = 2
		};
	}

	private static ImageData UInt16Image()
	{
		return new ImageData
		{
			Width = 32,
			Height = 32,
			Size = 32 * 32 * 2,
			ImageBuffer = new byte[32 * 32 * 2],
			PixelFormat = PixelFormats.Gray16,
			DetailedPixelFormat = 17825799u
		};
	}

	private static ImageData Rgb24Image()
	{
		return new ImageData(32, 32, new byte[32 * 32 * 3], "rgb24");
	}

	private static ImageData Mono8Image()
	{
		return new ImageData(32, 32, new byte[32 * 32], "gray8");
	}
}
