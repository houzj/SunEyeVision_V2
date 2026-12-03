using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceCommon.PlatformSDKCS.Kernel;

/// <summary>
/// 流程执行。原厂由服务端按流程拓扑调度模块，执行结束经
/// <c>IMVS_OUTPUT_PLATFORM_INFO.nInfoType=14</c>（<see cref="ImvsSdkDefine.IMVS_MODULE_WORK_STAUS"/>）
/// 回调客户端；客户端在 <c>ProcessManager.GetWorkStatusCallBackInfo</c> 里据
/// <c>nWorkStatus==0</c> 置运行完成标志（<c>ProcessManager.cs:630-651</c>），
/// 因此托管内核必须在每次执行结束时投递同一回调，否则 <c>SyncWaitor</c> 会一直等待。
/// </summary>
public static partial class PlatformKernel
{
	/// <summary>平台回调类型：模块工作状态（<c>CVmObjectBase.delegateOutputCallBackFunc</c> case 14）。</summary>
	private const uint PlatformInfoWorkStatus = 14u;

	/// <summary>平台回调类型：模块执行状态列表（同文件 case 825）。</summary>
	private const uint PlatformInfoReportModuleStatus = 825u;

	/// <summary>
	/// 原厂 <see cref="ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST_EX"/> 的模块状态数组指针字段是私有的。
	/// </summary>
	private static readonly System.Reflection.FieldInfo ModuleStatusPtrField =
		typeof(ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST_EX).GetField("pstModuleStatuInfoPtr", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
		?? throw new InvalidOperationException("原厂结构 IMVS_REPORT_MODULE_STATUS_INFO_LIST_EX 缺少 pstModuleStatuInfoPtr 字段。");

	/// <summary>
	/// 执行一次流程（原厂 <c>ProcessManager.SyncExecuteOnce</c> → 本导出，
	/// <c>ProcessManager.cs:277-297</c>）。按连接图拓扑顺序执行流程内模块，
	/// 任一模块失败即中止并返回该错误码；结束时投递工作状态回调。
	/// </summary>
	public static int IMVS_ExecuteOnce_V30(IntPtr handle, uint nProcessID, string strCommand = null, bool bIsP2P = false)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (!ProcessExists(nProcessID))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		return ExecuteProcessOnce(nProcessID, strCommand, bIsP2P, out _);
	}

	/// <summary>
	/// 执行一次并回填流程执行计数（原厂 <c>ProcessManager.ExecuteOnceEX</c>，
	/// <c>ProcessManager.cs:299-308</c> → <c>IMVS_PF_ExecuteOnceEX_V30</c>）。
	/// 与 <see cref="IMVS_ExecuteOnce_V30"/> 同一条执行路径，额外返回本次执行后的计数。
	/// </summary>
	public static int IMVS_PF_ExecuteOnceEX_V30(IntPtr handle, uint nProcessID, string strCommand, ref uint pnExecuteCount)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (!ProcessExists(nProcessID))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		int code = ExecuteProcessOnce(nProcessID, strCommand, false, out uint executeCount);
		pnExecuteCount = executeCount;
		return code;
	}

	/// <summary>
	/// 启动连续运行（<c>ProcessManager.ContinousRunStart</c>，<c>ProcessManager.cs:389-398</c>）。
	/// 原厂立即返回，由服务端按间隔循环执行；托管内核用后台线程按
	/// <c>IntervalMs</c> 循环调用流程执行，直到 <see cref="IMVS_StopExecute_V30"/>。
	/// </summary>
	public static int IMVS_ContinousRunStart_V30(IntPtr handle, uint nProcessID)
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
			if (process.IsRunning)
			{
				return IMVS_OK;
			}
			process.StopRequested = false;
			process.IsRunning = true;
			Thread worker = new Thread(() => ContinuousLoop(nProcessID))
			{
				IsBackground = true,
				Name = "SunEyeVision.ProcessContinuousRun." + nProcessID
			};
			process.Worker = worker;
			worker.Start();
		}
		return IMVS_OK;
	}

	/// <summary>停止流程执行（<c>ProcessManager.StopExecute</c>，<c>ProcessManager.cs:411-415</c>）。</summary>
	public static int IMVS_StopExecute_V30(IntPtr handle, uint nProcessID, uint nWaitTime)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		Thread worker;
		lock (Sync)
		{
			if (!Processes.TryGetValue(nProcessID, out KernelProcess process))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
			}
			process.StopRequested = true;
			worker = process.Worker;
		}
		if (worker != null && nWaitTime > 0u)
		{
			int timeout = nWaitTime > int.MaxValue ? int.MaxValue : (int)nWaitTime;
			worker.Join(timeout);
		}
		return IMVS_OK;
	}

	/// <summary>
	/// 设置流程连续运行间隔（<c>ProcessManager.SetContinousRunInterval</c>）。
	/// </summary>
	public static int IMVS_SetContinousRunInterval_V30(IntPtr handle, uint processID, uint millSecond)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		lock (Sync)
		{
			if (!Processes.TryGetValue(processID, out KernelProcess process))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
			}
			process.IntervalMs = millSecond;
		}
		return IMVS_OK;
	}

	/// <summary>方案级连续运行间隔（<c>SolutionManager.cs:423</c>），作用于全部流程。</summary>
	public static int IMVS_SetContinousRunInterval(IntPtr handle, uint millSecond)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		lock (Sync)
		{
			foreach (KernelProcess process in Processes.Values)
			{
				process.IntervalMs = millSecond;
			}
		}
		return IMVS_OK;
	}

	/// <summary>读取流程连续运行间隔（<c>ProcessManager.GetContinousRunInterval</c>）。</summary>
	public static int IMVS_GetProcContinousRunInterval(IntPtr handle, uint nProcessID, ref uint nMilliSecond)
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
			nMilliSecond = process.IntervalMs;
		}
		return IMVS_OK;
	}

	/// <summary>
	/// 查询模块运行状态（<c>ProcessManager.GetModuleRunningState</c>，<c>ProcessManager.cs:596-622</c>）。
	/// 列表头与模块状态数组分配在同一块非托管内存，客户端只释放列表指针。
	/// </summary>
	public static int IMVS_QueryModuleRunningState(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, ref IntPtr pQueryModuStaInfoList)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pastModuleId.nNum <= 0 || pastModuleId.anModuleId == null)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		int count = Math.Min(pastModuleId.nNum, pastModuleId.anModuleId.Length);
		var items = new ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO[count];
		uint processId = 0u;
		lock (Sync)
		{
			for (int i = 0; i < count; i++)
			{
				uint moduleId = pastModuleId.anModuleId[i];
				Modules.TryGetValue(moduleId, out KernelModule module);
				processId = module?.ProcessId ?? 0u;
				items[i] = new ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO
				{
					nModuleID = moduleId,
					nModuProcessStatus = 0u,
					nModuleStatus = 0u,
					fModuleTime = 0f,
					fAlgorithmTime = 0f,
					fProcessTime = 0f,
					bIsSelfRun = 0
				};
			}
		}
		int itemSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO));
		int headerSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST_EX));
		IntPtr block = Marshal.AllocHGlobal(headerSize + itemSize * count);
		long itemsAddress = (long)block + headerSize;
		for (int i = 0; i < count; i++)
		{
			Marshal.StructureToPtr(items[i], (IntPtr)(itemsAddress + (long)i * itemSize), false);
		}
		var header = new ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST_EX
		{
			nNum = count,
			nProcID = processId,
			nReserved = new uint[4]
		};
		// pstModuleStatuInfoPtr 是原厂结构里的私有指针字段：必须改装箱副本再拆箱封送。
		// 漏写会让客户端 IntPtr2Structures 拿到 null 直接抛（原厂 LoadModules 路径会撞上）。
		object boxed = header;
		ModuleStatusPtrField.SetValue(boxed, (IntPtr)itemsAddress);
		Marshal.StructureToPtr((ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST_EX)boxed, block, false);
		pQueryModuStaInfoList = block;
		return IMVS_OK;
	}

	/// <summary>流程是否存在。</summary>
	private static bool ProcessExists(uint processId)
	{
		lock (Sync)
		{
			return Processes.ContainsKey(processId);
		}
	}

	/// <summary>
	/// 按连接图拓扑顺序执行流程内模块，记录执行计数并投递工作状态回调。
	/// </summary>
	/// <param name="processId">流程 ID。</param>
	/// <param name="command">同步执行令牌（P2P 时由客户端给出，回调原样带回）。</param>
	/// <param name="isP2P">是否点对点执行（决定是否回填令牌）。</param>
	/// <param name="executeCount">本次执行后的流程执行计数。</param>
	private static int ExecuteProcessOnce(uint processId, string command, bool isP2P, out uint executeCount)
	{
		long startedAt = Environment.TickCount64;
		uint[] order = GetTopologicalOrder(processId);
		IntPtr handle = CVmObjectBase.mhandle;
		int code = IMVS_OK;
		foreach (uint moduleId in order)
		{
			int moduleCode = IMVS_SelfExecuteOneModule(handle, moduleId);
			if (moduleCode != IMVS_OK)
			{
				code = moduleCode;
				break;
			}
			// 原厂服务端在执行完一个模块后按其发布端口刷新下游输入；托管内核在同一位置传播。
			PropagateSubscriptions(moduleId);
		}
		lock (Sync)
		{
			if (Processes.TryGetValue(processId, out KernelProcess process))
			{
				executeCount = ++process.ExecuteCount;
			}
			else
			{
				executeCount = 0u;
			}
		}
		float elapsed = (float)(Environment.TickCount64 - startedAt);
		NotifyWorkStatus(processId, 0u, executeCount, code == IMVS_OK, isP2P ? command : null, elapsed);
		return code;
	}

	/// <summary>连续运行循环，直到停止请求或流程被删除。</summary>
	private static void ContinuousLoop(uint processId)
	{
		uint executeCount = 0u;
		while (true)
		{
			uint interval;
			lock (Sync)
			{
				if (!Processes.TryGetValue(processId, out KernelProcess process) || process.StopRequested)
				{
					break;
				}
				interval = process.IntervalMs;
			}
			ExecuteProcessOnce(processId, null, false, out executeCount);
			lock (Sync)
			{
				if (!Processes.TryGetValue(processId, out KernelProcess process) || process.StopRequested)
				{
					break;
				}
			}
			Thread.Sleep(interval > int.MaxValue ? int.MaxValue : (int)interval);
		}
		lock (Sync)
		{
			if (Processes.TryGetValue(processId, out KernelProcess process))
			{
				process.IsRunning = false;
				process.Worker = null;
				process.StopRequested = false;
			}
		}
		NotifyWorkStatus(processId, 2u, executeCount, true, null, 0f);
	}

	/// <summary>投递模块工作状态回调（<c>nInfoType=14</c>）。</summary>
	private static void NotifyWorkStatus(uint processId, uint workStatus, uint executeCount, bool normal, string command, float elapsedMs)
	{
		var status = new ImvsSdkDefine.IMVS_MODULE_WORK_STAUS
		{
			nWorkStatus = workStatus,
			nProcessID = processId,
			nIsTimeValid = 1u,
			fProcessTime = elapsedMs,
			nExecuteCount = executeCount,
			strReCommand = StringUtil.UTF8GetFixLenBytes(command ?? string.Empty, 16),
			nIsExecuteNormal = normal ? 1u : 0u,
			nReserved = new uint[3]
		};
		int size = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_WORK_STAUS));
		IntPtr ptr = Marshal.AllocHGlobal(size);
		try
		{
			Marshal.StructureToPtr(status, ptr, false);
			CVmObjectBase.DispatchPlatformCallback(PlatformInfoWorkStatus, ptr, (uint)size);
		}
		finally
		{
			Marshal.FreeHGlobal(ptr);
		}
	}

	/// <summary>
	/// 投递模块执行状态（<c>nInfoType=825</c>，负载 <see cref="ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST_EX"/>）。
	/// 客户端在 <c>ModuleManager.GetReportModuleStatusCallBackInfo</c>（<c>ModuleManager.cs:477-500</c>）
	/// 按 <c>bIsSelfRun==1</c> 置位对应模块的等待标志，单模块“执行一次”靠它解除阻塞。
	/// </summary>
	private static void NotifyModuleStatus(uint moduleId, bool success, float elapsedMs)
	{
		uint processId = 0u;
		lock (Sync)
		{
			if (Modules.TryGetValue(moduleId, out KernelModule module))
			{
				processId = module.ProcessId;
			}
		}
		int itemSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO));
		int headerSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST_EX));
		IntPtr block = Marshal.AllocHGlobal(headerSize + itemSize);
		try
		{
			long itemsAddress = (long)block + headerSize;
			var item = new ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO
			{
				nModuleID = moduleId,
				nModuProcessStatus = 0u,
				nModuleStatus = success ? 0u : 1u,
				fModuleTime = elapsedMs,
				fAlgorithmTime = elapsedMs,
				fProcessTime = elapsedMs,
				bIsSelfRun = 1
			};
			Marshal.StructureToPtr(item, (IntPtr)itemsAddress, false);
			var header = new ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST_EX
			{
				nNum = 1,
				nProcID = processId,
				nReserved = new uint[4]
			};
			// pstModuleStatuInfoPtr 是原厂结构里的私有指针字段：必须改装箱副本再拆箱封送，
			// 直接对局部值类型调用 SetValue 只会改箱子，原变量仍是空指针。
			object boxed = header;
			ModuleStatusPtrField.SetValue(boxed, (IntPtr)itemsAddress);
			Marshal.StructureToPtr((ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST_EX)boxed, block, false);
			CVmObjectBase.DispatchPlatformCallback(PlatformInfoReportModuleStatus, block, (uint)(headerSize + itemSize));
		}
		finally
		{
			Marshal.FreeHGlobal(block);
		}
	}

	/// <summary>按前驱关系做拓扑排序；存在环时按登记顺序追加剩余模块。</summary>
	private static uint[] GetTopologicalOrder(uint processId)
	{
		uint[] moduleIds = GetProcessModuleIds(processId);
		var members = new HashSet<uint>(moduleIds);
		var visited = new Dictionary<uint, int>();
		var order = new List<uint>(moduleIds.Length);
		foreach (uint moduleId in moduleIds)
		{
			VisitModule(moduleId, members, visited, order);
		}
		return order.ToArray();
	}

	/// <summary>深度优先访问：先访问流程内的上游模块，再追加自身。</summary>
	private static void VisitModule(uint moduleId, HashSet<uint> members, Dictionary<uint, int> visited, List<uint> order)
	{
		if (visited.TryGetValue(moduleId, out int state))
		{
			// 已访问中（环）或已完成：跳过，避免重复执行。
			_ = state;
			return;
		}
		visited[moduleId] = 1;
		foreach (uint predecessor in GetModulePredecessorIds(moduleId))
		{
			if (members.Contains(predecessor))
			{
				VisitModule(predecessor, members, visited, order);
			}
		}
		visited[moduleId] = 2;
		order.Add(moduleId);
	}
}
