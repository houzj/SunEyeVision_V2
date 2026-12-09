using System;
using System.Collections.Generic;
using SunEyeVision.Data;
using SunEyeVision.Tool.Bcr2d;
using Xunit;
using ZXing;
using ZXing.Common;
using ZXing.Datamatrix;
using ZXing.QrCode;
using ZXing.Rendering;

namespace SunEyeVision.Tool.Bcr2d.Tests;

/// <summary>
/// 真实 HALCON 运行链自测（本机许可走硬件加密狗，运行时可用）。
///
/// 用测试专用 ZXing.Net 在内存里生成真实可解码的 QR / Data Matrix 图（黑白模块 + 静区），
/// 再交给工具自身的 find_data_code_2d 链解码，断言内容、模块尺寸（PPM）与位置。
/// ZXing 仅加入本测试工程，不进产品或工具程序集。
/// </summary>
public class Bcr2dHalconRuntimeTests
{
	private const string QrPayload = "HELLO-QR-2026";
	private const string DmPayload = "HELLO-DM-2026";
	private const int Size = 240;

	[Fact]
	public void Run_OnGeneratedQrCode_DecodesExpectedText()
	{
		ImageData image = BuildSymbolImage(BarcodeFormat.QR_CODE, QrPayload,
			new QrCodeEncodingOptions { Width = Size, Height = Size, Margin = 4 });
		Bcr2dOptions options = BuildOptions(qr: true, dm: false);

		List<Bcr2dCode> codes = Bcr2dAlgorithm.Run(image, Bcr2dRoi.Full(), options);

		Assert.NotEmpty(codes);
		Bcr2dCode code = codes[0];
		Assert.Equal(QrPayload, code.Text);
		Assert.InRange(code.Ppm, 2.0, 20.0);
		Assert.InRange(code.CenterX, Size / 2.0 - 8, Size / 2.0 + 8);
		Assert.InRange(code.CenterY, Size / 2.0 - 8, Size / 2.0 + 8);
		Assert.True(code.Width > 100.0, $"QR 宽度过小：{code.Width}");
		Assert.True(code.Height > 100.0, $"QR 高度过小：{code.Height}");
	}

	[Fact]
	public void Run_OnGeneratedDataMatrix_DecodesExpectedText()
	{
		ImageData image = BuildSymbolImage(BarcodeFormat.DATA_MATRIX, DmPayload,
			new DatamatrixEncodingOptions
			{
				Width = Size,
				Height = Size,
				Margin = 4,
				SymbolShape = ZXing.Datamatrix.Encoder.SymbolShapeHint.FORCE_SQUARE
			});
		Bcr2dOptions options = BuildOptions(qr: false, dm: true);

		List<Bcr2dCode> codes = Bcr2dAlgorithm.Run(image, Bcr2dRoi.Full(), options);

		Assert.NotEmpty(codes);
		Bcr2dCode code = codes[0];
		Assert.Equal(DmPayload, code.Text);
		Assert.InRange(code.Ppm, 1.0, 20.0);
		Assert.InRange(code.CenterX, Size / 2.0 - 8, Size / 2.0 + 8);
		Assert.InRange(code.CenterY, Size / 2.0 - 8, Size / 2.0 + 8);
		Assert.True(code.Width > 80.0, $"DataMatrix 宽度过小：{code.Width}");
		Assert.True(code.Height > 80.0, $"DataMatrix 高度过小：{code.Height}");
	}

	private static Bcr2dOptions BuildOptions(bool qr, bool dm)
	{
		return new Bcr2dOptions
		{
			QrCode = qr,
			DmCode = dm,
			LocCodeNum = 1,
			MinBarSize = 40,
			MaxBarSize = 1000,
			SampleLevel = 1,
			Mirror = 0,
			Polarity = 0,
			EdgeType = 0,
			DistortionFlag = 0,
			WaitingTime = 0,
			AppMode = 0,
			Rectangle = 0,
			NumLimitEnable = false,
			VerifyEnable = false
		};
	}

	/// <summary>ZXing 生成 BGRA 像素数据 → 单通道 MONO8（黑白模块取蓝通道即可）。</summary>
	private static ImageData BuildSymbolImage(BarcodeFormat format, string payload, EncodingOptions options)
	{
		BarcodeWriterPixelData writer = new BarcodeWriterPixelData
		{
			Format = format,
			Options = options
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
