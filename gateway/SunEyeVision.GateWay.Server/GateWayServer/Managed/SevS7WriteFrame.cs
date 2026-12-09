using System;
using System.Collections.Generic;
using Def = SunEyeVision.GateWay.Server.GatewaySdkDefine;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// S7comm <c>Write Var(0x05)</c> 请求帧构造与应答校验。
///
/// 证据（原厂随模块发布的协议脚本，按模块目录成对出现）：
/// <list type="bullet">
/// <item><c>SiemensS7S1200Module.py:250-391</c> <c>WriteArrayAssembly(paramlist, datalist)</c>：
/// TPKT(<c>03 00 len</c>) + COTP DT(<c>02 F0 80</c>) + S7 头(<c>32 01 00 00 pduRef 00 0E dataLen</c>) +
/// 参数(<c>05 01 12 0A 10</c> 传输尺寸 长度=字节数 DB 区域 bit地址) +
/// 数据项(<c>00 03</c> 位写 / <c>00 04</c> 字写 + 2 字节 bit 长度 + 值)。</item>
/// <item><c>SiemensS200SmartModule.py:250-369</c> 同一函数：字符串/字节写不写 <c>DataLen</c>/<c>len</c> 两字节前缀，
/// 其余字节布局与 1200 一致。</item>
/// <item>应答：<c>SiemensS7S1200Module.py:394-405</c>（200 SMART 同名函数在 370 起）要求
/// 应答长度 22 且末字节 <c>0xFF</c>；即 Ack_Data 参数区 2 字节(<c>05 01</c>)+ 数据区 1 字节返回码。</item>
/// <item>模块 DLL <c>SiemensS7S1200Module.dll</c>（sha256 <c>2db9666690caf615e87868143f942d298743a77aecd6c27f304121814ce4dfe9</c>，
/// 与 S200Smart/Omron 各模块 DLL 同一文件，是通用 shim）：
/// <c>CreateModule@0x18001c400</c> → <c>FUN_1800105f0@0x1800105f0</c> 置 <c>CMitsuModule::vftable@0x1800c6cb8</c>；
/// 该表 <c>+0x40</c>=<c>0x180013020</c>（引用名 <c>CMitsuModule::WriteBytes</c>，单地址写）、
/// <c>+0x48</c>=<c>0x180013240</c>（引用名 <c>CMitsuModule::WriteBlendData</c>，多值写）。</item>
/// </list>
///
/// 地址语义（同一脚本）：DM 区 DB 号取 <c>DB</c> 参数、起始地址 <c>OffsetNum*8</c>(bit)；
/// M 区 DB 号固定 0、起始地址 <c>DB*8</c>(bit)，<c>OffsetNum</c> 不参与
/// （<c>SiemensS7S1200Module.py:174-180</c>；UI 侧 M 模式隐藏 OffsetNum：
/// <c>GateWay/Module/SiemensS7S1200Module/SiemensS7S1200ModuleAddressAlgorithmTab.xml</c>
/// 的 <c>SoftElementType=2</c> Trigger → <c>OffsetNum</c> HiddenOperation）。
/// </summary>
internal static class SevS7WriteFrame
{
	/// <summary>S7 头固定长度（协议号/ROSCTR/冗余号/PDU 引用/参数长/数据长）。</summary>
	internal const int HeaderLength = 10;

	/// <summary>Write Var 参数长度：功能码 + 项数(2) + 单项规格 12 字节。</summary>
	internal const int ParamLength = 14;

	/// <summary>写应答固定长度：TPKT 4 + COTP 3 + S7 头 10 + 参数 2 + 数据 1（返回码）。</summary>
	internal const int AckLength = 22;

	/// <summary>写应答返回码（<c>WritePrase</c> 只认 <c>RecvData[21]==0xFF</c>）。</summary>
	internal const byte AckReturnCode = 0xFF;

	/// <summary>写参数功能码：Write Var。</summary>
	private const byte FunctionWriteVar = 0x05;

	/// <summary>数据项传输尺寸：位（<c>0x0003</c>）。</summary>
	private const byte DataKindBit = 0x03;

	/// <summary>数据项传输尺寸：字/字节（<c>0x0004</c>）。</summary>
	private const byte DataKindWord = 0x04;

	/// <summary>S7 单地址 <c>DataLen</c> 上限（AddressAlgorithmTab <c>MaxValue=256</c>）。</summary>
	internal const int MaxDataLen = 256;

	/// <summary>S7ANY 位地址上限（3 字节）。</summary>
	internal const int MaxBitAddress = 0xFFFFFF;

	/// <summary>
	/// 组一帧 Write Var。
	/// </summary>
	/// <param name="area">区域标识：<c>0x84</c>=DB、<c>0x83</c>=M。</param>
	/// <param name="dbNumber">DB 号（M 区为 0）。</param>
	/// <param name="bitAddress">S7ANY 起始位地址（bit）。</param>
	/// <param name="intDataType">地址 <c>IntDataType</c>：1=16bit、2=32bit、3=BOOL、4=8bit。</param>
	/// <param name="dataLenLimit">地址 <c>DataLen</c>：原厂用它做「实际写入字节数」上限（脚本 368-369 行）。</param>
	/// <param name="s200Layout">200 SMART 脚本的字符串/字节布局（不写长度前缀）。</param>
	/// <param name="values">待写入值（原厂 <c>datalist</c>，按声明类型逐项编码）。</param>
	/// <param name="pduRef">S7 PDU 引用（脚本固定 0x0001，本侧按会话自增，PLC 只回显）。</param>
	internal static bool TryBuild(byte area, ushort dbNumber, int bitAddress, int intDataType, int dataLenLimit,
		bool s200Layout, IReadOnlyList<SevSendValue> values, ushort pduRef, out byte[] frame, out string error)
	{
		frame = null;
		error = null;
		if (values == null || values.Count < 1)
		{
			error = "写入值列表为空（原厂脚本对空 datalist 组出零长数据帧，本侧按配置错误拒绝）";
			return false;
		}
		if (intDataType < 1 || intDataType > 4)
		{
			error = $"IntDataType={intDataType} 不在 1(16bit)/2(32bit)/3(BOOL)/4(8bit) 内";
			return false;
		}
		if (dataLenLimit < 0 || dataLenLimit > MaxDataLen)
		{
			error = $"DataLen={dataLenLimit} 越界（0..{MaxDataLen}）";
			return false;
		}
		if (bitAddress < 0 || bitAddress > MaxBitAddress)
		{
			error = $"起始 bit 地址 {bitAddress} 越界（0..{MaxBitAddress}）";
			return false;
		}

		if (!TryEncodeValues(values, intDataType, dataLenLimit, s200Layout, out byte[] payload, out int bits, out error))
		{
			return false;
		}
		// 原厂脚本 368-369 行：实际写入字节数大于地址 DataLen 直接返回空帧。
		if (bits / 8 > dataLenLimit)
		{
			error = $"写入 {bits / 8} 字节超过地址 DataLen={dataLenLimit}（原厂脚本同口径拒绝，证据 SiemensS7S1200Module.py:368-369）";
			return false;
		}

		int total = 4 + 3 + HeaderLength + ParamLength + 4 + payload.Length;
		frame = new byte[total];
		frame[0] = 0x03; // TPKT 版本
		frame[1] = 0x00;
		frame[2] = (byte)(total >> 8);
		frame[3] = (byte)total;
		// COTP DT
		frame[4] = 0x02;
		frame[5] = 0xF0;
		frame[6] = 0x80;
		// S7 头（脚本 269-276 行）
		frame[7] = 0x32;
		frame[8] = 0x01; // ROSCTR：Job（脚本注释误写 Ack_Data，值取 0x01）
		frame[9] = 0x00;
		frame[10] = 0x00;
		frame[11] = (byte)(pduRef >> 8);
		frame[12] = (byte)pduRef;
		frame[13] = 0x00;
		frame[14] = ParamLength;
		frame[15] = (byte)((payload.Length + 4) >> 8);
		frame[16] = (byte)(payload.Length + 4);
		// 参数区
		frame[17] = FunctionWriteVar;
		frame[18] = 0x01; // 项数 1
		frame[19] = 0x12; // 变量规格
		frame[20] = 0x0A; // 后续 10 字节
		frame[21] = 0x10; // 语法 S7ANY
		frame[22] = intDataType == 3 ? (byte)0x01 : (byte)0x02; // 传输尺寸：BIT / BYTE
		frame[23] = (byte)((bits / 8) >> 8); // 长度字段：脚本写「字节数」（381-383 行为 bit 长度）
		frame[24] = (byte)(bits / 8);
		frame[25] = (byte)(dbNumber >> 8);
		frame[26] = (byte)dbNumber;
		frame[27] = area;
		frame[28] = (byte)((bitAddress >> 16) & 0xFF);
		frame[29] = (byte)((bitAddress >> 8) & 0xFF);
		frame[30] = (byte)(bitAddress & 0xFF);
		// 数据项：脚本 305-311 行固定 4 字节头（0x00 + 位/字 + 2 字节 bit 长度）
		frame[31] = 0x00;
		frame[32] = intDataType == 3 ? DataKindBit : DataKindWord;
		frame[33] = (byte)(bits >> 8);
		frame[34] = (byte)bits;
		Array.Copy(payload, 0, frame, 35, payload.Length);
		return true;
	}

	/// <summary>
	/// 按原厂脚本编码值列表（<c>SiemensS7S1200Module.py:313-366</c>）。
	/// 返回值字节数与 bit 数（bit 数用于数据项头与长度字段）。
	/// </summary>
	private static bool TryEncodeValues(IReadOnlyList<SevSendValue> values, int intDataType, int dataLenLimit,
		bool s200Layout, out byte[] payload, out int bits, out string error)
	{
		payload = null;
		bits = 0;
		error = null;
		List<byte> buffer = new List<byte>(values.Count * 4);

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
				if (!TryEncodeInt(value, i, intDataType, buffer, ref bits, out error))
				{
					return false;
				}
				break;

			case Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT:
				if (value.Value == null || value.Value.Length < 4)
				{
					error = $"第 {i + 1} 项浮点值不足 4 字节";
					return false;
				}
				float real = BitConverter.ToSingle(value.Value, 0);
				byte[] raw = BitConverter.GetBytes(real); // 小端 f0..f3
				// 脚本 343-349 行：f3 f2 f1 f0（大端 IEEE754）
				buffer.Add(raw[3]);
				buffer.Add(raw[2]);
				buffer.Add(raw[1]);
				buffer.Add(raw[0]);
				bits += 32;
				break;

			case Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING:
			case Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE:
				byte[] data = value.Type == Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING
					? Slice(value.Value, SevSendValue.TextLength(value.Value ?? Array.Empty<byte>()))
					: Slice(value.Value, Math.Max(0, Math.Min(value.Length, value.Value?.Length ?? 0)));
				// 脚本 350-366 行：1200 先写 DataLen、再写长度，再写内容；200 SMART 只写内容。
				if (!s200Layout)
				{
					if (dataLenLimit > 255)
					{
						error = $"字符串/字节写需要把 DataLen={dataLenLimit} 写进 1 字节前缀，超出 0..255（原厂脚本 351/360 行）";
						return false;
					}
					if (data.Length > 255)
					{
						error = $"第 {i + 1} 项长度 {data.Length} 超出 1 字节长度前缀（原厂脚本 354/363 行）";
						return false;
					}
					buffer.Add((byte)dataLenLimit);
					bits += 8;
					buffer.Add((byte)data.Length);
					bits += 8;
				}
				buffer.AddRange(data);
				bits += 8 * data.Length;
				break;

			default:
				error = $"第 {i + 1} 项类型 {(int)value.Type} 不在 1/2/3/4 内";
				return false;
			}
		}

		payload = buffer.ToArray();
		return true;
	}

	/// <summary>整数值按 <c>IntDataType</c> 编码（脚本 316-342 行）。</summary>
	private static bool TryEncodeInt(SevSendValue value, int index, int intDataType, List<byte> buffer, ref int bits, out string error)
	{
		error = null;
		if (value.Value == null || value.Value.Length < 4)
		{
			error = $"第 {index + 1} 项整数值不足 4 字节";
			return false;
		}
		int number = BitConverter.ToInt32(value.Value, 0);
		switch (intDataType)
		{
		case 1:
			// 脚本 317-322 行：超 65535 / 小于 -32768 直接失败。
			if (number > 65535 || number < -32768)
			{
				error = $"第 {index + 1} 项整数 {number} 超出 INT16 可写范围 -32768..65535";
				return false;
			}
			buffer.Add((byte)((number >> 8) & 0xFF));
			buffer.Add((byte)(number & 0xFF));
			bits += 16;
			return true;

		case 2:
			buffer.Add((byte)((number >> 24) & 0xFF));
			buffer.Add((byte)((number >> 16) & 0xFF));
			buffer.Add((byte)((number >> 8) & 0xFF));
			buffer.Add((byte)(number & 0xFF));
			bits += 32;
			return true;

		case 3:
			// 脚本 333-339 行：BOOL 每值写 1 字节 0/1，且注释「目前按位只能写一个」→ 超过 8 bit 返回空。
			buffer.Add(number == 0 ? (byte)0x00 : (byte)0x01);
			bits += 8;
			if (bits > 8)
			{
				error = "BOOL 位写一次只能写一个值（原厂脚本 338-339 行）";
				return false;
			}
			return true;

		default: // 4 = 8bit
			// 原厂脚本对 8bit 走 to_bytes(length=1, signed=False)：值 >255 或 <0 会抛错使整帧失败，
			// 这里同口径直接拒绝，不静默截断（截断会把 300 写成 44）。
			if (number > 255 || number < 0)
			{
				error = $"8bit 值 {number} 超出 0..255（原厂 to_bytes(1) 会失败）";
				return false;
			}
			buffer.Add((byte)number);
			bits += 8;
			return true;
		}
	}

	private static byte[] Slice(byte[] source, int length)
	{
		source ??= Array.Empty<byte>();
		int count = Math.Max(0, Math.Min(length, source.Length));
		byte[] result = new byte[count];
		Array.Copy(source, result, count);
		return result;
	}

	/// <summary>
	/// 校验 Write Var 应答：TPKT/COTP/S7 头 + ROSCTR=0x03 + PDU 引用回显 + 参数区 <c>05 01</c> +
	/// 数据区 1 字节返回码 <c>0xFF</c>（脚本 397-403 行：应答必须 22 字节且 <c>RecvData[21]==0xFF</c>）。
	/// 22 = TPKT 4 + COTP 3 + Ack_Data 头 12（含 2 字节错误类/错误码）+ 参数 2 + 数据 1，
	/// 与脚本对读应答的偏移（返回码 21、数据 25）同一口径。
	/// </summary>
	internal static bool TryParseAck(byte[] frame, ushort pduRef, out string error)
	{
		error = null;
		if (frame == null || frame.Length < 12 || frame[0] != 0x03)
		{
			error = "应答不是 TPKT 帧";
			return false;
		}
		int s7 = 5 + frame[4];
		if (s7 + 12 > frame.Length || frame[s7] != 0x32)
		{
			error = "应答缺少 S7 头";
			return false;
		}
		byte rosctr = frame[s7 + 1];
		ushort replyRef = (ushort)((frame[s7 + 4] << 8) | frame[s7 + 5]);
		int paramLength = (frame[s7 + 6] << 8) | frame[s7 + 7];
		int dataLength = (frame[s7 + 8] << 8) | frame[s7 + 9];
		// Ack_Data 头 12 字节：错误类、错误码紧跟公共 10 字节头。
		int paramOffset = s7 + 12;
		if (paramOffset + paramLength + dataLength > frame.Length)
		{
			error = "应答参数/数据长度越界";
			return false;
		}
		if (paramLength == 0 && dataLength == 0)
		{
			byte errorClass = frame[s7 + 10];
			byte errorCode = frame[s7 + 11];
			error = $"PLC 拒绝写请求：错误类=0x{errorClass:X2} 错误码=0x{errorCode:X2}";
			return false;
		}
		if (rosctr != 0x03)
		{
			error = $"应答 ROSCTR=0x{rosctr:X2}，应为 0x03（Ack_Data）";
			return false;
		}
		if (replyRef != pduRef)
		{
			error = $"应答 PDU 引用 {replyRef} 与请求 {pduRef} 不匹配";
			return false;
		}
		if (paramLength < 2 || frame[paramOffset] != FunctionWriteVar)
		{
			error = $"应答参数区不是 Write Var(0x05)（功能码=0x{(paramLength > 0 ? frame[paramOffset] : 0):X2}）";
			return false;
		}
		if (dataLength < 1)
		{
			error = "应答数据区没有返回码";
			return false;
		}
		byte returnCode = frame[paramOffset + paramLength];
		if (returnCode != AckReturnCode)
		{
			error = $"写应答返回码=0x{returnCode:X2}（非 0xFF）";
			return false;
		}
		return true;
	}
}
