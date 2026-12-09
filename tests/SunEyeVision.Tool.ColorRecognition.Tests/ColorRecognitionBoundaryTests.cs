using System;
using SunEyeVision.Tool.ColorRecognition;
using Xunit;

namespace SunEyeVision.Tool.ColorRecognition.Tests;

/// <summary>
/// 颜色识别当前交付边界：KNN 参数值域按原厂声明校验；运行时因颜色模型 .bin 格式无证据而显式拒绝。
/// </summary>
public class ColorRecognitionBoundaryTests
{
	[Fact]
	public void EnsureRuntimeSupported_ThrowsExplicitModelGap()
	{
		NotSupportedException error = Assert.Throws<NotSupportedException>(
			() => ColorRecognitionAlgorithm.EnsureRuntimeSupported());

		Assert.Contains("颜色识别", error.Message);
		Assert.Contains("SetModelData", error.Message);
		Assert.Contains(".bin", error.Message);
	}

	[Theory]
	[InlineData(1, "EuclideanDistance")]
	[InlineData(2, "ManhattanDistance")]
	[InlineData(3, "IntersectDistance")]
	[InlineData(4, "EarthmoversDistance")]
	public void GetKnnDistanceName_MapsOriginalEnumValues(int value, string expected)
	{
		Assert.Equal(expected, ColorRecognitionAlgorithm.GetKnnDistanceName(value));
	}

	[Theory]
	[InlineData(0)]
	[InlineData(5)]
	public void GetKnnDistanceName_RejectsValuesOutsideOneToFour(int value)
	{
		InvalidOperationException error = Assert.Throws<InvalidOperationException>(
			() => ColorRecognitionAlgorithm.GetKnnDistanceName(value));
		Assert.Contains("1~4", error.Message);
	}

	[Theory]
	[InlineData(1)]
	[InlineData(50)]
	[InlineData(100)]
	public void ValidateKnnK_AcceptsOriginalRange(int value)
	{
		Assert.Equal(value, ColorRecognitionAlgorithm.ValidateKnnK(value));
	}

	[Theory]
	[InlineData(0)]
	[InlineData(101)]
	public void ValidateKnnK_RejectsValuesOutsideOneToHundred(int value)
	{
		InvalidOperationException error = Assert.Throws<InvalidOperationException>(
			() => ColorRecognitionAlgorithm.ValidateKnnK(value));
		Assert.Contains("[1,100]", error.Message);
	}
}
