using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.P2LMeasure;

/// <summary>
/// 点线测量模块（原厂 Measurement/IMVSP2LMeasureModu）。
///
/// 端口与参数声明沿用原厂包（IMVSP2LMeasureModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：输入点 + 输入直线（起点/终点）→ 垂足、垂线角度、垂直距离、最近/最远距离 → 6 组判据写 ModuStatus。
/// 参数键与原生模块一致（ChooseCoordinate / OutputAngleRange / AngleLimit* / DistPerpendLimit* /
/// ProjXLimit* / ProjYLimit* / DistMinLimit* / DistMaxLimit*）。
/// 物理坐标系：原厂在 CalibMatrix 输入存在时（`0x180009e70` 读 9 个元素后置 this[0xe4]=1，
/// `0x18000ae50` 输出 MeasureCalibMatrix 并对点、线起点/终点与垂足做 CalibTrans）输出物理坐标；
/// 本工具同口径实现，矩阵语义见 <see cref="MeasureCalib"/>。
/// ModuStatus 由本模块按判据写入（原厂 `0x18000ac60`），不交给执行引擎覆盖。
/// </summary>
public class P2LMeasureModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public P2LMeasureModule(object param)
		: base(param, "IMVSP2LMeasureModu")
	{
	}

	public override void ExecuteModule()
	{
		ValidateImageInputIntegrity(); // 原厂 GetProcessInput 的 GetInputImage 校验；图像不参与几何计算
		MeasureCalib calib = MeasureCalib.ReadInputOrNull(Inputs["CalibMatrix"], ExecuteCount);
		int coordinate = ParseEnum("ChooseCoordinate");
		ValidateCoordinate(coordinate, calib);

		P2LMeasurePoint point = new P2LMeasurePoint
		{
			X = ReadRequiredDouble("PointX"),
			Y = ReadRequiredDouble("PointY")
		};
		P2LMeasureLine line = new P2LMeasureLine
		{
			StartX = ReadRequiredDouble("LinePointStartX"),
			StartY = ReadRequiredDouble("LinePointStartY"),
			EndX = ReadRequiredDouble("LinePointEndX"),
			EndY = ReadRequiredDouble("LinePointEndY")
		};
		P2LMeasureOptions options = new P2LMeasureOptions
		{
			ChooseCoordinate = coordinate,
			OutputAngleRange = ParseEnum("OutputAngleRange"),
			AngleLimitEnable = ParseBool("AngleLimitEnable"),
			AngleLimitLow = ParseFloat("AngleLimitLow"),
			AngleLimitHigh = ParseFloat("AngleLimitHigh"),
			DistPerpendLimitEnable = ParseBool("DistPerpendLimitEnable"),
			DistPerpendLimitLow = ParseFloat("DistPerpendLimitLow"),
			DistPerpendLimitHigh = ParseFloat("DistPerpendLimitHigh"),
			ProjXLimitEnable = ParseBool("ProjXLimitEnable"),
			ProjXLimitLow = ParseFloat("ProjXLimitLow"),
			ProjXLimitHigh = ParseFloat("ProjXLimitHigh"),
			ProjYLimitEnable = ParseBool("ProjYLimitEnable"),
			ProjYLimitLow = ParseFloat("ProjYLimitLow"),
			ProjYLimitHigh = ParseFloat("ProjYLimitHigh"),
			DistMinLimitEnable = ParseBool("DistMinLimitEnable"),
			DistMinLimitLow = ParseFloat("DistMinLimitLow"),
			DistMinLimitHigh = ParseFloat("DistMinLimitHigh"),
			DistMaxLimitEnable = ParseBool("DistMaxLimitEnable"),
			DistMaxLimitLow = ParseFloat("DistMaxLimitLow"),
			DistMaxLimitHigh = ParseFloat("DistMaxLimitHigh")
		};

		long started = Stopwatch.GetTimestamp();
		P2LMeasureOutcome outcome = P2LMeasureAlgorithm.Run(point, line, options, calib);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		// 原厂 0x18000ae50:86-88 先在输入结构体上就地 CalibTrans，再从同一份结构体写线端点与输入点端口。
		PublishResult(TransformPoint(point, calib), TransformLine(line, calib), outcome, runTime);
	}

	/// <summary>按标定矩阵变换点。</summary>
	public static P2LMeasurePoint TransformPoint(P2LMeasurePoint point, MeasureCalib calib)
	{
		if (calib == null)
		{
			return point;
		}
		double x = point.X;
		double y = point.Y;
		calib.Apply(ref x, ref y);
		point.X = x;
		point.Y = y;
		return point;
	}

	/// <summary>按标定矩阵变换线段两个端点（线段角度不参与，原厂 CalibTrans 只换点坐标）。</summary>
	public static P2LMeasureLine TransformLine(P2LMeasureLine line, MeasureCalib calib)
	{
		if (calib == null)
		{
			return line;
		}
		double startX = line.StartX;
		double startY = line.StartY;
		double endX = line.EndX;
		double endY = line.EndY;
		calib.Apply(ref startX, ref startY);
		calib.Apply(ref endX, ref endY);
		line.StartX = startX;
		line.StartY = startY;
		line.EndX = endX;
		line.EndY = endY;
		return line;
	}

	/// <summary>
	/// 坐标系取值。原厂只看 CalibMatrix 是否存在（`0x180009e70` 置 this[0xe4]=1、`0x18000ae50` 只判该标志），
	/// ChooseCoordinate 本身不参与分派；选特定坐标系却无合法矩阵时直接报错，不冒充物理坐标。
	/// 矩阵读取、校验与「全零=未标定」口径见 <see cref="MeasureCalib"/>。
	/// </summary>
	private static void ValidateCoordinate(int coordinate, MeasureCalib calib)
	{
		if (coordinate == P2LMeasureAlgorithm.CoordinateImage)
		{
			return;
		}
		if (coordinate == P2LMeasureAlgorithm.CoordinateSpec)
		{
			if (calib == null)
			{
				throw new NotSupportedException(
					"点线测量坐标系选择=特定坐标系需要已连接且合法的 CalibMatrix；当前无标定矩阵");
			}
			return;
		}
		throw new NotSupportedException($"点线测量坐标系取值 {coordinate} 不受支持（1=图像坐标系、2=特定坐标系）");
	}

	/// <summary>
	/// 回填输出（原厂 0x18000ae50 的写入顺序：ModuStatus → 线段起点/终点 → InputLineAngle →
	/// 输入点 → 垂足 → 垂线角度 → 三个距离）。MeasureCalibMatrix 只在物理坐标系下写，本工具该模式未迁移。
	/// </summary>
	private void PublishResult(P2LMeasurePoint point, P2LMeasureLine line, P2LMeasureOutcome outcome, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂状态 1=通过、0=NG；ModuStatus 端口由引擎统一发布，这里只自报结果状态。
		ReportedResultOk = outcome.Status == 1;

		// 原厂 0x18000ae50:69-82 物理模式先写 MeasureCalibMatrix（原样透传 9 个 float）。
		if (outcome.CalibMatrixValues != null)
		{
			PublishOutputValue(RequireOutput("MeasureCalibMatrix"), ToObjects(outcome.CalibMatrixValues));
		}

		SevIO measureLine = RequireOutput("MeasureLine");
		SevIO lineStart = measureLine.Children["MeasureLineStartPoint"];
		PublishOutputValue(lineStart.Children["InputLineStartPointX"], new object[] { (float)line.StartX });
		PublishOutputValue(lineStart.Children["InputLineStartPointY"], new object[] { (float)line.StartY });
		SevIO lineEnd = measureLine.Children["MeasureLineEndPoint"];
		PublishOutputValue(lineEnd.Children["InputLineEndPointX"], new object[] { (float)line.EndX });
		PublishOutputValue(lineEnd.Children["InputLineEndPointY"], new object[] { (float)line.EndY });

		PublishOutputValue(RequireOutput("InputLineAngle"), new object[] { outcome.LineAngle });

		SevIO measurePoint = RequireOutput("MeasurePoint");
		PublishOutputValue(measurePoint.Children["InputPointX"], new object[] { (float)point.X });
		PublishOutputValue(measurePoint.Children["InputPointY"], new object[] { (float)point.Y });

		SevIO footPoint = RequireOutput("Foot Point");
		PublishOutputValue(footPoint.Children["PointProjx"], new object[] { outcome.FootX });
		PublishOutputValue(footPoint.Children["PointProjy"], new object[] { outcome.FootY });

		PublishOutputValue(RequireOutput("P2LAngle"), new object[] { outcome.Angle });
		PublishOutputValue(RequireOutput("P2LDistPerpend"), new object[] { outcome.DistPerpend });
		PublishOutputValue(RequireOutput("P2LDistMin"), new object[] { outcome.DistMin });
		PublishOutputValue(RequireOutput("P2LDistMax"), new object[] { outcome.DistMax });
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"点线测量缺少输出端口 {portName}（检查 IMVSP2LMeasureModu.xml 声明）");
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

	/// <summary>读必填输入：原厂 0x18000a380 对点与线两端四个坐标任一缺失即报错，不做可选回退。</summary>
	private double ReadRequiredDouble(string portName)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"点线测量输入 {portName} 本次执行无值（该坐标必填）");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"点线测量缺少参数 {key}（检查 IMVSP2LMeasureModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text);
	}

	private float ParseFloat(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"点线测量缺少参数 {key}（检查 IMVSP2LMeasureModuAlgorithm.xml 声明）");
		}
		if (!float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
		{
			throw new InvalidOperationException($"点线测量参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	/// <summary>
	/// 读枚举参数：参数页把 ChooseCoordinate/OutputAngleRange 写成 <c>0x1</c> 形态
	/// （AlgorithmTab 的 CurValue/DefaultValue 与 Algorithm.xml 的 DefaultValue 都是 <c>0x1</c>），
	/// 带 <c>0x</c> 前缀按十六进制解析。
	/// </summary>
	private int ParseEnum(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"点线测量缺少参数 {key}（检查 IMVSP2LMeasureModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"点线测量参数 {key} 取值无法解析：{text}");
		}
		return value;
	}
}
