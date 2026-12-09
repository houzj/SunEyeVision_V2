using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Tool.CameraIO;
using Xunit;

namespace SunEyeVision.Tool.CameraIO.Tests;

public class CameraIOLogicTests
{
	private static Func<string, string> Params(Dictionary<string, string> values)
	{
		return key => values.TryGetValue(key, out string value) ? value : null;
	}

	private static CameraIOParameters DefaultParameters(IOOutTypeValue outType = IOOutTypeValue.Ng)
	{
		return CameraIOLogic.Parse(key => key == CameraIOLogic.IOOutTypeKey ? ((int)outType).ToString() : null);
	}

	[Fact]
	public void DeclaredInputPorts_KeepOriginalDeclarationOrder()
	{
		Assert.Equal(new[] { "io1", "io2", "io0", "io3", "io4" }, SunEyeVision.Tool.CameraIO.CameraIOModule.DeclaredInputPorts);
	}

	[Fact]
	public void Parse_UsesDeclarationDefaultsWhenParametersMissing()
	{
		CameraIOParameters parameters = CameraIOLogic.Parse(_ => null);

		Assert.Equal(CameraTypeValue.CommonCamera, parameters.CameraType);
		Assert.True(parameters.DurationTimeEnable);
		Assert.Equal(500, parameters.IODurationTime);
		Assert.Equal(IOEnableElectricalLevelValue.Low, parameters.IOEnableElectricalLevel);
		Assert.Equal(IOOutTypeValue.Ng, parameters.IOOutType);
		Assert.Equal(-1, parameters.CameraID);
	}

	[Fact]
	public void Parse_ReadsDeclaredParameters()
	{
		Dictionary<string, string> values = new Dictionary<string, string>
		{
			{ "CameraType", "3" },
			{ "DurationTimeEnable", "False" },
			{ "IODurationTime", "250" },
			{ "IOEnableElectricalLevel", "1" },
			{ "IOOutType", "1" },
			{ "CameraID", "7" }
		};

		CameraIOParameters parameters = CameraIOLogic.Parse(Params(values));

		Assert.Equal(CameraTypeValue.DalsaCamera, parameters.CameraType);
		Assert.False(parameters.DurationTimeEnable);
		Assert.Equal(250, parameters.IODurationTime);
		Assert.Equal(IOEnableElectricalLevelValue.High, parameters.IOEnableElectricalLevel);
		Assert.Equal(IOOutTypeValue.Ok, parameters.IOOutType);
		Assert.Equal(7, parameters.CameraID);
	}

	[Fact]
	public void Parse_RejectsInvalidEnumsAndDurationRange()
	{
		Assert.Throws<InvalidOperationException>(() => CameraIOLogic.Parse(Params(new Dictionary<string, string> { { "CameraType", "4" } })));
		Assert.Throws<InvalidOperationException>(() => CameraIOLogic.Parse(Params(new Dictionary<string, string> { { "IOOutType", "0" } })));
		Assert.Throws<InvalidOperationException>(() => CameraIOLogic.Parse(Params(new Dictionary<string, string> { { "IOEnableElectricalLevel", "3" } })));
		Assert.Throws<InvalidOperationException>(() => CameraIOLogic.Parse(Params(new Dictionary<string, string> { { "IODurationTime", "0" } })));
		Assert.Throws<InvalidOperationException>(() => CameraIOLogic.Parse(Params(new Dictionary<string, string> { { "IODurationTime", "10001" } })));
		Assert.Throws<InvalidOperationException>(() => CameraIOLogic.Parse(Params(new Dictionary<string, string> { { "DurationTimeEnable", "maybe" } })));
	}

	[Fact]
	public void GetConditionInputNames_MatchesCameraCapabilityCounts()
	{
		IReadOnlyList<string> common = CameraIOLogic.GetConditionInputNames(CameraTypeValue.CommonCamera);
		IReadOnlyList<string> smart = CameraIOLogic.GetConditionInputNames(CameraTypeValue.SmartCamera);
		IReadOnlyList<string> dalsa = CameraIOLogic.GetConditionInputNames(CameraTypeValue.DalsaCamera);

		Assert.Equal(new[] { "io1", "io2" }, common);
		Assert.Equal(new[] { "io0", "io1", "io2" }, smart);
		Assert.Equal(new[] { "io0", "io1", "io2", "io3" }, dalsa);
		Assert.Equal(2, common.Count);
		Assert.Equal(3, smart.Count);
		Assert.Equal(4, dalsa.Count);
	}

	[Fact]
	public void ShouldInvert_RequiresExactOkNgAndMatchingOutputType()
	{
		Assert.True(CameraIOLogic.ShouldInvert("OK", IOOutTypeValue.Ok));
		Assert.False(CameraIOLogic.ShouldInvert("NG", IOOutTypeValue.Ok));
		Assert.False(CameraIOLogic.ShouldInvert("ok", IOOutTypeValue.Ok));
		Assert.False(CameraIOLogic.ShouldInvert("OK ", IOOutTypeValue.Ok));
		Assert.False(CameraIOLogic.ShouldInvert(null, IOOutTypeValue.Ok));

		Assert.True(CameraIOLogic.ShouldInvert("NG", IOOutTypeValue.Ng));
		Assert.False(CameraIOLogic.ShouldInvert("OK", IOOutTypeValue.Ng));
		Assert.False(CameraIOLogic.ShouldInvert("ng", IOOutTypeValue.Ng));
		Assert.False(CameraIOLogic.ShouldInvert(string.Empty, IOOutTypeValue.Ng));
	}

	[Fact]
	public void AggregateResult_AllConditionsOkOnly()
	{
		Assert.Equal("OK", CameraIOLogic.AggregateResult(new[] { "OK", "OK" }));
		Assert.Equal("NG", CameraIOLogic.AggregateResult(new[] { "OK", "NG" }));
		Assert.Equal("NG", CameraIOLogic.AggregateResult(new[] { "OK", "ok" }));
		Assert.Equal("NG", CameraIOLogic.AggregateResult(new[] { "OK", string.Empty }));
		Assert.Equal("NG", CameraIOLogic.AggregateResult(Array.Empty<string>()));
	}

	[Fact]
	public void BuildPlan_CommonCameraUsesIo1Io2AndDuration()
	{
		CameraIOParameters parameters = DefaultParameters(IOOutTypeValue.Ng);
		Dictionary<string, string> inputs = new Dictionary<string, string>
		{
			{ "io1", "NG" },
			{ "io2", "NG" },
			{ "io0", "OK" }
		};

		CameraIOPlan plan = CameraIOLogic.BuildPlan(parameters, key => inputs.TryGetValue(key, out string value) ? value : null);

		Assert.Equal(new[] { "io1", "io2" }, plan.Conditions.Select(p => p.InputName));
		Assert.All(plan.Conditions, p => Assert.True(p.Invert));
		Assert.Equal("NG", plan.StrResult);
		Assert.False(plan.ResultOk);
		Assert.Equal(500, plan.DurationMilliseconds);
	}

	[Fact]
	public void BuildPlan_AllOkForSmartCameraAndZeroDurationWhenDisabled()
	{
		Dictionary<string, string> values = new Dictionary<string, string>
		{
			{ "CameraType", "2" },
			{ "IOOutType", "1" },
			{ "DurationTimeEnable", "False" }
		};
		CameraIOParameters parameters = CameraIOLogic.Parse(Params(values));
		Dictionary<string, string> inputs = new Dictionary<string, string>
		{
			{ "io0", "OK" },
			{ "io1", "OK" },
			{ "io2", "OK" }
		};

		CameraIOPlan plan = CameraIOLogic.BuildPlan(parameters, key => inputs.TryGetValue(key, out string value) ? value : null);

		Assert.Equal(3, plan.Conditions.Count);
		Assert.All(plan.Conditions, p => Assert.True(p.Invert));
		Assert.Equal("OK", plan.StrResult);
		Assert.True(plan.ResultOk);
		Assert.Equal(0, plan.DurationMilliseconds);
	}

	[Fact]
	public void BuildPlan_NonOkNgInputDoesNotInvertButResultIsNg()
	{
		Dictionary<string, string> values = new Dictionary<string, string> { { "CameraType", "1" }, { "IOOutType", "1" } };
		CameraIOParameters parameters = CameraIOLogic.Parse(Params(values));
		Dictionary<string, string> inputs = new Dictionary<string, string>
		{
			{ "io1", "PASS" },
			{ "io2", "OK" }
		};

		CameraIOPlan plan = CameraIOLogic.BuildPlan(parameters, key => inputs.TryGetValue(key, out string value) ? value : null);

		Assert.False(plan.Conditions[0].Invert);
		Assert.True(plan.Conditions[1].Invert);
		Assert.Equal("NG", plan.StrResult);
	}
}
