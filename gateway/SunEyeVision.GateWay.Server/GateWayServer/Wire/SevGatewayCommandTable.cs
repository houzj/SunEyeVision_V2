using System;
using System.Collections.Generic;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 网关 cmd 通道的命令码表：命令码 ↔ 命令名 ↔ 是否有原厂证据。
/// <para>
/// 原厂 <c>GW-PlatformSDK.dll</c> 的 55 个导出每个都「组包 → 发服务 → 解包」，命令码以立即数形式
/// 硬编码在原生 DLL 内（例证：<c>GW_PF_AddModule</c> 用 <c>0x3e9</c>=1001，
/// <c>GW_PF_WriteInt/WriteFloat</c> 用 <c>0x7d7</c>=2007，<c>GW_PF_WriteBySendEvent</c> 用 <c>0x7d5</c>=2005，
/// 证据见 <c>docs/collaboration/current_task.md</c> 通信网关各批记录）。
/// 本仓没有原生库的反编译产物，只有下列 9 个命令码有证据；
/// 其余命令按 <see cref="LocalCommandBase"/> 起的**产品自有号段**编码，
/// <see cref="HasVendorEvidence"/> 标 false，报告里逐项登记，绝不冒称原厂号。
/// </para>
/// <para>
/// 分派规则：命令码能查到就在表中；命令码为 0 时按 <c>head.description</c>（原厂同名 API 名，
/// 例如 <c>AddModule</c>）定位；两者都查不到即
/// <see cref="SevGatewayWire.ErrorUnknownCommand"/>，不做静默丢弃。
/// </para>
/// </summary>
internal static class SevGatewayCommandTable
{
	/// <summary>无原厂证据命令的起始号（产品自有号段，仅本产品两端使用，不与原厂互通）。</summary>
	internal const int LocalCommandBase = 9001;

	/// <summary>一条命令登记。</summary>
	internal sealed class Entry
	{
		internal Entry(int code, string name, bool hasVendorEvidence)
		{
			Code = code;
			Name = name;
			HasVendorEvidence = hasVendorEvidence;
		}

		/// <summary>命令码。</summary>
		internal int Code { get; }

		/// <summary>命令名（原厂导出名去掉 <c>GW_PF_</c> 前缀，如 <c>AddModule</c>）。</summary>
		internal string Name { get; }

		/// <summary>命令码是否有原厂证据；false 表示号段为产品自有。</summary>
		internal bool HasVendorEvidence { get; }
	}

	// ---------- 命令名（与 NativeMethods.GW_PF_* 一一对应） ----------

	internal const string AddModule = "AddModule";
	internal const string SetModuleParam = "SetModuleParam";
	internal const string GetModuleParam = "GetModuleParam";
	internal const string GetPubAddress = "GetPubAddress";
	internal const string WriteBySendEvent = "WriteBySendEvent";
	internal const string WriteNumber = "WriteNumber";
	internal const string GetAllModules = "GetAllModules";
	internal const string GetEventId = "GetEventId";
	internal const string GetSerialList = "GetSerialList";

	private static readonly Entry[] Entries =
	{
		// ---- 原厂命令码有证据（9 条） ----
		new Entry(1001, AddModule, true),
		new Entry(1007, SetModuleParam, true),
		new Entry(1008, GetModuleParam, true),
		new Entry(1031, GetPubAddress, true),
		new Entry(2005, WriteBySendEvent, true),
		new Entry(2007, WriteNumber, true),
		new Entry(2011, GetAllModules, true),
		new Entry(2018, GetEventId, true),
		new Entry(4003, GetSerialList, true),

		// ---- 以下命令码为产品自有号段（原厂号未取证，按名分派同样可用） ----
		new Entry(9001, "UpdateModule", false),
		new Entry(9002, "DeleteModule", false),
		new Entry(9003, "GetModuleInfo", false),
		new Entry(9004, "AddModuleAddress", false),
		new Entry(9005, "DeleteModuleAddress", false),
		new Entry(9006, "GetModuleAllAddressInfo", false),
		new Entry(9007, "GetAllParam", false),
		new Entry(9008, "WriteString", false),
		new Entry(9009, "WriteBytes", false),
		new Entry(9010, "ReadData", false),
		new Entry(9011, "GetSvcSerialMode", false),
		new Entry(9012, "SetSvcSerialMode", false),
		new Entry(9013, "SetNormalParam", false),
		new Entry(9014, "GetNormalParam", false),
		new Entry(9015, "AddHeart", false),
		new Entry(9016, "DeleteHeart", false),
		new Entry(9017, "AddRecvEvent", false),
		new Entry(9018, "DeleteRecvEvent", false),
		new Entry(9019, "SetRecvEventInputRule", false),
		new Entry(9020, "GetRecvEventInputRule", false),
		new Entry(9021, "SetRecvEventOutputRule", false),
		new Entry(9022, "GetRecvEventOutputRule", false),
		new Entry(9023, "SetRecvEventInputBytesParam", false),
		new Entry(9024, "GetRecvEventInputBytesParam", false),
		new Entry(9025, "AddSendEvent", false),
		new Entry(9026, "DeleteSendEvent", false),
		new Entry(9027, "SetSendEventInputRule", false),
		new Entry(9028, "GetSendEventInputRule", false),
		new Entry(9029, "SetSendEventOutputRule", false),
		new Entry(9030, "GetSendEventOutputRule", false),
		new Entry(9031, "SaveSolution", false),
		new Entry(9032, "LoadSolution", false),
		new Entry(9033, "CloseSolution", false),
		new Entry(9034, "GetGeneralLightList", false),
		new Entry(9035, "GetRecvEventOutputExternalRule", false),
		new Entry(9036, "GetSendEventSrciptPath", false)
	};

	private static readonly Dictionary<string, Entry> ByName = BuildByName();

	private static readonly Dictionary<int, Entry> ByCode = BuildByCode();

	private static Dictionary<string, Entry> BuildByName()
	{
		Dictionary<string, Entry> map = new Dictionary<string, Entry>(StringComparer.Ordinal);
		foreach (Entry entry in Entries)
		{
			map[entry.Name] = entry;
		}
		return map;
	}

	private static Dictionary<int, Entry> BuildByCode()
	{
		Dictionary<int, Entry> map = new Dictionary<int, Entry>();
		foreach (Entry entry in Entries)
		{
			map[entry.Code] = entry;
		}
		return map;
	}

	/// <summary>全部登记（顺序即上表顺序）。</summary>
	internal static IReadOnlyList<Entry> All => Entries;

	/// <summary>按命令名查登记。</summary>
	internal static bool TryGetByName(string name, out Entry entry)
	{
		entry = null;
		return name != null && ByName.TryGetValue(name, out entry);
	}

	/// <summary>按命令码查登记。</summary>
	internal static bool TryGetByCode(int code, out Entry entry)
	{
		entry = null;
		return ByCode.TryGetValue(code, out entry);
	}

	/// <summary>取命令码（无证据命令返回产品自有号）。</summary>
	internal static int CodeOf(string name)
	{
		return TryGetByName(name, out Entry entry) ? entry.Code : 0;
	}

	/// <summary>
	/// 定位命令：先按命令码，再按命令名；两处都找不到返回 false（调用方报
	/// <see cref="SevGatewayWire.ErrorUnknownCommand"/>）。
	/// </summary>
	internal static bool TryResolve(int command, string name, out Entry entry)
	{
		if (command != 0 && TryGetByCode(command, out entry))
		{
			// 命令码命中后，若同时给了命令名则要求一致，避免两端号/名错配静默执行错命令。
			if (!string.IsNullOrEmpty(name) && !string.Equals(name, entry.Name, StringComparison.Ordinal))
			{
				entry = null;
				return false;
			}
			return true;
		}
		if (!string.IsNullOrEmpty(name) && TryGetByName(name, out entry))
		{
			return true;
		}
		entry = null;
		return false;
	}
}
