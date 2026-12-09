using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Def = SunEyeVision.GateWay.Server.GatewaySdkDefine;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 原厂批量写值的解码（所有协议族写帧共用）：把 <see cref="SevSendValue"/> 的原厂字段类型
/// （1 整数 / 2 浮点 / 3 字符串 / 4 字节）还原成脚本里的 Python 值类型
/// （<c>int</c> / <c>float</c> / <c>str</c> / <c>bytes</c>）。
///
/// 依据：原厂脚本对 <c>datalist</c> 逐项判断 <c>int == type(info)</c>、<c>float == type(info)</c>、
/// <c>str == type(info)</c>、<c>bytes == type(info)</c>（如 <c>MitsuModule.py:276-332</c>），
/// 即宿主按字段类型把它转成对应的 Python 值。
/// </summary>
internal static class SevWriteValueCodec
{
	/// <summary>脚本里参与分支的四种值类型。</summary>
	internal enum Kind
	{
		Int,
		Float,
		Text,
		Bytes
	}

	/// <summary>取出一个值的脚本类型与内容；整数/浮点不足 4 字节或类型不在 1..4 时返回 false。</summary>
	internal static bool TryRead(SevSendValue value, int index, out Kind kind, out int intValue, out float floatValue,
		out byte[] buffer, out int length, out string error)
	{
		kind = Kind.Int;
		intValue = 0;
		floatValue = 0f;
		buffer = null;
		length = 0;
		error = null;
		if (value == null)
		{
			error = $"第 {index + 1} 项为空";
			return false;
		}
		switch (value.Type)
		{
		case Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT:
			if (value.Value == null || value.Value.Length < 4)
			{
				error = $"第 {index + 1} 项整数值不足 4 字节";
				return false;
			}
			kind = Kind.Int;
			intValue = BitConverter.ToInt32(value.Value, 0);
			return true;

		case Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT:
			if (value.Value == null || value.Value.Length < 4)
			{
				error = $"第 {index + 1} 项浮点值不足 4 字节";
				return false;
			}
			kind = Kind.Float;
			floatValue = BitConverter.ToSingle(value.Value, 0);
			return true;

		case Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING:
			kind = Kind.Text;
			buffer = value.Value ?? Array.Empty<byte>();
			length = SevSendValue.TextLength(buffer);
			return true;

		case Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE:
			kind = Kind.Bytes;
			buffer = value.Value ?? Array.Empty<byte>();
			length = Math.Max(0, Math.Min(value.Length, buffer.Length));
			return true;

		default:
			error = $"第 {index + 1} 项的类型 {(int)value.Type} 不在 1/2/3/4 内";
			return false;
		}
	}

	/// <summary>
	/// 字符串值按原厂 <c>ord()</c> / <c>to_bytes(1)</c> 语义只接受单字节字符：
	/// 含 0x80 以上字节时原厂脚本要么写出被截断的字节，要么抛异常，本侧直接判组帧失败，不做静默截断。
	/// </summary>
	internal static bool TryEnsureSingleByteText(byte[] buffer, int length, int index, out string error)
	{
		error = null;
		if (buffer == null)
		{
			return true;
		}
		int count = Math.Min(length, buffer.Length);
		for (int i = 0; i < count; i++)
		{
			if (buffer[i] >= 0x80)
			{
				error = $"第 {index + 1} 项字符串含字节 0x{buffer[i]:X2}，原厂脚本按 ord()/to_bytes(1) 只处理单字节字符";
				return false;
			}
		}
		return true;
	}
}

/// <summary>
/// 三菱 MC 协议（<c>MitsuModule</c>）与 FX 编程口（<c>MitsuFxModule</c>）的批量写帧与回包校验。
///
/// 证据（原厂随包脚本，逐字节复刻）：
/// <list type="bullet">
/// <item><c>MitsuModule.py:240-631</c> <c>WriteArrayAssembly</c>：3E/3C/4C 三种帧、ASCII/二进制两种编码；
/// 帧内「请求数据长度」「软元件点数」都是最后回填（3E ASCII 的 <c>****</c>/<c>$$$$</c>、二进制的
/// <c>package[7][8]</c> 与 <c>package[19][20]</c>、4C 的 <c>package[20][21]</c>）。</item>
/// <item><c>MitsuModule.py:634-684</c> <c>WritePrase</c>：3E ASCII 判 <c>RecvData[18:22]=="0000"</c>、
/// 3E 二进制判 <c>[9:11]==00 00</c>、3C ASCII 判 <c>[11:15]=="QACK"</c>、4C 二进制判 <c>[14:16]==00 00</c>。</item>
/// <item><c>MitsuFxModule.py:83-159</c>：<c>05 + 站号(2 位小写十六进制) + "FFWW0D" + 地址(4 位) + 数据 +
/// 点数(2 位) + 校验和</c>，校验为「除 0x05 外全部字符逐字节求和取低 8 位」（同文件 <c>39-46</c>）。</item>
/// <item><c>MitsuFxModule.py:162-180</c> <c>WritePrase</c>：回包长度必须恰好 5 字节才返回 "ok"。</item>
/// </list>
///
/// 原厂写分支的实际能力边界（本侧显式拒绝，不组畸形帧）：
/// <list type="bullet">
/// <item>MC 的 <c>SoftElementType</c> 只处理 D(1)/M(2)：脚本 262-267 / 346-355 / 446-451 / 531-544 行对 X(3)/Y(4)
/// 不追加指令与软元件字母，组出的是缺指令的帧，且整数值会被静默丢弃。</item>
/// <item>MC 4C 写分支整条不可用：脚本 545 行对字符串型 <c>SoftElementNum</c> 调 <c>.to_bytes</c> 抛 <c>AttributeError</c>；
/// 即使传整数，555 行起对未初始化的 <c>nDataSize</c> 做 <c>+=</c> 抛 <c>UnboundLocalError</c>（读分支才初始化）。</item>
/// <item>M 区（位软元件）不接受浮点/字符串/字节：脚本 301-302 / 392-393 / 484-485 / 577-578 行返回空帧。</item>
/// <item>FX 写分支把软元件区写死为 <c>FFWW0D</c>（D 区），不读 <c>SoftElementType</c>；
/// 字符串值在 <c>'{:02X}'.format(str)</c> 处抛异常（同文件 138/148 行）——两者都拒绝。</item>
/// </list>
/// </summary>
internal static class SevMitsuWriteFrame
{
	/// <summary>3E ASCII 的固定头：副头部 5000 + 网络号 00 + PLC 号 FF + 目标模块 IO 03FF + 站号 00 + 长度(回填) + 监视定时器 0010。</summary>
	private const string Mc3EAsciiHeader = "500000FF03FF00****0010";

	/// <summary>3C ASCII 的固定头：STX + F9 + 网络号 00 + PLC 号 00 + 目标模块 IO FF + 站号 00（<c>MitsuModule.py:444-445</c>）。</summary>
	private const string Mc3CAsciiHeader = "F90000FF00";

	/// <summary>3E ASCII 请求数据长度的初始值 4+8+2+6+4 = 24（脚本 271 行，随数据增加）。</summary>
	private const int Mc3EAsciiBaseLength = 24;

	/// <summary>3E 二进制请求数据长度的初始值 2+4+3+1+2 = 12（脚本 359 行）。</summary>
	private const int Mc3EBinaryBaseLength = 12;

	/// <summary>FX 编程口写命令（<c>MitsuFxModule.py:100</c>）。</summary>
	private const string FxWriteCommand = "FFWW0D";

	/// <summary>FX 编程口请求起始符 ENQ（<c>MitsuFxModule.py:98</c>）。</summary>
	private const byte FxEnq = 0x05;

	/// <summary>MC ASCII 写指令 1401H（批量写，脚本写作 "1401"）。</summary>
	private const string McAsciiWriteCommand = "1401";

	/// <summary>MC 软元件代码：D=0xA8、M=0x90（脚本 353-355 行；X/Y 不在写分支内）。</summary>
	private const byte McDeviceCodeD = 0xA8;

	private const byte McDeviceCodeM = 0x90;

	/// <summary>
	/// 组 MC 批量写帧。参数取自地址节点：<c>FrameFormat</c>（1=3E、2=3C、3=4C）、<c>DataCode</c>（1=ASCII、2=Binary）、
	/// <c>SoftElementType</c>（1=D、2=M）、<c>IntDataType</c>（1=16bit、2=32bit）、<c>SoftElementAddress</c>、
	/// <c>SoftElementNum</c>（点数上限）。
	/// </summary>
	internal static bool TryBuildMc(int frameFormat, int dataCode, int elementType, int intDataType, int address,
		int maxPoints, IReadOnlyList<SevSendValue> values, out byte[] frame, out string error)
	{
		frame = null;
		error = null;
		if (elementType != 1 && elementType != 2)
		{
			error = $"SoftElementType={elementType}：原厂 MC 写分支只处理 D(1)/M(2)，X/Y 会组出缺指令与缺数据的畸形帧（MitsuModule.py:262-267/346-355/446-451/531-544）";
			return false;
		}
		if (intDataType != 1 && intDataType != 2)
		{
			error = $"IntDataType={intDataType} 不在 1(16bit)/2(32bit) 内";
			return false;
		}
		if (address < 0 || address > 0xFFFFFF)
		{
			error = $"SoftElementAddress={address} 超出 MC 3 字节软元件地址范围";
			return false;
		}
		if (maxPoints < 0)
		{
			error = $"SoftElementNum={maxPoints} 非法";
			return false;
		}
		if (values == null || values.Count < 1)
		{
			error = "写入值列表为空（原厂脚本组出只有帧头的空帧，本侧按配置错误拒绝）";
			return false;
		}

		if (frameFormat == 1)
		{
			return dataCode == 1
				? TryBuildMc3EAscii(elementType, intDataType, address, maxPoints, values, out frame, out error)
				: dataCode == 2
					? TryBuildMc3EBinary(elementType, intDataType, address, maxPoints, values, out frame, out error)
					: FailOut($"DataCode={dataCode}：3E 帧只支持 1(ASCII)/2(Binary)，原厂组空帧", out frame, out error);
		}
		if (frameFormat == 2)
		{
			return dataCode == 1
				? TryBuildMc3CAscii(elementType, intDataType, address, maxPoints, values, out frame, out error)
				: FailOut($"DataCode={dataCode}：3C 帧只有 ASCII 写分支（MitsuModule.py:443），原厂组空帧", out frame, out error);
		}
		if (frameFormat == 3)
		{
			// 原厂 4C 写分支不可用（逐项核对）：545 行对字符串型 SoftElementNum 调用 .to_bytes 抛 AttributeError；
			// 即使传入整数，555 行起对从未初始化的 nDataSize 做 += 抛 UnboundLocalError（读分支才初始化）。
			// 因此 4C 组不出帧，本侧显式拒绝，不按读分支的 4C 布局臆造写帧。
			return FailOut(
				$"FrameFormat=3(4C)：原厂写分支组不出帧（MitsuModule.py:545 对字符串参数调用 to_bytes 抛 AttributeError；"
				+ "555 行起 nDataSize 未初始化抛 UnboundLocalError），本侧拒绝发送",
				out frame, out error);
		}
		return FailOut($"FrameFormat={frameFormat} 不在 1(3E)/2(3C)/3(4C) 内，原厂组空帧", out frame, out error);
	}

	/// <summary>3E + ASCII（<c>MitsuModule.py:257-340</c>）。</summary>
	private static bool TryBuildMc3EAscii(int elementType, int intDataType, int address, int maxPoints,
		IReadOnlyList<SevSendValue> values, out byte[] frame, out string error)
	{
		frame = null;
		StringBuilder builder = new StringBuilder(Mc3EAsciiHeader);
		AppendMcAsciiCommand(builder, elementType);
		builder.Append(address.ToString("D6", CultureInfo.InvariantCulture));
		builder.Append("$$$$");
		int dataLength = Mc3EAsciiBaseLength;
		int writeNum = 0;
		if (!TryAppendMcAsciiData(builder, elementType, intDataType, values, ref dataLength, ref writeNum, out error))
		{
			return false;
		}
		if (writeNum > maxPoints)
		{
			error = $"实际写入点数 {writeNum} 超过地址声明的 SoftElementNum={maxPoints}（原厂组空帧，MitsuModule.py:334-336）";
			return false;
		}
		builder.Replace("****", dataLength.ToString("X4", CultureInfo.InvariantCulture));
		builder.Replace("$$$$", writeNum.ToString("X4", CultureInfo.InvariantCulture));
		frame = Encoding.ASCII.GetBytes(builder.ToString());
		return true;
	}

	/// <summary>3C + ASCII（<c>MitsuModule.py:442-523</c>）：无长度域，帧尾为 ETX。</summary>
	private static bool TryBuildMc3CAscii(int elementType, int intDataType, int address, int maxPoints,
		IReadOnlyList<SevSendValue> values, out byte[] frame, out string error)
	{
		frame = null;
		StringBuilder builder = new StringBuilder();
		builder.Append((char)0x02);
		builder.Append(Mc3CAsciiHeader);
		AppendMcAsciiCommand(builder, elementType);
		builder.Append(address.ToString("D6", CultureInfo.InvariantCulture));
		builder.Append("$$$$");
		int dataLength = Mc3EAsciiBaseLength;
		int writeNum = 0;
		if (!TryAppendMcAsciiData(builder, elementType, intDataType, values, ref dataLength, ref writeNum, out error))
		{
			return false;
		}
		if (writeNum > maxPoints)
		{
			error = $"实际写入点数 {writeNum} 超过地址声明的 SoftElementNum={maxPoints}（原厂组空帧，MitsuModule.py:518-520）";
			return false;
		}
		builder.Append((char)0x03);
		builder.Replace("$$$$", writeNum.ToString("X4", CultureInfo.InvariantCulture));
		frame = Encoding.ASCII.GetBytes(builder.ToString());
		return true;
	}

	/// <summary>
	/// 追加 MC ASCII 指令与软元件字母：脚本写 "14010000" + "D*"（D）或 "14010001" + "M*"（M），
	/// 即指令 1401H + 子指令 0000H/0001H（<c>MitsuModule.py:263-267/447-451</c>）。
	/// </summary>
	private static void AppendMcAsciiCommand(StringBuilder builder, int elementType)
	{
		builder.Append(McAsciiWriteCommand);
		builder.Append(elementType == 1 ? "0000" : "0100");
		builder.Append(elementType == 1 ? "D*" : "M*");
	}

	/// <summary>
	/// MC ASCII 数据域（<c>MitsuModule.py:274-332</c>）：16 位整数 4 字符、32 位整数低字在前 8 字符、
	/// 浮点按「字交换」4 字节 8 字符、字符串/字节每两字节一组（后一字符在前）。
	/// </summary>
	private static bool TryAppendMcAsciiData(StringBuilder builder, int elementType, int intDataType,
		IReadOnlyList<SevSendValue> values, ref int dataLength, ref int writeNum, out string error)
	{
		error = null;
		for (int i = 0; i < values.Count; i++)
		{
			if (!SevWriteValueCodec.TryRead(values[i], i, out SevWriteValueCodec.Kind kind, out int intValue,
				out float floatValue, out byte[] buffer, out int length, out error))
			{
				return false;
			}

			switch (kind)
			{
			case SevWriteValueCodec.Kind.Int:
				if (elementType == 1)
				{
					if (intDataType == 1)
					{
						if (intValue > 65535 || intValue < -32768)
						{
							error = $"第 {i + 1} 项整数 {intValue} 超出 INT16 可写范围 -32768..65535（MitsuModule.py:279-281）";
							return false;
						}
						builder.Append((intValue & 0xFFFF).ToString("X4", CultureInfo.InvariantCulture));
						dataLength += 4;
						writeNum += 1;
					}
					else
					{
						string hex = ((long)intValue & 0xFFFFFFFF).ToString("X8", CultureInfo.InvariantCulture);
						builder.Append(hex, 4, 4);
						builder.Append(hex, 0, 4);
						dataLength += 8;
						writeNum += 2;
					}
				}
				else
				{
					// M 区位写：0 → "0"、非 0 → "1"，每值 1 点。
					builder.Append(intValue == 0 ? "0" : "1");
					dataLength += 1;
					writeNum += 1;
				}
				break;

			case SevWriteValueCodec.Kind.Float:
				if (elementType == 2)
				{
					error = $"第 {i + 1} 项为浮点：M 区位软元件不接受浮点（MitsuModule.py:300-302）";
					return false;
				}
				AppendMcAsciiFloat(builder, floatValue);
				dataLength += 8;
				writeNum += 2;
				break;

			case SevWriteValueCodec.Kind.Text:
			case SevWriteValueCodec.Kind.Bytes:
				if (elementType == 2)
				{
					error = $"第 {i + 1} 项为字符串/字节：M 区位软元件不接受（MitsuModule.py:311-313/323）";
					return false;
				}
				if (kind == SevWriteValueCodec.Kind.Text
					&& !SevWriteValueCodec.TryEnsureSingleByteText(buffer, length, i, out error))
				{
					return false;
				}
				int pairs = (length + 1) / 2;
				for (int p = 0; p < pairs; p++)
				{
					int first = p * 2 < length ? (buffer != null && p * 2 < buffer.Length ? buffer[p * 2] : 0) : 0;
					int second = p * 2 + 1 < length ? (buffer != null && p * 2 + 1 < buffer.Length ? buffer[p * 2 + 1] : 0) : 0;
					if (p * 2 + 1 < length)
					{
						builder.Append(second.ToString("X2", CultureInfo.InvariantCulture));
						builder.Append(first.ToString("X2", CultureInfo.InvariantCulture));
					}
					else
					{
						builder.Append(first.ToString("X4", CultureInfo.InvariantCulture));
					}
					dataLength += 4;
					writeNum += 1;
				}
				break;
			}
		}
		return true;
	}

	/// <summary>ASCII 浮点：脚本 304-308 行取 <c>struct.pack('f')</c> 的 [1][0][3][2]，即「字交换」大端。</summary>
	private static void AppendMcAsciiFloat(StringBuilder builder, float value)
	{
		byte[] raw = BitConverter.GetBytes(value);
		builder.Append(raw[1].ToString("X2", CultureInfo.InvariantCulture));
		builder.Append(raw[0].ToString("X2", CultureInfo.InvariantCulture));
		builder.Append(raw[3].ToString("X2", CultureInfo.InvariantCulture));
		builder.Append(raw[2].ToString("X2", CultureInfo.InvariantCulture));
	}

	/// <summary>3E + 二进制（<c>MitsuModule.py:343-439</c>）。</summary>
	private static bool TryBuildMc3EBinary(int elementType, int intDataType, int address, int maxPoints,
		IReadOnlyList<SevSendValue> values, out byte[] frame, out string error)
	{
		frame = null;
		List<byte> buffer = new List<byte>(64)
		{
			0x50, 0x00, 0x00, 0xFF, 0xFF, 0x03, 0x00, 0x0C, 0x00, 0x10, 0x00
		};
		buffer.Add(0x01);
		buffer.Add(0x14);
		buffer.Add(elementType == 1 ? (byte)0x00 : (byte)0x01);
		buffer.Add(0x00);
		buffer.Add((byte)(address & 0xFF));
		buffer.Add((byte)((address >> 8) & 0xFF));
		buffer.Add((byte)((address >> 16) & 0xFF));
		buffer.Add(elementType == 1 ? McDeviceCodeD : McDeviceCodeM);
		int pointsIndex = buffer.Count;
		buffer.Add(0x00);
		buffer.Add(0x00);
		int dataLength = Mc3EBinaryBaseLength;
		int writeNum = 0;
		if (!TryAppendMcBinaryData(buffer, elementType, intDataType, values, ref dataLength, ref writeNum, out error))
		{
			return false;
		}
		if (writeNum > maxPoints)
		{
			error = $"实际写入点数 {writeNum} 超过地址声明的 SoftElementNum={maxPoints}（原厂组空帧，MitsuModule.py:430-432）";
			return false;
		}
		if (elementType == 2)
		{
			// 位软元件每字节打包 2 点（脚本 428-429 行）。
			dataLength += writeNum / 2 + writeNum % 2;
		}
		byte[] result = buffer.ToArray();
		result[pointsIndex] = (byte)(writeNum & 0xFF);
		result[pointsIndex + 1] = (byte)((writeNum >> 8) & 0xFF);
		result[7] = (byte)(dataLength & 0xFF);
		result[8] = (byte)((dataLength >> 8) & 0xFF);
		frame = result;
		return true;
	}

	/// <summary>
	/// MC 二进制数据域（<c>MitsuModule.py:362-427</c>）：16 位 2 字节小端、32 位 4 字节小端、
	/// 浮点 4 字节小端、字符串/字节每两字节一组（原序）、奇数尾按 2 字节小端补 0。
	/// </summary>
	private static bool TryAppendMcBinaryData(List<byte> buffer, int elementType, int intDataType,
		IReadOnlyList<SevSendValue> values, ref int dataLength, ref int writeNum, out string error)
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
				if (elementType == 1)
				{
					if (intDataType == 1)
					{
						if (intValue > 65535 || intValue < -32768)
						{
							error = $"第 {i + 1} 项整数 {intValue} 超出 INT16 可写范围 -32768..65535（MitsuModule.py:366-368）";
							return false;
						}
						buffer.Add((byte)(intValue & 0xFF));
						buffer.Add((byte)((intValue >> 8) & 0xFF));
						dataLength += 2;
						writeNum += 1;
					}
					else
					{
						buffer.Add((byte)(intValue & 0xFF));
						buffer.Add((byte)((intValue >> 8) & 0xFF));
						buffer.Add((byte)((intValue >> 16) & 0xFF));
						buffer.Add((byte)((intValue >> 24) & 0xFF));
						dataLength += 4;
						writeNum += 2;
					}
				}
				else
				{
					// 位软元件：每字节打包 2 点，bit0 占 0x10、bit1 占 0x01（脚本 376-390 行）。
					if (writeNum % 2 == 0)
					{
						buffer.Add(intValue == 0 ? (byte)0x00 : (byte)0x10);
					}
					else if (intValue != 0)
					{
						int last = buffer.Count - 1;
						if (buffer[last] != 0x00)
						{
							buffer[last] = 0x11;
						}
					}
					writeNum += 1;
				}
				break;

			case SevWriteValueCodec.Kind.Float:
				if (elementType == 2)
				{
					error = $"第 {i + 1} 项为浮点：M 区位软元件不接受浮点（MitsuModule.py:391-393）";
					return false;
				}
				byte[] single = BitConverter.GetBytes(floatValue);
				buffer.AddRange(single);
				dataLength += 4;
				writeNum += 2;
				break;

			case SevWriteValueCodec.Kind.Text:
			case SevWriteValueCodec.Kind.Bytes:
				if (elementType == 2)
				{
					error = $"第 {i + 1} 项为字符串/字节：M 区位软元件不接受（MitsuModule.py:403-405/416）";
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
					byte first = p * 2 < length && raw != null && p * 2 < raw.Length ? raw[p * 2] : (byte)0;
					byte second = p * 2 + 1 < length && raw != null && p * 2 + 1 < raw.Length ? raw[p * 2 + 1] : (byte)0;
					buffer.Add(first);
					buffer.Add(second);
					dataLength += 2;
					writeNum += 1;
				}
				break;
			}
		}
		return true;
	}

	/// <summary>
	/// MC 回包校验（<c>MitsuModule.py:634-684</c> 的 <c>WritePrase</c>）：
	/// 3E ASCII 长度 ≥22 且 <c>[18:22]=="0000"</c>；3E 二进制 ≥11 且 <c>[9:11]==00 00</c>；
	/// 3C ASCII ≥15 且 <c>[11:15]=="QACK"</c>；4C 二进制 ≥16 且 <c>[14:16]==00 00</c>。
	/// </summary>
	internal static bool TryParseMcAck(int frameFormat, int dataCode, byte[] buffer, int length, out string error)
	{
		error = null;
		if (frameFormat == 1 && dataCode == 1)
		{
			if (length < 22)
			{
				error = $"3E/ASCII 回包 {length} 字符，短于脚本要求的 22";
				return false;
			}
			if (!AsciiEquals(buffer, 18, "0000"))
			{
				error = $"3E/ASCII 结束代码不是 \"0000\"（实际 \"{AsciiAt(buffer, 18, 4)}\"）";
				return false;
			}
			return true;
		}
		if (frameFormat == 1 && dataCode == 2)
		{
			if (length < 11)
			{
				error = $"3E/二进制回包 {length} 字节，短于脚本要求的 11";
				return false;
			}
			if (buffer[9] != 0x00 || buffer[10] != 0x00)
			{
				error = $"3E/二进制结束代码不是 00 00（实际 {buffer[9]:X2} {buffer[10]:X2}）";
				return false;
			}
			return true;
		}
		if (frameFormat == 2 && dataCode == 1)
		{
			if (length < 15)
			{
				error = $"3C/ASCII 回包 {length} 字符，短于脚本要求的 15";
				return false;
			}
			if (!AsciiEquals(buffer, 11, "QACK"))
			{
				error = $"3C/ASCII 回包 [11:15] 不是 \"QACK\"（实际 \"{AsciiAt(buffer, 11, 4)}\"）";
				return false;
			}
			return true;
		}
		if (frameFormat == 3 && dataCode == 2)
		{
			if (length < 16)
			{
				error = $"4C/二进制回包 {length} 字节，短于脚本要求的 16";
				return false;
			}
			if (buffer[14] != 0x00 || buffer[15] != 0x00)
			{
				error = $"4C/二进制结束代码不是 00 00（实际 {buffer[14]:X2} {buffer[15]:X2}）";
				return false;
			}
			return true;
		}
		error = $"FrameFormat={frameFormat}/DataCode={dataCode} 没有对应的回包校验分支（MitsuModule.py:646-683 组空串）";
		return false;
	}

	/// <summary>
	/// 组 FX 编程口写帧（<c>MitsuFxModule.py:83-159</c>）：
	/// <c>05 + 站号(2 位小写十六进制) + "FFWW0D" + 地址(4 位) + 数据 + 点数(2 位) + 校验和(2 位)</c>。
	/// 脚本把区域写死为 D 区，且字符串值在十六进制格式化处抛异常，两者都显式拒绝。
	/// </summary>
	internal static bool TryBuildFx(int elementType, int intDataType, int station, int address, int maxPoints,
		IReadOnlyList<SevSendValue> values, out byte[] frame, out string error)
	{
		frame = null;
		error = null;
		if (elementType != 1)
		{
			error = $"SoftElementType={elementType}：原厂 FX 写分支把区域写死为 FFWW0D（D 区，MitsuFxModule.py:100），不读该参数，按 M/X/Y 写会误写 D 区，拒绝";
			return false;
		}
		if (intDataType != 1 && intDataType != 2)
		{
			error = $"IntDataType={intDataType} 不在 1(16bit)/2(32bit) 内";
			return false;
		}
		if (station < 0 || station > 0xFF)
		{
			error = $"StationNum={station} 超出 2 位十六进制站号范围";
			return false;
		}
		if (address < 0 || address > 9999)
		{
			error = $"SoftElementAddress={address} 超出 4 位十进制地址范围 0..9999（脚本只做 zfill(4)，超出会组出 5 位地址的畸形帧）";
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

		StringBuilder builder = new StringBuilder();
		builder.Append((char)FxEnq);
		builder.Append(station.ToString("x2", CultureInfo.InvariantCulture));
		builder.Append(FxWriteCommand);
		builder.Append(address.ToString("D4", CultureInfo.InvariantCulture));
		builder.Append("$$");
		int writeNum = 0;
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
						error = $"第 {i + 1} 项整数 {intValue} 超出 INT16 可写范围 -32768..65535（MitsuFxModule.py:113-115）";
						return false;
					}
					builder.Append((intValue & 0xFFFF).ToString("X4", CultureInfo.InvariantCulture));
					writeNum += 1;
				}
				else
				{
					string hex = ((long)intValue & 0xFFFFFFFF).ToString("X8", CultureInfo.InvariantCulture);
					builder.Append(hex, 4, 4);
					builder.Append(hex, 0, 4);
					writeNum += 2;
				}
				break;

			case SevWriteValueCodec.Kind.Float:
				AppendMcAsciiFloat(builder, floatValue);
				writeNum += 2;
				break;

			case SevWriteValueCodec.Kind.Text:
				// 脚本 138/148 行把 str 直接交给 '{:02X}'.format（ValueError），原厂得不到可发送的字节。
				error = $"第 {i + 1} 项为字符串：原厂 FX 写分支在 MitsuFxModule.py:138/148 对 str 直接做 X 格式化会抛异常，组不出帧，拒绝（不擅自改成 bytes 语义）";
				return false;

			case SevWriteValueCodec.Kind.Bytes:
				int pairs = (length + 1) / 2;
				for (int p = 0; p < pairs; p++)
				{
					byte first = p * 2 < length && raw != null && p * 2 < raw.Length ? raw[p * 2] : (byte)0;
					byte second = p * 2 + 1 < length && raw != null && p * 2 + 1 < raw.Length ? raw[p * 2 + 1] : (byte)0;
					if (p * 2 + 1 < length)
					{
						builder.Append(second.ToString("X2", CultureInfo.InvariantCulture));
						builder.Append(first.ToString("X2", CultureInfo.InvariantCulture));
					}
					else
					{
						builder.Append(first.ToString("X4", CultureInfo.InvariantCulture));
					}
					writeNum += 1;
				}
				break;
			}
		}

		if (writeNum > maxPoints)
		{
			error = $"实际写入点数 {writeNum} 超过地址声明的 SoftElementNum={maxPoints}（原厂在 MitsuFxModule.py:155-158 处抛异常，组不出帧）";
			return false;
		}
		if (writeNum > 0xFF)
		{
			error = $"实际写入点数 {writeNum} 超出 2 位十六进制点数域";
			return false;
		}
		builder.Replace("$$", writeNum.ToString("X2", CultureInfo.InvariantCulture));

		// 校验和：除起始符 0x05 外全部字符逐字节求和取低 8 位（MitsuFxModule.py:39-46）。
		string body = builder.ToString();
		int sum = 0;
		for (int i = 1; i < body.Length; i++)
		{
			sum += (byte)body[i];
		}
		sum &= 0xFF;
		builder.Append(sum.ToString("X2", CultureInfo.InvariantCulture));
		frame = Encoding.ASCII.GetBytes(builder.ToString());
		return true;
	}

	/// <summary>FX 回包校验（<c>MitsuFxModule.py:162-180</c>）：长度必须恰好 5 字节。</summary>
	internal static bool TryParseFxAck(byte[] buffer, int length, out string error)
	{
		error = null;
		if (length != 5)
		{
			error = $"FX 回包 {length} 字节，原厂 WritePrase 要求恰好 5 字节（MitsuFxModule.py:168）";
			return false;
		}
		return true;
	}

	private static bool FailOut(string message, out byte[] frame, out string error)
	{
		frame = null;
		error = message;
		return false;
	}

	private static bool AsciiEquals(byte[] buffer, int offset, string text)
	{
		if (buffer == null || offset < 0 || offset + text.Length > buffer.Length)
		{
			return false;
		}
		for (int i = 0; i < text.Length; i++)
		{
			if (buffer[offset + i] != (byte)text[i])
			{
				return false;
			}
		}
		return true;
	}

	private static string AsciiAt(byte[] buffer, int offset, int count)
	{
		if (buffer == null || offset < 0 || offset + count > buffer.Length)
		{
			return "?";
		}
		return Encoding.ASCII.GetString(buffer, offset, count);
	}
}
