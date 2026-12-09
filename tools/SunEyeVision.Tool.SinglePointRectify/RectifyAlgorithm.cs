using System;

namespace SunEyeVision.Tool.SinglePointRectify;

/// <summary>
/// 单点校正算法（原厂 Calculation/SinglePointRectifyModu）。
///
/// 公式逐行取自原厂 SinglePointRectifyModu.dll:0x18000D8C0（ProcessAlg 核心），矩阵 M 为图像→物理：
///  CalibType=0（平移标定）：
///     offset = M·P_ref − M·P_run;  offsetR = refA − runA;  absset = TeachPoint + offset.
///  CalibType=1（平移旋转标定）：
///     θ = sign·(refA − runA)（度，转弧度；sign = det(M)&gt;0 ? +1 : −1）
///     offset = M·P_ref − R(θ)·(M·P_run)
///     offsetR = (refA − runA)·RotDirectionState（原厂 0xBC，默认 1；SnapPointDeltaAngle 只用于拍照点旋转分支）
///     absset = TeachPoint + offset.
/// 原厂校正模块没有 TeachSnapPoint 端口，也不参与计算（其参数页亦未引用 TeachSnapPoint）；
/// 参考点 P_ref 由 create Reference（BasicInit）抓取，本实现对应 InitFlag=1。
/// </summary>
internal static class RectifyAlgorithm
{
	public const int CalibTypeTrans = 0;
	public const int CalibTypeTransRotate = 1;

	public readonly struct Input
	{
		public Input(double[] matrix, int calibType, double snapPointDeltaAngle,
			double imageX, double imageY, double imageAngle,
			double refX, double refY, double refAngle,
			double teachX, double teachY, double teachAngle)
		{
			Matrix = matrix;
			CalibType = calibType;
			SnapPointDeltaAngle = snapPointDeltaAngle;
			ImageX = imageX;
			ImageY = imageY;
			ImageAngle = imageAngle;
			RefX = refX;
			RefY = refY;
			RefAngle = refAngle;
			TeachX = teachX;
			TeachY = teachY;
			TeachAngle = teachAngle;
		}

		public double[] Matrix { get; }
		public int CalibType { get; }
		public double SnapPointDeltaAngle { get; }
		public double ImageX { get; }
		public double ImageY { get; }
		public double ImageAngle { get; }
		public double RefX { get; }
		public double RefY { get; }
		public double RefAngle { get; }
		public double TeachX { get; }
		public double TeachY { get; }
		public double TeachAngle { get; }
	}

	public readonly struct Output
	{
		public Output(double offsetX, double offsetY, double offsetR,
			double abssetX, double abssetY, double abssetR)
		{
			OffsetX = offsetX;
			OffsetY = offsetY;
			OffsetR = offsetR;
			AbssetX = abssetX;
			AbssetY = abssetY;
			AbssetR = abssetR;
		}

		public double OffsetX { get; }
		public double OffsetY { get; }
		public double OffsetR { get; }
		public double AbssetX { get; }
		public double AbssetY { get; }
		public double AbssetR { get; }
	}

	public static Output Run(Input input)
	{
		double runX = input.ImageX, runY = input.ImageY, runAngle = input.ImageAngle;

		CalibMatrix.Transform(input.Matrix, input.RefX, input.RefY, out double refWorldX, out double refWorldY);
		CalibMatrix.Transform(input.Matrix, runX, runY, out double runWorldX, out double runWorldY);

		double offsetX;
		double offsetY;
		double offsetR;
		if (input.CalibType == CalibTypeTrans)
		{
			offsetX = refWorldX - runWorldX;
			offsetY = refWorldY - runWorldY;
			offsetR = input.RefAngle - runAngle;
		}
		else
		{
			int sign = CalibMatrix.DirectionSign(input.Matrix);
			double deltaAngle = input.RefAngle - runAngle;
			double theta = sign * deltaAngle * Math.PI / 180.0;
			double cos = Math.Cos(theta);
			double sin = Math.Sin(theta);
			double rotatedX = runWorldX * cos - runWorldY * sin;
			double rotatedY = runWorldX * sin + runWorldY * cos;
			offsetX = refWorldX - rotatedX;
			offsetY = refWorldY - rotatedY;
			offsetR = deltaAngle;
		}

		return new Output(
			offsetX, offsetY, offsetR,
			input.TeachX + offsetX, input.TeachY + offsetY, input.TeachAngle + offsetR);
	}
}
