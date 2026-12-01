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
