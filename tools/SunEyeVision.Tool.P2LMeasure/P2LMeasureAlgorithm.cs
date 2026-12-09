using System;

namespace SunEyeVision.Tool.P2LMeasure;

/// <summary>测量点（像素坐标）。</summary>
public struct P2LMeasurePoint
{
	public double X;

	public double Y;
}

/// <summary>测量直线（起点与终点，对应原厂 LINE 输入的 4 个坐标）。</summary>
public struct P2LMeasureLine
{
	public double StartX;

	public double StartY;

	public double EndX;

	public double EndY;
}

/// <summary>
/// 点线测量参数。键名与包内 IMVSP2LMeasureModuAlgorithm.xml 一致；
/// 值域取自原厂托管参数类 P2LMeasureParam::.ctor
/// （`artifacts/decomp/p2l/cs/IMVSP2LMeasureModuCs.decompiled.cs:507-531`）：
/// 角度 [180,-180]、垂足 X/Y [-99999,99999]、三类距离 [0,99999]，开关与两个枚举不设值域。
/// </summary>
public sealed class P2LMeasureOptions
{
	/// <summary>坐标系选择：1=ImageCor（图像坐标系），2=SpecCor（物理坐标系）。</summary>
	public int ChooseCoordinate = 1;

	/// <summary>角度输出范围：0=RangeSegment（-90..90），1=RangeLinear（-180..180）。</summary>
	public int OutputAngleRange = 1;

	public bool AngleLimitEnable;

	public float AngleLimitLow = -180f;

	public float AngleLimitHigh = 180f;

	public bool DistPerpendLimitEnable;

	public float DistPerpendLimitLow;

	public float DistPerpendLimitHigh = 99999f;

	public bool ProjXLimitEnable;

	public float ProjXLimitLow = -99999f;

	public float ProjXLimitHigh = 99999f;

	public bool ProjYLimitEnable;

	public float ProjYLimitLow = -99999f;

	public float ProjYLimitHigh = 99999f;

	public bool DistMinLimitEnable;

	public float DistMinLimitLow;

	public float DistMinLimitHigh = 99999f;

	public bool DistMaxLimitEnable;

	public float DistMaxLimitLow;

	public float DistMaxLimitHigh = 99999f;
}

/// <summary>点线测量结果（对应原厂 IMVSP2LMeasureModu.xml 的 Output 端口）。</summary>
public sealed class P2LMeasureOutcome
{
	/// <summary>垂足点 X（点到直线的垂线与直线的交点）。</summary>
	public float FootX;

	/// <summary>垂足点 Y。</summary>
	public float FootY;

	/// <summary>输入直线相对水平线的角度（度，顺时针为正）。</summary>
	public float LineAngle;

	/// <summary>点与垂足连线相对水平线的角度（度）。</summary>
	public float Angle;

	/// <summary>点到垂足的垂直距离。</summary>
	public float DistPerpend;

	/// <summary>点到输入线段上最近点的距离。</summary>
	public float DistMin;

	/// <summary>点到输入线段上最远点的距离。</summary>
	public float DistMax;

	/// <summary>模块状态：6 组使能判据全部在范围内为 1，任一越界为 0。</summary>
	public int Status;

	/// <summary>
	/// 物理模式的 9 个标定矩阵元素（输出端口 <c>MeasureCalibMatrix</c>）；像素模式为 null，端口不写。
	/// 原厂 <c>0x18000ae50:69-82</c> 原样透传输入矩阵。
	/// </summary>
	public float[] CalibMatrixValues;
}

/// <summary>
/// 点线测量算法：垂足、垂线角度、垂直距离与最近/最远距离，并按 6 组判据给出模块状态。
///
/// 口径证据：
/// - 输入读取：`IMVSP2LMeasureModu.dll`（SHA256 5a956d5105b4d9cc…）`0x18000a380` GetProcessInput —
///   依次读 `PointX`、`PointY`、`LinePointStartX`、`LinePointStartY`、`LinePointEndX`、`LinePointEndY`，
///   任一取值失败（含 -0x1ffffce5 未连接 / -0x1ffffce4）直接返回错误码；成功时把点、线起点、线终点
///   与点/线在位标志写入 `_P2LMEASURE_MODU_INPUT`（+0x3c 点、+0x40 线）。
/// - 执行链：`0x18000a9c0` ProcessAlg 先用起点/终点建线段实例，再设点，调用算法实例的 Run，
///   把 `_P2LMEASURE_MODU_OUTPUT` 的 +4 写返回码、+8 写耗时(ms)、+0 写成功标志。
/// - 结果取值：`MVDP2LMeasureCpp.dll`（SHA256 94797f06457a551c…）`FUN_180001c30`
///   （CP2LMeasureToolImpl::Run）读点、线起点、线终点与线角度，调用
///   `MVD_Algorithm_Process(handle, 0x195, &in, &out)`；out 依次为垂足(x,y)、垂线角度、
///   垂直距离、最近距离、最远距离；结果对象字段 +8/+0x10/+0x14/+0x18/+0x1c 由
///   `FUN_180001b40/b50/b60/b70` 原样返回（`P2LMeasureCpp.h` 的 GetProjectPoint / GetAngle /
///   GetVerticalDist / GetCloestDist / GetFarthestDist 顺序一致）。
/// - 角度范围：同上 `FUN_180001c30` 在 `GetNormalizeAngleType()==0` 时对角度做
///   `fmod(angle,180)`（&lt;-90 加 180、≥90 减 180）；`MVD_AlgoParamDefine.h:245-249` 定义
///   0=`MVD_NORMALIZE_ANGLE_TYPE_90`（-90..90）、1=`MVD_NORMALIZE_ANGLE_TYPE_180`（-180..180），
///   而 `0x18000c1f0` SetParam 把 OutputAngleRange==1 映射为该参数 1，否则 0。
/// - 判据：`0x18000ac60` LimitJudge 顺序 ProjX→ProjY→Angle→DistPerpend→DistMin→DistMax，
///   每项「使能 && (值 < Low-1.1920929e-07 || High+1.1920929e-07 < 值)」即 NG，全部与运算。
/// - 输出：`0x18000ae50` ProcessOutput 先写 `ModuStatus`，再写线段起点/终点、`InputLineAngle`
///   （取自线段基本参数的角度）、点、垂足、`P2LAngle`、`P2LDistPerpend`、`P2LDistMin`、`P2LDistMax`；
///   `MeasureCalibMatrix` 只在 `0x180009e70` GetProcessCalibMatrixInput 置物理标志后写。
/// - 角度符号与量的定义：帮助页 `Applications/Help/CH/GUID-B45E20E4-EB8B-4040-93B4-43F83E12A386.html`
///   （垂线角度为点与垂足连线相对水平线的夹角，连线在水平线上方为正、下方为负；垂直距离为点到垂足的距离）。
///
/// 未取证项：`MVD_Algorithm.dll` 的算法 0x195 内核未反编译（52MB 镜像导入两次超时），
/// 最近/最远距离按「点到线段上最近点 / 到较远端点的距离」实现，垂足按「点到无限长直线投影」实现，
/// 不声称与原生逐位一致。物理坐标系：原厂只看 CalibMatrix 是否存在（`0x180009e70` 置 this[0xe4]=1），
/// `0x18000ae50` 在标志为 1 时原样输出 9 个 float 并变换线端点、输入点与垂足，角度/距离保持像素量；
/// 本实现同口径，矩阵语义见 <see cref="MeasureCalib"/>。
/// </summary>
public static class P2LMeasureAlgorithm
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

	public static P2LMeasureOutcome Run(P2LMeasurePoint point, P2LMeasureLine line, P2LMeasureOptions options, MeasureCalib calib = null)
	{
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}
		if (options.ChooseCoordinate == CoordinateSpec && calib == null)
		{
			throw new NotSupportedException("点线测量坐标系选择=特定坐标系需要已连接且合法的 CalibMatrix；当前无标定矩阵");
		}
		if (options.ChooseCoordinate != CoordinateImage && options.ChooseCoordinate != CoordinateSpec)
		{
			throw new NotSupportedException($"点线测量坐标系取值 {options.ChooseCoordinate} 不受支持（1=图像坐标系、2=物理坐标系）");
		}
		if (options.OutputAngleRange != AngleRangeSegment && options.OutputAngleRange != AngleRangeLinear)
		{
			throw new NotSupportedException($"点线测量角度范围取值 {options.OutputAngleRange} 不受支持（0=分段、1=线性）");
		}

		double dx = line.EndX - line.StartX;
		double dy = line.EndY - line.StartY;
		double lengthSquared = dx * dx + dy * dy;
		if (lengthSquared <= 0.0)
		{
			throw new InvalidOperationException("点线测量输入直线起点与终点重合，垂足与到线距离无定义（原厂 0x18000a9c0 先用两点建线段实例）");
		}

		double t = ((point.X - line.StartX) * dx + (point.Y - line.StartY) * dy) / lengthSquared;
		double footX = line.StartX + t * dx;
		double footY = line.StartY + t * dy;

		double toStart = Distance(point.X, point.Y, line.StartX, line.StartY);
		double toEnd = Distance(point.X, point.Y, line.EndX, line.EndY);
		double distPerpend = Distance(point.X, point.Y, footX, footY);

		double rawAngle = Math.Atan2(footY - point.Y, footX - point.X) * 180.0 / Math.PI;
		double angle = options.OutputAngleRange == AngleRangeLinear ? rawAngle : NormalizeSegment(rawAngle);

		P2LMeasureOutcome outcome = new P2LMeasureOutcome
		{
			FootX = (float)footX,
			FootY = (float)footY,
			LineAngle = (float)(Math.Atan2(dy, dx) * 180.0 / Math.PI),
			Angle = (float)angle,
			DistPerpend = (float)distPerpend,
			DistMin = (float)(t >= 0.0 && t <= 1.0 ? distPerpend : Math.Min(toStart, toEnd)),
			DistMax = (float)Math.Max(toStart, toEnd)
		};
		outcome.Status = Judge(outcome, options);
		if (calib != null)
		{
			// 原厂 0x18000ae50:86-88 先变换线起点/终点与输入点，:157 再变换垂足；
			// 直线角度、夹角与三个距离来自算法结果，不参与变换（判据在变换前已按像素量判定）。
			double x = outcome.FootX;
			double y = outcome.FootY;
			calib.Apply(ref x, ref y);
			outcome.FootX = (float)x;
			outcome.FootY = (float)y;
			outcome.CalibMatrixValues = calib.ToArray();
		}
		return outcome;
	}

	/// <summary>
	/// 分段角度归一化（原厂 `FUN_180001c30`）：`d=fmod(angle,180)`，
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
	/// 6 组判据（原厂 0x18000ac60 的顺序 ProjX→ProjY→Angle→DistPerpend→DistMin→DistMax）：
	/// 任一使能项越界返回 0，全部通过返回 1；全部为浮点比较，带 ±1.1920929e-07 容差。
	/// </summary>
	public static int Judge(P2LMeasureOutcome outcome, P2LMeasureOptions options)
	{
		if (options.ProjXLimitEnable && OutsideFloat(outcome.FootX, options.ProjXLimitLow, options.ProjXLimitHigh))
		{
			return 0;
		}
		if (options.ProjYLimitEnable && OutsideFloat(outcome.FootY, options.ProjYLimitLow, options.ProjYLimitHigh))
		{
			return 0;
		}
		if (options.AngleLimitEnable && OutsideFloat(outcome.Angle, options.AngleLimitLow, options.AngleLimitHigh))
		{
			return 0;
		}
		if (options.DistPerpendLimitEnable && OutsideFloat(outcome.DistPerpend, options.DistPerpendLimitLow, options.DistPerpendLimitHigh))
		{
			return 0;
		}
		if (options.DistMinLimitEnable && OutsideFloat(outcome.DistMin, options.DistMinLimitLow, options.DistMinLimitHigh))
		{
			return 0;
		}
		if (options.DistMaxLimitEnable && OutsideFloat(outcome.DistMax, options.DistMaxLimitLow, options.DistMaxLimitHigh))
		{
			return 0;
		}
		return 1;
	}

	private static double Distance(double x1, double y1, double x2, double y2)
	{
		double dx = x2 - x1;
		double dy = y2 - y1;
		return Math.Sqrt(dx * dx + dy * dy);
	}

	private static bool OutsideFloat(double value, double low, double high)
	{
		return value < low - FloatEpsilon || value > high + FloatEpsilon;
	}
}
