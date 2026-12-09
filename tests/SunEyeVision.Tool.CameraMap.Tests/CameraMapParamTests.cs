using SunEyeVision.Tool.CameraMap;
using Xunit;

namespace SunEyeVision.Tool.CameraMap.Tests;

/// <summary>
/// DataN 启用位解析自测。原厂 SetParam(0x18000ce30)：
///   strcmp(param, "Data…") 命中后用 sscanf_s(paramValue, "Data%d#%d") 取两个整数，
///   第一个是组号 N、第二个是启用位 K，K≠0 时 GetProcessInput(0x18000a710) 才读该组。
/// </summary>
public class CameraMapParamTests
{
	[Theory]
	[InlineData("Data1#1", 1, 1)]
	[InlineData("Data3#1", 3, 1)]
	[InlineData("Data8#0", 8, 0)]
	[InlineData("Data2#-1", 2, -1)]
	[InlineData("Data1#1,true,1", 1, 1)]
	[InlineData("Data1#1abc", 1, 1)]
	public void TryParseDataTag_ValidValues_ReturnsGroupAndFlag(string text, int expectedGroup, int expectedFlag)
	{
		Assert.True(CameraMapModule.TryParseDataTag(text, out int group, out int flag));
		Assert.Equal(expectedGroup, group);
		Assert.Equal(expectedFlag, flag);
	}

	[Theory]
	[InlineData("")]
	[InlineData("1#1")]
	[InlineData("DataX#1")]
	[InlineData("Data1")]
	[InlineData("Data1#")]
	[InlineData("Data#1")]
	public void TryParseDataTag_InvalidValues_ReturnsFalse(string text)
	{
		Assert.False(CameraMapModule.TryParseDataTag(text, out _, out _));
	}
}
