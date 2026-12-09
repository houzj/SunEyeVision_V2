using System;
using System.Collections.Generic;
using Xunit;
using C2C = SunEyeVision.Tool.C2CMeasure;
using L2C = SunEyeVision.Tool.L2CMeasure;
using L2L = SunEyeVision.Tool.L2LMeasure;
using P2C = SunEyeVision.Tool.P2CMeasure;
using P2L = SunEyeVision.Tool.P2LMeasure;
using P2P = SunEyeVision.Tool.P2PMeasure;

namespace SunEyeVision.Tool.MeasureCalib.Tests;

/// <summary>
/// 测量标定矩阵（B3d / T156）纯逻辑用例。
///
/// 矩阵语义（2026-12-09 实机取证，文档第 91 节 / artifacts/vm-evidence/calib-matrix-findings.md）：
/// 9 个 float = 行优先 3×3 齐次矩阵，<c>[x' y' 1]ᵀ = M·[x y 1]ᵀ</c>，平移在索引 2/5，方向 = 图像 pixel → 物理 world。
/// 原厂各模块 ProcessOutput 只对点类输出做 CalibTrans，半径/角度/距离保持像素量（见各工具 MeasureCalib 头部引用行号）。
/// </summary>
public class MeasureCalibMatrixTests
{
	/// <summary>纯平移：图像 (x,y) → 物理 (x+100, y+50)。</summary>
	private static readonly float[] Translate = { 1f, 0f, 100f, 0f, 1f, 50f, 0f, 0f, 1f };

	/// <summary>旋转 90°（数学正方向，图像 y 向下视角）：(x,y) → (-y, x)。</summary>
	private static readonly float[] Rotate90 = { 0f, -1f, 0f, 1f, 0f, 0f, 0f, 0f, 1f };

	/// <summary>各向同性放大 2 倍：(x,y) → (2x, 2y)。</summary>
	private static readonly float[] Scale2 = { 2f, 0f, 0f, 0f, 2f, 0f, 0f, 0f, 1f };

	// ---------------------------------------------------------------- C2C

	[Fact]
	public void C2C_平移矩阵_圆心与交点取M乘像素点_半径距离角度保持像素量()
	{
		C2C.C2CMeasureCircle circle1 = new C2C.C2CMeasureCircle { CenterX = 0, CenterY = 0, Radius = 10 };
		C2C.C2CMeasureCircle circle2 = new C2C.C2CMeasureCircle { CenterX = 16, CenterY = 0, Radius = 10 };
		C2C.C2CMeasureOptions options = new C2C.C2CMeasureOptions();

		C2C.C2CMeasureOutcome pixel = C2C.C2CMeasureAlgorithm.Run(circle1, circle2, options);
		Assert.Equal(8f, pixel.InterPoint1.X, 4);
		Assert.Equal(6f, pixel.InterPoint1.Y, 4);
		Assert.Equal(16f, pixel.Dist, 4);

		C2C.MeasureCalib matrix = C2C.MeasureCalib.FromValuesOrNull(Translate);
		Assert.NotNull(matrix);
		C2C.C2CMeasureOutcome physical = C2C.C2CMeasureAlgorithm.Run(circle1, circle2, options, matrix);

		Assert.Equal(108.0, physical.InterPoint1.X, 4);
		Assert.Equal(56.0, physical.InterPoint1.Y, 4);
		Assert.Equal(108.0, physical.InterPoint2.X, 4);
		Assert.Equal(44.0, physical.InterPoint2.Y, 4);
		// 距离/角度来自算法结果，原厂不做变换
		Assert.Equal(pixel.Dist, physical.Dist);
		Assert.Equal(pixel.Angle, physical.Angle);
		// MeasureCalibMatrix 原样透传 9 个 float
		Assert.Equal(Translate, physical.CalibMatrixValues);

		C2C.C2CMeasureCircle outCircle = C2C.C2CMeasureModule.TransformCircle(circle1, matrix);
		Assert.Equal(100.0, outCircle.CenterX, 4);
		Assert.Equal(50.0, outCircle.CenterY, 4);
		Assert.Equal(10.0, outCircle.Radius, 4);
	}

	[Fact]
	public void C2C_未连接矩阵_像素输出与未引入标定前一致()
	{
		C2C.C2CMeasureCircle circle1 = new C2C.C2CMeasureCircle { CenterX = 0, CenterY = 0, Radius = 10 };
		C2C.C2CMeasureCircle circle2 = new C2C.C2CMeasureCircle { CenterX = 16, CenterY = 0, Radius = 10 };
		C2C.C2CMeasureOutcome outcome = C2C.C2CMeasureAlgorithm.Run(circle1, circle2, new C2C.C2CMeasureOptions());

		Assert.Equal(8f, outcome.InterPoint1.X, 4);
		Assert.Equal(6f, outcome.InterPoint1.Y, 4);
		Assert.Equal(16f, outcome.Dist, 4);
		Assert.Null(outcome.CalibMatrixValues);
	}

	[Fact]
	public void C2C_缩放矩阵_只缩点坐标_半径与距离不随矩阵缩放()
	{
		C2C.C2CMeasureCircle circle1 = new C2C.C2CMeasureCircle { CenterX = 0, CenterY = 0, Radius = 10 };
		C2C.C2CMeasureCircle circle2 = new C2C.C2CMeasureCircle { CenterX = 16, CenterY = 0, Radius = 10 };
		C2C.MeasureCalib matrix = C2C.MeasureCalib.FromValuesOrNull(Scale2);

		C2C.C2CMeasureOutcome physical = C2C.C2CMeasureAlgorithm.Run(circle1, circle2, new C2C.C2CMeasureOptions(), matrix);

		Assert.Equal(16.0, physical.InterPoint1.X, 4);
		Assert.Equal(12.0, physical.InterPoint1.Y, 4);
		Assert.Equal(16f, physical.Dist);
		C2C.C2CMeasureCircle outCircle = C2C.C2CMeasureModule.TransformCircle(circle2, matrix);
		Assert.Equal(32.0, outCircle.CenterX, 4);
		Assert.Equal(10.0, outCircle.Radius, 4);
	}

	// ---------------------------------------------------------------- L2C

	[Fact]
	public void L2C_平移矩阵_直线圆心交点垂足变换_距离角度保持像素量()
	{
		L2C.L2CMeasureLine line = new L2C.L2CMeasureLine { StartX = 0, StartY = 0, EndX = 100, EndY = 0 };
		L2C.L2CMeasureCircle circle = new L2C.L2CMeasureCircle { CenterX = 50, CenterY = 0, Radius = 10 };
		L2C.L2CMeasureOptions options = new L2C.L2CMeasureOptions();

		L2C.L2CMeasureOutcome pixel = L2C.L2CMeasureAlgorithm.Run(line, circle, options);
		Assert.Equal(50f, pixel.ProjectPoint.X, 4);
		Assert.Equal(0f, pixel.Dist, 4);

		L2C.MeasureCalib matrix = L2C.MeasureCalib.FromValuesOrNull(Translate);
		L2C.L2CMeasureOutcome physical = L2C.L2CMeasureAlgorithm.Run(line, circle, options, matrix);

		Assert.Equal(150.0, physical.ProjectPoint.X, 4);
		Assert.Equal(50.0, physical.ProjectPoint.Y, 4);
		Assert.Equal(140.0, physical.InterPoint1.X, 4);
		Assert.Equal(50.0, physical.InterPoint1.Y, 4);
		Assert.Equal(160.0, physical.InterPoint2.X, 4);
		Assert.Equal(50.0, physical.InterPoint2.Y, 4);
		Assert.Equal(pixel.Dist, physical.Dist);
		Assert.Equal(pixel.Angle, physical.Angle);
		Assert.Equal(Translate, physical.CalibMatrixValues);

		L2C.L2CMeasureLine outLine = L2C.L2CMeasureModule.TransformLine(line, matrix);
		Assert.Equal(100.0, outLine.StartX, 4);
		Assert.Equal(50.0, outLine.StartY, 4);
		Assert.Equal(200.0, outLine.EndX, 4);
		L2C.L2CMeasureCircle outCircle = L2C.L2CMeasureModule.TransformCircle(circle, matrix);
		Assert.Equal(150.0, outCircle.CenterX, 4);
		Assert.Equal(10.0, outCircle.Radius, 4);
	}

	// ---------------------------------------------------------------- L2L

	[Fact]
	public void L2L_平移矩阵_线端点交点与角度标识点变换_夹角绝对距离保持像素量()
	{
		L2L.L2LMeasureLine line1 = new L2L.L2LMeasureLine { StartX = 0, StartY = 0, EndX = 100, EndY = 0 };
		L2L.L2LMeasureLine line2 = new L2L.L2LMeasureLine { StartX = 50, StartY = -50, EndX = 50, EndY = 50 };
		L2L.L2LMeasureOptions options = new L2L.L2LMeasureOptions();

		L2L.L2LMeasureOutcome pixel = L2L.L2LMeasureAlgorithm.Run(line1, line2, options);
		Assert.Equal(50f, pixel.InterX, 4);
		Assert.Equal(50f, pixel.AbsDist, 4);
		Assert.True(pixel.HasAnglePoints);

		L2L.MeasureCalib matrix = L2L.MeasureCalib.FromValuesOrNull(Translate);
		L2L.L2LMeasureOutcome physical = L2L.L2LMeasureAlgorithm.Run(line1, line2, options, matrix);

		Assert.Equal(150.0, physical.InterX, 4);
		Assert.Equal(50.0, physical.InterY, 4);
		Assert.Equal(pixel.Angle, physical.Angle);
		Assert.Equal(pixel.AbsDist, physical.AbsDist);
		Assert.Equal(Translate, physical.CalibMatrixValues);
		Assert.True(physical.HasAnglePoints);
		// 角度标识点 3 恒为交点（原厂 0x180016b20 用变换后的交点）
		Assert.Equal(150.0, physical.AnglePoints[2].X, 4);
		Assert.Equal(50.0, physical.AnglePoints[2].Y, 4);

		L2L.L2LMeasureLine outLine1 = L2L.L2LMeasureAlgorithm.TransformLine(line1, matrix);
		Assert.Equal(100.0, outLine1.StartX, 4);
		Assert.Equal(50.0, outLine1.StartY, 4);
		Assert.Equal(200.0, outLine1.EndX, 4);
	}

	// ---------------------------------------------------------------- P2C

	[Fact]
	public void P2C_平移矩阵_输入点与圆心变换_半径角度距离保持像素量()
	{
		P2C.P2CMeasurePoint point = new P2C.P2CMeasurePoint { X = 10, Y = 20 };
		P2C.P2CMeasureCircle circle = new P2C.P2CMeasureCircle { CenterX = 40, CenterY = 60, Radius = 5 };
		P2C.P2CMeasureOptions options = new P2C.P2CMeasureOptions();

		P2C.P2CMeasureOutcome pixel = P2C.P2CMeasureAlgorithm.Run(point, circle, options);
		Assert.Equal(50f, pixel.DistCenter, 4);

		P2C.MeasureCalib matrix = P2C.MeasureCalib.FromValuesOrNull(Translate);
		P2C.P2CMeasureOutcome physical = P2C.P2CMeasureAlgorithm.Run(point, circle, options, matrix);
		Assert.Equal(pixel.DistCenter, physical.DistCenter);
		Assert.Equal(pixel.DistClosest, physical.DistClosest);
		Assert.Equal(pixel.Angle, physical.Angle);
		Assert.Equal(Translate, physical.CalibMatrixValues);

		P2C.P2CMeasurePoint outPoint = P2C.P2CMeasureModule.TransformPoint(point, matrix);
		Assert.Equal(110.0, outPoint.X, 4);
		Assert.Equal(70.0, outPoint.Y, 4);
		P2C.P2CMeasureCircle outCircle = P2C.P2CMeasureModule.TransformCircle(circle, matrix);
		Assert.Equal(140.0, outCircle.CenterX, 4);
		Assert.Equal(110.0, outCircle.CenterY, 4);
		Assert.Equal(5.0, outCircle.Radius, 4);
	}

	// ---------------------------------------------------------------- P2L

	[Fact]
	public void P2L_平移矩阵_线端点输入点与垂足变换_角度距离保持像素量()
	{
		P2L.P2LMeasurePoint point = new P2L.P2LMeasurePoint { X = 10, Y = 20 };
		P2L.P2LMeasureLine line = new P2L.P2LMeasureLine { StartX = 0, StartY = 0, EndX = 100, EndY = 0 };
		P2L.P2LMeasureOptions options = new P2L.P2LMeasureOptions();

		P2L.P2LMeasureOutcome pixel = P2L.P2LMeasureAlgorithm.Run(point, line, options);
		Assert.Equal(10f, pixel.FootX, 4);
		Assert.Equal(20f, pixel.DistPerpend, 4);

		P2L.MeasureCalib matrix = P2L.MeasureCalib.FromValuesOrNull(Translate);
		P2L.P2LMeasureOutcome physical = P2L.P2LMeasureAlgorithm.Run(point, line, options, matrix);

		Assert.Equal(110.0, physical.FootX, 4);
		Assert.Equal(50.0, physical.FootY, 4);
		Assert.Equal(pixel.DistPerpend, physical.DistPerpend);
		Assert.Equal(pixel.DistMin, physical.DistMin);
		Assert.Equal(pixel.Angle, physical.Angle);
		Assert.Equal(Translate, physical.CalibMatrixValues);

		P2L.P2LMeasurePoint outPoint = P2L.P2LMeasureModule.TransformPoint(point, matrix);
		Assert.Equal(110.0, outPoint.X, 4);
		Assert.Equal(70.0, outPoint.Y, 4);
		P2L.P2LMeasureLine outLine = P2L.P2LMeasureModule.TransformLine(line, matrix);
		Assert.Equal(100.0, outLine.StartX, 4);
		Assert.Equal(200.0, outLine.EndX, 4);
		Assert.Equal(50.0, outLine.EndY, 4);
	}

	// ---------------------------------------------------------------- P2P

	[Fact]
	public void P2P_平移与旋转矩阵_两点与中点变换_角度距离保持像素量()
	{
		P2P.P2PMeasurePoint p1 = new P2P.P2PMeasurePoint { X = 10, Y = 20 };
		P2P.P2PMeasurePoint p2 = new P2P.P2PMeasurePoint { X = 30, Y = 60 };
		P2P.P2PMeasureOptions options = new P2P.P2PMeasureOptions();

		P2P.P2PMeasureOutcome pixel = P2P.P2PMeasureAlgorithm.Run(p1, p2, options);
		Assert.Equal(20f, pixel.MidX, 4);
		Assert.Equal(40f, pixel.MidY, 4);

		P2P.MeasureCalib translate = P2P.MeasureCalib.FromValuesOrNull(Translate);
		P2P.P2PMeasureOutcome physical = P2P.P2PMeasureAlgorithm.Run(p1, p2, options, translate);
		Assert.Equal(110.0, physical.Point1X, 4);
		Assert.Equal(70.0, physical.Point1Y, 4);
		Assert.Equal(130.0, physical.Point2X, 4);
		Assert.Equal(110.0, physical.Point2Y, 4);
		Assert.Equal(120.0, physical.MidX, 4);
		Assert.Equal(90.0, physical.MidY, 4);
		Assert.Equal(pixel.Angle, physical.Angle);
		Assert.Equal(pixel.Dist, physical.Dist);
		Assert.Equal(Translate, physical.CalibMatrixValues);

		P2P.MeasureCalib rotate = P2P.MeasureCalib.FromValuesOrNull(Rotate90);
		P2P.P2PMeasureOutcome rotated = P2P.P2PMeasureAlgorithm.Run(p1, p2, options, rotate);
		Assert.Equal(-20.0, rotated.Point1X, 4);
		Assert.Equal(10.0, rotated.Point1Y, 4);
		Assert.Equal(-60.0, rotated.Point2X, 4);
		Assert.Equal(30.0, rotated.Point2Y, 4);
	}

	// ---------------------------------------------------------------- 校验语义

	[Fact]
	public void 六工具标定矩阵_全零视为未标定_非法元素与退化矩阵显式报错()
	{
		float[] zeros = new float[9];
		float[] badThirdRow = { 1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 2f };
		float[] shearedThirdRow = { 1f, 0f, 0f, 0f, 1f, 0f, 0.1f, 0f, 1f };
		float[] singular = { 1f, 2f, 0f, 2f, 4f, 0f, 0f, 0f, 1f };
		float[] shortArray = { 1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f };

		Assert.Null(C2C.MeasureCalib.FromValuesOrNull(zeros));
		Assert.Null(L2C.MeasureCalib.FromValuesOrNull(zeros));
		Assert.Null(L2L.MeasureCalib.FromValuesOrNull(zeros));
		Assert.Null(P2C.MeasureCalib.FromValuesOrNull(zeros));
		Assert.Null(P2L.MeasureCalib.FromValuesOrNull(zeros));
		Assert.Null(P2P.MeasureCalib.FromValuesOrNull(zeros));

		Assert.Throws<InvalidOperationException>(() => C2C.MeasureCalib.FromValuesOrNull(badThirdRow));
		Assert.Throws<InvalidOperationException>(() => L2C.MeasureCalib.FromValuesOrNull(shearedThirdRow));
		Assert.Throws<InvalidOperationException>(() => L2L.MeasureCalib.FromValuesOrNull(singular));
		Assert.Throws<InvalidOperationException>(() => P2C.MeasureCalib.FromValuesOrNull(singular));
		Assert.Throws<InvalidOperationException>(() => P2L.MeasureCalib.FromValuesOrNull(shortArray));
		Assert.Throws<InvalidOperationException>(() => P2P.MeasureCalib.FromValuesOrNull(shortArray));
	}

	[Fact]
	public void 标定矩阵_端口数组归一化_识别对象数组与单值()
	{
		float[] values = C2C.MeasureCalib.ToFloatValues(new object[] { 1f, 0f, 100f, 0f, 1f, 50f, 0f, 0f, 1f });
		Assert.Equal(9, values.Length);
		Assert.Equal(100f, values[2]);

		List<float> list = new List<float> { 2f, 0f, 0f, 0f, 2f, 0f, 0f, 0f, 1f };
		Assert.Equal(9, C2C.MeasureCalib.ToFloatValues(list).Length);
		Assert.Single(C2C.MeasureCalib.ToFloatValues(3f));
	}

	[Fact]
	public void 指定特定坐标系但无标定矩阵_六工具均显式报错()
	{
		C2C.C2CMeasureOptions c2c = new C2C.C2CMeasureOptions { ChooseCoordinate = C2C.C2CMeasureAlgorithm.CoordinateSpec };
		Assert.Throws<NotSupportedException>(() => C2C.C2CMeasureAlgorithm.Run(
			new C2C.C2CMeasureCircle { Radius = 1 }, new C2C.C2CMeasureCircle { CenterX = 1, Radius = 1 }, c2c));

		L2C.L2CMeasureOptions l2c = new L2C.L2CMeasureOptions { ChooseCoordinate = L2C.L2CMeasureAlgorithm.CoordinateSpec };
		Assert.Throws<NotSupportedException>(() => L2C.L2CMeasureAlgorithm.Run(
			new L2C.L2CMeasureLine { EndX = 100 }, new L2C.L2CMeasureCircle { Radius = 1 }, l2c));

		L2L.L2LMeasureOptions l2l = new L2L.L2LMeasureOptions { ChooseCoordinate = L2L.L2LMeasureAlgorithm.CoordinateSpec };
		Assert.Throws<NotSupportedException>(() => L2L.L2LMeasureAlgorithm.Run(
			new L2L.L2LMeasureLine { EndX = 100 }, new L2L.L2LMeasureLine { StartX = 50 }, l2l));

		P2C.P2CMeasureOptions p2c = new P2C.P2CMeasureOptions { ChooseCoordinate = P2C.P2CMeasureAlgorithm.CoordinateSpec };
		Assert.Throws<NotSupportedException>(() => P2C.P2CMeasureAlgorithm.Run(
			new P2C.P2CMeasurePoint(), new P2C.P2CMeasureCircle { Radius = 1 }, p2c));

		P2L.P2LMeasureOptions p2l = new P2L.P2LMeasureOptions { ChooseCoordinate = P2L.P2LMeasureAlgorithm.CoordinateSpec };
		Assert.Throws<NotSupportedException>(() => P2L.P2LMeasureAlgorithm.Run(
			new P2L.P2LMeasurePoint(), new P2L.P2LMeasureLine { EndX = 100 }, p2l));

		P2P.P2PMeasureOptions p2p = new P2P.P2PMeasureOptions { ChooseCoordinate = P2P.P2PMeasureAlgorithm.CoordinateSpec };
		Assert.Throws<NotSupportedException>(() => P2P.P2PMeasureAlgorithm.Run(
			new P2P.P2PMeasurePoint(), new P2P.P2PMeasurePoint { X = 1 }, p2p));
	}
}
