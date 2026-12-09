using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 欧姆龙 HostLink 串口（<c>OmronHostLinkSerialModule</c>）的读写帧与回包校验。
///
/// 证据（原厂随包脚本 <c>OmronHostLinkSerialModule.py</c>）：
/// <list type="bullet">
/// <item>读帧 47-79 行 <c>ReadAssembly</c>：<c>'@' + 站号(2 位十六进制) + "FA000" + PLC 单元号(2) +
/// 上位机单元号(2) + 设备标识号(2) + "0101" + "82"(DM 区) + 起始地址(4 位十六进制) + "00"(位) +
/// 个数(4 位十六进制) + BCC(2) + '*' + CR</c>。脚本 54 行把 <c>IntDataType</c> 注释掉、73 行直接用
/// <c>SoftElementNum</c> 当寄存器个数，故读帧不随 16/32bit 改变个数。</item>
/// <item>读回包 94-100 行 <c>ReadPrase</c>：长度 &gt;23 且 <c>RecvData[19:23]=="0000"</c>（结束码），
/// 数据从 23 起，末尾去掉 4 字符（BCC 2 + '*' + CR）；脚本不校验回包 BCC、不按类型重排字节。</item>
/// <item>写帧 105-208 行：同一前缀，命令换 "0102"，后接数据域。</item>
/// <item>点数预计算 137-153 行：整数按 <c>IntDataType</c> 记 1/2 点、浮点 2 点、字符串/字节每 2 字节 1 点，
/// 超过 <c>SoftElementNum</c> 返回空串。</item>
/// <item>数据编码 159-201 行：16 位整数 2 字节大端、32 位整数「低字在前」、浮点按 <c>struct.pack('f')</c> 的
/// [1][0][3][2]（字交换大端）、字符串每两字节一组（后一字符在前）、字符串奇数尾 <c>'{:0&gt;4X}'</c>、
/// 字节奇数尾 <c>'{:0&lt;4X}'</c>（两者补零方向不同）。</item>
/// <item>校验 40-44 行 <c>GetBCC</c>：从 <c>'@'</c> 起逐字节异或，2 位大写十六进制。</item>
/// <item>写回包 211-220 行 <c>WritePrase</c>：长度 ≥23 且 <c>RecvData[19:23]=="0000"</c>（结束码）。</item>
/// </list>
///
/// 读、写共用同一前缀与 BCC 计算（<see cref="TryAppendHeader"/> / <see cref="Finalize"/>），避免两套编码。
/// 串口模块脚本没有 <c>HandShake</c>（全文只有 GetBCC/ReadAssembly/ReadPrase/WriteArrayAssembly/WritePrase，
/// 见 40/47/94/105/211 行的 def），连接由承载层串口打开完成，无协议级握手。
/// </summary>
internal static class SevHostLinkWriteFrame
{
	/// <summary>HostLink 回包结束码起始偏移（<c>OmronHostLinkSerialModule.py:96</c> 的 <c>RecvData[19:23]</c>）。</summary>
	internal const int ResponseEndCodeOffset = 19;

	/// <summary>回包数据起始偏移（脚本 98 行 <c>RecvData[23:23+nDataLen]</c>）。</summary>
	internal const int ResponseDataOffset = 23;

	/// <summary>回包尾长：BCC(2) + '*' + CR（脚本 97 行 <c>len - 23 - 4</c>）。</summary>
	internal const int ResponseTailLength = 4;

	/// <summary>成功结束码（脚本 96/217 行）。</summary>
	private const string SuccessEndCode = "0000";

	private const byte StartMark = (byte)'@';

	private const byte TerminatorCr = 0x0D;

	/// <summary>HostLink-FINS 命令前缀（<c>OmronHostLinkSerialModule.py:65/126</c>）。</summary>
	private const string FinsPrefix = "FA000";

	/// <summary>DM 区代码（脚本固定 82，67-70 行读帧 / 128-131 行写帧）。</summary>
	private const string DmArea = "82";

	/// <summary>读命令（脚本 69 行）。</summary>
	private const string ReadCommand = "0101";

	/// <summary>写命令（脚本 130 行）。</summary>
	private const string WriteCommand = "0102";

	/// <summary>组写帧。参数取自地址节点 <c>OmronHostLinkSerialModuleAddressParam.xml</c>：<c>IntDataType</c>、
	/// <c>SoftElementAddress</c>、<c>SoftElementNum</c>（上限）、<c>StationNum</c>、<c>PLCNum</c>、<c>VMNum</c>、<c>DeviceNum</c>。</summary>
	internal static bool TryBuild(int intDataType, int station, int address, int maxPoints, int plcNum, int vmNum,
		int deviceNum, IReadOnlyList<SevSendValue> values, out byte[] frame, out string error)
	{
		frame = null;
		error = null;
		if (intDataType != 1 && intDataType != 2)
		{
			error = $"IntDataType={intDataType} 不在 1(16bit)/2(32bit) 内（脚本写分支 160-176 行只处理这两种）";
			return false;
		}
		if (address < 0 || address > 0xFFFF)
		{
			error = $"SoftElementAddress={address} 超出 4 位十六进制地址范围";
			return false;
		}
		if (maxPoints < 0)
		{
			error = $"SoftElementNum={maxPoints} 非法";
			return false;
		}
		if (values == null || values.Count < 1)
		{
			error = "写入值列表为空（原厂脚本组出只有命令与地址的空帧，本侧按配置错误拒绝）";
			return false;
		}

		int count = 0;
		for (int i = 0; i < values.Count; i++)
		{
			if (!SevWriteValueCodec.TryRead(values[i], i, out SevWriteValueCodec.Kind kind, out _,
				out _, out _, out int length, out error))
			{
				return false;
			}
			switch (kind)
			{
			case SevWriteValueCodec.Kind.Int:
				count += intDataType == 2 ? 2 : 1;
				break;
			case SevWriteValueCodec.Kind.Float:
				count += 2;
				break;
			default:
				count += (length + 1) / 2;
				break;
			}
		}
		if (count > maxPoints)
		{
			error = $"实际写入点数 {count} 超过地址声明的 SoftElementNum={maxPoints}（OmronHostLinkSerialModule.py:152-153）";
			return false;
		}
		if (count > 0xFFFF)
		{
			error = $"实际写入点数 {count} 超出 4 位十六进制个数域";
			return false;
		}

		StringBuilder builder = new StringBuilder();
		if (!TryAppendHeader(builder, station, plcNum, vmNum, deviceNum, WriteCommand, out error))
		{
			return false;
		}
		builder.Append(DmArea);
		builder.Append(address.ToString("X4", CultureInfo.InvariantCulture));
		builder.Append("00");
		builder.Append(count.ToString("X4", CultureInfo.InvariantCulture));

		if (!TryAppendData(builder, intDataType, values, out error))
		{
			return false;
		}

		frame = Finalize(builder);
		return true;
	}

	/// <summary>
	/// 组读帧（<c>OmronHostLinkSerialModule.py:47-79</c>）：<c>'@' + 站号 + "FA000" + PLC 单元号 + 上位机单元号 +
	/// 设备标识号 + "0101" + "82"(DM 区) + 起始地址 + "00"(位) + 寄存器个数 + BCC + '*' + CR</c>。
	///
	/// <paramref name="registers"/> 直接对应脚本 73 行的 <c>nSoftElementNum</c>（脚本 54 行注释掉了
	/// <c>IntDataType</c>），因此 32bit 不再乘 2；地址声明
	/// <c>OmronHostLinkSerialModuleAddressAlgorithmTab.xml</c> 的 <c>SoftElementNum</c> 上限为 128。
	/// </summary>
	internal static bool TryBuildRead(int station, int address, int registers, int plcNum, int vmNum,
		int deviceNum, out byte[] frame, out string error)
	{
		frame = null;
		error = null;
		if (address < 0 || address > 0xFFFF)
		{
			error = $"SoftElementAddress={address} 超出 4 位十六进制地址范围";
			return false;
		}
		if (registers < 1 || registers > 0xFFFF)
		{
			error = $"SoftElementNum={registers} 超出 4 位十六进制个数域（读帧必须 1..65535）";
			return false;
		}

		StringBuilder builder = new StringBuilder();
		if (!TryAppendHeader(builder, station, plcNum, vmNum, deviceNum, ReadCommand, out error))
		{
			return false;
		}
		builder.Append(DmArea);
		builder.Append(address.ToString("X4", CultureInfo.InvariantCulture));
		builder.Append("00");
		builder.Append(registers.ToString("X4", CultureInfo.InvariantCulture));
		frame = Finalize(builder);
		return true;
	}

	/// <summary>
	/// 读、写共用的帧前缀：<c>'@' + 站号 + "FA000" + PLC 单元号 + 上位机单元号 + 设备标识号 + 命令</c>。
	/// 站号与三个单元号在脚本里都用 <c>'{:02X}'</c> 编码（64/66-68/125/127-129 行），超过 1 字节会撑宽字段、
	/// 破坏定长布局，故在此显式拒绝。
	/// </summary>
	private static bool TryAppendHeader(StringBuilder builder, int station, int plcNum, int vmNum, int deviceNum,
		string command, out string error)
	{
		error = null;
		if (station < 0 || station > 0xFF)
		{
			error = $"StationNum={station} 超出 2 位十六进制站号范围（OmronHostLinkSerialModule.py:64 用 '{{:02X}}' 编码）";
			return false;
		}
		if (plcNum < 0 || plcNum > 0xFF || vmNum < 0 || vmNum > 0xFF || deviceNum < 0 || deviceNum > 0xFF)
		{
			error = $"PLCNum={plcNum}/VMNum={vmNum}/DeviceNum={deviceNum} 超出 1 字节范围（OmronHostLinkSerialModule.py:66-68 用 '{{:02X}}' 编码）";
			return false;
		}

		builder.Append((char)StartMark);
		builder.Append(station.ToString("X2", CultureInfo.InvariantCulture));
		builder.Append(FinsPrefix);
		builder.Append(plcNum.ToString("X2", CultureInfo.InvariantCulture));
		builder.Append(vmNum.ToString("X2", CultureInfo.InvariantCulture));
		builder.Append(deviceNum.ToString("X2", CultureInfo.InvariantCulture));
		builder.Append(command);
		return true;
	}

	/// <summary>尾部 BCC(2) + '*' + CR；BCC 为从 <c>'@'</c> 起逐字节异或（脚本 40-44/75-77 行）。</summary>
	private static byte[] Finalize(StringBuilder builder)
	{
		byte[] body = Encoding.ASCII.GetBytes(builder.ToString());
		byte bcc = 0;
		for (int i = 0; i < body.Length; i++)
		{
			bcc ^= body[i];
		}
		byte[] result = new byte[body.Length + 4];
		Array.Copy(body, result, body.Length);
		result[body.Length] = HexChar((bcc >> 4) & 0x0F);
		result[body.Length + 1] = HexChar(bcc & 0x0F);
		result[body.Length + 2] = (byte)'*';
		result[body.Length + 3] = TerminatorCr;
		return result;
	}

	/// <summary>按寄存器个数算读回包长度：19 字符前缀 + 结束码 4 + 数据 4×个数 + 尾 4。</summary>
	internal static int ReadResponseLength(int registers)
	{
		return ResponseDataOffset + registers * 4 + ResponseTailLength;
	}

	/// <summary>数据域（<c>OmronHostLinkSerialModule.py:159-201</c>）。</summary>
	private static bool TryAppendData(StringBuilder builder, int intDataType, IReadOnlyList<SevSendValue> values, out string error)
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
				if (intDataType == 1)
				{
					if (intValue > 65535 || intValue < -32768)
					{
						error = $"第 {i + 1} 项整数 {intValue} 超出 INT16 可写范围 -32768..65535（OmronHostLinkSerialModule.py:162-164）";
						return false;
					}
					AppendHex(builder, (intValue >> 8) & 0xFF);
					AppendHex(builder, intValue & 0xFF);
				}
				else
				{
					byte[] bigEndian = UInt32BigEndian((uint)intValue);
					AppendHex(builder, bigEndian[2]);
					AppendHex(builder, bigEndian[3]);
					AppendHex(builder, bigEndian[0]);
					AppendHex(builder, bigEndian[1]);
				}
				break;

			case SevWriteValueCodec.Kind.Float:
				byte[] single = BitConverter.GetBytes(floatValue);
				AppendHex(builder, single[1]);
				AppendHex(builder, single[0]);
				AppendHex(builder, single[3]);
				AppendHex(builder, single[2]);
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
					if (p * 2 + 1 < length)
					{
						AppendHex(builder, second);
						AppendHex(builder, first);
					}
					else if (kind == SevWriteValueCodec.Kind.Text)
					{
						// 脚本 191 行：'{:0>4X}'，右侧对齐 → 高位补 00。
						builder.Append("00");
						AppendHex(builder, first);
					}
					else
					{
						// 脚本 200 行：'{:0<4X}' 是「左对齐、填 0」，即数字后补 0（0x03 → "3000"）。
						string hex = first.ToString("X", CultureInfo.InvariantCulture);
						builder.Append(hex);
						builder.Append('0', 4 - hex.Length);
					}
				}
				break;
			}
		}
		return true;
	}

	/// <summary>回包校验（<c>OmronHostLinkSerialModule.py:211-220</c>）：长度 ≥23 且 <c>[19:23]=="0000"</c>。</summary>
	internal static bool TryParseAck(byte[] buffer, int length, out string error)
	{
		error = null;
		if (buffer == null || length < 23)
		{
			error = $"HostLink 回包 {length} 字符，短于脚本要求的 23（OmronHostLinkSerialModule.py:215-216）";
			return false;
		}
		if (!TryReadEndCode(buffer, length, out string endCode))
		{
			error = $"HostLink 回包 {length} 字符，短于结束码所需的 {ResponseEndCodeOffset + 4} 字符";
			return false;
		}
		if (endCode != SuccessEndCode)
		{
			error = $"HostLink 结束码不是 \"0000\"（实际 \"{endCode}\"，OmronHostLinkSerialModule.py:217-218）";
			return false;
		}
		return true;
	}

	/// <summary>
	/// 解析读回包（<c>OmronHostLinkSerialModule.py:94-100</c>）：长度 &gt;23 且 <c>RecvData[19:23]=="0000"</c> 才算成功，
	/// 数据从 23 起、末尾 4 字符（BCC + '*' + CR）不计入；脚本按 ASCII 十六进制返回数据域，
	/// 本方法按每 2 字符 1 字节解成寄存器字节，不做字节/字重排（脚本 <c>ReadPrase</c> 无重排）。
	///
	/// 与脚本的两点差异（均为防护，不改变成功口径）：
	/// ① 校验首字符为 <c>'@'</c>（脚本请求/回包都以 <c>'@'</c> 起始、以 BCC+'*'+CR 结束，63/75-77 行）；
	/// ② 校验数据域长度与十六进制字符集，避免把半截帧当数据返回。
	/// </summary>
	internal static bool TryParseReadResponse(byte[] buffer, int length, int registers, out byte[] data, out string error)
	{
		data = null;
		error = null;
		int minLength = ResponseDataOffset + ResponseTailLength;
		if (buffer == null || length < minLength)
		{
			error = $"HostLink 读回包 {length} 字符，短于「23 字符前缀 + 4 字符尾」的 {minLength}（OmronHostLinkSerialModule.py:96-98）";
			return false;
		}
		if (buffer[0] != StartMark)
		{
			error = $"HostLink 读回包首字符不是 '@'（实际 0x{buffer[0]:X2}）";
			return false;
		}
		if (!TryReadEndCode(buffer, length, out string endCode))
		{
			error = $"HostLink 读回包 {length} 字符，短于结束码所需的 {ResponseEndCodeOffset + 4} 字符";
			return false;
		}
		if (endCode != SuccessEndCode)
		{
			error = $"HostLink 读回包结束码不是 \"0000\"（实际 \"{endCode}\"，OmronHostLinkSerialModule.py:96）";
			return false;
		}

		int dataChars = length - ResponseDataOffset - ResponseTailLength;
		if (dataChars <= 0)
		{
			error = $"HostLink 读回包结束码正常但无数据（{length} 字符，脚本 97-98 行 nDataLen={dataChars}）";
			return false;
		}
		if ((dataChars & 1) != 0)
		{
			error = $"HostLink 读回包数据域 {dataChars} 字符不是偶数，无法按字节解码";
			return false;
		}
		int needChars = registers * 4;
		if (dataChars < needChars)
		{
			error = $"HostLink 读回包数据域 {dataChars} 字符，少于 {registers} 个寄存器应得的 {needChars} 字符（OmronHostLinkSerialModule.py:73/97-98）";
			return false;
		}

		byte[] result = new byte[registers * 2];
		for (int i = 0; i < result.Length; i++)
		{
			if (!TryParseHexByte(buffer[ResponseDataOffset + i * 2], buffer[ResponseDataOffset + i * 2 + 1], out result[i]))
			{
				error = $"HostLink 读回包第 {i + 1} 个数据字节不是十六进制字符（偏移 {ResponseDataOffset + i * 2}）";
				return false;
			}
		}
		data = result;
		return true;
	}

	private static bool TryReadEndCode(byte[] buffer, int length, out string endCode)
	{
		endCode = null;
		if (buffer == null || length < ResponseEndCodeOffset + 4)
		{
			return false;
		}
		endCode = Encoding.ASCII.GetString(buffer, ResponseEndCodeOffset, 4);
		return true;
	}

	private static bool TryParseHexByte(byte high, byte low, out byte value)
	{
		value = 0;
		if (!TryParseHexNibble(high, out int h) || !TryParseHexNibble(low, out int l))
		{
			return false;
		}
		value = (byte)((h << 4) | l);
		return true;
	}

	private static bool TryParseHexNibble(byte c, out int value)
	{
		if (c >= (byte)'0' && c <= (byte)'9')
		{
			value = c - '0';
			return true;
		}
		if (c >= (byte)'A' && c <= (byte)'F')
		{
			value = c - 'A' + 10;
			return true;
		}
		if (c >= (byte)'a' && c <= (byte)'f')
		{
			value = c - 'a' + 10;
			return true;
		}
		value = 0;
		return false;
	}

	private static void AppendHex(StringBuilder builder, int value)
	{
		builder.Append((value & 0xFF).ToString("X2", CultureInfo.InvariantCulture));
	}

	private static byte HexChar(int value)
	{
		return (byte)(value < 10 ? '0' + value : 'A' + value - 10);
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
}
