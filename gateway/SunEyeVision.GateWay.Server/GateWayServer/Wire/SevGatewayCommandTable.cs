using System;
using System.Collections.Generic;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 网关 cmd 通道的命令码表：命令码 ↔ 命令名 ↔ 是否有原厂证据。
/// <para>
/// 原厂 <c>GW-PlatformSDK.dll</c>（SHA256 <c>CC64CBF92F5BC361555FF1F37FAC251D95BAE7A1219AC1856519D3C789A48E67</c>，
/// 4.4.0 GateWay 目录原件）的 55 个导出每个都「组包 → 发服务 → 解包」，命令码以
/// <c>mov r9d, imm32</c>（<c>41 B9 …</c>）形式硬编码在各自的组包函数内，随后作为第 4 个参数
/// 传给统一发送函数 <c>FUN_180032b90</c>。逐函数反编译与常量立即数扫查结果：
/// <c>GW_PF_AddModule</c> 的组包函数 <c>FUN_180033710</c> 在 <c>0x180033912</c> 置 <c>0x3e9</c>=1001，
/// <c>GW_PF_WriteInt</c> 在 <c>0x18003871a</c> 置 <c>0x7d7</c>=2007，<c>GW_PF_WriteFloat</c> 在
/// <c>0x18003896a</c> 置 <c>0x7d8</c>=2008，<c>GW_PF_WriteBySendEvent</c> 在 <c>0x180038294</c> 置
/// <c>0x7d5</c>=2005。该口径与 <c>GW_PlatformSDK.log</c> 中实机报文
/// （1001 AddModule、1007 SetModuleParam、1008 GetModuleParam、1031 GetPubAddress、2011 GetAllModules、
/// 2018 GetEventId、4003 GetSerialList）逐条一致。
/// </para>
/// <para>
/// 两处命令码由多个 API 共享：<c>1034</c> 覆盖 5 个「事件规则写入」导出、<c>2017</c> 覆盖 5 个
/// 「事件规则读取」导出。原厂用 <c>head.description</c>（API 名）区分，服务端按名分派；
/// 因此本表按名建索引，码 → 命令组，<see cref="TryResolve"/> 只在「码属于该组」时放行，
/// 码名错配仍然拒绝。
/// </para>
/// <para>
/// 分派规则：命令码能查到就在表中；命令码为 0 时按 <c>head.description</c>（原厂同名 API 名，
/// 例如 <c>AddModule</c>）定位；两者都查不到即
/// <see cref="SevGatewayWire.ErrorUnknownCommand"/>，不做静默丢弃。
/// </para>
/// </summary>
internal static class SevGatewayCommandTable
{
	/// <summary>一条命令登记。</summary>
	internal sealed class Entry
	{
		internal Entry(int code, string name)
		{
			Code = code;
			Name = name;
		}

		/// <summary>命令码。</summary>
		internal int Code { get; }

		/// <summary>命令名（原厂导出名去掉 <c>GW_PF_</c> 前缀，如 <c>AddModule</c>）。</summary>
		internal string Name { get; }

		/// <summary>命令码是否有原厂证据；本表全部为 true，保留字段供后续新增命令自证。</summary>
		internal bool HasVendorEvidence => true;
	}

	// ---------- 命令名（与 NativeMethods.GW_PF_* 一一对应） ----------

	internal const string AddModule = "AddModule";
	internal const string SetModuleParam = "SetModuleParam";
	internal const string GetModuleParam = "GetModuleParam";
	internal const string GetPubAddress = "GetPubAddress";
	internal const string WriteBySendEvent = "WriteBySendEvent";
	internal const string WriteInt = "WriteInt";
	internal const string WriteFloat = "WriteFloat";
	internal const string GetAllModules = "GetAllModules";
	internal const string GetEventId = "GetEventId";
	internal const string GetSerialList = "GetSerialList";

	private static readonly Entry[] Entries =
	{
		// ---- 模块 / 地址（1001-1009） ----
		new Entry(1001, AddModule),              // GW_PF_AddModule                @0x180002da0 → 0x180033710, mov@0x180033912
		new Entry(1002, "UpdateModule"),         // GW_PF_UpdateModule             @0x180002e20 → 0x180033c40, mov@0x180033d90
		new Entry(1003, "DeleteModule"),         // GW_PF_DeleteModule             @0x180002e90 → 0x180033e60, mov@0x180033f53
		new Entry(1004, "GetModuleInfo"),        // GW_PF_GetModuleInfo            @0x180002ef0 → 0x180034020, mov@0x18003411d
		new Entry(1005, "AddModuleAddress"),     // GW_PF_AddModuleAddress         @0x180002f60 → 0x180034210, mov@0x180034312
		new Entry(1006, "DeleteModuleAddress"),  // GW_PF_DeleteModuleAddress      @0x180002fe0 → 0x180034610, mov@0x180034721
		new Entry(1007, SetModuleParam),         // GW_PF_SetModuleParam           @0x180003050 → 0x1800347f0, mov@0x1800348fe
		new Entry(1008, GetModuleParam),         // GW_PF_GetModuleParam           @0x1800030d0 → 0x1800349c0, mov@0x180034ac7
		new Entry(1009, "GetAllParam"),          // GW_PF_GetAllParam              @0x180003150 → 0x180034ba0, mov@0x180034ca2

		// ---- 接收 / 发送事件（1010-1036；1034、2017 为共享码） ----
		new Entry(1010, "AddRecvEvent"),             // GW_PF_AddRecvEvent                   @0x1800031d0 → 0x180034d70, mov@0x180034e71
		new Entry(1013, "DeleteRecvEvent"),          // GW_PF_DeleteRecvEvent                @0x1800032b0 → 0x180035360, mov@0x180035465
		new Entry(1021, "AddSendEvent"),             // GW_PF_AddSendEvent                   @0x180003690 → 0x1800365d0, mov@0x18003670e
		new Entry(1024, "DeleteSendEvent"),          // GW_PF_DeleteSendEvent                @0x180003700 → 0x180036a20, mov@0x180036b63
		new Entry(1026, "GetSendEventSrciptPath"),   // ?GW_PF_GetSendEventSrciptPath        @0x1800037d0 → 0x180036e60, mov@0x180036fb3
		new Entry(1031, GetPubAddress),              // 内部握手（Init 调用），无公开导出：FUN_180030e10 mov@0x180030f59
		new Entry(1033, "SetNormalParam"),           // GW_PF_SetNormalParam                 @0x180003240 → 0x180035180, mov@0x180035291
		new Entry(1034, "SetRecvEventInputRule"),    // GW_PF_SetRecvEventInputRule          @0x1800033f0 → 0x180035c50, mov@0x180035d63
		new Entry(1034, "SetRecvEventOutputRule"),   // GW_PF_SetRecvEventOutputRule         @0x180003500 → 0x180036020, mov@0x180036133
		new Entry(1034, "SetRecvEventInputBytesParam"), // GW_PF_SetRecvEventInputBytesParam @0x180003580 → 0x180036200, mov@0x180036313
		new Entry(1034, "SetSendEventInputRule"),    // GW_PF_SetSendEventInputRule          @0x180003840 → 0x180037390, mov@0x1800374a3
		new Entry(1034, "SetSendEventOutputRule"),   // GW_PF_SetSendEventOutputRule         @0x1800038c0 → 0x180037570, mov@0x180037683
		new Entry(1035, "AddHeart"),                 // GW_PF_AddHeart                       @0x180004110 → 0x180039900, mov@0x1800399f9
		new Entry(1036, "DeleteHeart"),              // GW_PF_DeleteHeart                   @0x180004170 → 0x180039d00, mov@0x180039df3

		// ---- 数据面（2001-2010） ----
		new Entry(2001, "GetRecvEventOutputExternalRule"), // GW_PF_GetRecvEventOutputExternalRule @0x180003ac0 → 0x180037d50, mov@0x180037e58
		new Entry(2005, WriteBySendEvent),           // GW_PF_WriteBySendEvent               @0x180003be0 → 0x180038130, mov@0x180038294
		new Entry(2006, "WriteString"),              // GW_PF_WriteString                    @0x180003c60 → 0x180038360, mov@0x1800384c5
		new Entry(2007, WriteInt),                   // GW_PF_WriteInt                       @0x180003ce0 → 0x1800385a0, mov@0x18003871a
		new Entry(2008, WriteFloat),                 // GW_PF_WriteFloat                     @0x180003d70 → 0x1800387f0, mov@0x18003896a
		new Entry(2009, "WriteBytes"),               // GW_PF_WriteBytes                     @0x180003e00 → 0x180038a40, mov@0x180038bb5
		new Entry(2010, "ReadData"),                 // GW_PF_ReadData                       @0x180003e90 → 0x180038c90, mov@0x180038de7
		new Entry(2011, GetAllModules),              // GW_PF_GetAllModules                  @0x180003f20 → 0x1800391a0, mov@0x18003929a

		// ---- 方案 / 环境 / 事件数量（2012-2018；2017 为共享码） ----
		new Entry(2012, "SaveSolution"),             // GW_PF_SaveSolution                   @0x1800041d0 → 0x180039ec0, mov@0x18003a05b
		new Entry(2013, "LoadSolution"),             // GW_PF_LoadSolution                   @0x180004230 → 0x18003a120, mov@0x18003a2bb
		new Entry(2014, "CloseSolution"),            // GW_PF_CloseSolution                  @0x180004290 → 0x18003a380, mov@0x18003a4c5
		new Entry(2015, "GetModuleAllAddressInfo"),   // GW_PF_GetModuleAllAddressInfo        @0x180003fa0 → 0x180039380, mov@0x180039487
		new Entry(2016, "GetNormalParam"),           // GW_PF_GetNormalParam                 @0x180004030 → 0x180039570, mov@0x18003966c
		new Entry(2017, "GetRecvEventInputRule"),    // GW_PF_GetRecvEventInputRule          @0x180003470 → 0x180035e30, mov@0x180035f38
		new Entry(2017, "GetRecvEventOutputRule"),   // GW_PF_GetRecvEventOutputRule         @0x180003a30 → 0x180037b60, mov@0x180037c68
		new Entry(2017, "GetRecvEventInputBytesParam"), // GW_PF_GetRecvEventInputBytesParam @0x180003600 → 0x1800363e0, mov@0x1800364e8
		new Entry(2017, "GetSendEventInputRule"),    // GW_PF_GetSendEventInputRule          @0x180003b50 → 0x180037f40, mov@0x180038048
		new Entry(2017, "GetSendEventOutputRule"),   // GW_PF_GetSendEventOutputRule         @0x180003940 → 0x180037750, mov@0x180037858
		new Entry(2018, GetEventId),                 // GW_PF_GetEventId                     @0x1800040a0 → 0x180039740, mov@0x180039834

		// ---- 串口 / 本机环境（4001-4003、5001-5002） ----
		new Entry(4001, "SetSvcSerialMode"),         // GW_PF_SetSvcSerialMode               @0x1800044a0 → 0x18003a540, mov@0x18003a6db
		new Entry(4002, "GetSvcSerialMode"),         // GW_PF_GetSvcSerialMode               @0x180004500 → 0x18003a7a0, mov@0x18003a895
		new Entry(4003, GetSerialList),              // GW_PF_GetSerialList                  @0x1800045e0 → 0x18003a980, mov@0x18003aa75
		new Entry(5002, "GetGeneralLightList")       // GW_PF_GetGeneralLightList            @0x1800047c0 → 0x18003ad40, mov@0x18003ae36
	};

	private static readonly Dictionary<string, Entry> ByName = BuildByName();

	/// <summary>命令码 → 命令组（共享码有多个名字，如 1034 / 2017）。</summary>
	private static readonly Dictionary<int, List<Entry>> ByCode = BuildByCode();

	private static Dictionary<string, Entry> BuildByName()
	{
		Dictionary<string, Entry> map = new Dictionary<string, Entry>(StringComparer.Ordinal);
		foreach (Entry entry in Entries)
		{
			map[entry.Name] = entry;
		}
		return map;
	}

	private static Dictionary<int, List<Entry>> BuildByCode()
	{
		Dictionary<int, List<Entry>> map = new Dictionary<int, List<Entry>>();
		foreach (Entry entry in Entries)
		{
			if (!map.TryGetValue(entry.Code, out List<Entry> group))
			{
				group = new List<Entry>(1);
				map.Add(entry.Code, group);
			}
			group.Add(entry);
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

	/// <summary>按命令码查登记（共享码返回该组第一条；按名定位请用 <see cref="TryResolve"/>）。</summary>
	internal static bool TryGetByCode(int code, out Entry entry)
	{
		entry = null;
		if (ByCode.TryGetValue(code, out List<Entry> group))
		{
			entry = group[0];
			return true;
		}
		return false;
	}

	/// <summary>取命令码。</summary>
	internal static int CodeOf(string name)
	{
		return TryGetByName(name, out Entry entry) ? entry.Code : 0;
	}

	/// <summary>
	/// 定位命令：先按命令码，再按命令名；两处都找不到返回 false（调用方报
	/// <see cref="SevGatewayWire.ErrorUnknownCommand"/>）。
	/// </summary>
	/// <remarks>
	/// 共享码（1034 / 2017）必须同时给出该组内的名字才能命中；给了码却给组外名字仍返回 false，
	/// 避免号/名错配静默执行错命令。只给码不给名时取该组第一条（规范名）。
	/// </remarks>
	internal static bool TryResolve(int command, string name, out Entry entry)
	{
		if (command != 0 && ByCode.TryGetValue(command, out List<Entry> group))
		{
			if (string.IsNullOrEmpty(name))
			{
				entry = group[0];
				return true;
			}
			foreach (Entry candidate in group)
			{
				if (string.Equals(name, candidate.Name, StringComparison.Ordinal))
				{
					entry = candidate;
					return true;
				}
			}
			// 码已确认但不属于该码的命令组：码名错配。
			entry = null;
			return false;
		}
		if (!string.IsNullOrEmpty(name) && ByName.TryGetValue(name, out entry))
		{
			return true;
		}
		entry = null;
		return false;
	}
}
