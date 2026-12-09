using System;

namespace SunEyeVision.Tool.SinglePointGrab;

/// <summary>
/// 单点抓取算法（原厂 Calculation/SinglePointGrabModu）。
///
/// 公式逐行取自原厂 SinglePointGrabModu.dll:0x18000DD20（ProcessAlg 核心），矩阵 M 为图像→物理：
///  CalibType=0（平移标定）：
///     offset = M·P_run − M·P_ref;  offsetR = runA − refA;  absset = TeachPoint + offset.
///  CalibType=1（平移旋转标定）：
///     θ = sign·(runA − refA)（度，转弧度参与旋转；sign = det(M)&gt;0 ? +1 : −1）
///     V = M·P_run + TeachSnapPoint − TeachPoint
///     offset = (M·P_run − M·P_ref) + (I − R(θ))·V
///     offsetR = (runA − refA)·SnapPointDeltaAngle
///     absset = TeachPoint + offset.
/// 参考点 P_ref（InitPoint）由「create Reference（BasicInit）」抓取当前图像点/角度并持久化；
/// 本实现对应参数 InitFlag=1 时抓取，未建立参考点时显式报错（原厂 0x54 标志为 0 直接不执行）。
/// SnapPointRotateEnable 且 CalibType≠0 时，原厂按内部累计角度把图像点绕旋转中心反旋；
/// 旋转中心只在加载标定文件时才有值，矩阵端口模式下为 (0,0)，本实现按 (0,0) 复刻并保留累计状态。
/// </summary>
internal static class GrabAlgorithm
{
	public const int CalibTypeTrans = 0;
	public const int CalibTypeTransRotate = 1;

	public readonly struct Input
	{
		public Input(double[] matrix, int calibType, double snapPointDeltaAngle,
			double imageX, double imageY, double imageAngle,
			double refX, double refY, double refAngle,
			double teachX, double teachY, double teachAngle,
			double snapX, double snapY, double snapAngle)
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
			SnapX = snapX;
			SnapY = snapY;
			SnapAngle = snapAngle;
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
		public double SnapX { get; }
		public double SnapY { get; }
		public double SnapAngle { get; }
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
			offsetX = runWorldX - refWorldX;
			offsetY = runWorldY - refWorldY;
			offsetR = runAngle - input.RefAngle;
		}
		else
		{
			int sign = CalibMatrix.DirectionSign(input.Matrix);
			double deltaAngle = runAngle - input.RefAngle;
			double theta = sign * deltaAngle * Math.PI / 180.0;
			double cos = Math.Cos(theta);
			double sin = Math.Sin(theta);

			double vx = runWorldX + input.SnapX - input.TeachX;
			double vy = runWorldY + input.SnapY - input.TeachY;

			offsetX = (runWorldX - refWorldX) + (vx - (vx * cos - vy * sin));
			offsetY = (runWorldY - refWorldY) + (vy - (vx * sin + vy * cos));
			offsetR = deltaAngle * input.SnapPointDeltaAngle;
		}

		return new Output(
			offsetX, offsetY, offsetR,
			input.TeachX + offsetX, input.TeachY + offsetY, input.TeachAngle + offsetR);
	}

	/// <summary>原厂 SnapPointRotateEnable 分支：累计角 = SnapDeltaAngle × 上一帧累计角，再把图像点绕 (0,0) 旋转。</summary>
	public static void ApplySnapRotation(ref double imageX, ref double imageY, ref double imageAngle,
		double snapPointDeltaAngle, ref double accumulatedAngle)
	{
		accumulatedAngle = snapPointDeltaAngle * accumulatedAngle;
		double radians = accumulatedAngle * Math.PI / 180.0;
		double cos = Math.Cos(radians);
		double sin = Math.Sin(radians);
		double x = imageX, y = imageY;
		imageX = x * cos - y * sin;
		imageY = x * sin + y * cos;
		imageAngle += accumulatedAngle;
	}
}
