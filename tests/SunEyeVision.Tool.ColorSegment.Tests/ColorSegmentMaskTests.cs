using SunEyeVision.Tool.ColorSegment;
using Xunit;

namespace SunEyeVision.Tool.ColorSegment.Tests;

/// <summary>
/// 孔洞填充 / 杂斑筛除的 8 连通语义（原厂帮助·颜色分割：孔洞=被目标完全包围的 0 值 8 连通域，
/// 面积小于设定值被填充；杂斑=同色面积较小的非 0 值 8 连通域，面积小于设定值被删除）。
/// </summary>
public class ColorSegmentMaskTests
{
	[Fact]
	public void CleanMask_FillsHoleSmallerThanHoleArea()
	{
		bool[] mask = Solid(7, 7);
		mask[3 * 7 + 3] = false;

		bool[] cleaned = ColorSegmentAlgorithm.CleanMask(mask, 7, 7, 2, 0);

		Assert.True(cleaned[3 * 7 + 3]);
	}

	[Fact]
	public void CleanMask_KeepsHoleAtOrAboveHoleArea()
	{
		bool[] mask = Solid(7, 7);
		mask[3 * 7 + 3] = false;

		bool[] cleaned = ColorSegmentAlgorithm.CleanMask(mask, 7, 7, 1, 0);

		Assert.False(cleaned[3 * 7 + 3]);
	}

	[Fact]
	public void CleanMask_DoesNotFillGapConnectedToBorder()
	{
		bool[] mask = Solid(7, 7);
		for (int y = 0; y <= 2; y++)
		{
			mask[y * 7] = false;
		}

		bool[] cleaned = ColorSegmentAlgorithm.CleanMask(mask, 7, 7, 100, 0);

		Assert.False(cleaned[0]);
		Assert.False(cleaned[7]);
		Assert.False(cleaned[14]);
		Assert.True(cleaned[1]);
	}

	[Fact]
	public void CleanMask_RemovesClutterSmallerThanClutterArea()
	{
		bool[] mask = new bool[25];
		mask[2 * 5 + 2] = true;

		bool[] cleaned = ColorSegmentAlgorithm.CleanMask(mask, 5, 5, 0, 2);

		Assert.False(cleaned[2 * 5 + 2]);
	}

	[Fact]
	public void CleanMask_KeepsClutterAtOrAboveClutterArea()
	{
		bool[] mask = new bool[25];
		mask[2 * 5 + 2] = true;

		bool[] cleaned = ColorSegmentAlgorithm.CleanMask(mask, 5, 5, 0, 1);

		Assert.True(cleaned[2 * 5 + 2]);
	}

	[Fact]
	public void CleanMask_DiagonalPixelsAreOneEightConnectedComponent()
	{
		bool[] mask = new bool[25];
		mask[1 * 5 + 1] = true;
		mask[2 * 5 + 2] = true;

		Assert.True(ColorSegmentAlgorithm.CleanMask(mask, 5, 5, 0, 2)[1 * 5 + 1]);
		Assert.False(ColorSegmentAlgorithm.CleanMask(mask, 5, 5, 0, 3)[1 * 5 + 1]);
	}

	[Fact]
	public void CleanMask_DoesNotFillEnclosedGapOutsideDetectionRegion()
	{
		bool[] mask = Solid(7, 7);
		mask[3 * 7 + 3] = false;
		bool[] domain = Solid(7, 7);
		domain[3 * 7 + 3] = false;

		bool[] cleaned = ColorSegmentAlgorithm.CleanMask(mask, 7, 7, 10, 0, domain);

		Assert.False(cleaned[3 * 7 + 3]);
	}

	[Fact]
	public void CleanMask_DoesNotMutateInput()
	{
		bool[] mask = Solid(3, 3);
		mask[1] = false;
		bool[] copy = (bool[])mask.Clone();

		ColorSegmentAlgorithm.CleanMask(mask, 3, 3, 10, 0);

		Assert.Equal(copy, mask);
	}

	private static bool[] Solid(int width, int height)
	{
		bool[] mask = new bool[width * height];
		for (int i = 0; i < mask.Length; i++)
		{
			mask[i] = true;
		}
		return mask;
	}
}
