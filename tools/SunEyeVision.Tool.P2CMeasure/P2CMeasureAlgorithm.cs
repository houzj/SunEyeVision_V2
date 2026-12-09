using System;

namespace SunEyeVision.Tool.P2CMeasure;

/// <summary>点（像素坐标）。</summary>
public struct P2CMeasurePoint
{
	public double X;

	public double Y;
}

/// <summary>测量圆（圆心与半径，对应原厂输入圆环的中心与半径）。</summary>
public struct P2CMeasureCircle
{
	public double CenterX;

	public double CenterY;

	public double Radius;
}

/// <summary>
/// 点圆测量参数。键名与包内 IMVSP2CMeasureModuAlgorithm.xml 一致；
/// 值域取自原厂托管参数类 P2CMeasureParam::.ctor（`IMVSP2CMeasureModuCs.decompiled.cs:320-341`）：
/// 角度 [180,-180]、三类距离 [99999,0]、开关与两个枚举不设值域。
/// </summary>
public sealed class P2CMeasureOptions
{
	/// <summary>坐标系选择：1=ImageCor（图像坐标系），2=SpecCor（物理坐标系）。</summary>
	public int ChooseCoordinate = 1;

	/// <summary>角度输出范围：0=RangeSegment（-90..90），1=RangeLinear（-180..180）。</summary>
	public int OutputAngleRange = 1;

	public bool AngleLimitEnable;

	public float AngleLimitLow = -180f;

	public float AngleLimitHigh = 180f;

	public bool DistCenterLimitEnable;

	public float DistCenterLimitLow;

	public float DistCenterLimitHigh = 99999f;

	public bool DistClosestLimitEnable;

	public float DistClosestLimitLow;

	public float DistClosestLimitHigh = 99999f;

	public bool DistFarthestLimitEnable;

	public float DistFarthestLimitLow;

	public float DistFarthestLimitHigh = 99999f;
}

/// <summary>点圆测量结果（对应原厂 IMVSP2CMeasureModu.xml 的 Output 端口）。</summary>
public sealed class P2CMeasureOutcome
{
	/// <summary>点与圆心连线相对水平线的角度（度）。</summary>
	public float Angle;

	/// <summary>点到圆心的距离。</summary>
	public float DistCenter;

	/// <summary>点到圆周上最近点的距离。</summary>
	public float DistClosest;

	/// <summary>点到圆周上最远点的距离。</summary>
	public float DistFarthest;

	/// <summary>模块状态：4 组使能判据全部在范围内为 1，任一越界为 0。</summary>
	public int Status;

	/// <summary>
	/// 物理模式的 9 个标定矩阵元素（输出端口 <c>MeasureCalibMatrix</c>）；像素模式为 null，端口不写。
	/// 原厂 <c>0x18000b260:64-75</c> 原样透传输入矩阵。
	/// </summary>
	public float[] CalibMatrixValues;
}

/// <summary>
/// 点圆测量算法：中心距离、最近/最远距离、点与圆心连线角度，并按 4 组判据给出模块状态。
///
/// 口径证据：
/// - 角度归一化与结果写入：`MVDP2CMeasureCpp.dll`（SHA256 b71aca26e06d3843…）
///   `FUN_180001c10`（CP2CMeasureToolImpl::Run）。该函数先取点、圆心、半径，
///   调用 `MVD_Algorithm_Process(handle, 0x194, &in, &out)`；输出顺序为
///   `out[0]=angle、out[1]=DistCenter、out[2]=DistClosest、out[3]=DistFarthest`，
///   与 `CP2CMeasureResultImpl` 的 getter +8/+0xc/+0x10/+0x14 一致（`FUN_180001b20/b30/b40/b50`）。
/// - 角度：原生在 OutputAngleRange≠Linear 时执行 `fmod(angle,180)`，
///   `<-90` 加 180、`>=90` 减 180；Linear 直接输出原角（同上 `FUN_180001c10`）。
/// - 输入校验：`IMVSP2CMeasureModu.dll`（SHA256 01c4d51767e3ddf0…）`0x18000a620` GetProcessInput —
///   点与圆（CenterX/CenterY/Radius）任一缺失即报错；内半径与起始角绝对值须 < 0.0001；
///   角度跨度须为 0 或 360，否则返回 `-0x1ffffcf2`。
/// - 判据：`0x18000b100` LimitJudge 顺序 Angle→DistCenter→DistClosest→DistFarthest，
///   每项「使能 && (值 < Low-1.1920929e-07 || High+1.1920929e-07 < 值)」即 NG。
/// - 输出：`0x18000b260` ProcessOutput 写 `ModuStatus` 后依次写
///   `InputPointX/Y`、`InputCircleCenterPointX/Y`、`InputCircleRadius`、
///   `InputCircleAnnulusCenterPointX/Y`、`InputCircleAnnulusRadius`、
///   `InputCircleAnnulusInnerRadius=0`、`InputCircleAnnulusStartAngle=0`、
///   `InputCircleAnnulusAngleExtend=360`、`P2CAngle`、`P2C1DistCenter`、`P2C1Distclosest`、`P2C1Distfarthest`。
/// - 中心/最近/最远定义：帮助页 `Applications/Help/CH/GUID-DDF022A5-05E4-417E-92FB-ED344DEA5779.html`
///   （中心距离=点与圆心连线长度；最近/最远=该连线与圆相交的两点）。
///
/// 未取证项：`MVD_Algorithm.dll` 的算法 0x194 内核未反编译，中心/最近/最远按标准几何
/// `hypot`、`|d-R|`、`d+R` 实现；角度按帮助页示意图取 `atan2(centerY-pointY, centerX-pointX)`，
/// 不声称与原生逐位一致。物理坐标系：原厂只看 CalibMatrix 是否存在（`0x18000a260` 置 this[0xcc]=1），
/// `0x18000b260` 在标志为 1 时原样输出 9 个 float 并只变换输入点与圆心，半径/角度/距离保持像素量；
/// 本实现同口径，矩阵语义见 <see cref="MeasureCalib"/>。
/// </summary>
public static class P2CMeasureAlgorithm
{
	/// <summary>图像坐标系（枚举 ImageCor）。</summary>
	public const int CoordinateImage = 1;

	/// <summary>物理坐标系（枚举 SpecCor）。</summary>
	public const int CoordinateSpec = 2;

	/// <summary>角度分段输出（枚举 RangeSegment）：-90..90。</summary>
	public const int AngleRangeSegment = 0;

	/// <summary>角度线性输出（枚举 RangeLinear）：-180..180。</summary>
	public const int AngleRangeLinear = 1;

	/// <summary>浮点判据容差（原厂 LimitJudge 的 1.1920929e-07）。</summary>
	private const double FloatEpsilon = 1.1920929e-07;

	public static P2CMeasureOutcome Run(P2CMeasurePoint point, P2CMeasureCircle circle, P2CMeasureOptions options, MeasureCalib calib = null)
	{
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}
		if (options.ChooseCoordinate == CoordinateSpec && calib == null)
		{
			throw new NotSupportedException("点圆测量坐标系选择=特定坐标系需要已连接且合法的 CalibMatrix；当前无标定矩阵");
		}
		if (options.ChooseCoordinate != CoordinateImage && options.ChooseCoordinate != CoordinateSpec)
		{
			throw new NotSupportedException($"点圆测量坐标系取值 {options.ChooseCoordinate} 不受支持（1=图像坐标系、2=物理坐标系）");
		}
		if (options.OutputAngleRange != AngleRangeSegment && options.OutputAngleRange != AngleRangeLinear)
		{
			throw new NotSupportedException($"点圆测量角度范围取值 {options.OutputAngleRange} 不受支持（0=分段、1=线性）");
		}

		float rawAngle = (float)(Math.Atan2(circle.CenterY - point.Y, circle.CenterX - point.X) * 180.0 / Math.PI);
		float angle = options.OutputAngleRange == AngleRangeLinear
			? rawAngle
			: (float)NormalizeSegment(rawAngle);

		double dx = point.X - circle.CenterX;
		double dy = point.Y - circle.CenterY;
		double distCenter = Math.Sqrt(dx * dx + dy * dy);

		P2CMeasureOutcome outcome = new P2CMeasureOutcome
		{
			Angle = angle,
			DistCenter = (float)distCenter,
			DistClosest = (float)Math.Abs(distCenter - circle.Radius),
			DistFarthest = (float)(distCenter + circle.Radius)
		};
		outcome.Status = Judge(outcome, options);
		if (calib != null)
		{
			// 原厂 0x18000b260:80-81 只对输入点与圆心做 CalibTrans；半径、角度、三个距离来自算法结果，不参与变换。
			outcome.CalibMatrixValues = calib.ToArray();
		}
		return outcome;
	}

	/// <summary>
	/// 分段角度归一化（原厂 `FUN_180001c10`）：`d=fmod(angle,180)`，
	/// `d&lt;-90` 时加 180、`d&gt;=90` 时减 180，结果落在 [-90,90)。
	/// </summary>
	public static double NormalizeSegment(double angle)
	{
		double result = angle % 180.0;
		if (result < -90.0)
		{
			return result + 180.0;
		}
		if (result >= 90.0)
		{
			return result - 180.0;
		}
		return result;
	}

	/// <summary>
	/// 4 组判据（原厂 0x18000b100 的顺序 Angle→DistCenter→DistClosest→DistFarthest）：
	/// 任一使能项越界返回 0，全部通过返回 1；全部为浮点比较，带 ±1.1920929e-07 容差。
	/// </summary>
	public static int Judge(P2CMeasureOutcome outcome, P2CMeasureOptions options)
	{
		if (options.AngleLimitEnable && OutsideFloat(outcome.Angle, options.AngleLimitLow, options.AngleLimitHigh))
		{
			return 0;
		}
		if (options.DistCenterLimitEnable && OutsideFloat(outcome.DistCenter, options.DistCenterLimitLow, options.DistCenterLimitHigh))
		{
			return 0;
		}
		if (options.DistClosestLimitEnable && OutsideFloat(outcome.DistClosest, options.DistClosestLimitLow, options.DistClosestLimitHigh))
		{
			return 0;
		}
		if (options.DistFarthestLimitEnable && OutsideFloat(outcome.DistFarthest, options.DistFarthestLimitLow, options.DistFarthestLimitHigh))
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
