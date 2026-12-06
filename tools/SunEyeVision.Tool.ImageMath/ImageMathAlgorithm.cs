using System;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ImageMath;

/// <summary>图像运算参数快照（一次执行内不变）。</summary>
internal sealed class ImageMathOptions
{
	public int ArithmeticType;  // 1..31，见 IMVSImageMathModuAlgorithmTab.xml ArithmeticType 枚举
	public double K1;           // ImageK1
	public double K2;           // ImageK2
	public double C;            // ImageC
}

/// <summary>
/// 图像运算（原厂 ImageProcessing/IMVSImageMathModu）。
///
/// 运算定义逐条取自原厂帮助 Applications/Help/CH/GUID-B6C0B945-4D0D-4F6F-B3E8-30008651C53C.html 表 3
/// （1 图像加/2 图像减/3 绝对差/4 最大值/5 最小值/6 均值/7 与/8 或/9 异或/
/// 10 k1*I1+k2*I2+C /11 k1*I1+C /12 I1+C /13 I1-C /14 C-I1 /15 乘 /16 除 /17 I1/C /18 C/I1 /
/// 19 I1&&C /20 I1||C /21 I1^C /22 图与常数最大 /23 图与常数最小 /24 图与常数均值 /25 |I1-C| /
/// 26 与非 /27 或非 /28 !(I1&&C) /29 !(I1||C) /30 (I1-(I2+C))&gt;=0?255:0 /31 反之）。
/// 帮助「使用限制」：仅支持全图运算，不能指定 ROI；两图分辨率必须一致，否则运行失败。
/// 参数键与原生 dll 字符串一致：ArithmeticType / ImageK1 / ImageK2 / ImageC。
/// </summary>
internal static class ImageMathAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;

	public static ImageData Run(ImageData image1, ImageData image2, ImageMathOptions options)
	{
		if (image1?.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(image1));
		}
		if (image1.DetailedPixelFormat != Mono8PixelFormat || (image2 != null && image2.DetailedPixelFormat != Mono8PixelFormat))
		{
			throw new NotSupportedException(
				$"图像运算当前只迁移了 Mono8 输入（图像1 {image1.DetailedPixelFormat} / 图像2 {image2?.DetailedPixelFormat}）");
		}
		bool needsSecond = options.ArithmeticType <= 10
			|| options.ArithmeticType == 15
			|| options.ArithmeticType == 16
			|| options.ArithmeticType == 26
			|| options.ArithmeticType == 27
			|| options.ArithmeticType == 30
			|| options.ArithmeticType == 31;
		if (needsSecond && image2?.ImageBuffer == null)
		{
			throw new InvalidOperationException($"图像运算类型 {options.ArithmeticType} 需要图像2（InputImage2.InImage2）");
		}
		if (needsSecond && (image1.Width != image2.Width || image1.Height != image2.Height))
		{
			throw new InvalidOperationException(
				$"图像运算要求两张图分辨率一致（图像1 {image1.Width}x{image1.Height}，图像2 {image2.Width}x{image2.Height}）");
		}

		byte[] a = image1.ImageBuffer;
		byte[] b = image2?.ImageBuffer;
		int length = image1.Width * image1.Height;
		byte[] buffer = new byte[length];
		double k1 = options.K1;
		double k2 = options.K2;
		double c = options.C;
		int ci = (int)Math.Clamp(Math.Round(c), 0, 255);
		for (int i = 0; i < length; i++)
		{
			double i1 = a[i];
			double i2 = b == null ? 0 : b[i];
			double value;
			switch (options.ArithmeticType)
			{
				case 1: value = i1 + i2; break;
				case 2: value = i1 - i2; break;
				case 3: value = Math.Abs(i1 - i2); break;
				case 4: value = Math.Max(i1, i2); break;
				case 5: value = Math.Min(i1, i2); break;
				case 6: value = (i1 + i2) / 2.0; break;
				case 7: value = (i1 != 0 || i2 != 0) ? 255 : 0; break;
				case 8: value = (i1 != 0 && i2 != 0) ? 255 : 0; break;
				case 9: value = ((i1 != 0) == (i2 != 0)) ? 255 : 0; break;
				case 10: value = k1 * i1 + k2 * i2 + c; break;
				case 11: value = k1 * i1 + c; break;
				case 12: value = i1 + c; break;
				case 13: value = i1 - c; break;
				case 14: value = c - i1; break;
				case 15: value = i1 * i2; break;
				case 16: value = i2 == 0 ? 0 : i1 / i2; break;
				case 17: value = c == 0 ? 0 : i1 / c; break;
				case 18: value = i1 == 0 ? 0 : c / i1; break;
				case 19: value = (((int)i1 & ci) > 0) ? 255 : 0; break;
				case 20: value = (((int)i1 | ci) > 0) ? 255 : 0; break;
				case 21: value = (((int)i1 ^ ci) > 0) ? 255 : 0; break;
				case 22: value = Math.Max(i1, c); break;
				case 23: value = Math.Min(i1, c); break;
				case 24: value = (i1 + c) / 2.0; break;
				case 25: value = Math.Abs(i1 - c); break;
				case 26: value = (((int)i1 & (int)i2) > 0) ? 0 : 255; break;
				case 27: value = (((int)i1 | (int)i2) > 0) ? 0 : 255; break;
				case 28: value = (((int)i1 & ci) > 0) ? 0 : 255; break;
				case 29: value = (((int)i1 | ci) > 0) ? 0 : 255; break;
				case 30: value = (i1 - (i2 + c)) >= 0 ? 255 : 0; break;
				case 31: value = (i1 - (i2 + c)) >= 0 ? 0 : 255; break;
				default:
					throw new NotSupportedException($"图像运算类型 {options.ArithmeticType} 不受支持（原厂取值 1..31）");
			}
			buffer[i] = (byte)Math.Clamp((int)Math.Round(value), 0, 255);
		}

		return new ImageData
		{
			Width = image1.Width,
			Height = image1.Height,
			ImageBuffer = buffer,
			Size = buffer.Length,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
	}
}
