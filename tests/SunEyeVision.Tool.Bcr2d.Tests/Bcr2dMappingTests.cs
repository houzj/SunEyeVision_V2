using System;
using System.Collections.Generic;
using SunEyeVision.Tool.Bcr2d;
using Xunit;

namespace SunEyeVision.Tool.Bcr2d.Tests;

/// <summary>
/// 二维码参数映射：码制选择顺序、极性/镜像/DM 形状枚举（IMVS2dBcrModuAlgorithmTab.xml:64-119/209-325）、数量判据与拒绝分支。
/// </summary>
public class Bcr2dMappingTests
{
	[Fact]
	public void BothCodes_QrFirstThenDm()
	{
		List<string> types = Bcr2dAlgorithm.BuildModelTypes(new Bcr2dOptions { QrCode = true, DmCode = true });

		Assert.Equal(new[] { "QR Code", "Data Matrix ECC 200" }, types);
	}

	[Fact]
	public void NoCode_Throws()
	{
		Assert.Throws<InvalidOperationException>(() => Bcr2dAlgorithm.BuildModelTypes(new Bcr2dOptions()));
	}

	[Theory]
	[InlineData(0, "dark_on_light")]
	[InlineData(1, "light_on_dark")]
	[InlineData(2, "any")]
	public void Polarity_Maps(int value, string expected)
	{
		Assert.Equal(expected, Bcr2dAlgorithm.ToPolarity(value));
	}

	[Theory]
	[InlineData(0, "no")]
	[InlineData(1, "yes")]
	[InlineData(2, "any")]
	public void Mirror_Maps(int value, string expected)
	{
		Assert.Equal(expected, Bcr2dAlgorithm.ToMirror(value));
	}

	[Theory]
	[InlineData(0, "square")]
	[InlineData(1, "rectangle")]
	[InlineData(2, "any")]
	public void Shape_Maps(int value, string expected)
	{
		Assert.Equal(expected, Bcr2dAlgorithm.ToShape(value));
	}

	[Theory]
	[InlineData(3)]
	[InlineData(-1)]
	public void InvalidEnums_Throw(int value)
	{
		Assert.Throws<ArgumentOutOfRangeException>(() => Bcr2dAlgorithm.ToPolarity(value));
		Assert.Throws<ArgumentOutOfRangeException>(() => Bcr2dAlgorithm.ToMirror(value));
		Assert.Throws<ArgumentOutOfRangeException>(() => Bcr2dAlgorithm.ToShape(value));
	}

	[Fact]
	public void CountLimit_RespectsInclusiveRange()
	{
		Bcr2dOptions options = new Bcr2dOptions { NumLimitEnable = true, NumLimitLow = 1, NumLimitHigh = 2 };

		Assert.True(Bcr2dAlgorithm.CountAccepted(1, options));
		Assert.True(Bcr2dAlgorithm.CountAccepted(2, options));
		Assert.False(Bcr2dAlgorithm.CountAccepted(3, options));
	}

	[Fact]
	public void Passed_RequiresAtLeastOneCode()
	{
		Bcr2dOptions options = new Bcr2dOptions();

		Assert.False(Bcr2dAlgorithm.Passed(new List<Bcr2dCode>(), options));
		Assert.True(Bcr2dAlgorithm.Passed(new List<Bcr2dCode> { new Bcr2dCode() }, options));
	}

	[Fact]
	public void Verification_IsExplicitlyRejected()
	{
		Assert.Throws<NotSupportedException>(() => Bcr2dAlgorithm.EnsureVerificationSupported(true));
		Bcr2dAlgorithm.EnsureVerificationSupported(false);
	}
}
