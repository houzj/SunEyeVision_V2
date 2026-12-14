using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.GluePathConduct;

/// <summary>
/// 路径提取模块（原厂 Location/IMVSGluePathConductModu）。
/// 职责：读输入图像 + 路径模型（ModelTranj）→ 按取点方式提取边点 → 写原厂输出端口
/// （GluePointNum / GluePath1..10 + GluePointStatus1..10 / GluePathAll / GluePointTypes）。
/// 端口声明照搬 IMVSGluePathConductModu.xml；参数照搬 IVmGluePathConduct.h 与 AlgorithmTab.xml。
/// 取图输入走 MVS SDK → HImage（本仓 IndustrialCameraAdapter + Halcon 范例，见 ImageAcquisitionAlgorithm）。
/// </summary>
public class GluePathModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参。
	public GluePathModule(object param)
		: base(param, "IMVSGluePathConductModu")
	{
	}

	public override void ExecuteModule()
	{
		EnsureUnsupportedInputsAbsent();
		ImageData image = ReadInputImage();

		if (!TryGetBinaryParam("ModelTranj", out byte[] modelTranj) || modelTranj == null || modelTranj.Length == 0)
		{
			throw new InvalidOperationException("路径提取缺少路径模型（ModelTranj）：请先在参数页绘制/导入胶路轨迹。");
		}

		int pointMode = ParseInt("ModPointMode");
		int polarity = ParseIntOrDefault("ModEdgePointPolarity", 3); // B2W/W2B/All（AlgorithmTab.xml:244-270）
		int edgeStrength = ParseIntOrDefault("ModEdgeStrength", 25);
		int caliperHeight = ParseIntOrDefault("ModCaliperHeight", 50);
		int caliperWidth = ParseIntOrDefault("ModCaliperWidth", 5);
		int halfKernelSize = ParseIntOrDefault("ModHalfKernelSize", 1);
		int maxPointNum = ParseIntOrDefault("ModMaxPointNum", 25);
		double pointOffset = ParseDoubleOrDefault("ModPointOffsetLen", 0d);

		long started = Stopwatch.GetTimestamp();
		GluePathOutcome outcome = GluePathAlgorithm.Run(image, modelTranj, pointMode, polarity,
			edgeStrength, caliperHeight, caliperWidth, halfKernelSize, maxPointNum, pointOffset);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, runTime);
		PublishFixture();
	}

	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"];
		SevIO leaf = port?.Children["InImage"];
		object raw = leaf?.GetValue(ExecuteCount, 0);
		if (raw is ImageData direct && direct.ImageBuffer != null && direct.Width > 0 && direct.Height > 0)
		{
			return direct;
		}
		if (raw is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk)
		{
			byte[] buffer = chunk.GetData();
			int width = ReadLeafInt("InputImage", "InImageWidth");
			int height = ReadLeafInt("InputImage", "InImageHeight");
			int pixelFormat = ReadLeafInt("InputImage", "InImagePixelFormat");
			if (buffer == null || buffer.Length == 0 || width <= 0 || height <= 0)
			{
				throw new InvalidOperationException("路径提取未取到输入图像（InputImage.InImage）。");
			}
			return new ImageData
			{
				ImageBuffer = buffer,
				Size = buffer.Length,
				Width = width,
				Height = height,
				PixelFormat = ImageData.GetPixelFormatByProtocol((uint)pixelFormat),
				DetailedPixelFormat = (uint)pixelFormat
			};
		}
		throw new InvalidOperationException(
			$"路径提取未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	private void EnsureUnsupportedInputsAbsent()
	{
		// 位置修正输入为辅助端口；本工具不做坐标变换，仅当已连接且提供值时用于结果透传（见 PublishFixture）。
	}

	private void PublishResult(GluePathOutcome outcome, double runTime)
	{
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { runTime });
		PublishOutputValue(Outputs["ModuStatus"], new object[] { outcome.ModuStatus });
		PublishOutputValue(Outputs["GluePointNum"], new object[] { outcome.AllPoints.Count });

		// 10 条路径各自 X/Y 数组 + 状态数组（IMVSGluePathConductModu.xml）。
		for (int i = 0; i < 10; i++)
		{
			int pathNo = i + 1;
			List<GlueEdgePoint> points = outcome.Paths[i];
			SevIO pathPort = Outputs[$"GluePath{pathNo}"];
			PublishFloatArrayValue(pathPort.Children[$"GluePointX{pathNo}"], points.ConvertAll(p => p.X));
			PublishFloatArrayValue(pathPort.Children[$"GluePointY{pathNo}"], points.ConvertAll(p => p.Y));
			PublishIntArrayValue(Outputs[$"GluePointStatus{pathNo}"], points.ConvertAll(p => (int)p.Status));
		}

		// 全部边点（GluePathAll + GluePointStatus + GluePointTypes：IVmGluePathConduct.h:117-129）。
		SevIO allPort = Outputs["GluePathAll"];
		PublishFloatArrayValue(allPort.Children["GluePointX"], outcome.AllPoints.ConvertAll(p => p.X));
		PublishFloatArrayValue(allPort.Children["GluePointY"], outcome.AllPoints.ConvertAll(p => p.Y));
		PublishIntArrayValue(Outputs["GluePointStatus"], outcome.AllPoints.ConvertAll(p => (int)p.Status));
		PublishIntArrayValue(Outputs["GluePointTypes"], outcome.AllPoints.ConvertAll(p => p.Type));
	}

	private void PublishFloatArrayValue(SevIO port, List<double> values)
	{
		if (port == null)
		{
			return;
		}
		var boxed = new object[values.Count];
		for (int i = 0; i < values.Count; i++)
		{
			boxed[i] = (float)values[i];
		}
		PublishOutputValue(port, boxed);
	}

	private void PublishIntArrayValue(SevIO port, List<int> values)
	{
		if (port == null)
		{
			return;
		}
		var boxed = new object[values.Count];
		for (int i = 0; i < values.Count; i++)
		{
			boxed[i] = values[i];
		}
		PublishOutputValue(port, boxed);
	}

	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			return;
		}
		string[] sources =
		{
			"FixtureInitPointX", "FixtureInitPointY", "FixtureInitAngle", "FixtureInitScaleX", "FixtureInitScaleY",
			"FixtureRunPointX", "FixtureRunPointY", "FixtureRunAngle", "FixtureRunScaleX", "FixtureRunScaleY"
		};
		string[] targets =
		{
			"OutputFixtureInitPointX", "OutputFixtureInitPointY", "OutputFixtureInitAngle",
			"OutputFixtureInitScaleX", "OutputFixtureInitScaleY",
			"OutputFixtureRunPointX", "OutputFixtureRunPointY", "OutputFixtureRunAngle",
			"OutputFixtureRunScaleX", "OutputFixtureRunScaleY"
		};
		double[] values = new double[sources.Length];
		for (int i = 0; i < sources.Length; i++)
		{
			if (Inputs[sources[i]]?.RelateIO == null)
			{
				return;
			}
			object raw = Inputs[sources[i]].GetValue(ExecuteCount, 0);
			if (raw == null)
			{
				return;
			}
			values[i] = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
		}
		for (int i = 0; i < targets.Length; i++)
		{
			PublishOutputValue(port.Children[targets[i]], new object[] { (float)values[i] });
		}
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"路径提取缺少参数 {key}（检查 AlgorithmTab/Algorithm.xml 声明）");
		}
		return int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
	}

	private int ParseIntOrDefault(string key, int fallback)
	{
		return TryGetParam(key, out string text) && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
			? value : fallback;
	}

	private double ParseDoubleOrDefault(string key, double fallback)
	{
		return TryGetParam(key, out string text) && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
			? value : fallback;
	}
}
