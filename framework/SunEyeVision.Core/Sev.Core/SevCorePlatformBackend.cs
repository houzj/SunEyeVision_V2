using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility;

namespace SunEyeVision.Core;

/// <summary>
/// 变量模块的值上报开关。
///
/// 原厂该状态由服务端持有（<c>ModuleManager.SetVarReportState</c> → <c>IMVS_SetVarReportState</c>，
/// 见 <c>GlobalVariableModuleCs</c> 的 <c>VarValueReportEnable</c>：首个订阅者到来时传 1、最后一个离开时传 0）；
/// 本产品没有服务端，状态挂在模块自身，seam 经本接口下发。
/// </summary>
public interface ISevVarReportSink
{
	/// <summary>打开/关闭值上报。</summary>
	void SetVarReportState(bool enabled);
}

/// <summary>
/// 平台查询的本地对象图实现。
///
/// 原厂这些查询由原生平台回答；本产品不跑原生服务端，改为直接读 <see cref="SevSolution"/> 对象图：
/// 流程下的模块列表、对象的第一层节点树都来自内存中的模块树，空流程就是 0 项。
/// 只有在对象图里找不到目标对象时才返回 false（由 seam 显式报错），不伪造数据。
/// </summary>
internal sealed class SevCorePlatformBackend : ISevPlatformHostBackend
{
	private const int MaxNodeCount = 2064;

	public bool TryFillModuleList(uint processId, IntPtr buffer)
	{
		if (buffer == IntPtr.Zero)
		{
			return false;
		}
		SevModuleSet set = FindModuleSet(processId);
		if (set == null)
		{
			return false;
		}
		List<ISevModule> children = ChildrenOf(set);
		ImvsSdkDefine.IMVS_MODULE_INFO_LIST list = new ImvsSdkDefine.IMVS_MODULE_INFO_LIST
		{
			nNum = (uint)children.Count,
			astModuleInfo = new ImvsSdkDefine.IMVS_MODULE_INFO[MaxNodeCount],
			nReserved = new uint[4]
		};
		int count = Math.Min(children.Count, MaxNodeCount);
		for (int i = 0; i < count; i++)
		{
			list.astModuleInfo[i] = MakeModuleInfo(children[i]);
		}
		Marshal.StructureToPtr(list, buffer, false);
		return true;
	}

	public bool TryFillFirstLayerTree(uint objectId, uint objectType, IntPtr buffer)
	{
		if (buffer == IntPtr.Zero)
		{
			return false;
		}
		SevModuleSet set = FindModuleSet(objectId);
		if (set == null)
		{
			return false;
		}
		List<ISevModule> children = ChildrenOf(set);
		ImvsSdkDefine.IMVS_NODE_TREE_INFO info = new ImvsSdkDefine.IMVS_NODE_TREE_INFO
		{
			nChildNodeNum = children.Count,
			astChildNodeInfo = new ImvsSdkDefine.IMVS_MODULE_INFO[MaxNodeCount]
		};
		int count = Math.Min(children.Count, MaxNodeCount);
		for (int i = 0; i < count; i++)
		{
			info.astChildNodeInfo[i] = MakeModuleInfo(children[i]);
		}
		Marshal.StructureToPtr(info, buffer, false);
		return true;
	}

	/// <summary>
	/// 按模块类型筛选模块（原厂 <c>IMVS_GetModuleListByType</c>）。
	/// 类型值取 <c>ImvsSdkDefine.IMVS_MODULE_TYPE</c>（3=通信、4=队列/枚举数据、7=光源等）；
	/// 该类型没有模块时返回 0 项，而不是拿别的类型顶替。
	/// </summary>
	public bool TryFillModuleListByType(uint moduleType, IntPtr buffer)
	{
		if (buffer == IntPtr.Zero)
		{
			return false;
		}
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null)
		{
			return false;
		}
		List<SevModule> modules = solution.AllModules.Values
			.Where((SevModule p) => p != null && ((ISevModule)p).ModuleType == moduleType)
			.OrderBy((SevModule p) => p.ID)
			.Take(MaxNodeCount)
			.ToList();
		ImvsSdkDefine.IMVS_MODULE_BASIC_INFO_LIST list = new ImvsSdkDefine.IMVS_MODULE_BASIC_INFO_LIST
		{
			nNum = (uint)modules.Count,
			astModuleInfo = new ImvsSdkDefine.IMVS_MODULE_BASIC_INFO[MaxNodeCount],
			nReserved = new uint[4]
		};
		for (int i = 0; i < modules.Count; i++)
		{
			list.astModuleInfo[i] = new ImvsSdkDefine.IMVS_MODULE_BASIC_INFO
			{
				nModuleID = modules[i].ID,
				strDisplayName = Utf8Fix(modules[i].Name, 256),
				strModuleName = Utf8Fix(((ISevModule)modules[i]).ModuleTypeName, 64),
				nReserved = new uint[16]
			};
		}
		Marshal.StructureToPtr(list, buffer, false);
		return true;
	}

	/// <summary>
	/// 全局模块清单（原厂 <c>IMVS_GetAllGlobalModule</c>）：模块类型 3–7 即
	/// 通信 / 队列 / 变量 / 相机 / 光源（<c>ImvsSdkDefine.IMVS_MODULE_TYPE</c>）。
	/// </summary>
	public bool TryFillGlobalModuleList(IntPtr buffer)
	{
		if (buffer == IntPtr.Zero)
		{
			return false;
		}
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null)
		{
			return false;
		}
		List<SevModule> modules = solution.AllModules.Values
			.Where(IsGlobalModule)
			.OrderBy((SevModule p) => p.ID)
			.Take(MaxNodeCount)
			.ToList();
		ImvsSdkDefine.IMVS_MODULE_INFO_LIST list = new ImvsSdkDefine.IMVS_MODULE_INFO_LIST
		{
			nNum = (uint)modules.Count,
			astModuleInfo = new ImvsSdkDefine.IMVS_MODULE_INFO[MaxNodeCount],
			nReserved = new uint[4]
		};
		for (int i = 0; i < modules.Count; i++)
		{
			list.astModuleInfo[i] = MakeModuleInfo(modules[i]);
		}
		Marshal.StructureToPtr(list, buffer, false);
		return true;
	}

	/// <summary>
	/// 取容器的关联模块（原厂 <c>IMVS_GetContainerRelateModuleInfo</c>）。
	/// 关联模块按 <c>nModuleType</c> 认定：局部变量 = 25、流程通信 = 26（<c>ImvsSdkDefine.MODULE_TYPE_*</c>）。
	/// </summary>
	public int GetContainerRelateModuleInfo(ref ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO info)
	{
		SevModuleSet set = FindModuleSet(info.nContainerModuleId);
		if (set == null)
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		SevModule relate = FindRelateModule(set, info.nRelateModuleType);
		if (relate == null)
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		info.nRelateModuleId = (int)relate.ID;
		info.strRelateModuleName = Utf8Fix(relate.Name, 256);
		return 0;
	}

	/// <summary>
	/// 为容器创建关联模块（原厂 <c>IMVS_AddContainerRelateModule</c>）。
	/// ID 只有局部变量模块有原厂区间常量可依：流程 24000–25999、组 31000–33999
	/// （<c>ImvsSdkDefine.MODULE_MIN_ID_PROC_LOCAL_VARIABLE</c> / <c>MODULE_MIN_ID_GROUP_LOCAL_VARIABLE</c>）。
	/// 其它关联类型没有区间证据，如实返回「无关联模块」，不臆造 ID。
	/// </summary>
	public int AddContainerRelateModule(ref ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO info)
	{
		if (GetContainerRelateModuleInfo(ref info) == 0)
		{
			return 0;
		}
		if (info.nRelateModuleType != ImvsSdkDefine.MODULE_TYPE_LOCAL_VARIABLE)
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		SevModuleSet set = FindModuleSet(info.nContainerModuleId);
		if (set == null)
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		uint minId;
		uint maxId;
		if (set is ISevProcedure)
		{
			minId = ImvsSdkDefine.MODULE_MIN_ID_PROC_LOCAL_VARIABLE;
			maxId = ImvsSdkDefine.MODULE_MAX_ID_PROC_LOCAL_VARIABLE;
		}
		else if (set is ISevGroup)
		{
			minId = (uint)ImvsSdkDefine.MODULE_MIN_ID_GROUP_LOCAL_VARIABLE;
			maxId = (uint)ImvsSdkDefine.MODULE_MAX_ID_GROUP_LOCAL_VARIABLE;
		}
		else
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null)
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		for (uint id = minId; id <= maxId; id++)
		{
			if (solution.AllModules.ContainsKey(id))
			{
				continue;
			}
			info.nRelateModuleId = (int)id;
			info.strRelateModuleName = Utf8Fix(
				SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(info.strRelateModuleDefaultName), 256);
			return 0;
		}
		// 区间内已无空闲 ID（原厂由服务端分配，分配失败按内存不足上报）。
		return ImvsSdkDefine.IMVS_EC_OUTOFMEMORY;
	}

	/// <summary>设置变量模块的值上报开关（原厂 <c>IMVS_SetVarReportState</c>）。</summary>
	public int SetVarReportState(uint moduleId, int state)
	{
		SevModule module = FindModule(moduleId);
		if (module == null)
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		if (!(module is ISevVarReportSink sink))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_PARAM_NOT_SUPPORT;
		}
		sink.SetVarReportState(state != 0);
		return 0;
	}

	/// <summary>
	/// 设置模块启用状态（原厂 <c>IMVS_EnableModule</c>：0=禁用、1=启用）。
	/// 原件由服务端保存该位、客户端据此判禁用（<c>SevModule.IsForbidden</c>，SevModule.cs:633-682）；
	/// 本产品对象图即状态本体，直接写模块的禁用位。
	/// </summary>
	public bool TrySetModuleEnableState(uint moduleId, uint enableFlag)
	{
		SevModule module = FindModule(moduleId);
		if (module == null)
		{
			return false;
		}
		module.isForbidden = enableFlag == 0;
		return true;
	}

	/// <summary>读模块启用状态（<c>IMVS_GetModuleState</c>：0=禁用、1=正常）；模块不存在返回 false。</summary>
	public bool TryGetModuleEnableState(uint moduleId, out uint enableFlag)
	{
		SevModule module = FindModule(moduleId);
		if (module == null)
		{
			enableFlag = 0u;
			return false;
		}
		enableFlag = module.isForbidden ? 0u : 1u;
		return true;
	}

	/// <summary>
	/// 批量填充模块启用状态（<c>IMVS_GetMultiModuEnableState</c>，结构 <c>IMVS_MODULE_STATE_LIST</c>）。
	/// 调用方按列表尺寸预分配缓冲；任一 ID 在对象图里不存在时整体返回 false，不虚构状态。
	/// </summary>
	public bool TryFillModuleEnableState(ImvsSdkDefine.IMVS_MODULE_ID_LIST moduleIds, IntPtr buffer)
	{
		if (buffer == IntPtr.Zero)
		{
			return false;
		}
		int count = Math.Max(moduleIds.nNum, 0);
		ImvsSdkDefine.IMVS_MODULE_STATE_LIST list = new ImvsSdkDefine.IMVS_MODULE_STATE_LIST
		{
			nNum = count,
			astModuState = new ImvsSdkDefine.IMVS_MODULE_STATE_INFO[MaxNodeCount],
			nReserved = new uint[4]
		};
		for (int i = 0; i < count && i < MaxNodeCount; i++)
		{
			SevModule module = FindModule(moduleIds.anModuleId[i]);
			if (module == null)
			{
				return false;
			}
			list.astModuState[i] = new ImvsSdkDefine.IMVS_MODULE_STATE_INFO
			{
				nModuleId = moduleIds.anModuleId[i],
				nEnable = module.isForbidden ? 0u : 1u,
				nCallback = 0u
			};
		}
		Marshal.StructureToPtr(list, buffer, false);
		return true;
	}

	/// <summary>
	/// 设置流程屏蔽位（<c>IMVS_ShieldProcess</c>：1=屏蔽、0=解除）。原厂由服务端保存该位
	/// （<c>VM.Core.Project/VM.Core/VmProcedure.cs:267</c>），本产品对象图即状态本体。
	/// 写字段而不写属性：属性 setter 会回调本入口（<c>SevProcedure.cs:259-275</c>）并再次下发。
	/// </summary>
	public bool TrySetProcedureShield(uint processId, bool shielded)
	{
		SevProcedure procedure = FindModule(processId) as SevProcedure;
		if (procedure == null)
		{
			return false;
		}
		procedure.isForbidden = shielded;
		return true;
	}

	/// <summary>读流程屏蔽位（<c>IMVS_GetProcedureShieldGlobalCtrl</c>：非 0 = 受全局屏蔽控制）。</summary>
	public bool TryGetProcedureShield(uint processId, out bool shielded)
	{
		SevProcedure procedure = FindModule(processId) as SevProcedure;
		if (procedure == null)
		{
			shielded = false;
			return false;
		}
		shielded = procedure.isForbidden;
		return true;
	}

	/// <summary>
	/// 读全部流程屏蔽状态（<c>IMVS_GetAllProcedureShieldState</c>）：1 = 所有流程都被屏蔽。
	/// 原厂 <c>VmSolution.SyncRun</c> 在返回 1 时抛 -536870115（<c>VM.Core.Project/VM.Core/VmSolution.cs:2890-2896</c>）。
	/// 服务端判据（<c>PlatformManager.dll</c> 反编译 <c>CiMVSWorkJob::GetAllProcedureShieldState</c>）：
	/// 逐个取流程屏蔽位，全部非 0 才回 <c>OK-1</c>，否则 <c>OK-0</c>；流程集合为空时直接返回
	/// <c>0xe0000316</c>（= -536870122，<c>IMVS_EC_MODULE_PROCEDURE_NOT_FOUND</c>）并记 "procedure is empty"。
	/// 故这里无流程时返回 false，不虚构「全部屏蔽」或「未屏蔽」。
	/// </summary>
	public bool TryGetAllProcedureShield(out bool allShielded)
	{
		allShielded = false;
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null)
		{
			return false;
		}
		List<SevProcedure> procedures = new List<SevProcedure>();
		foreach (KeyValuePair<uint, SevModule> pair in solution.AllModules)
		{
			if (pair.Value is SevProcedure procedure)
			{
				procedures.Add(procedure);
			}
		}
		if (procedures.Count == 0)
		{
			return false;
		}
		foreach (SevProcedure procedure in procedures)
		{
			if (!procedure.isForbidden)
			{
				return true;
			}
		}
		allShielded = true;
		return true;
	}

	/// <summary>
	/// 确认模块显示名变更（<c>IMVS_SetModuDisplayName</c>）：只校验模块存在。
	/// 显示名由 <c>SevModule.Name</c> 在本次确认后写入本地字段并迁移连线索引（与原件的客户端分工一致）。
	/// </summary>
	public bool TryConfirmModuleDisplayName(uint moduleId, string displayName)
	{
		return FindModule(moduleId) != null;
	}

	/// <summary>
	/// 读流程 NG 停止动作（<c>IMVS_GetProcRunParam</c> 标志位 4）。原厂服务端
	/// <c>CiMVSWorkJob::ControlGetRunParamByProcId</c> 读流程对象 <c>[proc+0x2a4]</c>；
	/// 本产品对象图即状态本体，字段由 <c>SevProcedure.IsProcessRunStop</c> 的 setter 写入。
	/// </summary>
	public bool TryGetProcedureStopWhenNg(uint processId, out bool stopWhenNg)
	{
		SevProcedure procedure = FindModule(processId) as SevProcedure;
		if (procedure == null)
		{
			stopWhenNg = false;
			return false;
		}
		stopWhenNg = procedure._IsProcessRunStop;
		return true;
	}

	/// <summary>写流程 NG 停止动作（<c>IMVS_SetProcRunParam</c> 标志位 4）。</summary>
	public bool TrySetProcedureStopWhenNg(uint processId, bool stopWhenNg)
	{
		SevProcedure procedure = FindModule(processId) as SevProcedure;
		if (procedure == null)
		{
			return false;
		}
		procedure._IsProcessRunStop = stopWhenNg;
		return true;
	}

	/// <summary>读流程执行等待时间（<c>IMVS_GetProcedureWaitTime</c>，命令 0x420 标志位 8）。</summary>
	public bool TryGetProcedureWaitTime(uint processId, out uint milliseconds)
	{
		SevProcedure procedure = FindModule(processId) as SevProcedure;
		if (procedure == null)
		{
			milliseconds = 0u;
			return false;
		}
		milliseconds = procedure.processWaitTime;
		return true;
	}

	/// <summary>写流程执行等待时间（<c>IMVS_SetProcedureWaitTime</c>，命令 0x41f 标志位 8）。</summary>
	public bool TrySetProcedureWaitTime(uint processId, uint milliseconds)
	{
		SevProcedure procedure = FindModule(processId) as SevProcedure;
		if (procedure == null)
		{
			return false;
		}
		procedure.processWaitTime = milliseconds;
		return true;
	}

	/// <summary>
	/// 按 ID 删流程（<c>IMVS_DeleteOneProcess</c>，命令 0x402）：服务端删自己的记录，客户端随后才移除对象。
	/// 本产品两件事共用一个对象图，所以这里把流程移出方案集合，并清一次扁平索引
	/// （<see cref="SevSolution.AllModules"/>）。<b>不能走 <see cref="FindModule"/></b>：
	/// <c>SevProcedure.DeleteSelf</c> 在通知平台之前已调 <c>RemoveFromAllModules</c> 把流程及其子模块
	/// 从扁平索引移出（<c>SevModule.cs:2596-2608</c>），此时对象还在方案集合里，只能按集合查。
	/// </summary>
	public bool TryDeleteProcedure(uint processId)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution?.Modules == null)
		{
			return false;
		}
		SevProcedure procedure = solution.Modules.OfType<SevProcedure>().FirstOrDefault(p => p.ID == processId);
		if (procedure == null)
		{
			return false;
		}
		solution.Modules.Remove(procedure);
		solution.AllModules.TryRemove(processId, out _);
		return true;
	}

	/// <summary>
	/// 确认流程 IO 表（<c>IMVS_SetProcedureIO</c>，命令 0x456）：表本体就是流程对象的
	/// <c>Inputs</c>/<c>Outputs</c>（<c>SevProcedure.SetIoParams</c> 现算现发），这里只校验目标存在。
	/// </summary>
	public bool TryConfirmProcedureIo(uint processId)
	{
		return FindModule(processId) is SevProcedure;
	}

	/// <summary>确认组模块 IO 表（<c>IMVS_SetGroupIO</c>，命令 0x416）：语义同流程 IO。</summary>
	public bool TryConfirmGroupIo(uint groupId)
	{
		return FindModule(groupId) is ISevGroup;
	}

	public IList<SevModuleIoPort> GetModuleIoPorts(uint moduleId, int ioClass)
	{
		SevModule module = FindModule(moduleId);
		if (module == null)
		{
			return null;
		}
		string moduleDir = ((ISevModule)module).ModuleDir;
		return SevModuleDeclaration.GetPorts(moduleDir, ioClass) ?? new List<SevModuleIoPort>();
	}

	public bool TryGetUIParam(uint moduleId, string key, out byte[] value)
	{
		value = null;
		SevModule module = FindModule(moduleId);
		if (module == null)
		{
			return false;
		}
		return module.UIParams.TryGetValue(key, out value);
	}

	public bool SetUIParam(uint moduleId, string key, byte[] value)
	{
		SevModule module = FindModule(moduleId);
		if (module == null)
		{
			return false;
		}
		module.UIParams[key] = value;
		SevSolution.MarkModified();
		return true;
	}

	public bool DeleteUIParam(uint moduleId, string key)
	{
		SevModule module = FindModule(moduleId);
		if (module == null)
		{
			return false;
		}
		byte[] removed;
		module.UIParams.TryRemove(key, out removed);
		SevSolution.MarkModified();
		return true;
	}

	public bool ClearUIParams(uint moduleId)
	{
		SevModule module = FindModule(moduleId);
		if (module == null)
		{
			return false;
		}
		module.UIParams.Clear();
		SevSolution.MarkModified();
		return true;
	}

	public bool TryGetAllUIParams(uint moduleId, out IList<KeyValuePair<string, byte[]>> values)
	{
		values = null;
		SevModule module = FindModule(moduleId);
		if (module == null)
		{
			return false;
		}
		List<KeyValuePair<string, byte[]>> list = new List<KeyValuePair<string, byte[]>>(module.UIParams.Count);
		foreach (KeyValuePair<string, byte[]> pair in module.UIParams)
		{
			list.Add(pair);
		}
		values = list;
		return true;
	}

	public int SetInputInt(uint moduleId, string name, int[] values)
	{
		return SetInputValue(moduleId, name, (SevIO port) =>
			values == null ? null : Array.ConvertAll(values, (int value) => (int?)value));
	}

	public int SetInputFloat(uint moduleId, string name, float[] values)
	{
		return SetInputValue(moduleId, name, (SevIO port) =>
			values == null ? null : Array.ConvertAll(values, (float value) => (float?)value));
	}

	public int SetInputString(uint moduleId, string name, string[] values)
	{
		return SetInputValue(moduleId, name, (SevIO port) =>
		{
			if (values == null)
			{
				return null;
			}
			// string 端口的值在框架内一律以 IMVS_MODULE_STRING_VALUE_EX 承载（SevIO.DisplayValue / GetValue 都按该结构取值）。
			ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[] wrapped = new ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[values.Length];
			for (int i = 0; i < values.Length; i++)
			{
				wrapped[i] = new ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX
				{
					strValue = values[i]
				};
			}
			return wrapped;
		});
	}

	public int SetInputImage(uint moduleId, string name, byte[] data)
	{
		SevModule module = FindModule(moduleId);
		if (module == null)
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		SevIO port = FindInputPort(module, name);
		if (port == null)
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_PARAM_NOT_SUPPORT;
		}
		int width;
		int height;
		int pixelFormat;
		if (!TryReadInputHeader(module, name, "Width", out width)
			|| !TryReadInputHeader(module, name, "Height", out height)
			|| !TryReadInputHeader(module, name, "PixelFormat", out pixelFormat))
		{
			// 原厂图像输入由「数据 + 宽 + 高 + 像素格式」四个端口共同描述，
			// 缺任何一个都拼不出完整图像，这里直接报错而不是塞一张残缺图。
			return ImvsSdkDefine.IMVS_EC_MODULE_PARAM_NOT_SUPPORT;
		}
		string format;
		int expectedLength;
		switch (pixelFormat)
		{
		case 17301505:
			format = "gray8";
			expectedLength = width * height;
			break;
		case 35127316:
			format = "rgb24";
			expectedLength = width * height * 3;
			break;
		case 35127329:
			format = "rgb24_p3";
			expectedLength = width * height * 3;
			break;
		default:
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (width <= 0 || height <= 0 || data == null || data.Length < expectedLength)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		ImageData image = new ImageData(width, height, data, format);
		port.Value = new object[1] { image };
		port.ExecuteCount = module.ExecuteCount;
		SevSolution.MarkModified();
		return ImvsSdkDefine.IMVS_EC_OK;
	}

	public int CopyModuleParams(uint sourceId, uint targetId, bool includeUiParams)
	{
		SevModule source = FindModule(sourceId);
		SevModule target = FindModule(targetId);
		if (source == null || target == null)
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		foreach (KeyValuePair<string, string> pair in source.ParamValues)
		{
			target.ParamValues[pair.Key] = pair.Value;
		}
		foreach (KeyValuePair<string, byte[]> pair2 in source.ParamBinary)
		{
			target.ParamBinary[pair2.Key] = pair2.Value;
		}
		if (includeUiParams)
		{
			foreach (KeyValuePair<string, byte[]> pair3 in source.UIParams)
			{
				// GUID 是模块身份（SevModule.InitBase 用它定位模块），复制过去会让两个模块共用同一身份。
				if (string.Equals(pair3.Key, "GUID", StringComparison.Ordinal))
				{
					continue;
				}
				target.UIParams[pair3.Key] = pair3.Value;
			}
		}
		SevSolution.MarkModified();
		return ImvsSdkDefine.IMVS_EC_OK;
	}

	public int ResetModuleParams(uint moduleId)
	{
		SevModule module = FindModule(moduleId);
		if (module == null)
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		// 本产品的参数默认值由工具在读取时回落（如 ParseDouble 的第二参数），参数表里只存「用户改过的值」，
		// 所以清空参数表就等于恢复默认；ROI/模型等二进制数据和界面状态不属于算法参数，保留。
		module.ParamValues.Clear();
		SevSolution.MarkModified();
		return ImvsSdkDefine.IMVS_EC_OK;
	}

	/// <summary>
	/// 写输入端口：目标模块存在、端口存在才写，写入后把端口执行次数对齐到模块当前次数。
	/// 原厂由服务端保存输入值，本产品端口自身就是唯一存放处，次数不对齐会让读取侧按「过期值」丢弃。
	/// </summary>
	private int SetInputValue(uint moduleId, string name, Func<SevIO, IEnumerable> build)
	{
		SevModule module = FindModule(moduleId);
		if (module == null)
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		SevIO port = FindInputPort(module, name);
		if (port == null)
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_PARAM_NOT_SUPPORT;
		}
		IEnumerable value = build(port);
		if (value == null)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		port.Value = value;
		port.ExecuteCount = module.ExecuteCount;
		SevSolution.MarkModified();
		return ImvsSdkDefine.IMVS_EC_OK;
	}

	/// <summary>
	/// 在模块的输入端口树里按名找叶子端口。组/流程级参数在客户端会包成 <c>%名%</c>
	/// （<c>CModuleParamBase</c> 对 10000-10999、21000-21999、101000-105999 段加壳），
	/// 对象图里两种写法都可能出现，因此先按原名找，再按去壳名找。
	/// </summary>
	private static SevIO FindInputPort(SevModule module, string name)
	{
		if (module?.Inputs == null || string.IsNullOrEmpty(name))
		{
			return null;
		}
		SevIO port = module.Inputs.GetLeafIO(name);
		if (port != null)
		{
			return port;
		}
		string bare = name.Trim('%');
		return bare == name ? null : module.Inputs.GetLeafIO(bare);
	}

	/// <summary>读图像输入端口的尺寸/像素格式子端口（如 InMask → InMaskWidth）。</summary>
	private static bool TryReadInputHeader(SevModule module, string imageName, string suffix, out int value)
	{
		value = 0;
		SevIO port = FindInputHeaderPort(module, imageName, suffix);
		if (port == null)
		{
			return false;
		}
		Array array = port.Value as Array;
		if (array == null || array.Length == 0)
		{
			return false;
		}
		object first = array.GetValue(0);
		if (first == null)
		{
			return false;
		}
		value = Convert.ToInt32(first);
		return true;
	}

	private static SevIO FindInputHeaderPort(SevModule module, string imageName, string suffix)
	{
		SevIO port = FindInputPort(module, imageName + suffix);
		if (port != null)
		{
			return port;
		}
		string bare = imageName.Trim('%');
		return bare == imageName ? null : FindInputPort(module, bare + suffix);
	}

	public bool TryGetParamValue(uint moduleId, string key, out string value)
	{
		value = null;
		SevModule module = FindModule(moduleId);
		if (module == null)
		{
			return false;
		}
		return module.ParamValues.TryGetValue(key, out value);
	}

	public bool SetParamValue(uint moduleId, string key, string value)
	{
		SevModule module = FindModule(moduleId);
		if (module == null)
		{
			return false;
		}
		module.ParamValues[key] = value;
		SevSolution.MarkModified();
		// 落库后通知模块：原厂由服务端解释参数写入的业务含义（如图像源 AddImage 回写图片列表）。
		module.NotifyParamChanged(key, value);
		return true;
	}

	public bool TryGetBinaryParam(uint moduleId, string key, out byte[] value)
	{
		value = null;
		SevModule module = FindModule(moduleId);
		if (module == null)
		{
			return false;
		}
		return module.ParamBinary.TryGetValue(key, out value);
	}

	public bool SetBinaryParam(uint moduleId, string key, byte[] value)
	{
		SevModule module = FindModule(moduleId);
		if (module == null)
		{
			return false;
		}
		module.ParamBinary[key] = value;
		SevSolution.MarkModified();
		// 与字符串通道对称：落库后通知模块解释二进制写入的业务含义（如全局变量模块的 AddVar/ModifyVar）。
		module.NotifyBinaryParamChanged(key, value);
		return true;
	}

	public bool TryExecuteProcedure(uint processId, out bool isNormal, out uint executeCount)
	{
		return SevExecutionEngine.ExecuteProcedure(processId, out isNormal, out executeCount);
	}

	public bool TryExecuteModule(uint moduleId)
	{
		return SevExecutionEngine.ExecuteSingleModule(moduleId);
	}

	public bool TryExecuteSolutionOnce(out bool isNormal)
	{
		return SevExecutionEngine.ExecuteSolutionOnce(out isNormal);
	}

	public bool TryStartProcedureContinuous(uint processId)
	{
		return SevContinuousRunner.Start(processId);
	}

	public bool TryStopProcedureContinuous(uint processId, uint waitMilliseconds)
	{
		return SevContinuousRunner.Stop(processId, waitMilliseconds);
	}

	public bool TrySetProcedureContinuousInterval(uint processId, uint milliseconds)
	{
		return SevContinuousRunner.SetInterval(processId, milliseconds);
	}

	public bool TryGetProcedureContinuousInterval(uint processId, out uint milliseconds)
	{
		return SevContinuousRunner.GetInterval(processId, out milliseconds);
	}

	public bool TryStartSolutionContinuous()
	{
		return SevContinuousRunner.StartAll();
	}

	public bool TryStopSolutionContinuous(uint waitMilliseconds)
	{
		return SevContinuousRunner.StopAll(waitMilliseconds);
	}

	public bool TrySetSolutionContinuousInterval(uint milliseconds)
	{
		return SevContinuousRunner.SetSolutionInterval(milliseconds);
	}

	/// <summary>
	/// 方案自动保存开关。原厂该状态存在服务端（设置页 SaveSolTimerEnable 经
	/// IMVS_Get/SetAutoSaveSolState 读写），本产品没有服务端，改为存在方案对象图上：
	/// 同一次运行内读写一致，设置页重新打开能读回。
	/// </summary>
	public bool TryGetAutoSaveSolState(out uint state)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution == null)
		{
			state = 0u;
			return false;
		}
		state = solution.AutoSaveSolState;
		return true;
	}

	public bool TrySetAutoSaveSolState(uint state)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution == null)
		{
			return false;
		}
		solution.AutoSaveSolState = state;
		return true;
	}

	/// <summary>
	/// 服务端全局配置项。原厂由服务端按 name/value 保存（例如 MVDWarmupGpuEnable），
	/// 本产品没有服务端，改存本机配置（ConfigurationHelper），读写与重启后取值一致。
	/// </summary>
	public bool TryGetGlobalConfig(uint moduleId, string name, out string value)
	{
		value = ConfigurationHelper.GetConfig(GlobalConfigKey(moduleId, name));
		return true;
	}

	public bool TrySetGlobalConfig(uint moduleId, string name, string value)
	{
		ConfigurationHelper.SaveConfig(GlobalConfigKey(moduleId, name), value ?? string.Empty);
		return true;
	}

	/// <summary>「保存图像大文件」开关与路径，原厂由服务端保存，本产品存本机配置。</summary>
	public bool TryGetSaveImageModuBigFile(uint moduleId, out string path, out bool enable)
	{
		path = ConfigurationHelper.GetConfig(SaveImageBigFilePathKey) ?? string.Empty;
		string flag = ConfigurationHelper.GetConfig(SaveImageBigFileEnableKey);
		enable = bool.TryParse(flag, out bool parsed) && parsed;
		return true;
	}

	public bool TrySetSaveImageModuBigFile(uint moduleId, string path, bool enable)
	{
		ConfigurationHelper.SaveConfig(SaveImageBigFilePathKey, path ?? string.Empty);
		ConfigurationHelper.SaveConfig(SaveImageBigFileEnableKey, enable ? "true" : "false");
		return true;
	}

	private const string SaveImageBigFilePathKey = "SaveImageModuBigFile.Path";

	private const string SaveImageBigFileEnableKey = "SaveImageModuBigFile.Enable";

	/// <summary>方案修改标记：内核在参数写入与模块增删处置位，保存/加载时清零。</summary>
	public bool TryGetSolModify(out uint state)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution == null)
		{
			state = 0u;
			return false;
		}
		state = solution.IsModified ? 1u : 0u;
		return true;
	}

	/// <summary>写方案修改标记：与读取共用 SevSolution.IsModified，保证两端口径一致。</summary>
	public bool SetSolModify(uint state)
	{
		if (SevSolution.Instance == null)
		{
			return false;
		}
		if (state == 0)
		{
			SevSolution.ClearModified();
		}
		else
		{
			SevSolution.MarkModified();
		}
		return true;
	}

	/// <summary>导出流程（含子模块）到方案容器格式；原厂由服务端按流程切包，本产品导出子集。</summary>
	public bool TryExportProcess(uint processId, string path)
	{
		SevModule module = FindModule(processId);
		if (module == null || string.IsNullOrEmpty(path))
		{
			return false;
		}
		SevSolutionFileStore.SaveSubset(new[] { module }, path);
		return true;
	}

	/// <summary>导出组模块（含子模块）。</summary>
	public bool TryExportGroupModule(uint groupId, string path)
	{
		SevModule module = FindModule(groupId);
		if (module == null || string.IsNullOrEmpty(path))
		{
			return false;
		}
		SevSolutionFileStore.SaveSubset(new[] { module }, path);
		return true;
	}

	/// <summary>流程可重入（运行策略页）。原厂存在服务端，本产品挂在方案对象图上。</summary>
	public bool TryGetProcedureReentrant(out bool enable, out uint num)
	{		SevSolution solution = SevSolution.Instance;
		if (solution == null)
		{
			enable = false;
			num = 0u;
			return false;
		}
		enable = solution.ProcedureReentrantEnable;
		num = solution.ProcedureReentrantNum;
		return true;
	}

	public bool TrySetProcedureReentrant(bool enable, uint num)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution == null)
		{
			return false;
		}
		solution.ProcedureReentrantEnable = enable;
		solution.ProcedureReentrantNum = num;
		return true;
	}

	/// <summary>流程运行策略（运行策略页）。原厂存在服务端，本产品挂在方案对象图上。</summary>
	public bool TryGetProcedureRunPolicy(out ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY policy)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution == null)
		{
			policy = default(ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY);
			return false;
		}
		policy = solution.ProcedureRunPolicy;
		return true;
	}

	public bool TrySetProcedureRunPolicy(ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY policy)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution == null)
		{
			return false;
		}
		solution.ProcedureRunPolicy = policy;
		return true;
	}

	/// <summary>模块结果缓存开关与数量（运行策略页）。原厂存在服务端，本产品挂在方案对象图上。</summary>
	public bool TryGetModuleResultBuffer(out bool enable, out uint num)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution == null)
		{
			enable = false;
			num = 0u;
			return false;
		}
		enable = solution.ModuleResultBufferEnable;
		num = solution.ModuleResultBufferNum;
		return true;
	}

	/// <summary>方案写入：委托 SevSolutionFileStore（ZIP + solution.json）。</summary>
	public bool TrySaveSolution(string path, string password)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution == null || string.IsNullOrEmpty(path))
		{
			return false;
		}
		SevSolutionFileStore.Save(solution, path);
		return true;
	}

	/// <summary>方案读取：委托 SevSolutionFileStore 重建对象图。</summary>
	public bool TryLoadSolution(string path, string password)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution == null || string.IsNullOrEmpty(path))
		{
			return false;
		}
		bool flag = SevSolutionFileStore.Load(solution, path);
		if (flag)
		{
			// 方案路径/密码由宿主在加载回调里按原有流程写回，这里只重置修改标记。
			SevSolution.ClearModified();
		}
		return flag;
	}

	/// <summary>方案校验：容器可读即视为有效；本产品方案文件不带密码。</summary>
	public bool TryValidateSolution(string path, out bool hasPassword, out bool validFormat)
	{
		hasPassword = false;
		validFormat = SevSolutionFileStore.Validate(path);
		return validFormat;
	}

	public bool TrySetModuleResultBuffer(bool enable, uint num)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution == null)
		{
			return false;
		}
		solution.ModuleResultBufferEnable = enable;
		solution.ModuleResultBufferNum = num;
		return true;
	}

	/// <summary>
	/// 对象数量上限。原厂按授权狗给出；本产品不接狗，取内核对象图容量：
	/// 模块上限即 SevSolution.MaxModuleCount，流程上限与 SDK 流程列表容量一致（1000）。
	/// </summary>
	public bool TryGetObjectLimits(out uint maxProcessNum, out uint maxModuleNum)
	{
		maxProcessNum = 1000u;
		maxModuleNum = (uint)SevSolution.MaxModuleCount;
		return true;
	}

	public bool TrySetMaxModuleNum(uint maxModuleNum)
	{
		SevSolution.MaxModuleCount = (int)maxModuleNum;
		return true;
	}

	private static string GlobalConfigKey(uint moduleId, string name)
	{
		return $"GlobalConfig.{moduleId}.{name}";
	}

	private static SevModule FindModule(uint id)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution == null)
		{
			return null;
		}
		if (((ISevModule)solution).ID == id)
		{
			return solution;
		}
		SevModule module;
		if (solution.AllModules != null && solution.AllModules.TryGetValue(id, out module))
		{
			return module;
		}
		return null;
	}

	private static SevModuleSet FindModuleSet(uint id)	{
		SevSolution solution = SevSolution.Instance;
		if (solution == null)
		{
			return null;
		}
		if (((ISevModule)solution).ID == id)
		{
			return solution;
		}
		SevModule module;
		if (solution.AllModules.TryGetValue(id, out module))
		{
			return module as SevModuleSet;
		}
		return null;
	}

	private static List<ISevModule> ChildrenOf(SevModuleSet set)
	{
		// 注意：不能用 IChildren.Children —— 它是懒加载入口，取子节点会触发 LoadModules，
		// 而 LoadModules 又回头查本后端的节点树，形成递归。这里改读扁平索引，按 Parent 归属过滤。
		List<ISevModule> result = new List<ISevModule>();
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null)
		{
			return result;
		}
		foreach (KeyValuePair<uint, SevModule> pair in solution.AllModules)
		{
			SevModule module = pair.Value;
			if (module != null && object.ReferenceEquals(module.Parent, set))
			{
				result.Add(module);
			}
		}
		result.Sort((ISevModule left, ISevModule right) => left.ID.CompareTo(right.ID));
		return result;
	}

	/// <summary>全局模块判定：模块类型 3–7（通信 / 队列 / 变量 / 相机 / 光源）。</summary>
	private static bool IsGlobalModule(SevModule module)
	{
		if (module == null)
		{
			return false;
		}
		uint type = ((ISevModule)module).ModuleType;
		return type >= (uint)ImvsSdkDefine.IMVS_MODULE_TYPE.IMVS_ENUM_MODULE_TYPE_GLOBAL_COMMUNICATION
			&& type <= (uint)ImvsSdkDefine.IMVS_MODULE_TYPE.IMVS_ENUM_MODULE_TYPE_GLOBAL_LIGHT;
	}

	/// <summary>容器的关联模块：按模块类型（局部变量 25 / 流程通信 26）在直属子模块里找。</summary>
	private static SevModule FindRelateModule(SevModuleSet set, int relateModuleType)
	{
		if (relateModuleType != ImvsSdkDefine.MODULE_TYPE_LOCAL_VARIABLE
			&& relateModuleType != ImvsSdkDefine.MODULE_TYPE_PROCEDURE_COMMUNICAT)
		{
			return null;
		}
		foreach (SevModule child in ChildrenOf(set))
		{
			if (((ISevModule)child).ModuleType == (uint)relateModuleType)
			{
				return child;
			}
		}
		return null;
	}

	private static ImvsSdkDefine.IMVS_MODULE_INFO MakeModuleInfo(ISevModule module)	{
		SevModule sevModule = module as SevModule;
		return new ImvsSdkDefine.IMVS_MODULE_INFO
		{
			nNodeID = module.ID,
			strDisplayName = Utf8Fix(module.Name, 256),
			strModuleName = Utf8Fix(sevModule?.StrModuleName ?? module.ModuleTypeName ?? string.Empty, 64),
			nIsFatherLoop = 0u,
			nAlgorithmInitResult = 0u,
			nProcessID = sevModule?.Root?.ID ?? 0u,
			nModuleType = module.ModuleType,
			strModuleGUID = Utf8Fix(string.Empty, 256),
			nReserved = new uint[4]
		};
	}

	private static byte[] Utf8Fix(string value, int size)
	{
		byte[] buffer = new byte[size];
		if (string.IsNullOrEmpty(value))
		{
			return buffer;
		}
		byte[] bytes = System.Text.Encoding.UTF8.GetBytes(value);
		Array.Copy(bytes, buffer, Math.Min(bytes.Length, size - 1));
		return buffer;
	}
}
