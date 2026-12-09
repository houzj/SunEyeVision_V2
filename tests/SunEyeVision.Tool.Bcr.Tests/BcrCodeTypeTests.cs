using System;
using System.Collections.Generic;
using SunEyeVision.Tool.Bcr;
using Xunit;

namespace SunEyeVision.Tool.Bcr.Tests;

/// <summary>
/// 码制选择与码制回映射：六个开关 → HALCON CodeType 列表；HALCON decoded_types → MVD_1DCODE_TYPE。
/// 枚举证据：Development/V4.x/Includes/MVD_AlgoParamDefine.h:327-340。
/// </summary>
public class BcrCodeTypeTests
{
	private static BcrOptions AllOn()
	{
		return new BcrOptions
		{
			Code39 = true,
			Code128 = true,
			Code93 = true,
			Codabar = true,
			Ean = true,
			Itf25 = true
		};
	}

	[Fact]
	public void AllSwitches_ProduceSevenHalconTypes()
	{
		List<BcrCodeType> types = BcrAlgorithm.BuildCodeTypes(AllOn());

		Assert.Equal(7, types.Count);
		Assert.Equal(new[] { "Code 39", "Code 128", "Code 93", "Codabar", "EAN-13", "EAN-8", "2/5 Interleaved" },
			types.ConvertAll(t => t.HalconType));
	}

	[Fact]
	public void EanSwitch_CoversBothEan13AndEan8()
	{
		BcrOptions options = new BcrOptions { Ean = true };

		List<BcrCodeType> types = BcrAlgorithm.BuildCodeTypes(options);

		Assert.Equal(2, types.Count);
		Assert.Equal(BcrAlgorithm.TypeEan13, types[0].VmType);
		Assert.Equal(BcrAlgorithm.TypeEan8, types[1].VmType);
	}

	[Fact]
	public void NoSwitch_Throws()
	{
		Assert.Throws<InvalidOperationException>(() => BcrAlgorithm.BuildCodeTypes(new BcrOptions()));
	}

	[Theory]
	[InlineData("Code 39", 8)]
	[InlineData("Code 128", 10)]
	[InlineData("Code 93", 9)]
	[InlineData("Codabar", 6)]
	[InlineData("EAN-13", 4)]
	[InlineData("EAN-8", 1)]
	[InlineData("2/5 Interleaved", 7)]
	[InlineData("GS1-128", 10)]
	[InlineData("unknown", 0)]
	public void DecodedType_MapsToVmEnum(string halconType, int expected)
	{
		Assert.Equal(expected, BcrAlgorithm.ToVmCodeType(halconType));
	}

	[Fact]
	public void CountLimit_RespectsInclusiveRange()
	{
		BcrOptions options = new BcrOptions { NumLimitEnable = true, NumLimitLow = 2, NumLimitHigh = 3 };

		Assert.False(BcrAlgorithm.CountAccepted(1, options));
		Assert.True(BcrAlgorithm.CountAccepted(2, options));
		Assert.True(BcrAlgorithm.CountAccepted(3, options));
		Assert.False(BcrAlgorithm.CountAccepted(4, options));
	}

	[Fact]
	public void Passed_RequiresAtLeastOneCode()
	{
		BcrOptions options = new BcrOptions();

		Assert.False(BcrAlgorithm.Passed(new List<BcrCode>(), options));
		Assert.True(BcrAlgorithm.Passed(new List<BcrCode> { new BcrCode() }, options));
	}

	[Fact]
	public void Verification_IsExplicitlyRejected()
	{
		Assert.Throws<NotSupportedException>(() => BcrAlgorithm.EnsureVerificationSupported(true));
		BcrAlgorithm.EnsureVerificationSupported(false);
	}

	[Fact]
	public void RoiScale_ScalesGeometryButNotFullImage()
	{
		BcrRoi full = BcrRoi.Full();
		Assert.True(ReferenceEquals(full, full.Scale(0.5)));

		BcrRoi box = new BcrRoi { IsFull = false, CenterX = 100, CenterY = 50, Width = 40, Height = 20, AngleDeg = 10 };
		BcrRoi scaled = box.Scale(0.5);

		Assert.Equal(50, scaled.CenterX);
		Assert.Equal(25, scaled.CenterY);
		Assert.Equal(20, scaled.Width);
		Assert.Equal(10, scaled.Height);
		Assert.Equal(10, scaled.AngleDeg);
	}
}
