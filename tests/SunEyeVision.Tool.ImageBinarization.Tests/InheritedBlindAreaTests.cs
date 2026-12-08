using System;
using Xunit;

namespace SunEyeVision.Tool.ImageBinarization.Tests;

/// <summary>
/// 上游屏蔽区字符串（<c>InputBlindPolygonString</c>）解析口径。
/// 依据原厂 IMVSBinaryModu.dll <c>FUN_18001bb20 @0x18001bb20</c>：
/// 每个元素是一个多边形，元素内为逗号分隔的扁平坐标 X0,Y0,X1,Y1,...；
/// 坐标必须成对（奇数返回 0xe000030b），单个多边形最多 32 点，最多 64 个多边形。
/// </summary>
public class InheritedBlindAreaTests
{
	[Fact]
	public void Parse_CommaSeparatedFlatCoordinates_ReturnsPointPairs()
	{
		(float[] xs, float[] ys) = ImageBinarizationModule.ParseInheritedBlindArea("10,20,30,20,20,40");

		Assert.Equal(new[] { 10f, 30f, 20f }, xs);
		Assert.Equal(new[] { 20f, 20f, 40f }, ys);
	}

	[Fact]
	public void Parse_WithSpaces_TrimsTokens()
	{
		(float[] xs, float[] ys) = ImageBinarizationModule.ParseInheritedBlindArea(" 1 , 2 , 3 , 4 , 5 , 6 ");

		Assert.Equal(new[] { 1f, 3f, 5f }, xs);
		Assert.Equal(new[] { 2f, 4f, 6f }, ys);
	}

	[Fact]
	public void Parse_OddCoordinateCount_Throws()
	{
		InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
			() => ImageBinarizationModule.ParseInheritedBlindArea("1,2,3,4,5"));

		Assert.Contains("不成对", exception.Message);
	}

	[Fact]
	public void Parse_LessThanThreePoints_Throws()
	{
		InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
			() => ImageBinarizationModule.ParseInheritedBlindArea("1,2,3,4"));

		Assert.Contains("点数不足 3", exception.Message);
	}

	[Fact]
	public void Parse_MoreThanThirtyTwoPoints_Throws()
	{
		InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
			() => ImageBinarizationModule.ParseInheritedBlindArea(BuildCoordinates(33)));

		Assert.Contains("超过原厂上限 32", exception.Message);
	}

	[Fact]
	public void Parse_UnparsableCoordinate_Throws()
	{
		InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
			() => ImageBinarizationModule.ParseInheritedBlindArea("1,2,3,4,五,6"));

		Assert.Contains("无法解析的坐标", exception.Message);
	}

	private static string BuildCoordinates(int points)
	{
		string[] tokens = new string[points * 2];
		for (int i = 0; i < tokens.Length; i++)
		{
			tokens[i] = i.ToString(System.Globalization.CultureInfo.InvariantCulture);
		}
		return string.Join(",", tokens);
	}
}
