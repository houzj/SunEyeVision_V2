using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 欧姆龙 HostLink 串口（<c>OmronHostLinkSerialModule</c>）的批量写帧与回包校验。
///
/// 证据（原厂随包脚本 <c>OmronHostLinkSerialModule.py</c>）：
/// <list type="bullet">
/// <item>写帧 105-208 行：<c>'@' + 站号(2 位十六进制) + "FA000" + PLC 单元号(2) + 上位机单元号(2) +
/// 设备标识号(2) + "0102" + "82"(DM 区) + 起始地址(4 位十六进制) + "00"(位) + 个数(4 位十六进制) +
/// 数据 + BCC(2) + '*' + CR</c>。</item>
/// <item>点数预计算 137-153 行：整数按 <c>IntDataType</c> 记 1/2 点、浮点 2 点、字符串/字节每 2 字节 1 点，
/// 超过 <c>SoftElementNum</c> 返回空串。</item>
/// <item>数据编码 159-201 行：16 位整数 2 字节大端、32 位整数「低字在前」、浮点按 <c>struct.pack('f')</c> 的
/// [1][0][3][2]（字交换大端）、字符串每两字节一组（后一字符在前）、字符串奇数尾 <c>'{:0&gt;4X}'</c>、
/// 字节奇数尾 <c>'{:0&lt;4X}'</c>（两者补零方向不同）。</item>
/// <item>校验 40-44 行 <c>GetBCC</c>：从 <c>'@'</c> 起逐字节异或，2 位大写十六进制。</item>
/// <item>回包 211-220 行 <c>WritePrase</c>：长度 ≥23 且 <c>RecvData[19:23]=="0000"</c>（结束码）。</item>
/// </list>
///
/// 说明：该模块的帧族是 HostLink-FINS（<c>FA000</c>），与驱动现有的 C-mode <c>RD</c> 读帧不同族；
/// 读侧仍按 C-mode 实现，属既有缺口（见 <see cref="SevOmronDeviceDriver"/>），本文件只按脚本实现写侧。
/// </summary>
internal static class SevHostLinkWriteFrame
{
	private const byte StartMark = (byte)'@';

	private const byte TerminatorCr = 0x0D;

	/// <summary>HostLink-FINS 命令前缀（<c>OmronHostLinkSerialModule.py:126</c>）。</summary>
	private const string FinsPrefix = "FA000";

	/// <summary>DM 区代码（脚本固定 82）。</summary>
	private const string DmArea = "82";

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
		if (station < 0 || station > 0xFF)
		{
			error = $"StationNum={station} 超出 2 位十六进制站号范围";
			return false;
		}
		if (plcNum < 0 || plcNum > 0xFF || vmNum < 0 || vmNum > 0xFF || deviceNum < 0 || deviceNum > 0xFF)
		{
			error = $"PLCNum={plcNum}/VMNum={vmNum}/DeviceNum={deviceNum} 超出 1 字节范围";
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
		builder.Append((char)StartMark);
		builder.Append(station.ToString("X2", CultureInfo.InvariantCulture));
		builder.Append(FinsPrefix);
		builder.Append(plcNum.ToString("X2", CultureInfo.InvariantCulture));
		builder.Append(vmNum.ToString("X2", CultureInfo.InvariantCulture));
		builder.Append(deviceNum.ToString("X2", CultureInfo.InvariantCulture));
		builder.Append("0102");
		builder.Append(DmArea);
		builder.Append(address.ToString("X4", CultureInfo.InvariantCulture));
		builder.Append("00");
		builder.Append(count.ToString("X4", CultureInfo.InvariantCulture));

		if (!TryAppendData(builder, intDataType, values, out error))
		{
			return false;
		}

		byte bcc = 0;
		byte[] body = Encoding.ASCII.GetBytes(builder.ToString());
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
		frame = result;
		return true;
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
		if (buffer[19] != (byte)'0' || buffer[20] != (byte)'0' || buffer[21] != (byte)'0' || buffer[22] != (byte)'0')
		{
			error = $"HostLink 结束码不是 \"0000\"（实际 \"{Encoding.ASCII.GetString(buffer, 19, 4)}\"，OmronHostLinkSerialModule.py:217-218）";
			return false;
		}
		return true;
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
