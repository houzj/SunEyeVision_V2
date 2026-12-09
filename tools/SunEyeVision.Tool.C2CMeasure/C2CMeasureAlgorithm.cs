using System;

namespace SunEyeVision.Tool.C2CMeasure;

/// <summary>测量圆（圆心与半径，像素坐标）。</summary>
public struct C2CMeasureCircle
{
	public double CenterX;

	public double CenterY;

	public double Radius;
}

/// <summary>测量点（像素坐标）。</summary>
public struct C2CMeasurePoint
{
	public float X;

	public float Y;
}

/// <summary>
/// 圆圆测量参数。键名与包内 IMVSC2CMeasureModuAlgorithm.xml 一致；
/// 值域与枚举取自原厂托管参数类 C2CMeasureParam
/// （`artifacts/decomp/c2c/cs/IMVSC2CMeasureModuCs.decompiled.cs`）：
/// 坐标系 ImageCor=1 / SpecCor=2（:96-107）、角度范围 RangeSegment=0 / RangeLinear=1（:111-121）；
/// 六个判据组默认 Low/High 见 Algorithm.xml（交点 0..99999、角度 -180..180、距离 0..99999）。
/// </summary>
public sealed class C2CMeasureOptions
{
	/// <summary>坐标系选择：1=ImageCor（图像坐标系），2=SpecCor（物理坐标系）。</summary>
	public int ChooseCoordinate = 1;

	/// <summary>输出角度范围：0=RangeSegment（-90..90），1=RangeLinear（-180..180）。</summary>
	public int OutputAngleRange = 1;

	public bool Inter1XLimitEnable;

	public float Inter1XLimitLow;

	public float Inter1XLimitHigh = 99999f;

	public bool Inter1YLimitEnable;

	public float Inter1YLimitLow;

	public float Inter1YLimitHigh = 99999f;

	public bool Inter2XLimitEnable;

	public float Inter2XLimitLow;

	public float Inter2XLimitHigh = 99999f;

	public bool Inter2YLimitEnable;

	public float Inter2YLimitLow;

	public float Inter2YLimitHigh = 99999f;

	public bool AngleLimitEnable;

	public float AngleLimitLow = -180f;

	public float AngleLimitHigh = 180f;

	public bool DistLimitEnable;

	public float DistLimitLow;

	public float DistLimitHigh = 99999f;
}

/// <summary>圆圆测量结果（对应原厂 IMVSC2CMeasureModu.xml 的 Output 端口）。</summary>
public sealed class C2CMeasureOutcome
{
	/// <summary>交点 1（两圆不相交时为 0,0；相切时与交点 2 相同）。</summary>
	public C2CMeasurePoint InterPoint1;

	/// <summary>交点 2（两圆不相交时为 0,0；相切时与交点 1 相同）。</summary>
	public C2CMeasurePoint InterPoint2;

	/// <summary>两圆心连线与水平线的夹角（度，顺时针为正，按 OutputAngleRange 归一）。</summary>
	public float Angle;

	/// <summary>两圆心之间的距离。</summary>
	public float Dist;

	/// <summary>圆与圆的位置关系（原厂 MVD_MEASURE_C2C_TYPES：1..5）。</summary>
	public int C2CType;

	/// <summary>位置关系文本（原厂 ProcessOutput 的 C2CType 字符串：Inside/Inscribe/Intersect/Circumscribe/Outside）。</summary>
	public string TypeName;

	/// <summary>模块状态：6 组判据全部在范围内为 1，任一越界为 0。</summary>
	public int Status;

	/// <summary>
	/// 物理模式的 9 个标定矩阵元素（输出端口 <c>MeasureCalibMatrix</c>）；像素模式为 null，端口不写。
	/// 原厂 <c>ProcessOutput:100-119</c> 原样透传输入矩阵。
	/// </summary>
	public float[] CalibMatrixValues;
}

/// <summary>
/// 圆圆测量算法：两圆心距离、圆心连线角度、两圆交点与位置关系，并按 6 组判据给出模块状态。
///
/// 口径证据：
/// - 执行链：`IMVSC2CMeasureModu.dll`（SHA256 10f4b40b4548…）`0x18000d9f0` Process —
///   先 `0x18000b590` GetProcessCalibMatrixInput（CalibMatrix 存在时读 9 个元素并置 `this[0x14b74]=1`），
///   再按 `this+0x3e0` 分派：0 走 `0x18000baa0` GetProcessInput（订阅），非 0 走 FindProcess（绘制/卡尺）；
///   两圆在位标志（`+0x74`/`+0x78`）任一为 0 时直接返回 -0x1ffffcf7（=0xE0000309）；
///   随后 `0x18000c5c0` ProcessAlg → `0x18000c8f0` LimitJudge → `0x18000cb00` ProcessOutput。
/// - 输入：`0x18000baa0` 先经 FUN_1800080c0 读输入图像（失败即 GetInputImage error），
///   再依次读 `InputCircle1Radius`、`InputCircle1CenterX`、`InputCircle1CenterY`（缺一个即在位标志为 0），
///   之后忽略返回值地读 `InputCircle1InnerRadius` / `StartAngle` / `AngleExtend`（缺失按 0）；
///   `|InnerRadius|>0.0001`、`|StartAngle|>0.0001`、`AngleExtend` 既非 ≈0 也非 ≈360 时返回
///   -0x1ffffcf2（=0xE000030E），即只接受整圆；圆 2 同序读取。
/// - 判定与状态：`0x18000c8f0` 顺序 InterPoint1.X → InterPoint1.Y → InterPoint2.X → InterPoint2.Y →
///   Angle → Dist，每项 `enable && (值 < Low-1.1920929e-07 || High+1.1920929e-07 < 值)` 即 NG，
///   逐项与进 `this+0x10`（ProcessAlg 已写入的成功标志 1/0）；`0x180014960` SetParam 把
///   `Inter1XLimit*→+0x14`、`Inter1YLimit*→+0x20`、`Inter2XLimit*→+0x2c`、`Inter2YLimit*→+0x38`、
///   `AngleLimit*→+0x44`、`DistLimit*→+0x50` 逐组写 12 字节 {enable, Low, High}。
/// - 量的定义：官方头文件 `MVDAlgorithmSDK/Includes/Algorithms/C2CMeasureCpp.h`
///   — `GetAngle` = 圆心连线与水平坐标系之间的角度，`GetDist` = 2 个圆心之间的距离；
///   帮助页 `Applications/Help/CH/GUID-B405EF10-8757-408F-AF44-EC96C69FC259.html`
///   — 角度为圆心连线与水平线夹角，连线在水平线下方为负、上方为正（默认取输入圆 2 上左侧的角）；
///   位置关系文本 Inside=内含、Inscribe=内切、Intersect=相交、Circumscribe=外切、Outside=外离。
/// - 算法壳：`MVDC2CMeasureCpp.dll`（SHA256 fe28c5f1796d…）`0x180001da0` 把两圆心/半径共 6 个浮点
///   送入 `MVD_Algorithm_Process(handle,0x191,&in,&out)`，out 依次为交点 1(x,y)、交点 2(x,y)、
///   角度、距离、关系枚举；`GetNormalizeAngleType()==0` 时对角度做 `fmod(angle,180)`
///   （<-90 加 180、>=90 减 180）；`0x180014960` SetParam 把 OutputAngleRange==1 映射为归一化类型 1，
///   否则 0；SourceSelect 只接受 0/1（>=2 返回 0xE0000001）。
/// - 位置关系枚举：`MVD_AlgoParamDefine.h` `_MVD_MEASURE_C2C_TYPES__`
///   — UNDEFINED=0、CONTAIN=1、INSCRIBE=2、INTERSECT=3、EXCIRCLE=4、DEVIATION=5。
///
/// 未取证项：`MVD_Algorithm.dll` 的算法 0x191 内核未反编译（52MB 镜像导入超时），
/// 交点按两圆解析交点计算、位置关系按标准几何五分类判定（临界比较沿用模块统一的 1.1920929e-07 容差），
/// 交点 1/2 的先后次序与相切时两点重合方式属推断，不声称与原生逐位一致。
/// 物理坐标系：原厂只看 CalibMatrix 是否存在（`0x18000b590` 置 `this[0x14b74]=1`），与 ChooseCoordinate 取值无关；
/// 存在时 `0x18000cb00` 原样输出 9 个 float 并对两圆心与两个交点做 CalibTrans，半径/角度/距离保持像素量。
/// 本实现同样按此顺序（先判据、后变换），矩阵语义见 <see cref="MeasureCalib"/>。
/// 绘制方式（SourceSelect=1）需要圆卡尺查找与拟合链，未迁移，直接抛 NotSupportedException。
/// </summary>
public static class C2CMeasureAlgorithm
{
	/// <summary>图像坐标系（枚举 ImageCor）。</summary>
	public const int CoordinateImage = 1;

	/// <summary>物理坐标系（枚举 SpecCor）。</summary>
	public const int CoordinateSpec = 2;

	/// <summary>角度分段输出（枚举 RangeSegment）：-90..90。</summary>
	public const int AngleRangeSegment = 0;

	/// <summary>角度线性输出（枚举 RangeLinear）：-180..180。</summary>
	public const int AngleRangeLinear = 1;

	/// <summary>位置关系：内含。</summary>
	public const int TypeContain = 1;

	/// <summary>位置关系：内切。</summary>
	public const int TypeInscribe = 2;

	/// <summary>位置关系：相交。</summary>
	public const int TypeIntersect = 3;

	/// <summary>位置关系：外切。</summary>
	public const int TypeExcircle = 4;

	/// <summary>位置关系：外离。</summary>
	public const int TypeDeviation = 5;

	/// <summary>浮点判据容差（原厂 LimitJudge 与弧段校验的 1.1920929e-07 / 0.0001）。</summary>
	private const double FloatEpsilon = 1.1920929e-07;

	public static C2CMeasureOutcome Run(C2CMeasureCircle circle1, C2CMeasureCircle circle2, C2CMeasureOptions options, MeasureCalib calib = null)
	{
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}
		if (options.ChooseCoordinate == CoordinateSpec && calib == null)
		{
			throw new NotSupportedException("圆圆测量坐标系选择=特定坐标系需要已连接且合法的 CalibMatrix；当前无标定矩阵");
		}
		if (options.ChooseCoordinate != CoordinateImage && options.ChooseCoordinate != CoordinateSpec)
		{
			throw new NotSupportedException($"圆圆测量坐标系取值 {options.ChooseCoordinate} 不受支持（1=图像坐标系、2=物理坐标系）");
		}
		if (options.OutputAngleRange != AngleRangeSegment && options.OutputAngleRange != AngleRangeLinear)
		{
			throw new NotSupportedException($"圆圆测量角度范围取值 {options.OutputAngleRange} 不受支持（0=分段、1=线性）");
		}
		if (circle1.Radius < 0.0)
		{
			throw new InvalidOperationException($"圆圆测量圆 1 半径 {circle1.Radius} 为负，输入无效");
		}
		if (circle2.Radius < 0.0)
		{
			throw new InvalidOperationException($"圆圆测量圆 2 半径 {circle2.Radius} 为负，输入无效");
		}

		double dx = circle2.CenterX - circle1.CenterX;
		double dy = circle2.CenterY - circle1.CenterY;
		double dist = Math.Sqrt(dx * dx + dy * dy);
		double maxRadius = circle1.Radius + circle2.Radius;
		double minRadius = Math.Abs(circle1.Radius - circle2.Radius);

		C2CMeasureOutcome outcome = new C2CMeasureOutcome
		{
			Dist = (float)dist
		};

		double angle = Math.Atan2(dy, dx) * 180.0 / Math.PI;
		outcome.Angle = (float)(options.OutputAngleRange == AngleRangeSegment ? NormalizeSegment(angle) : angle);

		if (dist <= FloatEpsilon)
		{
			// 同心（含半径同为 0 的默认输入）：无唯一交点，按“内含”归类，避免相切分支除以 0。
			outcome.C2CType = TypeContain;
		}
		else if (dist > maxRadius + FloatEpsilon)
		{
			outcome.C2CType = TypeDeviation;
		}
		else if (dist >= maxRadius - FloatEpsilon)
		{
			outcome.C2CType = TypeExcircle;
			C2CMeasurePoint tangent = PointOnRay(circle1, dx, dy, dist, circle1.Radius);
			outcome.InterPoint1 = tangent;
			outcome.InterPoint2 = tangent;
		}
		else if (dist > minRadius + FloatEpsilon)
		{
			outcome.C2CType = TypeIntersect;
			FillIntersections(circle1, circle2, dx, dy, dist, outcome);
		}
		else if (dist >= minRadius - FloatEpsilon)
		{
			outcome.C2CType = TypeInscribe;
			double offset = circle1.Radius >= circle2.Radius ? circle1.Radius : -circle1.Radius;
			C2CMeasurePoint tangent = PointOnRay(circle1, dx, dy, dist, offset);
			outcome.InterPoint1 = tangent;
			outcome.InterPoint2 = tangent;
		}
		else
		{
			outcome.C2CType = TypeContain;
		}

		outcome.TypeName = GetTypeName(outcome.C2CType);
		outcome.Status = Judge(outcome, options);
		if (calib != null)
		{
			// 原厂 ProcessOutput 在判据判定之后才做 CalibTrans，故 Angle/Dist 仍按像素结果输出；
			// 只有两个交点换成物理坐标（0x18000cb00:117-119 对入参圆心、:267-290 对交点）。
			TransformPoint(calib, ref outcome.InterPoint1);
			TransformPoint(calib, ref outcome.InterPoint2);
			outcome.CalibMatrixValues = calib.ToArray();
		}
		return outcome;
	}

	/// <summary>对单个点应用标定矩阵（原厂 CalibTrans 只换 x/y，不换半径/角度/距离）。</summary>
	private static void TransformPoint(MeasureCalib calib, ref C2CMeasurePoint point)
	{
		double x = point.X;
		double y = point.Y;
		calib.Apply(ref x, ref y);
		point.X = (float)x;
		point.Y = (float)y;
	}

	/// <summary>
	/// 分段角度归一化（原厂 `MVDC2CMeasureCpp.dll` FUN_180001da0）：`d=fmod(angle,180)`，
	/// `d&lt;-90` 加 180、`d&gt;=90` 减 180，结果落在 (-90,90]。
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
	/// 6 组判据（原厂 0x18000c8f0 的顺序 InterPoint1.X → InterPoint1.Y → InterPoint2.X →
	/// InterPoint2.Y → Angle → Dist）：任一使能项越界为 0，全部通过为 1；浮点比较带 ±1.1920929e-07 容差。
	/// </summary>
	public static int Judge(C2CMeasureOutcome outcome, C2CMeasureOptions options)
	{
		int status = 1;
		status &= Pass(outcome.InterPoint1.X, options.Inter1XLimitEnable, options.Inter1XLimitLow, options.Inter1XLimitHigh);
		status &= Pass(outcome.InterPoint1.Y, options.Inter1YLimitEnable, options.Inter1YLimitLow, options.Inter1YLimitHigh);
		status &= Pass(outcome.InterPoint2.X, options.Inter2XLimitEnable, options.Inter2XLimitLow, options.Inter2XLimitHigh);
		status &= Pass(outcome.InterPoint2.Y, options.Inter2YLimitEnable, options.Inter2YLimitLow, options.Inter2YLimitHigh);
		status &= Pass(outcome.Angle, options.AngleLimitEnable, options.AngleLimitLow, options.AngleLimitHigh);
		status &= Pass(outcome.Dist, options.DistLimitEnable, options.DistLimitLow, options.DistLimitHigh);
		return status;
	}

	/// <summary>
	/// 位置关系文本（原厂 0x18000cb00 的字符串表：1=Inside、2=Inscribe、3=Intersect、
	/// 4=Circumscribe、5=Outside；UNDEFINED=0 时原厂只记日志、不写该端口）。
	/// </summary>
	public static string GetTypeName(int c2cType)
	{
		switch (c2cType)
		{
			case TypeContain:
				return "Inside";
			case TypeInscribe:
				return "Inscribe";
			case TypeIntersect:
				return "Intersect";
			case TypeExcircle:
				return "Circumscribe";
			case TypeDeviation:
				return "Outside";
			default:
				throw new NotSupportedException($"圆圆测量位置关系取值 {c2cType} 不受支持（1=内含、2=内切、3=相交、4=外切、5=外离）");
		}
	}

	/// <summary>
	/// 两圆相交时的两个解析交点：沿圆心连线投影 a=(d²+r1²-r2²)/(2d)、半弦 h=√(r1²-a²)，
	/// 交点 = 投影点 ± h·(圆心连线的单位法向)。交点 1/2 的先后次序属于推断（内核未反编译）。
	/// </summary>
	private static void FillIntersections(C2CMeasureCircle circle1, C2CMeasureCircle circle2, double dx, double dy, double dist, C2CMeasureOutcome outcome)
	{
		double a = (dist * dist + circle1.Radius * circle1.Radius - circle2.Radius * circle2.Radius) / (2.0 * dist);
		double hSquared = circle1.Radius * circle1.Radius - a * a;
		double h = hSquared > 0.0 ? Math.Sqrt(hSquared) : 0.0;
		double ux = dx / dist;
		double uy = dy / dist;
		double baseX = circle1.CenterX + a * ux;
		double baseY = circle1.CenterY + a * uy;
		double offsetX = -h * uy;
		double offsetY = h * ux;
		outcome.InterPoint1 = new C2CMeasurePoint { X = (float)(baseX + offsetX), Y = (float)(baseY + offsetY) };
		outcome.InterPoint2 = new C2CMeasurePoint { X = (float)(baseX - offsetX), Y = (float)(baseY - offsetY) };
	}

	/// <summary>沿圆心连线方向距圆 1 圆心 <paramref name="distance"/> 的点（distance 可为负，表示反向）。</summary>
	private static C2CMeasurePoint PointOnRay(C2CMeasureCircle circle1, double dx, double dy, double dist, double distance)
	{
		double ux = dx / dist;
		double uy = dy / dist;
		return new C2CMeasurePoint
		{
			X = (float)(circle1.CenterX + ux * distance),
			Y = (float)(circle1.CenterY + uy * distance)
		};
	}

	private static int Pass(float value, bool enable, float low, float high)
	{
		if (!enable)
		{
			return 1;
		}
		return value < low - FloatEpsilon || value > high + FloatEpsilon ? 0 : 1;
	}
}
