using System;
using System.Collections.Generic;
using System.Diagnostics;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.TimeStatisticModule;

/// <summary>
/// 计时统计模块（原厂 Logic/TimeStatisticModule）。
///
/// 执行取证（TimeStatisticModule.dll，SHA-256 1c8408ef8dbb656e8e1af2cfc4ef140e87d3c1da8eaa069c354b9e3613cc4a44）：
/// Process（0x180012bc0）逐行取起始/结束模块运行信息；有效行耗时 = 结束时间 − 起始时间，
/// 有效行存在时 ModuStatus=1；结束时间 &lt;= 起始时间时 ModuStatus=0 且整模块返回 0xe000031c；
/// 取不到模块运行信息（模块本轮未运行）的行按 0 输出且不计入状态。
/// ProcessOutput（0x1800135c0）在 ModuStatus==1 时按行名逐个 SetFloat 发布耗时。
/// </summary>
public class TimeStatisticModuleModule : SevModule
{
	private readonly Dictionary<uint, (DateTime EndTime, float DurationMs)> _recordCache =
		new Dictionary<uint, (DateTime EndTime, float DurationMs)>();

	public TimeStatisticModuleModule(object param)
		: base(param, "TimeStatisticModule")
	{
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();
		_recordCache.Clear();

		if (!TryGetBinaryParam(TimeStatisticRows.ParamKey, out byte[] raw))
		{
			throw new InvalidOperationException("计时统计缺少参数 TimeStatisticText（请在参数页添加计时项）");
		}
		List<TimeStatisticRow> rows = TimeStatisticRows.Parse(raw);
		if (rows.Count == 0)
		{
			throw new InvalidOperationException("计时统计未配置任何计时项");
		}

		int status = 0;
		List<float> elapsedList = new List<float>(rows.Count);
		foreach (TimeStatisticRow row in rows)
		{
			if (row.StartModuleId < 0 || row.EndModuleId < 0
				|| !TryGetRoundRecord((uint)row.StartModuleId, out DateTime startEnd, out float startDuration)
				|| !TryGetRoundRecord((uint)row.EndModuleId, out DateTime endEnd, out _))
			{
				// 原厂：模块不存在或本轮未运行时该行按 0 输出，不改状态。
				elapsedList.Add(0f);
				continue;
			}
			if (!TimeStatisticAlgorithm.TryCompute(startEnd.Ticks, startDuration, endEnd.Ticks, out float elapsed))
			{
				// 原厂：结束时间不大于起始时间 → ModuStatus=0 并整模块报错（0xe000031c）。
				throw new InvalidOperationException(
					$"计时项 {row.Name} 的结束时间不大于起始时间（起始模块 {row.StartModuleId}，结束模块 {row.EndModuleId}）");
			}
			status = 1;
			elapsedList.Add(elapsed);
		}

		// 原厂「有效行存在时 ModuStatus=1」（TimeStatisticModule.dll 0x180012bc0）；引擎统一发布该端口，这里只自报状态。
		ReportedResultOk = status == 1;
		if (status == 1)
		{
			for (int i = 0; i < rows.Count; i++)
			{
				SevIO target = Outputs[rows[i].Name];
				if (target != null)
				{
					PublishOutputValue(target, new object[] { elapsedList[i] });
				}
			}
		}
		watch.Stop();
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { (float)watch.Elapsed.TotalMilliseconds });
	}

	/// <summary>
	/// 取模块最近一次结果记录，且要求是本流程本轮执行（nExecuteCount 与自身一致）。
	/// 无结果时平台抛 SevCoreException（原厂返回 0xE0000007/0xE0000315），按「本轮未运行」处理。
	/// </summary>
	private bool TryGetRoundRecord(uint moduleId, out DateTime endTime, out float durationMs)
	{
		if (_recordCache.TryGetValue(moduleId, out (DateTime EndTime, float DurationMs) cached))
		{
			endTime = cached.EndTime;
			durationMs = cached.DurationMs;
			return true;
		}
		endTime = default;
		durationMs = 0f;
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data[] records;
		try
		{
			records = ServerSDKManager.serverSDKManager.mModuleManager
				.QueryModuleHistoryResultData(moduleId, 0, 1);
		}
		catch (SevCoreException)
		{
			return false;
		}
		if (records == null || records.Length == 0)
		{
			return false;
		}
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data record = records[0];
		if (record.nExecuteCount != ExecuteCount)
		{
			return false;
		}
		endTime = record.dtEndTime;
		durationMs = record.fModuleTime;
		_recordCache[moduleId] = (endTime, durationMs);
		return true;
	}
}
