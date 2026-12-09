using System;

namespace SunEyeVision.Tool.L2CMeasure;

/// <summary>测量直线（起点与终点，像素坐标）。</summary>
public struct L2CMeasureLine
{
	public double StartX;

	public double StartY;

	public double EndX;

	public double EndY;
}

/// <summary>测量圆（圆心与半径，像素坐标）。</summary>
public struct L2CMeasureCircle
{
	public double CenterX;

	public double CenterY;

	public double Radius;
}

/// <summary>测量点（像素坐标）。</summary>
public struct L2CMeasurePoint
{
	public float X;

	public float Y;
}

/// <summary>
/// 线圆测量参数。键名与包内 IMVSL2CMeasureModuAlgorithm.xml 一致；
/// 值域与枚举取自原厂托管参数类 L2CMeasureParam
/// （`artifacts/decomp/l2c/cs/IMVSL2CMeasureModuCs.decompiled.cs`）：
/// 坐标系 ImageCor=1 / SpecCor=2、角度范围 RangeSegment=0（-90..90）/ RangeLinear=1（-180..180）；
/// 八组判据（交点 1/2 的 X/Y、垂足 X/Y、角度、距离）默认 Low/High 见 Algorithm.xml。
/// </summary>
public sealed class L2CMeasureOptions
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

	public bool ProjXLimitEnable;

	public float ProjXLimitLow;

	public float ProjXLimitHigh = 99999f;

	public bool ProjYLimitEnable;

	public float ProjYLimitLow;

	public float ProjYLimitHigh = 99999f;

	public bool AngleLimitEnable;

	public float AngleLimitLow = -180f;

	public float AngleLimitHigh = 180f;

	public bool DistLimitEnable;

	public float DistLimitLow;

	public float DistLimitHigh = 99999f;
}

/// <summary>线圆测量结果（对应原厂 IMVSL2CMeasureModu.xml 的 Output 端口）。</summary>
public sealed class L2CMeasureOutcome
{
	/// <summary>交点 1（直线与圆不相交时为 0,0；相切时与交点 2 相同）。</summary>
	public L2CMeasurePoint InterPoint1;

	/// <summary>交点 2（直线与圆不相交时为 0,0；相切时与交点 1 相同）。</summary>
	public L2CMeasurePoint InterPoint2;

	/// <summary>垂足：圆心在直线上的投影点。</summary>
	public L2CMeasurePoint ProjectPoint;

	/// <summary>输入直线相对水平线的角度（度，顺时针为正，范围 (-180,180]）。</summary>
	public float LineAngle;

	/// <summary>圆心→垂足向量与 x 轴正半轴的夹角（度，按 OutputAngleRange 归一）。</summary>
	public float Angle;

	/// <summary>圆心到直线的垂直距离。</summary>
	public float Dist;

	/// <summary>模块状态：8 组判据全部在范围内为 1，任一越界为 0。</summary>
	public int Status;

	/// <summary>
	/// 物理模式的 9 个标定矩阵元素（输出端口 <c>MeasureCalibMatrix</c>）；像素模式为 null，端口不写。
	/// 原厂 <c>0x180017260:154-157</c> 原样透传输入矩阵。
	/// </summary>
	public float[] CalibMatrixValues;
}

/// <summary>
/// 线圆测量算法：圆心到直线的垂足、垂直距离、直线与圆的交点，并按 8 组判据给出模块状态。
///
/// 口径证据：
/// - 执行链：`IMVSL2CMeasureModu.dll`（SHA256 833258c325f85c0d…）`0x180018e10` Process —
///   先 `0x180015750` GetProcessCalibMatrixInput（CalibMatrix 存在时读 9 个元素并置 `this[0x14b6c]=1`），
///   再按 `this+0x3fc` 分派：0 走 `0x180015e30` GetProcessInput（订阅），非 0 走 `0x180019310` FindProcess（绘制/查找）；
///   直线在位标志（`+0x84`）与圆在位标志（`+0x88`）任一为 0 时直接返回 -0x1ffffcf7（=0xE0000309）；
///   随后 `0x1800166e0` ProcessAlg → `0x180016c40` LimitJudge → `0x180017260` ProcessOutput。
/// - 输入：`0x180015e30` 先读输入图像，再依次读 `LinePointStartX/Y`、`LinePointEndX/Y`
///   （四者齐备才置直线在位）、`CircleRadius`、`CircleCenterX/Y`（三者齐备才置圆在位），
///   之后忽略返回值地读 `CircleInnerRadius` / `CircleStartAngle` / `CircleAngleExtend`（缺失按 0）；
///   `|InnerRadius|>0.0001`、`|StartAngle|>0.0001`、`AngleExtend` 既非 ≈0 也非 ≈360 时返回
///   -0x1ffffcf2（=0xE000030E），即只接受整圆。
/// - 判定与状态：`0x180016c40` 顺序 InterPoint1.X → InterPoint1.Y → InterPoint2.X → InterPoint2.Y →
///   Angle → Dist → Project.X → Project.Y，每项 `enable && (值 < Low-1.1920929e-07 || High+1.1920929e-07 < 值)` 即 NG，
///   逐项与进 `this+0x10`（ProcessAlg 已写入的成功标志 1/0）；`0x180022f10` SetParam 把
///   `Inter1XLimit*→+0x14`、`Inter1YLimit*→+0x20`、`Inter2XLimit*→+0x2c`、`Inter2YLimit*→+0x38`、
///   `AngleLimit*→+0x44`、`DistLimit*→+0x50`、`ProjXLimit*→+0x5c`、`ProjYLimit*→+0x68` 逐组写 12 字节 {enable, Low, High}。
/// - 量的定义：官方头文件 `MVDAlgorithmSDK/Includes/Algorithms/L2CMeasureCpp.h`
///   — GetInterPoint1/2 交点、GetProjectPoint 垂足、GetAngle 角度、GetDist 距离；
///   帮助页 `Applications/Help/CH/GUID-D1E73475-679F-4019-B38E-35F59B422EA7.html`
///   — 距离是圆心垂直于直线的距离，垂足是圆心在直线上的投影点，角度为垂足与圆心连线相对 x 轴正半轴的夹角，
///   输出角度范围可选 -90°-90° 或 -180°-180°。
/// - 算法壳：`MVDL2CMeasureCpp.dll`（SHA256 950318adb2996f77…）`0x180001da0` 把直线两点+直线角度、
///   圆心+半径送入 `MVD_Algorithm_Process(handle,0x192,&in,&out)`，out 依次为交点 1(x,y)、交点 2(x,y)、
///   垂足(x,y)、角度、距离；`GetNormalizeAngleType()==0` 时对角度做 `fmod(angle,180)`
///   （<-90 加 180、>=90 减 180），类型 1 原样输出；`0x180022f10` SetParam 把 OutputAngleRange==1
///   映射为归一化类型 1，否则 0；SourceSelect 只接受 0/1，其他返回 0xE0000001。
/// - 边界行为：以原厂 SDK 探针（`artifacts/l2cprobe`，直接调用 MVDL2CMeasureCpp.dll）实测：
///   直线与圆不相交时交点 1/2 输出 (0,0)，垂足/角度/距离照常计算；相切时两个交点都等于垂足；
///   交点次序按 X 升序，X 相同时按直线起点→终点方向（竖直直线正反向次序相反）；
///   角度实测为圆心→垂足的向量（如圆心在水平线上方时 -90°），与帮助页“垂点到圆心的向量”文字方向相反，
///   以探针实测为准；直线长度 < 1e-5 或半径 == 0 返回 0x10000019，半径 < 0 返回 0x80100005。
///
/// 未取证项：`MVD_Algorithm.dll` 的算法 0x192 内核未反编译（52MB 镜像导入超时），
/// 几何按标准解析式计算（float 输出前用 double 中间值），交点存在性判定与次序按上述探针实测结论，
/// 不声称与原生逐位一致。物理坐标系：原厂仅在「CalibMatrix 存在且 ChooseCoordinate=="2"」时输出物理坐标
/// （`0x180017260:154-171` 变换直线两端与圆心、:324-342 变换交点与垂足，半径/直线角度/夹角/距离保持像素量）；
/// 本实现同口径，矩阵语义见 <see cref="MeasureCalib"/>。
/// 绘制方式（SourceSelect=1）需要直线/圆查找与拟合链，未迁移，直接抛 NotSupportedException。
/// </summary>
public static class L2CMeasureAlgorithm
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

	/// <summary>整圆校验容差（原厂 `0x180015e30` 的 0.0001）。</summary>
	private const double ArcTolerance = 0.0001;

	/// <summary>直线最短长度（探针实测：1e-5 可算、1e-6 返回 0x10000019）。</summary>
	private const double MinLineLength = 1e-5;

	public static L2CMeasureOutcome Run(L2CMeasureLine line, L2CMeasureCircle circle, L2CMeasureOptions options, MeasureCalib calib = null)
	{
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}
		if (options.ChooseCoordinate == CoordinateSpec && calib == null)
		{
			throw new NotSupportedException("线圆测量坐标系选择=特定坐标系需要已连接且合法的 CalibMatrix；当前无标定矩阵");
		}
		if (options.ChooseCoordinate != CoordinateImage && options.ChooseCoordinate != CoordinateSpec)
		{
			throw new NotSupportedException($"线圆测量坐标系取值 {options.ChooseCoordinate} 不受支持（1=图像坐标系、2=物理坐标系）");
		}
		if (options.OutputAngleRange != AngleRangeSegment && options.OutputAngleRange != AngleRangeLinear)
		{
			throw new NotSupportedException($"线圆测量角度范围取值 {options.OutputAngleRange} 不受支持（0=分段、1=线性）");
		}
		if (circle.Radius < 0.0)
		{
			throw new InvalidOperationException($"线圆测量圆半径 {circle.Radius} 为负：原厂算法返回 0x80100005");
		}
		if (circle.Radius == 0.0)
		{
			throw new InvalidOperationException("线圆测量圆半径为 0：原厂算法返回 0x10000019");
		}

		double dx = line.EndX - line.StartX;
		double dy = line.EndY - line.StartY;
		double length = Math.Sqrt(dx * dx + dy * dy);
		if (length < MinLineLength)
		{
			throw new InvalidOperationException(
				$"线圆测量直线长度 {length} 过短（<1e-5）：原厂算法返回 0x10000019");
		}

		double ux = dx / length;
		double uy = dy / length;
		double vx = circle.CenterX - line.StartX;
		double vy = circle.CenterY - line.StartY;
		double projection = vx * ux + vy * uy;
		double footX = line.StartX + projection * ux;
		double footY = line.StartY + projection * uy;

		// 垂距取叉积的绝对值（探针：直线为无限延长线，交点可落在两端点之外）。
		double cross = vx * uy - vy * ux;
		double dist = Math.Abs(cross);

		L2CMeasureOutcome outcome = new L2CMeasureOutcome
		{
			ProjectPoint = new L2CMeasurePoint { X = (float)footX, Y = (float)footY },
			LineAngle = (float)(Math.Atan2(dy, dx) * 180.0 / Math.PI),
			Dist = (float)dist
		};

		// 角度实测为圆心→垂足的向量方向；圆心在直线上（垂足与圆心重合）时 atan2(0,0)=0。
		double angle = Math.Atan2(footY - circle.CenterY, footX - circle.CenterX) * 180.0 / Math.PI;
		outcome.Angle = (float)(options.OutputAngleRange == AngleRangeSegment ? NormalizeSegment(angle) : angle);

		FillIntersections(line, circle, ux, uy, footX, footY, dist, outcome);
		outcome.Status = Judge(outcome, options);
		if (calib != null)
		{
			// 原厂 0x180017260:169-171 先变换直线两端与圆心，:324-342 再变换两个交点与垂足；
			// 半径、直线角度、夹角与距离来自算法结果，不参与变换（判据在变换前已按像素量判定）。
			TransformPoint(calib, ref outcome.InterPoint1);
			TransformPoint(calib, ref outcome.InterPoint2);
			TransformPoint(calib, ref outcome.ProjectPoint);
			outcome.CalibMatrixValues = calib.ToArray();
		}
		return outcome;
	}

	/// <summary>对单个点应用标定矩阵（原厂 CalibTrans 只换点坐标）。</summary>
	public static void TransformPoint(MeasureCalib calib, ref L2CMeasurePoint point)
	{
		if (calib == null)
		{
			return;
		}
		double x = point.X;
		double y = point.Y;
		calib.Apply(ref x, ref y);
		point.X = (float)x;
		point.Y = (float)y;
	}

	/// <summary>
	/// 直线与圆的交点：h=√(r²-d²)，交点 = 垂足 ± h·单位方向。不相交时两点为 (0,0)（探针实测），
	/// 相切时两点都等于垂足。次序按 X 升序，X 相同时按起点→终点方向（探针实测，正反向竖直直线次序相反）。
	/// </summary>
	private static void FillIntersections(
		L2CMeasureLine line, L2CMeasureCircle circle, double ux, double uy,
		double footX, double footY, double dist, L2CMeasureOutcome outcome)
	{
		double hSquared = circle.Radius * circle.Radius - dist * dist;
		if (hSquared < 0.0)
		{
			return;
		}
		double h = Math.Sqrt(hSquared);
		double ax = footX - h * ux;
		double ay = footY - h * uy;
		double bx = footX + h * ux;
		double by = footY + h * uy;
		double axF = (float)ax;
		double bxF = (float)bx;
		bool swap;
		if (axF == bxF)
		{
			double ta = (ax - line.StartX) * ux + (ay - line.StartY) * uy;
			double tb = (bx - line.StartX) * ux + (by - line.StartY) * uy;
			swap = ta > tb;
		}
		else
		{
			swap = axF > bxF;
		}
		outcome.InterPoint1 = new L2CMeasurePoint
		{
			X = (float)(swap ? bx : ax),
			Y = (float)(swap ? by : ay)
		};
		outcome.InterPoint2 = new L2CMeasurePoint
		{
			X = (float)(swap ? ax : bx),
			Y = (float)(swap ? ay : by)
		};
	}

	/// <summary>
	/// 分段角度归一化（原厂 `MVDL2CMeasureCpp.dll` 0x180001da0）：`d=fmod(angle,180)`，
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
	/// 8 组判据（原厂 0x180016c40 的顺序 InterPoint1.X → InterPoint1.Y → InterPoint2.X → InterPoint2.Y →
	/// Angle → Dist → Project.X → Project.Y）：任一使能项越界为 0，全部通过为 1；浮点比较带 ±1.1920929e-07 容差。
	/// </summary>
	public static int Judge(L2CMeasureOutcome outcome, L2CMeasureOptions options)
	{
		int status = 1;
		status &= Pass(outcome.InterPoint1.X, options.Inter1XLimitEnable, options.Inter1XLimitLow, options.Inter1XLimitHigh);
		status &= Pass(outcome.InterPoint1.Y, options.Inter1YLimitEnable, options.Inter1YLimitLow, options.Inter1YLimitHigh);
		status &= Pass(outcome.InterPoint2.X, options.Inter2XLimitEnable, options.Inter2XLimitLow, options.Inter2XLimitHigh);
		status &= Pass(outcome.InterPoint2.Y, options.Inter2YLimitEnable, options.Inter2YLimitLow, options.Inter2YLimitHigh);
		status &= Pass(outcome.Angle, options.AngleLimitEnable, options.AngleLimitLow, options.AngleLimitHigh);
		status &= Pass(outcome.Dist, options.DistLimitEnable, options.DistLimitLow, options.DistLimitHigh);
		status &= Pass(outcome.ProjectPoint.X, options.ProjXLimitEnable, options.ProjXLimitLow, options.ProjXLimitHigh);
		status &= Pass(outcome.ProjectPoint.Y, options.ProjYLimitEnable, options.ProjYLimitLow, options.ProjYLimitHigh);
		return status;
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
