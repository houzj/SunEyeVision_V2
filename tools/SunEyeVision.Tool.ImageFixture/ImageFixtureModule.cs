using System;
using System.Globalization;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageFixture;

/// <summary>
/// 图像修正模块（原厂 ImageProcessing/IMVSImageFixtureModu）。
///
/// 端口与参数声明沿用原厂（包内 ImageFixture.xml / AlgorithmTab / Display）。
/// 手册 13.10.9：根据位置修正信息把运行位姿下的物体纠偏回基准位姿，输出图像并透传修正信息。
/// 运行参数 SelectWay：0=按信息（订阅修正信息，本版支持）、1=按点、2=按坐标（尚未迁移，命中即报错）。
/// </summary>
public class ImageFixtureModule : SevModule
{
	private const int Mono8PixelFormat = 17301505;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	// 模块名由基类写入，不要用可选参数，否则反射找不到构造。
	public ImageFixtureModule(object param)
		: base(param, "IMVSImageFixtureModu")
	{
	}

	public override void ExecuteModule()
	{
		ImageData image = Inputs["InputImage"]?.Children["InImage"]?.GetValue(ExecuteCount, 0) as ImageData;
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException("图像修正未取到输入图像（InputImage.InImage）");
		}
		if ((long)image.ImageBuffer.Length != (long)image.Width * image.Height)
		{
			throw new NotSupportedException($"图像修正当前仅支持 MONO8 输入（{image.Width}x{image.Height} 缓冲 {image.ImageBuffer.Length} 字节）");
		}

		int selectWay = ReadSelectWay();
		if (selectWay != 0)
		{
			throw new NotSupportedException($"图像修正运行参数 SelectWay={selectWay} 尚未迁移（当前仅支持 0=按信息）");
		}

		SevIO fixture = Inputs["Position Correction Info"];
		if (fixture?.RelateIO == null)
		{
			throw new InvalidOperationException("图像修正未连接位置修正信息（Position Correction Info）");
		}

		FixturePose basePose = ReadPose(fixture, "Fixtured Point", "FixtureInitPoint", "FixtureInit");
		FixturePose runPose = ReadPose(fixture, "Unfixtured Point", "FixtureRunPoint", "FixtureRun");

		ImageData output = ImageFixtureAlgorithm.Run(image, basePose, runPose);

		PublishImage(output);
		PublishFixture(fixture);
	}

	/// <summary>
	/// 读位置修正位姿。点为必填（缺失即报错）；角度/缩放为可选端口
	/// （声明 IsForce=false），上游未发布时按 0 度 / 1 倍处理——这是「未发布」而非「数据无效」，
	/// 与声明口径一致，并在差异清单登记。
	/// </summary>
	private FixturePose ReadPose(SevIO fixture, string pointGroup, string pointPrefix, string prefix)
	{
		return new FixturePose
		{
			PointX = ReadRequired(fixture, pointGroup, pointPrefix + "X"),
			PointY = ReadRequired(fixture, pointGroup, pointPrefix + "Y"),
			AngleDeg = ReadOptional(fixture, prefix + "Angle"),
			ScaleX = ReadOptional(fixture, prefix + "ScaleX", 1.0),
			ScaleY = ReadOptional(fixture, prefix + "ScaleY", 1.0)
		};
	}

	private double ReadRequired(SevIO fixture, string group, string leaf)
	{
		object value = fixture.Children[group]?.Children[leaf]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"图像修正缺少位置修正数据（{group}.{leaf}）");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private double ReadOptional(SevIO fixture, string leaf, double missing = 0.0)
	{
		object value = fixture.Children[leaf]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			return missing;
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private int ReadSelectWay()
	{
		if (!TryGetParam("SelectWay", out string text) || string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException("图像修正缺少参数 SelectWay（检查 ImageFixtureAlgorithmTab.xml 声明是否被建出）");
		}
		return int.Parse(text, CultureInfo.InvariantCulture);
	}

	private void PublishImage(ImageData image)
	{
		SevIO port = Outputs["OutputImage"];
		if (port == null)
		{
			throw new InvalidOperationException("图像修正缺少输出端口 OutputImage");
		}
		PublishOutputValue(port.Children["OutImage"], new object[] { image });
		PublishOutputValue(port.Children["OutImageWidth"], new object[] { image.Width });
		PublishOutputValue(port.Children["OutImageHeight"], new object[] { image.Height });
		PublishOutputValue(port.Children["OutImagePixelFormat"], new object[] { Mono8PixelFormat });
	}

	/// <summary>透传位置修正信息（原厂 Output Position Correction Info 各叶子）。</summary>
	private void PublishFixture(SevIO fixture)
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			throw new InvalidOperationException("图像修正缺少输出端口 Output Position Correction Info");
		}
		PublishPassed(port, "Output Fixtured Point", "OutputFixtureInitPointX", fixture, "Fixtured Point", "FixtureInitPointX");
		PublishPassed(port, "Output Fixtured Point", "OutputFixtureInitPointY", fixture, "Fixtured Point", "FixtureInitPointY");
		PublishPassed(port, "OutputFixtureInitAngle", fixture, "FixtureInitAngle");
		PublishPassed(port, "OutputFixtureInitScaleX", fixture, "FixtureInitScaleX");
		PublishPassed(port, "OutputFixtureInitScaleY", fixture, "FixtureInitScaleY");
		PublishPassed(port, "Output Unfixtured Point", "OutputFixtureRunPointX", fixture, "Unfixtured Point", "FixtureRunPointX");
		PublishPassed(port, "Output Unfixtured Point", "OutputFixtureRunPointY", fixture, "Unfixtured Point", "FixtureRunPointY");
		PublishPassed(port, "OutputFixtureRunAngle", fixture, "FixtureRunAngle");
		PublishPassed(port, "OutputFixtureRunScaleX", fixture, "FixtureRunScaleX");
		PublishPassed(port, "OutputFixtureRunScaleY", fixture, "FixtureRunScaleY");
	}

	private void PublishPassed(SevIO port, string outputLeaf, SevIO input, string inputLeaf)
	{
		object value = input.Children[inputLeaf]?.GetValue(ExecuteCount, 0);
		PublishOutputValue(port.Children[outputLeaf], value == null ? Array.Empty<object>() : new object[] { value });
	}

	private void PublishPassed(SevIO port, string group, string outputLeaf, SevIO input, string inputGroup, string inputLeaf)
	{
		object value = input.Children[inputGroup]?.Children[inputLeaf]?.GetValue(ExecuteCount, 0);
		PublishOutputValue(port.Children[group]?.Children[outputLeaf], value == null ? Array.Empty<object>() : new object[] { value });
	}
}
