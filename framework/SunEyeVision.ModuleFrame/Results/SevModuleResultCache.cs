using System;
using System.Collections.Generic;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.ModuleFrame;

/// <summary>
/// 模块结果缓存（服务端等价物）。
///
/// 原厂位置：<c>ModuleProxy\x64\ModuleFrame.dll</c> 的 <c>CModuleRstCache</c>。
/// 每个模块一份历史结果表，表结构 = 头指针 + 条数 + 保留条数上限
/// （原厂 ModuleFrame/02254_1800cb5b0:98-114 创建时写入 head/count/limit，
/// ModuleFrame/02270_1800ce7c0:44-49 设上限，ModuleFrame/02269_1800ce670:51-53 清空）。
///
/// 原厂口径（全部取自 ModuleFrame 伪代码，不是本方推测）：
/// <list type="bullet">
/// <item>新记录压到表头，最旧的在表尾；淘汰也从表尾开始
/// （ModuleFrame/02264_1800cd350:316-327 插入头部、197-229 从尾部淘汰）。</item>
/// <item>保留条数上限默认 <b>40</b>（ModuleFrame/03352_1801370c0:73-75 读取配置字节 0x411，
/// 写入 DAT_1802a6680，ModuleFrame/02254_1800cb5b0:103 用它初始化每个模块的上限）；
/// 循环执行时的上限 <b>10000</b> 由上层配置下发（ModuleFrame/03352_1801370c0:76-78，配置 0x414）。</item>
/// <item>查询按「条数偏移 + 请求条数」分页，偏移是对<b>过滤后</b>的表，不是执行号
/// （ModuleFrame/02267_1800cdd80:120-153）。</item>
/// <item>totalNum 恒为过滤后的总条数，与本页取到几条无关（ModuleFrame/02267_1800cdd80:220）。</item>
/// <item>模块不在缓存里：非 Ex 查询返回 <c>0xE0000007</c>
/// （ModuleFrame/02267_1800cdd80:88-97）；Ex 查询偏移越界返回成功 + 空页 + totalNum
/// （ModuleFrame/02268_1800ce290:189-197），非 Ex 偏移越界返回 <c>0xE0000315</c>
/// （ModuleFrame/02267_1800cdd80:254）。</item>
/// </list>
/// </summary>
internal static class SevModuleResultCache
{
	/// <summary>
	/// 默认保留条数（原厂配置字节 0x411 → DAT_1802a6680，ModuleFrame/03352_1801370c0:73-75）。
	/// 循环执行时的 10000 条是同文件:76-78 的另一个配置项，由上层按 SetLimit 下发，不在此处写死。
	/// </summary>
	internal const int DefaultLimit = 40;

	private static readonly object SyncRoot = new object();

	/// <summary>模块 ID → 历史结果表。表头是最新一条，表尾是最旧一条（ModuleFrame/02264_1800cd350:316-327）。</summary>
	private static readonly Dictionary<uint, ModuleBucket> Buckets = new Dictionary<uint, ModuleBucket>();

	private sealed class ModuleBucket
	{
		/// <summary>历史结果，索引 0 = 最新。</summary>
		internal readonly List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> Records =
			new List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data>();

		/// <summary>保留条数上限（原厂表结构 +0x38；创建时 = 默认配置，可由 SetLimit 改写）。</summary>
		internal int Limit = DefaultLimit;
	}

	/// <summary>
	/// 写入一条模块结果（原厂 CModuleRstCache::AddModuleRstCache 的落表部分）。
	/// </summary>
	/// <remarks>
	/// 淘汰顺序照原厂：<b>先</b>按默认上限压到 40 条以内（表尾最旧先删，
	/// ModuleFrame/02264_1800cd350:197-214），<b>再</b>按模块自己的上限判断是否多删一条
	/// （ModuleFrame/02264_1800cd350:215-229），最后把新记录压到表头（316-327）。
	/// 表尾那条若与本轮执行号相同则跳过第一段批量淘汰，只删一条为新记录腾位
	/// （原厂 bVar20 判据，ModuleFrame/02264_1800cd350:156-197）——避免同轮结果被自身清空。
	/// </remarks>
	/// <summary>
	/// 取某个执行号的所有模块结果（两进程下发往客户端的结果列表来源）。
	/// 同一执行号下每个模块至多一条：<see cref="Add"/> 压表头，表头即最新一轮。
	/// </summary>
	internal static List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> QueryByExecuteCount(uint executeCount)
	{
		List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> result =
			new List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data>();
		lock (SyncRoot)
		{
			foreach (ModuleBucket bucket in Buckets.Values)
			{
				foreach (ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data record in bucket.Records)
				{
					if (record.nExecuteCount == executeCount)
					{
						result.Add(record);
						break;
					}
				}
			}
		}
		return result;
	}

	internal static void Add(uint moduleId, ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data record)
	{
		lock (SyncRoot)
		{
			if (!Buckets.TryGetValue(moduleId, out ModuleBucket bucket))
			{
				bucket = new ModuleBucket();
				Buckets[moduleId] = bucket;
			}

			bool oldestSameRun = bucket.Records.Count > 0
				&& bucket.Records[bucket.Records.Count - 1].nExecuteCount == record.nExecuteCount;

			if (!oldestSameRun)
			{
				while (bucket.Records.Count >= DefaultLimit)
				{
					bucket.Records.RemoveAt(bucket.Records.Count - 1);
				}
			}

			if (bucket.Records.Count >= bucket.Limit)
			{
				bucket.Records.RemoveAt(bucket.Records.Count - 1);
			}

			bucket.Records.Insert(0, record);
		}
	}

	/// <summary>设置模块结果保留条数（原厂 CModuleRstCache::SetModuleHistroyRstLimt）。</summary>
	/// <remarks>
	/// 原厂只写上限字段，<b>不裁剪</b>已有记录（ModuleFrame/02270_1800ce7c0:44-49），
	/// 之后的写入才按新上限淘汰。模块不在缓存里返回 <c>0xE0000007</c>（同文件:37-45）。
	/// </remarks>
	/// <returns>0 成功；<c>0xE0000007</c> 表示缓存里没有该模块。</returns>
	internal static int SetLimit(uint moduleId, int limit)
	{
		lock (SyncRoot)
		{
			if (!Buckets.TryGetValue(moduleId, out ModuleBucket bucket))
			{
				return unchecked((int)0xE0000007);
			}
			bucket.Limit = limit;
			return 0;
		}
	}

	/// <summary>清空模块历史结果（原厂 CModuleRstCache::ClearModuleHistoryResult）。</summary>
	/// <remarks>
	/// 原厂只清空记录、保留上限（ModuleFrame/02269_1800ce670:51-53 清表，未改 limit）。
	/// 本产品另需释放该模块的图像共享内存槽，属进程内资源所有权收回，不改变原厂查询语义。
	/// </remarks>
	internal static void Clear(uint moduleId)
	{
		lock (SyncRoot)
		{
			if (Buckets.TryGetValue(moduleId, out ModuleBucket bucket))
			{
				bucket.Records.Clear();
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
			SevResultSharedMemory.Clear();
			// 方案切换后恢复默认上报（全开），避免上一个方案的白名单影响新方案。
			SevResultReportSwitch.Reset();
		}
	}

	/// <summary>
	/// 查询模块结果（原厂 QueryModuleHistoryResult / QueryModuleHistoryResultEx 的公共语义）。
	/// </summary>
	/// <param name="moduleId">模块 ID</param>
	/// <param name="executeCount">按执行号过滤；0 表示不过滤（原厂 bQueryByRunCount 为假时 nRunCount 不参与，ModuleFrame/02267_1800cdd80:112-118）</param>
	/// <param name="index">条数偏移，对过滤后的表从最新一条开始数（ModuleFrame/02267_1800cdd80:137-139）</param>
	/// <param name="requestNum">本页请求条数（ModuleFrame/02267_1800cdd80:141）</param>
	/// <param name="total">过滤后的总条数（原厂 nTotalNum，ModuleFrame/02267_1800cdd80:220）</param>
	/// <returns>本页结果，顺序与表一致：最新在前。偏移越界返回空页，total 仍写回。</returns>
	internal static List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> Query(
		uint moduleId, uint executeCount, int index, int requestNum, out int total)
	{
		List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> page =
			new List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data>();
		total = 0;
		if (requestNum <= 0)
		{
			return page;
		}
		lock (SyncRoot)
		{
			// 原厂：模块 ID 不在缓存树里 → 0xE0000007；这里返回空页，由协议层按「模块不存在」转码
			// （NativeMethods.IMVS_QueryModuleHistoryResult:1080-1082）。
			if (!Buckets.TryGetValue(moduleId, out ModuleBucket bucket))
			{
				return page;
			}

			// 原厂先按执行号过滤出一份临时表（ModuleFrame/02266_1800cdc30:14-60），
			// 过滤保持表序（最新在前），之后 index/requestNum 都作用在这份表上。
			List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> matched =
				new List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data>();
			foreach (ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data record in bucket.Records)
			{
				if (executeCount == 0u || record.nExecuteCount == executeCount)
				{
					matched.Add(record);
				}
			}
			total = matched.Count;

			int start = index < 0 ? 0 : index;
			if (start >= matched.Count)
			{
				// 原厂偏移越界：非 Ex 返回 0xE0000315（ModuleFrame/02267_1800cdd80:238-254），
				// Ex 返回成功 + 空页 + totalNum（ModuleFrame/02268_1800ce290:178-197）。
				return page;
			}
			int end = start + requestNum;
			if (end > matched.Count)
			{
				end = matched.Count;
			}
			for (int i = start; i < end; i++)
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
			foreach (KeyValuePair<uint, ModuleBucket> pair in Buckets)
			{
				total += pair.Value.Records.Count;
			}
			return $"结果缓存:模块={modules} 条数={total}";
		}
	}
}
