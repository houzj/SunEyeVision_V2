using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Xunit;

namespace SunEyeVision.Tool.MatrixCircleFind.Tests;

/// <summary>
/// 声明包核对（迁移副本原样拷贝，不做任何修正）：
///   · 端口名逐字一致（输入 5、输出 20），含原厂拼写 <c>CircleCoutourPoint</c>；
///   · 原厂 <c>MatrixCircleFindNum</c> 元素里多出的「&gt;」文本不影响端口解析（属性驱动）；
///   · 代码消费的参数键都能在 Algorithm.xml 或 AlgorithmTab.xml 里找到（0 缺失）。
/// </summary>
public class MatrixCircleFindDeclarationTests
{
	private static readonly string[] InputPorts =
	{
		"InputImage", "InputROI", "InputROIAnnulus", "Position Correction Info", "InputBlindPolygonString"
	};

	private static readonly string[] OutputPorts =
	{
		"ModuRunTime", "ModuStatus", "OutputCircleAnnulusStatus", "MatrixCircleFindNum",
		"OutputCircleAnnulus", "FitError", "CircleCoutourPoint", "EdgePointStatus", "EdgePointNum",
		"ROI", "ROIAnnulus", "CaliperBoxStatus", "CaliperBoxNum", "CaliperBox",
		"DetectCaliperBoxStatus", "DetectCaliperBoxNum", "DetectCaliperBox",
		"BlindPolygon", "BlindPolygonString", "Output Position Correction Info"
	};

	[Fact]
	public void ModuleXml_DeclaresFiveInputsAndTwentyOutputs()
	{
		XElement root = LoadDeclaration("IMVSMatrixCircleFindModu.xml");

		Assert.Equal(InputPorts, PortNames(root, "Input"));
		Assert.Equal(OutputPorts, PortNames(root, "Output"));
		Assert.Equal(5, PortNames(root, "Input").Length);
		Assert.Equal(20, PortNames(root, "Output").Length);
	}

	[Fact]
	public void ModuleXml_StrayGreaterThanInMatrixCircleFindNum_DoesNotBreakPortName()
	{
		XElement root = LoadDeclaration("IMVSMatrixCircleFindModu.xml");
		XElement filter = root.Descendants("Filter")
			.Single(element => (string)element.Attribute("Name") == "MatrixCircleFindNum");

		// 原厂文本里确实多了一个「>」（照抄，不修正）；端口名/类型来自属性，不受文本影响。
		Assert.Equal(">", filter.Value.Trim());
		Assert.Equal("int", (string)filter.Attribute("ValueType"));
		// 该端口是标量（原厂没写 IsArray），值 = 找到的圆个数。
		Assert.Null(filter.Attribute("IsArray"));
	}

	[Fact]
	public void ModuleXml_KeepsOriginalCircleCoutourPointSpelling()
	{
		XElement root = LoadDeclaration("IMVSMatrixCircleFindModu.xml");
		XElement contour = root.Descendants("Combination")
			.Single(element => (string)element.Attribute("Name") == "CircleCoutourPoint");

		Assert.Equal("POINT", (string)contour.Attribute("Style"));
		Assert.Equal("true", (string)contour.Attribute("IsArray"));
		Assert.Equal(new[] { "EdgePointX", "EdgePointY" }, LeafNames(contour));
	}

	[Fact]
	public void AlgorithmDeclaration_ContainsEveryParameterKeyConsumedByCode()
	{
		XElement algorithm = LoadDeclaration("IMVSMatrixCircleFindModuAlgorithm.xml");
		XElement algorithmTab = LoadDeclaration("IMVSMatrixCircleFindModuAlgorithmTab.xml");
		var declared = new HashSet<string>(StringComparer.Ordinal);
		foreach (XElement element in algorithm.Descendants().Concat(algorithmTab.Descendants()))
		{
			string name = (string)element.Attribute("Name");
			if (!string.IsNullOrEmpty(name))
			{
				declared.Add(name);
			}
		}

		List<string> keys = ConsumedKeys();
		Assert.NotEmpty(keys);
		string[] missing = keys.Where(key => !declared.Contains(key)).ToArray();
		Assert.True(missing.Length == 0, $"代码消费但声明包缺失的参数键：{string.Join(", ", missing)}");
	}

	[Fact]
	public void AlgorithmDeclaration_DefaultValues_MatchOriginalPackage()
	{
		XElement algorithm = LoadDeclaration("IMVSMatrixCircleFindModuAlgorithm.xml");
		Dictionary<string, string> defaults = algorithm.Elements("ParamItem")
			.ToDictionary(item => (string)item.Element("Name"), item => (string)item.Element("DefaultValue"), StringComparer.Ordinal);

		Assert.Equal("1", defaults["FindMode"]);
		Assert.Equal("3", defaults["EdgePolarity"]);
		Assert.Equal("15", defaults["EdgeThresh"]);
		Assert.Equal("2", defaults["EdgeWidth"]);
		Assert.Equal("30", defaults["RadNum"]);
		Assert.Equal("0", defaults["RejectNum"]);
		Assert.Equal("False", defaults["CoarseDetectFlag"]);
		Assert.Equal("2", defaults["InitType"]);
		Assert.Equal("2", defaults["FitFun"]);
		// 原厂把 MinRadius/MaxRadius 注释掉（没有默认值），本工具按可选参数读。
		Assert.False(defaults.ContainsKey("MinRadius"));
		Assert.False(defaults.ContainsKey("MaxRadius"));
	}

	private static string[] LeafNames(XElement combination)
	{
		return combination.Element("Filters").Elements("Filter")
			.Select(filter => (string)filter.Attribute("Name"))
			.ToArray();
	}

	private static string[] PortNames(XElement root, string categoryName)
	{
		XElement category = root.Descendants("Category")
			.Single(element => (string)element.Attribute("Name") == categoryName);
		return category.Element("Items").Elements()
			.Select(item => (string)item.Attribute("Name"))
			.ToArray();
	}

	private static List<string> ConsumedKeys()
	{
		return typeof(MatrixCircleFindParamKeys)
			.GetFields(BindingFlags.Public | BindingFlags.Static)
			.Where(field => field.IsLiteral && field.FieldType == typeof(string))
			.Select(field => (string)field.GetRawConstantValue())
			.ToList();
	}

	private static XElement LoadDeclaration(string fileName)
	{
		string path = Path.Combine(AppContext.BaseDirectory, "Declaration", fileName);
		Assert.True(File.Exists(path), $"声明包未复制到测试输出：{path}");
		return XDocument.Load(path).Root;
	}
}
