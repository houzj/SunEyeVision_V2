using Xunit;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Xml.Linq;
using SunEyeVision.Data;
using SunEyeVision.Tool.MarkInsp;

namespace SunEyeVision.Tool.MarkInsp.Tests;

public sealed class MarkInspDeclarationTests
{
	private static readonly string DeclarationRoot = Path.Combine(AppContext.BaseDirectory, "Declaration");

	[Theory]
	[InlineData("IMVSMarkInspModu.xml", "d4970a3ca30a909edcb12089f8365c8b72adad2c8fe94922863a5f7cfed0eba8")]
	[InlineData("IMVSMarkInspModuAlgorithm.xml", "20430f5e47a1a25ccd8ef65d7ecac19a30e9c99df23b9e8419beac94872e05b4")]
	[InlineData("IMVSMarkInspModuAlgorithmTab.xml", "6afabe18546d6b984ede8898b3d26592f083a3dd888717cadfa12f0a87d683cf")]
	[InlineData("IMVSMarkInspModuCs.xml", "4dcabfdeae1cb9748aadd8e75cb8f9ee2129c77a080cd765d07c48158487f5a8")]
	[InlineData("IMVSMarkInspModuDisplay.xml", "fcbf896b38b770468b474d646bc838e30c179dbf0411ff79d653bda58545f740")]
	[InlineData("IMVSMarkInspModuImageEnable.png", "ad89b3d160e991bde943186a0e2a9ea69fc15a5761487da2636df9f746027374")]
	[InlineData("IMVSMarkInspModu_NormalLogo.png", "70b64bb165baabcacdd7f9d305f7e77b14e0545e5046963d86caeec9bb0252c0")]
	[InlineData("IMVSMarkInspModu_StateLogo.png", "b08e2acfd4b039fe5c41837fc9912ff28dcdb8e72ba9305fe3e8b092e0cf9583")]
	public void DeclarationFile_IsByteIdenticalToOriginal(string name, string sha256)
	{
		string path = Path.Combine(DeclarationRoot, name);
		Assert.True(File.Exists(path), $"缺少声明包文件 {path}");
		using FileStream stream = File.OpenRead(path);
		string actual = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
		Assert.Equal(sha256, actual);
	}

	[Fact]
	public void DeclarationPackage_HasNoToolItemInfo()
	{
		Assert.False(File.Exists(Path.Combine(DeclarationRoot, "ToolItemInfo.xml")),
			"旧版 IMVSMarkInspModu 原厂包无 ToolItemInfo.xml（工具箱不显示），迁移不得补造");
	}

	[Fact]
	public void DeclarationPorts_MatchXml()
	{
		XDocument document = XDocument.Load(Path.Combine(DeclarationRoot, "IMVSMarkInspModu.xml"));
		XElement input = document.Descendants("Category").Single(c => (string)c.Attribute("Name") == "Input");
		XElement output = document.Descendants("Category").Single(c => (string)c.Attribute("Name") == "Output");
		string[] inputNames = input.Descendants().Where(e => e.Name == "Combination" || e.Name == "Filter")
			.Select(e => (string)e.Attribute("Name")).Where(n => n != null).Distinct().ToArray();
		string[] outputNames = output.Descendants().Where(e => e.Name == "Combination" || e.Name == "Filter")
			.Select(e => (string)e.Attribute("Name")).Where(n => n != null).Distinct().ToArray();
		Assert.Equal(3, input.Elements("Items").Elements().Count());
		Assert.Contains("InputImage", inputNames);
		Assert.Contains("InputROI", inputNames);
		Assert.Contains("Position Correction Info", inputNames);
		foreach (string expected in new[]
		{
			"MatchStatus", "MarkStatus", "MarkBoxNum", "MarkBox", "ROI", "MatchRect",
			"FlawNum", "FlawBox", "MarkFlawImage"
		})
		{
			Assert.Contains(expected, outputNames);
		}
		Assert.Equal(11, output.Elements("Items").Elements().Count());
	}

	[Fact]
	public void DeclarationParameters_HaveFiftyItems()
	{
		XDocument algorithm = XDocument.Load(Path.Combine(DeclarationRoot, "IMVSMarkInspModuAlgorithm.xml"));
		Assert.Equal(50, algorithm.Root.Elements("ParamItem").Count());
	}

	[Fact]
	public void AlgorithmDefaults_EqualPageDefaults()
	{
		Dictionary<string, string> algorithm = ParseAlgorithmDefaults();
		Dictionary<string, string> page = ParsePageDefaults();
		Assert.Equal(50, algorithm.Count);
		foreach (KeyValuePair<string, string> pair in algorithm)
		{
			Assert.True(page.TryGetValue(pair.Key, out string pageValue), $"参数页缺少 {pair.Key}");
			Assert.True(Normalize(pair.Value) == Normalize(pageValue),
				$"参数默认值与 Algorithm.xml 不一致：{pair.Key} algorithm={pair.Value} page={pageValue}");
		}
	}

	private static Dictionary<string, string> ParseAlgorithmDefaults()
	{
		XDocument document = XDocument.Load(Path.Combine(DeclarationRoot, "IMVSMarkInspModuAlgorithm.xml"));
		return document.Root.Elements("ParamItem").ToDictionary(
			item => (string)item.Element("Name"),
			item => (string)item.Element("DefaultValue"));
	}

	private static Dictionary<string, string> ParsePageDefaults()
	{
		XDocument document = XDocument.Load(Path.Combine(DeclarationRoot, "IMVSMarkInspModuAlgorithmTab.xml"));
		string[] paramTags = { "Integer", "Float", "Boolean", "Enumeration", "IntegerBettween", "FloatBettween", "String", "StringBx" };
		Dictionary<string, string> result = new Dictionary<string, string>();
		foreach (XElement element in document.Descendants())
		{
			if (!paramTags.Contains(element.Name.LocalName))
			{
				continue;
			}
			string name = (string)element.Attribute("Name");
			string value = (string)element.Element("DefaultValue");
			if (name != null && value != null)
			{
				result[name] = value;
			}
		}
		return result;
	}

	private static string Normalize(string value)
	{
		if (value.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			return Convert.ToInt64(value, 16).ToString();
		}
		if (bool.TryParse(value, out bool flag))
		{
			return flag ? "true" : "false";
		}
		if (double.TryParse(value, System.Globalization.NumberStyles.Float,
			System.Globalization.CultureInfo.InvariantCulture, out double number))
		{
			return number.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
		}
		return value;
	}
}

public sealed class MarkInspModelTests
{
	[Fact]
	public void Trainer_BuildsCharacterTemplates_AndContainerRoundTrips()
	{
		MarkInspGrayImage image = TestImages.ThreeCharacters();
		MarkInspOptions options = TestImages.TrainOptions();
		MarkInspModel model = MarkInspTrainer.Build(image, new MarkInspRect(0, 0, 120, 60), options);
		Assert.Equal(MarkInspKind.Legacy, model.Kind);
		Assert.Equal(3, model.Characters.Count);
		Assert.Equal(120 * 60, model.ReferenceGray.Length);
		Assert.All(model.Characters, c => Assert.True(c.Mask.Length > 0 && c.Area > 0));
		byte[] data = model.Serialize();
		MarkInspModel roundTrip = MarkInspModel.Deserialize(data, MarkInspKind.Legacy);
		Assert.Equal(model.Characters.Count, roundTrip.Characters.Count);
		Assert.Equal(model.ReferenceGray, roundTrip.ReferenceGray);
		Assert.Equal(model.RoiWidth, roundTrip.RoiWidth);
		Assert.Throws<InvalidOperationException>(() => MarkInspModel.Deserialize(data, MarkInspKind.VA));
	}

	[Fact]
	public void Trainer_WithoutEnoughCharacters_Throws()
	{
		MarkInspGrayImage image = TestImages.Blank();
		Assert.Throws<InvalidOperationException>(() =>
			MarkInspTrainer.Build(image, new MarkInspRect(0, 0, 120, 60), TestImages.TrainOptions()));
	}
}

public sealed class MarkInspRuntimeTests
{
	private static readonly MarkInspRect Roi = new MarkInspRect(0, 0, 120, 60);

	[Fact]
	public void NoModel_IsRejectedExplicitly()
	{
		InvalidOperationException error = Assert.Throws<InvalidOperationException>(() =>
			MarkInspAlgorithm.Run(TestImages.ThreeCharacters(), Roi, null, TestImages.TrainOptions()));
		Assert.Contains("没有模型", error.Message);
	}

	[Fact]
	public void GoodImage_MatchesAndHasNoFlaw()
	{
		MarkInspOptions options = TestImages.TrainOptions();
		MarkInspGrayImage image = TestImages.ThreeCharacters();
		MarkInspModel model = MarkInspTrainer.Build(image, Roi, options);
		MarkInspResult result = MarkInspAlgorithm.Run(image, Roi, model, options);
		Assert.Equal(1, result.MatchStatus);
		Assert.Equal(3, result.MarkStatus.Length);
		Assert.All(result.MarkStatus, status => Assert.Equal(1, status));
		Assert.Equal(0, result.FlawNum);
	}

	[Fact]
	public void BrightDefect_ProducesFlawBox()
	{
		MarkInspOptions options = TestImages.TrainOptions();
		MarkInspGrayImage training = TestImages.ThreeCharacters();
		MarkInspModel model = MarkInspTrainer.Build(training, Roi, options);
		MarkInspGrayImage defect = TestImages.ThreeCharacters();
		for (int y = 5; y < 25; y++)
		{
			for (int x = 2; x < 22; x++)
			{
				defect.Pixels[y * defect.Width + x] = 255;
			}
		}
		MarkInspResult result = MarkInspAlgorithm.Run(defect, Roi, model, options);
		Assert.True(result.FlawNum >= 1, $"亮缺陷未产出 FlawBox：match={result.MatchStatus}, mark={string.Join(",", result.MarkStatus)}, nonzero={result.FlawImage.Count(v => v == 255)}, flaw={result.FlawNum}");
		Assert.Contains(result.FlawBoxes, box => box.X <= 2 && box.Y <= 5);
		Assert.True(result.FlawImage.Any(v => v == 255));
	}

	[Fact]
	public void FlawType_GatesDarkDefect()
	{
		MarkInspOptions options = TestImages.TrainOptions();
		MarkInspGrayImage training = TestImages.ThreeCharacters();
		MarkInspModel model = MarkInspTrainer.Build(training, Roi, options);
		MarkInspGrayImage defect = TestImages.ThreeCharacters();
		for (int y = 25; y < 33; y++)
		{
			for (int x = 13; x < 21; x++)
			{
				defect.Pixels[y * defect.Width + x] = 0;
			}
		}
		options.FlawType = 2;
		MarkInspResult darkOnly = MarkInspAlgorithm.Run(defect, Roi, model, options);
		Assert.True(darkOnly.FlawNum >= 1, $"FlawType=2（暗缺陷）未检出暗缺陷：match={darkOnly.MatchStatus}, mark={string.Join(",", darkOnly.MarkStatus)}, nonzero={darkOnly.FlawImage.Count(v => v == 255)}");
		options.FlawType = 1;
		MarkInspResult brightOnly = MarkInspAlgorithm.Run(defect, Roi, model, options);
		Assert.Equal(0, brightOnly.FlawNum);
	}

	[Fact]
	public void InvalidFlawType_IsRejected()
	{
		MarkInspOptions options = TestImages.TrainOptions();
		options.FlawType = 9;
		MarkInspGrayImage image = TestImages.ThreeCharacters();
		MarkInspModel model = MarkInspTrainer.Build(image, Roi, TestImages.TrainOptions());
		Assert.Throws<NotSupportedException>(() => MarkInspAlgorithm.Run(image, Roi, model, options));
	}

	[Fact]
	public void NonMono8Input_IsRejected()
	{
		ImageData image = new ImageData
		{
			Width = 4,
			Height = 4,
			ImageBuffer = new byte[4 * 4 * 3],
			PixelFormat = System.Windows.Media.PixelFormats.Rgb24,
			DetailedPixelFormat = 35127316
		};
		Assert.Throws<NotSupportedException>(() => MarkInspModule.EnsureGray8(image, "字符缺陷检测"));
	}
}

internal static class TestImages
{
	public static MarkInspGrayImage Blank()
	{
		return new MarkInspGrayImage(120, 60, new byte[120 * 60]);
	}

	public static MarkInspGrayImage ThreeCharacters()
	{
		byte[] pixels = new byte[120 * 60];
		DrawRect(pixels, 120, 10, 20, 12, 20, 255);
		DrawRect(pixels, 120, 40, 20, 12, 20, 255);
		DrawRect(pixels, 120, 70, 20, 12, 20, 255);
		return new MarkInspGrayImage(120, 60, pixels);
	}

	public static MarkInspOptions TrainOptions()
	{
		return new MarkInspOptions
		{
			MarkAreaMin = 5,
			GrayThresh = 128,
			MarkPolar = 1,
			MarkWidthMin = 5,
			MarkWidthMax = 40,
			MarkHeighthMin = 5,
			MarkHeighthMax = 40,
			MatchToleranceX = 10,
			MatchToleranceY = 10,
			AreaThresh = 12,
			BlockNumX = 1,
			BlockNumY = 1,
			NormlizeType = 0,
			MatchMarkMinScore = 0.5,
			MarkModelType = 1
		};
	}

	private static void DrawRect(byte[] pixels, int width, int x, int y, int rectWidth, int rectHeight, byte value)
	{
		for (int yy = y; yy < y + rectHeight; yy++)
		{
			for (int xx = x; xx < x + rectWidth; xx++)
			{
				pixels[yy * width + xx] = value;
			}
		}
	}
}
