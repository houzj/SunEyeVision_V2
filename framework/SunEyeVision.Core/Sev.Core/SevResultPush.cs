using System;

namespace SunEyeVision.Core;

/// <summary>
/// 结果推送桥。进程内客户端不需要它（结果由既有回调直接到达）；
/// 进程外服务宿主通过它订阅“模块结果已产生”，把结果编码后推给客户端。
/// 对应原厂服务端把结果上报给客户端的那一跳。
/// </summary>
public static class SevResultPush
{
	/// <summary>
	/// 订阅项：模块 ID、执行号、结果记录（<c>IMVS_MODULE_RESULT_INFO_LIST_EX_Data</c>）。
	/// 只允许一个订阅者（服务宿主），重复设置按覆盖处理并返回原值，避免多处推送重复结果。
	/// </summary>
	public static Action<uint, uint, object> Handler { get; set; }

	internal static void Raise(uint moduleId, uint executeCount, object record)
	{
		Handler?.Invoke(moduleId, executeCount, record);
	}
}
