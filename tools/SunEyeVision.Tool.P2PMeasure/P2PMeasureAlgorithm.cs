using System;

namespace SunEyeVision.Tool.P2PMeasure;

/// <summary>点（像素坐标）。</summary>
public struct P2PMeasurePoint
{
	public double X;

	public double Y;
}

/// <summary>
/// 点对点测量参数。键名与包内 IMVSP2PMeasureModuAlgorithm.xml 一致；
/// 取值范围取自原厂托管参数类 P2PMeasureParam::.ctor（`AngleLimitLow/High` 180/-180、
/// `DistLimitLow/High` 99999/0、`MidX/MidYLimitLow/High` 99999/-99999）。
/// </summary>
public sealed class P2PMeasureOptions
{
	/// <summary>坐标系选择：1=ImageCor（图像坐标系），2=SpecCor（物理坐标系）。</summary>
	public int ChooseCoordinate = 1;

	/// <summary>角度输出范围：0=RangeSegment（0..360），1=RangeLinear（-180..180）。</summary>
	public int OutputAngleRange = 1;

	public bool MidXLimitEnable;

	public float MidXLimitLow;

	public float MidXLimitHigh;

	public bool MidYLimitEnable;

	public float MidYLimitLow;

	public float MidYLimitHigh;

	public bool AngleLimitEnable;

	public float AngleLimitLow;

	public float AngleLimitHigh;

	public bool DistLimitEnable;

	public float DistLimitLow;

	public float DistLimitHigh;
}

/// <summary>点对点测量结果（对应原厂 IMVSP2PMeasureModu.xml 的 Output 端口）。</summary>
public sealed class P2PMeasureOutcome
{
	public double Point1X;

	public double Point1Y;

	public double Point2X;

	public double Point2Y;

	public double MidX;

	public double MidY;

	public float Angle;

	public float Dist;

	/// <summary>模块状态：4 组使能判据全部在范围内为 1，任一越界为 0。</summary>
	public int Status;

	/// <summary>
	/// 物理模式的 9 个标定矩阵元素（输出端口 <c>MeasureCalibMatrix</c>）；像素模式为 null，端口不写。
	/// 原厂 <c>0x18000aba0:63-68</c> 原样透传输入矩阵。
	/// </summary>
	public float[] CalibMatrixValues;
}

/// <summary>
/// 点对点测量算法：两点距离、P2→P1 连线方向的角度、两点中点，并按 4 组判据给出模块状态。
///
/// 口径证据（IMVSP2PMeasureModu.dll，SHA256 155297B50A50E8D7…）：
/// - 输入：`0x18000a360` GetProcessInput 依次读 `Point1X/Point1Y/Point2X/Point2Y`，
///   任一缺失即返回错误（不是可选项）。
/// - 判据：`0x18000aa30` LimitJudge 顺序 MidX→MidY→Angle→Dist，
///   每项「使能 && (值 &lt; Low - 1.1920929e-07 || High + 1.1920929e-07 &lt; 值)」即 NG，结果并入状态位。
/// - 输出：`0x18000aba0` ProcessOutput 先写 `ModuStatus`，再写 `InputPoint1X/Y`、`InputPoint2X/Y`、
///   `PointMidX/Y`、`P2P1Angle`、`P2P1Dist`；`MeasureCalibMatrix` 仅在物理坐标系下回填。
/// - 角度范围：`0x18000bb40` SetParam 把 `OutputAngleRange` 解析为整数后交给算法实例
///   （枚举 0=RangeSegment、1=RangeLinear），`ChooseCoordinate` 解析为 1/2。
///
/// 未取证项：距离/角度的具体算式在 52MB 的 `MVD_Algorithm.dll`（handle 类型由 MVDP2PMeasureCpp.dll 传递），
/// 未取得逐行证据；本实现按标准定义取欧氏距离与 `atan2(P2Y-P1Y, P2X-P1X)`。
/// 物理坐标系：原厂只看 CalibMatrix 是否存在（`0x180009e50` 置 this[0xcc]=1），
/// `0x18000aba0` 在标志为 1 时原样输出 9 个 float 并变换两个输入点与中点，角度/距离保持像素量。
/// 本实现同口径，矩阵语义见 <see cref="MeasureCalib"/>。
/// </summary>
public static class P2PMeasureAlgorithm
{
	/// <summary>图像坐标系（枚举 ImageCor）。</summary>
	public const int CoordinateImage = 1;

	/// <summary>物理坐标系（枚举 SpecCor）。</summary>
	public const int CoordinateSpec = 2;

	/// <summary>角度分段输出（枚举 RangeSegment）：0..360。</summary>
	public const int AngleRangeSegment = 0;

	/// <summary>角度线性输出（枚举 RangeLinear）：-180..180。</summary>
	public const int AngleRangeLinear = 1;

	/// <summary>浮点判据容差（原厂 LimitJudge 的 1.1920929e-07）。</summary>
	private const double FloatEpsilon = 1.1920929e-07;

	public static P2PMeasureOutcome Run(P2PMeasurePoint point1, P2PMeasurePoint point2, P2PMeasureOptions options, MeasureCalib calib = null)
	{
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}
		if (options.ChooseCoordinate == CoordinateSpec && calib == null)
		{
			throw new NotSupportedException("点对点测量坐标系选择=特定坐标系需要已连接且合法的 CalibMatrix；当前无标定矩阵");
		}
		if (options.ChooseCoordinate != CoordinateImage && options.ChooseCoordinate != CoordinateSpec)
		{
			throw new NotSupportedException($"点对点测量坐标系取值 {options.ChooseCoordinate} 不受支持（1=图像坐标系、2=物理坐标系）");
		}
		if (options.OutputAngleRange != AngleRangeSegment && options.OutputAngleRange != AngleRangeLinear)
		{
			throw new NotSupportedException($"点对点测量角度范围取值 {options.OutputAngleRange} 不受支持（0=分段、1=线性）");
		}

		double dx = point2.X - point1.X;
		double dy = point2.Y - point1.Y;
		double angle = Math.Atan2(dy, dx) * 180.0 / Math.PI;
		angle = options.OutputAngleRange == AngleRangeLinear
			? NormalizeLinear(angle)
			: NormalizeSegment(angle);

		P2PMeasureOutcome outcome = new P2PMeasureOutcome
		{
			Point1X = point1.X,
			Point1Y = point1.Y,
			Point2X = point2.X,
			Point2Y = point2.Y,
			MidX = (point1.X + point2.X) / 2.0,
			MidY = (point1.Y + point2.Y) / 2.0,
			Angle = (float)angle,
			Dist = (float)Math.Sqrt(dx * dx + dy * dy)
		};
		// 原厂 LimitJudge（0x18000aa30）在 ProcessOutput 变换之前执行，判据吃像素量。
		outcome.Status = Judge(outcome, options);
		if (calib != null)
		{
			// 原厂 0x18000aba0:82-83 变换两个输入点，:122-127 变换中点；角度与距离来自算法结果，不参与变换。
			TransformPoint(calib, ref outcome.Point1X, ref outcome.Point1Y);
			TransformPoint(calib, ref outcome.Point2X, ref outcome.Point2Y);
			TransformPoint(calib, ref outcome.MidX, ref outcome.MidY);
			outcome.CalibMatrixValues = calib.ToArray();
		}
		return outcome;
	}

	private static void TransformPoint(MeasureCalib calib, ref double x, ref double y)
	{
		double valueX = x;
		double valueY = y;
		calib.Apply(ref valueX, ref valueY);
		x = valueX;
		y = valueY;
	}

	/// <summary>归一化到 (-180, 180]（线性输出：180 保持 180，-180 变 180）。</summary>
	public static double NormalizeLinear(double angle)
	{
		double result = angle % 360.0;
		if (result <= -180.0)
		{
			result += 360.0;
		}
		if (result > 180.0)
		{
			result -= 360.0;
		}
		return result;
	}

	/// <summary>归一化到 [0, 360)（分段输出）。</summary>
	public static double NormalizeSegment(double angle)
	{
		double result = angle % 360.0;
		if (result < 0)
		{
			result += 360.0;
		}
		return result;
	}

	/// <summary>
	/// 4 组判据（原厂 0x18000aa30 的顺序 MidX→MidY→Angle→Dist）：任一使能项越界返回 0，全部通过返回 1。
	/// 全部为浮点比较，带 ±1.1920929e-07 容差。
	/// </summary>
	public static int Judge(P2PMeasureOutcome outcome, P2PMeasureOptions options)
	{
		if (options.MidXLimitEnable && OutsideFloat(outcome.MidX, options.MidXLimitLow, options.MidXLimitHigh))
		{
			return 0;
		}
		if (options.MidYLimitEnable && OutsideFloat(outcome.MidY, options.MidYLimitLow, options.MidYLimitHigh))
		{
			return 0;
		}
		if (options.AngleLimitEnable && OutsideFloat(outcome.Angle, options.AngleLimitLow, options.AngleLimitHigh))
		{
			return 0;
		}
		if (options.DistLimitEnable && OutsideFloat(outcome.Dist, options.DistLimitLow, options.DistLimitHigh))
		{
			return 0;
		}
		return 1;
	}

	private static bool OutsideFloat(double value, double low, double high)
	{
		return value < low - FloatEpsilon || value > high + FloatEpsilon;
	}
}
