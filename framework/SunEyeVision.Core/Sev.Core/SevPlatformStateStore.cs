using System.Collections.Generic;

namespace SunEyeVision.Core;

/// <summary>
/// 平台侧声明类状态的进程内存储（原厂存在服务端、本产品没有服务端的那一类）。
///
/// 目前承载：
/// <list type="bullet">
/// <item>组/流程的自定义 IO 声明（<c>IMVS_SetGroupIO</c> / <c>IMVS_SetProcedureIO</c>）；</item>
/// <item>组 IO 上报模式（<c>IMVS_SetGroupIOReportMode</c> / <c>GetGroupIOReportMode</c>）。</item>
/// </list>
/// 这些都是「可存可查」的声明数据，不参与执行调度；存下来是为了让调用方能读回自己写过的配置，
/// 而不是返回假数据。方案切换时整体清空，避免上一个方案的声明串到新方案。
/// </summary>
internal static class SevPlatformStateStore
{
	internal sealed class IoDeclaration
	{
		internal string[] Inputs = new string[0];
		internal string[] Outputs = new string[0];
	}

	private static readonly object SyncRoot = new object();

	private static readonly Dictionary<uint, IoDeclaration> GroupIos = new Dictionary<uint, IoDeclaration>();

	private static readonly Dictionary<uint, IoDeclaration> ProcedureIos = new Dictionary<uint, IoDeclaration>();

	private static readonly Dictionary<uint, uint> GroupIoReportModes = new Dictionary<uint, uint>();

	/// <summary>文件后缀校验开关（原厂 <c>IMVS_PF_SetFileSuffixVerify</c>）。</summary>
	private static bool FileSuffixVerify;

	/// <summary>自定义输出订阅项（原厂 IMVS_SetCustomOutputSubscribeInfo）。</summary>
	internal sealed class CustomOutputSubscription
	{
		internal uint ProcessId;
		internal int OutputType;
		internal string InputName;
		internal uint PublishModuleId;
		internal string OutputName;
	}

	private static readonly List<CustomOutputSubscription> CustomOutputs = new List<CustomOutputSubscription>();

	/// <summary>登记或撤销一条自定义输出订阅（<paramref name="ifDelete"/> 非 0 表示撤销）。</summary>
	internal static bool SetCustomOutputSubscription(uint processId, int outputType, string inputName,
		uint publishModuleId, string outputName, int ifDelete)
	{
		if (processId == 0u || string.IsNullOrEmpty(inputName))
		{
			return false;
		}
		lock (SyncRoot)
		{
			CustomOutputs.RemoveAll(x => x.ProcessId == processId
				&& x.InputName == inputName
				&& x.PublishModuleId == publishModuleId
				&& x.OutputName == outputName);
			if (ifDelete != 0)
			{
				return true;
			}
			CustomOutputs.Add(new CustomOutputSubscription
			{
				ProcessId = processId,
				OutputType = outputType,
				InputName = inputName,
				PublishModuleId = publishModuleId,
				OutputName = outputName ?? string.Empty
			});
		}
		return true;
	}

	/// <summary>清空某流程的自定义输出订阅（原厂 IMVS_ClearCustomOutputInfo）。</summary>
	internal static void ClearCustomOutputs(uint processId)
	{
		lock (SyncRoot)
		{
			CustomOutputs.RemoveAll(x => x.ProcessId == processId);
		}
	}

	/// <summary>取某流程的自定义输出订阅快照（原厂 <c>IMVS_GetCustomOutputSubscribeInfo</c>）。</summary>
	internal static List<CustomOutputSubscription> GetCustomOutputs(uint processId)
	{
		lock (SyncRoot)
		{
			List<CustomOutputSubscription> snapshot = new List<CustomOutputSubscription>();
			foreach (CustomOutputSubscription item in CustomOutputs)
			{
				if (item.ProcessId == processId)
				{
					snapshot.Add(item);
				}
			}
			return snapshot;
		}
	}

	internal static void SetGroupIo(uint groupId, string[] inputs, string[] outputs)
	{
		lock (SyncRoot)
		{
			GroupIos[groupId] = new IoDeclaration
			{
				Inputs = inputs ?? new string[0],
				Outputs = outputs ?? new string[0]
			};
		}
	}

	internal static bool TryGetGroupIo(uint groupId, out IoDeclaration declaration)
	{
		lock (SyncRoot)
		{
			return GroupIos.TryGetValue(groupId, out declaration);
		}
	}

	internal static void SetProcedureIo(uint procedureId, string[] inputs, string[] outputs)
	{
		lock (SyncRoot)
		{
			ProcedureIos[procedureId] = new IoDeclaration
			{
				Inputs = inputs ?? new string[0],
				Outputs = outputs ?? new string[0]
			};
		}
	}

	internal static bool TryGetProcedureIo(uint procedureId, out IoDeclaration declaration)
	{
		lock (SyncRoot)
		{
			return ProcedureIos.TryGetValue(procedureId, out declaration);
		}
	}

	internal static void SetGroupIoReportMode(uint groupId, uint mode)
	{
		lock (SyncRoot)
		{
			GroupIoReportModes[groupId] = mode;
		}
	}

	internal static bool TryGetGroupIoReportMode(uint groupId, out uint mode)
	{
		lock (SyncRoot)
		{
			return GroupIoReportModes.TryGetValue(groupId, out mode);
		}
	}

	/// <summary>
	/// 文件后缀校验开关（原厂 <c>IMVS_PF_SetFileSuffixVerify</c>）。
	/// 原厂该开关由服务端持有、用于校验导入/加载文件的后缀；本产品保留同一份开关状态，
	/// 供调用方读回自己设置的值（不改变方案容器的后缀规则）。
	/// </summary>
	internal static void SetFileSuffixVerify(bool enable)
	{
		lock (SyncRoot)
		{
			FileSuffixVerify = enable;
		}
	}

	internal static bool GetFileSuffixVerify()
	{
		lock (SyncRoot)
		{
			return FileSuffixVerify;
		}
	}

	internal static void Clear()
	{
		lock (SyncRoot)
		{
			GroupIos.Clear();
			ProcedureIos.Clear();
			GroupIoReportModes.Clear();
			FileSuffixVerify = false;
		}
	}
}
