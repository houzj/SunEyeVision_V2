using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using SunEyeVision.Controls.Interface;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Core;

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
		return true;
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
}
