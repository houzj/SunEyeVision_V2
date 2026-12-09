using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SunEyeVision.Tool.SinglePointMapAlign;

/// <summary>
/// 标定矩阵口径（实机取证 artifacts/vm-evidence/calib-matrix-findings.md §2）：
/// 9 个 float 行优先 3×3 齐次 [m00 m01 m02 m10 m11 m12 m20 m21 m22]，第三行恒 [0 0 1]；
/// 图像(pixel)→物理(world)。.iwcal = 36 字节 9×float32 LE。
/// </summary>
internal static class CalibMatrix
{
	public static double[] Parse(IReadOnlyList<float> values, string source)
	{
		if (values == null || values.Count != 9)
		{
			throw new InvalidOperationException(
				$"单点映射对位 {source} 矩阵元素数不是 9（原厂只接受 9 个 float 行优先 3×3 齐次）");
		}
		double[] matrix = new double[9];
		for (int i = 0; i < 9; i++)
		{
			matrix[i] = values[i];
			if (double.IsNaN(matrix[i]) || double.IsInfinity(matrix[i]))
			{
				throw new InvalidOperationException($"单点映射对位 {source} 矩阵第 {i} 个元素不是有限数");
			}
		}
		if (Math.Abs(matrix[6]) > 1e-6 || Math.Abs(matrix[7]) > 1e-6 || Math.Abs(matrix[8] - 1.0) > 1e-6)
		{
			throw new InvalidOperationException(
				$"单点映射对位 {source} 矩阵不是仿射齐次矩阵：第三行应为 [0 0 1]");
		}
		return matrix;
	}

	public static void Transform(double[] matrix, double x, double y, out double outX, out double outY)
	{
		double w = matrix[6] * x + matrix[7] * y + matrix[8];
		if (Math.Abs(w) < 1e-12)
		{
			throw new InvalidOperationException(
				$"单点映射对位齐次坐标 w={w.ToString(CultureInfo.InvariantCulture)} 接近 0，无法归一化");
		}
		outX = (matrix[0] * x + matrix[1] * y + matrix[2]) / w;
		outY = (matrix[3] * x + matrix[4] * y + matrix[5]) / w;
	}

	/// <summary>矩阵方向符号：det(linear)&gt;0 取 +1，否则 -1（原厂 IsRightCoorA 计算口径）。</summary>
	public static int DirectionSign(double[] matrix)
	{
		double det = matrix[0] * matrix[4] - matrix[1] * matrix[3];
		return det > 0.0 ? 1 : -1;
	}

	public static double[] LoadIwcal(string path)
	{
		string extension = Path.GetExtension(path) ?? string.Empty;
		if (!string.Equals(extension, ".iwcal", StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException(
				$"单点映射对位不支持标定文件格式 {extension}：本实现只支持 .iwcal（36 字节 9×float32），.xml 布局未取证");
		}
		if (!File.Exists(path))
		{
			throw new FileNotFoundException($"单点映射对位标定文件不存在：{path}", path);
		}
		byte[] bytes = File.ReadAllBytes(path);
		if (bytes.Length != 36)
		{
			throw new InvalidOperationException(
				$"单点映射对位 .iwcal 长度 {bytes.Length} 字节，原厂样本固定 36 字节（9×float32 LE）");
		}
		float[] values = new float[9];
		for (int i = 0; i < 9; i++)
		{
			values[i] = BitConverter.ToSingle(bytes, i * 4);
		}
		return Parse(values, Path.GetFileName(path));
	}
}
