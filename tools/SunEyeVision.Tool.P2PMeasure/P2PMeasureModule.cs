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
/// 物理坐标系：原厂在 CalibMatrix 输入存在时（`0x180009e50` 读 9 个元素后置 this[0xcc]=1，
/// `0x18000aba0` 输出 MeasureCalibMatrix 并对两个输入点与中点做 CalibTrans）输出物理坐标；
/// 本工具同口径实现，矩阵语义见 <see cref="MeasureCalib"/>。本模块没有 Fixture 输入端口。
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
		ValidateImageInputIntegrity(); // 原厂 InputImage 为 IsPrefer，本侧仅对已连图像做完整性校验
		MeasureCalib calib = MeasureCalib.ReadInputOrNull(Inputs["CalibMatrix"], ExecuteCount);
		int coordinate = ParseEnum("ChooseCoordinate");
		ValidateCoordinate(coordinate, calib);

		P2PMeasurePoint point1 = new P2PMeasurePoint { X = ReadInputDouble("Point1X"), Y = ReadInputDouble("Point1Y") };
		P2PMeasurePoint point2 = new P2PMeasurePoint { X = ReadInputDouble("Point2X"), Y = ReadInputDouble("Point2Y") };

		P2PMeasureOptions options = new P2PMeasureOptions
		{
			ChooseCoordinate = coordinate,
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
		P2PMeasureOutcome outcome = P2PMeasureAlgorithm.Run(point1, point2, options, calib);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, runTime);
	}

	/// <summary>
	/// 坐标系取值。原厂只看 CalibMatrix 是否存在（`0x180009e50` 置 this[0xcc]=1、`0x18000aba0` 只判该标志），
	/// ChooseCoordinate 本身不参与分派；选特定坐标系却无合法矩阵时直接报错，不冒充物理坐标。
	/// 矩阵读取、校验与「全零=未标定」口径见 <see cref="MeasureCalib"/>。
	/// </summary>
	private static void ValidateCoordinate(int coordinate, MeasureCalib calib)
	{
		if (coordinate == P2PMeasureAlgorithm.CoordinateImage)
		{
			return;
		}
		if (coordinate == P2PMeasureAlgorithm.CoordinateSpec)
		{
			if (calib == null)
			{
				throw new NotSupportedException(
					"点对点测量坐标系选择=特定坐标系需要已连接且合法的 CalibMatrix；当前无标定矩阵");
			}
			return;
		}
		throw new NotSupportedException($"点对点测量坐标系取值 {coordinate} 不受支持（1=图像坐标系、2=特定坐标系）");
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

		// 原厂 0x18000aba0:63-68 物理模式先写 MeasureCalibMatrix（原样透传 9 个 float）。
		if (outcome.CalibMatrixValues != null)
		{
			PublishOutputValue(RequireOutput("MeasureCalibMatrix"), ToObjects(outcome.CalibMatrixValues));
		}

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

	private static object[] ToObjects(float[] values)
	{
		object[] result = new object[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			result[i] = values[i];
		}
		return result;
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
