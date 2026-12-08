using System;
using System.Globalization;

namespace SunEyeVision.Tool.TriggerModule;

/// <summary>
/// 触发参数解析与校验。
/// 证据：TriggerModuleAlgorithm.xml 默认值 -1；TriggerModule.dll Process 0x18000a070 读模块成员
/// +0x80（TriggerProcedureID）直接调 VM_M_TryRunProcedureOnceById，失败置 ModuStatus=0。
/// </summary>
internal static class TriggerProcedure
{
	internal const string ParamKey = "TriggerProcedureID";

	internal static int ParseId(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return -1;
		}
		if (!int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
		{
			throw new InvalidOperationException($"触发模块的流程 ID \"{text}\" 不是整数");
		}
		return id;
	}

	internal static void EnsureSelected(int procedureId)
	{
		if (procedureId < 0)
		{
			throw new InvalidOperationException("触发模块未选择目标流程（TriggerProcedureID 为 -1）");
		}
	}
}
