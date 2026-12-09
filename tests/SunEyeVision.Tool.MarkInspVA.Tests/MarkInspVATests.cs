using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Xml.Linq;
using SunEyeVision.Data;
using SunEyeVision.Tool.MarkInsp;
using SunEyeVision.Tool.MarkInspVA;
using Xunit;

namespace SunEyeVision.Tool.MarkInspVA.Tests;

public sealed class MarkInspVADeclarationTests
{
	private static readonly string DeclarationRoot = Path.Combine(AppContext.BaseDirectory, "Declaration");

	[Theory]
	[InlineData("IMVSMarkInspModuVA.xml", "a756218a87b43466e3c02504028827ec405006de8bd70acbfc2bb5b08751598e")]
	[InlineData("IMVSMarkInspModuVAAlgorithm.xml", "17ec68ca64636649f803abe3456ef29031cf54731126ce5c1048cff505217e9a")]
	[InlineData("IMVSMarkInspModuVAAlgorithmTab.xml", "6901f27d52589a3bc2da0de23b41223bc8d62a5e9df27a3af8c31adc200504ea")]
	[InlineData("IMVSMarkInspModuVACs.xml", "fcf66386c327ed1976709ddf26a60a98b760cfd8c6b95e2665bf4d5fd972a5bf")]
	[InlineData("IMVSMarkInspModuVADisplay.xml", "71e7d1121a5cbf10be9679384fbe339104cbddd0fea71b540618bf652d3f100c")]
	[InlineData("IMVSMarkInspModuVAImageEnable.png", "ad89b3d160e991bde943186a0e2a9ea69fc15a5761487da2636df9f746027374")]
	[InlineData("IMVSMarkInspModuVA_NormalLogo.png", "70b64bb165baabcacdd7f9d305f7e77b14e0545e5046963d86caeec9bb0252c0")]
	[InlineData("IMVSMarkInspModuVA_StateLogo.png", "b08e2acfd4b039fe5c41837fc9912ff28dcdb8e72ba9305fe3e8b092e0cf9583")]
	[InlineData("Librarys.Config", "3fa2e74934ad7cc565b6d7125579e34df2bf42ef57857a43c118e0cce61f249d")]
	[InlineData("ToolItemInfo.xml", "c96430ac237a60a2dbcbe41929347610eb28c0af1f76b3d942a8a3e82005e438")]
	public void DeclarationFile_IsByteIdenticalToOriginal(string name, string sha256)
	{
		string path = Path.Combine(DeclarationRoot, name);
		Assert.True(File.Exists(path), $"缺少声明包文件 {path}");
		using FileStream stream = File.OpenRead(path);
		string actual = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
		Assert.Equal(sha256, actual);
	}

	[Fact]
	public void DeclarationPorts_MatchXml()
	{
		XDocument document = XDocument.Load(Path.Combine(DeclarationRoot, "IMVSMarkInspModuVA.xml"));
		XElement input = document.Descendants("Category").Single(c => (string)c.Attribute("Name") == "Input");
		XElement output = document.Descendants("Category").Single(c => (string)c.Attribute("Name") == "Output");
		string[] inputNames = input.Descendants().Where(e => e.Name == "Combination" || e.Name == "Filter")
			.Select(e => (string)e.Attribute("Name")).Where(n => n != null).Distinct().ToArray();
		string[] outputNames = output.Descendants().Where(e => e.Name == "Combination" || e.Name == "Filter")
			.Select(e => (string)e.Attribute("Name")).Where(n => n != null).Distinct().ToArray();
		Assert.Equal(9, input.Elements("Items").Elements().Count());
		foreach (string expected in new[]
		{
			"InputImage", "InputMask", "InputROI", "Position Correction Info", "Inherit Run Point",
			"InheritRunAngle", "InheritRunScaleX", "InheritRunScaleY", "InputBlindPolygonString"
		})
		{
			Assert.Contains(expected, inputNames);
		}
		Assert.Equal(15, output.Elements("Items").Elements().Count());
		foreach (string expected in new[]
		{
			"MatchStatus", "MarkStatus", "MarkBoxNum", "MarkBox", "ROI", "MatchRect",
			"FlawNum", "FlawBox", "MarkFlawImage", "BlindPolygon", "BlindPolygonString", "OutputMask",
			"Output Position Correction Info"
		})
		{
			Assert.Contains(expected, outputNames);
		}
	}

	[Fact]
	public void DeclarationParameters_HaveFortyOneItems()
	{
		XDocument algorithm = XDocument.Load(Path.Combine(DeclarationRoot, "IMVSMarkInspModuVAAlgorithm.xml"));
		Assert.Equal(41, algorithm.Root.Elements("ParamItem").Count());
	}

	[Fact]
	public void AlgorithmDefaults_EqualPageDefaults()
	{
		Dictionary<string, string> algorithm = ParseAlgorithmDefaults();
		Dictionary<string, string> page = ParsePageDefaults();
		Assert.Equal(41, algorithm.Count);
		foreach (KeyValuePair<string, string> pair in algorithm)
		{
			Assert.True(page.TryGetValue(pair.Key, out string pageValue), $"参数页缺少 {pair.Key}");
			Assert.True(Normalize(pair.Value) == Normalize(pageValue),
				$"参数默认值与 Algorithm.xml 不一致：{pair.Key} algorithm={pair.Value} page={pageValue}");
		}
	}

	private static Dictionary<string, string> ParseAlgorithmDefaults()
	{
		XDocument document = XDocument.Load(Path.Combine(DeclarationRoot, "IMVSMarkInspModuVAAlgorithm.xml"));
		return document.Root.Elements("ParamItem").ToDictionary(
			item => (string)item.Element("Name"),
			item => (string)item.Element("DefaultValue"));
	}

	private static Dictionary<string, string> ParsePageDefaults()
	{
		XDocument document = XDocument.Load(Path.Combine(DeclarationRoot, "IMVSMarkInspModuVAAlgorithmTab.xml"));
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

public sealed class MarkInspVAModelTests
{
	[Fact]
	public void Trainer_BuildsCharacterTemplates_AndContainerRoundTrips()
	{
		MarkInspGrayImage image = VATestImages.ThreeCharacters();
		MarkInspVAOptions options = VATestImages.TrainOptions();
		MarkInspModel model = MarkInspVATrainer.Build(image, new MarkInspRect(0, 0, 120, 60), options);
		Assert.Equal(MarkInspKind.VA, model.Kind);
		Assert.Equal(3, model.Characters.Count);
		Assert.Equal(120 * 60, model.ReferenceGray.Length);
		byte[] data = model.Serialize();
		MarkInspModel roundTrip = MarkInspModel.Deserialize(data, MarkInspKind.VA);
		Assert.Equal(3, roundTrip.Characters.Count);
		Assert.Throws<InvalidOperationException>(() => MarkInspModel.Deserialize(data, MarkInspKind.Legacy));
	}

	[Fact]
	public void SegmentModes_ProduceExpectedCharacterGroups()
	{
		MarkInspGrayImage image = VATestImages.ThreeCharacters();
		MarkInspVAOptions options = VATestImages.TrainOptions();
		options.SegmentMode = 2;
		Assert.Equal(3, MarkInspVATrainer.Build(image, new MarkInspRect(0, 0, 120, 60), options).Characters.Count);
		options.SegmentMode = 0;
		Assert.Equal(1, MarkInspVATrainer.Build(image, new MarkInspRect(0, 0, 120, 60), options).Characters.Count);
	}
}

public sealed class MarkInspVARuntimeTests
{
	private static readonly MarkInspRect Roi = new MarkInspRect(0, 0, 120, 60);

	[Fact]
	public void NoModel_IsRejectedExplicitly()
	{
		InvalidOperationException error = Assert.Throws<InvalidOperationException>(() =>
			MarkInspVAAlgorithm.Run(VATestImages.ThreeCharacters(), Roi, null, VATestImages.TrainOptions()));
		Assert.Contains("没有模型", error.Message);
	}

	[Fact]
	public void GoodImage_MatchesAndHasNoFlaw()
	{
		MarkInspVAOptions options = VATestImages.TrainOptions();
		MarkInspGrayImage image = VATestImages.ThreeCharacters();
		MarkInspModel model = MarkInspVATrainer.Build(image, Roi, options);
		MarkInspResult result = MarkInspVAAlgorithm.Run(image, Roi, model, options);
		Assert.Equal(1, result.MatchStatus);
		Assert.Equal(3, result.MarkStatus.Length);
		Assert.All(result.MarkStatus, status => Assert.Equal(1, status));
		Assert.Equal(0, result.FlawNum);
	}

	[Fact]
	public void BrightDefect_ProducesFlawBox_AndFlawTypeGates()
	{
		MarkInspVAOptions options = VATestImages.TrainOptions();
		MarkInspGrayImage training = VATestImages.ThreeCharacters();
		MarkInspModel model = MarkInspVATrainer.Build(training, Roi, options);
		MarkInspGrayImage defect = VATestImages.ThreeCharacters();
		for (int y = 5; y < 25; y++)
		{
			for (int x = 2; x < 22; x++)
			{
				defect.Pixels[y * defect.Width + x] = 255;
			}
		}
		options.FlawType = 1;
		MarkInspResult bright = MarkInspVAAlgorithm.Run(defect, Roi, model, options);
		Assert.True(bright.FlawNum >= 1, $"FlawType=1 未检出亮缺陷：match={bright.MatchStatus}, nonzero={bright.FlawImage.Count(v => v == 255)}");
		options.FlawType = 2;
		MarkInspResult darkOnly = MarkInspVAAlgorithm.Run(defect, Roi, model, options);
		Assert.Equal(0, darkOnly.FlawNum);
	}

	[Fact]
	public void DarkDefect_ProducesFlawBox_AndFlawTypeGates()
	{
		MarkInspVAOptions options = VATestImages.TrainOptions();
		MarkInspGrayImage training = VATestImages.ThreeCharacters();
		MarkInspModel model = MarkInspVATrainer.Build(training, Roi, options);
		MarkInspGrayImage defect = VATestImages.ThreeCharacters();
		for (int y = 5; y < 25; y++)
		{
			for (int x = 2; x < 22; x++)
			{
				defect.Pixels[y * defect.Width + x] = 0;
			}
		}
		options.FlawType = 2;
		MarkInspResult dark = MarkInspVAAlgorithm.Run(defect, Roi, model, options);
		Assert.True(dark.FlawNum >= 1, $"FlawType=2 未检出暗缺陷：match={dark.MatchStatus}, nonzero={dark.FlawImage.Count(v => v == 255)}");
		options.FlawType = 1;
		MarkInspResult brightOnly = MarkInspVAAlgorithm.Run(defect, Roi, model, options);
		Assert.Equal(0, brightOnly.FlawNum);
	}

	[Fact]
	public void InvalidFlawTypeOrSegmentMode_IsRejected()
	{
		MarkInspVAOptions options = VATestImages.TrainOptions();
		options.FlawType = 9;
		MarkInspGrayImage image = VATestImages.ThreeCharacters();
		MarkInspModel model = MarkInspVATrainer.Build(image, Roi, VATestImages.TrainOptions());
		Assert.Throws<NotSupportedException>(() => MarkInspVAAlgorithm.Run(image, Roi, model, options));
		options = VATestImages.TrainOptions();
		options.SegmentMode = 9;
		Assert.Throws<NotSupportedException>(() => MarkInspVATrainer.Build(image, Roi, options));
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
		Assert.Throws<NotSupportedException>(() => MarkInspVAModule.EnsureGray8(image, "VA 字符缺陷检测"));
	}
}

internal static class VATestImages
{
	public static MarkInspGrayImage ThreeCharacters()
	{
		byte[] pixels = Enumerable.Repeat((byte)200, 120 * 60).ToArray();
		DrawRect(pixels, 120, 10, 20, 12, 20, 20);
		DrawRect(pixels, 120, 40, 20, 12, 20, 20);
		DrawRect(pixels, 120, 70, 20, 12, 20, 20);
		return new MarkInspGrayImage(120, 60, pixels);
	}

	public static MarkInspVAOptions TrainOptions()
	{
		return new MarkInspVAOptions
		{
			MinCharArea = 5,
			MinCharWidth = 5,
			BinarizeScale = 0.4,
			BinarizeWinSize = 15,
			HardThreshold = 128,
			TextPolarity = 0,
			SegmentMode = 2,
			FlawType = 3,
			BrightThreshold = 20,
			DarkThreshold = 20,
			BrightVarScale = 0.1,
			DarkVarScale = 0.1,
			BlobMinArea = 12,
			ExactMatchMinScore = 0.5,
			ExactMatchToleranceX = 2,
			ExactMatchToleranceY = 2,
			RoughMatchMinScore = 0.4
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
