using System;
using System.Collections.Generic;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.ModuleFrame;

/// <summary>
/// 模块结果缓存（服务端等价物）。
///
/// 原厂位置：<c>ModuleProxy\x64\ModuleFrame.dll</c> 的 <c>CModuleRstCache</c>（11 个方法）。
/// 对应关系（见 docs/collaboration/acceptance/结果缓存子系统原厂取证-20261203.html §10.1）：
/// <list type="bullet">
/// <item><c>AddModuleRstCache</c> → <see cref="Add"/></item>
/// <item><c>QueryModuleHistoryResult</c> / <c>QueryModuleHistoryResultEx</c> → <see cref="Query"/></item>
/// <item><c>ClearModuleHistoryResult</c> → <see cref="Clear"/></item>
/// <item><c>SetModuleHistroyRstLimt</c> → <see cref="SetLimit"/></item>
/// <item><c>DumpMemoryInfo</c> → <see cref="GetStats"/></item>
/// <item>PB / 共享内存四项 → 进程内不适用，等价物是本类自身的执行号与结果表</item>
/// </list>
///
/// 容量语义（原厂配置原文）：默认保留 <b>40</b> 条，进入循环时 <b>10000</b> 条。
/// 查询语义：按执行号过滤 + 按条数偏移分页；无数据由调用方转成 <c>0xE0000315</c>。
/// </summary>
internal static class SevModuleResultCache
{
	/// <summary>默认保留条数（原厂 ModuleProxyConfiguration.ini: HistoryResultCountDefault = 40）。</summary>
	internal const int DefaultLimit = 40;

	/// <summary>循环期保留条数（原厂 HistoryResultCountWhenLoop = 10000）。</summary>
	internal const int LoopLimit = 10000;

	private static readonly object SyncRoot = new object();

	/// <summary>模块 ID → 结果序列（按写入顺序，最新在末尾）。</summary>
	private static readonly Dictionary<uint, List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data>> Buckets =
		new Dictionary<uint, List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data>>();

	/// <summary>模块 ID → 保留条数上限（未设置时用默认值）。</summary>
	private static readonly Dictionary<uint, int> Limits = new Dictionary<uint, int>();

	/// <summary>写入一条模块结果（原厂 AddModuleRstCache）。超过上限时丢弃最旧的一条。</summary>
	internal static void Add(uint moduleId, ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data record)
	{
		lock (SyncRoot)
		{
			if (!Buckets.TryGetValue(moduleId, out List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> list))
			{
				list = new List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data>();
				Buckets[moduleId] = list;
			}
			list.Add(record);
			int limit = GetLimitLocked(moduleId);
			while (list.Count > limit)
			{
				list.RemoveAt(0);
			}
		}
	}

	/// <summary>设置模块结果保留条数（原厂 SetModuleHistroyRstLimt）。</summary>
	/// <remarks>
	/// 对齐原厂 <c>02270_1800ce7c0</c>：只写上限字段，<b>不裁剪</b>已有结果——
	/// 已有条目要等后续写入时按新上限淘汰。原厂对不存在的模块 ID 返回 <c>0xE0000007</c>。
	/// </remarks>
	/// <returns>0 成功；<c>0xE0000007</c> 表示对象图里没有该模块。</returns>
	/// <remarks>
	/// <b>当前未接入协议命令</b>：原厂该方法由服务端内部按上报配置调用，本方命令表暂无对应项。
	/// 保留实现是为后续接入，不注册命令也不会被误调用。
	/// </remarks>
	internal static int SetLimit(uint moduleId, int limit)
	{
		lock (SyncRoot)
		{
			if (!Buckets.ContainsKey(moduleId) && !Limits.ContainsKey(moduleId))
			{
				return unchecked((int)0xE0000007);
			}
			Limits[moduleId] = limit <= 0 ? DefaultLimit : limit;
			return 0;
		}
	}

	/// <summary>清空模块历史结果（原厂 ClearModuleHistoryResult）。</summary>
	internal static void Clear(uint moduleId)
	{
		lock (SyncRoot)
		{
			if (Buckets.TryGetValue(moduleId, out List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> list))
			{
				list.Clear();
			}
			SevResultSharedMemory.ReleaseModule(moduleId);
		}
	}

	/// <summary>清空全部模块结果（方案关闭/重建时调用）。</summary>
	internal static void ClearAll()
	{
		lock (SyncRoot)
		{
			Buckets.Clear();
			Limits.Clear();
			SevResultSharedMemory.Clear();
			// 方案切换后恢复默认上报（全开），避免上一个方案的白名单影响新方案。
			SevResultReportSwitch.Reset();
		}
	}

	/// <summary>
	/// 查询模块结果（原厂 QueryModuleHistoryResult / Ex）。
	/// </summary>
	/// <param name="moduleId">模块 ID</param>
	/// <param name="executeCount">按执行号过滤；0 表示不过滤</param>
	/// <param name="index">条数偏移（分页游标，原厂按条数而不是执行号）</param>
	/// <param name="requestNum">本页请求条数</param>
	/// <param name="total">满足条件的总条数（写回 nTotalNum）</param>
	/// <returns>本页结果（顺序与原厂一致：最新在前）</returns>
	internal static List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> Query(
		uint moduleId, uint executeCount, int index, int requestNum, out int total)
	{
		List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> page =
			new List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data>();
		total = 0;
		// 不再用 moduleId == 0 判空：原厂模块 ID 从 0 起（实测首个模块 id=0），
		// 0 是合法 ID；查不到桶自然返回空页。
		if (requestNum <= 0)
		{
			return page;
		}
		lock (SyncRoot)
		{
			if (!Buckets.TryGetValue(moduleId, out List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> list)
				|| list.Count == 0)
			{
				return page;
			}

			// 原厂按执行号过滤；调用方（SevModule.RefreshResult）传当前执行号取这一轮的结果。
			List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> matched =
				new List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data>();
			for (int i = list.Count - 1; i >= 0; i--)
			{
				if (executeCount == 0u || list[i].nExecuteCount == executeCount)
				{
					matched.Add(list[i]);
				}
			}
			total = matched.Count;
			int start = index < 0 ? 0 : index;
			for (int i = start; i < matched.Count && page.Count < requestNum; i++)
			{
				page.Add(matched[i]);
			}
		}
		return page;
	}

	/// <summary>缓存统计（原厂 DumpMemoryInfo 的等价物）。</summary>
	internal static string GetStats()
	{
		lock (SyncRoot)
		{
			int modules = Buckets.Count;
			int total = 0;
			foreach (KeyValuePair<uint, List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data>> pair in Buckets)
			{
				total += pair.Value.Count;
			}
			return $"结果缓存:模块={modules} 条数={total}";
		}
	}

	private static int GetLimitLocked(uint moduleId)
	{
		return Limits.TryGetValue(moduleId, out int limit) && limit > 0 ? limit : DefaultLimit;
	}
}
