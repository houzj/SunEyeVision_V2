using System;

namespace SunEyeVision.Tool.SinglePointMapAlign;

/// <summary>
/// 单点映射对位算法（原厂 Calculation/SinglePointMapAlignModu）。
///
/// 公式逐行取自原厂 SinglePointMapAlignModu.dll:0x18000DF00（ProcessAlg 核心）与 0x18000D6E0（单点对齐核心调用）：
///   1) 目标点：T_img = MapCalibMatrix · TarImagePoint；T_world = NPointCalibMatrix · T_img
///   2) 目标角度：取目标直线两端点经 MapCalibMatrix 变换后的方向，atan2(dy, dx)（度）
///   3) 对象点：O_world = NPointCalibMatrix · ObjImagePoint
///   4) sign = det(NPointCalibMatrix)&gt;0 ? +1 : −1；θ = sign·(TarAngle − ObjAngle)
///   5) offset = T_world − R(θ)·O_world
///   6) offsetR = (TarAngle − ObjAngle)·RotDirectionState（仅标定文件带该字段；矩阵端口模式为 1）
///   7) absset = TeachPoint + offset
/// 目标点的矩阵顺序（先 Map 再 NPoint）与原厂调用顺序一致：MapCalibMatrix 负责相机间映射，
/// NPointCalibMatrix 负责图像→物理。
/// </summary>
internal static class MapAlignAlgorithm
{
	public readonly struct Input
	{
		public Input(double[] npointMatrix, double[] mapMatrix,
			double objX, double objY, double objAngle,
			double tarX, double tarY,
			double lineStartX, double lineStartY,
			double lineEndX, double lineEndY,
			double teachX, double teachY, double teachAngle,
			double rotDirectionState)
		{
			NPointMatrix = npointMatrix;
			MapMatrix = mapMatrix;
			ObjX = objX;
			ObjY = objY;
			ObjAngle = objAngle;
			TarX = tarX;
			TarY = tarY;
			LineStartX = lineStartX;
			LineStartY = lineStartY;
			LineEndX = lineEndX;
			LineEndY = lineEndY;
			TeachX = teachX;
			TeachY = teachY;
			TeachAngle = teachAngle;
			RotDirectionState = rotDirectionState;
		}

		public double[] NPointMatrix { get; }
		public double[] MapMatrix { get; }
		public double ObjX { get; }
		public double ObjY { get; }
		public double ObjAngle { get; }
		public double TarX { get; }
		public double TarY { get; }
		public double LineStartX { get; }
		public double LineStartY { get; }
		public double LineEndX { get; }
		public double LineEndY { get; }
		public double TeachX { get; }
		public double TeachY { get; }
		public double TeachAngle { get; }
		public double RotDirectionState { get; }
	}

	public readonly struct Output
	{
		public Output(double offsetX, double offsetY, double offsetR,
			double abssetX, double abssetY, double abssetR, double targetAngle)
		{
			OffsetX = offsetX;
			OffsetY = offsetY;
			OffsetR = offsetR;
			AbssetX = abssetX;
			AbssetY = abssetY;
			AbssetR = abssetR;
			TargetAngle = targetAngle;
		}

		public double OffsetX { get; }
		public double OffsetY { get; }
		public double OffsetR { get; }
		public double AbssetX { get; }
		public double AbssetY { get; }
		public double AbssetR { get; }
		public double TargetAngle { get; }
	}

	public static Output Run(Input input)
	{
		CalibMatrix.Transform(input.MapMatrix, input.TarX, input.TarY, out double mappedTarX, out double mappedTarY);
		CalibMatrix.Transform(input.NPointMatrix, mappedTarX, mappedTarY, out double tarWorldX, out double tarWorldY);
		CalibMatrix.Transform(input.NPointMatrix, input.ObjX, input.ObjY, out double objWorldX, out double objWorldY);

		CalibMatrix.Transform(input.MapMatrix, input.LineStartX, input.LineStartY,
			out double lineStartX, out double lineStartY);
		CalibMatrix.Transform(input.MapMatrix, input.LineEndX, input.LineEndY,
			out double lineEndX, out double lineEndY);

		double dx = lineEndX - lineStartX;
		double dy = lineEndY - lineStartY;
		if (Math.Abs(dx) < 1e-12 && Math.Abs(dy) < 1e-12)
		{
			throw new InvalidOperationException("单点映射对位目标直线两端点重合，无法求目标角度");
		}
		double targetAngle = Math.Atan2(dy, dx) * 180.0 / Math.PI;

		int sign = CalibMatrix.DirectionSign(input.NPointMatrix);
		double deltaAngle = targetAngle - input.ObjAngle;
		double theta = sign * deltaAngle * Math.PI / 180.0;
		double cos = Math.Cos(theta);
		double sin = Math.Sin(theta);
		double rotatedX = objWorldX * cos - objWorldY * sin;
		double rotatedY = objWorldX * sin + objWorldY * cos;

		double offsetX = tarWorldX - rotatedX;
		double offsetY = tarWorldY - rotatedY;
		double offsetR = deltaAngle * input.RotDirectionState;

		return new Output(offsetX, offsetY, offsetR,
			input.TeachX + offsetX, input.TeachY + offsetY, input.TeachAngle + offsetR,
			targetAngle);
	}
}
