using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;
using MediaPixelFormats = System.Windows.Media.PixelFormats;

namespace SunEyeVision.Tool.Bcr;

/// <summary>一条已解码的一维码结果（像素口径，角度为度）。</summary>
internal sealed class BcrCode
{
	public int Status;

	public string Text;

	/// <summary>MVD_1DCODE_TYPE 值（MVD_AlgoParamDefine.h:327-340）。</summary>
	public int CodeType;

	public double AngleDeg;

	public double Ppm;

	public double CenterX;

	public double CenterY;

	public double Width;

	public double Height;

	public double BoxAngleDeg;
}

/// <summary>一维码运行参数（全部来自 IMVSBcrModuAlgorithm.xml / AlgorithmTab.xml）。</summary>
internal sealed class BcrOptions
{
	public bool Code39;

	public bool Code128;

	public bool Codabar;

	public bool Ean;

	public bool Itf25;

	public bool Code93;

	public int BarNum;

	public int PreSampleLevel;

	public int LocWinSize;

	public int SegQuietW;

	public int DfkMinSize;

	public int DfkMaxSize;

	public int WaitingTime;

	public bool NumLimitEnable;

	public int NumLimitLow;

	public int NumLimitHigh;

	public bool VerifyEnable;
}

/// <summary>一维码制映射项：本仓启用的码制 + 对应 HALCON CodeType 名。</summary>
internal sealed class BcrCodeType
{
	public BcrCodeType(int vmType, string halconType)
	{
		VmType = vmType;
		HalconType = halconType;
	}

	public int VmType { get; }

	public string HalconType { get; }
}

/// <summary>
/// 一维条码识别算法（HALCON 链路）。
///
/// 原厂证据：
///   - 六个码制开关 CODE39/CODE128/CODABAR/EAN/ITF25/CODE93，默认全开（IMVSBcrModuAlgorithm.xml:11-42/59-66）。
///   - 条码个数 BarNum 1..200（IMVSBcrModuAlgorithmTab.xml:85-95；反编译范围 1..200）。
///   - 码制输出枚举：EAN8=1、UPCE=2、UPCA=3、EAN13=4、ISBN13=5、CODABAR=6、ITF25=7、CODE39=8、CODE93=9、CODE128=10
///     （Development/V4.x/Includes/MVD_AlgoParamDefine.h:327-340）。
///   - CodeStatus/CodeStr/CodeType/CodeAngle/PPM/Rect 端口（IMVSBcrModu.xml:80-98）。
///
/// HALCON 映射（本仓口径，码制名按 HALCON find_bar_code 的 CodeType 字面量）：
///   CODE39→"Code 39"，CODE128→"Code 128"，CODE93→"Code 93"，CODABAR→"Codabar"，
///   EAN→"EAN-13"+"EAN-8"，ITF25→"2/5 Interleaved"。
///   PPM 取 get_bar_code_result 的 "element_size"（最小模块像素宽，即 pixels per module）。
///   CodeAngle 取 "orientation"（弧度→度）；Rect 由 smallest_rectangle2 给出。
///
/// 未迁移分支：字符验证（VerifyEnable 及其子开关）语义无逐字证据，开启时显式抛 NotSupportedException。
/// LocWinSize/WaitingTime 在 HALCON 无等价物，保留参数但不参与计算（见交付报告「未映射参数」）。
/// </summary>
internal static class BcrAlgorithm
{
	/// <summary>MVD_1DCODE_TYPE 值（MVD_AlgoParamDefine.h:329-340）。</summary>
	public const int TypeNone = 0;
	public const int TypeEan8 = 1;
	public const int TypeCodabar = 6;
	public const int TypeItf25 = 7;
	public const int TypeCode39 = 8;
	public const int TypeCode93 = 9;
	public const int TypeCode128 = 10;
	public const int TypeEan13 = 4;

	/// <summary>按开关生成启用的码制列表；顺序固定，便于结果稳定。</summary>
	public static List<BcrCodeType> BuildCodeTypes(BcrOptions options)
	{
		List<BcrCodeType> types = new List<BcrCodeType>();
		if (options.Code39)
		{
			types.Add(new BcrCodeType(TypeCode39, "Code 39"));
		}
		if (options.Code128)
		{
			types.Add(new BcrCodeType(TypeCode128, "Code 128"));
		}
		if (options.Code93)
		{
			types.Add(new BcrCodeType(TypeCode93, "Code 93"));
		}
		if (options.Codabar)
		{
			types.Add(new BcrCodeType(TypeCodabar, "Codabar"));
		}
		if (options.Ean)
		{
			types.Add(new BcrCodeType(TypeEan13, "EAN-13"));
			types.Add(new BcrCodeType(TypeEan8, "EAN-8"));
		}
		if (options.Itf25)
		{
			types.Add(new BcrCodeType(TypeItf25, "2/5 Interleaved"));
		}
		if (types.Count == 0)
		{
			throw new InvalidOperationException("一维条码未启用任何码制（CODE39/CODE128/CODE93/CODABAR/EAN/ITF25 全为 False）");
		}
		return types;
	}

	/// <summary>HALCON decoded_types 字面量 → MVD_1DCODE_TYPE；未知码制返回 0。</summary>
	public static int ToVmCodeType(string halconType)
	{
		if (string.IsNullOrEmpty(halconType))
		{
			return TypeNone;
		}
		switch (halconType)
		{
			case "Code 39":
				return TypeCode39;
			case "Code 128":
			case "GS1-128":
				return TypeCode128;
			case "Code 93":
				return TypeCode93;
			case "Codabar":
				return TypeCodabar;
			case "EAN-13":
				return TypeEan13;
			case "EAN-8":
				return TypeEan8;
			case "2/5 Interleaved":
			case "2/5 Industrial":
				return TypeItf25;
			default:
				return TypeNone;
		}
	}

	/// <summary>数量判据：NumLimitEnable 时要求数量落在 [Low,High]（ResultShow 页 Number Check/Range）。</summary>
	public static bool CountAccepted(int codeNum, BcrOptions options)
	{
		if (!options.NumLimitEnable)
		{
			return true;
		}
		return codeNum >= options.NumLimitLow && codeNum <= options.NumLimitHigh;
	}

	/// <summary>整体判定：至少一个码且通过数量判据。</summary>
	public static bool Passed(IList<BcrCode> codes, BcrOptions options)
	{
		return codes.Count > 0 && CountAccepted(codes.Count, options);
	}

	/// <summary>字符验证语义无逐字证据：开启即显式拒绝，不吞掉。</summary>
	public static void EnsureVerificationSupported(bool verifyEnable)
	{
		if (verifyEnable)
		{
			throw new NotSupportedException(
				"一维条码字符验证（VerifyEnable/NumVerifyEnable/SmallAlphabetVerify/BigAlphabetVerify/" +
				"SpecialCharVerify/UserStringVerify）尚未迁移：原厂字符集判定语义未取得逐字证据");
		}
	}

	/// <summary>执行识别；调用方负责释放返回符号区域。返回按原厂 BarNum 截断后的结果。</summary>
	public static List<BcrCode> Run(ImageData source, BcrRoi roi, BcrOptions options)
	{
		EnsureVerificationSupported(options.VerifyEnable);
		List<BcrCodeType> types = BuildCodeTypes(options);
		int factor = Math.Max(1, options.PreSampleLevel);

		HObject gray = null;
		HObject work = null;
		HObject reduced = null;
		HObject symbols = null;
		HTuple handle = null;
		try
		{
			gray = BarcodeImage.ToGrayImage(source);
			work = BarcodeImage.SubSample(gray, factor);
			if (roi != null && !roi.IsFull)
			{
				BcrRoi scaled = roi.Scale(1.0 / factor);
				reduced = BarcodeImage.ReduceToBox(work, scaled);
				gray.Dispose();
				gray = null;
				work.Dispose();
				work = reduced;
				reduced = null;
			}

			HOperatorSet.CreateBarCodeModel(new HTuple(), new HTuple(), out handle);
			// DfkMinSize/DfkMaxSize（去伪过滤尺寸）、SegQuietW（静区宽度）、LocWinSize（检测窗口）与
			// WaitingTime 的数值单位/语义未取得可验证证据，不映射到 HALCON 参数，避免按错误单位收紧
			// element_size_min 把正常条码过滤掉；它们只解析、不参与计算（见交付报告「未映射参数」）。

			HTuple halconTypes = new HTuple();
			foreach (BcrCodeType type in types)
			{
				halconTypes = halconTypes.TupleConcat(type.HalconType);
			}
			HOperatorSet.FindBarCode(work, out symbols, handle, halconTypes, out HTuple decoded);
			if (decoded == null || decoded.Length == 0)
			{
				return new List<BcrCode>();
			}

			HOperatorSet.GetBarCodeResult(handle, "all", "decoded_types", out HTuple decodedTypes);
			// 结果名是 "element_size"（实测 HALCON 24.05 returns 最小模块像素宽）；"element_size_min"
			// 是 create/set_bar_code_param 的参数名而非结果名，取结果会抛 #1303。
			HOperatorSet.GetBarCodeResult(handle, "all", "element_size", out HTuple elementSizes);
			HOperatorSet.GetBarCodeResult(handle, "all", "orientation", out HTuple orientations);
			HOperatorSet.CountObj(symbols, out HTuple symbolCount);

			int count = Math.Min(decoded.Length, Math.Min(symbolCount.I, options.BarNum));
			List<BcrCode> results = new List<BcrCode>(count);
			for (int i = 0; i < count; i++)
			{
				HOperatorSet.SelectObj(symbols, out HObject region, i + 1);
				try
				{
					HOperatorSet.SmallestRectangle2(region, out HTuple row, out HTuple col,
						out HTuple phi, out HTuple length1, out HTuple length2);
					results.Add(new BcrCode
					{
						Status = 1,
						Text = decoded[i].S,
						CodeType = ToVmCodeType(decodedTypes[i].S),
						AngleDeg = RadToDeg(orientations[i].D),
						Ppm = elementSizes[i].D * factor,
						CenterX = col.D * factor,
						CenterY = row.D * factor,
						Width = length1.D * 2.0 * factor,
						Height = length2.D * 2.0 * factor,
						BoxAngleDeg = RadToDeg(phi.D)
					});
				}
				finally
				{
					region.Dispose();
				}
			}
			return results;
		}
		finally
		{
			if (handle != null)
			{
				HOperatorSet.ClearBarCodeModel(handle);
				handle.Dispose();
			}
			if (symbols != null)
			{
				symbols.Dispose();
			}
			if (reduced != null)
			{
				reduced.Dispose();
			}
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

	private static double RadToDeg(double radians)
	{
		return radians * 180.0 / Math.PI;
	}
}

/// <summary>一维码检测区域（像素口径；IsFull 时整幅图）。</summary>
internal sealed class BcrRoi
{
	public bool IsFull = true;

	public double CenterX;

	public double CenterY;

	public double Width;

	public double Height;

	public double AngleDeg;

	public static BcrRoi Full()
	{
		return new BcrRoi { IsFull = true };
	}

	public BcrRoi Scale(double factor)
	{
		if (IsFull)
		{
			return this;
		}
		return new BcrRoi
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

/// <summary>输入图像 → HALCON MONO8 图像；HALCON 只接受单通道，彩色按 ITU-R BT.601 近似转灰。</summary>
internal static class BarcodeImage
{
	/// <summary>调用方负责释放返回图像。</summary>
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
		byte[] source = image.ImageBuffer ?? throw new InvalidOperationException("一维条码输入图像缓冲为空");
		if (image.PixelFormat == MediaPixelFormats.Gray8)
		{
			if (source.Length < pixels)
			{
				throw new InvalidOperationException($"一维条码输入缓冲 {source.Length} 字节，不足 MONO8 {width}x{height}");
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
			$"一维条码不支持像素格式 {image.PixelFormat}（已支持 Gray8/Bgr24/Rgb24/Bgra32）");
	}

	/// <summary>降采样：PreSampleLevel 1..8（IMVSBcrModuAlgorithmTab.xml:96-106）。</summary>
	public static HObject SubSample(HObject image, int factor)
	{
		if (factor <= 1)
		{
			return image.Clone();
		}
		HOperatorSet.ZoomImageFactor(image, out HObject zoomed, 1.0 / factor, 1.0 / factor, "constant");
		return zoomed;
	}

	/// <summary>把域缩到矩形 ROI；矩形按像素中心口径（与 CaliperEdge 的 ROI 解释一致）。</summary>
	public static HObject ReduceToBox(HObject image, BcrRoi roi)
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
