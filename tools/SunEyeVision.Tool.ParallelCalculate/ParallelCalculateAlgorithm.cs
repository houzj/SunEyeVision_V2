using System;

namespace SunEyeVision.Tool.ParallelCalculate;

/// <summary>平行线计算用的二维点（float，与原厂点端口 PointX/PointY 口径一致）。</summary>
public sealed class ParallelCalculatePoint
{
	public ParallelCalculatePoint(float x, float y)
	{
		X = x;
		Y = y;
	}
	public float X { get; }
	public float Y { get; }
}

/// <summary>平行线计算用的直线（起点 + 终点，float）。</summary>
public sealed class ParallelCalculateLine
{
	public ParallelCalculateLine(float startX, float startY, float endX, float endY)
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

/// <summary>模块输入（原厂 `CIMVSParallelCalculateModu::_PARALLELCALCULATE_MODU_INPUT`）。</summary>
public sealed class ParallelCalculateInput
{
	/// <summary>方式选择：0=过直线外一点（PointLine），1=与直线相距一定距离（DistanceLine）。</summary>
	public int WayToChoose { get; set; }

	/// <summary>间距（原厂 this+0x18，float；仅方式 1 使用）。</summary>
	public float LineLength { get; set; }

	/// <summary>输入图像宽度（原厂 IN+0x04，取整型像素宽）。</summary>
	public int ImageWidth { get; set; }

	/// <summary>输入图像高度（原厂 IN+0x08，取整型像素高）。</summary>
	public int ImageHeight { get; set; }

	/// <summary>输入点（原厂 IN+0x40/0x44，元素数 IN+0x60；方式 0 必需）。</summary>
	public ParallelCalculatePoint Point { get; set; }

	/// <summary>输入直线（原厂 IN+0x48…0x54，元素数 IN+0x64；两种方式都必需）。</summary>
	public ParallelCalculateLine Line { get; set; }
}

/// <summary>模块输出（原厂 `CIMVSParallelCalculateModu::_PARALLELCALCULATE_MODU_OUTPUT`）。</summary>
public sealed class ParallelCalculateOutcome
{
	/// <summary>模块状态：1=成功，0=失败（原厂 ProcessAlg 写 this+0x10，ProcessOutput 先写 ModuStatus）。</summary>
	public int Status { get; set; }

	/// <summary>输入直线角度（度，原厂 OUT+0x1c）。</summary>
	public float InputLineAngle { get; set; }

	/// <summary>回填的输入直线（原厂 ProcessOutput 直写 IN+0x48…0x54）。</summary>
	public ParallelCalculateLine MeasureLine { get; set; }

	/// <summary>回填的输入点（原厂 ProcessOutput 直写 IN+0x40/0x44，仅方式 0 写出）。</summary>
	public ParallelCalculatePoint MeasurePoint { get; set; }

	/// <summary>方式 0 的平行线（原厂 OUT+0x0c…0x18）。</summary>
	public ParallelCalculateLine ParallelLine { get; set; }

	/// <summary>方式 1 的平行线 1（原厂 OUT+0x28…0x34）。</summary>
	public ParallelCalculateLine ParallelLine1 { get; set; }

	/// <summary>方式 1 的平行线 2（原厂 OUT+0x38…0x44）。</summary>
	public ParallelCalculateLine ParallelLine2 { get; set; }
}

/// <summary>
/// 平行线计算（原厂 Location/IMVSParallelCalculateModu，
/// PE SHA256 ca04013070d9aadcefb6e8fa7d2d69b4e0e09b21623df8a18352ec638bca9b27）。
///
/// 取证（Ghidra 12.1.4 伪代码见 artifacts/decomp/parallel/native/）：
///   Process 0x18000b4e0 → GetProcessInput 0x18000a7e0 → ProcessAlg 0x18000b7c0 → ProcessOutput 0x18000ba40
///   CalP2PAngle2 0x1800096e0、PointInLine 0x18000b460、
///   CreateParallelLineByAngleAndPoint 0x180009860、CreateParallelLineByLineAndDis 0x1800099f0。
///
/// 角度口径（CalP2PAngle2）：
///   两端点重合 → 0xE0000001；
///   dx==0 → dy&lt;=0 取 -90，否则 +90；
///   其余 → (float)(((float)atan2(dy,dx) * 180.0) / 3.1415925)。
/// 原件 π 常量取证：0x1800117d8 = double 3.1415925（字节 4ad8124dfb210940）。
///
/// 方式 0（过直线外一点）：点落在输入直线上（PointInLine 精确比值相等）直接返回 0xE0000001，
/// 不构造平行线；否则 CreateParallelLineByAngleAndPoint 以输入点为锚、按输入直线角度铺满画面。
/// 方式 1（与直线相距一定距离）：LineLength&lt;0 → 0xE0000001；
/// CreateParallelLineByLineAndDis 以输入直线为基准上下偏移 Length*Sqrt(slope²+1)。
/// 两个构造函数都把 |slope| 上限钳到 1e6（原件钳位不保号，按原样保留）。
/// </summary>
public static class ParallelCalculateAlgorithm
{
	/// <summary>方式：过直线外一点（原厂 WayToChooseEnum.PointLine）。</summary>
	public const int WayToChoosePointLine = 0;

	/// <summary>方式：与直线相距一定距离（原厂 WayToChooseEnum.DistanceLine）。</summary>
	public const int WayToChooseDistanceLine = 1;

	/// <summary>原件使用的 π 常量（double 3.1415925，0x1800117d8）。</summary>
	private const double Pi = 3.1415925;

	/// <summary>斜率上限（原件 1e+06 钳位）。</summary>
	private const float SlopeLimit = 1e6f;

	/// <summary>竖直判定阈值（原件 0.001）。</summary>
	private const double VerticalEpsilon = 0.001;

	/// <summary>
	/// 求输入直线角度（原厂 CalP2PAngle2 0x1800096e0 的逐行等价实现）。
	/// 两端点重合原件返回 0xE0000001，本方法直接报错。
	/// </summary>
	public static float CalLineAngle(ParallelCalculateLine line)
	{
		if (line == null)
		{
			throw new ArgumentNullException(nameof(line));
		}
		if (line.StartX == line.EndX && line.StartY == line.EndY)
		{
			throw new InvalidOperationException(
				"平行线计算输入直线两端点重合：原厂 CalP2PAngle2(0x1800096e0) 返回 0xE0000001");
		}
		float dx = line.EndX - line.StartX;
		float dy = line.EndY - line.StartY;
		if ((double)dx == 0.0)
		{
			return (double)dy <= 0.0 ? -90f : 90f;
		}
		float radians = (float)Math.Atan2((double)dy, (double)dx);
		return (float)(((double)radians * 180.0) / Pi);
	}

	/// <summary>
	/// 点是否落在输入直线上（原厂 PointInLine 0x18000b460 的逐行等价实现）。
	/// 原作用精确比值比较（不判线段内、用除法而非叉积），本方法原样保留。
	/// </summary>
	public static bool IsPointInLine(ParallelCalculatePoint point, ParallelCalculateLine line)
	{
		if (point == null)
		{
			throw new ArgumentNullException(nameof(point));
		}
		if (line == null)
		{
			throw new ArgumentNullException(nameof(line));
		}
		if (line.EndY == line.StartY)
		{
			return point.Y == line.EndY;
		}
		if (line.EndX == line.StartX)
		{
			return point.X == line.EndX;
		}
		return (point.Y - line.StartY) / (line.EndY - line.StartY)
			== (point.X - line.StartX) / (line.EndX - line.StartX);
	}

	/// <summary>
	/// 过直线外一点作平行线（原厂 CreateParallelLineByAngleAndPoint 0x180009860）。
	/// 以输入点为锚，按直线角度铺满整幅图像：竖直分支走 x∈[0,宽]，否则取 y=0 / y=高两个截点。
	/// </summary>
	public static ParallelCalculateLine CreateByAngleAndPoint(float pointX, float pointY, float angle, int imageWidth, int imageHeight)
	{
		float slope = MathF.Tan((float)(((double)angle / 180.0) * Pi));
		if ((double)1e6 <= (double)MathF.Abs(slope))
		{
			slope = SlopeLimit;
		}
		float intercept = pointY - slope * pointX;
		float width = imageWidth;
		float height = imageHeight;
		bool vertical = (double)MathF.Abs(angle) < VerticalEpsilon
			|| Math.Abs((double)MathF.Abs(angle) - 180.0) < VerticalEpsilon;
		if (vertical)
		{
			return new ParallelCalculateLine(0f, slope * 0f + intercept, width, width * slope + intercept);
		}
		float xAtZero = (float)((0.0 - (double)intercept) / (double)slope);
		if (xAtZero < 0f)
		{
			return new ParallelCalculateLine(0f, slope * 0f + intercept, width, width * slope + intercept);
		}
		float xAtHeight = (float)(((double)height - (double)intercept) / (double)slope);
		if (xAtZero <= width)
		{
			return new ParallelCalculateLine(xAtZero, 0f, xAtHeight, height);
		}
		return new ParallelCalculateLine(width, slope * width + intercept, 0f, 0f * slope + intercept);
	}

	/// <summary>
	/// 与输入直线相距一定距离作两条平行线（原厂 CreateParallelLineByLineAndDis 0x1800099f0）。
	/// LineLength&lt;0 原件返回 0xE0000001，本方法直接报错。
	/// </summary>
	public static (ParallelCalculateLine Line1, ParallelCalculateLine Line2) CreateByLineAndDistance(
		ParallelCalculateLine line, float angle, float lineLength, int imageWidth, int imageHeight)
	{
		if (line == null)
		{
			throw new ArgumentNullException(nameof(line));
		}
		if (lineLength < 0f)
		{
			throw new InvalidOperationException(
				$"平行线计算间距 {lineLength} 为负：原厂 CreateParallelLineByLineAndDis(0x1800099f0) 返回 0xE0000001");
		}
		float slope = MathF.Tan((float)(((double)angle / 180.0) * Pi));
		if ((double)1e6 <= (double)MathF.Abs(slope))
		{
			slope = SlopeLimit;
		}
		float intercept = line.StartY - slope * line.StartX;
		float norm = MathF.Sqrt((float)((double)(slope * slope) + 1.0));
		float offset = norm * lineLength;
		if (angle < -90f || 90f < angle)
		{
			offset = -offset;
		}
		float c1 = intercept + offset;
		float c2 = intercept - offset;
		float width = imageWidth;
		float height = imageHeight;
		if (MathF.Abs(angle) <= 45f || 135f <= MathF.Abs(angle))
		{
			return (
				new ParallelCalculateLine(0f, slope * 0f + c1, width, slope * width + c1),
				new ParallelCalculateLine(0f, slope * 0f + c2, width, slope * width + c2));
		}
		return (
			new ParallelCalculateLine(
				(float)((0.0 - (double)c1) / (double)slope), 0f,
				(float)(((double)height - (double)c1) / (double)slope), height),
			new ParallelCalculateLine(
				(float)((0.0 - (double)c2) / (double)slope), 0f,
				(float)(((double)height - (double)c2) / (double)slope), height));
	}

	/// <summary>
	/// 执行平行线计算（原厂 ProcessAlg 0x18000b7c0 的分派口径）：
	/// 先求输入直线角度；方式 0 先判点是否在线上，再以点为锚作线；方式 1 按间距作两条平行线。
	/// 输入缺失、方式非法、几何退化均直接报错，不静默降级。
	/// </summary>
	public static ParallelCalculateOutcome Run(ParallelCalculateInput input)
	{
		if (input == null)
		{
			throw new ArgumentNullException(nameof(input));
		}
		if (input.WayToChoose != WayToChoosePointLine && input.WayToChoose != WayToChooseDistanceLine)
		{
			throw new NotSupportedException(
				$"平行线计算方式 {input.WayToChoose} 不受支持（0=过直线外一点、1=与直线相距一定距离）；" +
				"原厂 SetParam(0x18000c5f0) 对 WayToChoose>1 返回 0xE0000007");
		}
		if (input.ImageWidth <= 0 || input.ImageHeight <= 0)
		{
			throw new InvalidOperationException(
				$"平行线计算输入图像尺寸非法：{input.ImageWidth}x{input.ImageHeight}");
		}
		if (input.Line == null)
		{
			throw new InvalidOperationException(
				"平行线计算缺少输入直线：原厂 GetProcessInput(0x18000a7e0) 读取 LinePoint* 失败即返回错误，Process(0x18000b4e0) 元素数不为 1 返回 0xE0000309");
		}

		float angle = CalLineAngle(input.Line);
		ParallelCalculateOutcome outcome = new ParallelCalculateOutcome
		{
			Status = 1,
			InputLineAngle = angle,
			MeasureLine = input.Line
		};

		if (input.WayToChoose == WayToChoosePointLine)
		{
			if (input.Point == null)
			{
				throw new InvalidOperationException(
					"平行线计算方式 0 缺少输入点：原厂 Process(0x18000b4e0) 在点或直线元素数不为 1 时返回 0xE0000309");
			}
			if (IsPointInLine(input.Point, input.Line))
			{
				throw new InvalidOperationException(
					"平行线计算输入点落在输入直线上：原厂 ProcessAlg(0x18000b7c0) 返回 0xE0000001");
			}
			outcome.MeasurePoint = input.Point;
			outcome.ParallelLine = CreateByAngleAndPoint(
				input.Point.X, input.Point.Y, angle, input.ImageWidth, input.ImageHeight);
			return outcome;
		}

		(ParallelCalculateLine line1, ParallelCalculateLine line2) = CreateByLineAndDistance(
			input.Line, angle, input.LineLength, input.ImageWidth, input.ImageHeight);
		outcome.ParallelLine1 = line1;
		outcome.ParallelLine2 = line2;
		return outcome;
	}
}
