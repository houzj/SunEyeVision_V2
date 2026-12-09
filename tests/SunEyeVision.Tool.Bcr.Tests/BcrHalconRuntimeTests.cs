using System;
using System.Collections.Generic;
using System.Text;
using SunEyeVision.Data;
using SunEyeVision.Tool.Bcr;
using Xunit;

namespace SunEyeVision.Tool.Bcr.Tests;

/// <summary>
/// 真实 HALCON 运行链自测（本机许可走硬件加密狗，运行时可用）。
///
/// 不依赖磁盘样例图：按 Code 39 的 3-of-9 编码表在内存里画出「*HELLO*」的黑白竖条，
/// 交给工具真实的 find_bar_code 链解码，断言解出的字符串/码制/角度/模块宽度与生成内容一致。
/// 编码表口径：每个字符 9 个元素（5 条 4 空）、3 个宽元素；这里用 12-bit 逻辑串
/// （1=窄条、11=宽条、0=窄空、00=宽空）逐模块 1 像素列绘制，字符间补 1 个窄空模块。
/// </summary>
public class BcrHalconRuntimeTests
{
	private const int NarrowModule = 4;
	private const int QuietZone = 40;
	private const int BarTop = 20;
	private const int BarBottom = 99;
	private const string Payload = "*HELLO*";

	/// <summary>Code 39 的 12-bit 逻辑编码（1=窄条模块、0=窄空模块；连续两个 1/0 即宽条/宽空）。</summary>
	private static readonly Dictionary<char, string> Code39 = new Dictionary<char, string>
	{
		['0'] = "101001101101",
		['1'] = "110100101011",
		['2'] = "101100101011",
		['3'] = "110110010101",
		['4'] = "101001101011",
		['5'] = "110100110101",
		['6'] = "101100110101",
		['7'] = "101001011011",
		['8'] = "110100101101",
		['9'] = "101100101101",
		['A'] = "110101001011",
		['B'] = "101101001011",
		['C'] = "110110100101",
		['D'] = "101011001011",
		['E'] = "110101100101",
		['F'] = "101101100101",
		['G'] = "101010011011",
		['H'] = "110101001101",
		['I'] = "101101001101",
		['J'] = "101011001101",
		['K'] = "110101010011",
		['L'] = "101101010011",
		['M'] = "110110101001",
		['N'] = "101011010011",
		['O'] = "110101101001",
		['P'] = "101101101001",
		['Q'] = "101010110011",
		['R'] = "110101011001",
		['S'] = "101101011001",
		['T'] = "101011011001",
		['U'] = "110010101011",
		['V'] = "100110101011",
		['W'] = "110011010101",
		['X'] = "100101101011",
		['Y'] = "110010110101",
		['Z'] = "100110110101",
		['-'] = "100101011011",
		['.'] = "110010101101",
		[' '] = "100110101101",
		['$'] = "100100100101",
		['/'] = "100100101001",
		['+'] = "100101001001",
		['%'] = "101001001001",
		['*'] = "100101101101"
	};

	[Fact]
	public void Run_OnGeneratedCode39_DecodesExpectedString()
	{
		ImageData image = BuildCode39Image(Payload);
		BcrOptions options = new BcrOptions
		{
			Code39 = true,
			Code128 = false,
			Code93 = false,
			Codabar = false,
			Ean = false,
			Itf25 = false,
			BarNum = 10,
			PreSampleLevel = 1,
			NumLimitEnable = false,
			VerifyEnable = false
		};

		List<BcrCode> codes = BcrAlgorithm.Run(image, BcrRoi.Full(), options);

		Assert.NotEmpty(codes);
		BcrCode code = codes[0];
		// HALCON 一般不返回起止符 *，用 Trim('*') 兼容两种口径。
		Assert.Equal("HELLO", code.Text.Trim('*'));
		Assert.Equal(BcrAlgorithm.TypeCode39, code.CodeType);
		Assert.InRange(Math.Abs(code.AngleDeg), 0.0, 5.0);
		// 模块宽度应接近窄模块 4px（find_bar_code 的 element_size_min）。
		Assert.InRange(code.Ppm, 2.0, 7.0);
		Assert.True(code.Width > 300.0, $"条码宽度过小：{code.Width}");
	}

	/// <summary>按 Code 39 编码表把「*HELLO*」画成灰度竖条图。</summary>
	private static ImageData BuildCode39Image(string payload)
	{
		int moduleCount = 0;
		for (int i = 0; i < payload.Length; i++)
		{
			moduleCount += 12;
			if (i < payload.Length - 1)
			{
				moduleCount += 1;
			}
		}

		int width = QuietZone * 2 + moduleCount * NarrowModule;
		int height = 120;
		byte[] buffer = new byte[width * height];
		for (int i = 0; i < buffer.Length; i++)
		{
			buffer[i] = 255;
		}

		int x = QuietZone;
		for (int i = 0; i < payload.Length; i++)
		{
			string pattern = Code39[payload[i]];
			foreach (char bit in pattern)
			{
				if (bit == '1')
				{
					PaintBar(buffer, width, x, BarTop, BarBottom);
				}
				x += NarrowModule;
			}
			if (i < payload.Length - 1)
			{
				x += NarrowModule; // 字符间窄空
			}
		}
		Assert.True(x <= width - QuietZone, $"生成的条码超出画布：x={x}, width={width}");
		return new ImageData(width, height, buffer, "gray8");
	}

	private static void PaintBar(byte[] buffer, int width, int left, int top, int bottom)
	{
		for (int y = top; y <= bottom; y++)
		{
			int row = y * width;
			for (int column = left; column < left + NarrowModule; column++)
			{
				buffer[row + column] = 0;
			}
		}
	}
}
