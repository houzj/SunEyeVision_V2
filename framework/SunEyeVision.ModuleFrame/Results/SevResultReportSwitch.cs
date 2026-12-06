using System.Collections.Generic;

namespace SunEyeVision.ModuleFrame;

/// <summary>
/// 模块结果上报开关（原厂 <c>CModuleRstDispatcher</c> 侧的推送闸门）。
///
/// 原厂入口：<c>IMVS_SetReportModuleResult</c>（白名单）、<c>IMVS_SetAllReportModuleResult</c>（全开）、
/// <c>IMVS_SetNoneReportModuleResult</c>（全关）、<c>IMVS_SetReportModuleResult_V2</c>
/// （<c>IMVS_REPORT_RESULT_TYPE</c>：NONE/ALL/PART + 模块 ID）。
///
/// 语义边界：本开关只控制「结果是否推送给客户端回调」，<b>不影响结果缓存写入</b>——
/// 关掉上报后历史查询仍能取到已记录的结果，这与原厂「上报开关 ≠ 结果缓存」一致。
/// 默认全开，与原厂默认一致（外部没有先调用任何一个 Set 时结果照常回调）。
/// </summary>
internal static class SevResultReportSwitch
{
	private static readonly object SyncRoot = new object();

	/// <summary>未单独指定的模块是否上报。</summary>
	private static bool _all = true;

	/// <summary>模块级覆盖（白名单/单模块开关）。</summary>
	private static readonly Dictionary<uint, bool> Overrides = new Dictionary<uint, bool>();

	/// <summary>全部开启或全部关闭，并清空模块级覆盖。</summary>
	internal static void SetAll(bool enable)
	{
		lock (SyncRoot)
		{
			_all = enable;
			Overrides.Clear();
		}
	}

	/// <summary>单模块开关（原厂 REPORT_RESULT_TYPE_PART）。</summary>
	internal static void SetOne(uint moduleId, bool enable)
	{
		lock (SyncRoot)
		{
			Overrides[moduleId] = enable;
		}
	}

	/// <summary>白名单：只有列表内的模块上报（原厂 IMVS_SetReportModuleResult）。</summary>
	internal static void SetWhitelist(IEnumerable<uint> moduleIds)
	{
		lock (SyncRoot)
		{
			_all = false;
			Overrides.Clear();
			if (moduleIds == null)
			{
				return;
			}
			foreach (uint moduleId in moduleIds)
			{
				Overrides[moduleId] = true;
			}
		}
	}

	/// <summary>该模块本轮结果是否上报给客户端。</summary>
	internal static bool ShouldReport(uint moduleId)
	{
		lock (SyncRoot)
		{
			return Overrides.TryGetValue(moduleId, out bool enable) ? enable : _all;
		}
	}

	/// <summary>方案切换时恢复默认（全开），避免上一个方案的白名单影响新方案。</summary>
	internal static void Reset()
	{
		lock (SyncRoot)
		{
			_all = true;
			Overrides.Clear();
		}
	}
}
