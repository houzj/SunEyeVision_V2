using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceCommon.PlatformSDKCS.Kernel;

/// <summary>
/// 流程（procedure）与模块连接图。原厂由服务端持有流程模型与连线拓扑，
/// 客户端在流程创建、模块创建、后继模块变化时分别经 <c>IMVS_AddOneProcess</c>、
/// <c>IMVS_AddOneModule</c>、<c>IMVS_ConnectOneModule</c> 上报（证据：
/// <c>VmModule.CreateToModuleSet</c> 传 <c>nParentNodeType=1</c> + 流程 ID、
/// <c>VmModule.NextModules_CollectionChanged</c> 上下发连接变更）。
/// 进程内内核按同样的入口保存流程表与有向边，供流程执行按拓扑顺序调度。
/// </summary>
public static partial class PlatformKernel
{
	/// <summary>流程节点（原厂服务端模型）。</summary>
	private sealed class KernelProcess
	{
		public uint ProcessId;

		public string Name = string.Empty;

		public string Guid = string.Empty;

		public uint ModuleType;

		/// <summary>流程执行计数（原厂 <c>IMVS_MODULE_WORK_STAUS.nExecuteCount</c>）。</summary>
		public uint ExecuteCount;

		/// <summary>是否正在运行（连续运行期间为 true，供 <c>IMVS_QueryModuleRunningState</c> 读取）。</summary>
		public bool IsRunning;

		/// <summary>
		/// 连续运行间隔（毫秒）。客户端经 <c>IMVS_SetContinousRunInterval_V30</c> 设置；
		/// 未设置时用参数页表单初值 100ms（<c>SysParamSet.xaml.cs:52</c>）。
		/// </summary>
		public uint IntervalMs = 100u;

		/// <summary>流程屏蔽标志（<c>VmProcedure.IsForbidden</c>，<c>VmProcedure.cs:235-285</c>）。</summary>
		public bool Shielded;

		/// <summary>NG 时停止运行（<c>VmProcedure.IsProcessRunStop</c>，<c>VmProcedure.cs:305-319</c>）。</summary>
		public uint StopAction;

		/// <summary>执行等待时间（<c>ProcessManager.SetProcedureWaitTime</c>）。</summary>
		public uint WaitTime;

		/// <summary>是否已上报流程 IO（<c>ProcessManager.SetGroupIO</c> → <c>IMVS_SetProcedureIO</c>）。</summary>
		public bool HasProcedureIo;

		/// <summary>流程输入输出声明（原厂 <c>IMVS_PROCEDURE_IO_INFO_LIST</c>）。</summary>
		public ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO_LIST ProcedureIo;

		public readonly List<uint> ModuleIds = new List<uint>();

		/// <summary>连续运行线程（未运行为 null）。</summary>
		public System.Threading.Thread Worker;

		/// <summary>连续运行停止请求标志。</summary>
		public volatile bool StopRequested;
	}

	private static readonly Dictionary<uint, KernelProcess> Processes = new Dictionary<uint, KernelProcess>();

	private static uint nextProcessId = 10000u;

	/// <summary>
	/// 创建一个流程。原厂 <c>ProcessManager.SyncAddOneProcess</c> 直接调本导出并取回
	/// <see cref="ImvsSdkDefine.IMVS_PROCESS_INFO"/>（<c>ProcessManager.cs:242-250</c>）。
	/// </summary>
	public static int IMVS_AddOneProcess(IntPtr handle, string strDisplayName, ref ImvsSdkDefine.IMVS_PROCESS_INFO pstProcInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		string guid = Guid.NewGuid().ToString("D");
		uint processId;
		lock (Sync)
		{
			processId = nextProcessId++;
			Processes[processId] = new KernelProcess
			{
				ProcessId = processId,
				Name = strDisplayName ?? string.Empty,
				Guid = guid
			};
		}
		pstProcInfo = new ImvsSdkDefine.IMVS_PROCESS_INFO
		{
			nProcID = processId,
			strProcName = StringUtil.UTF8GetFixLenBytes(strDisplayName ?? string.Empty, 64),
			nModuleType = 0,
			strProcGUID = StringUtil.UTF8GetFixLenBytes(guid, 256),
			nInitErrorCode = 0,
			nReserved = new uint[4]
		};
		return IMVS_OK;
	}

	/// <summary>删除流程，并从各模块的流程归属与连接图中移除其成员。</summary>
	public static int IMVS_DeleteOneProcess(IntPtr handle, uint nProcessId)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		lock (Sync)
		{
			if (!Processes.TryGetValue(nProcessId, out KernelProcess process))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
			}
			foreach (uint moduleId in process.ModuleIds)
			{
				if (Modules.TryGetValue(moduleId, out KernelModule module))
				{
					module.ProcessId = 0u;
					module.PredecessorIds.Clear();
				}
			}
			Processes.Remove(nProcessId);
		}
		return IMVS_OK;
	}

	/// <summary>设置流程名（<c>ProcessManager.cs:269</c>）。</summary>
	public static int IMVS_SetProcName(IntPtr handle, uint nProcessID, string strProcName)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		lock (Sync)
		{
			if (!Processes.TryGetValue(nProcessID, out KernelProcess process))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
			}
			process.Name = strProcName ?? string.Empty;
		}
		return IMVS_OK;
	}

	/// <summary>
	/// 取流程内模块列表。客户端预分配 <see cref="ImvsSdkDefine.IMVS_MODULE_INFO_LIST"/>
	/// （<c>astModuleInfo[2064]</c>）后传指针进来，内核按结构回填（<c>ProcessManager.cs:445-470</c>）。
	/// 流程内没有模块时返回 <c>IMVS_EC_MODULE_NOT_FOUND</c>，客户端按空表处理（同文件 :462）。
	/// </summary>
	public static int IMVS_GetModuleListInProcess(IntPtr handle, uint nProcessID, IntPtr pstModuleInfoList)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pstModuleInfoList == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		uint[] moduleIds;
		string[] moduleNames;
		string[] displayNames;
		string[] guids;
		lock (Sync)
		{
			if (!Processes.TryGetValue(nProcessID, out KernelProcess process))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
			}
			if (process.ModuleIds.Count == 0)
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
			}
			int count = process.ModuleIds.Count;
			moduleIds = new uint[count];
			moduleNames = new string[count];
			displayNames = new string[count];
			guids = new string[count];
			for (int i = 0; i < count; i++)
			{
				uint moduleId = process.ModuleIds[i];
				moduleIds[i] = moduleId;
				if (Modules.TryGetValue(moduleId, out KernelModule module))
				{
					moduleNames[i] = module.ModuleDllName;
					displayNames[i] = module.DisplayName;
					guids[i] = module.ModuleGuid;
				}
			}
		}
		var list = (ImvsSdkDefine.IMVS_MODULE_INFO_LIST)Marshal.PtrToStructure(pstModuleInfoList, typeof(ImvsSdkDefine.IMVS_MODULE_INFO_LIST));
		if (list.astModuleInfo == null)
		{
			list.astModuleInfo = new ImvsSdkDefine.IMVS_MODULE_INFO[2064];
		}
		list.nNum = (uint)moduleIds.Length;
		for (int i = 0; i < moduleIds.Length && i < list.astModuleInfo.Length; i++)
		{
			list.astModuleInfo[i] = new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				nNodeID = moduleIds[i],
				strDisplayName = StringUtil.UTF8GetFixLenBytes(displayNames[i] ?? string.Empty, 256),
				strModuleName = StringUtil.UTF8GetFixLenBytes(System.IO.Path.GetFileNameWithoutExtension(moduleNames[i] ?? string.Empty), 64),
				nProcessID = nProcessID,
				strModuleGUID = StringUtil.UTF8GetFixLenBytes(guids[i] ?? string.Empty, 256),
				nReserved = new uint[4]
			};
		}
		Marshal.StructureToPtr(list, pstModuleInfoList, false);
		return IMVS_OK;
	}

	/// <summary>
	/// 建立模块间连接（上游 → 下游）。客户端在后继模块集合变化时上报
	/// （<c>VmModule.NextModules_CollectionChanged</c>，<c>VmModule.cs:2485/2504</c>）。
	/// </summary>
	public static int IMVS_ConnectOneModule(IntPtr handle, uint nPreModuleId, uint nNextModuleId)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		lock (Sync)
		{
			if (!Modules.TryGetValue(nPreModuleId, out KernelModule pre))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
			}
			if (!Modules.TryGetValue(nNextModuleId, out KernelModule next))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
			}
			if (nPreModuleId == nNextModuleId)
			{
				return ImvsSdkDefine.IMVS_EC_PARAM;
			}
			if (!next.PredecessorIds.Contains(nPreModuleId))
			{
				next.PredecessorIds.Add(nPreModuleId);
			}
			_ = pre;
		}
		return IMVS_OK;
	}

	/// <summary>断开模块间连接。</summary>
	public static int IMVS_DisConnectOneModule(IntPtr handle, uint nPreModuleId, uint nNextModuleId)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		lock (Sync)
		{
			if (!Modules.TryGetValue(nNextModuleId, out KernelModule next))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
			}
			next.PredecessorIds.Remove(nPreModuleId);
		}
		return IMVS_OK;
	}

	/// <summary>把模块挂到流程下（模块创建时按 <c>nParentNodeType</c> 判定归属）。</summary>
	private static void AttachModuleToProcess(uint processId, uint moduleId)
	{
		lock (Sync)
		{
			if (processId == 0u || !Processes.TryGetValue(processId, out KernelProcess process))
			{
				return;
			}
			if (!process.ModuleIds.Contains(moduleId))
			{
				process.ModuleIds.Add(moduleId);
			}
			if (Modules.TryGetValue(moduleId, out KernelModule module))
			{
				module.ProcessId = processId;
			}
		}
	}

	/// <summary>模块注销时从流程表与其它模块的前驱表里移除。</summary>
	private static void DetachModuleFromProcess(uint moduleId)
	{
		lock (Sync)
		{
			foreach (KernelProcess process in Processes.Values)
			{
				process.ModuleIds.Remove(moduleId);
			}
			foreach (KernelModule module in Modules.Values)
			{
				module.PredecessorIds.Remove(moduleId);
			}
		}
	}

	/// <summary>流程内模块 ID 快照（供流程执行按拓扑顺序调度）。</summary>
	private static uint[] GetProcessModuleIds(uint processId)
	{
		lock (Sync)
		{
			if (!Processes.TryGetValue(processId, out KernelProcess process))
			{
				return Array.Empty<uint>();
			}
			return process.ModuleIds.ToArray();
		}
	}

	/// <summary>模块的前驱快照（上游模块 ID）。</summary>
	private static uint[] GetModulePredecessorIds(uint moduleId)
	{
		lock (Sync)
		{
			if (!Modules.TryGetValue(moduleId, out KernelModule module))
			{
				return Array.Empty<uint>();
			}
			return module.PredecessorIds.ToArray();
		}
	}
}
