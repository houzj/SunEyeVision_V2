using System.Linq;
using SunEyeVision.Tool.PyShellModule;
using Xunit;

namespace SunEyeVision.Tool.PyShellModule.Tests;

/// <summary>
/// 组合类型字段映射回归测试。
///
/// 叶子名取自原厂 <c>Logic/PyShellModule/libShTool.pyd</c> 内置字段表；
/// 这里逐类型固定下来，避免后续改动与原件漂移。
/// </summary>
public class ScriptCompositeTypesTests
{
	[Theory]
	[InlineData("ROIBOX", "roicenterx,roicentery,roiwidth,roiheight,roiangle")]
	[InlineData("CIRCLE", "radius,centerx,centery")]
	[InlineData("POINT", "pointx,pointy")]
	[InlineData("LINE", "LineStartPointX,LineStartPointY,LineEndPointX,LineEndPointY")]
	[InlineData("RECT", "rectx,recty,width,height")]
	[InlineData("ELLIPSE", "centerx,centery,majorradius,minorradius,angle")]
	[InlineData("IMAGE", "Image,ImageWidth,ImageHeight,ImagePixelFormat")]
	public void GetLeafNames_MatchesOriginalModule(string valueType, string expected)
	{
		Assert.Equal(expected, string.Join(",", ScriptCompositeTypes.GetLeafNames(valueType)));
	}

	[Fact]
	public void GetLeafNames_Annulus_MatchesOriginalModule()
	{
		const string expected = "DetectAnnulusCenterX,DetectAnnulusCenterY,DetectAnnulusInnerRadius,"
			+ "DetectAnnulusOuterRadius,DetectAnnulusStartAngle,DetectAnnulusAngleExtend";

		Assert.Equal(expected, string.Join(",", ScriptCompositeTypes.GetLeafNames("ROIANNULUS")));
		Assert.Equal(expected, string.Join(",", ScriptCompositeTypes.GetLeafNames("ANNULUS")));
	}

	[Fact]
	public void GetLeafNames_Fixture_KeepsOriginalTypo()
	{
		const string expected = "initpointx,initpointy,initangle,initscalex,initscaley,"
			+ "runpointx,runpointy,runalgle,runscalex,runscaley";

		Assert.Equal(expected, string.Join(",", ScriptCompositeTypes.GetLeafNames("FIXTURE")));
		Assert.Contains("runalgle", ScriptCompositeTypes.GetLeafNames("FIXTURE"));
	}

	[Fact]
	public void GetFieldNames_UsesScriptDataClassFields()
	{
		Assert.Equal("center_x,center_y,width,height,angle",
			string.Join(",", ScriptCompositeTypes.GetFieldNames("ROIBOX")));
		Assert.Equal("start_point_x,start_point_y,end_point_x,end_point_y",
			string.Join(",", ScriptCompositeTypes.GetFieldNames("LINE")));
		Assert.Equal("width,height,pixel_format,buffer,dataLen",
			string.Join(",", ScriptCompositeTypes.GetFieldNames("IMAGE")));
	}

	[Theory]
	[InlineData("POLYGON", "pointnumber,pointx,pointy")]
	[InlineData("ROIPOLYGON", "pointnumber,pointx,pointy")]
	[InlineData("pointset", "buffer,dataLen")]
	public void GetLeafNames_PolygonAndPointSet_MatchOriginalFieldTable(string valueType, string expected)
	{
		// 原厂 组合数据类型字段定义.py:67-70（PointSet=buffer/dataLen）、90-94（RoiPolygon=point_num/point_x/point_y）；
		// 叶子名与 libShTool.pyd 全局变量口径一致（%pointnumber / %pointx% / %pointy%）。
		Assert.Equal(expected, string.Join(",", ScriptCompositeTypes.GetLeafNames(valueType)));
	}

	[Theory]
	[InlineData("int")]
	[InlineData("float")]
	public void IsSupported_ReturnsFalse_ForScalarTypes(string valueType)
	{
		Assert.False(ScriptCompositeTypes.IsSupported(valueType));
		Assert.Empty(ScriptCompositeTypes.GetLeafNames(valueType));
	}

	[Theory]
	[InlineData("ROIBOX")]
	[InlineData("CIRCLE")]
	[InlineData("POINT")]
	[InlineData("LINE")]
	[InlineData("ROIANNULUS")]
	[InlineData("ANNULUS")]
	[InlineData("RECT")]
	[InlineData("ELLIPSE")]
	[InlineData("FIXTURE")]
	[InlineData("POLYGON")]
	[InlineData("ROIPOLYGON")]
	[InlineData("pointset")]
	public void IsSupported_ReturnsTrue_ForBridgedTypes(string valueType)
	{
		Assert.True(ScriptCompositeTypes.IsSupported(valueType));
		Assert.Equal(ScriptCompositeTypes.GetLeafNames(valueType).Length,
			ScriptCompositeTypes.GetFieldNames(valueType).Length);
	}
}
