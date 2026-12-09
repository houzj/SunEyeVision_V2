using System;
using System.Collections.Generic;
using SunEyeVision.Data;
using SunEyeVision.Tool.QuadrangleFind;
using Xunit;

namespace SunEyeVision.Tool.QuadrangleFind.Tests;

/// <summary>
/// 真实 HALCON 运行链自测（本机许可走硬件加密狗，运行时可用）。
///
/// 合成图（256×256 灰度，白底 255、目标黑 0）：
///   · 实心矩形 x∈[40,200]、y∈[70,170] —— 4 个检测区各压一条边，验证四角坐标、边长、直线角度、
///     临边夹角、对角线/中点线交点/中心点与状态；
///   · 30° 旋转正方形（边长 100）—— 验证检测区角度与四边形角度语义；
///   · 10px 粗的矩形框 —— 每条边在剖面里出现两条边缘，用「边缘类型」2=第一条 / 3=最后一条 验证候选选择
///     （四个检测区的剖面都朝外：第一条 = 内边、最后一条 = 外边）。
/// </summary>
public class QuadrangleFindHalconRuntimeTests
{
	private const int ImageSize = 256;

	[Fact]
	public void Run_SolidRectangle_FindsCornersSideLengthsAnglesAndStatus()
	{
		ImageData image = BuildRectangleImage();
		QuadrangleFindBox[] boxes =
		{
			new QuadrangleFindBox(120, 70, 160, 20, 0),
			new QuadrangleFindBox(200, 120, 20, 100, 0),
			new QuadrangleFindBox(120, 170, 160, 20, 0),
			new QuadrangleFindBox(40, 120, 20, 100, 0)
		};

		QuadrangleFindOutcome outcome = QuadrangleFindAlgorithm.Run(image, boxes, BaseOptions(3, 1));

		Assert.Equal(1, outcome.Status);
		foreach (QuadrangleFindLineResult line in outcome.Lines)
		{
			Assert.Equal(1, line.Status);
			Assert.Equal(20, line.Points.Count);
			Assert.Equal(20, line.PointStatus.Length);
			Assert.All(line.PointStatus, status => Assert.Equal(1, status));
			Assert.True(line.FitError < 0.5, $"拟合误差过大：{line.FitError}");
		}
		Assert.NotNull(outcome.Vertices);
		AssertPoint(200.5, 69.5, outcome.Vertices[0]);
		AssertPoint(200.5, 170.5, outcome.Vertices[1]);
		AssertPoint(39.5, 170.5, outcome.Vertices[2]);
		AssertPoint(39.5, 69.5, outcome.Vertices[3]);

		Assert.Equal(101d, Distance(outcome.Vertices[0], outcome.Vertices[1]), 0);
		Assert.Equal(161d, Distance(outcome.Vertices[1], outcome.Vertices[2]), 0);

		Assert.Equal(0d, AngleMod180(outcome.Lines[0].Angle), 0);
		Assert.Equal(90d, AngleMod180(outcome.Lines[1].Angle), 0);
		Assert.Equal(0d, AngleMod180(outcome.Lines[2].Angle), 0);
		Assert.Equal(90d, AngleMod180(outcome.Lines[3].Angle), 0);
		Assert.All(outcome.LineIntersectionAngles, angle => Assert.Equal(90d, angle, 0));

		AssertPoint(120, 120, outcome.DiagonalLineIntersection);
		AssertPoint(120, 120, outcome.MedianLineIntersection);
		AssertPoint(120, 120, outcome.CentralPoint);
		// 对角线：对角线1 = 顶点1→顶点3（矩形对角线，方向角 32.1° 或其对顶角 147.9°，取决于顶点编号方向）。
		double expectedDiagonal = Math.Atan2(101d, 161d) * 180d / Math.PI;
		double actualDiagonal = AngleMod180(outcome.DiagonalLine1.AngleDegrees);
		double diagonalDeviation = Math.Min(
			Math.Abs(actualDiagonal - expectedDiagonal),
			Math.Abs(actualDiagonal + expectedDiagonal - 180d));
		Assert.True(diagonalDeviation < 0.5,
			$"对角线角度应约 {expectedDiagonal}°（或其对顶角），实际 {actualDiagonal}°");
	}

	[Fact]
	public void Run_RotatedSquare30_FindsRotatedCornersAndRightAngles()
	{
		// 以 (128,128) 为中心、边长 100、顺时针旋转 30° 的正方形四个角。
		(double X, double Y)[] polygon = RotatedSquare(128, 128, 50, 30);
		ImageData image = BuildPolygonImage(polygon);
		QuadrangleFindBox[] boxes =
		{
			// 四条边的中点 + 边方向：AB=30°、BC=120°、CD=-150°、DA=-60°。
			BoxOnSide(polygon[0], polygon[1], 30),
			BoxOnSide(polygon[1], polygon[2], 120),
			BoxOnSide(polygon[2], polygon[3], -150),
			BoxOnSide(polygon[3], polygon[0], -60)
		};

		QuadrangleFindOutcome outcome = QuadrangleFindAlgorithm.Run(image, boxes, BaseOptions(3, 1));

		Assert.Equal(1, outcome.Status);
		AssertPoint(polygon[1].X, polygon[1].Y, outcome.Vertices[0], 1.0);
		AssertPoint(polygon[2].X, polygon[2].Y, outcome.Vertices[1], 1.0);
		AssertPoint(polygon[3].X, polygon[3].Y, outcome.Vertices[2], 1.0);
		AssertPoint(polygon[0].X, polygon[0].Y, outcome.Vertices[3], 1.0);
		Assert.All(outcome.LineIntersectionAngles, angle => Assert.True(Math.Abs(angle - 90d) < 1.5, $"临边夹角应约 90°：{angle}"));
		AssertPoint(128, 128, outcome.CentralPoint, 1.5);
		Assert.True(Math.Abs(Distance(outcome.Vertices[0], outcome.Vertices[1]) - 100d) < 1.5, "边长应约 100");
		Assert.Equal(30d, AngleMod180(outcome.Lines[0].Angle), 1);
		Assert.Equal(120d, AngleMod180(outcome.Lines[1].Angle), 1);
	}

	[Fact]
	public void Run_FrameWithFirstMode_TakesInnerEdgesAndLastModeTakesOuterEdges()
	{
		ImageData image = BuildFrameImage();
		QuadrangleFindBox[] boxes =
		{
			// 四个剖面都朝外（剖面方向 = 宽轴 + 90°）：第一条 = 内边，最后一条 = 外边。
			// 每条检测区的宽都是长边（宽 >= 高 ⇒ 宽轴即长轴），这样角度就是剖面所依据的长轴方向。
			new QuadrangleFindBox(120, 75, 100, 20, 180),
			new QuadrangleFindBox(195, 120, 60, 20, -90),
			new QuadrangleFindBox(120, 165, 100, 20, 0),
			new QuadrangleFindBox(45, 120, 60, 20, 90)
		};

		QuadrangleFindOutcome inner = QuadrangleFindAlgorithm.Run(image, boxes, BaseOptions(3, 2));
		Assert.Equal(1, inner.Status);
		AssertPoint(190.5, 79.5, inner.Vertices[0]);
		AssertPoint(190.5, 160.5, inner.Vertices[1]);
		AssertPoint(49.5, 160.5, inner.Vertices[2]);
		AssertPoint(49.5, 79.5, inner.Vertices[3]);

		QuadrangleFindOutcome outer = QuadrangleFindAlgorithm.Run(image, boxes, BaseOptions(3, 3));
		Assert.Equal(1, outer.Status);
		AssertPoint(200.5, 69.5, outer.Vertices[0]);
		AssertPoint(200.5, 170.5, outer.Vertices[1]);
		AssertPoint(39.5, 170.5, outer.Vertices[2]);
		AssertPoint(39.5, 69.5, outer.Vertices[3]);

		// 最后一条（外边）比第一条（内边）各向外 10px，宽高差 20px。
		Assert.Equal(20d, Distance(outer.Vertices[1], outer.Vertices[2]) - Distance(inner.Vertices[1], inner.Vertices[2]), 0);
		Assert.Equal(20d, Distance(outer.Vertices[0], outer.Vertices[1]) - Distance(inner.Vertices[0], inner.Vertices[1]), 0);
	}

	[Fact]
	public void Run_LineAngleLimitOutOfRange_ReportsNg()
	{
		ImageData image = BuildRectangleImage();
		QuadrangleFindBox[] boxes =
		{
			new QuadrangleFindBox(120, 70, 160, 20, 0),
			new QuadrangleFindBox(200, 120, 20, 100, 0),
			new QuadrangleFindBox(120, 170, 160, 20, 0),
			new QuadrangleFindBox(40, 120, 20, 100, 0)
		};
		QuadrangleFindOptions options = BaseOptions(3, 1);
		options.AngleLimitEnable[0] = true;
		options.AngleLimitLow[0] = 10;
		options.AngleLimitHigh[0] = 20;

		QuadrangleFindOutcome outcome = QuadrangleFindAlgorithm.Run(image, boxes, options);

		Assert.Equal(0, outcome.Status);
		Assert.Equal(0, outcome.Lines[0].Status);
		Assert.Equal(1, outcome.Lines[1].Status);
		Assert.Equal(1, outcome.Lines[2].Status);
		Assert.Equal(1, outcome.Lines[3].Status);
	}

	[Fact]
	public void Run_CentralPointLimitOutOfRange_ReportsNg()
	{
		ImageData image = BuildRectangleImage();
		QuadrangleFindBox[] boxes =
		{
			new QuadrangleFindBox(120, 70, 160, 20, 0),
			new QuadrangleFindBox(200, 120, 20, 100, 0),
			new QuadrangleFindBox(120, 170, 160, 20, 0),
			new QuadrangleFindBox(40, 120, 20, 100, 0)
		};
		QuadrangleFindOptions options = BaseOptions(3, 1);
		options.CentralPointXLimitEnable = true;
		options.CentralPointXLimitLow = 200;
		options.CentralPointXLimitHigh = 220;

		QuadrangleFindOutcome outcome = QuadrangleFindAlgorithm.Run(image, boxes, options);

		Assert.Equal(0, outcome.Status);
		Assert.All(outcome.Lines, line => Assert.Equal(1, line.Status));
		AssertPoint(120, 120, outcome.CentralPoint);
	}

	private static QuadrangleFindOptions BaseOptions(int polarity, int findMode)
	{
		QuadrangleFindOptions options = new QuadrangleFindOptions();
		for (int at = 0; at < 4; at++)
		{
			options.Lines[at] = new QuadrangleFindLineOptions
			{
				FindMode = findMode,
				EdgePolarity = polarity,
				EdgeThreshold = 15,
				KernelSize = 2,
				CaliperNum = 20,
				RejectNum = 0,
				RejectDist = 5,
				RegionWidth = 5,
				InitType = 2,
				FitFun = 2
			};
		}
		return options;
	}

	private static void AssertPoint(double expectedX, double expectedY, QuadrangleFindPoint point, double tolerance = 0.5)
	{
		Assert.NotNull(point);
		Assert.True(Math.Abs(expectedX - point.X) <= tolerance, $"X 期望 {expectedX}，实际 {point.X}");
		Assert.True(Math.Abs(expectedY - point.Y) <= tolerance, $"Y 期望 {expectedY}，实际 {point.Y}");
	}

	private static double Distance(QuadrangleFindPoint first, QuadrangleFindPoint second)
	{
		double dx = second.X - first.X;
		double dy = second.Y - first.Y;
		return Math.Sqrt(dx * dx + dy * dy);
	}

	/// <summary>直线角度按半圈归一（0..180），用于只关心方向的断言。</summary>
	private static double AngleMod180(double angle)
	{
		double value = angle % 180d;
		return value < 0 ? value + 180d : value;
	}

	private static QuadrangleFindBox BoxOnSide((double X, double Y) start, (double X, double Y) end, double angle)
	{
		return new QuadrangleFindBox((start.X + end.X) / 2d, (start.Y + end.Y) / 2d, 90, 12, angle);
	}

	/// <summary>绕 (cx,cy) 顺时针旋转 angleDeg 的正方形四角（半边长 half）。</summary>
	private static (double X, double Y)[] RotatedSquare(double cx, double cy, double half, double angleDeg)
	{
		double radians = angleDeg * Math.PI / 180d;
		double cos = Math.Cos(radians);
		double sin = Math.Sin(radians);
		(double X, double Y)[] local = { (-half, -half), (half, -half), (half, half), (-half, half) };
		(double X, double Y)[] result = new (double X, double Y)[4];
		for (int at = 0; at < 4; at++)
		{
			result[at] = (
				cx + local[at].X * cos - local[at].Y * sin,
				cy + local[at].X * sin + local[at].Y * cos);
		}
		return result;
	}

	/// <summary>256×256 灰度图：白底 255，矩形 x∈[40,200]、y∈[70,170] 为 0。</summary>
	private static ImageData BuildRectangleImage()
	{
		byte[] buffer = WhiteBuffer();
		for (int y = 70; y <= 170; y++)
		{
			for (int x = 40; x <= 200; x++)
			{
				buffer[y * ImageSize + x] = 0;
			}
		}
		return new ImageData(ImageSize, ImageSize, buffer, "gray8");
	}

	/// <summary>256×256 灰度图：白底 255，外框 x∈[40,200]、y∈[70,170] 为 0，内孔 x∈[50,190]、y∈[80,160] 为 255（框宽 10px）。</summary>
	private static ImageData BuildFrameImage()
	{
		byte[] buffer = WhiteBuffer();
		for (int y = 70; y <= 170; y++)
		{
			for (int x = 40; x <= 200; x++)
			{
				bool inner = x >= 50 && x <= 190 && y >= 80 && y <= 160;
				buffer[y * ImageSize + x] = inner ? (byte)255 : (byte)0;
			}
		}
		return new ImageData(ImageSize, ImageSize, buffer, "gray8");
	}

	/// <summary>256×256 灰度图：白底 255，凸多边形内部为 0（像素中心判定）。</summary>
	private static ImageData BuildPolygonImage((double X, double Y)[] polygon)
	{
		byte[] buffer = WhiteBuffer();
		for (int y = 0; y < ImageSize; y++)
		{
			for (int x = 0; x < ImageSize; x++)
			{
				if (IsInside(polygon, x + 0.5, y + 0.5))
				{
					buffer[y * ImageSize + x] = 0;
				}
			}
		}
		return new ImageData(ImageSize, ImageSize, buffer, "gray8");
	}

	private static bool IsInside(IReadOnlyList<(double X, double Y)> polygon, double x, double y)
	{
		bool positive = false;
		bool negative = false;
		for (int at = 0; at < polygon.Count; at++)
		{
			(double ax, double ay) = polygon[at];
			(double bx, double by) = polygon[(at + 1) % polygon.Count];
			double cross = (bx - ax) * (y - ay) - (by - ay) * (x - ax);
			if (cross > 0)
			{
				positive = true;
			}
			else if (cross < 0)
			{
				negative = true;
			}
			if (positive && negative)
			{
				return false;
			}
		}
		return true;
	}

	private static byte[] WhiteBuffer()
	{
		byte[] buffer = new byte[ImageSize * ImageSize];
		for (int at = 0; at < buffer.Length; at++)
		{
			buffer[at] = 255;
		}
		return buffer;
	}
}
