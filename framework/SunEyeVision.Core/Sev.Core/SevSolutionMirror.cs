// 版权所有（C）SunEyeVision。保留所有权利。
// 方案镜像同步（T11b 切片 2）：UI 客户端模式（RemoteBusiness=1）下，方案文件由客户端加载解析
//（SevSolution.Load → CreatModuleByInfo 本地建图，文件里的模块 ID 原样落在本地对象图），
// 服务端此时是空方案。本同步器在 Load 完成后把本地对象图按依赖序投**已验证的远端命令**
// 在服务端重建镜像，并把本地对象 ID 回写为服务端分配的 ID（后续 UI 操作按本地 ID 投命令，
// 服务端按同一 ID 定位节点；不改写则服务端查无此节点——E000000D）。
//
// 复用命令（往返测试台已验证）：1020 建流程（AddOneModule）、1019 流程内建模块
// （AddOneModuleWithProcId，应答 OK-<id> 回填服务端 ID）、1005 连线（ConnectOneModule）、
// 1016 参数值（SetParamValue）、3026 二进制参数（SetBinaryData）。
// 原厂 LoadSolution 命令号（文件在服务端加载形态）证据未取得（SM_LoadSolution 05xxx
// 命令号被反编译优化丢失），另列待取证；同机部署下镜像同步与原厂行为目标一致
//（服务端持图、客户端投影）。
//
// 第一版范围：普通流程 + 普通模块 + 连线 + 参数。含组的方案显式报错不静默
//（组的远端创建形态待 1019 服务端对 IMVSGroup 的分支确认后放开）。

using System;
using System.Collections.Generic;
using SunEyeVision.Log;
using SunEyeVision.Controls.Interface;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Core;

/// <summary>方案镜像同步器：本地对象图 → 服务端镜像（T11b 切片 2）。</summary>
internal static class SevSolutionMirror
{
	/// <summary>模块本地 ID → 服务端 ID（镜像期间递增维护）。</summary>
	private static Dictionary<uint, uint> _idMap;

	/// <summary>
	/// 把本地方案对象图镜像到服务端。仅模式 2（RemoteBusiness=1）且客户端已连接时执行；
	/// 其他形态直接返回（本地引擎与本地图本就是同一份，无需镜像）。
	/// </summary>
	internal static void MirrorToRemote(SevSolution solution)
	{
		if (solution?.AllModules == null || solution.AllModules.Count == 0)
		{
			return;
		}
		if (!ServerSDKAPI.IsRemoteBusinessMode)
		{
			return;
		}
		if (!ServerSDKAPI.HasRemoteClient)
		{
			LogHelper.Error("[方案镜像] 模式 2 但客户端未连接，跳过镜像（服务端将保持空方案）。");
			return;
		}
		_idMap = new Dictionary<uint, uint>();
		List<string> failures = new List<string>();
		foreach (SevModule module in solution.AllModules.Values)
		{
			try
			{
				MirrorNode(module);
			}
			catch (Exception ex)
			{
				LogHelper.Error($"[方案镜像] 节点镜像失败：id={module.ID} name={module.Name} {ex.Message}");
				failures.Add($"{module.Name}: {ex.Message}");
			}
		}
		if (failures.Count > 0)
		{
			throw new SevCoreException(ServerSDKAPI.RetryableCode,
				$"方案镜像未完成：{failures.Count} 个节点失败（首个：{failures[0]}）。服务端方案不完整，禁止执行。");
		}
		try
		{
			MirrorRelationsAndParams(solution);
			LogHelper.Info($"[方案镜像] 完成：共 {solution.AllModules.Count} 个节点（含流程）同步到服务端。");
		}
		finally
		{
			_idMap = null;
		}
	}

	/// <summary>镜像单个节点：流程/模块分类投递，随后回写本地 ID 为服务端 ID。</summary>
	private static void MirrorNode(SevModule module)
	{
		string moduleName = string.IsNullOrEmpty(module.StrModuleName) ? module.GetType().Name : module.StrModuleName;
		if (module is IMVSGroup)
		{
			throw new NotSupportedException(
				$"模块「{module.Name}」是组（IMVSGroup）：组的远端创建形态待 1019 服务端分支确认，含组方案暂不支持两进程镜像。");
		}
		int code;
		if (module is SevProcedure)
		{
			// 流程：1020 建（parentNodeID=10999 = 根、parentNodeType=1，与往返测试台同口径）；
			// 服务端分配的 ID 在回填的 IMVS_MODULE_INFO.nNodeID 里。
			ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO input = MakeAddInput(10999u, 1u, module.Name);
			ImvsSdkDefine.IMVS_MODULE_INFO info = DefaultModuleInfo();
			code = ServerSDKAPI.IMVS_AddOneModule(CSevObjectBase.mhandle, ref input, ref info);
			if (code == 0)
			{
				ApplyRemoteId(module, info.nNodeID);
			}
		}
		else
		{
			// 模块：1019 在所属流程下建（先解析父流程的服务端 ID，保证父先镜像）。
			uint parentProcessId = ResolveParentProcessId(module);
			code = ServerSDKAPI.IMVS_AddOneModule(CSevObjectBase.mhandle, moduleName, parentProcessId);
			if (code == 0)
			{
				ApplyRemoteId(module, ServerSDKAPI.ConsumeLastCreatedNodeId());
			}
		}
		if (code != 0)
		{
			throw new SevCoreException(code, $"镜像建节点失败：{moduleName} -> 0x{code:X8}");
		}
	}

	/// <summary>回写本地对象 ID 为服务端 ID，并登记映射。</summary>
	private static void ApplyRemoteId(SevModule module, uint remoteId)
	{
		// 服务端 ID 0 合法（模块池从 0 起）；未回填（0 且本地非 0）时保持本地 ID 并告警。
		if (remoteId == 0u)
		{
			LogHelper.Info($"[方案镜像] 服务端未回填节点 ID（模块={module.Name}），保持本地 ID={module.ID}。");
			return;
		}
		_idMap[module.ID] = remoteId;
		module.ID = remoteId;
	}

	/// <summary>沿父链向上解析所属流程的服务端 ID。</summary>
	private static uint ResolveParentProcessId(SevModule module)
	{
		object parent = ((IParent)module).Parent;
		while (parent != null)
		{
			if (parent is SevModuleSet set && _idMap.TryGetValue(set.ID, out uint mapped))
			{
				return mapped;
			}
			parent = parent is IParent p ? p.Parent : null;
		}
		throw new InvalidOperationException($"模块「{module.Name}」的父流程尚未镜像（遍历序异常），无法确定服务端流程 ID。");
	}

	/// <summary>镜像全部连线（前置关系）与参数。节点镜像完成后统一调用。</summary>
	private static void MirrorRelationsAndParams(SevSolution solution)
	{
		foreach (SevModule module in solution.AllModules.Values)
		{
			if (!_idMap.TryGetValue(module.ID, out uint remoteId))
			{
				continue;
			}
			MirrorConnections(module, remoteId);
			MirrorParams(module, remoteId);
		}
	}

	/// <summary>镜像前置连线：本地 (pre → module) 投 1005（服务端按映射后 ID 连接）。</summary>
	private static void MirrorConnections(SevModule module, uint remoteId)
	{
		foreach (object preObject in module.GetPreModules())
		{
			if (preObject is not SevModule pre)
			{
				continue;
			}
			if (!_idMap.TryGetValue(pre.ID, out uint remotePreId))
			{
				throw new InvalidOperationException(
					$"连线镜像失败：前置模块「{pre.Name}」没有服务端映射（ID={pre.ID}）。");
			}
			int code = ServerSDKAPI.IMVS_ConnectOneModule(CSevObjectBase.mhandle, remotePreId, remoteId);
			if (code != 0)
			{
				throw new SevCoreException(code, $"镜像连线失败：{pre.Name}→{module.Name} -> 0x{code:X8}");
			}
		}
	}

	/// <summary>镜像参数：二进制参数（RoiType 等）投 3026，字符串参数值投 1016。</summary>
	private static void MirrorParams(SevModule module, uint remoteId)
	{
		foreach (KeyValuePair<string, byte[]> pair in module.ParamBinary)
		{
			ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO binaryInfo = new ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO
			{
				strName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(pair.Key, 64),
				pBinaryData = System.Runtime.InteropServices.Marshal.AllocHGlobal(pair.Value.Length),
				nBinaryLenth = (uint)pair.Value.Length
			};
			try
			{
				System.Runtime.InteropServices.Marshal.Copy(pair.Value, 0, binaryInfo.pBinaryData, pair.Value.Length);
				int code = ServerSDKAPI.IMVS_SetBinaryData(CSevObjectBase.mhandle, remoteId, ref binaryInfo, 3000u);
				if (code != 0)
				{
					throw new SevCoreException(code, $"镜像二进制参数失败：{module.Name}.{pair.Key} -> 0x{code:X8}");
				}
			}
			finally
			{
				System.Runtime.InteropServices.Marshal.FreeHGlobal(binaryInfo.pBinaryData);
			}
		}
		foreach (KeyValuePair<string, string> pair in module.ParamValues)
		{
			int code = ServerSDKAPI.IMVS_SetParamValue(CSevObjectBase.mhandle, remoteId, pair.Key, pair.Value);
			if (code != 0)
			{
				throw new SevCoreException(code, $"镜像参数失败：{module.Name}.{pair.Key}={pair.Value} -> 0x{code:X8}");
			}
		}
	}

	private static ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO MakeAddInput(uint parentNodeId, uint parentNodeType, string displayName)
	{
		return new ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO
		{
			nParentNodeType = parentNodeType,
			nParentNodeID = parentNodeId,
			strModuleDllName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(displayName, 64),
			strDisplayName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(displayName, 256),
			nWaitTime = 5000u
		};
	}

	private static ImvsSdkDefine.IMVS_MODULE_INFO DefaultModuleInfo()
	{
		return new ImvsSdkDefine.IMVS_MODULE_INFO
		{
			strModuleName = new byte[64],
			strDisplayName = new byte[256],
			strModuleGUID = new byte[256],
			nReserved = new uint[4]
		};
	}
}
