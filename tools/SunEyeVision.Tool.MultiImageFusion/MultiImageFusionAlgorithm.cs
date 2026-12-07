using System;

namespace SunEyeVision.Tool.MultiImageFusion;

/// <summary>
/// 多图融合运行参数（键与 IMVSMultiImageFusionModuAlgorithm.xml / IMVSMultiImageFusionModuAlgorithmTab.xml 一致）。
/// </summary>
internal sealed class FusionOptions
{
	/// <summary>1 反射 / 2 阴影 / 3 全部（EnumEntry Value：Albedo=1, Shade=2, All=3）。</summary>
	public int ResultType;

	/// <summary>滤波尺寸，最小值 1（AlgorithmTab KernelSize MinValue=0x1）。</summary>
	public int KernelSize;

	/// <summary>增强使能：关闭时阴影图自适应拉伸，开启时按 BackgroundBrightness/ContrastCoef 手动调节。</summary>
	public bool EnhanceEnable;

	/// <summary>背景亮度 0~255，越大阴影图背景越黑（帮助页“背景亮度”）。</summary>
	public int BackgroundBrightness;

	/// <summary>对比系数 1~1000，越大阴影越明显（帮助页“对比系数”）。</summary>
	public int ContrastCoef;

	/// <summary>方向增强类型：0 无 / 1 X 方向 / 2 Y 方向。</summary>
	public int DirEnhanceType;

	/// <summary>方向增强等级 1~255。</summary>
	public int DirEnhanceLevel;

	/// <summary>光晕去除等级 0~8（帮助页：4 幅建议 3，8 幅建议 5）。</summary>
	public int HalationRemoveLevel;
}

/// <summary>
/// 融合结果。按 ResultType 只填充被请求的图像，未请求的输出为 null。
/// </summary>
internal sealed class FusionResult
{
	public byte[] Albedo;

	public byte[] Shading;

	public int ImageCount;
}

/// <summary>
/// 光度立体（photometric stereo）融合。
///
/// 已取证的语义（帮助页 GUID-0C25D7F2 与模块包声明）：
/// - 输入 3~8 幅不同光照角度/亮度的灰度图（帮助页“使用限制”：只支持灰度图，务必输入 3 至 8 张）；
/// - 每幅图带 Distribution（分布角）与 Irradiation（照射角）两个 float：
///   分布角为俯视视角下“图像中心指向右侧方向”与“光线在水平成像平面的投影方向”的夹角，
///   0° 光线从右侧射入、90° 从顶部射入、180° 从左侧射入；
///   照射角为侧视视角下相机光轴与入射光线的夹角（帮助页 GUID-64805238 图像配置 n）；
/// - 输出反射图像（Albedo）与阴影图像（Shading）；EnhanceEnable=false 时阴影图自适应，
///   true 时用背景亮度/对比系数手动调节；方向增强只对阴影图有效；
///   光晕去除等级越大反射图像越暗。
///
/// 推算部分（原厂核心在原生 IMVSMultiImageFusionModu.dll 内，公式未公开，待真机对照）：
/// - 采用 Lambertian 光度立体：I_i = ρ · (N · L_i)，用最小二乘求 g = ρN，ρ = |g|、N = g/ρ；
/// - 光晕去除按等级扣除各像素最暗通道的一个比例（等级/8），实现“等级越大反射越暗”；
/// - 阴影图取单位法向与默认光照方向（左上前方）的点积，方向增强把该光照方向偏向 X/Y 轴；
/// - 滤波尺寸为方框平滑半径 k/2；自适应拉伸按 0.5%/99.5% 分位映射到 0~255。
/// </summary>
internal static class MultiImageFusionAlgorithm
{
	private const double DegToRad = Math.PI / 180.0;

	public static FusionResult Run(int width, int height, byte[][] images, double[] distributionDeg, double[] irradiationDeg, FusionOptions options)
	{
		if (images == null || images.Length < 3 || images.Length > 8)
		{
			throw new ArgumentException($"多图融合需要 3 至 8 幅图像，实际 {images?.Length ?? 0} 幅");
		}
		if (distributionDeg == null || irradiationDeg == null || distributionDeg.Length != images.Length || irradiationDeg.Length != images.Length)
		{
			throw new ArgumentException("多图融合的光照角度数量必须与图像数量一致");
		}

		double[][] lights = BuildLights(distributionDeg, irradiationDeg);
		double[] inverse = InvertNormalMatrix(lights);
		bool wantAlbedo = options.ResultType == 1 || options.ResultType == 3;
		bool wantShading = options.ResultType == 2 || options.ResultType == 3;
		if (!wantAlbedo && !wantShading)
		{
			throw new NotSupportedException($"多图融合输出类型 {options.ResultType} 不受支持（原厂取值 1/2/3）");
		}

		byte[] albedo = wantAlbedo ? new byte[width * height] : null;
		byte[] shadingRaw = wantShading ? new byte[width * height] : null;
		double halationScale = Math.Clamp(options.HalationRemoveLevel, 0, 8) / 8.0;
		double[] relight = BuildRelightDirection(options);
		double[] intensities = new double[images.Length];

		for (int y = 0; y < height; y++)
		{
			int row = y * width;
			for (int x = 0; x < width; x++)
			{
				int index = row + x;
				double minIntensity = double.MaxValue;
				for (int i = 0; i < images.Length; i++)
				{
					double value = images[i][index] / 255.0;
					intensities[i] = value;
					if (value < minIntensity)
					{
						minIntensity = value;
					}
				}

				double bx = 0;
				double by = 0;
				double bz = 0;
				double floor = halationScale * minIntensity;
				for (int i = 0; i < images.Length; i++)
				{
					double value = intensities[i] - floor;
					if (value < 0)
					{
						value = 0;
					}
					bx += lights[i][0] * value;
					by += lights[i][1] * value;
					bz += lights[i][2] * value;
				}

				double gx = inverse[0] * bx + inverse[1] * by + inverse[2] * bz;
				double gy = inverse[3] * bx + inverse[4] * by + inverse[5] * bz;
				double gz = inverse[6] * bx + inverse[7] * by + inverse[8] * bz;
				double rho = Math.Sqrt(gx * gx + gy * gy + gz * gz);

				if (wantAlbedo)
				{
					albedo[index] = ToByte(rho * 255.0);
				}

				if (wantShading)
				{
					double nx = 0;
					double ny = 0;
					double nz = 1;
					if (rho > 1e-9)
					{
						nx = gx / rho;
						ny = gy / rho;
						nz = gz / rho;
					}
					double shade = nx * relight[0] + ny * relight[1] + nz * relight[2];
					if (shade < 0)
					{
						shade = 0;
					}
					if (shade > 1)
					{
						shade = 1;
					}
					shadingRaw[index] = ToByte(shade * 255.0);
				}
			}
		}

		if (wantShading)
		{
			int radius = Math.Max(0, options.KernelSize) / 2;
			if (radius > 0)
			{
				shadingRaw = BoxBlur(shadingRaw, width, height, radius);
			}
			if (options.EnhanceEnable)
			{
				Enhance(shadingRaw, options.BackgroundBrightness, options.ContrastCoef);
			}
			else
			{
				AdaptiveStretch(shadingRaw);
			}
		}

		return new FusionResult
		{
			Albedo = albedo,
			Shading = shadingRaw,
			ImageCount = images.Length
		};
	}

	/// <summary>
	/// 分布角/照射角 → 相机坐标系单位光向量。x 向右、y 向下、z 指向相机（图像坐标）。
	/// 分布角 0° 从右侧射入、90° 从顶部射入、180° 从左侧射入；照射角为光轴与入射光线夹角。
	/// </summary>
	private static double[][] BuildLights(double[] distributionDeg, double[] irradiationDeg)
	{
		double[][] lights = new double[distributionDeg.Length][];
		for (int i = 0; i < distributionDeg.Length; i++)
		{
			double azimuth = distributionDeg[i] * DegToRad;
			double polar = irradiationDeg[i] * DegToRad;
			double horizontal = Math.Sin(polar);
			lights[i] = new[]
			{
				horizontal * Math.Cos(azimuth),
				-horizontal * Math.Sin(azimuth),
				Math.Cos(polar)
			};
		}
		return lights;
	}

	/// <summary>拟合 3×3 正规矩阵并求逆，光线方向退化（共线）时直接报错。</summary>
	private static double[] InvertNormalMatrix(double[][] lights)
	{
		double a11 = 0, a12 = 0, a13 = 0, a22 = 0, a23 = 0, a33 = 0;
		foreach (double[] light in lights)
		{
			a11 += light[0] * light[0];
			a12 += light[0] * light[1];
			a13 += light[0] * light[2];
			a22 += light[1] * light[1];
			a23 += light[1] * light[2];
			a33 += light[2] * light[2];
		}

		double c11 = a22 * a33 - a23 * a23;
		double c12 = a13 * a23 - a12 * a33;
		double c13 = a12 * a23 - a13 * a22;
		double det = a11 * c11 + a12 * c12 + a13 * c13;
		if (Math.Abs(det) < 1e-9)
		{
			throw new InvalidOperationException("多图融合的光照方向退化（分布角/照射角组合无法构成三维基），请检查各幅图的分布角与照射角");
		}

		double c22 = a11 * a33 - a13 * a13;
		double c23 = a13 * a12 - a11 * a23;
		double c33 = a11 * a22 - a12 * a12;
		double inv = 1.0 / det;
		return new[]
		{
			c11 * inv, c12 * inv, c13 * inv,
			c12 * inv, c22 * inv, c23 * inv,
			c13 * inv, c23 * inv, c33 * inv
		};
	}

	/// <summary>默认光照来自左上前方（x 向左为负、y 向上为负）；方向增强把光照偏向对应轴。</summary>
	private static double[] BuildRelightDirection(FusionOptions options)
	{
		double x = -0.5;
		double y = -0.5;
		double z = 1.0;
		double bias = Math.Clamp(options.DirEnhanceLevel, 1, 255) / 255.0 * 2.0;
		if (options.DirEnhanceType == 1)
		{
			x -= bias;
		}
		else if (options.DirEnhanceType == 2)
		{
			y -= bias;
		}
		else if (options.DirEnhanceType != 0)
		{
			throw new NotSupportedException($"多图融合方向增强类型 {options.DirEnhanceType} 不受支持（原厂取值 0/1/2）");
		}
		double norm = Math.Sqrt(x * x + y * y + z * z);
		return new[] { x / norm, y / norm, z / norm };
	}

	private static byte[] BoxBlur(byte[] source, int width, int height, int radius)
	{
		byte[] horizontal = new byte[source.Length];
		byte[] result = new byte[source.Length];
		int window = radius * 2 + 1;
		for (int y = 0; y < height; y++)
		{
			int row = y * width;
			int sum = 0;
			for (int x = -radius; x <= radius; x++)
			{
				sum += source[row + Math.Clamp(x, 0, width - 1)];
			}
			for (int x = 0; x < width; x++)
			{
				horizontal[row + x] = (byte)(sum / window);
				int add = Math.Clamp(x + radius + 1, 0, width - 1);
				int remove = Math.Clamp(x - radius, 0, width - 1);
				sum += source[row + add] - source[row + remove];
			}
		}
		for (int x = 0; x < width; x++)
		{
			int sum = 0;
			for (int y = -radius; y <= radius; y++)
			{
				sum += horizontal[Math.Clamp(y, 0, height - 1) * width + x];
			}
			for (int y = 0; y < height; y++)
			{
				result[y * width + x] = (byte)(sum / window);
				int add = Math.Clamp(y + radius + 1, 0, height - 1) * width + x;
				int remove = Math.Clamp(y - radius, 0, height - 1) * width + x;
				sum += horizontal[add] - horizontal[remove];
			}
		}
		return result;
	}

	/// <summary>增强使能：out = clamp((raw - 背景亮度) × 对比系数 / 100)。</summary>
	private static void Enhance(byte[] shading, int backgroundBrightness, int contrastCoef)
	{
		int brightness = Math.Clamp(backgroundBrightness, 0, 255);
		double contrast = Math.Clamp(contrastCoef, 1, 1000) / 100.0;
		for (int i = 0; i < shading.Length; i++)
		{
			double value = (shading[i] - brightness) * contrast;
			shading[i] = ToByte(value);
		}
	}

	/// <summary>自适应：把 0.5% 与 99.5% 分位之间的值线性拉伸到 0~255。</summary>
	private static void AdaptiveStretch(byte[] shading)
	{
		int[] histogram = new int[256];
		foreach (byte value in shading)
		{
			histogram[value]++;
		}
		long total = shading.Length;
		long lowTarget = Math.Max(0, (long)(total * 0.005));
		long highTarget = Math.Max(0, total - (long)(total * 0.005));
		int low = 0;
		int high = 255;
		long running = 0;
		for (int v = 0; v < 256; v++)
		{
			running += histogram[v];
			if (running > lowTarget)
			{
				low = v;
				break;
			}
		}
		running = 0;
		for (int v = 0; v < 256; v++)
		{
			running += histogram[v];
			if (running >= highTarget)
			{
				high = v;
				break;
			}
		}
		if (high <= low)
		{
			return;
		}
		double scale = 255.0 / (high - low);
		for (int i = 0; i < shading.Length; i++)
		{
			shading[i] = ToByte((shading[i] - low) * scale);
		}
	}

	private static byte ToByte(double value)
	{
		if (value <= 0)
		{
			return 0;
		}
		if (value >= 255)
		{
			return 255;
		}
		return (byte)Math.Round(value);
	}
}
