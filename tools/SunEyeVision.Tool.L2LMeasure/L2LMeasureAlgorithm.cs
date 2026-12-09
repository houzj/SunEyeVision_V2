using System;

namespace SunEyeVision.Tool.L2LMeasure;

/// <summary>测量点（像素坐标）。</summary>
public struct L2LMeasurePoint
{
	public double X;

	public double Y;
}

/// <summary>测量直线（起点与终点，对应原厂 Input Line 1 / Input Line 2 的 4 个坐标）。</summary>
public struct L2LMeasureLine
{
	public double StartX;

	public double StartY;

	public double EndX;

	public double EndY;
}

/// <summary>
/// 线线测量参数。键名与包内 IMVSL2LMeasureModuAlgorithm.xml 一致；
/// 值域取自原厂托管参数类 L2LMeasureParam
/// （`artifacts/decomp/l2l/cs/IMVSL2LMeasureModuCs.decompiled.cs`）：
/// 交点 X/Y [-99999,99999]（:751-811）、角度 [-180,180]（:661-676）、距离 [0,99999]（:706-721），
/// 开关与两个枚举不设值域（ImageCor=1/SpecCor=2 见 :96-107，RangeSegment=0/RangeLinear=1 见 :261-273）。
/// </summary>
public sealed class L2LMeasureOptions
{
	/// <summary>坐标系选择：1=ImageCor（图像坐标系），2=SpecCor（物理坐标系）。</summary>
	public int ChooseCoordinate = 1;

	/// <summary>输出角度范围：0=RangeSegment（-90..90），1=RangeLinear（-180..180）。</summary>
	public int OutputAngleRange = 1;

	public bool InterXLimitEnable;

	public float InterXLimitLow = -99999f;

	public float InterXLimitHigh = 99999f;

	public bool InterYLimitEnable;

	public float InterYLimitLow = -99999f;

	public float InterYLimitHigh = 99999f;

	public bool AngleLimitEnable;

	public float AngleLimitLow = -180f;

	public float AngleLimitHigh = 180f;

	public bool DistLimitEnable;

	public float DistLimitLow;

	public float DistLimitHigh = 99999f;
}

/// <summary>线线测量结果（对应原厂 IMVSL2LMeasureModu.xml 的 Output 端口）。</summary>
public sealed class L2LMeasureOutcome
{
	/// <summary>两输入直线的交点 X。</summary>
	public float InterX;

	/// <summary>两输入直线的交点 Y。</summary>
	public float InterY;

	/// <summary>输入直线 1 相对水平轴的角度（度，顺时针为正）。</summary>
	public float Line1Angle;

	/// <summary>输入直线 2 相对水平轴的角度（度，顺时针为正）。</summary>
	public float Line2Angle;

	/// <summary>两直线在交点处的夹角（度，line1→line2 顺时针为正），已按输出角度范围归一。</summary>
	public float Angle;

	/// <summary>绝对距离：两条直线四个端点到对方直线垂直距离的平均值。</summary>
	public float AbsDist;

	/// <summary>
	/// 是否产出 5 个角度标识点。原厂 `0x180016b20` ProcessOutput 在退化输入下提前返回，
	/// 只写前述结果、不写 ShowAnglePoint*；此标志为 false 时本工具同样不写这 10 个端口。
	/// </summary>
	public bool HasAnglePoints;

	/// <summary>角度标识点 1..5（索引 0..4），仅在 <see cref="HasAnglePoints"/> 为 true 时有效。</summary>
	public L2LMeasurePoint[] AnglePoints = new L2LMeasurePoint[5];

	/// <summary>模块状态：4 组判据全部在范围内为 1，任一越界为 0。</summary>
	public int Status;

	/// <summary>
	/// 物理模式的 9 个标定矩阵元素（输出端口 <c>MeasureCalibMatrix</c>）；像素模式为 null，端口不写。
	/// 原厂 <c>0x180016b20:187-189</c> 原样透传输入矩阵。
	/// </summary>
	public float[] CalibMatrixValues;
}

/// <summary>
/// 线线测量算法：交点、夹角、绝对距离与 5 个角度标识点，并按 4 组判据给出模块状态。
///
/// 口径证据：
/// - 执行链：`IMVSL2LMeasureModu.dll`（SHA256 595045eba2258018…）`0x180019190` Process —
///   先 GetProcessCalibMatrixInput，再按 `this+0x1e8` 分派：0 走 `0x180015ab0` GetProcessInput（订阅），
///   非 0 走 FindProcess（绘制/卡尺）；两条线在位标志任一为 0 时直接返回 -0x1ffffcf7（=0xE0000309）；
///   随后 `0x1800161c0` ProcessAlg（用起点/终点各建一个线段实例，调用算法实例）→
///   `0x1800167e0` LimitJudge → `0x180016b20` ProcessOutput → `0x1800261a0` OutputExtra。
/// - 输入：`0x180015ab0` 先读输入图像（失败记 GetInputImage），再依次读
///   `Line1PointStartX/Y`、`Line1PointEndX/Y`、`Line2PointStartX/Y`、`Line2PointEndX/Y`；
///   两条线各自的“四个坐标齐备”标志写入 `+0x94` / `+0x98`。
/// - 判定与状态：`0x1800161c0` 把算法返回码写 `_L2LMEASURE_MODU_OUTPUT` 的 +4、
///   耗时写 +8、成功标志（1/0）写 +0；`0x1800167e0` 顺序 InterX→InterY→Angle→AbsDist，
///   每项 `enable && (值 < Low-1.1920929e-07 || High+1.1920929e-07 < 值)` 即 NG，逐项与进状态。
/// - 算法壳：`MVDL2LMeasureCpp.dll`（SHA256 ecbdb6b6cb9edbd2…）`FUN_180001d90` 取两条线的
///   起点、终点、角度共 10 个浮点，调用 `MVD_Algorithm_Process(handle,0x193,&in,&out)`；
///   out 依次为交点(x,y)、夹角、垂直距、绝对距；`GetNormalizeAngleType()==0` 时对夹角做
///   `fmod(angle,180)`（<-90 加 180、>=90 减 180）；`0x180022ad0` SetParam 把 OutputAngleRange==1
///   映射为该参数 1，否则 0。
/// - 角度标识点：`0x180016b20` 用两线自身角度（`atan2(dy,dx)*57.29578`，dy=yEnd-yStart）与交点，
///   按「交点 X 是否落在该线 X 区间内」「端点距离是否小于 100px」「到哪个端点更近」三档选择
///   真实端点或‘交点沿该线角度延伸 100px / 1px’，并在此前先做四个退化提前返回（见 HasAnglePoints）。
/// - 量的定义：帮助页 `Applications/Help/CH/GUID-B65A34E9-AFE3-404F-8CAF-189DD94871B5.html` —
///   夹角为两线相交的（锐）角，从直线 1 到直线 2 顺时针为正、逆时针为负；绝对距离为两条直线的
///   起点和终点（共 4 个点）到对应另一条直线垂直距离的平均值；模块状态 0=NG、1=OK。
///
/// 未取证项：`MVD_Algorithm.dll` 的算法 0x193 内核未反编译（52MB 镜像导入超时），
/// 交点为两条无限长直线的解析交点，夹角取 `atan2` 差并归一，绝对距离按帮助页定义取四个端点到
/// 对线垂距的平均，不声称与原生逐位一致。
/// 物理坐标系：原厂仅在「CalibMatrix 存在且 ChooseCoordinate=="2"」时输出物理坐标
/// （`0x180016b20:187-206` 变换两条线端点、:410 变换交点，线角度/夹角/绝对距离保持像素量）；
/// 本实现同口径，矩阵语义见 <see cref="MeasureCalib"/>。
/// 绘制方式（SourceSelect=1）需要卡尺查找与拟合链，未迁移，直接抛 NotSupportedException。
/// </summary>
public static class L2LMeasureAlgorithm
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

	/// <summary>角度标识点的端点距离平方阈值：100px 对应 10000（原厂 `0x180016b20` 的比较常量）。</summary>
	private const double AnglePointFarDistanceSquared = 10000.0;

	public static L2LMeasureOutcome Run(L2LMeasureLine line1, L2LMeasureLine line2, L2LMeasureOptions options, MeasureCalib calib = null)
	{
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}
		if (options.ChooseCoordinate == CoordinateSpec && calib == null)
		{
			throw new NotSupportedException("线线测量坐标系选择=特定坐标系需要已连接且合法的 CalibMatrix；当前无标定矩阵");
		}
		if (options.ChooseCoordinate != CoordinateImage && options.ChooseCoordinate != CoordinateSpec)
		{
			throw new NotSupportedException($"线线测量坐标系取值 {options.ChooseCoordinate} 不受支持（1=图像坐标系、2=物理坐标系）");
		}
		if (options.OutputAngleRange != AngleRangeSegment && options.OutputAngleRange != AngleRangeLinear)
		{
			throw new NotSupportedException($"线线测量角度范围取值 {options.OutputAngleRange} 不受支持（0=分段、1=线性）");
		}

		double d1x = line1.EndX - line1.StartX;
		double d1y = line1.EndY - line1.StartY;
		double d2x = line2.EndX - line2.StartX;
		double d2y = line2.EndY - line2.StartY;
		double length1 = Math.Sqrt(d1x * d1x + d1y * d1y);
		double length2 = Math.Sqrt(d2x * d2x + d2y * d2y);
		if (length1 <= 0.0)
		{
			throw new InvalidOperationException("线线测量输入直线 1 起点与终点重合，交点与距离无定义（原厂 0x1800161c0 先用两点建线段实例）");
		}
		if (length2 <= 0.0)
		{
			throw new InvalidOperationException("线线测量输入直线 2 起点与终点重合，交点与距离无定义（原厂 0x1800161c0 先用两点建线段实例）");
		}

		double denominator = d1x * d2y - d1y * d2x;
		if (denominator == 0.0)
		{
			throw new InvalidOperationException("线线测量两条输入直线平行，交点无定义");
		}

		double offsetX = line2.StartX - line1.StartX;
		double offsetY = line2.StartY - line1.StartY;
		double t = (offsetX * d2y - offsetY * d2x) / denominator;
		double interX = line1.StartX + t * d1x;
		double interY = line1.StartY + t * d1y;

		float line1Angle = (float)(Math.Atan2(d1y, d1x) * 180.0 / Math.PI);
		float line2Angle = (float)(Math.Atan2(d2y, d2x) * 180.0 / Math.PI);

		double rawAngle = NormalizeLinear((double)line2Angle - (double)line1Angle);
		double angle = options.OutputAngleRange == AngleRangeLinear ? rawAngle : NormalizeSegment(rawAngle);

		double absDist = (PerpendicularDistance(line2.StartX, line2.StartY, line1, d1x, d1y, length1)
			+ PerpendicularDistance(line2.EndX, line2.EndY, line1, d1x, d1y, length1)
			+ PerpendicularDistance(line1.StartX, line1.StartY, line2, d2x, d2y, length2)
			+ PerpendicularDistance(line1.EndX, line1.EndY, line2, d2x, d2y, length2)) / 4.0;

		L2LMeasureOutcome outcome = new L2LMeasureOutcome
		{
			InterX = (float)interX,
			InterY = (float)interY,
			Line1Angle = line1Angle,
			Line2Angle = line2Angle,
			Angle = (float)angle,
			AbsDist = (float)absDist
		};

		// 原厂 LimitJudge（0x1800167e0）在 ProcessOutput 变换之前执行，判据吃像素量。
		outcome.Status = Judge(outcome, options);

		if (calib == null)
		{
			if (ShouldPublishAnglePoints(line1, line2, line1Angle, line2Angle, outcome.Angle, outcome.InterX, outcome.InterY))
			{
				FillAnglePoints(line1, line2, line1Angle, line2Angle, (double)outcome.InterX, (double)outcome.InterY, outcome.AnglePoints);
				outcome.HasAnglePoints = true;
			}
		}
		else
		{
			// 原厂 0x180016b20:202-205 先把两条线的四个端点就地 CalibTrans，:410 再变换交点；
			// :476 的退化判断与 :560-640 的角度标识点都用变换后的点，线角度仍是像素角度（+0x50/+0x64 未变换）。
			L2LMeasureLine physicalLine1 = TransformLine(line1, calib);
			L2LMeasureLine physicalLine2 = TransformLine(line2, calib);
			double physicalInterX = interX;
			double physicalInterY = interY;
			calib.Apply(ref physicalInterX, ref physicalInterY);
			outcome.InterX = (float)physicalInterX;
			outcome.InterY = (float)physicalInterY;
			outcome.HasAnglePoints = ShouldPublishAnglePoints(
				physicalLine1, physicalLine2, line1Angle, line2Angle, outcome.Angle, outcome.InterX, outcome.InterY);
			if (outcome.HasAnglePoints)
			{
				FillAnglePoints(physicalLine1, physicalLine2, line1Angle, line2Angle, physicalInterX, physicalInterY, outcome.AnglePoints);
			}
			outcome.CalibMatrixValues = calib.ToArray();
		}

		return outcome;
	}

	/// <summary>按标定矩阵变换线段两个端点（原厂 CalibTrans 只换点坐标，线段角度不参与）。</summary>
	public static L2LMeasureLine TransformLine(L2LMeasureLine line, MeasureCalib calib)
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
	/// 线性角度归一化到 (-180,180]：先 `%360` 再折返（以 0 为起点的有号夹角）。
	/// </summary>
	public static double NormalizeLinear(double angle)
	{
		double result = angle % 360.0;
		if (result > 180.0)
		{
			return result - 360.0;
		}
		if (result <= -180.0)
		{
			return result + 360.0;
		}
		return result;
	}

	/// <summary>
	/// 分段角度归一化（原厂 `MVDL2LMeasureCpp.dll` FUN_180001d90）：`d=fmod(angle,180)`，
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
	/// 4 组判据（原厂 0x1800167e0 的顺序 InterX→InterY→Angle→AbsDist）：
	/// 任一使能项越界返回 0，全部通过返回 1；全部为浮点比较，带 ±1.1920929e-07 容差。
	/// </summary>
	public static int Judge(L2LMeasureOutcome outcome, L2LMeasureOptions options)
	{
		if (options.InterXLimitEnable && OutsideFloat(outcome.InterX, options.InterXLimitLow, options.InterXLimitHigh))
		{
			return 0;
		}
		if (options.InterYLimitEnable && OutsideFloat(outcome.InterY, options.InterYLimitLow, options.InterYLimitHigh))
		{
			return 0;
		}
		if (options.AngleLimitEnable && OutsideFloat(outcome.Angle, options.AngleLimitLow, options.AngleLimitHigh))
		{
			return 0;
		}
		if (options.DistLimitEnable && OutsideFloat(outcome.AbsDist, options.DistLimitLow, options.DistLimitHigh))
		{
			return 0;
		}
		return 1;
	}

	/// <summary>
	/// 原厂 `0x180016b20` 在四个退化条件下提前返回、不写角度标识点：
	/// 夹角≈0 且交点≈原点；两条直线四个坐标两两相同（同一条线）；夹角差≈0（平行同向）；
	/// 夹角差≈180（平行反向）。0.005 / 1.1920929e-07 / 0.0001 均为原厂常量。
	/// </summary>
	private static bool ShouldPublishAnglePoints(L2LMeasureLine line1, L2LMeasureLine line2, float line1Angle, float line2Angle, float angle, float interX, float interY)
	{
		if (Math.Abs(angle) < 0.005 && Math.Abs(interX) < FloatEpsilon && Math.Abs(interY) < FloatEpsilon)
		{
			return false;
		}
		if (Math.Abs(line1.StartX - line2.StartX) < FloatEpsilon
			&& Math.Abs(line1.StartY - line2.StartY) < FloatEpsilon
			&& Math.Abs(line1.EndX - line2.EndX) < FloatEpsilon
			&& Math.Abs(line1.EndY - line2.EndY) < FloatEpsilon)
		{
			return false;
		}
		double angleDelta = Math.Abs((double)line1Angle - (double)line2Angle);
		if (angleDelta < 0.0001)
		{
			return false;
		}
		if (Math.Abs(angleDelta - 180.0) < 0.0001)
		{
			return false;
		}
		return true;
	}

	/// <summary>
	/// 按原厂 `0x180016b20` 的选点规则填 5 个角度标识点：
	/// 点 3 恒为交点；点 1/2 取直线 1 上的「端点或交点」，点 4/5 同样取直线 2 上的两个点。
	/// 分支顺序与比较方向（线 1 用 `&lt;`/`max&lt;ix`、线 2 用 `min&lt;=ix`/`ix&lt;=max`）逐条对应原厂代码。
	/// </summary>
	private static void FillAnglePoints(L2LMeasureLine line1, L2LMeasureLine line2, float line1Angle, float line2Angle, double interX, double interY, L2LMeasurePoint[] points)
	{
		double sin1 = Math.Sin((double)line1Angle * Math.PI / 180.0);
		double cos1 = Math.Cos((double)line1Angle * Math.PI / 180.0);
		double sin2 = Math.Sin((double)line2Angle * Math.PI / 180.0);
		double cos2 = Math.Cos((double)line2Angle * Math.PI / 180.0);

		double point1X;
		double point1Y;
		double point2X;
		double point2Y;
		bool insideLine1 = false;
		double line1MinX = Math.Min(line1.EndX, line1.StartX);
		if (line1MinX <= interX)
		{
			double line1MaxX = Math.Max(line1.StartX, line1.EndX);
			insideLine1 = line1MaxX >= interX;
		}
		if (insideLine1)
		{
			double toEndSquared = Square(interX - line1.EndX) + Square(interY - line1.EndY);
			if (AnglePointFarDistanceSquared <= toEndSquared)
			{
				point1X = interX;
				point1Y = interY;
				point2X = interX + cos1 * 1.0;
				point2Y = interY + sin1 * 1.0;
			}
			else
			{
				point1X = line1.EndX;
				point1Y = line1.EndY;
				point2X = interX + cos1 * 100.0;
				point2Y = interY + sin1 * 100.0;
			}
		}
		else if (Math.Abs(interX - line1.EndX) <= Math.Abs(interX - line1.StartX))
		{
			point1X = line1.EndX;
			point1Y = line1.EndY;
			point2X = interX + cos1 * 100.0;
			point2Y = interY + sin1 * 100.0;
		}
		else
		{
			point1X = interX;
			point1Y = interY;
			point2X = line1.EndX;
			point2Y = line1.EndY;
		}

		double point4X;
		double point4Y;
		double point5X;
		double point5Y;
		bool insideLine2 = false;
		double line2MinX = Math.Min(line2.EndX, line2.StartX);
		if (line2MinX <= interX)
		{
			double line2MaxX = Math.Max(line2.StartX, line2.EndX);
			insideLine2 = interX <= line2MaxX;
		}
		if (insideLine2)
		{
			double toEndSquared = Square(interX - line2.EndX) + Square(interY - line2.EndY);
			if (AnglePointFarDistanceSquared <= toEndSquared)
			{
				point4X = interX;
				point4Y = interY;
				point5X = interX + cos2 * 1.0;
				point5Y = interY + sin2 * 1.0;
			}
			else
			{
				point4X = line2.EndX;
				point4Y = line2.EndY;
				point5X = interX + cos2 * 100.0;
				point5Y = interY + sin2 * 100.0;
			}
		}
		else if (Math.Abs(interX - line2.EndX) <= Math.Abs(interX - line2.StartX))
		{
			point4X = line2.EndX;
			point4Y = line2.EndY;
			point5X = interX + cos2 * 100.0;
			point5Y = interY + sin2 * 100.0;
		}
		else
		{
			point4X = interX;
			point4Y = interY;
			point5X = line2.EndX;
			point5Y = line2.EndY;
		}

		points[0] = new L2LMeasurePoint { X = (float)point1X, Y = (float)point1Y };
		points[1] = new L2LMeasurePoint { X = (float)point2X, Y = (float)point2Y };
		points[2] = new L2LMeasurePoint { X = (float)interX, Y = (float)interY };
		points[3] = new L2LMeasurePoint { X = (float)point4X, Y = (float)point4Y };
		points[4] = new L2LMeasurePoint { X = (float)point5X, Y = (float)point5Y };
	}

	/// <summary>点到无限长直线的垂直距离（绝对距离按帮助页取四个端点到对线的垂距）。</summary>
	private static double PerpendicularDistance(double x, double y, L2LMeasureLine line, double dx, double dy, double length)
	{
		double cross = dx * (y - line.StartY) - dy * (x - line.StartX);
		return Math.Abs(cross) / length;
	}

	private static double Square(double value)
	{
		return value * value;
	}

	private static bool OutsideFloat(double value, double low, double high)
	{
		return value < low - FloatEpsilon || value > high + FloatEpsilon;
	}
}
