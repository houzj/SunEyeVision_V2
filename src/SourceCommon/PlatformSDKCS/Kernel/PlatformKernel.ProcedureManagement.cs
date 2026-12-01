using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceCommon.PlatformSDKCS.Kernel;

/// <summary>
/// 流程管理：屏蔽/启用、NG 停止、等待时间、流程 IO 与可执行流程列表。
/// </summary>
/// <remarks>
/// 客户端对应关系：<c>VmProcedure.IsForbidden</c> → <c>ShieldProcess</c>/<c>GetProcedureShieldGlobalCtrl</c>
/// （<c>VmProcedure.cs:235-285</c>）、<c>VmProcedure.IsProcessRunStop</c> → <c>SetProcRunParam</c>/<c>GetProcRunParam</c>
/// （<c>:305-319</c>）、<c>ProcessManager.SetGroupIO</c> → <c>IMVS_SetProcedureIO</c>
/// （<c>ProcessManager.cs:739-749</c>）、<c>SolutionManager.GetAllExecutableProcedure</c>
/// → <c>IMVS_GetAllExecutableProcedure</c>（<c>SolutionManager.cs:800-830</c>）。
/// </remarks>
public static partial class PlatformKernel
{
	/// <summary>
	/// 容器（流程/Group）→ 关联伪模块绑定。容器可能是流程，不在 <c>Modules</c> 表里，
	/// 所以单独按容器 id 保存，方案关闭时随模块一起清空。
	/// </summary>
	private static readonly Dictionary<uint, ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO> ContainerRelates = new();

	/// <summary>设置流程屏蔽（禁用）标志（<c>VmProcedure.IsForbidden</c> setter）。</summary>
	public static int IMVS_ShieldProcess(IntPtr handle, uint nProcessID, uint nShieldFlag)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		lock (Sync)
		{
			if (!Processes.TryGetValue(nProcessID, out KernelProcess process))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
			}
			process.Shielded = nShieldFlag != 0u;
			if (process.Shielded)
			{
				// 原厂屏蔽流程时同时停止其连续运行（VmProcedure.cs:269-272）。
				process.StopRequested = true;
				process.IsRunning = false;
			}
		}
		return IMVS_OK;
	}

	/// <summary>取单个流程的屏蔽标志。</summary>
	public static int IMVS_GetProcedureShieldGlobalCtrl(IntPtr handle, uint nProcessID, ref uint nShieldFlag)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		lock (Sync)
		{
			if (!Processes.TryGetValue(nProcessID, out KernelProcess process))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
			}
			nShieldFlag = process.Shielded ? 1u : 0u;
		}
		return IMVS_OK;
	}

	/// <summary>取全部流程的屏蔽汇总（任一被屏蔽即 1）。</summary>
	public static int IMVS_GetAllProcedureShieldState(IntPtr handle, ref uint nShieldFlag)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		lock (Sync)
		{
			nShieldFlag = 0u;
			foreach (KernelProcess process in Processes.Values)
			{
				if (process.Shielded)
				{
					nShieldFlag = 1u;
					break;
				}
			}
		}
		return IMVS_OK;
	}

	/// <summary>设置流程 NG 停止运行标志（<c>VmProcedure.IsProcessRunStop</c>）。</summary>
	public static int IMVS_SetProcRunParam(IntPtr handle, uint nProcessID, uint nStopAction)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		lock (Sync)
		{
			if (!Processes.TryGetValue(nProcessID, out KernelProcess process))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
			}
			process.StopAction = nStopAction;
		}
		return IMVS_OK;
	}

	/// <summary>取流程 NG 停止运行标志。</summary>
	public static int IMVS_GetProcRunParam(IntPtr handle, uint nProcessID, ref uint nStopAction)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		lock (Sync)
		{
			if (!Processes.TryGetValue(nProcessID, out KernelProcess process))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
			}
			nStopAction = process.StopAction;
		}
		return IMVS_OK;
	}

	/// <summary>设置流程执行等待时间。</summary>
	public static int IMVS_SetProcedureWaitTime(IntPtr handle, uint nProcessID, uint nWaitTime)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		lock (Sync)
		{
			if (!Processes.TryGetValue(nProcessID, out KernelProcess process))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
			}
			process.WaitTime = nWaitTime;
		}
		return IMVS_OK;
	}

	/// <summary>取流程执行等待时间。</summary>
	public static int IMVS_GetProcedureWaitTime(IntPtr handle, uint nProcessID, ref uint nWaitTime)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		lock (Sync)
		{
			if (!Processes.TryGetValue(nProcessID, out KernelProcess process))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
			}
			nWaitTime = process.WaitTime;
		}
		return IMVS_OK;
	}

	/// <summary>上报流程输入输出声明（<c>ProcessManager.SetGroupIO</c> → 本导出）。</summary>
	public static int IMVS_SetProcedureIO(IntPtr handle, IntPtr pstPrcIoInfoList)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pstPrcIoInfoList == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_NULL_PTR;
		}
		var ioInfo = (ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO_LIST)Marshal.PtrToStructure(pstPrcIoInfoList, typeof(ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO_LIST));
		lock (Sync)
		{
			if (!Processes.TryGetValue(ioInfo.nProcedureId, out KernelProcess process))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
			}
			process.ProcedureIo = ioInfo;
			process.HasProcedureIo = true;
		}
		return IMVS_OK;
	}

	/// <summary>
	/// 取容器下的第一层模块树（<c>ProcessManager.GetFirstLayerModuleTree</c>，<c>ProcessManager.cs:514-531</c>）。
	/// </summary>
	/// <param name="nObjectType">1=流程（10000-10999）、20=Group（21000-21999、101000-105999），
	/// 语义见 <c>ProcessManager.GetFirstLayerModuleTreeEx:534-544</c>。</param>
	public static int IMVS_GetFirstLayerModuleTree(IntPtr handle, uint nObjectID, uint nObjectType, IntPtr pNodeTreeInfoList)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pNodeTreeInfoList == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_NULL_PTR;
		}
		if (nObjectType != 1u && nObjectType != 20u)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		lock (Sync)
		{
			if (nObjectType == 1u && !Processes.ContainsKey(nObjectID))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
			}
			var tree = new ImvsSdkDefine.IMVS_NODE_TREE_INFO
			{
				astChildNodeInfo = new ImvsSdkDefine.IMVS_MODULE_INFO[2064]
			};
			int index = 0;
			foreach (KeyValuePair<uint, KernelModule> pair in Modules)
			{
				KernelModule module = pair.Value;
				if (module.ParentNodeId != nObjectID || index >= tree.astChildNodeInfo.Length)
				{
					continue;
				}
				tree.astChildNodeInfo[index] = new ImvsSdkDefine.IMVS_MODULE_INFO
				{
					nNodeID = pair.Key,
					strDisplayName = StringUtil.UTF8GetFixLenBytes(module.DisplayName ?? string.Empty, 256),
					strModuleName = StringUtil.UTF8GetFixLenBytes(module.ModuleDllName ?? string.Empty, 64),
					nIsFatherLoop = 0u,
					nAlgorithmInitResult = 0u,
					nProcessID = module.ProcessId,
					// 原厂用 nModuleType==20 判定子节点是 Group（SearchModuleModel.cs:93）。
					nModuleType = module.ProcessId == nObjectID ? 1u : 20u,
					strModuleGUID = StringUtil.UTF8GetFixLenBytes(module.ModuleGuid ?? string.Empty, 256),
					nReserved = new uint[4]
				};
				index++;
			}
			tree.nChildNodeNum = index;
			Marshal.StructureToPtr(tree, pNodeTreeInfoList, false);
		}
		return IMVS_OK;
	}

	/// <summary>上报 Group 模块的输入输出声明（<c>ModuleManager.SetGroupIO</c> → 本导出）。</summary>
	public static int IMVS_SetGroupIO(IntPtr handle, IntPtr pstGroupIOInfoList)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pstGroupIOInfoList == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_NULL_PTR;
		}
		var ioInfo = (ImvsSdkDefine.IMVS_GROUP_IO_INFO_LIST)Marshal.PtrToStructure(pstGroupIOInfoList, typeof(ImvsSdkDefine.IMVS_GROUP_IO_INFO_LIST));
		lock (Sync)
		{
			if (!Modules.TryGetValue(ioInfo.nGroupId, out KernelModule module))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
			}
			module.GroupIo = ioInfo;
			module.HasGroupIo = true;
		}
		return IMVS_OK;
	}

	/// <summary>原厂 <see cref="ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO_LIST_EX"/> 的连接数组指针字段是私有的。</summary>
	private static readonly System.Reflection.FieldInfo ModuleConnectPtrField =
		typeof(ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO_LIST_EX).GetField("pModuleConnectInfo", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
		?? throw new InvalidOperationException("原厂结构 IMVS_MODULE_CONNECT_INFO_LIST_EX 缺少 pModuleConnectInfo 字段。");

	/// <summary>
	/// 批量取模块连接关系（<c>ModuleManager.GetMultiModuleConnect</c>，调用点 <c>VmModule.cs:2144</c>）。
	/// 后继由其它模块的前驱反查得到（内核只存反向边）。
	/// </summary>
	public static int IMVS_GetMultiModuleConnect(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, ref IntPtr pstModuConnectInfoList)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pastModuleId.nNum <= 0 || pastModuleId.anModuleId == null)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		var items = new List<ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO>();
		lock (Sync)
		{
			int moduleCount = Math.Min(pastModuleId.nNum, pastModuleId.anModuleId.Length);
			for (int i = 0; i < moduleCount; i++)
			{
				uint moduleId = pastModuleId.anModuleId[i];
				if (!Modules.TryGetValue(moduleId, out KernelModule module))
				{
					continue;
				}
				var next = new List<uint>();
				foreach (KeyValuePair<uint, KernelModule> pair in Modules)
				{
					if (pair.Value.PredecessorIds.Contains(moduleId))
					{
						next.Add(pair.Key);
					}
				}
				var info = new ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO
				{
					nModuleId = (int)moduleId,
					nNextModuNum = next.Count,
					anNextModuleId = new uint[2064],
					nPreModuNum = module.PredecessorIds.Count,
					anPreModuleId = new uint[2064]
				};
				for (int k = 0; k < next.Count && k < info.anNextModuleId.Length; k++)
				{
					info.anNextModuleId[k] = next[k];
				}
				for (int k = 0; k < module.PredecessorIds.Count && k < info.anPreModuleId.Length; k++)
				{
					info.anPreModuleId[k] = module.PredecessorIds[k];
				}
				items.Add(info);
			}
		}
		int itemSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO));
		int headerSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO_LIST_EX));
		IntPtr block = Marshal.AllocHGlobal(headerSize + itemSize * Math.Max(items.Count, 1));
		long itemsAddress = (long)block + headerSize;
		for (int i = 0; i < items.Count; i++)
		{
			Marshal.StructureToPtr(items[i], (IntPtr)(itemsAddress + (long)i * itemSize), false);
		}
		var header = new ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO_LIST_EX
		{
			nNum = items.Count,
			nReserved = new uint[4]
		};
		object boxed = header;
		ModuleConnectPtrField.SetValue(boxed, (IntPtr)itemsAddress);
		Marshal.StructureToPtr((ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO_LIST_EX)boxed, block, false);
		pstModuConnectInfoList = block;
		return IMVS_OK;
	}

	/// <summary>
	/// 批量取模块启用状态（<c>ModuleManager.GetMultiModuEnableState</c>，
	/// 调用点 <c>VmModuleSet.cs:561</c>：加载方案后按 nEnable==0 标禁用）。
	/// </summary>
	public static int IMVS_GetMultiModuEnableState(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, IntPtr pstModuStateInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pstModuStateInfo == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_NULL_PTR;
		}
		if (pastModuleId.nNum <= 0 || pastModuleId.anModuleId == null)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		lock (Sync)
		{
			var list = new ImvsSdkDefine.IMVS_MODULE_STATE_LIST
			{
				astModuState = new ImvsSdkDefine.IMVS_MODULE_STATE_INFO[2064],
				nReserved = new uint[4]
			};
			int index = 0;
			int moduleCount = Math.Min(pastModuleId.nNum, pastModuleId.anModuleId.Length);
			for (int i = 0; i < moduleCount && index < list.astModuState.Length; i++)
			{
				uint moduleId = pastModuleId.anModuleId[i];
				list.astModuState[index] = new ImvsSdkDefine.IMVS_MODULE_STATE_INFO
				{
					nModuleId = moduleId,
					nEnable = Modules.TryGetValue(moduleId, out KernelModule module) && module.Enabled ? 1u : 0u,
					nCallback = 0u
				};
				index++;
			}
			list.nNum = index;
			Marshal.StructureToPtr(list, pstModuStateInfo, false);
		}
		return IMVS_OK;
	}

	/// <summary>
	/// 批量取模块加载状态（<c>ModuleManager.GetMultiObjectLoadState</c>，
	/// 调用点 <c>VmModuleSet.cs:577</c>：nEnable==0 视为模块加载失败、==1 为正常）。
	/// 托管内核里模块构造成功即已加载，未登记视为加载失败。
	/// </summary>
	public static int IMVS_GetMultiObjectLoadState(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, IntPtr pstModuStateInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pstModuStateInfo == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_NULL_PTR;
		}
		if (pastModuleId.nNum <= 0 || pastModuleId.anModuleId == null)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		lock (Sync)
		{
			var list = new ImvsSdkDefine.IMVS_MODULE_STATE_LIST
			{
				astModuState = new ImvsSdkDefine.IMVS_MODULE_STATE_INFO[2064],
				nReserved = new uint[4]
			};
			int index = 0;
			int moduleCount = Math.Min(pastModuleId.nNum, pastModuleId.anModuleId.Length);
			for (int i = 0; i < moduleCount && index < list.astModuState.Length; i++)
			{
				uint moduleId = pastModuleId.anModuleId[i];
				list.astModuState[index] = new ImvsSdkDefine.IMVS_MODULE_STATE_INFO
				{
					nModuleId = moduleId,
					nEnable = Modules.ContainsKey(moduleId) ? 1u : 0u,
					nCallback = 0u
				};
				index++;
			}
			list.nNum = index;
			Marshal.StructureToPtr(list, pstModuStateInfo, false);
		}
		return IMVS_OK;
	}

	/// <summary>
	/// 设置容器（Group/流程）与关联模块的绑定（<c>ProcessManager.AddContainerRelateModule</c>，<c>ProcessManager.cs:775-779</c>）。
	/// 原厂由服务端创建该关联（伪）模块并回填 <c>nRelateModuleId</c>；客户端随后用这个 id 访问模块 UI 参数
	/// （如局部变量模块写 <c>GUID</c>），所以必须在内核里登记模块，否则参数读写会返回模块不存在。
	/// </summary>
	public static int IMVS_AddContainerRelateModule(IntPtr handle, ref ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO pstRelateModuleInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		lock (Sync)
		{
			if (!ContainerExists(pstRelateModuleInfo.nContainerModuleId))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
			}
			EnsureContainerRelate(ref pstRelateModuleInfo);
		}
		return IMVS_OK;
	}

	/// <summary>容器可以是模块（Group）也可以是流程（<c>Processes</c> 里登记）。</summary>
	private static bool ContainerExists(uint containerId)
	{
		return TryGetModule(containerId, out _) || Processes.ContainsKey(containerId);
	}

	/// <summary>
	/// 保证容器已有一个关联（伪）模块，并把它的 id 回填到结构里。
	/// 原厂由服务端在首次访问时创建该模块，所以 Get 与 Add 都必须保证它存在——
	/// 否则客户端拿 <c>nRelateModuleId=0</c> 去读写 UI 参数（如局部变量模块的 <c>GUID</c>）会失败。
	/// </summary>
	private static void EnsureContainerRelate(ref ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO pstRelateModuleInfo)
	{
		uint containerId = pstRelateModuleInfo.nContainerModuleId;
		if (ContainerRelates.TryGetValue(containerId, out ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO existed)
			&& existed.nRelateModuleId != 0
			&& Modules.ContainsKey((uint)existed.nRelateModuleId))
		{
			uint existedId = (uint)existed.nRelateModuleId;
			pstRelateModuleInfo.nRelateModuleId = existed.nRelateModuleId;
			pstRelateModuleInfo.strRelateModuleName = existed.strRelateModuleName;
			return;
		}
		string defaultName = pstRelateModuleInfo.strRelateModuleDefaultName == null
			? "LocalVariableModule"
			: StringUtil.UTF8GetString(pstRelateModuleInfo.strRelateModuleDefaultName);
		if (string.IsNullOrEmpty(defaultName))
		{
			defaultName = "LocalVariableModule";
		}
		uint relateId = nextNodeId++;
		KernelModule container = TryGetModule(containerId, out KernelModule found) ? found : null;
		uint processId = container != null ? container.ProcessId : containerId;
		Modules[relateId] = new KernelModule
		{
			ParentNodeId = containerId,
			ProcessId = processId,
			DisplayName = defaultName,
			ModuleDllName = "GlobalVariableModule",
			ModuleGuid = string.Empty,
			Enabled = true
		};
		pstRelateModuleInfo.nRelateModuleId = (int)relateId;
		pstRelateModuleInfo.strRelateModuleName = StringUtil.UTF8GetFixLenBytes(defaultName, 256);
		ContainerRelates[containerId] = pstRelateModuleInfo;
		if (container != null)
		{
			container.ContainerRelate = pstRelateModuleInfo;
			container.HasContainerRelate = true;
		}
	}

	/// <summary>
	/// 取容器与关联模块的绑定（<c>ProcessManager.GetContainerRelateModule</c>，<c>ProcessManager.cs:781-785</c>）。
	/// 原厂由服务端保证关联模块存在：首次获取时就创建并返回它的 id；容器本身不在模块表时返回全零结构。
	/// </summary>
	public static int IMVS_GetContainerRelateModuleInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO pstRelateModuleInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		lock (Sync)
		{
			if (ContainerExists(pstRelateModuleInfo.nContainerModuleId))
			{
				EnsureContainerRelate(ref pstRelateModuleInfo);
				return IMVS_OK;
			}
		}
		pstRelateModuleInfo = new ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO
		{
			nContainerModuleType = pstRelateModuleInfo.nContainerModuleType,
			nContainerModuleId = pstRelateModuleInfo.nContainerModuleId,
			nRelateModuleType = 0,
			strRelateModuleDefaultName = StringUtil.UTF8GetFixLenBytes(string.Empty, 256),
			nRelateModuleId = 0,
			strRelateModuleName = StringUtil.UTF8GetFixLenBytes(string.Empty, 256),
			nReserved = new uint[4]
		};
		return IMVS_OK;
	}

	/// <summary>
	/// 取可执行流程列表（<c>SolutionManager.GetAllExecutableProcedure</c>，<c>SolutionManager.cs:800-830</c>）。
	/// 语义：未被屏蔽的流程。
	/// </summary>
	public static int IMVS_GetAllExecutableProcedure(IntPtr handle, IntPtr pstProcessInfoList)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pstProcessInfoList == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_NULL_PTR;
		}
		uint count;
		lock (Sync)
		{
			var list = new ImvsSdkDefine.IMVS_PROCESS_INFO_LIST
			{
				astProcessInfo = new ImvsSdkDefine.IMVS_PROCESS_INFO[1000],
				nReserved = new uint[4]
			};
			int index = 0;
			foreach (KernelProcess process in Processes.Values)
			{
				if (process.Shielded || index >= list.astProcessInfo.Length)
				{
					continue;
				}
				list.astProcessInfo[index] = new ImvsSdkDefine.IMVS_PROCESS_INFO
				{
					nProcID = process.ProcessId,
					strProcName = StringUtil.UTF8GetFixLenBytes(process.Name ?? string.Empty, 64),
					nModuleType = process.ModuleType,
					strProcGUID = StringUtil.UTF8GetFixLenBytes(process.Guid ?? string.Empty, 256),
					nInitErrorCode = 0,
					nReserved = new uint[4]
				};
				index++;
			}
			list.nNum = (uint)index;
			count = list.nNum;
			Marshal.StructureToPtr(list, pstProcessInfoList, false);
		}
		return count == 0u ? ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND : IMVS_OK;
	}
}
