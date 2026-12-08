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

	/// <summary>
	/// 位置修正（夹具）透传：10 项输入（示教/运行各 5 项）齐全才发布，任一未连接或无值不写任何输出叶子。
	/// 口径与其余工具一致：角度归一到 (-180,180]、缩放为 0 按 1（原厂 IMVSImageFixtureModu.dll FUN_180008100）。
	/// 输入按声明拆在 "Fixtured Point" / "Unfixtured Point" 两个 POINT 子组合下。
	/// </summary>
	private void PublishFixture(SevIO fixture)
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			throw new InvalidOperationException("图像修正缺少输出端口 Output Position Correction Info");
		}
		double[] values = new double[10];
		if (!TryReadFixtureLeaf(fixture, "Fixtured Point", "FixtureInitPointX", out values[0])
			|| !TryReadFixtureLeaf(fixture, "Fixtured Point", "FixtureInitPointY", out values[1])
			|| !TryReadFixtureLeaf(fixture, null, "FixtureInitAngle", out values[2])
			|| !TryReadFixtureLeaf(fixture, null, "FixtureInitScaleX", out values[3])
			|| !TryReadFixtureLeaf(fixture, null, "FixtureInitScaleY", out values[4])
			|| !TryReadFixtureLeaf(fixture, "Unfixtured Point", "FixtureRunPointX", out values[5])
			|| !TryReadFixtureLeaf(fixture, "Unfixtured Point", "FixtureRunPointY", out values[6])
			|| !TryReadFixtureLeaf(fixture, null, "FixtureRunAngle", out values[7])
			|| !TryReadFixtureLeaf(fixture, null, "FixtureRunScaleX", out values[8])
			|| !TryReadFixtureLeaf(fixture, null, "FixtureRunScaleY", out values[9]))
		{
			return;
		}
		values[2] = FixtureNormalizeAngle(values[2]);
		values[7] = FixtureNormalizeAngle(values[7]);
		for (int i = 0; i < values.Length; i++)
		{
			if ((i == 3 || i == 4 || i == 8 || i == 9) && values[i] == 0.0)
			{
				values[i] = 1.0;
			}
		}
		PublishFixtureLeaf(port, "Output Fixtured Point", "OutputFixtureInitPointX", values[0]);
		PublishFixtureLeaf(port, "Output Fixtured Point", "OutputFixtureInitPointY", values[1]);
		PublishFixtureLeaf(port, null, "OutputFixtureInitAngle", values[2]);
		PublishFixtureLeaf(port, null, "OutputFixtureInitScaleX", values[3]);
		PublishFixtureLeaf(port, null, "OutputFixtureInitScaleY", values[4]);
		PublishFixtureLeaf(port, "Output Unfixtured Point", "OutputFixtureRunPointX", values[5]);
		PublishFixtureLeaf(port, "Output Unfixtured Point", "OutputFixtureRunPointY", values[6]);
		PublishFixtureLeaf(port, null, "OutputFixtureRunAngle", values[7]);
		PublishFixtureLeaf(port, null, "OutputFixtureRunScaleX", values[8]);
		PublishFixtureLeaf(port, null, "OutputFixtureRunScaleY", values[9]);
	}

	/// <summary>读一个夹具叶子（group 为 null 表示直接挂在 FIXTURE 组合下）；未连接或无值返回 false。</summary>
	private bool TryReadFixtureLeaf(SevIO fixture, string group, string leaf, out double value)
	{
		SevIO io = group == null ? fixture.Children[leaf] : fixture.Children[group]?.Children[leaf];
		value = 0.0;
		if (io?.RelateIO == null)
		{
			return false;
		}
		object raw = io.GetValue(ExecuteCount, 0);
		if (raw == null)
		{
			return false;
		}
		value = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
		return true;
	}

	/// <summary>写一个夹具输出叶子（group 为 null 表示直接挂在 FIXTURE 组合下）。</summary>
	private void PublishFixtureLeaf(SevIO port, string group, string leaf, double value)
	{
		SevIO io = group == null ? port.Children[leaf] : port.Children[group]?.Children[leaf];
		PublishOutputValue(io, new object[] { (float)value });
	}

	/// <summary>角度归一到 (-180,180]（原厂 IMVSImageFixtureModu.dll FUN_180008100 口径）。</summary>
	private static double FixtureNormalizeAngle(double angle)
	{
		while (angle > 180.0)
		{
			angle -= 360.0;
		}
		while (angle < -180.0)
		{
			angle += 360.0;
		}
		return angle;
	}
}
