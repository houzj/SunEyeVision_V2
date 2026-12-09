using System;
using System.Globalization;

namespace SunEyeVision.Tool.ScaleTransform;

/// <summary>
/// 尺度转换算法（原厂 Calculation/IMVSScaleTransformModu）。
///
/// 原厂执行链：CIMVSScaleTransformModu::Process → ProcessAlg（MVDCalibTransCpp 读取标定矩阵）
/// → ProcessOutput。模块无标定矩阵端口，矩阵只能来自参数 LoadCalibPath（Algorithm.xml）。
/// 像素当量 s = sqrt(|det(linear)|)（物理量/像素）；PhyDist = PixDist·s；PixDist 直通输入 ImageDist。
/// 矩阵口径与标定转换一致：9 float 行优先齐次，图像(pixel)→物理(world)。
/// 结果参数（Translate/Rotate/Scale/Skew/Aspect）与标定转换共用「逆变换口径」分解。
/// </summary>
internal static class ScaleTransformAlgorithm
{
	public static double PixelScale(double[] matrix)
	{
		double det = matrix[0] * matrix[4] - matrix[1] * matrix[3];
		return Math.Sqrt(Math.Abs(det));
	}

	/// <summary>读取并校验 9 个 float 标定矩阵；非法矩阵显式报错。</summary>
	public static double[] ParseMatrix(float[] values, string source)
	{
		if (values == null || values.Length != 9)
		{
			throw new InvalidOperationException(
				$"尺度转换 {source} 矩阵元素数不是 9（原厂只接受 9 个 float 行优先 3×3 齐次）");
		}
		double[] matrix = new double[9];
		for (int i = 0; i < 9; i++)
		{
			matrix[i] = values[i];
			if (double.IsNaN(matrix[i]) || double.IsInfinity(matrix[i]))
			{
				throw new InvalidOperationException($"尺度转换 {source} 矩阵第 {i} 个元素不是有限数");
			}
		}
		if (Math.Abs(matrix[6]) > 1e-6 || Math.Abs(matrix[7]) > 1e-6 || Math.Abs(matrix[8] - 1.0) > 1e-6)
		{
			throw new InvalidOperationException(
				$"尺度转换 {source} 矩阵不是仿射齐次矩阵：第三行应为 [0 0 1]，实际 [{matrix[6]},{matrix[7]},{matrix[8]}]");
		}
		return matrix;
	}

	public static double[] Invert(double[] matrix)
	{
		double a = matrix[0], b = matrix[1], c = matrix[2];
		double d = matrix[3], e = matrix[4], f = matrix[5];
		double det = a * e - b * d;
		if (Math.Abs(det) < 1e-12)
		{
			throw new InvalidOperationException(
				$"尺度转换矩阵不可逆：线性块行列式 {det.ToString(CultureInfo.InvariantCulture)} 接近 0");
		}
		double inv = 1.0 / det;
		return new[]
		{
			e * inv, -b * inv, (b * f - c * e) * inv,
			-d * inv, a * inv, (c * d - a * f) * inv,
			0.0, 0.0, 1.0
		};
	}

	/// <summary>结果参数分解（逆变换口径，与标定转换一致）。</summary>
	public static void Decompose(double[] matrix, out double translateX, out double translateY,
		out double rotate, out double scale, out double skew, out double aspect)
	{
		double[] inverse = Invert(matrix);
		translateX = inverse[2];
		translateY = inverse[5];
		rotate = Math.Atan2(inverse[3], inverse[0]) * 180.0 / Math.PI;
		double s = PixelScale(matrix);
		if (s < 1e-12)
		{
			throw new InvalidOperationException("尺度转换矩阵线性块尺度为 0，无法给出 Scale");
		}
		scale = 1.0 / s;
		double col0X = matrix[0], col0Y = matrix[3];
		double col1X = matrix[1], col1Y = matrix[4];
		double len0 = Math.Sqrt(col0X * col0X + col0Y * col0Y);
		double len1 = Math.Sqrt(col1X * col1X + col1Y * col1Y);
		if (len1 < 1e-12)
		{
			throw new InvalidOperationException("尺度转换矩阵第二列模长为 0，无法给出 Aspect");
		}
		aspect = len0 / len1;
		double cosAngle = (col0X * col1X + col0Y * col1Y) / (len0 * len1);
		cosAngle = Math.Max(-1.0, Math.Min(1.0, cosAngle));
		skew = Math.Acos(cosAngle) * 180.0 / Math.PI - 90.0;
	}
}
