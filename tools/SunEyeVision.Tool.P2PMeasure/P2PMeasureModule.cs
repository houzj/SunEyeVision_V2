using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.P2PMeasure;

/// <summary>
/// 点对点测量模块（原厂 Measurement/IMVSP2PMeasureModu）。
///
/// 端口与参数声明沿用原厂包（IMVSP2PMeasureModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：两个点（`Point1X/Y`、`Point2X/Y`）→ 距离、P2→P1 角度、中点 → 4 组判据 ModuStatus。
/// 输入图像（`InputImage`）在本模块只用于显示，执行侧不读；`CalibMatrix` 只在物理坐标系下参与。
/// 参数键与原生模块一致（ChooseCoordinate / OutputAngleRange / MidXLimit* / MidYLimit* /
/// AngleLimit* / DistLimit*）。
/// 物理坐标系（ChooseCoordinate=SpecCor 2）与位置修正未迁移：前者抛 NotSupportedException，
/// 本模块没有 Fixture 输入端口。
/// ModuStatus 由本模块按判据写入（原厂 CIMVSP2PMeasureModu::LimitJudge），不交给执行引擎覆盖。
/// </summary>
public class P2PMeasureModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public P2PMeasureModule(object param)
		: base(param, "IMVSP2PMeasureModu")
	{
	}

	public override void ExecuteModule()
	{
		P2PMeasurePoint point1 = new P2PMeasurePoint { X = ReadInputDouble("Point1X"), Y = ReadInputDouble("Point1Y") };
		P2PMeasurePoint point2 = new P2PMeasurePoint { X = ReadInputDouble("Point2X"), Y = ReadInputDouble("Point2Y") };

		P2PMeasureOptions options = new P2PMeasureOptions
		{
			ChooseCoordinate = ParseEnum("ChooseCoordinate"),
			OutputAngleRange = ParseEnum("OutputAngleRange"),
			MidXLimitEnable = ParseBool("MidXLimitEnable"),
			MidXLimitLow = ParseFloat("MidXLimitLow"),
			MidXLimitHigh = ParseFloat("MidXLimitHigh"),
			MidYLimitEnable = ParseBool("MidYLimitEnable"),
			MidYLimitLow = ParseFloat("MidYLimitLow"),
			MidYLimitHigh = ParseFloat("MidYLimitHigh"),
			AngleLimitEnable = ParseBool("AngleLimitEnable"),
			AngleLimitLow = ParseFloat("AngleLimitLow"),
			AngleLimitHigh = ParseFloat("AngleLimitHigh"),
			DistLimitEnable = ParseBool("DistLimitEnable"),
			DistLimitLow = ParseFloat("DistLimitLow"),
			DistLimitHigh = ParseFloat("DistLimitHigh")
		};

		long started = Stopwatch.GetTimestamp();
		P2PMeasureOutcome outcome = P2PMeasureAlgorithm.Run(point1, point2, options);
		double runTime = Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, runTime);
	}

	/// <summary>
	/// 回填输出（原厂 0x18000aba0 的写入顺序：ModuStatus → InputPoint1X/Y → InputPoint2X/Y →
	/// PointMidX/Y → P2P1Angle → P2P1Dist；MeasureCalibMatrix 只在物理坐标系下写，本工具该模式未迁移）。
	/// </summary>
	private void PublishResult(P2PMeasureOutcome outcome, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂状态 1=通过、0=NG；ModuStatus 端口由引擎统一发布，这里只自报结果状态。
		ReportedResultOk = outcome.Status == 1;

		SevIO point1Port = RequireOutput("MeasurePoint1");
		PublishOutputValue(point1Port.Children["InputPoint1X"], new object[] { (float)outcome.Point1X });
		PublishOutputValue(point1Port.Children["InputPoint1Y"], new object[] { (float)outcome.Point1Y });

		SevIO point2Port = RequireOutput("MeasurePoint2");
		PublishOutputValue(point2Port.Children["InputPoint2X"], new object[] { (float)outcome.Point2X });
		PublishOutputValue(point2Port.Children["InputPoint2Y"], new object[] { (float)outcome.Point2Y });

		SevIO midPort = RequireOutput("Midpoint");
		PublishOutputValue(midPort.Children["PointMidX"], new object[] { (float)outcome.MidX });
		PublishOutputValue(midPort.Children["PointMidY"], new object[] { (float)outcome.MidY });

		PublishOutputValue(RequireOutput("P2P1Angle"), new object[] { outcome.Angle });
		PublishOutputValue(RequireOutput("P2P1Dist"), new object[] { outcome.Dist });
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"点对点测量缺少输出端口 {portName}（检查 IMVSP2PMeasureModu.xml 声明）");
	}

	/// <summary>读必填点坐标：原厂 0x18000a360 四个坐标任一缺失即报错，不做可选回退。</summary>
	private double ReadInputDouble(string portName)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"点对点测量输入 {portName} 本次执行无值（该坐标必填）");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"点对点测量缺少参数 {key}（检查 IMVSP2PMeasureModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text);
	}

	private float ParseFloat(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"点对点测量缺少参数 {key}（检查 IMVSP2PMeasureModuAlgorithm.xml 声明）");
		}
		if (!float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
		{
			throw new InvalidOperationException($"点对点测量参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	/// <summary>
	/// 读枚举参数：参数页把 ChooseCoordinate/OutputAngleRange 写成 <c>0x1</c> 形态（Algorithm.xml 的
	/// DefaultValue 与 AlgorithmTab 的 CurValue 都是 <c>0x1</c>），带 <c>0x</c> 前缀按十六进制解析。
	/// </summary>
	private int ParseEnum(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"点对点测量缺少参数 {key}（检查 IMVSP2PMeasureModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"点对点测量参数 {key} 取值无法解析：{text}");
		}
		return value;
	}
}
