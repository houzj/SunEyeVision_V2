using System;
using System.Collections.Generic;

namespace SunEyeVision.Tool.CameraMap;

/// <summary>
/// 相机映射算法（原厂 Calibration/IMVSCameraMapModu，算法实现为 MVDCameraMapCpp.dll + MVD_Algorithm.dll）。
///
/// 原厂链路证据（IMVSCameraMapModu.dll，SHA256 9455BC13…，反编译产物在
/// artifacts/decompile/Calibration-CameraMap/）：
///   1. CIMVSCameraMapModu::GetProcessInput @0x18000a710 读 8 组
///      TargetPointX/Y{n}（示教点）与 ObjectPointX/Y{n}（运行点），要求同组 4 个端口值个数一致且各为 1；
///      TargetPoint 存入 this+0x60、ObjectPoint 存入 this+0x68。
///   2. CIMVSCameraMapModu::ProcessAlg @0x18000bd20 / ProcessCalibMatrix @0x18000c200
///      按 (object, target) 顺序调用 ICameraMapBasicParam::AddAlignPairPoint，再 Run。
///   3. ICameraMapResult::GetTargetMatrix 取 9 个 float（行优先 3×3），
///      CIMVSCameraMapModu::WriteCalibFile @0x18000d450 直接 fwrite 36 字节（无头无尾）。
///   4. 结果表口径：ScaleX/ScaleY 取 ICameraMapResult::GetRatioX/GetRatioY（@0x180002340/0x180002350），
///      Translate/Rotate/Scale/Skew/Aspect 取 MVDMatrixToParamCpp 的 IMatrixToParamResult
///      （CIMVSCameraMapModu::ProcessOutput @0x18000c450 的端口写入顺序 + Getter 偏移 +8/+0xc/+0x10/+0x14/+0x18/+0x1c）。
///
/// 实机标定语义（docs 第 91 节，2026-12-09）：
///   写盘矩阵为「示教点 → 运行点」的 3×3 齐次矩阵，行优先 [m00 m01 m02 m10 m11 m12 m20 m21 m22]，
///   点变换 [x' y' 1]ᵀ = M·[x y 1]ᵀ；结果表「平移」是反变换偏移、「尺度」= 1/s。
///
/// 输出字段公式由 MVDMatrixToParamCpp.dll 黑盒实测反推（同一 SDK 版本 2025-04-14，
/// 用例见 tests/SunEyeVision.Tool.CameraMap.Tests）：设目标矩阵 A=[[m00,m01],[m10,m11]]、t=(m02,m12)、
/// det=m00·m11−m01·m10：
///   ScaleX  = √(m00²+m10²)（第 1 列范数）        ScaleY = √(m01²+m11²)
///   TranslateX/Y = −A⁻¹·t
///   Rotate  = −atan2(m10, m11)（det&lt;0 时取 π−atan2(m10,m11)，归一化到 (−π,π]）
///   Scale   = √(m10²+m11²)/|det|
///   Skew    = atan2(m01,m00)+atan2(m10,m11)
///   Aspect  = m01==0 ? 0 : √(m00²+m01²)/√(m10²+m11²)
/// Aspect 的 m01==0 分支由 SDK 实测得到，原厂算法体（MVD_Algorithm.dll case 0x6b）未逐行反编译，登记为低置信。
/// </summary>
internal static class CameraMapAlgorithm
{
	/// <summary>原厂最少 2 对点（CameraMapCpp.h:30「至少2对，最多32对」；Process 在 0 对时返回 0xE0000309）。</summary>
	internal const int MinimumPairCount = 2;

	/// <summary>声明包只开放 8 组端口（IMVSCameraMapModu.xml:29-127，AlgorithmTab.xml AddButton MaxCount=8）。</summary>
	internal const int MaximumPairCount = 8;

	/// <summary>HomoFreedom 枚举（IMVSCameraMapModuCs.dll CameraMapParam.HomoFreedomEnum：Perspective=1、Affine、Similarity）。</summary>
	internal const int FreedomPerspective = 1;

	internal const int FreedomAffine = 2;

	internal const int FreedomSimilarity = 3;

	/// <summary>执行相机映射。示教点在前、运行点在后；返回写盘矩阵与结果表字段。</summary>
	public static CameraMapOutcome Run(CameraMapInput input)
	{
		if (input == null)
		{
			throw new ArgumentNullException(nameof(input));
		}

		if (input.HomoFreedom < FreedomPerspective || input.HomoFreedom > FreedomSimilarity)
		{
			throw new InvalidOperationException(
				$"相机映射参数 HomoFreedom={input.HomoFreedom} 越界（原厂 CameraMapParam.HomoFreedomEnum：1=Perspective、2=Affine、3=Similarity）。");
		}

		IReadOnlyList<CameraMapPair> pairs = input.Pairs;
		int count = pairs == null ? 0 : pairs.Count;
		if (count < MinimumPairCount)
		{
			throw new InvalidOperationException(
				$"相机映射至少需要 2 对点（当前 {count} 对）：CameraMapCpp.h:30「至少2对」；原厂 Process 在 0 对时返回 0xE0000309。");
		}
		if (count > MaximumPairCount)
		{
			throw new InvalidOperationException(
				$"相机映射最多 8 对点（当前 {count} 对）：声明包只开放 8 组端口（IMVSCameraMapModu.xml:29-127）。");
		}

		// 原厂把点数能确定的自由度作为上限：2 对 → 相似（4 参数）、3 对 → 仿射（6 参数）、≥4 对 → 按 HomoFreedom。
		int rank = count >= 4 ? FreedomRank(input.HomoFreedom) : Math.Min(FreedomRank(input.HomoFreedom), count - 1);

		float[] matrix;
		switch (rank)
		{
			case 1:
				matrix = FitSimilarity(pairs);
				break;
			case 2:
				matrix = FitAffine(pairs);
				break;
			default:
				matrix = FitPerspective(pairs);
				break;
		}

		CanonicalizeZeros(matrix);
		return BuildOutcome(matrix);
	}

	/// <summary>
	/// 把 -0.0 归一为 +0.0。相似变换在旋转角为 0 时 <c>-(s·sin0)</c> 会得到 -0.0（0x80000000），
	/// 而原厂 .iwcal 用例1 的 m01 是 +0.0（0x00000000）；.iwcal 按位比较，符号位必须一致。
	/// </summary>
	private static void CanonicalizeZeros(float[] matrix)
	{
		for (int i = 0; i < matrix.Length; i++)
		{
			if (matrix[i] == 0f)
			{
				matrix[i] = 0f;
			}
		}
	}

	/// <summary>HomoFreedom 数值越小自由度越高（1 透视 &gt; 2 仿射 &gt; 3 相似），这里换成 1/2/3 的秩。</summary>
	private static int FreedomRank(int homoFreedom)
	{
		switch (homoFreedom)
		{
			case FreedomSimilarity:
				return 1;
			case FreedomAffine:
				return 2;
			default:
				return 3;
		}
	}

	/// <summary>
	/// 相似变换（缩放+旋转+平移）最小二乘。用线性参数避免非线性迭代：
	///   x' = p·x − q·y + tx，y' = q·x + p·y + ty，其中 p=s·cosθ、q=s·sinθ。
	/// 拟合后按原厂 float 路径重建矩阵：s=√(p²+q²)（float）、θ=atan2(q,p)（float）、
	/// m=s·cosθ / s·sinθ（float 乘法）。实机 case2 的 1.9999999（0x3FFFFFFF）正来自该 float 路径。
	/// </summary>
	private static float[] FitSimilarity(IReadOnlyList<CameraMapPair> pairs)
	{
		double[,] normal = new double[4, 4];
		double[] rhs = new double[4];
		foreach (CameraMapPair pair in pairs)
		{
			double x = pair.Teach.X;
			double y = pair.Teach.Y;
			double u = pair.Run.X;
			double v = pair.Run.Y;
			double[] rowX = { x, -y, 1.0, 0.0 };
			double[] rowY = { y, x, 0.0, 1.0 };
			Accumulate(normal, rhs, rowX, u);
			Accumulate(normal, rhs, rowY, v);
		}

		double[] solution = Solve(normal, rhs, "相似变换（共线或重合点导致方程退化）");
		double p = solution[0];
		double q = solution[1];
		float scale = (float)Math.Sqrt((p * p) + (q * q));
		if (!(scale > 0.0f) || float.IsInfinity(scale) || float.IsNaN(scale))
		{
			throw new InvalidOperationException("相机映射相似变换解出零缩放：示教点退化（全部重合或两点重合）。");
		}

		float angle = (float)Math.Atan2(q, p);
		float cos = (float)Math.Cos(angle);
		float sin = (float)Math.Sin(angle);
		return new[]
		{
			(float)(scale * cos), (float)(-(scale * sin)), (float)solution[2],
			(float)(scale * sin), (float)(scale * cos), (float)solution[3],
			0f, 0f, 1f
		};
	}

	/// <summary>仿射变换最小二乘（6 参数），x' 与 y' 两组 3×3 正规方程独立求解。</summary>
	private static float[] FitAffine(IReadOnlyList<CameraMapPair> pairs)
	{
		double[,] normal = new double[3, 3];
		double[] rhsX = new double[3];
		double[] rhsY = new double[3];
		foreach (CameraMapPair pair in pairs)
		{
			double[] row = { pair.Teach.X, pair.Teach.Y, 1.0 };
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 3; j++)
				{
					normal[i, j] += row[i] * row[j];
				}
				rhsX[i] += row[i] * pair.Run.X;
				rhsY[i] += row[i] * pair.Run.Y;
			}
		}

		double[] cx = Solve(normal, rhsX, "仿射变换（点集共线导致方程退化）");
		double[] cy = Solve(normal, rhsY, "仿射变换（点集共线导致方程退化）");
		return new[]
		{
			(float)cx[0], (float)cx[1], (float)cx[2],
			(float)cy[0], (float)cy[1], (float)cy[2],
			0f, 0f, 1f
		};
	}

	/// <summary>
	/// 透视变换（8 参数，m22=1）直接线性变换。先做 Hartley 归一化再解 8×8 方程，
	/// 最后还原到原坐标。原厂对透视矩阵的结果字段分解无证据，输出字段仍按仿射分量计算（登记为未证实）。
	/// </summary>
	private static float[] FitPerspective(IReadOnlyList<CameraMapPair> pairs)
	{
		Normalize(pairs, out double teachScale, out double teachCx, out double teachCy,
			out double runScale, out double runCx, out double runCy);

		double[,] normal = new double[8, 8];
		double[] rhs = new double[8];
		foreach (CameraMapPair pair in pairs)
		{
			double x = (pair.Teach.X - teachCx) * teachScale;
			double y = (pair.Teach.Y - teachCy) * teachScale;
			double u = (pair.Run.X - runCx) * runScale;
			double v = (pair.Run.Y - runCy) * runScale;
			double[] rowU = { x, y, 1, 0, 0, 0, -u * x, -u * y };
			double[] rowV = { 0, 0, 0, x, y, 1, -v * x, -v * y };
			for (int i = 0; i < 8; i++)
			{
				for (int j = 0; j < 8; j++)
				{
					normal[i, j] += (rowU[i] * rowU[j]) + (rowV[i] * rowV[j]);
				}
				rhs[i] += (rowU[i] * u) + (rowV[i] * v);
			}
		}

		double[] h = Solve(normal, rhs, "透视变换（点集共线或过少导致方程退化）");
		double[,] normalized =
		{
			{ h[0], h[1], h[2] },
			{ h[3], h[4], h[5] },
			{ h[6], h[7], 1.0 }
		};

		// H_orig = inv(T_run) · H_norm · T_teach，其中 T 把原坐标映射到归一化坐标。
		double[,] teachT = { { teachScale, 0, -teachScale * teachCx }, { 0, teachScale, -teachScale * teachCy }, { 0, 0, 1 } };
		double[,] runInv = { { 1.0 / runScale, 0, runCx }, { 0, 1.0 / runScale, runCy }, { 0, 0, 1 } };
		double[,] matrix = Multiply(Multiply(runInv, normalized), teachT);

		double w = matrix[2, 2];
		if (Math.Abs(w) < 1e-12)
		{
			throw new InvalidOperationException("相机映射透视变换解出 m22≈0，无法归一化为 1（原厂 .iwcal 语义要求 m22=1）。");
		}

		float[] result = new float[9];
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				result[(i * 3) + j] = (float)(matrix[i, j] / w);
			}
		}
		return result;
	}

	/// <summary>Hartley 归一化：平移到质心、缩放到平均距离 √2。</summary>
	private static void Normalize(
		IReadOnlyList<CameraMapPair> pairs,
		out double teachScale, out double teachCx, out double teachCy,
		out double runScale, out double runCx, out double runCy)
	{
		double tcx = 0, tcy = 0, rcx = 0, rcy = 0;
		foreach (CameraMapPair pair in pairs)
		{
			tcx += pair.Teach.X;
			tcy += pair.Teach.Y;
			rcx += pair.Run.X;
			rcy += pair.Run.Y;
		}
		tcx /= pairs.Count; tcy /= pairs.Count; rcx /= pairs.Count; rcy /= pairs.Count;

		double tdist = 0, rdist = 0;
		foreach (CameraMapPair pair in pairs)
		{
			tdist += Math.Sqrt(Square(pair.Teach.X - tcx) + Square(pair.Teach.Y - tcy));
			rdist += Math.Sqrt(Square(pair.Run.X - rcx) + Square(pair.Run.Y - rcy));
		}
		tdist /= pairs.Count;
		rdist /= pairs.Count;
		if (tdist < 1e-12 || rdist < 1e-12)
		{
			throw new InvalidOperationException("相机映射透视变换的示教点或运行点全部重合，无法归一化。");
		}

		teachScale = Math.Sqrt(2.0) / tdist;
		runScale = Math.Sqrt(2.0) / rdist;
		teachCx = tcx; teachCy = tcy; runCx = rcx; runCy = rcy;
	}

	/// <summary>由写盘用的 float 矩阵（行优先 3×3）按原厂结果表口径生成各输出字段。</summary>
	private static CameraMapOutcome BuildOutcome(float[] matrix)
	{
		double m00 = matrix[0], m01 = matrix[1], m02 = matrix[2];
		double m10 = matrix[3], m11 = matrix[4], m12 = matrix[5];

		double det = (m00 * m11) - (m01 * m10);
		if (Math.Abs(det) < 1e-12)
		{
			throw new InvalidOperationException("相机映射矩阵行列式为 0（退化变换），无法计算平移/尺度。");
		}

		double scaleX = Math.Sqrt((m00 * m00) + (m10 * m10));
		double scaleY = Math.Sqrt((m01 * m01) + (m11 * m11));
		double row0 = Math.Sqrt((m00 * m00) + (m01 * m01));
		double row1 = Math.Sqrt((m10 * m10) + (m11 * m11));

		// 反变换平移：x = A⁻¹(x' − t)，偏移即 −A⁻¹t。
		double translateX = -(((m11 * m02) - (m01 * m12)) / det);
		double translateY = -(((-m10 * m02) + (m00 * m12)) / det);

		double rotate = Math.Atan2(m10, m11);
		rotate = det > 0 ? -rotate : Math.PI - rotate;
		rotate = WrapToPi(rotate);

		double scale = row1 / Math.Abs(det);
		double skew = Math.Atan2(m01, m00) + Math.Atan2(m10, m11);
		double aspect = m01 == 0.0 ? 0.0 : row0 / row1;

		return new CameraMapOutcome(
			matrix,
			scaleX,
			scaleY,
			translateX,
			translateY,
			rotate,
			scale,
			skew,
			aspect,
			calibStatus: 1);
	}

	private static double WrapToPi(double angle)
	{
		while (angle > Math.PI)
		{
			angle -= 2.0 * Math.PI;
		}
		while (angle <= -Math.PI)
		{
			angle += 2.0 * Math.PI;
		}
		return angle;
	}

	private static double Square(double value)
	{
		return value * value;
	}

	private static void Accumulate(double[,] normal, double[] rhs, double[] row, double value)
	{
		int n = row.Length;
		for (int i = 0; i < n; i++)
		{
			for (int j = 0; j < n; j++)
			{
				normal[i, j] += row[i] * row[j];
			}
			rhs[i] += row[i] * value;
		}
	}

	/// <summary>高斯消元（列主元）。奇异时抛出带上下文说明的异常。</summary>
	private static double[] Solve(double[,] matrix, double[] rhs, string context)
	{
		int n = rhs.Length;
		double[,] a = (double[,])matrix.Clone();
		double[] b = (double[])rhs.Clone();

		double maxAbs = 0;
		for (int i = 0; i < n; i++)
		{
			for (int j = 0; j < n; j++)
			{
				maxAbs = Math.Max(maxAbs, Math.Abs(a[i, j]));
			}
		}
		if (maxAbs <= 0)
		{
			throw new InvalidOperationException($"相机映射{context}：正规方程全零。");
		}

		double tolerance = 1e-12 * maxAbs;
		for (int column = 0; column < n; column++)
		{
			int pivot = column;
			for (int row = column + 1; row < n; row++)
			{
				if (Math.Abs(a[row, column]) > Math.Abs(a[pivot, column]))
				{
					pivot = row;
				}
			}
			if (Math.Abs(a[pivot, column]) <= tolerance)
			{
				throw new InvalidOperationException($"相机映射{context}：方程奇异（第 {column + 1} 个主元接近 0）。");
			}

			if (pivot != column)
			{
				for (int j = 0; j < n; j++)
				{
					(a[column, j], a[pivot, j]) = (a[pivot, j], a[column, j]);
				}
				(b[column], b[pivot]) = (b[pivot], b[column]);
			}

			double divisor = a[column, column];
			for (int j = column; j < n; j++)
			{
				a[column, j] /= divisor;
			}
			b[column] /= divisor;

			for (int row = 0; row < n; row++)
			{
				if (row == column)
				{
					continue;
				}
				double factor = a[row, column];
				if (factor == 0)
				{
					continue;
				}
				for (int j = column; j < n; j++)
				{
					a[row, j] -= factor * a[column, j];
				}
				b[row] -= factor * b[column];
			}
		}

		return b;
	}

	private static double[,] Multiply(double[,] left, double[,] right)
	{
		double[,] result = new double[3, 3];
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				double sum = 0;
				for (int k = 0; k < 3; k++)
				{
					sum += left[i, k] * right[k, j];
				}
				result[i, j] = sum;
			}
		}
		return result;
	}
}

/// <summary>一组标定点对：Teach=示教点（TargetPoint），Run=运行点（ObjectPoint）。</summary>
internal readonly struct CameraMapPair
{
	public CameraMapPair(CameraMapPoint teach, CameraMapPoint run)
	{
		Teach = teach;
		Run = run;
	}

	public CameraMapPoint Teach { get; }

	public CameraMapPoint Run { get; }
}

/// <summary>二维点。</summary>
internal readonly struct CameraMapPoint
{
	public CameraMapPoint(double x, double y)
	{
		X = x;
		Y = y;
	}

	public double X { get; }

	public double Y { get; }
}

/// <summary>相机映射输入：点对与自由度（HomoFreedom）。</summary>
internal sealed class CameraMapInput
{
	public CameraMapInput(IReadOnlyList<CameraMapPair> pairs, int homoFreedom)
	{
		Pairs = pairs;
		HomoFreedom = homoFreedom;
	}

	public IReadOnlyList<CameraMapPair> Pairs { get; }

	/// <summary>1=Perspective、2=Affine、3=Similarity（原厂默认 1）。</summary>
	public int HomoFreedom { get; }
}

/// <summary>相机映射结果：写盘矩阵（行优先 3×3 float）与结果表字段。</summary>
internal sealed class CameraMapOutcome
{
	public CameraMapOutcome(
		float[] matrix,
		double scaleX,
		double scaleY,
		double translateX,
		double translateY,
		double rotate,
		double scale,
		double skew,
		double aspect,
		int calibStatus)
	{
		Matrix = matrix;
		ScaleX = scaleX;
		ScaleY = scaleY;
		TranslateX = translateX;
		TranslateY = translateY;
		Rotate = rotate;
		Scale = scale;
		Skew = skew;
		Aspect = aspect;
		CalibStatus = calibStatus;
	}

	/// <summary>写盘矩阵，行优先 [m00 m01 m02 m10 m11 m12 m20 m21 m22]，示教点→运行点。</summary>
	public float[] Matrix { get; }

	public double ScaleX { get; }

	public double ScaleY { get; }

	/// <summary>反变换（运行点→示教点）的 X 偏移。</summary>
	public double TranslateX { get; }

	/// <summary>反变换（运行点→示教点）的 Y 偏移。</summary>
	public double TranslateY { get; }

	/// <summary>旋转，弧度。</summary>
	public double Rotate { get; }

	/// <summary>尺度 = 1/s。</summary>
	public double Scale { get; }

	public double Skew { get; }

	public double Aspect { get; }

	/// <summary>1=标定成功（原厂 CameraMapResult.CalibStatus 默认 0，ProcessAlg 成功置 1）。</summary>
	public int CalibStatus { get; }
}
