using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 基恩士 KV 上位链路（<c>KeyenceModule</c>）与汇川 H2U（<c>InovanceH2UModule</c>）的批量写帧与回包校验。
/// 两者共用 <see cref="SevKeyenceDeviceDriver"/>。
///
/// 证据（原厂随包脚本）：
/// <list type="bullet">
/// <item><c>KeyenceModule.py:60-189</c> <c>WriteArrayAssembly</c>：固定 <c>WRS</c> 命令（脚本不读 <c>OrderType</c>），
/// 帧为 <c>"WRS " + 软元件名 + 起始地址(十进制) + " " + 个数(十进制) + 每值 " 值" + CR</c>；
/// 软元件 1=DM、2=MR、3=W、4=R、5=EM，其中 MR/R 只接受 <c>IntDataType=3(BOOL)</c>，
/// DM/W/EM 不接受 BOOL；16 位整数按十进制 <c>value &amp; 0xFFFF</c>、32 位整数与浮点按「低字 高字」两个十进制、
/// 字符串/字节每两字节一组 <c>c0 | c1&lt;&lt;8</c>；点数超过 <c>SoftElementNum</c> 返回空（180-182 行）。</item>
/// <item><c>KeyenceModule.py:220-225</c> <c>WritePrase</c>：回包必须恰好是 <c>b"OK\r\n"</c>。</item>
/// <item><c>InovanceH2UModule.py:146-222</c> <c>WriteArrayAssembly</c>：<c>05 + 站号(2 位十进制) + "FFWW" + "E" + "D" +
/// 地址(4 位十进制) + 个数(2 位十六进制) + 数据</c>；16 位整数 4 位十六进制、浮点大端 4 字节、
/// 字符串/字节每两字节一组（后一字符在前）、奇数尾 4 位十六进制。</item>
/// <item><c>InovanceH2UModule.py:225-240</c> <c>WritePrase</c>：回包首字节 <c>0x06</c> 且长度 ≥5 才算 <c>"ok"</c>。</item>
/// </list>
///
/// 原厂缺陷（本侧显式拒绝，不发送不自洽的帧）：H2U 的 32 位整数只把个数加 2、不追加 4 字节数据
/// （<c>InovanceH2UModule.py:190-192</c> 计算了 <c>strData</c> 却未写入），整数在 <c>IntDataType≠1</c> 时也不写数据；
/// 本侧按整批拒绝（<c>0xE0000018</c>）处理。另：原厂写帧不校验 <c>SoftElementNum</c>（同文件没有上限分支），
/// 本侧照原厂不为它加限制，只保留 2 位十六进制个数域的上限。
/// 另：H2U 的非 D 区（<c>SoftElementType≠1</c>）分支引用未定义变量 <c>SoftElementType</c>（171-176 行）会抛异常，
/// 本侧显式拒绝。
/// </summary>
internal static class SevKeyenceWriteFrame
{
	/// <summary>KV 写命令（<c>KeyenceModule.py:74</c>）。</summary>
	private const string KvWriteCommand = "WRS ";

	private const byte TerminatorCr = 0x0D;

	/// <summary>KV 回包：<c>b"OK\r\n"</c>（<c>KeyenceModule.py:222</c>）。</summary>
	private static readonly byte[] KvAck = { (byte)'O', (byte)'K', (byte)'\r', (byte)'\n' };

	/// <summary>汇川帧起始符 ENQ（<c>InovanceH2UModule.py:160</c>）。</summary>
	private const byte InovanceEnq = 0x05;

	/// <summary>汇川回包首字节 ACK（<c>InovanceH2UModule.py:231</c>）。</summary>
	private const byte InovanceAck = 0x06;

	/// <summary>
	/// 组基恩士 KV 写帧。参数取自地址节点 <c>KeyenceModuleAddressParam.xml</c>：
	/// <c>IntDataType</c>（1=16bit、2=32bit、3=BOOL）、<c>SoftElementType</c>（1=DM、2=MR、3=W）、
	/// <c>SoftElementAddress</c>、<c>SoftElementNum</c>（点数上限）。
	/// <c>OrderType</c> 在写分支里被脚本忽略（固定写 <c>WRS</c>），本侧同样不使用。
	/// </summary>
	internal static bool TryBuildKeyence(int intDataType, int elementType, int address, int maxPoints,
		IReadOnlyList<SevSendValue> values, out byte[] frame, out string error)
	{
		frame = null;
		error = null;
		if (intDataType != 1 && intDataType != 2 && intDataType != 3)
		{
			error = $"IntDataType={intDataType} 不在 1(16bit)/2(32bit)/3(BOOL) 内";
			return false;
		}
		if (address < 0 || address > 65535)
		{
			error = $"SoftElementAddress={address} 超出声明范围 0..65535";
			return false;
		}
		if (maxPoints < 1)
		{
			error = $"SoftElementNum={maxPoints} 非法（声明范围 1..128）";
			return false;
		}
		if (values == null || values.Count < 1)
		{
			error = "写入值列表为空（原厂脚本组出只有命令与地址的空帧，本侧按配置错误拒绝）";
			return false;
		}

		string device;
		switch (elementType)
		{
		case 1:
			device = "DM";
			if (intDataType == 3)
			{
				error = "DM 区不接受 IntDataType=3(BOOL)（KeyenceModule.py:75-78）";
				return false;
			}
			break;
		case 2:
			device = "MR";
			if (intDataType != 3)
			{
				error = $"MR 区位软元件只接受 IntDataType=3(BOOL)，当前 {intDataType}（KeyenceModule.py:87-90）";
				return false;
			}
			break;
		case 3:
			device = "W";
			if (intDataType == 3)
			{
				error = "W 区不接受 IntDataType=3(BOOL)（KeyenceModule.py:79-82）";
				return false;
			}
			break;
		case 4:
			device = "R";
			if (intDataType != 3)
			{
				error = $"R 区位软元件只接受 IntDataType=3(BOOL)，当前 {intDataType}（KeyenceModule.py:83-86）";
				return false;
			}
			break;
		case 5:
			device = "EM";
			if (intDataType == 3)
			{
				error = "EM 区不接受 IntDataType=3(BOOL)（KeyenceModule.py:91-94）";
				return false;
			}
			break;
		default:
			error = $"SoftElementType={elementType} 不在 1(DM)/2(MR)/3(W)/4(R)/5(EM) 内，原厂帧会缺软元件名（KeyenceModule.py:75-94）";
			return false;
		}

		StringBuilder data = new StringBuilder(values.Count * 12);
		int count = 0;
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
						error = $"第 {i + 1} 项整数 {intValue} 超出 INT16 可写范围 -32768..65535（KeyenceModule.py:100-102）";
						return false;
					}
					data.Append(' ').Append((intValue & 0xFFFF).ToString(CultureInfo.InvariantCulture));
					count += 1;
				}
				else if (intDataType == 2)
				{
					data.Append(' ').Append((intValue & 0xFFFF).ToString(CultureInfo.InvariantCulture));
					data.Append(' ').Append(((intValue >> 16) & 0xFFFF).ToString(CultureInfo.InvariantCulture));
					count += 2;
				}
				else
				{
					data.Append(intValue == 0 ? " 0" : " 1");
					count += 1;
				}
				break;

			case SevWriteValueCodec.Kind.Float:
				if (intDataType == 3)
				{
					error = $"第 {i + 1} 项浮点与 IntDataType=3(BOOL) 冲突（KeyenceModule.py:123-125）";
					return false;
				}
				byte[] single = BitConverter.GetBytes(floatValue);
				int low = single[0] | (single[1] << 8);
				int high = single[2] | (single[3] << 8);
				data.Append(' ').Append(low.ToString(CultureInfo.InvariantCulture));
				data.Append(' ').Append(high.ToString(CultureInfo.InvariantCulture));
				count += 2;
				break;

			case SevWriteValueCodec.Kind.Text:
			case SevWriteValueCodec.Kind.Bytes:
				if (intDataType == 3)
				{
					error = $"第 {i + 1} 项字符串/字节与 IntDataType=3(BOOL) 冲突（KeyenceModule.py:133-135/158-160）";
					return false;
				}
				if (kind == SevWriteValueCodec.Kind.Text
					&& !SevWriteValueCodec.TryEnsureSingleByteText(raw, length, i, out error))
				{
					return false;
				}
				int pairs = (length + 1) / 2;
				for (int p = 0; p < pairs; p++)
				{
					int first = p * 2 < length && raw != null && p * 2 < raw.Length ? raw[p * 2] : 0;
					int second = p * 2 + 1 < length && raw != null && p * 2 + 1 < raw.Length ? raw[p * 2 + 1] : 0;
					data.Append(' ').Append((first | (second << 8)).ToString(CultureInfo.InvariantCulture));
					count += 1;
				}
				break;
			}
		}

		if (count > maxPoints)
		{
			error = $"实际写入点数 {count} 超过地址声明的 SoftElementNum={maxPoints}（KeyenceModule.py:180-182）";
			return false;
		}

		StringBuilder builder = new StringBuilder(KvWriteCommand);
		builder.Append(device);
		builder.Append(address.ToString(CultureInfo.InvariantCulture));
		builder.Append(' ');
		builder.Append(count.ToString(CultureInfo.InvariantCulture));
		builder.Append(data);
		builder.Append((char)TerminatorCr);
		frame = Encoding.ASCII.GetBytes(builder.ToString());
		return true;
	}

	/// <summary>KV 回包校验：整帧必须等于 <c>b"OK\r\n"</c>（<c>KeyenceModule.py:220-225</c>）。</summary>
	internal static bool TryParseKeyenceAck(byte[] buffer, int length, out string error)
	{
		error = null;
		if (buffer == null || length != KvAck.Length)
		{
			error = $"KV 回包 {length} 字节，原厂 WritePrase 要求恰好 5 字节 \"OK\\r\\n\"（实际 \"{Describe(buffer, length)}\"）";
			return false;
		}
		for (int i = 0; i < KvAck.Length; i++)
		{
			if (buffer[i] != KvAck[i])
			{
				error = $"KV 回包不是 \"OK\\r\\n\"（实际 \"{Describe(buffer, length)}\"）";
				return false;
			}
		}
		return true;
	}

	/// <summary>
	/// 组汇川 H2U 写帧（<c>InovanceH2UModule.py:146-222</c>）。
	/// 参数取自 <c>InovanceH2UModuleAddressParam.xml</c>：<c>StationNum</c>、<c>SoftElementType</c>（只声明 D=1）、
	/// <c>IntDataType</c>、<c>SoftElementAddress</c>；<c>SoftElementNum</c> 在脚本写分支里没有被校验。
	/// </summary>
	internal static bool TryBuildInovance(int station, int elementType, int intDataType, int address,
		IReadOnlyList<SevSendValue> values, out byte[] frame, out string error)
	{
		frame = null;
		error = null;
		if (elementType != 1)
		{
			error = $"SoftElementType={elementType}：原厂 H2U 写分支只有 D 区，其余分支引用未定义变量 SoftElementType（InovanceH2UModule.py:169-176）会抛异常，拒绝";
			return false;
		}
		if (station < 0 || station > 99)
		{
			error = $"StationNum={station} 超出 2 位十进制站号范围";
			return false;
		}
		if (address < 0 || address > 9999)
		{
			error = $"SoftElementAddress={address} 超出 4 位十进制地址范围";
			return false;
		}
		if (intDataType != 1 && intDataType != 2 && intDataType != 3)
		{
			error = $"IntDataType={intDataType} 不在 1(16bit)/2(32bit)/3(BOOL) 内";
			return false;
		}
		if (values == null || values.Count < 1)
		{
			error = "写入值列表为空（原厂脚本组出只有命令与地址的空帧，本侧按配置错误拒绝）";
			return false;
		}

		StringBuilder builder = new StringBuilder();
		builder.Append((char)InovanceEnq);
		builder.Append(station.ToString("D2", CultureInfo.InvariantCulture));
		builder.Append("FFWW");
		builder.Append('E');
		builder.Append('D');
		builder.Append(address.ToString("D4", CultureInfo.InvariantCulture));
		builder.Append("**");

		int count = 0;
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
						error = $"第 {i + 1} 项整数 {intValue} 超出 INT16 可写范围 -32768..65535（InovanceH2UModule.py:184-187）";
						return false;
					}
					builder.Append((intValue & 0xFFFF).ToString("X4", CultureInfo.InvariantCulture));
					count += 1;
				}
				else if (intDataType == 2)
				{
					// 原厂：只累加 2 个点、不追加 4 字节数据（InovanceH2UModule.py:190-192 计算了 strData 却未写入）。
					// 本侧拒绝，不发送个数与数据不自洽的帧。
					error = $"第 {i + 1} 项 32 位整数：原厂 InovanceH2UModule.py:190-192 只累加点数、不追加数据，"
						+ "帧内个数与数据不自洽，拒绝组帧";
					return false;
				}
				else
				{
					// IntDataType≠1 时整数不写任何字节也不计点（脚本 182-192 行只处理 1/2，且 2 缺数据）。
					error = $"第 {i + 1} 项整数在 IntDataType={intDataType} 下原厂写不出完整数据（InovanceH2UModule.py:182-192），拒绝组帧";
					return false;
				}
				break;

			case SevWriteValueCodec.Kind.Float:
				byte[] single = BitConverter.GetBytes(floatValue);
				AppendHex(builder, single[3]);
				AppendHex(builder, single[2]);
				AppendHex(builder, single[1]);
				AppendHex(builder, single[0]);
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
					int first = p * 2 < length && raw != null && p * 2 < raw.Length ? raw[p * 2] : 0;
					int second = p * 2 + 1 < length && raw != null && p * 2 + 1 < raw.Length ? raw[p * 2 + 1] : 0;
					if (p * 2 + 1 < length)
					{
						AppendHex(builder, second);
						AppendHex(builder, first);
					}
					else
					{
						AppendHex(builder, 0);
						AppendHex(builder, first);
					}
					count += 1;
				}
				break;
			}
		}

		if (count > 0xFF)
		{
			error = $"实际写入点数 {count} 超出 2 位十六进制个数域";
			return false;
		}
		builder.Replace("**", count.ToString("X2", CultureInfo.InvariantCulture));
		frame = Encoding.ASCII.GetBytes(builder.ToString());
		return true;
	}

	/// <summary>汇川回包校验：首字节 <c>0x06</c> 且长度 ≥5（<c>InovanceH2UModule.py:225-240</c>）。</summary>
	internal static bool TryParseInovanceAck(byte[] buffer, int length, out string error)
	{
		error = null;
		if (buffer == null || length < 5)
		{
			error = $"汇川回包 {length} 字节，短于脚本要求的 5 字节";
			return false;
		}
		if (buffer[0] != InovanceAck)
		{
			error = $"汇川回包首字节 0x{buffer[0]:X2} 不是 0x06(ACK)（InovanceH2UModule.py:231-233）";
			return false;
		}
		return true;
	}

	private static void AppendHex(StringBuilder builder, int value)
	{
		builder.Append((value & 0xFF).ToString("X2", CultureInfo.InvariantCulture));
	}

	private static string Describe(byte[] buffer, int length)
	{
		if (buffer == null || length <= 0)
		{
			return string.Empty;
		}
		int count = Math.Min(length, buffer.Length);
		StringBuilder builder = new StringBuilder(count);
		for (int i = 0; i < count; i++)
		{
			byte value = buffer[i];
			builder.Append(value >= 0x20 && value < 0x7F ? (char)value : '.');
		}
		return builder.ToString();
	}
}
