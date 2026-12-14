using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.P2CMeasure;

/// <summary>
/// 点圆测量模块（原厂 Measurement/IMVSP2CMeasureModu）。
///
/// 端口与参数声明沿用原厂包（IMVSP2CMeasureModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：输入点 + 输入圆环（圆心/半径）→ 中心距离、最近/最远距离、点与圆心连线角度 → 4 组判据写 ModuStatus。
/// 输入圆环的内半径必须为 0、起始角必须为 0、角度跨度必须为 0 或 360（原厂 0x18000a620 的显式校验）。
/// 参数键与原生模块一致（ChooseCoordinate / OutputAngleRange / AngleLimit* / DistCenterLimit* /
/// DistClosestLimit* / DistFarthestLimit*）。
/// 物理坐标系：原厂在 CalibMatrix 输入存在时（`0x18000a260` 读 9 个元素后置 this[0xcc]=1，
/// `0x18000b260` 输出 MeasureCalibMatrix 并对输入点与圆心做 CalibTrans）输出物理坐标；
/// 本工具同口径实现，矩阵语义见 <see cref="MeasureCalib"/>。
/// ModuStatus 由本模块按判据写入（原厂 0x18000b100），不交给执行引擎覆盖。
/// </summary>
public class P2CMeasureModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public P2CMeasureModule(object param)
		: base(param, "IMVSP2CMeasureModu")
	{
	}

	public override void ExecuteModule()
	{
		ValidateImageInputIntegrity(); // 原厂 GetProcessInput 的 GetInputImage 校验；图像不参与几何计算
		MeasureCalib calib = MeasureCalib.ReadInputOrNull(Inputs["CalibMatrix"], ExecuteCount);
		int coordinate = ParseEnum("ChooseCoordinate");
		ValidateCoordinate(coordinate, calib);

		P2CMeasurePoint point = new P2CMeasurePoint
		{
			X = ReadRequiredDouble("PointX"),
			Y = ReadRequiredDouble("PointY")
		};
		double centerX = ReadRequiredDouble("CircleCenterX");
		double centerY = ReadRequiredDouble("CircleCenterY");
		double radius = ReadRequiredDouble("CircleRadius");
		ValidateCircleAnnulus();

		P2CMeasureCircle circle = new P2CMeasureCircle { CenterX = centerX, CenterY = centerY, Radius = radius };
		P2CMeasureOptions options = new P2CMeasureOptions
		{
			ChooseCoordinate = coordinate,
			OutputAngleRange = ParseEnum("OutputAngleRange"),
			AngleLimitEnable = ParseBool("AngleLimitEnable"),
			AngleLimitLow = ParseFloat("AngleLimitLow"),
			AngleLimitHigh = ParseFloat("AngleLimitHigh"),
			DistCenterLimitEnable = ParseBool("DistCenterLimitEnable"),
			DistCenterLimitLow = ParseFloat("DistCenterLimitLow"),
			DistCenterLimitHigh = ParseFloat("DistCenterLimitHigh"),
			DistClosestLimitEnable = ParseBool("DistClosestLimitEnable"),
			DistClosestLimitLow = ParseFloat("DistClosestLimitLow"),
			DistClosestLimitHigh = ParseFloat("DistClosestLimitHigh"),
			DistFarthestLimitEnable = ParseBool("DistFarthestLimitEnable"),
			DistFarthestLimitLow = ParseFloat("DistFarthestLimitLow"),
			DistFarthestLimitHigh = ParseFloat("DistFarthestLimitHigh")
		};

		long started = Stopwatch.GetTimestamp();
		P2CMeasureOutcome outcome = P2CMeasureAlgorithm.Run(point, circle, options, calib);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		// 原厂 0x18000b260:80-81 先在输入结构体上就地 CalibTrans，再从同一份结构体写点/圆端口（半径保持像素量）。
		PublishResult(TransformPoint(point, calib), TransformCircle(circle, calib), outcome, runTime);
	}

	/// <summary>按标定矩阵变换点。</summary>
	public static P2CMeasurePoint TransformPoint(P2CMeasurePoint point, MeasureCalib calib)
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

	/// <summary>按标定矩阵变换圆心（半径不参与，原厂 CalibTrans 只换点坐标）。</summary>
	public static P2CMeasureCircle TransformCircle(P2CMeasureCircle circle, MeasureCalib calib)
	{
		if (calib == null)
		{
			return circle;
		}
		double x = circle.CenterX;
		double y = circle.CenterY;
		calib.Apply(ref x, ref y);
		circle.CenterX = x;
		circle.CenterY = y;
		return circle;
	}

	/// <summary>
	/// 坐标系取值。原厂只看 CalibMatrix 是否存在（`0x18000a260` 置 this[0xcc]=1、`0x18000b260` 只判该标志），
	/// ChooseCoordinate 本身不参与分派；选特定坐标系却无合法矩阵时直接报错，不冒充物理坐标。
	/// 矩阵读取、校验与「全零=未标定」口径见 <see cref="MeasureCalib"/>。
	/// </summary>
	private static void ValidateCoordinate(int coordinate, MeasureCalib calib)
	{
		if (coordinate == P2CMeasureAlgorithm.CoordinateImage)
		{
			return;
		}
		if (coordinate == P2CMeasureAlgorithm.CoordinateSpec)
		{
			if (calib == null)
			{
				throw new NotSupportedException(
					"点圆测量坐标系选择=特定坐标系需要已连接且合法的 CalibMatrix；当前无标定矩阵");
			}
			return;
		}
		throw new NotSupportedException($"点圆测量坐标系取值 {coordinate} 不受支持（1=图像坐标系、2=特定坐标系）");
	}

	/// <summary>
	/// 输入圆环校验（原厂 0x18000a620）：内半径与起始角绝对值须 &lt; 0.0001，
	/// 角度跨度须为 0 或 360，否则返回 -0x1ffffcf2。
	/// </summary>
	private void ValidateCircleAnnulus()
	{
		double innerRadius = ReadOptionalDouble("CircleInnerRadius");
		if (Math.Abs(innerRadius) > 0.0001)
		{
			throw new InvalidOperationException("点圆测量输入 CircleInnerRadius 必须为 0（原厂 GetProcessInput：fInnerRadius != 0 报错）");
		}
		double startAngle = ReadOptionalDouble("CircleStartAngle");
		if (Math.Abs(startAngle) > 0.0001)
		{
			throw new InvalidOperationException("点圆测量输入 CircleStartAngle 必须为 0（原厂 GetProcessInput：fStartAngle != 0 报错）");
		}
		double angleExtend = ReadOptionalDouble("CircleAngleExtend");
		if (Math.Abs(angleExtend) > 0.0001 && Math.Abs(angleExtend - 360.0) > 0.0001)
		{
			throw new InvalidOperationException("点圆测量输入 CircleAngleExtend 必须为 0 或 360（原厂 GetProcessInput：fAngleExtend != 0 报错）");
		}
	}

	/// <summary>
	/// 回填输出（原厂 0x18000b260 的写入顺序：ModuStatus → 输入点 → 输入圆 → 圆环 → 三个距离与角度）。
	/// 圆环内半径/起始角固定写 0、角度跨度固定写 360；MeasureCalibMatrix 只在物理坐标系下写，本工具该模式未迁移。
	/// </summary>
	private void PublishResult(P2CMeasurePoint point, P2CMeasureCircle circle, P2CMeasureOutcome outcome, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂状态 1=通过、0=NG；ModuStatus 端口由引擎统一发布，这里只自报结果状态。
		ReportedResultOk = outcome.Status == 1;

		// 原厂 0x18000b260:64-75 物理模式先写 MeasureCalibMatrix（原样透传 9 个 float）。
		if (outcome.CalibMatrixValues != null)
		{
			PublishOutputValue(RequireOutput("MeasureCalibMatrix"), ToObjects(outcome.CalibMatrixValues));
		}

		SevIO measurePoint = RequireOutput("MeasurePoint");
		PublishOutputValue(measurePoint.Children["InputPointX"], new object[] { (float)point.X });
		PublishOutputValue(measurePoint.Children["InputPointY"], new object[] { (float)point.Y });

		SevIO measureCircle = RequireOutput("MeasureCircle");
		PublishOutputValue(measureCircle.Children["InputCircleRadius"], new object[] { (float)circle.Radius });
		SevIO circleCenter = measureCircle.Children["MeasureCircleCenterPoint"];
		PublishOutputValue(circleCenter.Children["InputCircleCenterPointX"], new object[] { (float)circle.CenterX });
		PublishOutputValue(circleCenter.Children["InputCircleCenterPointY"], new object[] { (float)circle.CenterY });

		SevIO measureAnnulus = RequireOutput("MeasureCircleAnnulus");
		SevIO annulusCenter = measureAnnulus.Children["InputCircleAnnulusCenterPoint"];
		PublishOutputValue(annulusCenter.Children["InputCircleAnnulusCenterPointX"], new object[] { (float)circle.CenterX });
		PublishOutputValue(annulusCenter.Children["InputCircleAnnulusCenterPointY"], new object[] { (float)circle.CenterY });
		PublishOutputValue(measureAnnulus.Children["InputCircleAnnulusInnerRadius"], new object[] { 0f });
		PublishOutputValue(measureAnnulus.Children["InputCircleAnnulusRadius"], new object[] { (float)circle.Radius });
		PublishOutputValue(measureAnnulus.Children["InputCircleAnnulusStartAngle"], new object[] { 0f });
		PublishOutputValue(measureAnnulus.Children["InputCircleAnnulusAngleExtend"], new object[] { 360f });

		PublishOutputValue(RequireOutput("P2CAngle"), new object[] { outcome.Angle });
		PublishOutputValue(RequireOutput("P2C1DistCenter"), new object[] { outcome.DistCenter });
		PublishOutputValue(RequireOutput("P2C1Distclosest"), new object[] { outcome.DistClosest });
		PublishOutputValue(RequireOutput("P2C1Distfarthest"), new object[] { outcome.DistFarthest });
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"点圆测量缺少输出端口 {portName}（检查 IMVSP2CMeasureModu.xml 声明）");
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

	/// <summary>读必填输入：原厂 0x18000a620 对点与圆的五个坐标任一缺失即报错，不做可选回退。</summary>
	private double ReadRequiredDouble(string portName)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"点圆测量输入 {portName} 本次执行无值（该坐标必填）");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	/// <summary>读可选输入：原厂对内半径/起始角/角度跨度只在读到非 0 时校验，缺失按 0 处理。</summary>
	private double ReadOptionalDouble(string portName)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0.0 : Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"点圆测量缺少参数 {key}（检查 IMVSP2CMeasureModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text);
	}

	private float ParseFloat(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"点圆测量缺少参数 {key}（检查 IMVSP2CMeasureModuAlgorithm.xml 声明）");
		}
		if (!float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
		{
			throw new InvalidOperationException($"点圆测量参数 {key} 取值无法解析：{text}");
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
			throw new InvalidOperationException($"点圆测量缺少参数 {key}（检查 IMVSP2CMeasureModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"点圆测量参数 {key} 取值无法解析：{text}");
		}
		return value;
	}
}
