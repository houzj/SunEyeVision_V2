using System;
using System.Collections.Generic;
using System.Globalization;

namespace SunEyeVision.Tool.CalibTransform;

/// <summary>
/// 标定转换算法（原厂 Calculation/IMVSCalibTransformModu）。
///
/// 矩阵口径沿用实机取证（artifacts/vm-evidence/calib-matrix-findings.md §2）：
/// 9 个 float 行优先 3×3 齐次 [m00 m01 m02 m10 m11 m12 m20 m21 m22]，m20=m21=0、m22=1，
/// [x' y' 1]ᵀ = M·[x y 1]ᵀ，平移在第 3 列；矩阵方向为图像(pixel) → 物理(world)，反向必须求逆。
///
/// 原厂执行链：CIMVSCalibTransformModu::Process → ProcessAlg（MVDCalibTransCpp 标定转换 +
/// MVDMatrixToParamCpp 矩阵分解）→ ProcessOutput（IMVSCalibTransformModu.dll:0x18000CE20 附近）。
/// 参数页「输入方式」按点/按坐标只决定 UI 显示，算法一律读 Input Point 的 ImagePointX/Y 数组。
/// 坐标类型 CoordType：0=图像坐标（输入图像、输出物理），1=物理坐标（输入物理、输出图像，走逆矩阵）。
/// 结果参数按原厂「结果显示」口径取逆变换：TranslateX/Y = -M⁻¹·t，Rotate = -θ，Scale = 1/s，
/// Skew/Aspect 由线性块列向量夹角与模长给出（与 calib-matrix-findings.md 用例表逐值对齐）。
/// </summary>
internal static class CalibTransformAlgorithm
{
	public const int CoordImage = 0;
	public const int CoordPhysical = 1;

	/// <summary>像素当量：线速度 s = sqrt(|det(linear)|)，单位「物理量/像素」。</summary>
	public static double PixelScale(double[] matrix)
	{
		double det = matrix[0] * matrix[4] - matrix[1] * matrix[3];
		return Math.Sqrt(Math.Abs(det));
	}

	/// <summary>读取并校验 9 个 float 的标定矩阵；非法矩阵显式报错，不静默回退。</summary>
	public static double[] ParseMatrix(IReadOnlyList<float> values, string source)
	{
		if (values == null)
		{
			throw new InvalidOperationException($"标定转换缺少标定矩阵（{source}）");
		}
		if (values.Count != 9)
		{
			throw new InvalidOperationException(
				$"标定转换 {source} 矩阵元素数为 {values.Count}，原厂只接受 9 个 float（行优先 3×3 齐次）");
		}
		double[] matrix = new double[9];
		for (int i = 0; i < 9; i++)
		{
			matrix[i] = values[i];
			if (double.IsNaN(matrix[i]) || double.IsInfinity(matrix[i]))
			{
				throw new InvalidOperationException($"标定转换 {source} 矩阵第 {i} 个元素不是有限数");
			}
		}
		if (Math.Abs(matrix[6]) > 1e-6 || Math.Abs(matrix[7]) > 1e-6 || Math.Abs(matrix[8] - 1.0) > 1e-6)
		{
			throw new InvalidOperationException(
				$"标定转换 {source} 矩阵不是仿射齐次矩阵：第三行应为 [0 0 1]，实际 [{matrix[6]},{matrix[7]},{matrix[8]}]");
		}
		return matrix;
	}

	/// <summary>3×3 齐次矩阵求逆（仿射矩阵，第三行恒为 [0 0 1]）。</summary>
	public static double[] Invert(double[] matrix)
	{
		if (matrix == null || matrix.Length != 9)
		{
			throw new ArgumentException("标定转换求逆要求 9 个元素的 3×3 矩阵", nameof(matrix));
		}
		double a = matrix[0], b = matrix[1], c = matrix[2];
		double d = matrix[3], e = matrix[4], f = matrix[5];
		double det = a * e - b * d;
		if (Math.Abs(det) < 1e-12)
		{
			throw new InvalidOperationException(
				$"标定转换矩阵不可逆：线性块行列式 {det.ToString(CultureInfo.InvariantCulture)} 接近 0");
		}
		double inv = 1.0 / det;
		double[] result = new double[9];
		result[0] = e * inv;
		result[1] = -b * inv;
		result[2] = (b * f - c * e) * inv;
		result[3] = -d * inv;
		result[4] = a * inv;
		result[5] = (c * d - a * f) * inv;
		result[6] = 0.0;
		result[7] = 0.0;
		result[8] = 1.0;
		return result;
	}

	/// <summary>齐次变换单点；w 接近 0 时显式报错（原厂「Calib Transform Param error. z[%f]」）。</summary>
	public static void TransformPoint(double[] matrix, double x, double y, out double outX, out double outY)
	{
		double w = matrix[6] * x + matrix[7] * y + matrix[8];
		if (Math.Abs(w) < 1e-12)
		{
			throw new InvalidOperationException(
				$"标定转换齐次坐标 w={w.ToString(CultureInfo.InvariantCulture)} 接近 0，无法归一化（原厂报 Calib Transform Param error）");
		}
		outX = (matrix[0] * x + matrix[1] * y + matrix[2]) / w;
		outY = (matrix[3] * x + matrix[4] * y + matrix[5]) / w;
	}

	/// <summary>矩阵线性块的旋转角（度），按图像坐标 y 向下视角：atan2(m10, m00)。</summary>
	public static double RotationDegrees(double[] matrix)
	{
		return Math.Atan2(matrix[3], matrix[0]) * 180.0 / Math.PI;
	}

	/// <summary>
	/// 结果参数分解（原厂「结果显示」= 逆变换口径）：
	/// TranslateX/Y = -M⁻¹ 的平移，Rotate = 逆变换旋转角，Scale = 1/s，Aspect = 列模长比，
	/// Skew = 两列夹角相对 90° 的偏移（度）。
	/// 用例校验：M=[2,-2,0, 2,2,0, 0,0,1] → Rotate=-45、Scale=0.353553、Skew=0、Aspect=1。
	/// </summary>
	public static void Decompose(double[] matrix, out double translateX, out double translateY,
		out double rotate, out double scale, out double skew, out double aspect)
	{
		double[] inverse = Invert(matrix);
		translateX = inverse[2];
		translateY = inverse[5];
		rotate = RotationDegrees(inverse);

		double s = PixelScale(matrix);
		if (s < 1e-12)
		{
			throw new InvalidOperationException("标定转换矩阵线性块尺度为 0，无法给出 Scale");
		}
		scale = 1.0 / s;

		double col0X = matrix[0], col0Y = matrix[3];
		double col1X = matrix[1], col1Y = matrix[4];
		double len0 = Math.Sqrt(col0X * col0X + col0Y * col0Y);
		double len1 = Math.Sqrt(col1X * col1X + col1Y * col1Y);
		if (len1 < 1e-12)
		{
			throw new InvalidOperationException("标定转换矩阵第二列模长为 0，无法给出 Aspect");
		}
		aspect = len0 / len1;
		double cosAngle = (col0X * col1X + col0Y * col1Y) / (len0 * len1);
		cosAngle = Math.Max(-1.0, Math.Min(1.0, cosAngle));
		double between = Math.Acos(cosAngle) * 180.0 / Math.PI;
		skew = between - 90.0;
	}
}
