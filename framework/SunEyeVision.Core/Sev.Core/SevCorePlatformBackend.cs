using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using SunEyeVision.Controls.Interface;
using SunEyeVision.GateWay.Server;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility;
using SunEyeVision.ModuleFrame;

namespace SunEyeVision.Core;

/// <summary>
/// 平台查询的本地对象图实现。
///
/// 原厂这些查询由原生平台回答；本产品不跑原生服务端，改为直接读 <see cref="SevSolution"/> 对象图：
/// 流程下的模块列表、对象的第一层节点树都来自内存中的模块树，空流程就是 0 项。
/// 只有在对象图里找不到目标对象时才返回 false（由 seam 显式报错），不伪造数据。
/// </summary>
/// <summary>
/// 全局变量值上报开关的接收方。原厂由服务端广播上报状态，本产品没有服务端，
/// 状态挂在模块自身，seam 经本接口下发。
/// </summary>
public interface ISevVarReportSink
{
	/// <summary>打开/关闭值上报。</summary>
	void SetVarReportState(bool enabled);
}

public sealed class SevCorePlatformBackend : ISevPlatformHostBackend
{
	private const int MaxNodeCount = 2064;

	/// <summary>流程列表容量（原厂 IMVS_PROCESS_INFO_LIST.astProcessInfo 固定 1000）。</summary>
	private const int MaxProcessCount = 1000;

	public bool TryFillModuleList(uint processId, IntPtr buffer)
	{
		if (buffer == IntPtr.Zero)
		{
			return false;
		}
		List<SevEngineModule> children = EngineChildren(processId);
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

	/// <summary>全部模块（原厂 IMVS_GetAllModuleList）：流程、组、工具节点都在对象图索引里。</summary>
	public bool TryFillAllModuleList(IntPtr buffer)
	{
		if (buffer == IntPtr.Zero)
		{
			return false;
		}
		List<SevEngineModule> modules = new List<SevEngineModule>(SevEngineWorld.Instance.Modules.Values);
		return FillModuleInfoList(modules, buffer);
	}

	/// <summary>
	/// 按模块类型过滤（原厂 IMVS_GetModuleListByType）。
	///
	/// 契约结构必须是 <c>IMVS_MODULE_BASIC_INFO_LIST</c>（每项 <c>IMVS_MODULE_BASIC_INFO</c>，
	/// 4+256+64+16*4 = 388 字节），不是 <c>IMVS_MODULE_INFO_LIST</c>（每项 612 字节）：
	/// 调用方 <c>GlobalModuleManager.GetModuleListByType</c> 按 388 字节/项分配缓冲（原厂同名实现一致），
	/// 按 612 字节/项写回会越过缓冲约 450KB，堆被踩坏后在下一次编组时崩溃
	/// （实测 coreclr 0xc0000005 / exit 0x80131506，通信页点加号复现）。
	/// </summary>
	public bool TryFillModuleListByType(uint moduleType, IntPtr buffer)
	{
		SevSolution solution = SevSolution.Instance;
		if (buffer == IntPtr.Zero || solution?.AllModules == null)
		{
			return false;
		}
		List<ISevModule> modules = new List<ISevModule>();
		foreach (SevModule item in solution.AllModules.Values)
		{
			ISevModule module = item;
			if (module != null && module.ModuleType == moduleType)
			{
				modules.Add(module);
			}
		}
		ImvsSdkDefine.IMVS_MODULE_BASIC_INFO_LIST list = new ImvsSdkDefine.IMVS_MODULE_BASIC_INFO_LIST
		{
			nNum = (uint)Math.Min(modules.Count, MaxNodeCount),
			astModuleInfo = new ImvsSdkDefine.IMVS_MODULE_BASIC_INFO[MaxNodeCount],
			nReserved = new uint[4]
		};
		int count = (int)list.nNum;
		for (int i = 0; i < count; i++)
		{
			ISevModule module = modules[i];
			SevModule sevModule = (SevModule)module;
			list.astModuleInfo[i] = new ImvsSdkDefine.IMVS_MODULE_BASIC_INFO
			{
				nModuleID = module.ID,
				strDisplayName = StringUtil.UTF8GetFixLenBytes(sevModule.Name ?? string.Empty, 256),
				strModuleName = StringUtil.UTF8GetFixLenBytes(sevModule.StrModuleName ?? string.Empty, 64),
				nReserved = new uint[16]
			};
		}
		Marshal.StructureToPtr(list, buffer, false);
		return true;
	}

	/// <summary>按模块 ID 填启用状态（原厂 IMVS_GetMultiModuEnableState / GetMultiObjectLoadState）。</summary>
	public bool TryFillModuleStateList(uint[] moduleIds, IntPtr buffer)
	{
		SevSolution solution = SevSolution.Instance;
		if (buffer == IntPtr.Zero || moduleIds == null || solution?.AllModules == null)
		{
			return false;
		}
		int count = Math.Min(moduleIds.Length, MaxNodeCount);
		ImvsSdkDefine.IMVS_MODULE_STATE_LIST list = new ImvsSdkDefine.IMVS_MODULE_STATE_LIST
		{
			nNum = count,
			astModuState = new ImvsSdkDefine.IMVS_MODULE_STATE_INFO[MaxNodeCount],
			nReserved = new uint[4]
		};
		for (int i = 0; i < count; i++)
		{
			uint enable = 1u;
			if (solution.AllModules.TryGetValue(moduleIds[i], out SevModule module) && module != null && module.IsForbidden)
			{
				enable = 0u;
			}
			list.astModuState[i] = new ImvsSdkDefine.IMVS_MODULE_STATE_INFO
			{
				nModuleId = moduleIds[i],
				nEnable = enable,
				nCallback = 0u
			};
		}
		Marshal.StructureToPtr(list, buffer, false);
		return true;
	}

	private static bool FillModuleInfoList(List<SevEngineModule> modules, IntPtr buffer)
	{
		ImvsSdkDefine.IMVS_MODULE_INFO_LIST list = new ImvsSdkDefine.IMVS_MODULE_INFO_LIST
		{
			nNum = (uint)modules.Count,
			astModuleInfo = new ImvsSdkDefine.IMVS_MODULE_INFO[MaxNodeCount],
			nReserved = new uint[4]
		};
		int count = Math.Min(modules.Count, MaxNodeCount);
		for (int i = 0; i < count; i++)
		{
			list.astModuleInfo[i] = MakeModuleInfo(modules[i]);
		}
		Marshal.StructureToPtr(list, buffer, false);
		return true;
	}

	private static bool FillModuleInfoList(List<ISevModule> modules, IntPtr buffer)
	{
		int count = Math.Min(modules.Count, MaxNodeCount);
		ImvsSdkDefine.IMVS_MODULE_INFO_LIST list = new ImvsSdkDefine.IMVS_MODULE_INFO_LIST
		{
			nNum = (uint)count,
			astModuleInfo = new ImvsSdkDefine.IMVS_MODULE_INFO[MaxNodeCount],
			nReserved = new uint[4]
		};
		for (int i = 0; i < count; i++)
		{
			list.astModuleInfo[i] = MakeModuleInfo(modules[i]);
		}
		Marshal.StructureToPtr(list, buffer, false);
		return true;
	}

	/// <summary>可执行流程列表（原厂 IMVS_GetAllExecutableProcedure）：未被屏蔽的流程。</summary>
	/// <summary>按端口名写模块输入值（原厂 IMVS_SetInputInt / SetInputFloat / SetInputString）。</summary>
	public bool SetModuleInputValues(uint moduleId, string name, object[] values)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null || string.IsNullOrEmpty(name))
		{
			return false;
		}
		if (!solution.AllModules.TryGetValue(moduleId, out SevModule module) || module?.Inputs == null)
		{
			return false;
		}
		SevIO io = module.Inputs[name];
		if (io == null)
		{
			return false;
		}
		io.Value = values;
		return true;
	}

	/// <summary>用像素块替换图像端口像素（原厂 IMVS_SetInputImage），宽高与格式沿用端口已有图像。</summary>
	public bool SetModuleInputPixels(uint moduleId, string name, byte[] pixels)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null || string.IsNullOrEmpty(name) || pixels == null)
		{
			return false;
		}
		if (!solution.AllModules.TryGetValue(moduleId, out SevModule module) || module?.Inputs == null)
		{
			return false;
		}
		SevIO io = module.Inputs[name];
		if (io?.Value is not System.Collections.IEnumerable enumerable)
		{
			return false;
		}
		foreach (object item in enumerable)
		{
			if (item is SunEyeVision.Data.ImageData image)
			{
				if (image.ImageBuffer == null || image.ImageBuffer.Length != pixels.Length)
				{
					return false;
				}
				image.ImageBuffer = pixels;
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// 用完整图像数据替换模块的第一个图像输入端口（原厂 <c>IMVS_PF_SetImageData</c> 的二进制分支）。
	/// 原厂 PF 结构只给模块 ID、宽高、格式与像素块，没有端口名，含义是「喂给该模块的图像输入」；
	/// 因此按类型取第一个 IMAGE 输入端口，不像 <see cref="SetModuleInputPixels"/> 那样要求端口名。
	/// </summary>
	public bool SetModuleInputImage(uint moduleId, int width, int height, uint protocolCode, byte[] pixels)
	{
		if (width <= 0 || height <= 0 || pixels == null || pixels.Length == 0)
		{
			return false;
		}
		SevIO io = FindImageInput(moduleId);
		if (io == null)
		{
			return false;
		}
		// 协议码见 ImageData.GetPixelFormatByProtocol：17301505=Mono8、35127316/35127329=RGB。
		string format = (protocolCode == 35127316u || protocolCode == 35127329u) ? "rgb24" : "gray8";
		if (pixels.Length != width * height * (format == "rgb24" ? 3 : 1))
		{
			// 宽高与像素块对不上时直接失败，不裁剪、不填充（rule-008 报错优先）。
			return false;
		}
		io.Value = new SunEyeVision.Data.ImageData[]
		{
			new SunEyeVision.Data.ImageData(width, height, pixels, format)
		};
		return true;
	}

	/// <summary>按图像文件替换模块的第一个图像输入端口（原厂 <c>IMVS_PF_SetImageData</c> 的路径分支）。</summary>
	public bool SetModuleInputImageFromFile(uint moduleId, string path)
	{
		if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path))
		{
			return false;
		}
		SunEyeVision.Data.ImageData image = SunEyeVision.Data.ImageData.GetImageDataFromFile(path);
		if (image?.ImageBuffer == null || image.Width <= 0 || image.Height <= 0)
		{
			return false;
		}
		return SetModuleInputImage(moduleId, image.Width, image.Height, image.DetailedPixelFormat, image.ImageBuffer);
	}

	/// <summary>取模块的第一个 IMAGE 输入端口（顶层端口，不是可枚举的叶子）。</summary>
	private static SevIO FindImageInput(uint moduleId)
	{
		SevModule module = FindModule(moduleId);
		if (module?.Inputs == null)
		{
			return null;
		}
		foreach (SevIO io in module.Inputs)
		{
			if (io != null && string.Equals(io.TypeName, "IMAGE", StringComparison.Ordinal))
			{
				return io;
			}
		}
		return null;
	}

	/// <summary>
	/// 按全名取模块 ID（原厂 <c>IMVS_PF_GetModuleIDByFullName</c>）。
	/// 全名口径：流程显示名.模块显示名；独立组按组名.模块名。找不到返回 false。
	/// </summary>
	public bool TryGetModuleIdByFullName(string fullName, bool independentGroup, out uint moduleId)
	{
		moduleId = 0u;
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null || string.IsNullOrEmpty(fullName))
		{
			return false;
		}
		foreach (SevModule module in solution.AllModules.Values)
		{
			if (module == null || string.Equals(module.StrModuleName, "ProcedureModule", StringComparison.Ordinal))
			{
				continue;
			}
			string name = string.IsNullOrEmpty(module.StrModuleName) ? module.Name : module.StrModuleName;
			if (string.IsNullOrEmpty(name))
			{
				continue;
			}
			if (independentGroup)
			{
				// 独立组的全名不带流程前缀，只有「组名.模块名」。
				if (string.Equals(name, fullName, StringComparison.Ordinal))
				{
					moduleId = module.ID;
					return true;
				}
				continue;
			}
			SevModule parent = module.Parent as SevModule;
			string parentName = parent == null
				? null
				: (string.IsNullOrEmpty(parent.StrModuleName) ? parent.Name : parent.StrModuleName);
			if (string.IsNullOrEmpty(parentName))
			{
				continue;
			}
			if (string.Equals(parentName + "." + name, fullName, StringComparison.Ordinal))
			{
				moduleId = module.ID;
				return true;
			}
		}
		return false;
	}

	/// <summary>文件后缀校验开关（原厂 <c>IMVS_PF_SetFileSuffixVerify</c>）。</summary>
	public bool TrySetFileSuffixVerify(bool enable, out bool current)
	{
		SevPlatformStateStore.SetFileSuffixVerify(enable);
		current = SevPlatformStateStore.GetFileSuffixVerify();
		return true;
	}

	/// <summary>流程的直属模块 ID 列表（原厂 IMVS_GetFirstLayerModuleConnect / Subscribe 的范围）。</summary>
	public uint[] GetFirstLayerModuleIds(uint processId)
	{
		List<SevEngineModule> children = EngineChildren(processId);
		uint[] ids = new uint[children.Count];
		for (int i = 0; i < children.Count; i++)
		{
			ids[i] = children[i].Id;
		}
		return ids;
	}

	/// <summary>方案内全部流程 ID（原厂 IMVS_ExecuteOnce / IMVS_ContinousRunStart 的作用范围）。</summary>
	public uint[] GetProcedureIds()
	{
		List<uint> ids = new List<uint>();
		foreach (SevEngineModule module in SevEngineWorld.Instance.Modules.Values)
		{
			if (module.ModuleType == 1u)
			{
				ids.Add(module.Id);
			}
		}
		ids.Sort();
		return ids.ToArray();
	}

	/// <summary>流程执行等待时间（毫秒，原厂 IMVS_GetProcedureWaitTime）。</summary>
	public bool TryGetProcedureWaitTime(uint processId, out uint waitTime)
	{
		waitTime = 0u;
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null || !solution.AllModules.TryGetValue(processId, out SevModule module))
		{
			return false;
		}
		if (module is not SevProcedure procedure)
		{
			return false;
		}
		waitTime = procedure.ProcessWaitTime;
		return true;
	}

	/// <summary>流程执行等待时间（毫秒，原厂 IMVS_SetProcedureWaitTime）。超上限按上限存，不静默截断到 0。</summary>
	public bool TrySetProcedureWaitTime(uint processId, uint waitTime)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null || !solution.AllModules.TryGetValue(processId, out SevModule module))
		{
			return false;
		}
		if (module is not SevProcedure procedure)
		{
			return false;
		}
		procedure.ProcessWaitTime = Math.Min(waitTime, SevProcedure.MaxProcessWaitTime);
		return true;
	}

	/// <summary>流程 NG 停止动作（原厂 IMVS_GetProcRunParam：1 = 停止、0 = 继续）。</summary>
	public bool TryGetProcStopOnNg(uint processId, out uint stopAction)
	{
		stopAction = 0u;
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null || !solution.AllModules.TryGetValue(processId, out SevModule module))
		{
			return false;
		}
		if (module is not SevProcedure procedure)
		{
			return false;
		}
		stopAction = procedure.StopOnNgValue ? 1u : 0u;
		return true;
	}

	/// <summary>流程 NG 停止动作（原厂 IMVS_SetProcRunParam：非 0 视为停止）。</summary>
	public bool TrySetProcStopOnNg(uint processId, uint stopAction)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null || !solution.AllModules.TryGetValue(processId, out SevModule module))
		{
			return false;
		}
		if (module is not SevProcedure procedure)
		{
			return false;
		}
		procedure.StopOnNgValue = stopAction != 0u;
		return true;
	}

	/// <summary>某对象的全部界面参数（原厂 IMVS_GetUIParamValueByObject）。</summary>
	public IList<KeyValuePair<string, byte[]>> GetUiParams(uint objectId)
	{
		// 原厂这是服务端按对象 ID 查自己的界面参数表（IMVS_FuzzyQueryUIParamValue 的服务端实现）。
		// 本方等价物是引擎世界的 UiParameters；不能走客户端 AllModules——界面投影是懒加载建的，
		// LoadConnections 查询时客户端索引可能还没有该模块，会返回空、连线建不出来。
		SevEngineModule engine = SevEngineWorld.Instance.Get(objectId);
		if (engine == null)
		{
			return null;
		}
		List<KeyValuePair<string, byte[]>> list = new List<KeyValuePair<string, byte[]>>();
		foreach (KeyValuePair<string, byte[]> pair in engine.UiParameters)
		{
			list.Add(pair);
		}
		return list;
	}

	/// <summary>设置模块「失败时保留上次结果」（原厂 IMVS_KeepModuleLastResult）。</summary>
	public bool TrySetKeepLastResult(uint moduleId, bool keepLast)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null || !solution.AllModules.TryGetValue(moduleId, out SevModule module) || module == null)
		{
			return false;
		}
		module.KeepLastResult = keepLast;
		return true;
	}

	/// <summary>登记动态参数（原厂 IMVS_AddDynamicParam）。</summary>
	public bool TryAddDynamicParam(uint objectId, string name)
	{
		return SevDynamicParamStore.Add(objectId, name);
	}

	/// <summary>动态参数改名（原厂 IMVS_ModifyDynamicParam）。</summary>
	public bool TryModifyDynamicParam(uint objectId, string oldName, string newName)
	{
		return SevDynamicParamStore.Modify(objectId, oldName, newName);
	}

	/// <summary>删除动态参数登记（原厂 IMVS_DeleteDynamicParam）。</summary>
	public bool TryDeleteDynamicParam(uint objectId, string name)
	{
		return SevDynamicParamStore.Delete(objectId, name);
	}

	/// <summary>列出对象的动态参数名（原厂 IMVS_GetAllDynamicParam）。</summary>
	public bool TryGetAllDynamicParam(uint objectId, out string[] names)
	{
		names = SevDynamicParamStore.GetAll(objectId);
		return true;
	}

	/// <summary>登记动态参数来源关系（原厂 IMVS_AddDynamicParamRelation）。</summary>
	public bool TryAddDynamicParamRelation(uint destId, string destName, uint sourceId, string sourceName)
	{
		return SevDynamicParamStore.AddRelation(destId, destName, sourceId, sourceName);
	}

	/// <summary>删除动态参数来源关系（原厂 IMVS_DeleteDynamicParamRelation）。</summary>
	public bool TryDeleteDynamicParamRelation(uint destId, string destName, uint sourceId, string sourceName)
	{
		return SevDynamicParamStore.DeleteRelation(destId, destName, sourceId, sourceName);
	}

	/// <summary>查目标参数的来源列表（原厂 IMVS_GetDynamicParamRelationByKey）。</summary>
	public bool TryGetDynamicParamRelations(uint objectId, string name, out IList<KeyValuePair<uint, string>> sources)
	{
		IList<SevDynamicParamStore.Relation> relations = SevDynamicParamStore.GetRelations(objectId, name);
		List<KeyValuePair<uint, string>> list = new List<KeyValuePair<uint, string>>(relations.Count);
		foreach (SevDynamicParamStore.Relation relation in relations)
		{
			list.Add(new KeyValuePair<uint, string>(relation.SourceId, relation.SourceName));
		}
		sources = list;
		return true;
	}

	/// <summary>登记组的自定义 IO 声明（原厂 IMVS_SetGroupIO）。</summary>
	public bool TrySetGroupIo(uint groupId, string[] inputNames, string[] outputNames)
	{
		if (groupId == 0u)
		{
			return false;
		}
		SevPlatformStateStore.SetGroupIo(groupId, inputNames, outputNames);
		return true;
	}

	/// <summary>复制模块参数（原厂 IMVS_CopyModuleParam / CopyModuleAlgParam）。</summary>
	public bool TryCopyModuleParams(uint sourceId, uint destId, bool algorithmOnly)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null || sourceId == destId)
		{
			return false;
		}
		if (!solution.AllModules.TryGetValue(sourceId, out SevModule source) || source == null)
		{
			return false;
		}
		if (!solution.AllModules.TryGetValue(destId, out SevModule dest) || dest == null)
		{
			return false;
		}
		foreach (KeyValuePair<string, string> pair in source.ParamValues)
		{
			dest.ParamValues[pair.Key] = pair.Value;
		}
		if (!algorithmOnly)
		{
			foreach (KeyValuePair<string, byte[]> pair in source.ParamBinary)
			{
				dest.ParamBinary[pair.Key] = pair.Value == null ? null : (byte[])pair.Value.Clone();
			}
			foreach (KeyValuePair<string, byte[]> pair in source.UIParams)
			{
				dest.UIParams[pair.Key] = pair.Value == null ? null : (byte[])pair.Value.Clone();
			}
		}
		SevSolution.MarkModified();
		return true;
	}

	/// <summary>把一组模块序列化成字节流（原厂 IMVS_ExportMultiModuleData / GetModuleExportData）。</summary>
	public bool TryExportModulesToBytes(uint[] moduleIds, out byte[] payload)
	{
		payload = null;
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null || moduleIds == null || moduleIds.Length == 0)
		{
			return false;
		}
		List<SevModule> modules = new List<SevModule>(moduleIds.Length);
		foreach (uint moduleId in moduleIds)
		{
			if (solution.AllModules.TryGetValue(moduleId, out SevModule module) && module != null)
			{
				modules.Add(module);
			}
		}
		if (modules.Count == 0)
		{
			return false;
		}
		payload = SevSolutionFileStore.SaveSubsetToBytes(modules);
		return payload != null && payload.Length > 0;
	}

	/// <summary>分配模块 ID：与 UI 新建节点同一来源，避免两套计数器撞号。</summary>
	public bool NextModuleId(out uint moduleId)
	{
		moduleId = SevSolution.NextModuleId();
		return true;
	}

	/// <summary>
	/// 查容器下的关联模块（原厂 IMVS_GetContainerRelateModuleInfo）：按模块类型匹配直属子节点。
	/// 本产品尚未迁入局部变量/流程通信模块，因此通常返回 false，由 seam 回「无关联模块」。
	/// </summary>
	public bool TryGetContainerRelateModule(uint containerId, int relateModuleType,
		out uint relateModuleId, out string relateModuleName)
	{
		relateModuleId = 0u;
		relateModuleName = string.Empty;
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null
			|| !solution.AllModules.TryGetValue(containerId, out SevModule container)
			|| container is not SevModuleSet set)
		{
			return false;
		}
		foreach (SevModule child in set.Modules)
		{
			if (child != null && ((ISevModule)child).ModuleType == (uint)relateModuleType)
			{
				relateModuleId = child.ID;
				relateModuleName = string.IsNullOrEmpty(child.StrModuleName) ? child.Name : child.StrModuleName;
				return true;
			}
		}
		return false;
	}

	/// <summary>按模块类型名在流程下新建模块（原厂 IMVS_AddOneModuleWithProcId）。</summary>
	public bool TryAddModule(uint processId, string moduleName, out uint moduleId)
	{
		moduleId = 0u;
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null || string.IsNullOrEmpty(moduleName))
		{
			return false;
		}
		SevModule parent = null;
		if (processId != 0u && !solution.AllModules.TryGetValue(processId, out parent))
		{
			return false;
		}
		SevModuleSet target = parent as SevModuleSet ?? solution;
		ImvsSdkDefine.IMVS_MODULE_INFO info = new ImvsSdkDefine.IMVS_MODULE_INFO
		{
			nNodeID = SevSolution.NextModuleId(),
			strDisplayName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(moduleName, 256),
			strModuleName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(moduleName, 64),
			nModuleType = 0u,
			nProcessID = processId,
			strModuleGUID = new byte[256],
			nReserved = new uint[4]
		};
		SevModule created = target.AddModuleByInfo(info);
		if (created == null)
		{
			return false;
		}
		moduleId = created.ID;
		return true;
	}

	/// <summary>
	/// 原厂 <c>IMVS_AddOneModule</c> 的服务端侧动作：分配 id 并把对象登记到对应父节点下。
	/// 客户端不分配 id，一律用这里返回的值。
	/// </summary>
	public bool TryCreateModule(uint parentId, uint parentNodeType, string moduleName, string displayName, out uint moduleId, out string createdDisplayName)	{
		moduleId = 0u;
		createdDisplayName = string.IsNullOrEmpty(displayName) ? moduleName : displayName;
		if (string.IsNullOrEmpty(moduleName))
		{
			return false;
		}
		// 原厂建模块在服务端：引擎侧持有模块对象与端口，客户端随后按描述建自己的投影节点。
		// 这里只动引擎侧，不碰客户端对象图（SevSolution），两边因此各有各的集合。
		SevEngineWorld world = SevEngineWorld.Instance;
		// 父容器：10999 = 方案根（原厂 SevModule(object) 里 param is SevSolution 传 (1u, 10999u)），
		// 1 = 流程，20 = 组。
		bool isRootContainer = parentNodeType == 1u && (parentId == 0u || parentId == 10999u);
		string moduleDir = null;
		if (SevSolution.ModulePathList != null)
		{
			SevSolution.ModulePathList.TryGetValue(moduleName, out moduleDir);
		}
		// 根下的节点是流程还是全局模块，由包声明的 ModuleType 区分（原厂声明实测：
		// GlobalVariableModule.xml=5、GlobalCameraModule.xml=6、CommManagerModule.xml=3；
		// 普通工具包如 ImageFilter.xml 不声明该项=0）。
		// 流程走 1020 时 strModuleDllName 是本地化显示名（「流程」），包目录里查不到，ModuleType 即为 0。
		uint declaredType = string.IsNullOrEmpty(moduleDir) ? 0u : SevModuleDeclaration.GetModuleType(moduleDir, moduleName);
		if (isRootContainer && declaredType == 0u)
		{
			uint procId = world.NextProcedureId();
			string procName = UniqueEngineProcedureName(world, moduleName);
			world.Add(procId, procName, "ProcedureModule", 10999u, 1u);
			moduleId = procId;
			createdDisplayName = procName;
			return true;
		}
		bool isGroup = string.Equals(moduleName, "IMVSGroup", StringComparison.Ordinal);
		// 方案根下声明了 ModuleType 的模块就是全局模块（GlobalVariableModule / GlobalCameraModule /
		// CommManagerModule 都挂在方案根，不进流程），ID 是原厂固定值，见 PreferredGlobalModuleId。
		bool isGlobalModule = isRootContainer && !isGroup && declaredType != 0u;
		if (isGlobalModule)
		{
			// 一个方案只有一份同类全局模块（vm-full.sol 只有一个 Index=13000 的 GlobalVariableModule）；
			// 已存在时原样复用，重复建会在服务端分出第二个 ID，客户端按 13000 查不到。
			SevEngineModule existGlobal = world.FindRootModule(moduleName);
			if (existGlobal != null)
			{
				moduleId = existGlobal.Id;
				createdDisplayName = existGlobal.Name;
				return true;
			}
		}
		// 全局模块的模块类型由包声明给出（GlobalVariableModule.xml 的 Base/ModuleType = 5，
		// 与 vm-full.sol 的 Type="5" 一致）；普通模块保持 0。
		uint moduleType = isGroup ? 20u : (isGlobalModule ? declaredType : 0u);
		// 全局模块是方案级单例，显示名不追加同类序号（原厂 GlobalVariableModule 就叫这个名字）。
		string finalDisplayName = !isGlobalModule && UseDefaultDisplayName(moduleName, createdDisplayName)
			? NextEngineModuleName(world, parentId, createdDisplayName)
			: createdDisplayName;
		uint id = isGroup
			? world.NextGroupId()
			: (isGlobalModule ? world.EnsureGlobalModuleId(PreferredGlobalModuleId(moduleName)) : world.NextModuleId());
		SevEngineModule engineModule = world.Add(id, finalDisplayName, moduleName, isGlobalModule ? 0u : parentId, moduleType);
		FillEnginePorts(engineModule, moduleName);
		// 原厂服务端在建模块时按包内声明把参数初值写进参数表：
		// <模块名>Algorithm.xml 的 ParamItem/DefaultValue，以及 AlgorithmTab/Group.xml 里连带声明的公共参数。
		// 客户端构造不写参数（原厂 ImageSourceModuleTool 也不写），参数读取一律回到这里。
		if (!isGroup && engineModule != null)
		{
			foreach (KeyValuePair<string, string> pair in SevModuleDeclaration.GetDefaultParams(moduleDir, moduleName))
			{
				if (!engineModule.Parameters.ContainsKey(pair.Key))
				{
					engineModule.Parameters[pair.Key] = pair.Value;
				}
			}
			foreach (KeyValuePair<string, string> pair in SevModuleDeclaration.GetDeclaredDefaults(moduleDir, moduleName))
			{
				if (!engineModule.Parameters.ContainsKey(pair.Key))
				{
					engineModule.Parameters[pair.Key] = pair.Value;
				}
			}
		}
		// 原厂服务端在建模块时给出模块自身参数的初值（客户端只读）。
		// 图像源的图片列表数量 ImageNumber 是模块状态，原厂由服务端维护。
		if (!isGroup && string.Equals(moduleName, "ImageSource", StringComparison.Ordinal)
			&& engineModule != null && !engineModule.Parameters.ContainsKey("ImageNumber"))
		{
			engineModule.Parameters["ImageNumber"] = "0";
		}
		SevEngineWorld.RefreshReady(engineModule);
		moduleId = id;
		createdDisplayName = finalDisplayName;
		return true;
	}

	/// <summary>
	/// 原厂全局模块的固定 ID（不按创建顺序分配，同机方案里每个全局模块只占一个固定号）。
	///
	/// 证据：
	/// 1. 原厂脚本方法 <c>VM.GlobalScript.Project/Methods/VM.GlobalScript.Methods/PlatformSdkFunction.cs:25-31</c>
	///    声明 <c>uGlobalCommModuleID = 11000u</c>（通信）、<c>uGlobalScriptModuleID = 13000u</c>（全局变量）；
	/// 2. <c>TitleMenueItemData.LightSet</c> 按 <c>ID == 14000</c> 取控制器模块（迁移自原厂菜单实现）；
	/// 3. vm-full.sol 的 ModuleBase 实测 <c>Index="13000" Type="5" GlobalVariableModule</c>。
	/// 相机 12000 是按同一千位步长推出的（原厂相机包不在现有样本里，待补证）。
	/// 未登记的全局模块返回 0，由 <see cref="SevEngineWorld.EnsureGlobalModuleId"/> 从 15000 起按空洞分配。
	/// </summary>
	private static uint PreferredGlobalModuleId(string moduleName)
	{
		switch (moduleName)
		{
			case "CommManagerModule":
				return 11000u;
			case "GlobalCameraModule":
				return 12000u;
			case "GlobalVariableModule":
				return SevSolution.GlobalVariableModuleId;
			case "LightControllerModule":
				return 14000u;
			default:
				return 0u;
		}
	}

	/// <summary>
	/// 服务端命令分支的 <c>IMVS_AddOneModule</c>：引擎侧建表后，在服务端方案对象图登记同一 ID。
	/// 原厂服务端持有完整对象图（模块实例、端口、连接、订阅）并据此执行，客户端对象图只是投影；
	/// 本方 <see cref="TryCreateModule"/> 只建引擎侧表，本地模式由客户端自行投影，远端模式没有投影来源。
	/// </summary>
	public bool TryCreateServerModule(uint parentId, uint parentNodeType, string moduleName, string displayName,
		out uint moduleId, out string createdDisplayName, out uint moduleType)
	{
		moduleType = 0u;
		if (!TryCreateModule(parentId, parentNodeType, moduleName, displayName, out moduleId, out createdDisplayName))
		{
			return false;
		}
		// 应答里的模块类型以引擎侧登记为准（全局变量模块 5、组 20、普通模块 0）：
		// 原厂客户端按这一项决定建哪个托管类（vm-full.sol ModuleBase 的 Type 列同源）。
		SevEngineModule created = SevEngineWorld.Instance.Get(moduleId);
		if (created != null)
		{
			moduleType = created.ModuleType;
		}
		ProjectModuleToServerSolution(moduleId, parentId, parentNodeType, moduleName, createdDisplayName, moduleType);
		return true;
	}

	/// <summary>服务端命令 1019（<c>IMVS_AddOneModuleWithProcId</c>）：引擎侧建表 + 服务端方案对象图登记同一 ID。</summary>
	public bool TryAddServerModule(uint processId, string moduleName, out uint moduleId)
	{
		moduleId = 0u;
		if (string.IsNullOrEmpty(moduleName))
		{
			return false;
		}
		if (!TryCreateModule(processId, 1u, moduleName, moduleName, out uint id, out string createdName))
		{
			return false;
		}
		SevEngineModule createdEngine = SevEngineWorld.Instance.Get(id);
		ProjectModuleToServerSolution(id, processId, 1u, moduleName, createdName, createdEngine?.ModuleType ?? 0u);
		moduleId = id;
		return true;
	}

	/// <summary>
	/// 把引擎侧节点投影到服务端方案对象图：流程走 <see cref="SevSolution.CreateProcedure(ImvsSdkDefine.IMVS_PROCESS_INFO, object)"/>，
	/// 模块走 <see cref="SevSolution.CreateModule(uint, ImvsSdkDefine.IMVS_MODULE_INFO)"/>。
	/// 两者都按给定 ID 建对象、不再向平台申请新 ID，保证两图同 ID；同 ID 已存在时直接复用，不重建。
	/// </summary>
	private static void ProjectModuleToServerSolution(uint moduleId, uint parentId, uint parentNodeType,
		string moduleName, string displayName, uint moduleType)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution == null || solution.GetModule(moduleId) != null)
		{
			return;
		}
		bool isRootContainer = parentNodeType == 1u && (parentId == 0u || parentId == 10999u);
		// 与 TryCreateModule 同一口径：根下模块类型为 0 的是流程（1020 的模块名是本地化流程名，
		// 包目录里没有对应声明），声明了 ModuleType 的才是全局模块。
		bool isProcedure = isRootContainer && moduleType == 0u;
		if (isProcedure)
		{
			ImvsSdkDefine.IMVS_PROCESS_INFO processInfo = new ImvsSdkDefine.IMVS_PROCESS_INFO
			{
				nProcID = moduleId,
				strProcName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(
					string.IsNullOrEmpty(displayName) ? "ProcedureModule" : displayName, 64),
				nModuleType = 1u,
				strProcGUID = new byte[256],
				nInitErrorCode = 0,
				nReserved = new uint[4]
			};
			SevProcedure procedure = solution.CreateProcedure(processInfo);
			LogHelper.Info($"[平台服务端] 对象图登记流程 id={moduleId} name={displayName} -> {(procedure == null ? "null" : "OK")}");
			return;
		}
		bool isGroup = string.Equals(moduleName, "IMVSGroup", StringComparison.Ordinal);
		// 全局模块挂方案根（parentId 0 = 方案本身，原厂 ModuleBase 里它与流程并列）；
		// 流程内模块挂所属流程；组内模块挂组。
		uint createParentId = isRootContainer && !isGroup ? 0u : parentId;
		ImvsSdkDefine.IMVS_MODULE_INFO moduleInfo = new ImvsSdkDefine.IMVS_MODULE_INFO
		{
			nNodeID = moduleId,
			strModuleName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(moduleName, 64),
			strDisplayName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(
				string.IsNullOrEmpty(displayName) ? moduleName : displayName, 256),
			nModuleType = moduleType,
			nProcessID = isRootContainer && !isGroup ? 0u : (parentNodeType == 1u ? parentId : 0u),
			strModuleGUID = new byte[256],
			nReserved = new uint[4]
		};
		SevModule created = solution.CreateModule(createParentId, moduleInfo);
		LogHelper.Info($"[平台服务端] 对象图登记模块 id={moduleId} name={moduleName} type={moduleType} parent={createParentId} -> {(created == null ? "null" : created.GetType().Name)}");
	}

	/// <summary>把包内声明 XML 的端口声明装进引擎侧模块（原厂由模块原生化提供同一份声明）。</summary>
	private static void FillEnginePorts(SevEngineModule module, string moduleName)
	{
		string dir = null;
		SevSolution.ModulePathList?.TryGetValue(moduleName, out dir);
		SevEngineWorld.FillPorts(module, dir);
	}

	/// <summary>流程默认名编号（引擎侧）：原厂空方案第一个流程叫「流程1」。</summary>
	private static string UniqueEngineProcedureName(SevEngineWorld world, string name)
	{
		string baseName = SunEyeVision.Localization.AppLocalizationService.GetLang("Lang_Process");
		if (string.IsNullOrEmpty(baseName) || baseName == "Lang_Process")
		{
			baseName = "流程";
		}
		if (name != "SevProcedure" && name != "VmProcedure" && name != baseName && name != "流程")
		{
			return name;
		}
		for (int n = 1; n < 10000; n++)
		{
			string candidate = baseName + n;
			bool exists = false;
			foreach (SevEngineModule module in world.Modules.Values)
			{
				if (module.ModuleType == 1u && string.Equals(module.Name, candidate, StringComparison.Ordinal))
				{
					exists = true;
					break;
				}
			}
			if (!exists)
			{
				return candidate;
			}
		}
		return baseName;
	}

	/// <summary>同父容器内同类序号（引擎侧）：组内两个图像源为「图像源1」「图像源2」。</summary>
	private static string NextEngineModuleName(SevEngineWorld world, uint parentId, string baseName)
	{
		for (int n = 1; n < 10000; n++)
		{
			string candidate = baseName + n;
			bool exists = false;
			foreach (SevEngineModule module in world.Children(parentId))
			{
				if (string.Equals(module.Name, candidate, StringComparison.Ordinal))
				{
					exists = true;
					break;
				}
			}
			if (!exists)
			{
				return candidate;
			}
		}
		return baseName;
	}


	/// <summary>
	/// 是否为「工具箱默认基础名」——只有它才追加同类序号。
	/// 原厂 <c>VmModule.CreateToModuleSet</c> 传的是 <c>GetLang(类型名)</c>，所以默认名
	/// 既可能等于类型名，也可能等于本地化名；用户显式改名、导入带回的名字两者都不等，
	/// 必须原样保留，否则改名与导入都会被追加后缀。
	/// </summary>
	private static bool UseDefaultDisplayName(string moduleName, string displayName)
	{
		if (string.IsNullOrEmpty(displayName) || string.Equals(displayName, moduleName, StringComparison.Ordinal))
		{
			return true;
		}
		string localized = SunEyeVision.Localization.AppLocalizationService.GetLang(moduleName);
		return string.Equals(displayName, localized, StringComparison.Ordinal);
	}

	/// <summary>
	/// 默认流程名自动编号：原厂新建空方案的第一个流程名为「流程1」，之后「流程2」…
	/// 只有类型名（SevProcedure/VmProcedure）走编号，显式命名的流程原样使用。
	/// </summary>
	private static string UniqueDefaultName(SevSolution solution, string name)
	{
		// 流程走 SyncAddOneProcess(GetLang("Lang_Process"))，传进来的是已本地化的默认流程名；
		// 语言包没有 "SevProcedure" 这个键时 GetLang 会回退成 key 本身，不能拿它当基准。
		string baseName = SunEyeVision.Localization.AppLocalizationService.GetLang("Lang_Process");
		if (string.IsNullOrEmpty(baseName) || baseName == "Lang_Process")
		{
			baseName = "流程";
		}
		if (name != "SevProcedure" && name != "VmProcedure" && name != baseName && name != "流程")
		{
			return name;
		}
		IReadOnlyList<SevModule> all = ((ISevEngineGraph)solution).EnumerateModules();
		for (int n = 1; n < 10000; n++)
		{
			string candidate = baseName + n;
			bool exists = false;
			foreach (SevModule module in all)
			{
				if (module is SevProcedure && string.Equals(module.Name, candidate, StringComparison.Ordinal))
				{
					exists = true;
					break;
				}
			}
			if (!exists)
			{
				return candidate;
			}
		}
		return baseName;
	}

	/// <summary>导入流程（原厂 IMVS_ImportProcess / SyncImportProcess 的服务端侧动作）。</summary>
	public bool TryImportProcess(string path, out uint processId, out string processName)
	{
		processId = 0u;
		processName = string.Empty;
		SevModule imported;
		if (!SevSolutionFileStore.ImportFromFile(null, path, out imported) || imported == null)
		{
			return false;
		}
		processId = imported.ID;
		processName = imported.Name ?? string.Empty;
		if (imported is SevProcedure procedure)
		{
			SevSolution.NotifyProcedureImported(procedure, 0);
		}
		return true;
	}

	/// <summary>导入组（原厂 IMVS_ImportGroupModule / SyncImportGroupModule 的服务端侧动作）。</summary>
	public bool TryImportGroupModule(uint processId, uint groupId, string path, out uint newGroupId, out string newGroupName)
	{
		newGroupId = 0u;
		newGroupName = string.Empty;
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null)
		{
			return false;
		}
		SevModule parent = null;
		if (groupId != 0u)
		{
			solution.AllModules.TryGetValue(groupId, out parent);
		}
		if (parent == null && processId != 0u)
		{
			solution.AllModules.TryGetValue(processId, out parent);
		}
		SevModule imported;
		if (!SevSolutionFileStore.ImportFromFile(parent, path, out imported) || imported == null)
		{
			return false;
		}
		newGroupId = imported.ID;
		newGroupName = imported.Name ?? string.Empty;
		SevSolution.NotifyGroupImported(imported, 0);
		return true;
	}

	/// <summary>独立组导入（原厂 IMVS_ImportIndependentGroup）。</summary>
	public bool TryImportIndependentGroup(uint processId, string path, out uint newGroupId, out string newGroupName)
	{
		newGroupId = 0u;
		newGroupName = string.Empty;
		SevModule imported;
		if (!SevSolutionFileStore.ImportFromFile(null, path, out imported) || imported == null)
		{
			return false;
		}
		// 独立组不挂在方案根上：原厂由客户端把它挂到虚拟流程下，这里先摘掉根集合的成员关系。
		if (imported.Parent is IChildren owner)
		{
			owner.Children.Remove(imported);
		}
		imported.Parent = null;
		newGroupId = imported.ID;
		newGroupName = imported.Name ?? string.Empty;
		SevSolution.NotifyGroupImported(imported, 0);
		return true;
	}

	/// <summary>按导出数据建模块（原厂 IMVS_ImportModuleDataEx）。</summary>
	public bool TryImportModuleDataEx(uint parentId, string displayName, byte[] payload,
		out uint moduleId, out string moduleName, out uint moduleType, out uint processId)
	{
		moduleId = 0u;
		moduleName = string.Empty;
		moduleType = 0u;
		processId = 0u;
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null)
		{
			return false;
		}
		SevModule parent = null;
		if (parentId != 0u && !solution.AllModules.TryGetValue(parentId, out parent))
		{
			return false;
		}
		SevModule imported;
		if (!SevSolutionFileStore.ImportInto(parent, payload, out imported) || imported == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(displayName))
		{
			imported.Name = displayName;
		}
		moduleId = imported.ID;
		moduleName = imported.StrModuleName ?? string.Empty;
		moduleType = ((ISevModule)imported).ModuleType;
		processId = (imported.Parent as SevModule)?.ID ?? 0u;
		return true;
	}

	/// <summary>
	/// 恢复模块算法参数（原厂 IMVS_SetDefaultParamList）。
	/// 原厂 SDK 侧只发命令（IMVS_SetDefaultParamList.c:12-53）；服务端链路为
	/// VM_M_ResetModuleNodeAlgParam → CUserModuleDelegate::GetDefaultAlgConfigFromXmlFile
	/// （03192_180125510.c:59-225）→ CControlDelegate::SetModuleParam 逐项写入
	/// （01076_180042760.c:62-105），只覆盖算法参数。
	/// 本方单进程后端按模块 Algorithm.xml 的 DefaultValue 逐项写回 ParamValues，
	/// 并对每个键调用 NotifyParamChanged；不 clear 整表，
	/// 避免丢失 ImageNumber 等运行状态，也不清 ParamBinary / UIParams。
	/// </summary>
	public bool TryResetModuleParams(uint moduleId)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null || !solution.AllModules.TryGetValue(moduleId, out SevModule module) || module == null)
		{
			return false;
		}
		// 不能调 SevModule.ResetParam()：它的实现正是回调本 seam，直接调用会递归。
		string moduleDir = ((ISevModule)module).ModuleDir;
		string moduleName = module.StrModuleName;
		if (string.IsNullOrEmpty(moduleDir) || string.IsNullOrEmpty(moduleName))
		{
			return false;
		}
		foreach (KeyValuePair<string, string> pair in SevModuleDeclaration.GetDefaultParams(moduleDir, moduleName))
		{
			module.ParamValues[pair.Key] = pair.Value;
			module.NotifyParamChanged(pair.Key, pair.Value);
		}
		SevSolution.MarkModified();
		return true;
	}

	/// <summary>登记流程的自定义 IO 声明（原厂 IMVS_SetProcedureIO）。</summary>
	public bool TrySetProcedureIo(uint procedureId, string[] inputNames, string[] outputNames)
	{
		if (procedureId == 0u)
		{
			return false;
		}
		SevPlatformStateStore.SetProcedureIo(procedureId, inputNames, outputNames);
		return true;
	}

	/// <summary>修改模块输入端口名（原厂 IMVS_ModifyModuleSubInputName）。</summary>
	public bool TryRenameModuleInput(uint moduleId, string oldName, string newName)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null || string.IsNullOrEmpty(oldName) || string.IsNullOrEmpty(newName))
		{
			return false;
		}
		if (!solution.AllModules.TryGetValue(moduleId, out SevModule module) || module?.Inputs == null)
		{
			return false;
		}
		SevIO io = module.Inputs[oldName];
		if (io == null || module.Inputs[newName] != null)
		{
			return false;
		}
		io.Name = newName;
		SevSolution.MarkModified();
		return true;
	}

	/// <summary>写组 IO 上报模式（原厂 IMVS_SetGroupIOReportMode）。</summary>
	public bool SetGroupIoReportModes(uint groupId, IReadOnlyList<KeyValuePair<string, uint>> modes)
	{
		if (groupId == 0u)
		{
			return false;
		}
		SevPlatformStateStore.SetGroupIoReportModes(groupId, modes);
		return true;
	}

	/// <summary>读组 IO 上报模式（原厂 IMVS_GetGroupIOReportMode，按参数名逐项）。</summary>
	public IReadOnlyList<KeyValuePair<string, uint>> GetGroupIoReportModes(uint groupId)
	{
		return SevPlatformStateStore.TryGetGroupIoReportModes(groupId);
	}

	/// <summary>流程最近一次执行的失败模块列表（原厂 IMVS_GetModuErrorInfoList）。</summary>
	public bool TryGetModuleErrors(uint processId,
		out IList<(uint ModuleId, int ErrorCode, string ModuleName, string DisplayName)> errors)
	{
		IList<SevModuleErrorLog.Entry> entries = SevModuleErrorLog.Get(processId);
		List<(uint, int, string, string)> list = new List<(uint, int, string, string)>(entries.Count);
		foreach (SevModuleErrorLog.Entry entry in entries)
		{
			list.Add((entry.ModuleId, entry.ErrorCode, entry.ModuleName, entry.DisplayName));
		}
		errors = list;
		return true;
	}

	/// <summary>把模块加入组（原厂 IMVS_AddGroupSonModule）：设父节点并加入组集合。</summary>
	public bool TryAddGroupSonModule(uint groupId, uint[] moduleIds)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null || moduleIds == null)
		{
			return false;
		}
		if (!solution.AllModules.TryGetValue(groupId, out SevModule target) || target is not SevModuleSet group)
		{
			return false;
		}
		foreach (uint moduleId in moduleIds)
		{
			if (!solution.AllModules.TryGetValue(moduleId, out SevModule module) || module == null
				|| ReferenceEquals(module, group))
			{
				continue;
			}
			module.PreAddModuleTo(group);
			((IChildren)group).Children.Add(module);
		}
		return true;
	}

	/// <summary>把模块从组里移除（原厂 IMVS_RemoveGroupSonModule）：从组集合删掉并断开父节点。</summary>
	public bool TryRemoveGroupSonModule(uint groupId, uint[] moduleIds)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null || moduleIds == null)
		{
			return false;
		}
		if (!solution.AllModules.TryGetValue(groupId, out SevModule target) || target is not SevModuleSet group)
		{
			return false;
		}
		foreach (uint moduleId in moduleIds)
		{
			if (!solution.AllModules.TryGetValue(moduleId, out SevModule module) || module == null)
			{
				continue;
			}
			((IChildren)group).Children.Remove(module);
			if (ReferenceEquals(module.Parent, group))
			{
				module.Parent = null;
			}
		}
		return true;
	}

	/// <summary>删除组模块本身（原厂 IMVS_DeleteGroupModule）：先从父集合摘除，再从对象图索引移除。</summary>
	public bool TryDeleteGroupModule(uint groupId)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null || !solution.AllModules.TryGetValue(groupId, out SevModule module) || module == null)
		{
			return false;
		}
		if (module.Parent is IChildren parent)
		{
			parent.Children.Remove(module);
		}
		solution.AllModules.TryRemove(groupId, out SevModule _);
		SevSolution.MarkModified();
		return true;
	}

	/// <summary>登记/撤销自定义输出订阅（原厂 IMVS_SetCustomOutputSubscribeInfo）。</summary>
	public bool TrySetCustomOutputSubscription(uint processId, int outputType, string inputName,
		uint publishModuleId, string outputName, int ifDelete)
	{
		return SevPlatformStateStore.SetCustomOutputSubscription(processId, outputType, inputName,
			publishModuleId, outputName, ifDelete);
	}

	/// <summary>清空流程的自定义输出订阅（原厂 IMVS_ClearCustomOutputInfo）。</summary>
	public bool TryClearCustomOutputs(uint processId)
	{
		SevPlatformStateStore.ClearCustomOutputs(processId);
		return true;
	}

	/// <summary>
	/// 分页读流程的自定义输出订阅（原厂 <c>IMVS_GetCustomOutputSubscribeInfo</c>）。
	/// </summary>
	/// <remarks>
	/// 订阅表由 <see cref="TrySetCustomOutputSubscription"/> 写入（界面「输出配置管理」设置自定义输出时登记），
	/// 客户端按 10 项一页、以 nOutputNum 累加偏移读取（OutputconfigManger.GetOutputInfoFromServer）。
	/// 此前返回空表，界面上已配置的自定义输出永远显示不出来。
	/// </remarks>
	public bool TryGetCustomOutputSubscriptions(uint processId, int index, int requestNum,
		out IList<ImvsSdkDefine.IMVS_CUSTOM_SUBSCRIBE_VALUE> items, out int totalNum)
	{
		items = null;
		totalNum = 0;
		if (FindModule(processId) == null)
		{
			return false;
		}
		if (requestNum <= 0)
		{
			return true;
		}
		List<SevPlatformStateStore.CustomOutputSubscription> subscriptions =
			SevPlatformStateStore.GetCustomOutputs(processId);
		totalNum = subscriptions.Count;
		List<ImvsSdkDefine.IMVS_CUSTOM_SUBSCRIBE_VALUE> page =
			new List<ImvsSdkDefine.IMVS_CUSTOM_SUBSCRIBE_VALUE>();
		int start = index < 0 ? 0 : index;
		for (int i = start; i < subscriptions.Count && page.Count < requestNum; i++)
		{
			SevPlatformStateStore.CustomOutputSubscription subscription = subscriptions[i];
			page.Add(new ImvsSdkDefine.IMVS_CUSTOM_SUBSCRIBE_VALUE
			{
				nOutputType = subscription.OutputType,
				nVarType = 0,
				chOutputName = StringUtil.UTF8GetFixLenBytes(subscription.OutputName ?? string.Empty, 128),
				chConstantValue = new byte[256],
				stVariableValue = new ImvsSdkDefine.IMVS_VARIABLE_PARAM_VALUE
				{
					nModuleId = (int)subscription.PublishModuleId,
					chParamName = StringUtil.UTF8GetFixLenBytes(subscription.InputName ?? string.Empty, 128),
					nReserved = new byte[64]
				}
			});
		}
		items = page;
		return true;
	}

	/// <summary>
	/// 结果订阅表（原厂由平台服务端维护）。键 = 订阅方模块 ID + 输入端口名。
	/// 客户端连线时经 <c>IMVS_SubscribeResultEx</c> 登记到这里，加载方案后客户端再经
	/// <c>IMVS_GetMultiModuleSubscribe</c> 按需取回并还原 RelateIO。
	/// </summary>
	private static readonly Dictionary<string, SevResultSubscribe> ResultSubscriptions =
		new Dictionary<string, SevResultSubscribe>();

	private static string SubscribeKey(uint subModuleId, string subInput)
	{
		return subModuleId.ToString() + "|" + (subInput ?? string.Empty);
	}

	/// <summary>清空订阅表（加载/关闭方案时调用，避免上一次次方案的订阅残留）。</summary>
	internal static void ResetResultSubscriptions()
	{
		lock (ResultSubscriptions)
		{
			ResultSubscriptions.Clear();
		}
	}

	/// <summary>取订阅表快照（子集导出用）。</summary>
	internal static IList<SevResultSubscribe> SnapshotSubscriptions()
	{
		lock (ResultSubscriptions)
		{
			List<SevResultSubscribe> copy = new List<SevResultSubscribe>(ResultSubscriptions.Count);
			foreach (SevResultSubscribe subscription in ResultSubscriptions.Values)
			{
				copy.Add(new SevResultSubscribe
				{
					SubModuleId = subscription.SubModuleId,
					SubInput = subscription.SubInput,
					PubModuleId = subscription.PubModuleId,
					PubOutput = subscription.PubOutput,
					IndexModuleId = subscription.IndexModuleId,
					Index = subscription.Index,
					IsIndexConstant = subscription.IsIndexConstant
				});
			}
			return copy;
		}
	}

	/// <summary>
	/// 往现有订阅表追加一批订阅（导入流程/组用）。
	/// 原厂导入的是一份流程容器，落到已有方案里是「加一段」，不是整表重载；
	/// 因此不能走 <see cref="RestoreSubscriptions"/> 的清空重建，否则会把当前方案其它流程的订阅抹掉。
	/// </summary>
	internal static void AddSubscriptions(IEnumerable<SevResultSubscribe> subscriptions)
	{
		lock (ResultSubscriptions)
		{
			int total = 0;
			int related = 0;
			foreach (SevResultSubscribe subscription in subscriptions)
			{
				if (subscription == null || string.IsNullOrEmpty(subscription.SubInput))
				{
					continue;
				}
				total++;
				ResultSubscriptions[SubscribeKey(subscription.SubModuleId, subscription.SubInput)] = subscription;
				if (SevEngineWorld.Instance.RelatePorts(
					subscription.PubModuleId, subscription.PubOutput,
					subscription.SubModuleId, subscription.SubInput))
				{
					related++;
				}
			}
			LogHelper.Info($"导入订阅表追加：{total} 条，引擎侧端口关联 {related} 条");
		}
	}

	/// <summary>
	/// 装载方案时按文件重建订阅表（原厂 ModuleFrame 装载在同一批里还原模块表、连接表与订阅表）。
	/// 订阅行同时决定引擎侧端口关联，客户端 RelateIO 再从这张表惰性取回。
	/// </summary>
	internal static void RestoreSubscriptions(IEnumerable<SevResultSubscribe> subscriptions)
	{
		lock (ResultSubscriptions)
		{
			ResultSubscriptions.Clear();
			int total = 0;
			int related = 0;
			foreach (SevResultSubscribe subscription in subscriptions)
			{
				if (subscription == null || string.IsNullOrEmpty(subscription.SubInput))
				{
					continue;
				}
				total++;
				ResultSubscriptions[SubscribeKey(subscription.SubModuleId, subscription.SubInput)] = subscription;
				if (SevEngineWorld.Instance.RelatePorts(
					subscription.PubModuleId, subscription.PubOutput,
					subscription.SubModuleId, subscription.SubInput))
				{
					related++;
				}
			}
			LogHelper.Info($"方案订阅表重建：{total} 条，引擎侧端口关联 {related} 条");
		}
	}

	/// <summary>登记模块连接边（原厂 IMVS_ConnectOneModule）。</summary>
	public bool ConnectModules(uint preModuleId, uint nextModuleId)
	{
		// 原厂由服务端在 ConnectOneModule 里记录连接并按端口类型建立关联；
		// 引擎侧世界即服务端模块表的等价物，客户端随后用 GetModuleConnects + ApplyPortRelation 还原投影端口。
		SevEngineWorld.Instance.Connect(preModuleId, nextModuleId);
		return true;
	}

	public bool DisconnectModules(uint preModuleId, uint nextModuleId)
	{
		SevEngineWorld.Instance.Disconnect(preModuleId, nextModuleId);
		return true;
	}

	/// <summary>在端口集合里找第一个指定类型的端口（组合端口取 Style，叶子端口取 ValueType）。</summary>
	private static SevIO FindPortByType(System.Collections.IEnumerable ports, string typeName)
	{
		if (ports == null)
		{
			return null;
		}
		foreach (object item in ports)
		{
			if (item is SevIO io && string.Equals(io.TypeName, typeName, StringComparison.Ordinal))
			{
				return io;
			}
		}
		return null;
	}

	/// <summary>
	/// 参数绑定项（原厂由服务端持有，随方案保存）。两张表分开存：全局变量绑定、模块参数绑定；
	/// <c>Item</c> 是绑定项结构体的原始字节，整结构透传，避免逐字段漏项。
	/// 顺序即插入顺序（分页必须稳定）。
	/// </summary>
	internal sealed class ParamBindingEntry
	{
		internal bool GlobalVar;
		internal uint ModuleId;
		internal string ParamName;
		internal byte[] Item;
	}

	private static readonly List<ParamBindingEntry> ParamBindings = new List<ParamBindingEntry>();

	private static bool IsSameBinding(ParamBindingEntry entry, bool globalVar, uint moduleId, string paramName)
	{
		return entry.GlobalVar == globalVar && entry.ModuleId == moduleId
			&& string.Equals(entry.ParamName, paramName, StringComparison.Ordinal);
	}

	/// <summary>清空绑定表（加载/关闭方案时调用）。</summary>
	internal static void ResetParamBindings()
	{
		lock (ParamBindings)
		{
			ParamBindings.Clear();
		}
	}

	/// <summary>取绑定表快照（方案保存用）。</summary>
	internal static IList<ParamBindingEntry> SnapshotParamBindings()
	{
		lock (ParamBindings)
		{
			List<ParamBindingEntry> copy = new List<ParamBindingEntry>(ParamBindings.Count);
			foreach (ParamBindingEntry entry in ParamBindings)
			{
				copy.Add(new ParamBindingEntry
				{
					GlobalVar = entry.GlobalVar,
					ModuleId = entry.ModuleId,
					ParamName = entry.ParamName,
					Item = entry.Item == null ? null : (byte[])entry.Item.Clone()
				});
			}
			return copy;
		}
	}

	/// <summary>还原绑定表（方案加载用）：先清空，再按文件顺序登记。</summary>
	internal static void RestoreParamBindings(IEnumerable<ParamBindingEntry> entries)
	{
		lock (ParamBindings)
		{
			ParamBindings.Clear();
			if (entries == null)
			{
				return;
			}
			foreach (ParamBindingEntry entry in entries)
			{
				// 同样不能用 ModuleId == 0 判空：模块 ID 从 0 起，0 号模块的绑定必须还原。
				if (entry != null && !string.IsNullOrEmpty(entry.ParamName))
				{
					ParamBindings.Add(entry);
				}
			}
		}
	}

	/// <summary>登记参数绑定（原厂 IMVS_BindGlobalVarParam / IMVS_SetModuleParamBinding）；同一「模块 + 参数名」按覆盖。</summary>
	public bool SetParamBinding(bool globalVar, uint moduleId, string paramName, byte[] item)
	{
		if (string.IsNullOrEmpty(paramName) || item == null || item.Length == 0)
		{
			return false;
		}
		lock (ParamBindings)
		{
			int existing = ParamBindings.FindIndex(x => IsSameBinding(x, globalVar, moduleId, paramName));
			ParamBindingEntry entry = new ParamBindingEntry
			{
				GlobalVar = globalVar,
				ModuleId = moduleId,
				ParamName = paramName,
				Item = (byte[])item.Clone()
			};
			if (existing >= 0)
			{
				ParamBindings[existing] = entry;
			}
			else
			{
				ParamBindings.Add(entry);
			}
		}
		SevSolution.MarkModified();
		return true;
	}

	/// <summary>删除参数绑定（原厂 IMVS_UnBindGlobalVarParam / IMVS_DelModuleParamBinding）；不存在视为成功。</summary>
	public bool DeleteParamBinding(bool globalVar, uint moduleId, string paramName)
	{
		if (string.IsNullOrEmpty(paramName))
		{
			return false;
		}
		lock (ParamBindings)
		{
			ParamBindings.RemoveAll(x => IsSameBinding(x, globalVar, moduleId, paramName));
		}
		SevSolution.MarkModified();
		return true;
	}

	/// <summary>取某模块的全部参数绑定项（原始字节，插入顺序）。</summary>
	public IList<byte[]> GetParamBindings(uint moduleId, bool globalVar)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null)
		{
			return null;
		}
		List<byte[]> items = new List<byte[]>();
		lock (ParamBindings)
		{
			foreach (ParamBindingEntry entry in ParamBindings)
			{
				if (entry.GlobalVar == globalVar && entry.ModuleId == moduleId)
				{
					items.Add(entry.Item == null ? null : (byte[])entry.Item.Clone());
				}
			}
		}
		return items;
	}

	/// <summary>查询模块连接边（原厂 IMVS_GetMultiModuleConnect）。</summary>
	public IList<(uint PreModuleId, uint NextModuleId)> GetModuleConnects(uint[] moduleIds)
	{
		if (moduleIds == null)
		{
			return null;
		}
		HashSet<uint> scope = new HashSet<uint>(moduleIds);
		List<(uint PreModuleId, uint NextModuleId)> matched = new List<(uint, uint)>();
		{
			foreach ((uint pre, uint next) in SevEngineWorld.Instance.Edges)
			{
				if ((!scope.Contains(pre) && !scope.Contains(next))
					|| SevEngineWorld.Instance.Get(pre) == null || SevEngineWorld.Instance.Get(next) == null)
				{
					continue;
				}
				matched.Add((pre, next));
			}
		}
		return matched;
	}

	/// <summary>流程是否在运行（删除流程/模块前的忙碌判定，原厂 <c>0xE0000300</c> 判据）。</summary>
	public bool IsProcedureRunning(uint processId)
	{
		return SevExecutionEngine.IsProcedureRunning(processId);
	}

	/// <summary>
	/// 删除引擎侧节点：子树、连线、订阅一并清理。
	/// 原厂由服务端在 <c>CTopoDataMgr::DeleteModule</c> / <c>DeleteProcedure</c> 里完成
	/// （docs/07-工具逆向/native/ModuleFrame/03024_18010ad10_FUN_18010ad10.c:126-168、
	/// 03015_180108fc0_FUN_180108fc0.c:112-310）；节点不存在时幂等返回，只记日志。
	/// </summary>
	public void DeleteNode(uint moduleId)
	{
		List<uint> ids = new List<uint>();
		CollectEngineSubtree(moduleId, ids);
		if (ids.Count == 0)
		{
			LogHelper.Error($"删除引擎节点：模块不存在 id={moduleId}");
			return;
		}
		SevEngineWorld.Instance.Remove(moduleId);
		// 服务端对象图镜像删除（T10d 删除侧）：TryAddServerModule/ProjectModuleToServerSolution
		// 在服务端方案对象图登记了同 ID 节点（本文件 ProjectModuleToServerSolution），删除必须对称，
		// 否则两进程形态下服务端执行时仍按对象图查到已删模块（执行链按 SevSolution 定位模块）。
		// SevSolution.DeleteModule（SevSolution.cs:3710）幂等：模块不存在记日志返回 true；
		// 删流程/组时递归摘子节点，与引擎侧 CollectEngineSubtree 的子树口径一致。
		SevSolution.Instance?.DeleteModule(moduleId);
		// 按 moduleId 清理各「按 ID 存数据」的观察者（原厂 CTopoDataMgr::DeleteModule 删除后遍历监听者表
		// 逐个通知，ModuleFrame/03024_18010ad10:130-150）。本产品等价观察者：模块结果缓存
		// （CModuleRstCache::ClearModuleHistoryResult，02269_1800ce670:51-53 已迁为 SevModuleResultCache.Clear）。
		// 不清理的后果：原厂模块 ID 取最小空槽、删除后立即复用（SevSolution.NextModuleId 注释实机取证），
		// 重建的同 ID 模块会看到已删模块的历史结果。
		foreach (uint deletedId in ids)
		{
			ClearModuleObservedData(deletedId);
		}
		LogHelper.Info($"删除引擎节点：id={moduleId}，含子树共 {ids.Count} 个，清理订阅 {ResultSubscriptions.Count} 条基线");
	}

	/// <summary>
	/// 清理某模块「按 ID 存的数据」观察者，不碰对象图本身。
	/// 原厂 <c>CTopoDataMgr::DeleteModule</c> 删除后遍历监听者表逐个通知
	/// （<c>ModuleFrame/03024_18010ad10:130-150</c>），结果缓存是其中一个监听者
	/// （<c>CModuleRstCache::ClearModuleHistoryResult</c>，<c>02269_1800ce670:51-53</c>）。
	///
	/// 两进程下服务端删节点由 1004 完成，客户端只删投影、不清缓存，就会让「同 ID 复用」的新模块
	/// 读到已删模块的历史结果（历史查询在原厂与本方都由客户端按 ID 查缓存）。
	/// </summary>
	public void ClearModuleObservedData(uint moduleId)
	{
		SevModuleResultCache.Clear(moduleId);
		// 组 IO / 流程 IO / 组 IO 上报模式同样按 ID 存，ID 复用后不清理会让新对象继承旧声明。
		SevPlatformStateStore.ClearObjectState(moduleId);
		lock (ResultSubscriptions)
		{
			List<string> stale = new List<string>();
			foreach (KeyValuePair<string, SevResultSubscribe> pair in ResultSubscriptions)
			{
				if (pair.Value.SubModuleId == moduleId || pair.Value.PubModuleId == moduleId)
				{
					stale.Add(pair.Key);
				}
			}
			foreach (string key in stale)
			{
				ResultSubscriptions.Remove(key);
			}
		}
	}

	/// <summary>收集引擎侧子树 ID（含自身），用于删除后的订阅清理。</summary>
	private static void CollectEngineSubtree(uint moduleId, List<uint> ids)
	{
		SevEngineModule module = SevEngineWorld.Instance.Get(moduleId);
		if (module == null)
		{
			return;
		}
		ids.Add(moduleId);
		foreach (SevEngineModule child in SevEngineWorld.Instance.Children(moduleId))
		{
			CollectEngineSubtree(child.Id, ids);
		}
	}

	/// <summary>取引擎侧节点名；节点不存在返回 false（原厂删除前的存在性判定）。</summary>
	public bool TryGetNode(uint moduleId, out string nodeName)
	{
		SevEngineModule module = SevEngineWorld.Instance.Get(moduleId);
		nodeName = module?.Name ?? string.Empty;
		return module != null;
	}

	/// <summary>登记/撤销结果订阅（原厂 IMVS_SubscribeResultEx / IMVS_UnSubscribeResultEx）。</summary>
	public bool SetResultSubscription(SevResultSubscribe subscription, bool delete)
	{
		// 订阅表归服务端所有：登记不要求客户端对象图已存在（原厂客户端对象是服务端的投影）。
		// 不能用 SubModuleId == 0 判空：本产品模块 ID 从 0 起分配（SevEngineWorld.NextModuleId），
		// 首个新模块就是 0；此前把 0 当非法，导致新模块自动连线时订阅失败并抛 0xE0000001「参数错误」。
		if (subscription == null || string.IsNullOrEmpty(subscription.SubInput))
		{
			return false;
		}
		string key = SubscribeKey(subscription.SubModuleId, subscription.SubInput);
		lock (ResultSubscriptions)
		{
			if (delete)
			{
				if (!ResultSubscriptions.Remove(key))
				{
					return false;
				}
				FindPort(subscription.SubModuleId, subscription.SubInput, isInput: true)?.InitRelateIO(null);
				return true;
			}
			// 发布方可能是常量/触发等不在对象图里的来源（原厂 nIsPubConstant / 990000），
			// 这种只登记订阅关系，端口关联由客户端按同一规则自行还原。
			SevIO pubIo = subscription.IsPubConstant == 0u
				? FindPort(subscription.PubModuleId, subscription.PubOutput, isInput: false)
				: null;
			ResultSubscriptions[key] = subscription;
			if (pubIo != null)
			{
				ApplyPortRelation(FindPort(subscription.SubModuleId, subscription.SubInput, isInput: true), pubIo);
			}
		}
		return true;
	}

	/// <summary>查询结果订阅（原厂 IMVS_GetMultiModuleSubscribe）。</summary>
	public IList<SevResultSubscribe> GetResultSubscriptions(uint[] moduleIds)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null || moduleIds == null)
		{
			return null;
		}
		HashSet<uint> scope = new HashSet<uint>(moduleIds);
		List<SevResultSubscribe> matched = new List<SevResultSubscribe>();
		lock (ResultSubscriptions)
		{
			foreach (SevResultSubscribe item in ResultSubscriptions.Values)
			{
				if (!scope.Contains(item.SubModuleId) && !scope.Contains(item.PubModuleId))
				{
					continue;
				}
				// 方案已换、模块已删的残留项不再返回。
				if (!solution.AllModules.ContainsKey(item.SubModuleId))
				{
					continue;
				}
				matched.Add(item);
			}
			LogHelper.Debug($"[订阅查询] 请求模块={string.Join(",", moduleIds)} 订阅表={ResultSubscriptions.Count} 命中={matched.Count} 已知模块={solution.AllModules.Count}");
		}
		return matched;
	}

	/// <summary>删除某模块输入端口上的订阅（原厂 IMVS_DeleteIOBeSubscribedByParams）。</summary>
	public bool DeleteIoSubscribedByParams(uint moduleId, string ioName)
	{
		List<string> removed = new List<string>();
		lock (ResultSubscriptions)
		{
			foreach (KeyValuePair<string, SevResultSubscribe> pair in ResultSubscriptions)
			{
				if (pair.Value.SubModuleId != moduleId)
				{
					continue;
				}
				if (!string.IsNullOrEmpty(ioName) && pair.Value.SubInput != ioName)
				{
					continue;
				}
				removed.Add(pair.Key);
			}
			foreach (string key in removed)
			{
				ResultSubscriptions.Remove(key);
			}
		}
		if (removed.Count == 0)
		{
			return false;
		}
		if (string.IsNullOrEmpty(ioName))
		{
			foreach (SevIO input in FindPorts(moduleId, isInput: true))
			{
				input.InitRelateIO(null);
			}
		}
		else
		{
			FindPort(moduleId, ioName, isInput: true)?.InitRelateIO(null);
		}
		return true;
	}

	/// <summary>
	/// 按原厂 Subscribe 语义建立端口关联：叶子对叶子直接关联；组合端口按同序子端口逐个关联
	/// （<c>SevModule.Subscribe</c> 的组合分支就是这么做的）。返回 true 表示至少有一个叶子建立了关联。
	/// </summary>
	public static bool ApplyPortRelation(SevIO input, SevIO output)
	{
		if (input == null)
		{
			return false;
		}
		if (input.IsLeafNode)
		{
			input.InitRelateIO(output != null && output.IsLeafNode ? output : null);
			return input.RelateIO != null;
		}
		if (output == null || input.Childs == null || output.Childs == null
			|| input.Childs.Count != output.Childs.Count)
		{
			return false;
		}
		bool any = false;
		for (int i = 0; i < input.Childs.Count; i++)
		{
			any |= ApplyPortRelation(input.Childs[i], output.Childs[i]);
		}
		return any;
	}

	/// <summary>按模块 ID + 端口名找叶子端口（端口名是叶子名，与订阅表一致）。</summary>
	private static SevIO FindPort(uint moduleId, string portName, bool isInput)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null || string.IsNullOrEmpty(portName)
			|| !solution.AllModules.TryGetValue(moduleId, out SevModule module))
		{
			return null;
		}
		SevIOCollection ports = isInput ? module.Inputs : module.Outputs;
		return ports?.GetLeafIO(portName);
	}

	/// <summary>取模块某侧的全部叶子端口。</summary>
	private static IEnumerable<SevIO> FindPorts(uint moduleId, bool isInput)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null || !solution.AllModules.TryGetValue(moduleId, out SevModule module))
		{
			return Array.Empty<SevIO>();
		}
		SevIOCollection ports = isInput ? module.Inputs : module.Outputs;
		return ports == null ? Array.Empty<SevIO>() : ports.GetAllLeafIO();
	}

	public bool TryFillExecutableProcessList(IntPtr buffer)
	{
		return FillProcessList(buffer, onlyExecutable: true);
	}

	/// <summary>全部流程列表（原厂 IMVS_GetAllProcessList）：不过滤禁用流程，客户端据此重建方案根节点。</summary>
	public bool TryFillProcessList(IntPtr buffer)
	{
		return FillProcessList(buffer, onlyExecutable: false);
	}

	private bool FillProcessList(IntPtr buffer, bool onlyExecutable)
	{
		if (buffer == IntPtr.Zero)
		{
			return false;
		}
		// 原厂流程表由服务端持有：新建方案时客户端还没有投影节点，从客户端取会得到空表，
		// 导致客户端建不出流程投影（表现为新建方案后没有流程、画布空白）。
		List<SevEngineModule> procedures = new List<SevEngineModule>();
		foreach (SevEngineModule module in SevEngineWorld.Instance.Modules.Values)
		{
			if (module.ModuleType == 1u && (!onlyExecutable || !module.Forbidden))
			{
				procedures.Add(module);
			}
		}
		procedures.Sort((a, b) => a.Id.CompareTo(b.Id));
		int count = Math.Min(procedures.Count, MaxProcessCount);
		ImvsSdkDefine.IMVS_PROCESS_INFO_LIST list = new ImvsSdkDefine.IMVS_PROCESS_INFO_LIST
		{
			nNum = (uint)count,
			astProcessInfo = new ImvsSdkDefine.IMVS_PROCESS_INFO[MaxProcessCount],
			nReserved = new uint[4]
		};
		for (int i = 0; i < count; i++)
		{
			SevEngineModule procedure = procedures[i];
			list.astProcessInfo[i] = new ImvsSdkDefine.IMVS_PROCESS_INFO
			{
				nProcID = procedure.Id,
				strProcName = Utf8Fix(procedure.Name ?? string.Empty, 64),
				nModuleType = procedure.ModuleType,
				strProcGUID = Utf8Fix(string.Empty, 256),
				nInitErrorCode = 0,
				nReserved = new uint[4]
			};
		}
		Marshal.StructureToPtr(list, buffer, false);
		return true;
	}

	public bool TryFillFirstLayerTree(uint objectId, uint objectType, IntPtr buffer)	{
		if (buffer == IntPtr.Zero)
		{
			return false;
		}
		List<SevEngineModule> children = EngineChildren(objectId);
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

	public IList<SevModuleIoPort> GetModuleIoPorts(uint moduleId, int ioClass)
	{
		SevEngineModule module = SevEngineWorld.Instance.Get(moduleId);
		if (module == null)
		{
			return null;
		}
		// 引擎侧端口表就是权威声明（创建时已从包内 XML 装入），这里按类转回平台描述结构。
		List<SevEnginePort> ports = ioClass == 1 ? module.Inputs : module.Outputs;
		return ToIoPorts(ports);
	}

	private static IList<SevModuleIoPort> ToIoPorts(List<SevEnginePort> ports)
	{
		List<SevModuleIoPort> result = new List<SevModuleIoPort>(ports.Count);
		foreach (SevEnginePort port in ports)
		{
			SevModuleIoPort item = new SevModuleIoPort
			{
				Name = port.Name,
				TypeName = port.TypeName,
				IsCombination = !port.IsLeaf,
				IsForce = port.IsForce,
				IsPrefer = port.IsPrefer,
				ExtraData = port.ExtraData
			};
			foreach (SevEnginePort child in port.Children)
			{
				item.Children.Add(ToIoPort(child));
			}
			result.Add(item);
		}
		return result;
	}

	private static SevModuleIoPort ToIoPort(SevEnginePort port)
	{
		SevModuleIoPort item = new SevModuleIoPort
		{
			Name = port.Name,
			TypeName = port.TypeName,
			IsCombination = !port.IsLeaf,
			IsForce = port.IsForce,
			IsPrefer = port.IsPrefer,
			ExtraData = port.ExtraData
		};
		foreach (SevEnginePort child in port.Children)
		{
			item.Children.Add(ToIoPort(child));
		}
		return item;
	}

	public bool TryGetUIParam(uint moduleId, string key, out byte[] value)
	{
		value = null;
		if (!ModuleParamTableExists(moduleId))
		{
			return false;
		}
		return SevEngineWorld.Instance.UiParams(moduleId).TryGetValue(key, out value);
	}

	public bool SetUIParam(uint moduleId, string key, byte[] value)
	{
		if (!ModuleParamTableExists(moduleId))
		{
			return false;
		}
		SevEngineWorld.Instance.UiParams(moduleId)[key] = value;
		SevSolution.MarkModified();
		return true;
	}

	/// <summary>
	/// 参数表可写判定：模块已登记引擎表、已进方案对象图，或正处于构造期。
	/// 构造期（模块 ctor 写默认参数）服务端还没有该节点，参数按 ID 暂存在引擎表，登记时并入。
	/// 对象图判定走 <see cref="SevSolution.GetModule"/>：它把方案根对象（原厂 <c>VmSolution.ID</c> = 70000）
	/// 也算在内。流程刷新就绪状态时经 <c>SevModuleSet.RecordToUnReady</c> 往根对象写 `IsReady`
	/// （与 <c>VmModule.cs:2908/3815</c> 同一路径），此前只查 <c>AllModules</c>，根对象不在表里，
	/// 写入被判拒绝并回 <c>0xE000000D</c>，把 <c>LoadModules</c> 的收尾整段打断。
	/// </summary>
	private static bool ModuleParamTableExists(uint moduleId)
	{
		return SevEngineWorld.Instance.Get(moduleId) != null
			|| SevSolution.Instance?.GetModule(moduleId) != null
			|| SevEngineWorld.Instance.IsConstructing(moduleId);
	}

	public bool DeleteUIParam(uint moduleId, string key)
	{
		SevModule module = FindModule(moduleId);
		if (module == null)
		{
			return false;
		}
		module.UIParams.Remove(key);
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

	public bool TryGetParamValue(uint moduleId, string key, out string value)
	{
		value = null;
		// 通信模块 11000 的 GetProxyInitPort 由网关引擎运行时给值：原厂该参数不在模块 XML 声明内，
		// 由原生 CommManagerModule 的 GetParam 在运行时提供（验收文档第 105 节；界面侧
		// GlobalCommunication.xaml.cs:621 读它建 GW-PlatformSDK 客户端）。引擎未初始化时按参数不存在处理。
		if (moduleId == SevSolution.CommManagerModuleId
			&& string.Equals(key, SevGatewayEngine.ProxyInitPortParameterName, StringComparison.Ordinal))
		{
			value = SevGatewayEngine.GetProxyInitPort();
			return value != null;
		}
		// 与界面参数/二进制参数同源：参数表挂在引擎世界（按对象 ID）。
		// 服务端不建方案对象图，只按文件还原引擎表；查对象图会一律返回「参数不存在」，
		// 参数页与界面显示（如 ImageSourceType）随之全空。
		SevEngineModule engine = SevEngineWorld.Instance.Get(moduleId);
		if (engine == null)
		{
			return false;
		}
		return engine.Parameters.TryGetValue(key, out value);
	}

	public bool SetParamValue(uint moduleId, string key, string value)
	{
		SevEngineModule engine = SevEngineWorld.Instance.Get(moduleId);
		if (engine == null)
		{
			LogHelper.Error($"设置参数：引擎表里找不到模块 id={moduleId}，参数={key}");
			return false;
		}
		engine.Parameters[key] = value;
		SevSolution.MarkModified();
		// 业务钩子仍交给对象图里的模块实例（如图像源 AddImage 回写图片列表）。
		// 两进程下服务端只有引擎表、没有模块实例，这里为 null 属已知边界，不伪造实例。
		FindModule(moduleId)?.NotifyParamChanged(key, value);
		return true;
	}

	public bool TryGetBinaryParam(uint moduleId, string key, out byte[] value)
	{
		value = null;
		if (!ModuleParamTableExists(moduleId))
		{
			return false;
		}
		// 通信模块（11000）的读命令：原厂内核按 ReadData-{dev}#{addr} 从网关数据队列取设备字节
		//（键格式证据 ReadDatasModule.dll 字符串表 ReadData-%d#/ReadData-%d，ReadDatasModule.cs:18）。
		// 模块 11000 与网关引擎同处本进程（原厂口径，验收文档第 105 节），键直接落到网关运行时读设备；
		// 非法键、模块/设备不存在、未连接、读失败一律按失败处理，不返回空数组冒充成功。
		if (moduleId == SevSolution.CommManagerModuleId && SevGatewayEngine.IsCommReadKey(key))
		{
			int readCode = SevGatewayEngine.ReadCommKey(key, out byte[] deviceData);
			if (readCode != 0)
			{
				LogHelper.Error($"[通信读] 键 {key} 未能读到设备数据（网关返回 0x{readCode:X8}）。");
				return false;
			}
			value = deviceData ?? Array.Empty<byte>();
			return true;
		}
		return SevEngineWorld.Instance.BinaryParams(moduleId).TryGetValue(key, out value);
	}

	public bool SetBinaryParam(uint moduleId, string key, byte[] value)
	{
		if (!ModuleParamTableExists(moduleId))
		{
			return false;
		}
		// 通信模块（11000）的写命令：原厂由平台内核拼 WriteXxx-{dev}#{addr} 后作为模块 11000 的
		// 二进制参数名下发（证据 iMVS-6000PlatformSDK.dll CClientManager::PF_SetBinaryData，
		// 验收文档第 105 节）。模块 11000 与网关引擎同处本进程，键直接落到网关运行时写设备；
		// 非法键、模块/设备不存在、未连接、传输失败一律按失败处理，不落库、不返回成功。
		if (moduleId == SevSolution.CommManagerModuleId && SevGatewayEngine.IsCommWriteKey(key))
		{
			int writeCode = SevGatewayEngine.WriteCommKey(key, value);
			if (writeCode != 0)
			{
				LogHelper.Error($"[通信写] 键 {key} 未能写到设备（网关返回 0x{writeCode:X8}）。");
				return false;
			}
		}
		SevEngineWorld.Instance.BinaryParams(moduleId)[key] = value;
		SevSolution.MarkModified();
		// 落库后通知模块：原厂由服务端解释二进制写入的业务含义（匹配类的模型增删改命令都走二进制参数）。
		FindModule(moduleId)?.NotifyBinaryParamChanged(key);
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

	public bool TryQueryModuleResults(uint moduleId, uint executeCount, int index, int requestNum,
		out IList<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> results, out int totalNum)
	{
		results = SevModuleResultCache.Query(moduleId, executeCount, index, requestNum, out totalNum);
		return FindModule(moduleId) != null;
	}

	/// <summary>
	/// 取模块全部运行参数（原厂 <c>IMVS_GetParamList</c>）：服务端参数表 = 由
	/// <c>IMVS_SetParamValue</c> 写入过的键值，本产品对应引擎参数表（模块创建时已灌入声明默认值）。
	/// </summary>
	public bool TryGetModuleParams(uint moduleId, out IList<KeyValuePair<string, string>> parameters)
	{
		parameters = null;
		SevModule module = FindModule(moduleId);
		if (module == null)
		{
			return false;
		}
		// 先快照再返回：调用方（撤销/重做、配置比对）会长时间持有该列表，
		// 不能直接暴露引擎参数表，避免后续参数写入影响已取到的快照。
		List<KeyValuePair<string, string>> snapshot = new List<KeyValuePair<string, string>>();
		foreach (KeyValuePair<string, string> pair in module.ParamValues)
		{
			snapshot.Add(pair);
		}
		parameters = snapshot;
		return true;
	}

	/// <summary>
	/// 清空模块历史结果（原厂 <c>CModuleRstCache::ClearModuleHistoryResult</c>）：
	/// 原厂只清空记录、保留每条模块的保留上限（ModuleFrame/02269_1800ce670:51-53），
	/// 对不在缓存树里的模块返回 <c>0xE0000007</c>（同文件:37-45），此处按模块存在性判定。
	/// </summary>
	public bool TryClearModuleResults(uint moduleId)
	{
		if (FindModule(moduleId) == null)
		{
			return false;
		}
		SevModuleResultCache.Clear(moduleId);
		return true;
	}

	/// <summary>
	/// 关闭方案：丢弃引擎侧方案对象图与结果缓存（原厂 <c>IMVS_CloseSolution</c> 的服务端清空动作）。
	/// </summary>
	/// <remarks>
	/// 打开方案时加载器已经会 <c>SevEngineWorld.Reset</c>；关闭时此前没有对应清理，
	/// 引擎节点与模块结果会残留到下一次打开（模块 ID 复用时可能串结果）。
	/// <c>ClearAll</c> 同时释放图像共享内存槽与上报白名单。
	/// </remarks>
	public bool TryCloseSolution()
	{
		SevEngineWorld.Instance.Reset();
		SevModuleResultCache.ClearAll();
		return true;
	}

	/// <summary>设置模块的图像结果缓冲槽数（原厂 <c>IMVS_PF_SetImageBufferNodeNum</c>）。</summary>
	public bool TrySetImageBufferNodeCount(uint moduleId, uint nodeCount)
	{
		if (FindModule(moduleId) == null || nodeCount == 0u)
		{
			return false;
		}
		SevResultSharedMemory.SetBufferNodeCount(moduleId, (int)nodeCount);
		return true;
	}

	/// <summary>
	/// 取模块最近一次上报的运行状态（原厂 <c>IMVS_QueryModuleRunningState</c>）。
	/// </summary>
	/// <remarks>
	/// 原厂由服务端保存每次上报的状态；本方等价物是 <see cref="SevModule.SetModuleState"/> 留在模块上的
	/// <c>IsRunOK</c> 与三段耗时。状态号按原厂回读可逆映射：成功 → 0/1、失败 → 1/0、未运行过 → 3/0
	/// （ModuleFrame 结果状态与 VmSolution.SetValue 的同一套 0/1/2/3/5 语义）。
	/// <para>
	/// 结果必须与入参 <b>逐个对应</b>：客户端按 <c>pstModuleStatuInfo[num]</c> 下标回填到第 num 个模块
	/// （SevModuleSet 建投影后的状态恢复），少一项就会错位。
	/// </para>
	/// <para>
	/// <c>bIsSelfRun</c> 平台侧未留存，按 0 上报；客户端读取该结构时只用状态与耗时。
	/// </para>
	/// </remarks>
	public bool TryGetModuleRunningStates(uint[] moduleIds, out IList<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO> states)
	{
		states = null;
		if (moduleIds == null)
		{
			return false;
		}
		List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO> list =
			new List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO>(moduleIds.Length);
		foreach (uint moduleId in moduleIds)
		{
			SevModule module = FindModule(moduleId);
			bool? runOk = module?.IsRunOK;
			list.Add(new ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO
			{
				nModuleID = moduleId,
				nModuProcessStatus = !runOk.HasValue ? 3u : (runOk.Value ? 0u : 1u),
				nModuleStatus = runOk == true ? 1u : 0u,
				fModuleTime = module?.ModuleTime ?? 0f,
				fAlgorithmTime = module?.AlgorithmTime ?? 0f,
				fProcessTime = module?.ProcessTime ?? 0f,
				bIsSelfRun = 0
			});
		}
		states = list;
		return true;
	}

	public bool TryGetModuleProcessId(uint moduleId, out uint processId)
	{
		processId = 0u;
		SevModule module = FindModule(moduleId);
		if (module == null)
		{
			return false;
		}
		processId = module.Root?.ID ?? module.ID;
		return true;
	}

	public IList<KeyValuePair<uint, string>> GetProcesses()
	{
		List<KeyValuePair<uint, string>> result = new List<KeyValuePair<uint, string>>();
		SevSolution solution = SevSolution.Instance;
		if (solution?.Modules == null)
		{
			return result;
		}
		foreach (SevModule module in solution.Modules)
		{
			if (module is SevProcedure procedure)
			{
				result.Add(new KeyValuePair<uint, string>(procedure.ID, procedure.Name));
			}
		}
		return result;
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
		try
		{
			SevSolutionFileStore.Save(solution, path);
		}
		catch
		{
			// 失败也要发保存结束（status=1），否则客户端 SyncSaveSolution 会一直等。
			SevPlatformHostBackend.NotifySolutionSaveEnd(path, 1u);
			throw;
		}
		SevPlatformHostBackend.NotifySolutionSaveEnd(path, 0u);
		// 与客户端 Save 成功后的口径一致（SevSolution.Export → ClearModified）、也与加载后一致：
		// 落盘成功即视为无修改。不清的话 1078 读到的仍是 1，关闭方案会再提示保存。
		SevSolution.ClearModified();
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
			// 加载成功后把当前方案路径写回：状态栏与「最近打开方案」都读这一处，
			// 原厂由服务端在加载结束时回填（VmSolution.SolutionPath）。
			solution.ModuleFilePath = path;
			// 方案路径/密码由宿主在加载回调里按原有流程写回，这里只重置修改标记。
			SevSolution.ClearModified();
			// 服务端没有界面去触发模块懒加载（客户端靠界面第一次访问 Modules），
			// 而执行链遍历的是模块实例、不是数据表。原厂服务端加载方案即装载各模块程序集，
			// 这里照同一口径主动建，否则执行只走空图（实测耗时 1.4ms、无结果缓存）。
			BuildModuleInstancesForExecution(solution);
			// 原厂由服务端在加载完成后上报 IMVS_SOLUTION_LOAD_END_INFO；进程内模式就在本进程上报。
			SevPlatformHostBackend.NotifySolutionLoadEnd(path, 0u);
		}
		return flag;
	}

	/// <summary>
	/// 服务端加载后建模块实例（原厂服务端装载 Module(sp)/x64 下的模块程序集）。
	/// 与客户端同源：都走 SevModuleSet.LoadModules 从引擎树建投影，只是触发时机不同——
	/// 客户端由界面首次访问 Modules 触发，服务端在这里主动触发。
	/// </summary>
	private static void BuildModuleInstancesForExecution(SevSolution solution)
	{
		SevModuleCollection<SevModule> procedures = solution.Modules;
		if (procedures == null)
		{
			return;
		}
		foreach (SevModule procedure in procedures.ToList())
		{
			if (procedure is SevModuleSet set)
			{
				// 访问 Modules 即触发该流程的 LoadModules（模块 DLL 反射实例化）。
				_ = set.Modules;
			}
		}
	}

	/// <summary>方案校验：容器可读即视为有效；本产品方案文件不带密码。</summary>
	public bool TryValidateSolution(string path, out bool hasPassword, out bool validFormat)
	{
		hasPassword = false;
		validFormat = SevSolutionFileStore.Validate(path);
		return validFormat;
	}

	/// <summary>方案版本：读文件记录的产品版本与当前产品版本（原厂 IMVS_GetSolutionVersion）。</summary>
	public bool TryGetSolutionVersion(string path, out string targetVersion, out string currentVersion)
	{
		return SevSolutionFileStore.TryReadProductVersion(path, out targetVersion, out currentVersion);
	}

	/// <summary>当前方案路径与密码（原厂 IMVS_GetSolutionPath）。</summary>
	public bool TryGetSolutionPath(out string path, out string password)
	{
		SevSolution solution = SevSolution.Instance;
		path = solution?.SolutionPath ?? string.Empty;
		password = solution?.PlatformPassword ?? string.Empty;
		return solution != null;
	}

	/// <summary>保存到当前方案路径（原厂 IMVS_LightSaveSolution）。</summary>
	public bool TryLightSaveSolution()
	{
		SevSolution solution = SevSolution.Instance;
		if (solution == null || string.IsNullOrEmpty(solution.SolutionPath))
		{
			return false;
		}
		try
		{
			SevSolutionFileStore.Save(solution, solution.SolutionPath);
			SevSolution.ClearModified();
			return true;
		}
		catch (System.IO.IOException ex)
		{
			LogHelper.Error($"轻量保存方案失败:{solution.SolutionPath} {ex.Message}");
			return false;
		}
		catch (System.UnauthorizedAccessException ex)
		{
			LogHelper.Error($"轻量保存方案无写入权限:{solution.SolutionPath} {ex.Message}");
			return false;
		}
	}

	/// <summary>流程/组导出文件的版本（原厂 IMVS_GetPrcVersion / IMVS_GetGroVersion）。</summary>
	public bool TryGetFileVersion(string path, out string version)
	{
		version = null;
		if (!SevSolutionFileStore.TryReadProductVersion(path, out string targetVersion, out string _))
		{
			return false;
		}
		version = targetVersion;
		return true;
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

	/// <summary>结果上报开关（原厂 IMVS_SetReportModuleResult_V2 / SetAll / SetNone）。</summary>
	public bool SetReportModuleResult(int mode, uint moduleId, bool enable)
	{
		switch (mode)
		{
			case 1:
				SevResultReportSwitch.SetAll(false);
				return true;
			case 2:
				SevResultReportSwitch.SetAll(true);
				return true;
			case 3:
				// 0 是合法模块 ID（原厂 ID 从 0 起），不做 0 判空。
				SevResultReportSwitch.SetOne(moduleId, enable);
				return true;
			default:
				return false;
		}
	}

	/// <summary>结果上报白名单（原厂 IMVS_SetReportModuleResult）。</summary>
	public bool SetReportModuleWhitelist(uint[] moduleIds)
	{
		SevResultReportSwitch.SetWhitelist(moduleIds);
		return true;
	}

	/// <summary>
	/// 查询某模块当前是否上报结果（原厂 PF_GetCallBackModuResStatus 的 nCallBackFlag，
	/// 服务端 SM_GetModuleState 命令 1039 回答）。与上面的 Set 走同一份开关。
	/// </summary>
	public bool IsReportModuleResultEnabled(uint moduleId)
	{
		return SevResultReportSwitch.ShouldReport(moduleId);
	}

	/// <summary>
	/// 脚本上报数据（原厂 <c>IMVS_ReportData</c>）：转给平台脚本上报回调。
	/// 该回调是客户端可见的唯一脚本上报通道（<c>SevSolution.OnGlobalScriptReportCallBack</c>）。
	/// </summary>
	public bool TryReportGlobalScriptData(ImvsSdkDefine.IMVS_GLOBALSCRIPT_REPORTDATA_INFO info)
	{
		SevSolution.MSolutionManager_OnGlobalScriptRecvDataCallBack(info);
		return true;
	}

	/// <summary>启动脚本引擎（原厂 IMVS_StartGlobalScript）。</summary>
	public bool TryStartGlobalScript(IntPtr sdkHandle)
	{
		return SunEyeVision.GlobalScript.SevGlobalScriptHost.Start(sdkHandle) == 0;
	}

	/// <summary>打开脚本界面（原厂 IMVS_OpenGlobalScriptInteface）。</summary>
	public bool TryOpenGlobalScript()
	{
		return SunEyeVision.GlobalScript.SevGlobalScriptHost.OpenInterface() == 0;
	}

	/// <summary>脚本执行一次（原厂 IMVS_ExecuteOnce4GlobalScript）。</summary>
	public bool TryRunGlobalScriptOnce()
	{
		return SunEyeVision.GlobalScript.SevGlobalScriptHost.RunOnce() == 0;
	}

	/// <summary>脚本连续执行（原厂 IMVS_ContinousRunStart4GlobalScript）。</summary>
	public bool TryStartGlobalScriptContinuous()
	{
		return SunEyeVision.GlobalScript.SevGlobalScriptHost.StartContinuous() == 0;
	}

	/// <summary>停止脚本（原厂 IMVS_StopExecute4GlobalScript）。</summary>
	public bool TryStopGlobalScript()
	{
		return SunEyeVision.GlobalScript.SevGlobalScriptHost.Stop() == 0;
	}

	/// <summary>下发脚本参数（原厂 IMVS_SetParamValue4GlobalScript）。</summary>
	public bool TrySetGlobalScriptParam(string data)
	{
		return SunEyeVision.GlobalScript.SevGlobalScriptHost.SetParams(data) == 0;
	}

	/// <summary>读取脚本参数（原厂 IMVS_GetParamValue4GlobalScript）。</summary>
	public bool TryGetGlobalScriptParam(string request, out string response)
	{
		return SunEyeVision.GlobalScript.SevGlobalScriptHost.GetParams(request, out response) == 0;
	}

	/// <summary>脚本随方案加载（原厂 LoadSolution 命令）。</summary>
	public bool TryLoadGlobalScriptSolution(string filePath)
	{
		return SunEyeVision.GlobalScript.SevGlobalScriptHost.LoadSolution(filePath) == 0;
	}

	/// <summary>脚本随方案保存（原厂 SaveSolution 命令）。</summary>
	public bool TrySaveGlobalScriptSolution(out string filePath)
	{
		return SunEyeVision.GlobalScript.SevGlobalScriptHost.SaveSolution(out filePath) == 0;
	}

	/// <summary>
	/// 工具模型/模板导入（原厂 <c>IMVS_ImportModuleData</c>）。
	/// 框架只负责按模块投递；格式解释与校验在工具的 ImportModelData，未实现即失败。
	/// </summary>
	public bool TryImportModuleData(uint moduleId, uint dataType, IList<byte[]> items)
	{
		SevModule module = FindModule(moduleId);
		if (module == null || items == null || items.Count == 0)
		{
			return false;
		}
		foreach (byte[] item in items)
		{
			if (item == null || !module.ImportModelData(dataType, item))
			{
				return false;
			}
		}
		return true;
	}

	/// <summary>
	/// 填充全部全局模块（原厂 <c>IMVS_GetAllGlobalModule</c>）。
	/// 判据与原厂一致：服务端对象图里的全局变量模块（<c>ModuleType == 5</c>，
	/// 与 <c>SevSolution.GetSelfExternNode</c> 的 [UserVar] 解析、<c>SevModuleExtern.SetLinkWithVar</c> 同判据）。
	/// 只读引擎世界：客户端 <c>SevSolution.AllModules</c> 在 <c>Modules</c> 懒加载期间回读会形成
	/// 「Modules → LoadModules → LoadGlobleModules → AllModules → Modules」递归（System.StackOverflowException）。
	/// </summary>
	public bool TryFillGlobalModuleList(IntPtr buffer)
	{
		if (buffer == IntPtr.Zero)
		{
			return false;
		}
		SevEngineWorld world = SevEngineWorld.Instance;
		List<SevEngineModule> globals = new List<SevEngineModule>();
		foreach (SevEngineModule module in world.Modules.Values)
		{
			if (module != null && module.ModuleType == 5u)
			{
				globals.Add(module);
				if (globals.Count >= MaxNodeCount)
				{
					break;
				}
			}
		}
		globals.Sort((a, b) => a.Id.CompareTo(b.Id));
		ImvsSdkDefine.IMVS_MODULE_INFO_LIST list = new ImvsSdkDefine.IMVS_MODULE_INFO_LIST
		{
			nNum = (uint)globals.Count,
			astModuleInfo = new ImvsSdkDefine.IMVS_MODULE_INFO[MaxNodeCount],
			nReserved = new uint[4]
		};
		for (int i = 0; i < list.astModuleInfo.Length; i++)
		{
			list.astModuleInfo[i].strDisplayName = new byte[256];
			list.astModuleInfo[i].strModuleName = new byte[64];
			list.astModuleInfo[i].strModuleGUID = new byte[256];
			list.astModuleInfo[i].nReserved = new uint[4];
		}
		for (int i = 0; i < globals.Count; i++)
		{
			SevEngineModule module = globals[i];
			list.astModuleInfo[i] = new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				nNodeID = module.Id,
				strDisplayName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(module.Name ?? string.Empty, 256),
				strModuleName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(module.ModuleTypeName ?? string.Empty, 64),
				nModuleType = module.ModuleType,
				nProcessID = module.ParentId,
				strModuleGUID = new byte[256],
				nReserved = new uint[4]
			};
		}
		Marshal.StructureToPtr(list, buffer, false);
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

	/// <summary>引擎侧直接子节点（原厂服务端按自己的模块表回答 GetFirstLayerModuleTree）。</summary>
	private static List<SevEngineModule> EngineChildren(uint parentId)
	{
		return SevEngineWorld.Instance.Children(parentId);
	}

	/// <summary>引擎侧模块描述（原厂 IMVS_MODULE_INFO 由服务端模块表填充）。</summary>
	private static ImvsSdkDefine.IMVS_MODULE_INFO MakeModuleInfo(SevEngineModule module)
	{
		return new ImvsSdkDefine.IMVS_MODULE_INFO
		{
			nNodeID = module.Id,
			strDisplayName = Utf8Fix(module.Name, 256),
			strModuleName = Utf8Fix(module.ModuleTypeName ?? string.Empty, 64),
			nProcessID = module.ParentId,
			nModuleType = module.ModuleType,
			strModuleGUID = Utf8Fix(string.Empty, 256),
			nReserved = new uint[4]
		};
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

	private static ImvsSdkDefine.IMVS_MODULE_INFO MakeModuleInfo(ISevModule module)
	{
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

	/// <summary>
	/// 收集某个执行号下的模块结果（服务端回传客户端用）。
	/// 记录来自结果缓存（原厂 <c>CModuleRstCache</c>），字段与原厂结果结构一一对应；
	/// 图像项只带共享内存名与长度，不带像素。
	/// </summary>
	public SevPlatformResultPayload BuildExecutionResult(uint processId, uint executeCount, bool isNormal)
	{
		List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> records =
			SevModuleResultCache.QueryByExecuteCount(executeCount);
		if (records.Count == 0)
		{
			return null;
		}
		SevSolution solution = SevSolution.Instance;
		SevPlatformResultPayload payload = new SevPlatformResultPayload
		{
			ProcessId = processId,
			ExecuteCount = executeCount,
			Normal = isNormal
		};
		foreach (ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data record in records)
		{
			if (solution?.AllModules != null
				&& solution.AllModules.TryGetValue(record.nModuleID, out SevModule module)
				&& module?.Root != null
				&& module.Root.ID != processId)
			{
				continue;
			}
			payload.Modules.Add(ToModuleResultPayload(record));
		}
		return payload.Modules.Count == 0 ? null : payload;
	}

	private static SevPlatformModuleResultPayload ToModuleResultPayload(
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data record)
	{
		SevPlatformModuleResultPayload module = new SevPlatformModuleResultPayload
		{
			ModuleId = record.nModuleID,
			Status = record.nStatus,
			ErrorCode = record.nErrorCode,
			ExecuteCount = record.nExecuteCount,
			IsSelfExecute = record.bIsSelfExecute,
			ModuleTime = record.fModuleTime,
			AlgorithmTime = record.fAlgorithmTime
		};
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data[] items = record.pInfo;
		if (items == null)
		{
			return module;
		}
		foreach (ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data item in items)
		{
			SevPlatformResultItemPayload payload = new SevPlatformResultItemPayload
			{
				Name = item.strParamName,
				Type = item.nParamType,
				ValueStatus = item.nValueStatus,
				ValueNum = item.nValueNum
			};
			switch (item.nParamType)
			{
				case 1:
					payload.Ints = item.pIntValue;
					break;
				case 2:
					payload.Floats = item.pFloatValue;
					break;
				case 7:
					payload.Doubles = item.pDoubleValue;
					break;
				case 3:
					payload.Strings = item.pStringValue == null
						? Array.Empty<string>()
						: Array.ConvertAll(item.pStringValue, value => value.strValue);
					break;
				case 6:
					payload.Bytes = item.pByteValue == null
						? Array.Empty<byte[]>()
						: Array.ConvertAll(item.pByteValue, value => value.hexValue ?? Array.Empty<byte>());
					break;
				case 4:
				case 5:
					ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[] chunks =
						item.nParamType == 4 ? item.pImageValue : item.pChunkValue;
					if (chunks != null && chunks.Length > 0)
					{
						payload.Chunks = new List<SevPlatformChunkPayload>(chunks.Length);
						foreach (ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk in chunks)
						{
							payload.Chunks.Add(new SevPlatformChunkPayload
							{
								Name = chunk.MemoryAddress,
								Length = (uint)chunk.DataLength,
								UseRealData = chunk.MemoryType
							});
						}
					}
					break;
			}
			module.Items.Add(payload);
		}
		return module;
	}

	/// <summary>
	/// 把服务端回传的模块结果按原厂回灌入口交回本地对象图。
	/// 图像项按共享内存名还原（<c>nUseRealData = 2</c>），像素由客户端按名读取，
	/// 与单进程时服务端写、客户端读共享内存是同一条路径。
	/// </summary>
	public void ApplyExecutionResult(SevPlatformResultPayload payload)
	{
		if (payload?.Modules == null)
		{
			return;
		}
		foreach (SevPlatformModuleResultPayload module in payload.Modules)
		{
			List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data> items =
				new List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data>(module.Items?.Count ?? 0);
			if (module.Items != null)
			{
				foreach (SevPlatformResultItemPayload item in module.Items)
				{
					items.Add(ToResultItemData(item));
				}
			}
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data record =
				new ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data
				{
					nModuleID = module.ModuleId,
					nStatus = module.Status,
					nErrorCode = module.ErrorCode,
					nExecuteCount = module.ExecuteCount,
					bIsSelfExecute = module.IsSelfExecute,
					fModuleTime = module.ModuleTime,
					fAlgorithmTime = module.AlgorithmTime,
					pInfo = items.ToArray(),
					nResultNum = items.Count,
					dtEndTime = DateTime.Now
				};
			// 客户端本进程的结果缓存就是「历史结果」查询的来源：原厂 IMVS_QueryModuleHistoryResult
			// 是同进程直接取 CModuleRstCache，不另发远端命令（05425_18064c790:15-45）。
			// 两进程下客户端不执行算法，缓存只能由服务端回传的这批结果写入。
			SevModuleResultCache.Add(module.ModuleId, record);
			SevSolution.MModuleManager_OnModuleResultCallBack(record);
			// 节点状态条绑的是模块 IsRunOK，原厂由客户端查模块状态（IMVS_GetModuleState）写入；
			// 结果结构里的 nStatus 就是同一个模块状态（1 = 成功），两进程下按它写回，
			// 与单进程时服务端 SetModuleState 的结果一致。
			if (SevSolution.Instance?.AllModules != null
				&& SevSolution.Instance.AllModules.TryGetValue(module.ModuleId, out SevModule target)
				&& target != null)
			{
				target.IsRunOK = module.Status == 1u;
			}
		}
		// 「一轮结束」的工作状态由服务端在 ExecuteProcedure 的 finally 里推一次 2003
		// （SevPlatformHost.ExecuteProcedure：先 ReportIdle 推状态、再广播结果），客户端不在结果分发后另行合成；
		// 合成会与推送各触发一次 UpdateRender，第二次交换拿到空仓库并把刚画好的形状清掉
		// （实测：同一执行号两次「图像设置完成」，第二次形状条数=0）。
	}

	/// <summary>模块 → 所属流程（沿 Parent 链向上找 SevProcedure）。</summary>
	private static ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data ToResultItemData(
		SevPlatformResultItemPayload item)
	{
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data data =
			new ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data
			{
				strParamName = item.Name,
				nParamType = item.Type,
				nValueStatus = item.ValueStatus,
				nValueNum = item.ValueNum,
				nReserved = new uint[4]
			};
		switch (item.Type)
		{
			case 1:
				data.pIntValue = item.Ints ?? Array.Empty<int>();
				break;
			case 2:
				data.pFloatValue = item.Floats ?? Array.Empty<float>();
				break;
			case 7:
				data.pDoubleValue = item.Doubles ?? Array.Empty<double>();
				break;
			case 3:
				data.pStringValue = item.Strings == null
					? Array.Empty<ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX>()
					: Array.ConvertAll(item.Strings, value => new ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX
					{
						strValue = value ?? string.Empty,
						nReserved = new uint[4]
					});
				break;
			case 6:
				data.pByteValue = item.Bytes == null
					? Array.Empty<ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX_Data>()
					: Array.ConvertAll(item.Bytes, value => new ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX_Data
					{
						hexValue = value ?? Array.Empty<byte>()
					});
				break;
			case 4:
			case 5:
				int count = item.Chunks?.Count ?? 0;
				ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[] chunks =
					new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[count];
				for (int i = 0; i < count; i++)
				{
					chunks[i] = new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data();
					if (!string.IsNullOrEmpty(item.Chunks[i].Name))
					{
						chunks[i].SetSharedMemoryReference(item.Chunks[i].Name, IntPtr.Zero, (int)item.Chunks[i].Length);
					}
				}
				if (item.Type == 4)
				{
					data.pImageValue = chunks;
				}
				else
				{
					data.pChunkValue = chunks;
				}
				break;
		}
		return data;
	}
}
