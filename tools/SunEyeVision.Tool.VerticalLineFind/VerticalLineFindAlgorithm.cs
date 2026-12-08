using System;

namespace SunEyeVision.Tool.VerticalLineFind;

/// <summary>垂线查找用的二维点（float）。</summary>
public sealed class VerticalLineFindPoint
{
	public VerticalLineFindPoint(float x, float y)
	{
		X = x;
		Y = y;
	}
	public float X { get; }
	public float Y { get; }
}

/// <summary>垂线查找用的直线（起点 + 终点，float）。</summary>
public sealed class VerticalLineFindLine
{
	public VerticalLineFindLine(float startX, float startY, float endX, float endY)
	{
		StartX = startX;
		StartY = startY;
		EndX = endX;
		EndY = endY;
	}
	public float StartX { get; }
	public float StartY { get; }
	public float EndX { get; }
	public float EndY { get; }
}

/// <summary>模块输入（原厂 `CIMVSVerticalLineFindModu::_VERTICALLINE_MODU_INPUT`）。</summary>
public sealed class VerticalLineFindInput
{
	/// <summary>垂线类型：0=过点垂线（VerticalLinePoint），1=中垂线（VerticalLineMedian）。</summary>
	public int Type { get; set; }

	/// <summary>输入图像宽度（原厂 IN+0x04）。</summary>
	public int ImageWidth { get; set; }

	/// <summary>输入图像高度（原厂 IN+0x08）。</summary>
	public int ImageHeight { get; set; }

	/// <summary>输入点（原厂 IN+0x40/0x44，元素数 IN+0x60；仅方式 0 读取）。</summary>
	public VerticalLineFindPoint Point { get; set; }

	/// <summary>输入直线（原厂 IN+0x48…0x54，元素数 IN+0x64；两种方式都必需）。</summary>
	public VerticalLineFindLine Line { get; set; }
}

/// <summary>模块输出（原厂 `CIMVSVerticalLineFindModu::_VERTICALLINE_MODU_OUTPUT`）。</summary>
public sealed class VerticalLineFindOutcome
{
	/// <summary>模块状态：1=成功，0=失败（原厂 ProcessAlg 写 this+0x10）。</summary>
	public int Status { get; set; }

	/// <summary>输入直线角度（度，原厂 OUT+0x1c）。</summary>
	public float InputLineAngle { get; set; }

	/// <summary>输出（垂线）角度（度，原厂 OUT+0x20）。</summary>
	public float OutputLineAngle { get; set; }

	/// <summary>回填的输入直线（原厂 ProcessOutput 直写 IN+0x48…0x54）。</summary>
	public VerticalLineFindLine MeasureLine { get; set; }

	/// <summary>回填的输入点（原厂 ProcessOutput 直写 IN+0x40/0x44，仅方式 0 写出）。</summary>
	public VerticalLineFindPoint MeasurePoint { get; set; }

	/// <summary>垂足点（原厂 OUT+0x2c/0x30；方式 0 为交点，方式 1 为输入直线中点）。</summary>
	public VerticalLineFindPoint FootPoint { get; set; }

	/// <summary>垂线（原厂 OUT+0x0c…0x18）。</summary>
	public VerticalLineFindLine VerticalLine { get; set; }
}

/// <summary>
/// 垂线查找（原厂 Location/IMVSVerticalLineFindModu，
/// PE SHA256 42f1994a0373c46f11cbf277857f54d8321c0be0e3101fe61f9d30ea7eb0cd73）。
///
/// 取证（Ghidra 12.1.4 伪代码 + 汇编双读，见 artifacts/decomp/vertical/native/NOTES.md）：
///   Process 0x18000b5b0 → GetProcessInput 0x18000a7c0 → ProcessAlg 0x18000b880 → ProcessOutput 0x18000bb00
///   CalP2PAngle2 0x1800096e0、PointInLine 0x18000b440、
///   CreateVerticalLineByAngleAndPoint 0x180009790、CreateVerticalLineByLineAndDis 0x1800099f0。
///
/// 角度口径（CalP2PAngle2，本模块两份实现与平行线模块一致）：
///   两端点重合 → 0xE0000001；dx==0 → dy&lt;=0 取 -90 否则 +90；
///   其余 (float)(((float)atan2(dy,dx)*180.0)/3.1415925)。
/// 本模块的 PointInLine 与平行线模块**不同**：带包围盒与 0.01 容差，判定"点在线段上"，
/// 命中返回 0xE0000001（汇编核对为 float 运算 + double 0.01 比较）。
/// 方式 0（过点垂线）：以输入点为起点、到输入直线的垂足为终点；输入线近乎竖直时
/// 垂足取 (线中点x, 点y)，输出角度由 (点 → (中点x,点y)) 重算。
/// 方式 1（中垂线）：过输入直线中点、垂直于输入直线的线，按画面边界截断；
/// Foot Point 端口回写的是输入直线中点（不是垂足）。
/// </summary>
public static class VerticalLineFindAlgorithm
{
	/// <summary>类型：过点垂线（原厂 TypeEnum.VerticalLinePoint）。</summary>
	public const int TypePoint = 0;

	/// <summary>类型：中垂线（原厂 TypeEnum.VerticalLineMedian）。</summary>
	public const int TypeMedian = 1;

	/// <summary>原件使用的 π 常量（double 3.1415925，0x1800115a0）。</summary>
	private const double Pi = 3.1415925;

	/// <summary>斜率下限（原件 |slope| &lt;= 1e-06 时置 1e-05f，且不保号）。</summary>
	private const float SlopeFloor = 1e-05f;

	/// <summary>竖直线判定阈值：|startX - endX| &lt; 0.0001 视为竖直（0x180011584 = 1e-04f）。</summary>
	private const float VerticalDistance = 0.0001f;

	/// <summary>点在线段上的距离容差（原件 0.01）。</summary>
	private const double PointOnSegmentTolerance = 0.01;

	/// <summary>
	/// 求直线角度（原厂 CalP2PAngle2 0x1800096e0）。两端点重合原件返回 0xE0000001，本方法直接报错。
	/// </summary>
	public static float CalLineAngle(VerticalLineFindLine line)
	{
		if (line == null)
		{
			throw new ArgumentNullException(nameof(line));
		}
		return CalLineAngle(line.StartX, line.StartY, line.EndX, line.EndY);
	}

	/// <summary>求两点连线角度（原厂 CalP2PAngle2）。两点重合原件返回 0xE0000001，本方法直接报错。</summary>
	public static float CalLineAngle(float startX, float startY, float endX, float endY)
	{
		if (startX == endX && startY == endY)
		{
			throw new InvalidOperationException(
				"垂线查找角度计算的两点重合：原厂 CalP2PAngle2(0x1800096e0) 返回 0xE0000001");
		}
		float dx = endX - startX;
		float dy = endY - startY;
		if ((double)dx == 0.0)
		{
			return (double)dy <= 0.0 ? -90f : 90f;
		}
		float radians = (float)Math.Atan2((double)dy, (double)dx);
		return (float)(((double)radians * 180.0) / Pi);
	}

	/// <summary>
	/// 点是否落在输入直线（线段）上（原厂 PointInLine 0x18000b440）：
	/// 叉积 |(px-sx)*(ey-sy) - (py-sy)*(ex-sx)| &lt; 0.01 且点落在包围盒 ±0.01 内。
	/// 原作用未归一化叉积，容差随线段长度缩放；本方法原样保留。
	/// </summary>
	public static bool IsPointOnSegment(VerticalLineFindPoint point, VerticalLineFindLine line)
	{
		if (point == null)
		{
			throw new ArgumentNullException(nameof(point));
		}
		if (line == null)
		{
			throw new ArgumentNullException(nameof(line));
		}
		float cross0 = (point.Y - line.StartY) * (line.EndX - line.StartX);
		float cross = (point.X - line.StartX) * (line.EndY - line.StartY) - cross0;
		float minX = MathF.Min(line.StartX, line.EndX);
		float maxX = MathF.Max(line.StartX, line.EndX);
		float minY = MathF.Min(line.StartY, line.EndY);
		float maxY = MathF.Max(line.StartY, line.EndY);
		bool insideX = (double)point.X >= (double)minX - PointOnSegmentTolerance
			&& (double)point.X <= (double)maxX + PointOnSegmentTolerance;
		bool insideY = (double)point.Y >= (double)minY - PointOnSegmentTolerance
			&& (double)point.Y <= (double)maxY + PointOnSegmentTolerance;
		return insideX && insideY
			&& (double)MathF.Abs(cross) < PointOnSegmentTolerance;
	}

	/// <summary>
	/// 方式 0：过输入点作输入直线的垂线（原厂 CreateVerticalLineByAngleAndPoint 0x180009790）。
	/// 注意原件退化判定的比较配对是 <c>startX == startY &amp;&amp; endX == endY</c>（汇编确认），
	/// 不是"两端点重合"；本方法原样保留该行为。
	/// </summary>
	public static (VerticalLineFindLine Line, float OutputAngle, VerticalLineFindPoint FootPoint) CreateByPoint(
		float pointX, float pointY, VerticalLineFindLine line, float inputAngle)
	{
		if (line == null)
		{
			throw new ArgumentNullException(nameof(line));
		}
		if (line.StartX == line.StartY && line.EndX == line.EndY)
		{
			throw new InvalidOperationException(
				"垂线查找输入直线命中原件退化判定（startX==startY 且 endX==endY）：" +
				"原厂 CreateVerticalLineByAngleAndPoint(0x180009790) 返回 0xE0000001");
		}

		float footX;
		float footY;
		float outputAngle;
		float perpendicularSlope;
		float perpendicularIntercept;
		if (MathF.Abs(line.StartX - line.EndX) >= VerticalDistance)
		{
			float slope = MathF.Tan((float)(((double)inputAngle / 180.0) * Pi));
			if ((double)MathF.Abs(slope) <= 1e-06)
			{
				slope = SlopeFloor;
			}
			perpendicularSlope = -1f / slope;
			perpendicularIntercept = pointY - perpendicularSlope * pointX;
			outputAngle = (float)(((double)MathF.Atan(perpendicularSlope) * 180.0) / Pi);
			float startOnLine = line.StartY - slope * line.StartX;
			footX = (startOnLine - perpendicularIntercept) / (perpendicularSlope - slope);
			footY = footX * slope + line.StartY - slope * line.StartX;
		}
		else
		{
			float midX = (line.StartX + line.EndX) * 0.5f;
			// 原件调用后不检查返回值：两点重合（此处仅 pointX==midX 时可能成立，dy 恒为 0）时输出角保持初值 0。
			outputAngle = 0f;
			if (pointX != midX)
			{
				outputAngle = CalLineAngle(pointX, pointY, midX, pointY);
			}
			perpendicularSlope = 0f;
			perpendicularIntercept = pointY;
			footX = midX;
			footY = pointY;
		}

		return (
			new VerticalLineFindLine(pointX, pointY, footX, footY),
			outputAngle,
			new VerticalLineFindPoint(footX, footY));
	}

	/// <summary>
	/// 方式 1：作输入直线的中垂线（原厂 CreateVerticalLineByLineAndDis 0x1800099f0），
	/// 过直线中点并按图像边界截断；Foot Point 回写中点为原厂行为。
	/// </summary>
	public static (VerticalLineFindLine Line, float OutputAngle, VerticalLineFindPoint FootPoint) CreateByMedian(
		VerticalLineFindLine line, float inputAngle, int imageWidth, int imageHeight)
	{
		if (line == null)
		{
			throw new ArgumentNullException(nameof(line));
		}
		float midX = (line.StartX + line.EndX) * 0.5f;
		float midY = (line.StartY + line.EndY) * 0.5f;
		float slope = MathF.Tan((float)(((double)inputAngle / 180.0) * Pi));
		if ((double)MathF.Abs(slope) <= 1e-06)
		{
			slope = SlopeFloor;
		}
		float perpendicularSlope = -1f / slope;
		float outputAngle = (float)(((double)MathF.Atan(perpendicularSlope) * 180.0) / Pi);

		float width = imageWidth;
		float height = imageHeight;
		float x0;
		float y0;
		float x1;
		float y1;
		bool spansX = (double)MathF.Abs(outputAngle) < 0.001
			|| Math.Abs((double)MathF.Abs(inputAngle) - 180.0) < 0.001;
		if (spansX)
		{
			x0 = 0f;
			y0 = (0f - midX) * perpendicularSlope + midY;
			x1 = width;
			y1 = (width - midX) * perpendicularSlope + midY;
		}
		else
		{
			x0 = (0f - midY) / perpendicularSlope + midX;
			x1 = (height - midY) / perpendicularSlope + midX;
			if (x0 <= 0f)
			{
				x0 = 0f;
				y0 = (0f - midX) * perpendicularSlope + midY;
				x1 = width;
				y1 = (width - midX) * perpendicularSlope + midY;
			}
			else if (x0 <= width)
			{
				y0 = 0f;
				y1 = height;
			}
			else
			{
				x0 = width;
				y0 = (width - midX) * perpendicularSlope + midY;
				x1 = 0f;
				y1 = (0f - midX) * perpendicularSlope + midY;
			}
		}

		return (
			new VerticalLineFindLine(x0, y0, x1, y1),
			outputAngle,
			new VerticalLineFindPoint(midX, midY));
	}

	/// <summary>
	/// 执行垂线查找（原厂 ProcessAlg 0x18000b880 的分派口径）：
	/// 先求输入直线角度；方式 0 先判点是否在线段上，再作过点垂线；方式 1 作中垂线。
	/// 输入缺失、类型非法、几何退化均直接报错，不静默降级。
	/// </summary>
	public static VerticalLineFindOutcome Run(VerticalLineFindInput input)
	{
		if (input == null)
		{
			throw new ArgumentNullException(nameof(input));
		}
		if (input.Type != TypePoint && input.Type != TypeMedian)
		{
			throw new NotSupportedException(
				$"垂线查找类型 {input.Type} 不受支持（0=过点垂线、1=中垂线）");
		}
		if (input.ImageWidth <= 0 || input.ImageHeight <= 0)
		{
			throw new InvalidOperationException(
				$"垂线查找输入图像尺寸非法：{input.ImageWidth}x{input.ImageHeight}");
		}
		if (input.Line == null)
		{
			throw new InvalidOperationException(
				"垂线查找缺少输入直线：原厂 GetProcessInput(0x18000a7c0) 读取 LinePoint* 失败即返回错误，" +
				"Process(0x18000b5b0) 元素数不为 1 返回 0xE0000309");
		}

		float inputAngle = CalLineAngle(input.Line);
		VerticalLineFindOutcome outcome = new VerticalLineFindOutcome
		{
			Status = 1,
			InputLineAngle = inputAngle,
			MeasureLine = input.Line
		};

		if (input.Type == TypePoint)
		{
			if (input.Point == null)
			{
				throw new InvalidOperationException(
					"垂线查找方式 0 缺少输入点：原厂 Process(0x18000b5b0) 在点或直线元素数不为 1 时返回 0xE0000309");
			}
			if (IsPointOnSegment(input.Point, input.Line))
			{
				throw new InvalidOperationException(
					"垂线查找输入点落在输入线段上：原厂 ProcessAlg(0x18000b880) 返回 0xE0000001");
			}
			(VerticalLineFindLine vertical, float outputAngle, VerticalLineFindPoint foot) =
				CreateByPoint(input.Point.X, input.Point.Y, input.Line, inputAngle);
			outcome.MeasurePoint = input.Point;
			outcome.VerticalLine = vertical;
			outcome.OutputLineAngle = outputAngle;
			outcome.FootPoint = foot;
			return outcome;
		}

		(VerticalLineFindLine median, float medianAngle, VerticalLineFindPoint midpoint) =
			CreateByMedian(input.Line, inputAngle, input.ImageWidth, input.ImageHeight);
		outcome.VerticalLine = median;
		outcome.OutputLineAngle = medianAngle;
		outcome.FootPoint = midpoint;
		return outcome;
	}
}
