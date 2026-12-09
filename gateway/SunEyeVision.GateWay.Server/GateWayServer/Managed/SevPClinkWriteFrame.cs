using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 横河 PC-Link（<c>PClinkModule</c>）的批量写帧与回包校验。
///
/// 证据（原厂随包脚本 <c>PClinkModule.py</c>）：51-210 行 <c>WriteArrayAssembly</c>、
/// 264-300 行 <c>WritePrase</c>。
/// <list type="bullet">
/// <item>RTU（<c>ProtocolType=1</c>，70-132 行）：<c>0x12 + CpuNo + 长度(2) + 4(2) + 起始地址(4) + 寄存器个数(2) + 数据</c>，
/// 长度 = 8 + 个数×2；整数 16 位 2 字节大端、32 位按「低字在前」、浮点 4 字节大端、
/// 字符串/字节每两字节一组（原序）、奇数尾补 0。</item>
/// <item>ASCII（<c>ProtocolType=2</c>，134-202 行）：<c>CpuNo(2 位十进制) + "WWR" + 软元件字母 +
/// 起始地址(5 位十进制) + "," + 个数(2 位十进制) + "," + 数据 + CRLF</c>，数据为十六进制文本，
/// 32 位整数/浮点/字符串的字节顺序与 RTU 一致。</item>
/// <item>点数上限：<c>RegisterNum &lt; 实际个数</c> 时返回空（131-132 / 201-202 行）。</item>
/// <item>回包：RTU 要求 <c>[0]==0x92</c>、<c>[1]==0x00</c>，且 <c>[2]</c> 与 <c>[3]</c> 不同时非 0（281-287 行，原样复刻该
/// <c>and</c> 判定）；ASCII 要求 <c>[1]==CpuNo+48</c>、<c>[2]==79('O')</c>、<c>[3]==75('K')</c>（291-300 行）。</item>
/// </list>
///
/// 说明：RTU 帧不使用 <c>SoftElementType</c>（脚本 RTU 分支不读该参数），ASCII 分支用它选 D/M/X/Y 字母。
/// </summary>
internal static class SevPClinkWriteFrame
{
	/// <summary>RTU 写命令字（<c>PClinkModule.py:72</c>）。</summary>
	private const byte RtuWriteCommand = 0x12;

	/// <summary>RTU 写命令固定字段（脚本 126 行的常量 4）。</summary>
	private const int RtuFixedField = 4;

	private const byte TerminatorCr = 0x0D;

	private const byte TerminatorLf = 0x0A;

	/// <summary>组写帧。参数取自地址节点：<c>CpuNo</c>、<c>ProtocolType</c>（1=RTU、2=ASCII）、<c>IntType</c>（1=16bit、2=32bit）、
	/// <c>SoftElementType</c>（ASCII 下 1=D、2=M、3=X、4=Y）、<c>RegisterAddress</c>、<c>RegisterNum</c>（上限）。</summary>
	internal static bool TryBuild(int cpuNo, int protocolType, int intType, int elementType, int registerAddress,
		int registerNum, IReadOnlyList<SevSendValue> values, out byte[] frame, out string error)
	{
		frame = null;
		error = null;
		if (protocolType != 1 && protocolType != 2)
		{
			error = $"ProtocolType={protocolType} 不在 1(RTU)/2(ASCII) 内，原厂组空帧（PClinkModule.py:70/134）";
			return false;
		}
		if (intType != 1 && intType != 2)
		{
			error = $"IntType={intType} 不在声明范围 1(16bit)/2(32bit) 内";
			return false;
		}
		if (registerNum < 0)
		{
			error = $"RegisterNum={registerNum} 非法";
			return false;
		}
		if (values == null || values.Count < 1)
		{
			error = "写入值列表为空（原厂脚本组出只有命令与地址的空帧，本侧按配置错误拒绝）";
			return false;
		}

		return protocolType == 1
			? TryBuildRtu(cpuNo, intType, registerAddress, registerNum, values, out frame, out error)
			: TryBuildAscii(cpuNo, intType, elementType, registerAddress, registerNum, values, out frame, out error);
	}

	private static bool TryBuildRtu(int cpuNo, int intType, int registerAddress, int registerNum,
		IReadOnlyList<SevSendValue> values, out byte[] frame, out string error)
	{
		frame = null;
		error = null;
		if (cpuNo < 0 || cpuNo > 0xFF)
		{
			error = $"CpuNo={cpuNo} 超出 1 字节从站号范围";
			return false;
		}
		if (registerAddress < 0)
		{
			error = $"RegisterAddress={registerAddress} 非法";
			return false;
		}

		List<byte> data = new List<byte>(values.Count * 4);
		int count = 0;
		if (!TryAppendRtuData(data, intType, values, ref count, out error))
		{
			return false;
		}
		if (registerNum < count)
		{
			error = $"实际写入 {count} 个寄存器，超过地址声明的 RegisterNum={registerNum}（PClinkModule.py:131-132）";
			return false;
		}

		List<byte> buffer = new List<byte>(16 + data.Count)
		{
			RtuWriteCommand,
			(byte)cpuNo
		};
		AppendUInt16BigEndian(buffer, 8 + count * 2);
		AppendUInt16BigEndian(buffer, RtuFixedField);
		AppendUInt32BigEndian(buffer, (uint)registerAddress);
		AppendUInt16BigEndian(buffer, count);
		buffer.AddRange(data);
		frame = buffer.ToArray();
		return true;
	}

	private static bool TryBuildAscii(int cpuNo, int intType, int elementType, int registerAddress, int registerNum,
		IReadOnlyList<SevSendValue> values, out byte[] frame, out string error)
	{
		frame = null;
		error = null;
		if (cpuNo < 0 || cpuNo > 9)
		{
			// 脚本用 '{:02}' 写两位十进制、回包按 [1]==CpuNo+48 判 CPU 号，只有 0..9 的单一数字能对上。
			error = $"CpuNo={cpuNo}：ASCII 帧按 2 位十进制写站号、回包按单个数字字节比对，只有 0..9 可自洽";
			return false;
		}
		if (registerAddress < 0 || registerAddress > 99999)
		{
			error = $"RegisterAddress={registerAddress} 超出 5 位十进制地址范围";
			return false;
		}

		string device;
		switch (elementType)
		{
		case 1:
			device = "D";
			break;
		case 2:
			device = "M";
			break;
		case 3:
			device = "X";
			break;
		case 4:
			device = "Y";
			break;
		default:
			error = $"SoftElementType={elementType} 不在 1(D)/2(M)/3(X)/4(Y) 内，ASCII 帧会缺软元件字母（PClinkModule.py:138-145）";
			return false;
		}

		StringBuilder data = new StringBuilder(values.Count * 8);
		int count = 0;
		if (!TryAppendAsciiData(data, intType, values, ref count, out error))
		{
			return false;
		}
		if (registerNum < count)
		{
			error = $"实际写入 {count} 个寄存器，超过地址声明的 RegisterNum={registerNum}（PClinkModule.py:201-202）";
			return false;
		}

		StringBuilder builder = new StringBuilder();
		builder.Append(cpuNo.ToString("D2", CultureInfo.InvariantCulture));
		builder.Append("WWR");
		builder.Append(device);
		builder.Append(registerAddress.ToString("D5", CultureInfo.InvariantCulture));
		builder.Append(',');
		builder.Append(count.ToString("D2", CultureInfo.InvariantCulture));
		builder.Append(',');
		builder.Append(data);
		builder.Append((char)TerminatorCr);
		builder.Append((char)TerminatorLf);
		frame = Encoding.ASCII.GetBytes(builder.ToString());
		return true;
	}

	/// <summary>RTU 数据域（<c>PClinkModule.py:76-122</c>）。</summary>
	private static bool TryAppendRtuData(List<byte> buffer, int intType, IReadOnlyList<SevSendValue> values,
		ref int count, out string error)
	{
		error = null;
		for (int i = 0; i < values.Count; i++)
		{
			if (!SevWriteValueCodec.TryRead(values[i], i, out SevWriteValueCodec.Kind kind, out int intValue,
				out float floatValue, out byte[] raw, out int length, out error))
			{
				return false;
			}
			switch (kind)
			{
			case SevWriteValueCodec.Kind.Int:
				if (intType == 1)
				{
					if (intValue > 65535 || intValue < -32768)
					{
						error = $"第 {i + 1} 项整数 {intValue} 超出 INT16 可写范围 -32768..65535（PClinkModule.py:79-81）";
						return false;
					}
					AppendUInt16BigEndian(buffer, intValue & 0xFFFF);
					count += 1;
				}
				else
				{
					byte[] bigEndian = UInt32BigEndian((uint)intValue);
					buffer.Add(bigEndian[2]);
					buffer.Add(bigEndian[3]);
					buffer.Add(bigEndian[0]);
					buffer.Add(bigEndian[1]);
					count += 2;
				}
				break;

			case SevWriteValueCodec.Kind.Float:
				byte[] rawFloat = BitConverter.GetBytes(floatValue);
				buffer.Add(rawFloat[1]);
				buffer.Add(rawFloat[0]);
				buffer.Add(rawFloat[3]);
				buffer.Add(rawFloat[2]);
				count += 2;
				break;

			case SevWriteValueCodec.Kind.Text:
			case SevWriteValueCodec.Kind.Bytes:
				if (kind == SevWriteValueCodec.Kind.Text
					&& !SevWriteValueCodec.TryEnsureSingleByteText(raw, length, i, out error))
				{
					return false;
				}
				int pairs = (length + 1) / 2;
				for (int p = 0; p < pairs; p++)
				{
					byte first = p * 2 < length && raw != null && p * 2 < raw.Length ? raw[p * 2] : (byte)0;
					byte second = p * 2 + 1 < length && raw != null && p * 2 + 1 < raw.Length ? raw[p * 2 + 1] : (byte)0;
					buffer.Add(first);
					buffer.Add(second);
					count += 1;
				}
				break;
			}
		}
		return true;
	}

	/// <summary>ASCII 数据域（<c>PClinkModule.py:149-195</c>）：每字节两位十六进制。</summary>
	private static bool TryAppendAsciiData(StringBuilder builder, int intType, IReadOnlyList<SevSendValue> values,
		ref int count, out string error)
	{
		error = null;
		for (int i = 0; i < values.Count; i++)
		{
			if (!SevWriteValueCodec.TryRead(values[i], i, out SevWriteValueCodec.Kind kind, out int intValue,
				out float floatValue, out byte[] raw, out int length, out error))
			{
				return false;
			}
			switch (kind)
			{
			case SevWriteValueCodec.Kind.Int:
				if (intType == 1)
				{
					if (intValue > 65535 || intValue < -32768)
					{
						error = $"第 {i + 1} 项整数 {intValue} 超出 INT16 可写范围 -32768..65535（PClinkModule.py:152-154）";
						return false;
					}
					builder.Append((intValue & 0xFFFF).ToString("X4", CultureInfo.InvariantCulture));
					count += 1;
				}
				else
				{
					byte[] bigEndian = UInt32BigEndian((uint)intValue);
					PopulateAsciiBytes(builder, bigEndian[2], bigEndian[3], bigEndian[0], bigEndian[1]);
					count += 2;
				}
				break;

			case SevWriteValueCodec.Kind.Float:
				byte[] rawFloat = BitConverter.GetBytes(floatValue);
				PopulateAsciiBytes(builder, rawFloat[1], rawFloat[0], rawFloat[3], rawFloat[2]);
				count += 2;
				break;

			case SevWriteValueCodec.Kind.Text:
			case SevWriteValueCodec.Kind.Bytes:
				if (kind == SevWriteValueCodec.Kind.Text
					&& !SevWriteValueCodec.TryEnsureSingleByteText(raw, length, i, out error))
				{
					return false;
				}
				int pairs = (length + 1) / 2;
				for (int p = 0; p < pairs; p++)
				{
					byte first = p * 2 < length && raw != null && p * 2 < raw.Length ? raw[p * 2] : (byte)0;
					byte second = p * 2 + 1 < length && raw != null && p * 2 + 1 < raw.Length ? raw[p * 2 + 1] : (byte)0;
					AppendHex(builder, first);
					AppendHex(builder, second);
					count += 1;
				}
				break;
			}
		}
		return true;
	}

	/// <summary>
	/// 回包校验（<c>PClinkModule.py:264-300</c>）。
	/// RTU：<c>[0]==0x92</c>、<c>[1]==0x00</c>，且 <c>[2]</c> 与 <c>[3]</c> 不同时非 0（原样复刻脚本的 <c>and</c>）。
	/// ASCII：<c>[1]==CpuNo+48</c>、<c>[2]==79</c>、<c>[3]==75</c>。
	/// </summary>
	internal static bool TryParseAck(int cpuNo, int protocolType, byte[] buffer, int length, out string error)
	{
		error = null;
		if (buffer == null || length < 4)
		{
			error = $"回包 {length} 字节，短于脚本读取的 4 字节（PClinkModule.py:281-299）";
			return false;
		}
		if (protocolType == 1)
		{
			if (buffer[0] != 0x92)
			{
				error = $"RTU 回包首字节 0x{buffer[0]:X2} 不是 0x92";
				return false;
			}
			if (buffer[1] != 0x00)
			{
				error = $"RTU 回包第 2 字节 0x{buffer[1]:X2} 不是 0x00";
				return false;
			}
			if (buffer[2] != 0x00 && buffer[3] != 0x00)
			{
				error = $"RTU 回包 [2]/[3] 同时非 0（{buffer[2]:X2} {buffer[3]:X2}）";
				return false;
			}
			return true;
		}
		if (buffer[1] != (byte)(cpuNo + '0'))
		{
			error = $"ASCII 回包 CPU 号字节 0x{buffer[1]:X2} 与请求 CpuNo={cpuNo} 不符";
			return false;
		}
		if (buffer[2] != (byte)'O' || buffer[3] != (byte)'K')
		{
			error = $"ASCII 回包 [2:4] 不是 \"OK\"（实际 0x{buffer[2]:X2} 0x{buffer[3]:X2}）";
			return false;
		}
		return true;
	}

	private static void PopulateAsciiBytes(StringBuilder builder, byte b0, byte b1, byte b2, byte b3)
	{
		AppendHex(builder, b0);
		AppendHex(builder, b1);
		AppendHex(builder, b2);
		AppendHex(builder, b3);
	}

	private static void AppendHex(StringBuilder builder, byte value)
	{
		builder.Append(value.ToString("X2", CultureInfo.InvariantCulture));
	}

	private static byte[] UInt32BigEndian(uint value)
	{
		return new[]
		{
			(byte)((value >> 24) & 0xFF),
			(byte)((value >> 16) & 0xFF),
			(byte)((value >> 8) & 0xFF),
			(byte)(value & 0xFF)
		};
	}

	private static void AppendUInt16BigEndian(List<byte> buffer, int value)
	{
		buffer.Add((byte)((value >> 8) & 0xFF));
		buffer.Add((byte)(value & 0xFF));
	}

	private static void AppendUInt32BigEndian(List<byte> buffer, uint value)
	{
		buffer.Add((byte)((value >> 24) & 0xFF));
		buffer.Add((byte)((value >> 16) & 0xFF));
		buffer.Add((byte)((value >> 8) & 0xFF));
		buffer.Add((byte)(value & 0xFF));
	}
}
