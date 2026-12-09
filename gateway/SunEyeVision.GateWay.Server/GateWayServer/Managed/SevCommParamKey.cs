using System;
using System.Collections.Generic;
using System.Globalization;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 模块 11000 通信参数键的解析与值格式（原厂口径，验收文档第 105 节）。
///
/// 写键：<c>WriteString-/WriteInt-/WriteFloat-/WriteBytes-{dev}#{addr}</c>。
/// 证据：平台内核 <c>CClientManager::PF_SetBinaryData</c> 按类型码恒拼 <c>%d#%d</c>
/// 并硬编码模块 11000，键原样作为二进制参数名下发（<c>.testdata/rea/imvs6000-pseudocode/04994_…:115/117</c>）。
/// 脚本托管层设备级写无地址段，缺省按 -1 处理。
///
/// 读键：<c>ReadData-{dev}#{addr}</c>（地址缺省 = 设备级 -1）。
/// 证据：<c>ReadDatasModule.dll</c> 字符串表 <c>ReadData-%d#</c>/<c>ReadData-%d</c>，
/// 平台取数入口 <c>GetBinaryDataForDataqueue(ID, nDataSize, "ReadData-设备#地址")</c>。
/// </summary>
internal static class SevCommParamKey
{
	/// <summary>设备级地址（无地址段时的取值）。</summary>
	internal const int DeviceLevelAddress = -1;

	/// <summary>单次读设备默认缓冲（ReadDatasModule 默认 RowNum=1 × 1024 字节）。</summary>
	internal const int DefaultReadSize = 1024;

	private const string WriteStringPrefix = "WriteString-";

	private const string WriteIntPrefix = "WriteInt-";

	private const string WriteFloatPrefix = "WriteFloat-";

	private const string WriteBytesPrefix = "WriteBytes-";

	private const string ReadDataPrefix = "ReadData-";

	/// <summary>该参数键是否通信写命令（四种 Write 前缀之一）。</summary>
	internal static bool IsWriteKey(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return false;
		}
		return key.StartsWith(WriteStringPrefix, StringComparison.Ordinal)
			|| key.StartsWith(WriteIntPrefix, StringComparison.Ordinal)
			|| key.StartsWith(WriteFloatPrefix, StringComparison.Ordinal)
			|| key.StartsWith(WriteBytesPrefix, StringComparison.Ordinal);
	}

	/// <summary>该参数键是否通信读命令（<c>ReadData-</c> 前缀）。</summary>
	internal static bool IsReadKey(string key)
	{
		return !string.IsNullOrEmpty(key) && key.StartsWith(ReadDataPrefix, StringComparison.Ordinal);
	}

	/// <summary>解析通信写键；未知前缀、设备号非数字、地址段非法、分段超过两段一律拒绝。</summary>
	internal static bool TryParseWriteKey(string key, out string operation, out uint moduleId, out int addressId)
	{
		operation = null;
		moduleId = 0u;
		addressId = DeviceLevelAddress;
		if (string.IsNullOrEmpty(key))
		{
			return false;
		}
		string rest;
		if (key.StartsWith(WriteStringPrefix, StringComparison.Ordinal))
		{
			operation = "WriteString";
			rest = key.Substring(WriteStringPrefix.Length);
		}
		else if (key.StartsWith(WriteBytesPrefix, StringComparison.Ordinal))
		{
			operation = "WriteBytes";
			rest = key.Substring(WriteBytesPrefix.Length);
		}
		else if (key.StartsWith(WriteIntPrefix, StringComparison.Ordinal))
		{
			operation = "WriteInt";
			rest = key.Substring(WriteIntPrefix.Length);
		}
		else if (key.StartsWith(WriteFloatPrefix, StringComparison.Ordinal))
		{
			operation = "WriteFloat";
			rest = key.Substring(WriteFloatPrefix.Length);
		}
		else
		{
			return false;
		}
		return TryParseDeviceAddress(rest, out moduleId, out addressId);
	}

	/// <summary>解析通信读键 <c>ReadData-{dev}#{addr}</c>（地址缺省 = 设备级 -1）。</summary>
	internal static bool TryParseReadKey(string key, out uint moduleId, out int addressId)
	{
		moduleId = 0u;
		addressId = DeviceLevelAddress;
		if (!IsReadKey(key))
		{
			return false;
		}
		return TryParseDeviceAddress(key.Substring(ReadDataPrefix.Length), out moduleId, out addressId);
	}

	/// <summary>拆 <c>{dev}</c> 或 <c>{dev}#{addr}</c>；两段都按不变文化解析，失败即拒绝。</summary>
	private static bool TryParseDeviceAddress(string rest, out uint moduleId, out int addressId)
	{
		moduleId = 0u;
		addressId = DeviceLevelAddress;
		string[] parts = rest.Split('#');
		if (parts.Length > 2 || parts.Length == 0)
		{
			return false;
		}
		if (!uint.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out moduleId))
		{
			return false;
		}
		if (parts.Length == 2
			&& !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out addressId))
		{
			return false;
		}
		return true;
	}

	/// <summary>小端 int 字节 → <c>1;2</c>（原厂脚本 <c>SendCommDeviceData</c> 用 <c>;</c> 分隔，对称）。</summary>
	internal static string FormatInts(byte[] value)
	{
		if (value == null || value.Length == 0)
		{
			return string.Empty;
		}
		List<string> parts = new List<string>(value.Length / 4);
		for (int i = 0; i + 4 <= value.Length; i += 4)
		{
			parts.Add(BitConverter.ToInt32(value, i).ToString(CultureInfo.InvariantCulture));
		}
		return string.Join(";", parts);
	}

	/// <summary>小端 float 字节 → <c>1.5;2.5</c>（同上，<c>;</c> 分隔）。</summary>
	internal static string FormatFloats(byte[] value)
	{
		if (value == null || value.Length == 0)
		{
			return string.Empty;
		}
		List<string> parts = new List<string>(value.Length / 4);
		for (int i = 0; i + 4 <= value.Length; i += 4)
		{
			parts.Add(BitConverter.ToSingle(value, i).ToString("R", CultureInfo.InvariantCulture));
		}
		return string.Join(";", parts);
	}
}
