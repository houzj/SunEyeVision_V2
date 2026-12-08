using System;

namespace SunEyeVision.Tool.TimeStatisticModule;

/// <summary>
/// 计时计算（原厂 Logic/TimeStatisticModule）。
///
/// 语义取证（TimeStatisticModule.dll，SHA-256 1c8408ef8dbb656e8e1af2cfc4ef140e87d3c1da8eaa069c354b9e3613cc4a44）：
/// Process（0x180012bc0）→ 逐行 GetInputInforN（0x180011a90）取起始模块与结束模块的
/// VM_M_GetModuleRuntimeInfo；取「起始模块开始时间」与「结束模块结束时间」，
/// 结束时间 &lt;= 起始时间时置 ModuStatus=0 并返回 0xe000031c；否则 elapsed = 结束 − 起始（ms）。
///
/// 本平台结果记录（IMVS_MODULE_RESULT_INFO_LIST_EX_Data）提供模块结束时间 dtEndTime 与
/// 模块耗时 fModuleTime，故起始模块开始时间 = dtEndTime − fModuleTime，与原厂取开始时间等价。
/// </summary>
internal static class TimeStatisticAlgorithm
{
	/// <summary>按结束时间与起始模块耗时重建耗时；结束时间不大于起始时间返回 false（原厂判 NG）。</summary>
	internal static bool TryCompute(long startModuleEndTicks, float startModuleDurationMs,
		long endModuleEndTicks, out float elapsedMs)
	{
		elapsedMs = 0f;
		DateTime startBegin = new DateTime(startModuleEndTicks).AddMilliseconds(-startModuleDurationMs);
		DateTime endEnd = new DateTime(endModuleEndTicks);
		double elapsed = (endEnd - startBegin).TotalMilliseconds;
		if (elapsed <= 0)
		{
			return false;
		}
		elapsedMs = (float)elapsed;
		return true;
	}
}
