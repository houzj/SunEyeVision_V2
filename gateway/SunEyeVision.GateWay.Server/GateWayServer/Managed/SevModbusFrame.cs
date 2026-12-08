using System;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// Modbus 帧构造与解析（RTU / ASCII）。
///
/// 依据：
/// <list type="bullet">
/// <item>功能码取值来自地址参数 <c>FunctionCode</c> 的枚举名
/// （<c>GateWay/Module/ModbusModule/ModbusModuleAddressAlgorithmTab.xml</c>：<c>Read03</c>=1、<c>Read04</c>=2、<c>Write16</c>=3，
/// 枚举值是序号而非功能码本身，功能码由 <c>Name</c> 决定）。</item>
/// <item>站号 <c>DeviceId</c>、起始 <c>RegisterAddress</c>、数量 <c>RegisterNum</c>、超时 <c>OverTime</c>、
/// 协议 <c>ProtocolType</c>（<c>RTU</c>=1、<c>ASCII</c>=2）来自同文件地址页签，默认值 DeviceId=1、
/// RegisterAddress=0、RegisterNum=20、OverTime=200（同文件 <c>DefaultValue</c>）。</item>
/// <item>帧格式为 Modbus 公开规范：RTU 为二进制 + CRC16（多项式 0xA001、低字节在前）；
/// ASCII 为 <c>:</c> 起始、十六进制字符、LRC 校验、<c>\r\n</c> 结尾。</item>
/// </list>
/// 读取结果按 <c>RegisterNum</c> 个寄存器各 2 字节原样返回，不在本层做 16/32 位与浮点字节序换算
/// （<c>IntType</c> / <c>FloatSequence</c> 属界面显示换算，调用方 <c>CommunicationDevice</c> 已按原始字节展示）。
/// </summary>
internal static class SevModbusFrame
{
	/// <summary>读保持寄存器（功能码 0x03）。</summary>
	internal const byte FunctionReadHolding = 0x03;

	/// <summary>读输入寄存器（功能码 0x04）。</summary>
	internal const byte FunctionReadInput = 0x04;

	/// <summary>写多个寄存器（功能码 0x10）。</summary>
	internal const byte FunctionWriteMulti = 0x10;

	/// <summary>
	/// 把地址参数 <c>FunctionCode</c>（1=Read03、2=Read04、3=Write16）映射成真实功能码。
	/// 映射依据是同 XML 的 <c>EnumEntry.Name</c> 与 <c>Value</c> 一一对应。
	/// </summary>
	internal static bool TryMapFunctionCode(int functionCodeParam, out byte function)
	{
		switch (functionCodeParam)
		{
		case 1:
			function = FunctionReadHolding;
			return true;
		case 2:
			function = FunctionReadInput;
			return true;
		case 3:
			function = FunctionWriteMulti;
			return true;
		default:
			function = 0;
			return false;
		}
	}

	/// <summary>构造读请求帧（功能码 3/4）。</summary>
	internal static byte[] BuildReadRequest(byte slave, byte function, ushort startAddress, ushort registerCount, bool ascii)
	{
		if (function != FunctionReadHolding && function != FunctionReadInput)
		{
			throw new ArgumentOutOfRangeException(nameof(function), function, "读请求只接受功能码 0x03 / 0x04。");
		}
		if (registerCount == 0)
		{
			throw new ArgumentOutOfRangeException(nameof(registerCount), "寄存器数量必须大于 0。");
		}
		byte[] body =
		{
			slave,
			function,
			(byte)(startAddress >> 8),
			(byte)(startAddress & 0xFF),
			(byte)(registerCount >> 8),
			(byte)(registerCount & 0xFF)
		};
		return ascii ? WrapAscii(body) : WrapRtu(body);
	}

	/// <summary>构造写多寄存器请求帧（功能码 0x10），<paramref name="payload"/> 为寄存器字节（每寄存器 2 字节）。</summary>
	internal static byte[] BuildWriteMultiRequest(byte slave, ushort startAddress, byte[] payload, bool ascii)
	{
		if (payload == null || payload.Length == 0 || payload.Length % 2 != 0)
		{
			throw new ArgumentException("写多寄存器的载荷必须是非空且长度为 2 的整数倍。", nameof(payload));
		}
		ushort registerCount = (ushort)(payload.Length / 2);
		byte[] body = new byte[6 + payload.Length];
		body[0] = slave;
		body[1] = FunctionWriteMulti;
		body[2] = (byte)(startAddress >> 8);
		body[3] = (byte)(startAddress & 0xFF);
		body[4] = (byte)(registerCount >> 8);
		body[5] = (byte)(registerCount & 0xFF);
		body[6] = (byte)payload.Length;
		Array.Copy(payload, 0, body, 7, payload.Length);
		return ascii ? WrapAscii(body) : WrapRtu(body);
	}

	/// <summary>
	/// 解析读响应，返回寄存器原始字节（长度等于响应中的字节计数）。
	/// 异常响应（功能码最高位为 1）与校验失败都返回 false，由调用方转成明确错误码。
	/// </summary>
	internal static bool TryParseReadResponse(byte[] frame, int length, byte slave, byte function, bool ascii, out byte[] payload)
	{
		payload = null;
		if (!TryUnwrap(frame, length, ascii, out byte[] body))
		{
			return false;
		}
		if (body.Length < 3 || body[0] != slave)
		{
			return false;
		}
		if ((body[1] & 0x80) != 0)
		{
			// 异常响应：功能码最高位置 1，后跟异常码。不当作数据返回。
			return false;
		}
		if (body[1] != function)
		{
			return false;
		}
		int byteCount = body[2];
		if (byteCount <= 0 || body.Length != 3 + byteCount)
		{
			return false;
		}
		payload = new byte[byteCount];
		Array.Copy(body, 3, payload, 0, byteCount);
		return true;
	}

	/// <summary>解析写多寄存器响应（回显起始地址与数量）。</summary>
	internal static bool TryParseWriteResponse(byte[] frame, int length, byte slave, ushort startAddress, ushort registerCount, bool ascii)
	{
		if (!TryUnwrap(frame, length, ascii, out byte[] body))
		{
			return false;
		}
		if (body.Length != 6 || body[0] != slave || body[1] != FunctionWriteMulti)
		{
			return false;
		}
		ushort echoStart = (ushort)((body[2] << 8) | body[3]);
		ushort echoCount = (ushort)((body[4] << 8) | body[5]);
		return echoStart == startAddress && echoCount == registerCount;
	}

	/// <summary>
	/// 构造 Modbus TCP 读请求（MBAP 头 + PDU，无 CRC）。
	/// MBAP 依公开规范：事务号(2) + 协议号(2，固定 0) + 长度(2，单元号+PDU 字节数) + 单元号(1)。
	/// 串口才区分 RTU/ASCII；走 TCP/UDP 时统一用 MBAP（<c>ProtocolType</c> 只作用于串口）。
	/// </summary>
	internal static byte[] BuildReadRequestTcp(ushort transactionId, byte unitId, byte function, ushort startAddress, ushort registerCount)
	{
		if (function != FunctionReadHolding && function != FunctionReadInput)
		{
			throw new ArgumentOutOfRangeException(nameof(function), function, "读请求只接受功能码 0x03 / 0x04。");
		}
		if (registerCount == 0)
		{
			throw new ArgumentOutOfRangeException(nameof(registerCount), "寄存器数量必须大于 0。");
		}
		byte[] pdu =
		{
			function,
			(byte)(startAddress >> 8),
			(byte)(startAddress & 0xFF),
			(byte)(registerCount >> 8),
			(byte)(registerCount & 0xFF)
		};
		return WrapMbap(transactionId, unitId, pdu);
	}

	/// <summary>解析 Modbus TCP 读响应（校验事务号、协议号、单元号、功能码与长度后取寄存器字节）。</summary>
	internal static bool TryParseReadResponseTcp(byte[] frame, int length, ushort transactionId, byte unitId, byte function, out byte[] payload)
	{
		payload = null;
		if (!TryUnwrapMbap(frame, length, transactionId, unitId, out byte[] pdu))
		{
			return false;
		}
		if (pdu.Length < 2)
		{
			return false;
		}
		if ((pdu[0] & 0x80) != 0 || pdu[0] != function)
		{
			// 异常响应（功能码最高位置 1）不当作数据。
			return false;
		}
		if (pdu.Length < 2 + 1)
		{
			return false;
		}
		int byteCount = pdu[1];
		if (byteCount <= 0 || pdu.Length != 2 + byteCount)
		{
			return false;
		}
		payload = new byte[byteCount];
		Array.Copy(pdu, 2, payload, 0, byteCount);
		return true;
	}

	/// <summary>MBAP 包裹：事务号 + 协议号 0 + 长度 + 单元号 + PDU。</summary>
	private static byte[] WrapMbap(ushort transactionId, byte unitId, byte[] pdu)
	{
		byte[] frame = new byte[7 + pdu.Length];
		frame[0] = (byte)(transactionId >> 8);
		frame[1] = (byte)(transactionId & 0xFF);
		frame[2] = 0;
		frame[3] = 0;
		int lengthField = pdu.Length + 1;
		frame[4] = (byte)(lengthField >> 8);
		frame[5] = (byte)(lengthField & 0xFF);
		frame[6] = unitId;
		Array.Copy(pdu, 0, frame, 7, pdu.Length);
		return frame;
	}

	/// <summary>去掉 MBAP 并校验事务号/协议号/单元号/长度字段。</summary>
	private static bool TryUnwrapMbap(byte[] frame, int length, ushort transactionId, byte unitId, out byte[] pdu)
	{
		pdu = null;
		if (frame == null || length < 8)
		{
			return false;
		}
		if (frame[2] != 0 || frame[3] != 0)
		{
			return false;
		}
		ushort actualTransaction = (ushort)((frame[0] << 8) | frame[1]);
		if (actualTransaction != transactionId || frame[6] != unitId)
		{
			return false;
		}
		int lengthField = (frame[4] << 8) | frame[5];
		if (lengthField < 2 || 6 + lengthField > length)
		{
			return false;
		}
		pdu = new byte[lengthField - 1];
		Array.Copy(frame, 7, pdu, 0, pdu.Length);
		return true;
	}

	/// <summary>RTU：正文 + CRC16（低字节在前）。</summary>
	private static byte[] WrapRtu(byte[] body)
	{
		byte[] frame = new byte[body.Length + 2];
		Array.Copy(body, frame, body.Length);
		ushort crc = ComputeCrc16(body, 0, body.Length);
		frame[body.Length] = (byte)(crc & 0xFF);
		frame[body.Length + 1] = (byte)(crc >> 8);
		return frame;
	}

	/// <summary>ASCII：<c>:</c> + 十六进制正文 + LRC + <c>\r\n</c>。</summary>
	private static byte[] WrapAscii(byte[] body)
	{
		byte[] frame = new byte[1 + body.Length * 2 + 2 + 2];
		frame[0] = (byte)':';
		int index = 1;
		for (int i = 0; i < body.Length; i++)
		{
			frame[index++] = HexChar(body[i] >> 4);
			frame[index++] = HexChar(body[i] & 0x0F);
		}
		byte lrc = ComputeLrc(body, 0, body.Length);
		frame[index++] = HexChar(lrc >> 4);
		frame[index++] = HexChar(lrc & 0x0F);
		frame[index++] = (byte)'\r';
		frame[index] = (byte)'\n';
		return frame;
	}

	/// <summary>去掉帧包装并校验（RTU 校验 CRC、ASCII 解码并校验 LRC）。</summary>
	private static bool TryUnwrap(byte[] frame, int length, bool ascii, out byte[] body)
	{
		body = null;
		if (frame == null || length <= 0 || length > frame.Length)
		{
			return false;
		}
		if (ascii)
		{
			if (length < 5 || frame[0] != (byte)':')
			{
				return false;
			}
			int end = length;
			while (end > 1 && (frame[end - 1] == (byte)'\r' || frame[end - 1] == (byte)'\n'))
			{
				end--;
			}
			int hexLength = end - 1;
			if (hexLength % 2 != 0 || hexLength < 6)
			{
				return false;
			}
			byte[] decoded = new byte[hexLength / 2];
			for (int i = 0; i < decoded.Length; i++)
			{
				if (!TryParseHexPair(frame[1 + i * 2], frame[2 + i * 2], out decoded[i]))
				{
					return false;
				}
			}
			int bodyLength = decoded.Length - 1;
			byte expected = ComputeLrc(decoded, 0, bodyLength);
			if (decoded[bodyLength] != expected)
			{
				return false;
			}
			body = new byte[bodyLength];
			Array.Copy(decoded, body, bodyLength);
			return true;
		}
		if (length < 5)
		{
			return false;
		}
		int rtuBodyLength = length - 2;
		ushort expectedCrc = ComputeCrc16(frame, 0, rtuBodyLength);
		ushort actualCrc = (ushort)(frame[rtuBodyLength] | (frame[rtuBodyLength + 1] << 8));
		if (expectedCrc != actualCrc)
		{
			return false;
		}
		body = new byte[rtuBodyLength];
		Array.Copy(frame, body, rtuBodyLength);
		return true;
	}

	/// <summary>Modbus CRC16：初值 0xFFFF，多项式 0xA001（公开规范）。</summary>
	private static ushort ComputeCrc16(byte[] data, int offset, int count)
	{
		ushort crc = 0xFFFF;
		for (int i = 0; i < count; i++)
		{
			crc ^= data[offset + i];
			for (int bit = 0; bit < 8; bit++)
			{
				crc = (crc & 1) != 0 ? (ushort)((crc >> 1) ^ 0xA001) : (ushort)(crc >> 1);
			}
		}
		return crc;
	}

	/// <summary>ASCII LRC：正文各字节求和的二进制补码。</summary>
	private static byte ComputeLrc(byte[] data, int offset, int count)
	{
		byte sum = 0;
		for (int i = 0; i < count; i++)
		{
			sum += data[offset + i];
		}
		return (byte)((byte)(0x100 - sum) & 0xFF);
	}

	private static byte HexChar(int value)
	{
		return (byte)(value < 10 ? '0' + value : 'A' + (value - 10));
	}

	private static bool TryParseHexPair(byte high, byte low, out byte value)
	{
		value = 0;
		int h = HexValue(high);
		int l = HexValue(low);
		if (h < 0 || l < 0)
		{
			return false;
		}
		value = (byte)((h << 4) | l);
		return true;
	}

	private static int HexValue(byte ch)
	{
		if (ch >= (byte)'0' && ch <= (byte)'9')
		{
			return ch - '0';
		}
		if (ch >= (byte)'A' && ch <= (byte)'F')
		{
			return ch - 'A' + 10;
		}
		if (ch >= (byte)'a' && ch <= (byte)'f')
		{
			return ch - 'a' + 10;
		}
		return -1;
	}
}
