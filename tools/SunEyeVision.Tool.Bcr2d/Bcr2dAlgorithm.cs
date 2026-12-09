using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;
using MediaPixelFormats = System.Windows.Media.PixelFormats;

namespace SunEyeVision.Tool.Bcr2d;

/// <summary>一条已解码的二维码结果（像素口径，角度为度）。</summary>
internal sealed class Bcr2dCode
{
	public int Status;

	public string Text;

	public double AngleDeg;

	public double Ppm;

	public double CenterX;

	public double CenterY;

	public double Width;

	public double Height;

	public double BoxAngleDeg;
}

/// <summary>二维码运行参数（全部来自 IMVS2dBcrModuAlgorithm.xml / AlgorithmTab.xml）。</summary>
internal sealed class Bcr2dOptions
{
	public bool QrCode;

	public bool DmCode;

	public int LocCodeNum;

	public int MinBarSize;

	public int MaxBarSize;

	public int SampleLevel;

	public int Mirror;

	public int Polarity;

	public int EdgeType;

	public int DistortionFlag;

	public int WaitingTime;

	public int AppMode;

	public int Rectangle;

	public bool NumLimitEnable;

	public int NumLimitLow;

	public int NumLimitHigh;

	public bool VerifyEnable;
}

/// <summary>
/// 二维码识别算法（HALCON 链路）。
///
/// 原厂证据：
///   - QRCode/DMCode 开关，默认全开（IMVS2dBcrModuAlgorithm.xml:48-55）。
///   - Polarity：dark=0/bright=1/both=2（AlgorithmTab.xml:64-91；IVmBcr2d.h:24-35）。
///   - EdgeType：continuous=0/discrete=1/allmode=2（AlgorithmTab.xml:92-119；IVmBcr2d.h:38-49）。
///   - Mirror：Off=0/On=1/Both=2（AlgorithmTab.xml:209-236；IVmBcr2d.h:52-63）。
///   - DistortionFlag：Off=0/On=1（AlgorithmTab.xml:237-258；IVmBcr2d.h:66-74）。
///   - AppMode：Normal=0/Pro=1/Fast=2（AlgorithmTab.xml:270-297；IVmBcr2d.h:77-88）。
///   - Rectangle（DM 类型）：Square=0/Rectangle=1/AllMode=2（AlgorithmTab.xml:298-325；IVmBcr2d.h:91-102）。
///   - LocCodeNum 1..1000（AlgorithmTab.xml:53-63）、SampleLevel 1..8（:164-174）、
///     Min/MaxBarSize 40..1000（:175-208）。
///
/// HALCON 映射（本仓口径）：
///   QRCode→"QR Code"，DMCode→"Data Matrix ECC 200"；每类单独建模后合并，保证参数（shape）只作用于 DM。
///   Polarity→"polarity"：0 "dark_on_light"、1 "light_on_dark"、2 "any"。
///   Mirror→"mirrored"：0 "no"、1 "yes"、2 "any"。
///   Rectangle→DM "symbol_shape"：0 "square"、1 "rectangle"、2 "any"
///   （HALCON create_data_code_2d_model 的 DM 参数名是 symbol_shape，不是 shape；实测 shape/symbol_shape_hint 等都会 #8831）。
///   PPM 取 get_data_code_2d_results 的 "module_width"（实测 module_size 不是合法结果名，会 #8831）。
///   Rect 由 smallest_rectangle2_xld 给出。
///
/// 未迁移/未映射：字符验证（VerifyEnable…）开启即抛 NotSupportedException；
/// EdgeType/DistortionFlag/AppMode/MinBarSize/MaxBarSize/WaitingTime 无可靠 HALCON 等价参数，
/// 只解析不参与计算（见交付报告「未映射参数」）；EstVersion（原厂「评估版本」）无稳定等价字段，输出 0。
/// </summary>
internal static class Bcr2dAlgorithm
{
	/// <summary>数量判据：NumLimitEnable 时要求数量落在 [Low,High]。</summary>
	public static bool CountAccepted(int codeNum, Bcr2dOptions options)
	{
		if (!options.NumLimitEnable)
		{
			return true;
		}
		return codeNum >= options.NumLimitLow && codeNum <= options.NumLimitHigh;
	}

	public static bool Passed(IList<Bcr2dCode> codes, Bcr2dOptions options)
	{
		return codes.Count > 0 && CountAccepted(codes.Count, options);
	}

	/// <summary>字符验证语义无逐字证据：开启即显式拒绝。</summary>
	public static void EnsureVerificationSupported(bool verifyEnable)
	{
		if (verifyEnable)
		{
			throw new NotSupportedException(
				"二维码字符验证（VerifyEnable/NumVerifyEnable/SmallAlphabetVerify/BigAlphabetVerify/" +
				"SpecialCharVerify/UserStringVerify）尚未迁移：原厂字符集判定语义未取得逐字证据");
		}
	}

	/// <summary>启用的 HALCON 模型类型：QR 在前、DM 在后（对应 AlgorithmTab 的控件顺序）。</summary>
	public static List<string> BuildModelTypes(Bcr2dOptions options)
	{
		List<string> types = new List<string>();
		if (options.QrCode)
		{
			types.Add("QR Code");
		}
		if (options.DmCode)
		{
			types.Add("Data Matrix ECC 200");
		}
		if (types.Count == 0)
		{
			throw new InvalidOperationException("二维码未启用任何码制（QRCode/DMCode 全为 False）");
		}
		return types;
	}

	public static string ToPolarity(int value)
	{
		switch (value)
		{
			case 0:
				return "dark_on_light";
			case 1:
				return "light_on_dark";
			case 2:
				return "any";
			default:
				throw new ArgumentOutOfRangeException(nameof(value), $"极性取值 {value} 不在 0..2（IMVS2dBcrModuAlgorithmTab.xml:72-89）");
		}
	}

	public static string ToMirror(int value)
	{
		switch (value)
		{
			case 0:
				return "no";
			case 1:
				return "yes";
			case 2:
				return "any";
			default:
				throw new ArgumentOutOfRangeException(nameof(value), $"镜像取值 {value} 不在 0..2（IMVS2dBcrModuAlgorithmTab.xml:217-234）");
		}
	}

	public static string ToShape(int value)
	{
		switch (value)
		{
			case 0:
				return "square";
			case 1:
				return "rectangle";
			case 2:
				return "any";
			default:
				throw new ArgumentOutOfRangeException(nameof(value), $"DM 类型取值 {value} 不在 0..2（IMVS2dBcrModuAlgorithmTab.xml:306-323）");
		}
	}

	/// <summary>执行识别；结果按 LocCodeNum 截断。</summary>
	public static List<Bcr2dCode> Run(ImageData source, Bcr2dRoi roi, Bcr2dOptions options)
	{
		EnsureVerificationSupported(options.VerifyEnable);
		List<string> modelTypes = BuildModelTypes(options);
		int factor = Math.Max(1, options.SampleLevel);

		List<Bcr2dCode> results = new List<Bcr2dCode>();
		HObject gray = null;
		HObject work = null;
		try
		{
			gray = BarcodeImage2d.ToGrayImage(source);
			work = BarcodeImage2d.SubSample(gray, factor);
			if (roi != null && !roi.IsFull)
			{
				Bcr2dRoi scaled = roi.Scale(1.0 / factor);
				HObject reduced = BarcodeImage2d.ReduceToBox(work, scaled);
				work.Dispose();
				work = reduced;
			}

			foreach (string modelType in modelTypes)
			{
				if (results.Count >= options.LocCodeNum)
				{
					break;
				}
				RunOneModel(modelType, work, options, factor, options.LocCodeNum - results.Count, results);
			}
			return results;
		}
		finally
		{
			if (work != null)
			{
				work.Dispose();
			}
			if (gray != null)
			{
				gray.Dispose();
			}
		}
	}

	private static void RunOneModel(string modelType, HObject image, Bcr2dOptions options, int factor, int remaining, List<Bcr2dCode> results)
	{
		HTuple handle = null;
		HObject symbols = null;
		try
		{
			HTuple names = new HTuple("polarity", "mirrored");
			HTuple values = new HTuple(ToPolarity(options.Polarity), ToMirror(options.Mirror));
			if (modelType == "Data Matrix ECC 200")
			{
				names = names.TupleConcat("symbol_shape");
				values = values.TupleConcat(ToShape(options.Rectangle));
			}
			HOperatorSet.CreateDataCode2dModel(new HTuple(modelType), names, values, out handle);
			HOperatorSet.FindDataCode2d(image, out symbols, handle, new HTuple(), new HTuple(),
				out HTuple resultHandles, out HTuple decoded);
			if (decoded == null || decoded.Length == 0)
			{
				return;
			}
			HOperatorSet.GetDataCode2dResults(handle, resultHandles, "module_width", out HTuple modules);
			HOperatorSet.CountObj(symbols, out HTuple symbolCount);
			int count = Math.Min(decoded.Length, Math.Min(symbolCount.I, remaining));
			for (int i = 0; i < count; i++)
			{
				HOperatorSet.SelectObj(symbols, out HObject symbol, i + 1);
				try
				{
					HOperatorSet.SmallestRectangle2Xld(symbol, out HTuple row, out HTuple col,
						out HTuple phi, out HTuple length1, out HTuple length2);
					results.Add(new Bcr2dCode
					{
						Status = 1,
						Text = decoded[i].S,
						AngleDeg = RadToDeg(phi.D),
						Ppm = modules[i].D * factor,
						CenterX = col.D * factor,
						CenterY = row.D * factor,
						Width = length1.D * 2.0 * factor,
						Height = length2.D * 2.0 * factor,
						BoxAngleDeg = RadToDeg(phi.D)
					});
				}
				finally
				{
					symbol.Dispose();
				}
			}
		}
		finally
		{
			if (handle != null)
			{
				HOperatorSet.ClearDataCode2dModel(handle);
				handle.Dispose();
			}
			if (symbols != null)
			{
				symbols.Dispose();
			}
		}
	}

	private static double RadToDeg(double radians)
	{
		return radians * 180.0 / Math.PI;
	}
}

/// <summary>二维码检测区域（像素口径；IsFull 时整幅图）。</summary>
internal sealed class Bcr2dRoi
{
	public bool IsFull = true;

	public double CenterX;

	public double CenterY;

	public double Width;

	public double Height;

	public double AngleDeg;

	public static Bcr2dRoi Full()
	{
		return new Bcr2dRoi { IsFull = true };
	}

	public Bcr2dRoi Scale(double factor)
	{
		if (IsFull)
		{
			return this;
		}
		return new Bcr2dRoi
		{
			IsFull = false,
			CenterX = CenterX * factor,
			CenterY = CenterY * factor,
			Width = Width * factor,
			Height = Height * factor,
			AngleDeg = AngleDeg
		};
	}
}

/// <summary>输入图像 → HALCON MONO8 图像；彩色按 ITU-R BT.601 近似转灰。</summary>
internal static class BarcodeImage2d
{
	public static HObject ToGrayImage(ImageData image)
	{
		byte[] gray = ToGrayBytes(image);
		GCHandle handle = GCHandle.Alloc(gray, GCHandleType.Pinned);
		try
		{
			HOperatorSet.GenImage1(out HObject result, "byte", (int)image.Width, (int)image.Height, handle.AddrOfPinnedObject());
			return result;
		}
		finally
		{
			handle.Free();
		}
	}

	internal static byte[] ToGrayBytes(ImageData image)
	{
		int width = (int)image.Width;
		int height = (int)image.Height;
		int pixels = width * height;
		byte[] source = image.ImageBuffer ?? throw new InvalidOperationException("二维码输入图像缓冲为空");
		if (image.PixelFormat == MediaPixelFormats.Gray8)
		{
			if (source.Length < pixels)
			{
				throw new InvalidOperationException($"二维码输入缓冲 {source.Length} 字节，不足 MONO8 {width}x{height}");
			}
			byte[] gray = new byte[pixels];
			Array.Copy(source, gray, pixels);
			return gray;
		}

		byte[] result = new byte[pixels];
		if (image.PixelFormat == MediaPixelFormats.Bgr24)
		{
			for (int i = 0; i < pixels; i++)
			{
				int o = i * 3;
				result[i] = (byte)((source[o] * 29 + source[o + 1] * 150 + source[o + 2] * 77) >> 8);
			}
			return result;
		}
		if (image.PixelFormat == MediaPixelFormats.Rgb24)
		{
			for (int i = 0; i < pixels; i++)
			{
				int o = i * 3;
				result[i] = (byte)((source[o] * 77 + source[o + 1] * 150 + source[o + 2] * 29) >> 8);
			}
			return result;
		}
		if (image.PixelFormat == MediaPixelFormats.Bgra32 || image.PixelFormat == MediaPixelFormats.Pbgra32)
		{
			for (int i = 0; i < pixels; i++)
			{
				int o = i * 4;
				result[i] = (byte)((source[o] * 29 + source[o + 1] * 150 + source[o + 2] * 77) >> 8);
			}
			return result;
		}
		throw new NotSupportedException(
			$"二维码不支持像素格式 {image.PixelFormat}（已支持 Gray8/Bgr24/Rgb24/Bgra32）");
	}

	public static HObject SubSample(HObject image, int factor)
	{
		if (factor <= 1)
		{
			return image.Clone();
		}
		HOperatorSet.ZoomImageFactor(image, out HObject zoomed, 1.0 / factor, 1.0 / factor, "constant");
		return zoomed;
	}

	public static HObject ReduceToBox(HObject image, Bcr2dRoi roi)
	{
		HOperatorSet.GenRectangle2(out HObject region, roi.CenterY, roi.CenterX,
			roi.AngleDeg * Math.PI / 180.0, roi.Width / 2.0, roi.Height / 2.0);
		try
		{
			HOperatorSet.ReduceDomain(image, region, out HObject reduced);
			return reduced;
		}
		finally
		{
			region.Dispose();
		}
	}
}
