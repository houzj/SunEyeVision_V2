using System;
using System.Collections.Generic;
using Def = SunEyeVision.GateWay.Server.GatewaySdkDefine;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 欧姆龙 FINS 命令帧（0101 读 / 0102 写）与 FINS/TCP 头。
///
/// 证据（原厂随模块发布的协议脚本）：
/// <list type="bullet">
/// <item><c>OmronFinsTcpModule.py:89-138</c> <c>ReadAssembly</c>：FINS/TCP 头
/// <c>"FINS" + 长度(4) + 命令(4)=2 + 错误码(4) + FINS 命令帧</c>；FINS 命令帧为
/// <c>80 00 02 00 | DA1 | 00 00 | SA1 | 00 00 | 01 01 | 区域(1) | 起始地址(3) | 字数(2)</c>。</item>
/// <item>同文件 <c>179-367</c> <c>WriteArrayAssembly</c>：命令改为 <c>01 02</c>，其后同样
/// 区域(1)+起始地址(3)+个数(2)+数据；长度字段 <c>nWriteNum*2+26</c>（BOOL 为 <c>nWriteNum+26</c>）。</item>
/// <item>长度 26 只与「16 字节 FINS/TCP 头（无 4 字节客户端节点）」自洽：16 + 18 = 34，34 - 8 = 26；
/// 其响应解析也按此取偏移（同文件 <c>153-173</c>：<c>RecvData[28:29]</c> 判结束码高字节、数据从 30 起），
/// 与本文件的 16 字节头 + 10 字节 FINS 头 + MRC/SRC(2) + 结束码(2) 完全对齐。</item>
/// <item>地址 3 字节取 <c>addr.to_bytes(3,'big')</c> 的 <c>[1][2][0]</c>，即「字地址高、字地址低、位号」，
/// 见 <c>OmronFinsTcpModule.py:120-124</c>（读）与 <c>223-226</c>（写）。</item>
/// <item>32 位整数/浮点的字节顺序由地址参数 <c>FloatSequence</c>(1..4) 决定，
/// 见 <c>OmronFinsTcpModule.py:246-301</c>；16 位整数按 1/4 大端、2/3 小端（同文件 <c>240-243</c>）。</item>
/// <item>BOOL 模式（<c>IntDataType=3</c>）区域码 DM=0x02、WR=0x31（同文件 <c>212-221</c>），
/// 每值 1 字节 0/1，个数 = 值个数；该模式下 float/string/bytes 直接返回空（<c>276-277/303/322</c>）。</item>
/// </list>
/// 区域码（整型）：DM Word=<c>0x82</c>、WR Word=<c>0xB1</c>。
/// </summary>
internal static class SevFinsFrame
{
	/// <summary>FINS 命令帧固定头：ICF/RSV/GCT/DNA/DA1/DA2/SNA/SA1/SA2/SID + MRC/SRC。</summary>
	internal const int BodyHeaderSize = 12;

	/// <summary>FINS 响应 MRC/SRC 之后固定 2 字节结束码。</summary>
	internal const int EndCodeSize = 2;

	/// <summary>
	/// FINS/TCP 数据帧头 16 字节：魔数 4 + 长度 4 + 命令 4 + 错误码 4。
	/// 原厂脚本不写 20 字节协议头里的 4 字节客户端节点，长度字段也只按 8 字节起算（见类型注释）。
	/// </summary>
	internal const int TcpHeaderSize = 16;

	/// <summary>长度字段之后的固定部分：命令 4 + 错误码 4 + FINS 头 10 + MRC/SRC 2 + 结束码 2。</summary>
	internal const int TcpMinLength = 22;

	/// <summary>单帧点数上限（FINS 个数为 2 字节）。</summary>
	internal const int MaxPoints = 65535;

	/// <summary>组 0101 MEMORY AREA READ 帧（18 字节，不含 FINS/TCP 头）。</summary>
	internal static byte[] BuildRead(byte area, int wordAddress, int count, byte da1, byte sa1, byte sid)
	{
		byte[] frame = new byte[BodyHeaderSize + 6];
		WriteBodyHeader(frame, da1, sa1, sid);
		frame[10] = 0x01; // MRC：MEMORY AREA READ
		frame[11] = 0x01; // SRC
		frame[12] = area;
		WriteWordAddress(frame, 13, wordAddress);
		frame[16] = (byte)(count >> 8);
		frame[17] = (byte)count;
		return frame;
	}

	/// <summary>组 0102 MEMORY AREA WRITE 帧（18 字节帧头 + 数据，不含 FINS/TCP 头）。</summary>
	internal static bool TryBuildWrite(byte area, int wordAddress, int intDataType, int floatSequence,
		IReadOnlyList<SevSendValue> values, byte da1, byte sa1, byte sid, out byte[] frame, out int count, out string error)
	{
		frame = null;
		count = 0;
		error = null;
		if (values == null || values.Count < 1)
		{
			error = "写入值列表为空（原厂脚本对空 datalist 组出零长数据帧，本侧按配置错误拒绝）";
			return false;
		}
		if (intDataType != 1 && intDataType != 2 && intDataType != 3)
		{
			error = $"IntDataType={intDataType} 不在 1(16bit)/2(32bit)/3(BOOL) 内";
			return false;
		}
		if (floatSequence < 1 || floatSequence > 4)
		{
			error = $"FloatSequence={floatSequence} 不在 1..4 内";
			return false;
		}
		if (wordAddress < 0 || wordAddress > 0xFFFF)
		{
			error = $"起始字地址 {wordAddress} 越界（0..65535）";
			return false;
		}

		List<byte> payload = new List<byte>(values.Count * 4);
		int points = 0;
		bool bitWrite = intDataType == 3;
		for (int i = 0; i < values.Count; i++)
		{
			SevSendValue value = values[i];
			if (value == null)
			{
				error = $"第 {i + 1} 项为空";
				return false;
			}
			switch (value.Type)
			{
			case Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT:
				if (value.Value == null || value.Value.Length < 4)
				{
					error = $"第 {i + 1} 项整数值不足 4 字节";
					return false;
				}
				int number = BitConverter.ToInt32(value.Value, 0);
				if (bitWrite)
				{
					payload.Add(number == 0 ? (byte)0x00 : (byte)0x01);
					points += 1;
				}
				else if (intDataType == 1)
				{
					if (number > 65535 || number < -32768)
					{
						error = $"第 {i + 1} 项整数 {number} 超出 INT16 可写范围 -32768..65535（原厂脚本 237-239 行）";
						return false;
					}
					AppendInt16(payload, number, floatSequence);
					points += 1;
				}
				else
				{
					AppendInt32(payload, number, floatSequence);
					points += 2;
				}
				break;

			case Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT:
				// 脚本 276-277 行：BOOL 模式下浮点直接返回空。
				if (bitWrite)
				{
					error = $"BOOL 写模式下不接受浮点值（第 {i + 1} 项，原厂脚本 276-277 行）";
					return false;
				}
				if (value.Value == null || value.Value.Length < 4)
				{
					error = $"第 {i + 1} 项浮点值不足 4 字节";
					return false;
				}
				AppendFloat(payload, BitConverter.ToSingle(value.Value, 0), floatSequence);
				points += 2;
				break;

			case Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING:
				// 脚本 303-304 行：BOOL 模式下字符串直接返回空。
				if (bitWrite)
				{
					error = $"BOOL 写模式下不接受字符串值（第 {i + 1} 项，原厂脚本 303-304 行）";
					return false;
				}
				int textLength = SevSendValue.TextLength(value.Value ?? Array.Empty<byte>());
				AppendPairs(payload, value.Value, textLength, floatSequence, tailBigEndian: true);
				points += (textLength + 1) / 2;
				break;

			case Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE:
				// 脚本 321-323 行：BOOL 模式下字节直接返回空。
				if (bitWrite)
				{
					error = $"BOOL 写模式下不接受字节值（第 {i + 1} 项，原厂脚本 321-323 行）";
					return false;
				}
				int byteLength = Math.Max(0, Math.Min(value.Length, value.Value?.Length ?? 0));
				AppendPairs(payload, value.Value, byteLength, floatSequence, tailBigEndian: false);
				points += (byteLength + 1) / 2;
				break;

			default:
				error = $"第 {i + 1} 项类型 {(int)value.Type} 不在 1/2/3/4 内";
				return false;
			}
		}

		if (points > MaxPoints)
		{
			error = $"写入点数 {points} 超出 FINS 2 字节个数上限 {MaxPoints}";
			return false;
		}

		frame = new byte[BodyHeaderSize + 6 + payload.Count];
		WriteBodyHeader(frame, da1, sa1, sid);
		frame[10] = 0x01; // MRC：MEMORY AREA WRITE
		frame[11] = 0x02; // SRC
		frame[12] = area;
		WriteWordAddress(frame, 13, wordAddress);
		frame[16] = (byte)(points >> 8);
		frame[17] = (byte)points;
		Array.Copy(payload.ToArray(), 0, frame, 18, payload.Count);
		count = points;
		return true;
	}

	/// <summary>
	/// 加 FINS/TCP 头：<c>"FINS"</c> + 长度 + 命令 2 + 错误码 0。
	/// 长度按原厂脚本口径 = 8 + FINS 帧长（<c>OmronFinsTcpModule.py:195/350-356</c> 的 26/28 = 8 + 18/20）。
	/// </summary>
	internal static byte[] WrapTcp(byte[] fins)
	{
		byte[] frame = new byte[TcpHeaderSize + fins.Length];
		frame[0] = 0x46;
		frame[1] = 0x49;
		frame[2] = 0x4E;
		frame[3] = 0x53;
		WriteInt32BigEndian(frame, 4, 8 + fins.Length);
		WriteInt32BigEndian(frame, 8, 2);
		WriteInt32BigEndian(frame, 12, 0);
		Array.Copy(fins, 0, frame, TcpHeaderSize, fins.Length);
		return frame;
	}

	/// <summary>
	/// 校验 FINS 响应帧体：MRC/SRC 回显一致且结束码为 0。
	/// 原厂脚本只判结束码首字节（<c>RecvData[28:29] == 0</c>），本侧按 2 字节结束码全 0 判定。
	/// </summary>
	internal static bool TryParseBody(byte[] message, int offset, byte mrc, byte src, out string error)
	{
		error = null;
		if (message == null || message.Length - offset < BodyHeaderSize + EndCodeSize)
		{
			error = $"响应长度不足（{message?.Length.ToString() ?? "null"} 字节，帧体偏移 {offset}）";
			return false;
		}
		if (message[offset + 10] != mrc || message[offset + 11] != src)
		{
			error = $"响应命令码 0x{message[offset + 10]:X2}{message[offset + 11]:X2} 与请求 0x{mrc:X2}{src:X2} 不一致";
			return false;
		}
		int endCode = (message[offset + 12] << 8) | message[offset + 13];
		if (endCode != 0)
		{
			error = $"FINS 结束码 0x{endCode:X4}";
			return false;
		}
		return true;
	}

	/// <summary>FINS 命令帧 10 字节头：ICF=0x80（要响应）、RSV=0、GCT=2、DNA=0、DA1、DA2=0、SNA=0、SA1、SA2=0、SID。</summary>
	private static void WriteBodyHeader(byte[] frame, byte da1, byte sa1, byte sid)
	{
		frame[0] = 0x80;
		frame[1] = 0x00;
		frame[2] = 0x02;
		frame[3] = 0x00;
		frame[4] = da1;
		frame[5] = 0x00;
		frame[6] = 0x00;
		frame[7] = sa1;
		frame[8] = 0x00;
		frame[9] = sid;
	}

	/// <summary>3 字节地址：字地址高、字地址低、位号（原厂脚本固定位号 0）。</summary>
	private static void WriteWordAddress(byte[] frame, int offset, int wordAddress)
	{
		frame[offset] = (byte)((wordAddress >> 8) & 0xFF);
		frame[offset + 1] = (byte)(wordAddress & 0xFF);
		frame[offset + 2] = 0x00;
	}

	/// <summary>16 位整数：FloatSequence 1/4 大端，2/3 小端（脚本 240-243 行）。</summary>
	private static void AppendInt16(List<byte> buffer, int value, int floatSequence)
	{
		if (floatSequence == 1 || floatSequence == 4)
		{
			buffer.Add((byte)((value >> 8) & 0xFF));
			buffer.Add((byte)(value & 0xFF));
		}
		else
		{
			buffer.Add((byte)(value & 0xFF));
			buffer.Add((byte)((value >> 8) & 0xFF));
		}
	}

	/// <summary>32 位整数四种字节顺序（脚本 247-267 行）。</summary>
	private static void AppendInt32(List<byte> buffer, int value, int floatSequence)
	{
		byte b0 = (byte)((value >> 24) & 0xFF);
		byte b1 = (byte)((value >> 16) & 0xFF);
		byte b2 = (byte)((value >> 8) & 0xFF);
		byte b3 = (byte)(value & 0xFF);
		switch (floatSequence)
		{
		case 1:
			buffer.Add(b0); buffer.Add(b1); buffer.Add(b2); buffer.Add(b3);
			break;
		case 2:
			buffer.Add(b1); buffer.Add(b0); buffer.Add(b3); buffer.Add(b2);
			break;
		case 3:
			buffer.Add(b3); buffer.Add(b2); buffer.Add(b1); buffer.Add(b0);
			break;
		default:
			buffer.Add(b2); buffer.Add(b3); buffer.Add(b0); buffer.Add(b1);
			break;
		}
	}

	/// <summary>浮点四种字节顺序（脚本 280-300 行；<c>struct.pack('&lt;f')</c> 为 f0..f3 小端）。</summary>
	private static void AppendFloat(List<byte> buffer, float value, int floatSequence)
	{
		byte[] f = BitConverter.GetBytes(value);
		switch (floatSequence)
		{
		case 1:
			buffer.Add(f[3]); buffer.Add(f[2]); buffer.Add(f[1]); buffer.Add(f[0]);
			break;
		case 2:
			buffer.Add(f[2]); buffer.Add(f[3]); buffer.Add(f[0]); buffer.Add(f[1]);
			break;
		case 3:
			buffer.Add(f[0]); buffer.Add(f[1]); buffer.Add(f[2]); buffer.Add(f[3]);
			break;
		default:
			buffer.Add(f[1]); buffer.Add(f[0]); buffer.Add(f[3]); buffer.Add(f[2]);
			break;
		}
	}

	/// <summary>
	/// 字符串/字节按 2 字节一组写入：FloatSequence 1/4 原序、2/3 组内交换（脚本 302-336 行）。
	/// 奇数尾字节：字符串按原厂 <c>to_bytes(2,'big'/'little')</c>（1/4 为 00 c，2/3 为 c 00），
	/// 字节按原厂补 0 后再交换（1/4 为 c 00，2/3 为 00 c）。
	/// </summary>
	private static void AppendPairs(List<byte> buffer, byte[] source, int length, int floatSequence, bool tailBigEndian)
	{
		source ??= Array.Empty<byte>();
		int count = Math.Max(0, Math.Min(length, source.Length));
		bool swap = floatSequence == 2 || floatSequence == 3;
		int pairs = count / 2;
		for (int i = 0; i < pairs; i++)
		{
			byte a = source[i * 2];
			byte b = source[i * 2 + 1];
			if (swap)
			{
				buffer.Add(b);
				buffer.Add(a);
			}
			else
			{
				buffer.Add(a);
				buffer.Add(b);
			}
		}
		if ((count & 1) != 0)
		{
			byte tail = source[count - 1];
			bool tailFirst = tailBigEndian ? swap : !swap;
			if (tailFirst)
			{
				buffer.Add(tail);
				buffer.Add(0x00);
			}
			else
			{
				buffer.Add(0x00);
				buffer.Add(tail);
			}
		}
	}

	private static void WriteInt32BigEndian(byte[] buffer, int offset, int value)
	{
		buffer[offset] = (byte)(value >> 24);
		buffer[offset + 1] = (byte)(value >> 16);
		buffer[offset + 2] = (byte)(value >> 8);
		buffer[offset + 3] = (byte)value;
	}
}
