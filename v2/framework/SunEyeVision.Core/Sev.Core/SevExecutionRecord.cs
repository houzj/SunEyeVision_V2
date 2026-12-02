using System;

namespace SunEyeVision.Core;

/// <summary>
/// 一条模块执行历史。
///
/// 原厂由服务端保存执行历史，界面通过查询接口取回后在「历史结果」表里显示
/// （执行序号 / 时间 / 模块数据）；本产品没有服务端，改由模块自身记录同样的三元组。
/// </summary>
public sealed class SevExecutionRecord
{
	public SevExecutionRecord(uint executeCount, DateTime endTime, string content)
	{
		ExecuteCount = executeCount;
		EndTime = endTime;
		Content = content ?? string.Empty;
	}

	/// <summary>执行序号（与本次执行的 ExecuteCount 一致）。</summary>
	public uint ExecuteCount { get; }

	/// <summary>执行结束时间。</summary>
	public DateTime EndTime { get; }

	/// <summary>模块数据摘要（历史结果表「模块数据」列）。</summary>
	public string Content { get; }
}
