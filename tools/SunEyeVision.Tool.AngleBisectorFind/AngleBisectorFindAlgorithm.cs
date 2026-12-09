using System;

namespace SunEyeVision.Tool.AngleBisectorFind;

/// <summary>角平分线查找用的二维点（float，像素坐标 X=列、Y=行）。</summary>
public sealed class AngleBisectorFindPoint
{
	public AngleBisectorFindPoint(float x, float y)
	{
		X = x;
		Y = y;
	}

	public float X { get; }

	public float Y { get; }
}

/// <summary>角平分线查找用的直线段（起点 + 终点）。</summary>
public sealed class AngleBisectorFindLine
{
	public AngleBisectorFindLine(float startX, float startY, float endX, float endY)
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

/// <summary>模块输入（原厂 <c>IMVSAngleBisectorFindModuCs.AngleBisectorFindParam</c> 的两条直线输入 + 输入图像）。</summary>
public sealed class AngleBisectorFindInput
{
	/// <summary>输入图像宽度（单位：像素）。原厂输入项含图像四元组 InImage/Width/Height/PixelFormat。</summary>
	public int ImageWidth { get; set; }

	/// <summary>输入图像高度（单位：像素）。</summary>
	public int ImageHeight { get; set; }

	/// <summary>输入直线 1（原厂 InputItem(INPUT_TYPE_LINE, Line1PointStartX/Y, Line1PointEndX/Y)）。</summary>
	public AngleBisectorFindLine Line1 { get; set; }

	/// <summary>输入直线 2（原厂 InputItem(INPUT_TYPE_LINE, Line2PointStartX/Y, Line2PointEndX/Y)）。</summary>
	public AngleBisectorFindLine Line2 { get; set; }
}

/// <summary>模块输出（原厂 <c>IMVSAngleBisectorFindModuCs.AngleBisectorFindResult</c> 的字段顺序）。</summary>
public sealed class AngleBisectorFindOutcome
{
	/// <summary>模块状态：1=成功，0=失败（原厂 ModuStatus 端口）。</summary>
	public int Status { get; set; }

	/// <summary>测量直线 1（原厂 MeasureLine1，回填输入直线 1）。</summary>
	public AngleBisectorFindLine MeasureLine1 { get; set; }

	/// <summary>输入直线 1 角度（度，原厂 InputLine1Angle）。</summary>
	public float InputLine1Angle { get; set; }

	/// <summary>测量直线 2（原厂 MeasureLine2，回填输入直线 2）。</summary>
	public AngleBisectorFindLine MeasureLine2 { get; set; }

	/// <summary>输入直线 2 角度（度，原厂 InputLine2Angle）。</summary>
	public float InputLine2Angle { get; set; }

	/// <summary>两直线交点（原厂 Intersection / L2LPointInterX/Y）。</summary>
	public AngleBisectorFindPoint Intersection { get; set; }

	/// <summary>两直线夹角（度，原厂 L2LAngle）。</summary>
	public float L2LAngle { get; set; }

	/// <summary>角平分线（原厂 AngleBisector，按图像边界截断）。</summary>
	public AngleBisectorFindLine Bisector { get; set; }

	/// <summary>夹角标识点 1（原厂 ShowAnglePoint1，Display.xml 映射 StartLine1 起点）。</summary>
	public AngleBisectorFindPoint ShowAnglePoint1 { get; set; }

	/// <summary>夹角标识点 2（原厂 ShowAnglePoint2，Display.xml 映射 StartLine1 终点）。</summary>
	public AngleBisectorFindPoint ShowAnglePoint2 { get; set; }

	/// <summary>夹角标识点 3（原厂 ShowAnglePoint3，Display.xml 映射 LineAngle 的 Intersection）。</summary>
	public AngleBisectorFindPoint ShowAnglePoint3 { get; set; }

	/// <summary>夹角标识点 4（原厂 ShowAnglePoint4，Display.xml 映射 StartLine2 起点）。</summary>
	public AngleBisectorFindPoint ShowAnglePoint4 { get; set; }

	/// <summary>夹角标识点 5（原厂 ShowAnglePoint5，Display.xml 映射 StartLine2 终点）。</summary>
	public AngleBisectorFindPoint ShowAnglePoint5 { get; set; }
}

/// <summary>
/// 角平分线查找（原厂 Location/IMVSAngleBisectorFindModu，PE SHA256 见报告）。
///
/// 托管反编译证据根：artifacts/decompile/Location-AngleBisectorFind/IMVSAngleBisectorFindModuCs/（ilspycmd 生成，下文行号均指该目录）。
/// 证据基线：
///   · 端口与参数：modules/Location/IMVSAngleBisectorFindModu/IMVSAngleBisectorFindModu.xml（Input/Output 分类）
///     与 …Algorithm.xml（空的 AlgorithmParamList，工具无参数）。
///   · 结果字段顺序：原厂托管参数/结果类反编译 AngleBisectorFindResult.cs:17-76（ModuStatus → MeasureLine1 →
///     InputLine1Angle → MeasureLine2 → InputLine2Angle → Intersection → L2LAngle → AngleBisector → ShowAnglePoint1..5）。
///   · 显示语义：IMVSAngleBisectorFindModuDisplay.xml 的 "Result Angle"（LineAngle）把 ShowAnglePoint1/2 映射为
///     StartLine1 起终点、ShowAnglePoint3 映射为 Intersection、ShowAnglePoint4/5 映射为 StartLine2 起终点。
///
/// 角度口径沿用同目录已交付几何工具（VerticalLineFindAlgorithm.CalLineAngle，同族 CalP2PAngle2）：
/// 图像坐标 Y 向下，atan2(dy,dx) 转度即顺时针为正；dx==0 时 dy&lt;=0 取 -90，否则 +90。
///
/// 未取证项（见交付报告）：
///   · ShowAnglePoint1..5 的具体取点规则（原始算法取点半径）无原生伪代码证据；本方取「交点 + 沿各输入直线
///     方向长度的固定比例」作为夹角弧的两个射线端点，仅用于 LineAngle 显示，不作为测量结果。
///   · 角平分线截断长度按图像边界，原始实现是否按图像边界未取证。
/// </summary>
public static class AngleBisectorFindAlgorithm
{
	/// <summary>原件使用的 π 常量（同族 CalP2PAngle2 的 double 3.1415925）。</summary>
	private const double Pi = 3.1415925;

	/// <summary>判定两直线平行的叉积分量下限（|u1 × u2| 小于该值视为平行，无唯一交点）。</summary>
	private const double ParallelEpsilon = 1e-9;

	/// <summary>夹角标识点射线长度相对两条输入直线较短者的比例（仅显示用，见类型注释未取证项）。</summary>
	private const double ShowAngleRadiusRatio = 0.5;

	/// <summary>夹角标识点射线长度下限 / 上限（像素）。</summary>
	private const double ShowAngleRadiusMin = 10.0;

	/// <summary>夹角标识点射线长度上限（像素）。</summary>
	private const double ShowAngleRadiusMax = 400.0;

	/// <summary>
	/// 求两点连线角度（同族 CalP2PAngle2 口径）。两点重合原件返回 0xE0000001，本方法直接报错。
	/// </summary>
	public static float CalLineAngle(float startX, float startY, float endX, float endY)
	{
		if (startX == endX && startY == endY)
		{
			throw new InvalidOperationException(
				"角平分线查找角度计算的两点重合：同族 CalP2PAngle2 返回 0xE0000001");
		}
		float dx = endX - startX;
		float dy = endY - startY;
		if (dx == 0f)
		{
			return dy <= 0f ? -90f : 90f;
		}
		return (float)((Math.Atan2(dy, dx) * 180.0) / Pi);
	}

	/// <summary>
	/// 两条无限直线的交点。平行（含重合）时报错：原厂无交点时不可能给出 Intersection/AngleBisector。
	/// </summary>
	public static AngleBisectorFindPoint Intersect(AngleBisectorFindLine line1, AngleBisectorFindLine line2)
	{
		if (line1 == null)
		{
			throw new ArgumentNullException(nameof(line1));
		}
		if (line2 == null)
		{
			throw new ArgumentNullException(nameof(line2));
		}
		double x1 = line1.StartX;
		double y1 = line1.StartY;
		double dx1 = (double)line1.EndX - line1.StartX;
		double dy1 = (double)line1.EndY - line1.StartY;
		double x2 = line2.StartX;
		double y2 = line2.StartY;
		double dx2 = (double)line2.EndX - line2.StartX;
		double dy2 = (double)line2.EndY - line2.StartY;
		double cross = dx1 * dy2 - dy1 * dx2;
		if (dx1 == 0 && dy1 == 0)
		{
			throw new InvalidOperationException("角平分线查找输入直线 1 长度为 0，无法求交点");
		}
		if (dx2 == 0 && dy2 == 0)
		{
			throw new InvalidOperationException("角平分线查找输入直线 2 长度为 0，无法求交点");
		}
		if (Math.Abs(cross) < ParallelEpsilon)
		{
			throw new InvalidOperationException(
				"角平分线查找两条输入直线平行或重合，无唯一交点（原厂无交点时 AngleBisector 无定义）");
		}
		double t = ((x2 - x1) * dy2 - (y2 - y1) * dx2) / cross;
		return new AngleBisectorFindPoint((float)(x1 + dx1 * t), (float)(y1 + dy1 * t));
	}

	/// <summary>
	/// 两个方向的夹角（度，0..180）：按各输入直线起点→终点方向求夹角，口径与 L2LAngle（原厂「夹角」）一致。
	/// </summary>
	public static float CalIncludedAngle(float dx1, float dy1, float dx2, float dy2)
	{
		double length1 = Math.Sqrt((double)dx1 * dx1 + (double)dy1 * dy1);
		double length2 = Math.Sqrt((double)dx2 * dx2 + (double)dy2 * dy2);
		if (length1 == 0 || length2 == 0)
		{
			throw new InvalidOperationException("角平分线查找输入直线长度为 0，无法求夹角");
		}
		double cos = (dx1 * dx2 + dy1 * dy2) / (length1 * length2);
		cos = Math.Clamp(cos, -1.0, 1.0);
		return (float)((Math.Acos(cos) * 180.0) / Pi);
	}

	/// <summary>把经过交点的平分线方向按图像矩形边界截断为一条线段。</summary>
	public static AngleBisectorFindLine ClipToImage(AngleBisectorFindPoint intersection, double directionX,
		double directionY, int imageWidth, int imageHeight)
	{
		if (!(imageWidth > 0) || !(imageHeight > 0))
		{
			throw new InvalidOperationException(
				$"角平分线查找输入图像尺寸非法：{imageWidth}x{imageHeight}（无法按图像边界截断角平分线）");
		}
		double length = Math.Sqrt(directionX * directionX + directionY * directionY);
		if (length == 0)
		{
			throw new InvalidOperationException("角平分线查找平分线方向长度为 0");
		}
		double unitX = directionX / length;
		double unitY = directionY / length;
		double forward = RayExit(intersection.X, intersection.Y, unitX, unitY, imageWidth, imageHeight);
		double backward = RayExit(intersection.X, intersection.Y, -unitX, -unitY, imageWidth, imageHeight);
		return new AngleBisectorFindLine(
			(float)(intersection.X - unitX * backward),
			(float)(intersection.Y - unitY * backward),
			(float)(intersection.X + unitX * forward),
			(float)(intersection.Y + unitY * forward));
	}

	/// <summary>从点沿方向走到图像矩形边界所需的参数长度 t（矩形为 [0,W]×[0,H]）。</summary>
	private static double RayExit(double originX, double originY, double directionX, double directionY,
		int imageWidth, int imageHeight)
	{
		double maxT = double.MaxValue;
		if (directionX > 1e-12)
		{
			maxT = Math.Min(maxT, (imageWidth - originX) / directionX);
		}
		else if (directionX < -1e-12)
		{
			maxT = Math.Min(maxT, (0.0 - originX) / directionX);
		}
		if (directionY > 1e-12)
		{
			maxT = Math.Min(maxT, (imageHeight - originY) / directionY);
		}
		else if (directionY < -1e-12)
		{
			maxT = Math.Min(maxT, (0.0 - originY) / directionY);
		}
		return maxT == double.MaxValue ? 0.0 : Math.Max(0.0, maxT);
	}

	/// <summary>
	/// 执行角平分线查找：两条输入直线 → 角度 → 交点 → 夹角 → 平分线（按图像边界截断）→ 显示标识点。
	/// 输入缺失、直线退化、两线平行均直接报错，不返回默认成功。
	/// </summary>
	public static AngleBisectorFindOutcome Run(AngleBisectorFindInput input)
	{
		if (input == null)
		{
			throw new ArgumentNullException(nameof(input));
		}
		if (input.Line1 == null)
		{
			throw new InvalidOperationException(
				"角平分线查找缺少输入直线 1（IMVSAngleBisectorFindModu.xml 的 Input Line 1）");
		}
		if (input.Line2 == null)
		{
			throw new InvalidOperationException(
				"角平分线查找缺少输入直线 2（IMVSAngleBisectorFindModu.xml 的 Input Line 2）");
		}

		float angle1 = CalLineAngle(input.Line1.StartX, input.Line1.StartY, input.Line1.EndX, input.Line1.EndY);
		float angle2 = CalLineAngle(input.Line2.StartX, input.Line2.StartY, input.Line2.EndX, input.Line2.EndY);
		AngleBisectorFindPoint intersection = Intersect(input.Line1, input.Line2);

		float dx1 = input.Line1.EndX - input.Line1.StartX;
		float dy1 = input.Line1.EndY - input.Line1.StartY;
		float dx2 = input.Line2.EndX - input.Line2.StartX;
		float dy2 = input.Line2.EndY - input.Line2.StartY;
		float included = CalIncludedAngle(dx1, dy1, dx2, dy2);

		double length1 = Math.Sqrt((double)dx1 * dx1 + (double)dy1 * dy1);
		double length2 = Math.Sqrt((double)dx2 * dx2 + (double)dy2 * dy2);
		double unit1X = dx1 / length1;
		double unit1Y = dy1 / length1;
		double unit2X = dx2 / length2;
		double unit2Y = dy2 / length2;

		// 平分线方向：两输入方向（起点→终点）的单位向量之和；和为零表示两方向相反（共线），无角可分。
		double bisectorX = unit1X + unit2X;
		double bisectorY = unit1Y + unit2Y;
		double bisectorLength = Math.Sqrt(bisectorX * bisectorX + bisectorY * bisectorY);
		if (bisectorLength < 1e-6)
		{
			throw new InvalidOperationException(
				"角平分线查找两条输入直线方向相反（共线），不存在唯一角平分线");
		}

		AngleBisectorFindLine bisector = ClipToImage(intersection, bisectorX, bisectorY,
			input.ImageWidth, input.ImageHeight);

		double showRadius = Math.Clamp(
			Math.Min(length1, length2) * ShowAngleRadiusRatio, ShowAngleRadiusMin, ShowAngleRadiusMax);

		return new AngleBisectorFindOutcome
		{
			Status = 1,
			MeasureLine1 = input.Line1,
			InputLine1Angle = angle1,
			MeasureLine2 = input.Line2,
			InputLine2Angle = angle2,
			Intersection = intersection,
			L2LAngle = included,
			Bisector = bisector,
			ShowAnglePoint1 = intersection,
			ShowAnglePoint2 = new AngleBisectorFindPoint(
				(float)(intersection.X + unit1X * showRadius),
				(float)(intersection.Y + unit1Y * showRadius)),
			ShowAnglePoint3 = intersection,
			ShowAnglePoint4 = intersection,
			ShowAnglePoint5 = new AngleBisectorFindPoint(
				(float)(intersection.X + unit2X * showRadius),
				(float)(intersection.Y + unit2Y * showRadius))
		};
	}
}
