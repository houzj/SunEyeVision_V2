using System.Collections.Generic;

namespace SunEyeVision.Core;

/// <summary>
/// 模块运行失败记录（原厂 <c>IMVS_GetModuErrorInfoList</c> 的数据来源）。
///
/// 原厂由服务端保存「最近一次执行里哪些模块失败、错误码是多少」，供界面在结果表/节点提示里回看。
/// 本产品在执行结束时按流程记录一批失败项，成功执行会清掉该流程的旧记录（只保留最近一次）。
///
/// 错误码说明：执行引擎的失败回调当前只带「成功/失败」布尔，没有逐模块错误码来源，
/// 因此这里记录统一的失败码（<see cref="GenericFailureCode"/>），不伪造具体错误原因。
/// </summary>
internal static class SevModuleErrorLog
{
	/// <summary>执行失败但没有具体错误码时的通用失败码（原厂「可重试」错误码，与 seam 一致）。</summary>
	internal const int GenericFailureCode = -536870899;

	internal sealed class Entry
	{
		internal uint ModuleId;
		internal string ModuleName;
		internal string DisplayName;
		internal int ErrorCode;
	}

	private static readonly object SyncRoot = new object();

	private static readonly Dictionary<uint, List<Entry>> ByProcess = new Dictionary<uint, List<Entry>>();

	/// <summary>记录一个失败模块；同一流程同一模块只保留一条。</summary>
	internal static void Record(uint processId, uint moduleId, string moduleName, string displayName, int errorCode)
	{
		if (processId == 0u || moduleId == 0u)
		{
			return;
		}
		lock (SyncRoot)
		{
			if (!ByProcess.TryGetValue(processId, out List<Entry> list))
			{
				list = new List<Entry>();
				ByProcess[processId] = list;
			}
			list.RemoveAll(x => x.ModuleId == moduleId);
			list.Add(new Entry
			{
				ModuleId = moduleId,
				ModuleName = moduleName ?? string.Empty,
				DisplayName = displayName ?? string.Empty,
				ErrorCode = errorCode
			});
		}
	}

	/// <summary>清空某流程的失败记录（该流程一轮执行没有失败时调用）。</summary>
	internal static void ClearProcess(uint processId)
	{
		lock (SyncRoot)
		{
			ByProcess.Remove(processId);
		}
	}

	/// <summary>取某流程最近一次的失败模块列表；没有返回空列表。</summary>
	internal static IList<Entry> Get(uint processId)
	{
		lock (SyncRoot)
		{
			if (!ByProcess.TryGetValue(processId, out List<Entry> list))
			{
				return new List<Entry>();
			}
			return new List<Entry>(list);
		}
	}

	internal static void Clear()
	{
		lock (SyncRoot)
		{
			ByProcess.Clear();
		}
	}
}
