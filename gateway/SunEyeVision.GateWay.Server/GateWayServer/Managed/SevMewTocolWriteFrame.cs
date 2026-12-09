using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 松下 MEWTOCOL-COM（<c>MewTocolModule</c>）的批量写帧与回包校验。
///
/// 证据（原厂随包脚本 <c>MewTocolModule.py</c>）：
/// <list type="bullet">
/// <item>点数预计算与上限：100-132 行，整数按 <c>IntDataType</c> 记 1/2/1 点、浮点 2 点、字符串/字节每 2 字节 1 点，
/// 超过 <c>SoftElementNum</c> 返回空串。</item>
/// <item>D 区写字：135-186 行，<c>% + 站号(2 位大写十六进制) + "#WD" + "D" + 起始(5 位) + 结束(5 位) + 数据</c>，
/// 数据为 16 位 2 字节小端、32 位 4 字节小端、浮点 4 字节小端（<c>struct.pack('f')</c> 原序）、
/// 字符串/字节每两字节一组（原序）、奇数尾用 <c>'{:0&lt;4X}'</c>（字符落在低字节）。</item>
/// <item>R 区位写：187-205 行，<c>% + 站号 + "#WCP" + 位个数(1 位十进制) + 每点 "R"+4 位地址+"0"/"1"</c>；
/// 只有 <c>IntDataType=3(BOOL)</c> 的整数值可以走这条分支，其余返回空串。</item>
/// <item>校验：BCC 为从 <c>%</c> 起逐字节异或（40-44 行 <c>GetBCC</c>），2 位大写十六进制 + CR。</item>
/// <item>回包：213-222 行 <c>WritePrase</c>，长度 &gt; 4 且第 4 字节为 <c>'$'</c> 才算 <c>"ok"</c>（异常应答为 <c>'!'</c>）。</item>
/// </list>
///
/// 原厂缺陷（本侧显式拒绝，不发送不自洽的帧）：D 区 + <c>IntDataType=3(BOOL)</c> 时预计算把整数记了点数，
/// 但数据循环只处理 1/2 两种数据类型（145-161 行），原厂会组出「有数量、无数据」的帧；
/// 这种帧可能让设备按错误长度解析，故本侧整批拒绝（<c>0xE0000018</c>）并记录原因，不静默丢值。
/// </summary>
internal static class SevMewTocolWriteFrame
{
	/// <summary>MEWTOCOL 帧起始符。</summary>
	private const byte MewPercent = (byte)'%';

	/// <summary>MEWTOCOL 帧结束符 CR。</summary>
	private const byte MewCr = 0x0D;

	/// <summary>成帧上限：站点地址为 5 位十进制。</summary>
	private const int MewMaxAddress = 99999;

	/// <summary>组 D 区（WD）或 R 区位写（WCP）帧。</summary>
	internal static bool TryBuild(int station, int elementType, int intDataType, int address, int maxPoints,
		IReadOnlyList<SevSendValue> values, out byte[] frame, out string error)
	{
		frame = null;
		error = null;
		if (elementType != 1 && elementType != 2)
		{
			error = $"SoftElementType={elementType} 不在 1(D)/2(R) 内，原厂写分支无对应命令（MewTocolModule.py:137/187）";
			return false;
		}
		if (intDataType != 1 && intDataType != 2 && intDataType != 3)
		{
			error = $"IntDataType={intDataType} 不在 1(16bit)/2(32bit)/3(BOOL) 内";
			return false;
		}
		if (station < 0 || station > 0xFF)
		{
			error = $"StationNum={station} 超出 2 位十六进制站号范围";
			return false;
		}
		if (address < 0 || address > MewMaxAddress)
		{
			error = $"SoftElementAddress={address} 超出 5 位十进制地址范围 0..{MewMaxAddress}";
			return false;
		}
		if (maxPoints < 0)
		{
			error = $"SoftElementNum={maxPoints} 非法";
			return false;
		}
		if (values == null || values.Count < 1)
		{
			error = "写入值列表为空（原厂脚本组出只有站号与命令的空帧，本侧按配置错误拒绝）";
			return false;
		}

		// 点数预计算（MewTocolModule.py:113-132）。
		int writeNum = 0;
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
				writeNum += intDataType == 2 ? 2 : 1;
				break;
			case SevWriteValueCodec.Kind.Float:
				writeNum += 2;
				break;
			default:
				writeNum += (length + 1) / 2;
				break;
			}
		}
		if (writeNum > maxPoints)
		{
			error = $"实际写入点数 {writeNum} 超过地址声明的 SoftElementNum={maxPoints}（MewTocolModule.py:130-132）";
			return false;
		}

		StringBuilder builder = new StringBuilder();
		builder.Append((char)MewPercent);
		builder.Append(station.ToString("X2", CultureInfo.InvariantCulture));

		if (elementType == 1)
		{
			int endAddress = address + writeNum - 1;
			if (endAddress > MewMaxAddress)
			{
				error = $"结束地址 {endAddress} 超出 5 位十进制范围（MewTocolModule.py:141 只做零填充）";
				return false;
			}
			builder.Append("#WD");
			builder.Append('D');
			builder.Append(address.ToString("D5", CultureInfo.InvariantCulture));
			builder.Append(endAddress.ToString("D5", CultureInfo.InvariantCulture));
			if (!TryAppendData(builder, intDataType, values, out error))
			{
				return false;
			}
		}
		else
		{
			if (intDataType != 3)
			{
				error = $"SoftElementType=2(R) 位写只接受 IntDataType=3(BOOL) 的整数（MewTocolModule.py:194-205），当前 IntDataType={intDataType}";
				return false;
			}
			if (writeNum > 9)
			{
				error = $"R 区位写个数 {writeNum} 超出 1 位十进制（MewTocolModule.py:189 的 '{{:01d}}'）";
				return false;
			}
			builder.Append("#WCP");
			builder.Append(writeNum.ToString("D1", CultureInfo.InvariantCulture));
			int index = 0;
			for (int i = 0; i < values.Count; i++)
			{
				if (!SevWriteValueCodec.TryRead(values[i], i, out SevWriteValueCodec.Kind kind, out int intValue,
					out _, out _, out _, out error))
				{
					return false;
				}
				// 脚本 204-205 行：非整数直接返回空串。
				if (kind != SevWriteValueCodec.Kind.Int)
				{
					error = $"R 区位写第 {i + 1} 项不是整数，原厂返回空串（MewTocolModule.py:204-205）";
					return false;
				}
				if (address + index > MewMaxAddress)
				{
					error = $"R 区第 {i + 1} 点位地址 {address + index} 超出 4 位十进制范围";
					return false;
				}
				builder.Append('R');
				builder.Append((address + index).ToString("D4", CultureInfo.InvariantCulture));
				builder.Append(intValue == 0 ? '0' : '1');
				index += 1;
			}
		}

		byte bcc = 0;
		byte[] body = Encoding.ASCII.GetBytes(builder.ToString());
		for (int i = 0; i < body.Length; i++)
		{
			bcc ^= body[i];
		}
		byte[] result = new byte[body.Length + 3];
		Array.Copy(body, result, body.Length);
		result[body.Length] = HexChar((bcc >> 4) & 0x0F);
		result[body.Length + 1] = HexChar(bcc & 0x0F);
		result[body.Length + 2] = MewCr;
		frame = result;
		return true;
	}

	/// <summary>D 区数据域（<c>MewTocolModule.py:144-185</c>）。</summary>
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
						error = $"第 {i + 1} 项整数 {intValue} 超出 INT16 可写范围 -32768..65535（MewTocolModule.py:147-149）";
						return false;
					}
					AppendHex(builder, intValue & 0xFF);
					AppendHex(builder, (intValue >> 8) & 0xFF);
				}
				else if (intDataType == 2)
				{
					AppendHex(builder, intValue & 0xFF);
					AppendHex(builder, (intValue >> 8) & 0xFF);
					AppendHex(builder, (intValue >> 16) & 0xFF);
					AppendHex(builder, (intValue >> 24) & 0xFF);
				}
				else
				{
					// 原厂：预计算把整数记了点数，数据循环却只处理 1/2 两种类型（MewTocolModule.py:145-161），
					// 会组出「有数量、无数据」的帧。本侧拒绝，不发送个数与数据不自洽的帧。
					error = $"第 {i + 1} 项整数在 D 区 IntDataType=3(BOOL) 下原厂不写任何数据（MewTocolModule.py:145-161 只处理 1/2），"
						+ "帧内个数与数据不自洽，拒绝组帧";
					return false;
				}
				break;

			case SevWriteValueCodec.Kind.Float:
				byte[] single = BitConverter.GetBytes(floatValue);
				for (int b = 0; b < 4; b++)
				{
					AppendHex(builder, single[b]);
				}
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
						AppendHex(builder, first);
						AppendHex(builder, second);
					}
					else
					{
						// 脚本 176/185 行：'{:0<4X}' 是「左对齐、填 0」，即十六进制数字后补 0（0x03 → "3000"）。
						AppendLeftAlignedHex4(builder, first);
					}
				}
				break;
			}
		}
		return true;
	}

	/// <summary>回包校验（<c>MewTocolModule.py:213-222</c>）：长度 &gt; 4 且第 4 字节为 <c>'$'</c>。</summary>
	internal static bool TryParseAck(byte[] buffer, int length, out string error)
	{
		error = null;
		if (length <= 4)
		{
			error = $"回包 {length} 字节，短于脚本要求的 5 字节";
			return false;
		}
		if (buffer[3] != (byte)'$')
		{
			error = buffer[3] == (byte)'!'
				? $"PLC 返回异常应答（第 4 字节为 '!'，MewTocolModule.py:219）"
				: $"回包第 4 字节不是 '$'（实际 0x{buffer[3]:X2}）";
			return false;
		}
		return true;
	}

	private static void AppendHex(StringBuilder builder, int value)
	{
		builder.Append((value & 0xFF).ToString("X2", CultureInfo.InvariantCulture));
	}

	/// <summary>复刻 <c>'{:0&lt;4X}'</c>：左对齐补 '0'（0x03 → "3000"，0x41 → "4100"）。</summary>
	private static void AppendLeftAlignedHex4(StringBuilder builder, int value)
	{
		string hex = (value & 0xFF).ToString("X", CultureInfo.InvariantCulture);
		builder.Append(hex);
		builder.Append('0', 4 - hex.Length);
	}

	private static byte HexChar(int value)
	{
		return (byte)(value < 10 ? '0' + value : 'A' + value - 10);
	}
}
