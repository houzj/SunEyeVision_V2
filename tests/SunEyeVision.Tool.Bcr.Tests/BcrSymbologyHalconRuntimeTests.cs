using System;
using System.Collections.Generic;
using SunEyeVision.Data;
using SunEyeVision.Tool.Bcr;
using Xunit;
using ZXing;
using ZXing.Common;
using ZXing.Rendering;

namespace SunEyeVision.Tool.Bcr.Tests;

/// <summary>
/// 真实 HALCON 运行链自测（本机许可走硬件加密狗，运行时可用）。
///
/// 用测试专用 ZXing.Net 生成 CODE128 / EAN-13 / Code93 / ITF25 / Codabar 的真实可解码图，
/// 再交给工具自身的 find_bar_code 链解码，断言内容、码制枚举、模块宽度（PPM）与角度。
/// ZXing 仅加入本测试工程，不进产品或工具程序集。
/// </summary>
public class BcrSymbologyHalconRuntimeTests
{
	[Fact]
	public void Run_OnGeneratedCode128_DecodesExpectedText()
	{
		AssertDecoded(BarcodeFormat.CODE_128, "ABC-1234", "ABC-1234", BcrAlgorithm.TypeCode128, code128: true);
	}

	[Fact]
	public void Run_OnGeneratedEan13_DecodesExpectedText()
	{
		// 输入 12 位，校验位由 EAN-13 规则算出为 7。
		AssertDecoded(BarcodeFormat.EAN_13, "590123412345", "5901234123457", BcrAlgorithm.TypeEan13, ean: true);
	}

	[Fact]
	public void Run_OnGeneratedCode93_DecodesExpectedText()
	{
		AssertDecoded(BarcodeFormat.CODE_93, "CODE93-TEST", "CODE93-TEST", BcrAlgorithm.TypeCode93, code93: true);
	}

	[Fact]
	public void Run_OnGeneratedItf25_DecodesExpectedText()
	{
		AssertDecoded(BarcodeFormat.ITF, "1234567890", "1234567890", BcrAlgorithm.TypeItf25, itf25: true);
	}

	[Fact]
	public void Run_OnGeneratedCodabar_DecodesExpectedText()
	{
		AssertDecoded(BarcodeFormat.CODABAR, "A12345B", "A12345B", BcrAlgorithm.TypeCodabar, codabar: true);
	}

	private static void AssertDecoded(BarcodeFormat format, string payload, string expectedText, int expectedType,
		bool code39 = false, bool code128 = false, bool code93 = false, bool codabar = false, bool ean = false, bool itf25 = false)
	{
		ImageData image = BuildBarcodeImage(format, payload);
		BcrOptions options = new BcrOptions
		{
			Code39 = code39,
			Code128 = code128,
			Code93 = code93,
			Codabar = codabar,
			Ean = ean,
			Itf25 = itf25,
			BarNum = 10,
			PreSampleLevel = 1,
			NumLimitEnable = false,
			VerifyEnable = false
		};

		List<BcrCode> codes = BcrAlgorithm.Run(image, BcrRoi.Full(), options);

		Assert.NotEmpty(codes);
		BcrCode code = codes[0];
		Assert.Equal(expectedText, code.Text.Trim('*'));
		Assert.Equal(expectedType, code.CodeType);
		Assert.InRange(Math.Abs(code.AngleDeg), 0.0, 5.0);
		Assert.InRange(code.Ppm, 0.5, 20.0);
		Assert.True(code.Width > 100.0, $"条码宽度过小：{code.Width}");
	}

	/// <summary>ZXing 生成 BGRA 像素数据 → 单通道 MONO8（黑白条取蓝通道即可）。</summary>
	private static ImageData BuildBarcodeImage(BarcodeFormat format, string payload)
	{
		BarcodeWriterPixelData writer = new BarcodeWriterPixelData
		{
			Format = format,
			Options = new EncodingOptions
			{
				Width = 600,
				Height = 140,
				Margin = 20,
				PureBarcode = true
			}
		};
		PixelData pixels = writer.Write(payload);
		int width = pixels.Width;
		int height = pixels.Height;
		byte[] gray = new byte[width * height];
		for (int i = 0; i < gray.Length; i++)
		{
			gray[i] = pixels.Pixels[i * 4];
		}
		return new ImageData(width, height, gray, "gray8");
	}
}
