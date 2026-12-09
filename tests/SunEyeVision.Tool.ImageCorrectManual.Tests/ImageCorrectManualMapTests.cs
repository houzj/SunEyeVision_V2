using System;
using System.Windows.Media;
using SunEyeVision.Data;
using SunEyeVision.Tool.ImageCorrectManual;
using Xunit;

namespace SunEyeVision.Tool.ImageCorrectManual.Tests;

/// <summary>
/// 径向映射口径：默认 0/0 为恒等映射；缩放量&gt;0 放大（采样半径变小）；
/// 曲张量&gt;0 边缘采样半径变大（桶形矫正）；越界参数显式拒绝。
/// </summary>
public class ImageCorrectManualMapTests
{
	private const int Size = 101;

	[Fact]
	public void ZeroParams_IsIdentity()
	{
		WarpMap map = ImageCorrectManualAlgorithm.BuildMap(Size, Size, 0, 0);

		for (int y = 0; y < Size; y++)
		{
			for (int x = 0; x < Size; x++)
			{
				int i = y * Size + x;
				Assert.Equal(x, map.Col[i], 4);
				Assert.Equal(y, map.Row[i], 4);
			}
		}
	}

	[Fact]
	public void CenterPixel_StaysFixed()
	{
		WarpMap map = ImageCorrectManualAlgorithm.BuildMap(Size, Size, 12800, 12800);

		int i = 50 * Size + 50;
		Assert.Equal(50.0, map.Col[i], 3);
		Assert.Equal(50.0, map.Row[i], 3);
	}

	[Fact]
	public void PositiveZoom_SamplesCloserToCenter()
	{
		WarpMap plain = ImageCorrectManualAlgorithm.BuildMap(Size, Size, 0, 0);
		WarpMap zoomed = ImageCorrectManualAlgorithm.BuildMap(Size, Size, 0, 12800);

		int i = 50 * Size + 90;
		double plainRadius = Math.Abs(plain.Col[i] - 50.0);
		double zoomRadius = Math.Abs(zoomed.Col[i] - 50.0);

		Assert.True(zoomRadius < plainRadius, $"放大应减小采样半径：plain={plainRadius}, zoom={zoomRadius}");
	}

	[Fact]
	public void NegativeZoom_SamplesFartherFromCenter()
	{
		WarpMap plain = ImageCorrectManualAlgorithm.BuildMap(Size, Size, 0, 0);
		WarpMap zoomed = ImageCorrectManualAlgorithm.BuildMap(Size, Size, 0, -12800);

		int i = 50 * Size + 90;
		Assert.True(Math.Abs(zoomed.Col[i] - 50.0) > Math.Abs(plain.Col[i] - 50.0));
	}

	[Fact]
	public void PositiveWarp_IncreasesEdgeSamplingRadius()
	{
		WarpMap plain = ImageCorrectManualAlgorithm.BuildMap(Size, Size, 0, 0);
		WarpMap warped = ImageCorrectManualAlgorithm.BuildMap(Size, Size, 12800, 0);

		int i = 50 * Size + 90;
		Assert.True(HttpRadius(warped, i) > HttpRadius(plain, i),
			"曲张量>0 应增大边缘采样半径（拉回桶形畸变）");
	}

	[Fact]
	public void MapIsClampedInsideImage()
	{
		WarpMap map = ImageCorrectManualAlgorithm.BuildMap(Size, Size, 25500, 25500);

		foreach (float value in map.Row)
		{
			Assert.InRange(value, 0f, Size - 1);
		}
		foreach (float value in map.Col)
		{
			Assert.InRange(value, 0f, Size - 1);
		}
	}

	[Theory]
	[InlineData(-25601, 0)]
	[InlineData(25501, 0)]
	[InlineData(0, -25601)]
	[InlineData(0, 25501)]
	public void OutOfRangeParams_Throw(int warp, int zoom)
	{
		Assert.Throws<ArgumentOutOfRangeException>(() => ImageCorrectManualAlgorithm.BuildMap(16, 16, warp, zoom));
	}

	[Fact]
	public void ZoomAtLowerBound_IsRejected()
	{
		Assert.Throws<ArgumentOutOfRangeException>(() => ImageCorrectManualAlgorithm.BuildMap(16, 16, 0, -25600));
	}

	[Fact]
	public void Bgr24_ConvertsToGray601()
	{
		ImageData image = new ImageData
		{
			Width = 2,
			Height = 1,
			PixelFormat = PixelFormats.Bgr24,
			ImageBuffer = new byte[] { 0, 0, 255, 0, 255, 0 }
		};

		byte[] gray = ImageCorrectManualAlgorithm.ToGrayBytes(image);

		Assert.Equal(76, gray[0]); // 红：0.299*255 ≈ 76
		Assert.Equal(149, gray[1]); // 绿：0.587*255 ≈ 149
	}

	private static double HttpRadius(WarpMap map, int index)
	{
		return Math.Abs(map.Col[index] - 50.0);
	}
}
