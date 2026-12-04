using System;
using System.Collections.Generic;
using SunEyeVision.PlatformProtocol;
using SunEyeVision.PlatformSDKCS;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace SunEyeVision.PlatformClient;

/// <summary>
/// 远程平台后端：把 ISevPlatformHostBackend 的调用转成对平台服务的命令。
///
/// 当前阶段为骨架：全部方法显式抛 NotSupportedException（明确失败，不返回假成功）。
/// 后续按命令逐批替换实现；未替换的方法调用方会立刻看到明确异常，而不是静默错误结果。
/// </summary>
public sealed class RemotePlatformBackend : ISevPlatformHostBackend
{
	private readonly PlatformClient _client;

	public RemotePlatformBackend(PlatformClient client)
	{
		_client = client ?? throw new ArgumentNullException(nameof(client));
	}

	public bool TryFillModuleList(uint processId, IntPtr buffer)
	{
		PlatformResponse response = _client.Send("GetFirstLayerModule", new { objectId = processId });
		if (response.Error != 0 || !response.Body.HasValue
			|| !response.Body.Value.TryGetProperty("items", out JsonElement items))
		{
			return false;
		}
		// 按 IMVS_MODULE_INFO_LIST 布局写回非托管内存（与进程内 backend 同一结构）。
		const int Capacity = 2064;
		ImvsSdkDefine.IMVS_MODULE_INFO_LIST list = new ImvsSdkDefine.IMVS_MODULE_INFO_LIST
		{
			nNum = 0u,
			astModuleInfo = new ImvsSdkDefine.IMVS_MODULE_INFO[Capacity],
			nReserved = new uint[4]
		};
		for (int i = 0; i < Capacity; i++)
		{
			list.astModuleInfo[i] = new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				strDisplayName = new byte[256],
				strModuleName = new byte[64],
				strModuleGUID = new byte[256],
				nReserved = new uint[4]
			};
		}
		int index = 0;
		foreach (JsonElement item in items.EnumerateArray())
		{
			if (index >= Capacity)
			{
				break;
			}
			uint nodeId = item.TryGetProperty("nodeId", out JsonElement id) && id.TryGetUInt32(out uint v) ? v : 0u;
			string displayName = item.TryGetProperty("displayName", out JsonElement dn) ? dn.GetString() : null;
			string moduleName = item.TryGetProperty("moduleName", out JsonElement mn) ? mn.GetString() : null;
			uint moduleType = item.TryGetProperty("moduleType", out JsonElement mt) && mt.TryGetUInt32(out uint t) ? t : 0u;
			list.astModuleInfo[index] = new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				nNodeID = nodeId,
				strDisplayName = StringUtil.UTF8GetFixLenBytes(displayName ?? string.Empty, 256),
				strModuleName = StringUtil.UTF8GetFixLenBytes(moduleName ?? string.Empty, 64),
				nModuleType = moduleType,
				nProcessID = processId,
				strModuleGUID = new byte[256],
				nReserved = new uint[4]
			};
			index++;
		}
		list.nNum = (uint)index;
		Marshal.StructureToPtr(list, buffer, false);
		return true;
	}

	public bool TryFillAllModuleList(IntPtr buffer)
	{
		throw new NotSupportedException("远程后端尚未实现：TryFillAllModuleList");
	}

	public bool TryFillModuleListByType(uint moduleType, IntPtr buffer)
	{
		throw new NotSupportedException("远程后端尚未实现：TryFillModuleListByType");
	}

	public bool TryFillModuleStateList(uint[] moduleIds, IntPtr buffer)
	{
		throw new NotSupportedException("远程后端尚未实现：TryFillModuleStateList");
	}

	public bool TryFillExecutableProcessList(IntPtr buffer)
	{
		PlatformResponse response = _client.Send("GetProceduresInfo", new { });
		if (response.Error != 0 || !response.Body.HasValue
			|| !response.Body.Value.TryGetProperty("items", out JsonElement items))
		{
			return false;
		}
		const int Capacity = 1000;
		ImvsSdkDefine.IMVS_PROCESS_INFO_LIST list = new ImvsSdkDefine.IMVS_PROCESS_INFO_LIST
		{
			nNum = 0u,
			astProcessInfo = new ImvsSdkDefine.IMVS_PROCESS_INFO[Capacity],
			nReserved = new uint[4]
		};
		for (int i = 0; i < Capacity; i++)
		{
			list.astProcessInfo[i] = new ImvsSdkDefine.IMVS_PROCESS_INFO
			{
				strProcName = new byte[64],
				strProcGUID = new byte[256],
				nReserved = new uint[4]
			};
		}
		int index = 0;
		foreach (JsonElement item in items.EnumerateArray())
		{
			if (index >= Capacity)
			{
				break;
			}
			uint id = item.TryGetProperty("procedureId", out JsonElement idElement) && idElement.TryGetUInt32(out uint v) ? v : 0u;
			string name = item.TryGetProperty("procedureName", out JsonElement nameElement) ? nameElement.GetString() : null;
			list.astProcessInfo[index] = new ImvsSdkDefine.IMVS_PROCESS_INFO
			{
				nProcID = id,
				strProcName = StringUtil.UTF8GetFixLenBytes(name ?? string.Empty, 64),
				nModuleType = 1u,
				strProcGUID = new byte[256],
				nInitErrorCode = 0,
				nReserved = new uint[4]
			};
			index++;
		}
		list.nNum = (uint)index;
		Marshal.StructureToPtr(list, buffer, false);
		return true;
	}

	public bool SetModuleInputValues(uint moduleId, string name, object[] values)
	{
		throw new NotSupportedException("远程后端尚未实现：SetModuleInputValues");
	}

	public bool SetModuleInputPixels(uint moduleId, string name, byte[] pixels)
	{
		throw new NotSupportedException("远程后端尚未实现：SetModuleInputPixels");
	}

	public uint[] GetFirstLayerModuleIds(uint processId)
	{
		throw new NotSupportedException("远程后端尚未实现：GetFirstLayerModuleIds");
	}

	public uint[] GetProcedureIds()
	{
		PlatformResponse response = _client.Send("GetProceduresInfo", new { });
		if (response.Error != 0 || !response.Body.HasValue
			|| !response.Body.Value.TryGetProperty("items", out JsonElement items))
		{
			return Array.Empty<uint>();
		}
		List<uint> ids = new List<uint>();
		foreach (JsonElement item in items.EnumerateArray())
		{
			if (item.TryGetProperty("procedureId", out JsonElement id) && id.TryGetUInt32(out uint value))
			{
				ids.Add(value);
			}
		}
		return ids.ToArray();
	}

	public bool TryGetProcedureWaitTime(uint processId, out uint waitTime)
	{
		PlatformResponse response = _client.Send("GetContinueExecuteState", new { procedureId = processId });
		if (response.Error != 0)
		{
			throw new InvalidOperationException("GetContinueExecuteState 失败：" + response.Error + " " + response.Message);
		}
		uint parsed = 0u;
		if (response.Body.HasValue && response.Body.Value.TryGetProperty("waitTime", out JsonElement value))
		{
			value.TryGetUInt32(out parsed);
		}
		waitTime = parsed;
		return true;
	}

	public bool TrySetProcedureWaitTime(uint processId, uint waitTime)
	{
		PlatformResponse response = _client.Send("SetRunWaitTime", new { procedureId = processId, waitTime });
		return response.Error == 0;
	}

	public bool TryGetProcStopOnNg(uint processId, out uint stopAction)
	{
		PlatformResponse response = _client.Send("GetProcRunParam", new { procedureId = processId });
		stopAction = 0u;
		if (response.Error != 0 || !response.Body.HasValue)
		{
			return false;
		}
		if (response.Body.Value.TryGetProperty("stopAction", out JsonElement value))
		{
			value.TryGetUInt32(out stopAction);
		}
		return true;
	}

	public bool TrySetProcStopOnNg(uint processId, uint stopAction)
	{
		PlatformResponse response = _client.Send("SetProcRunParam", new { procedureId = processId, stopAction });
		return response.Error == 0;
	}

	public IList<KeyValuePair<string, byte[]>> GetUiParams(uint objectId)
	{
		throw new NotSupportedException("远程后端尚未实现：GetUiParams");
	}

	public bool TrySetKeepLastResult(uint moduleId, bool keepLast)
	{
		throw new NotSupportedException("远程后端尚未实现：TrySetKeepLastResult");
	}

	public bool TryAddDynamicParam(uint objectId, string name)
	{
		throw new NotSupportedException("远程后端尚未实现：TryAddDynamicParam");
	}

	public bool TryModifyDynamicParam(uint objectId, string oldName, string newName)
	{
		throw new NotSupportedException("远程后端尚未实现：TryModifyDynamicParam");
	}

	public bool TryDeleteDynamicParam(uint objectId, string name)
	{
		throw new NotSupportedException("远程后端尚未实现：TryDeleteDynamicParam");
	}

	public bool TryGetAllDynamicParam(uint objectId, out string[] names)
	{
		throw new NotSupportedException("远程后端尚未实现：TryGetAllDynamicParam");
	}

	public bool TryAddDynamicParamRelation(uint destId, string destName, uint sourceId, string sourceName)
	{
		throw new NotSupportedException("远程后端尚未实现：TryAddDynamicParamRelation");
	}

	public bool TryDeleteDynamicParamRelation(uint destId, string destName, uint sourceId, string sourceName)
	{
		throw new NotSupportedException("远程后端尚未实现：TryDeleteDynamicParamRelation");
	}

	public bool TryGetDynamicParamRelations(uint objectId, string name, out IList<KeyValuePair<uint, string>> sources)
	{
		throw new NotSupportedException("远程后端尚未实现：TryGetDynamicParamRelations");
	}

	public bool TrySetGroupIo(uint groupId, string[] inputNames, string[] outputNames)
	{
		throw new NotSupportedException("远程后端尚未实现：TrySetGroupIo");
	}

	public bool TrySetProcedureIo(uint procedureId, string[] inputNames, string[] outputNames)
	{
		throw new NotSupportedException("远程后端尚未实现：TrySetProcedureIo");
	}

	public bool TryRenameModuleInput(uint moduleId, string oldName, string newName)
	{
		throw new NotSupportedException("远程后端尚未实现：TryRenameModuleInput");
	}

	public bool TryCopyModuleParams(uint sourceId, uint destId, bool algorithmOnly)
	{
		throw new NotSupportedException("远程后端尚未实现：TryCopyModuleParams");
	}

	public bool TryResetModuleParams(uint moduleId)
	{
		throw new NotSupportedException("远程后端尚未实现：TryResetModuleParams");
	}

	public bool NextModuleId(out uint moduleId)
	{
		throw new NotSupportedException("远程后端尚未实现：NextModuleId");
	}

	public bool TryGetContainerRelateModule(uint containerId, int relateModuleType, out uint relateModuleId, out string relateModuleName)
	{
		throw new NotSupportedException("远程后端尚未实现：TryGetContainerRelateModule");
	}

	public bool TryAddModule(uint processId, string moduleName, out uint moduleId)
	{
		throw new NotSupportedException("远程后端尚未实现：TryAddModule");
	}

	public bool TryExportModulesToBytes(uint[] moduleIds, out byte[] payload)
	{
		throw new NotSupportedException("远程后端尚未实现：TryExportModulesToBytes");
	}

	public bool TryImportProcess(string path, out uint processId, out string processName)
	{
		throw new NotSupportedException("远程后端尚未实现：TryImportProcess");
	}

	public bool TryImportGroupModule(uint processId, uint groupId, string path, out uint newGroupId, out string newGroupName)
	{
		throw new NotSupportedException("远程后端尚未实现：TryImportGroupModule");
	}

	public bool TryImportIndependentGroup(uint processId, string path, out uint newGroupId, out string newGroupName)
	{
		throw new NotSupportedException("远程后端尚未实现：TryImportIndependentGroup");
	}

	public bool TryImportModuleDataEx(uint parentId, string displayName, byte[] payload, out uint moduleId, out string moduleName, out uint moduleType, out uint processId)
	{
		throw new NotSupportedException("远程后端尚未实现：TryImportModuleDataEx");
	}

	public bool TrySetGroupIoReportMode(uint groupId, uint mode)
	{
		throw new NotSupportedException("远程后端尚未实现：TrySetGroupIoReportMode");
	}

	public bool TryGetGroupIoReportMode(uint groupId, out uint mode)
	{
		throw new NotSupportedException("远程后端尚未实现：TryGetGroupIoReportMode");
	}

	public bool TryGetModuleErrors(uint processId, out IList<(uint ModuleId, int ErrorCode, string ModuleName, string DisplayName)> errors)
	{
		throw new NotSupportedException("远程后端尚未实现：TryGetModuleErrors");
	}

	public bool TryAddGroupSonModule(uint groupId, uint[] moduleIds)
	{
		PlatformResponse response = _client.Send("AddSonModule", new { groupId, moduleIds });
		return response.Error == 0;
	}

	public bool TryRemoveGroupSonModule(uint groupId, uint[] moduleIds)
	{
		PlatformResponse response = _client.Send("RemoveSonModule", new { groupId, moduleIds });
		return response.Error == 0;
	}

	public bool TryDeleteGroupModule(uint groupId)
	{
		PlatformResponse response = _client.Send("DeleteOneModuleById", new { moduleId = groupId });
		return response.Error == 0;
	}

	public bool TrySetCustomOutputSubscription(uint processId, int outputType, string inputName, uint publishModuleId, string outputName, int ifDelete)
	{
		throw new NotSupportedException("远程后端尚未实现：TrySetCustomOutputSubscription");
	}

	public bool TryClearCustomOutputs(uint processId)
	{
		throw new NotSupportedException("远程后端尚未实现：TryClearCustomOutputs");
	}

	public bool TryFillFirstLayerTree(uint objectId, uint objectType, IntPtr buffer)
	{
		PlatformResponse response = _client.Send("GetFirstLayerModule", new { objectId });
		if (response.Error != 0 || !response.Body.HasValue
			|| !response.Body.Value.TryGetProperty("items", out JsonElement items))
		{
			return false;
		}
		const int Capacity = 2064;
		ImvsSdkDefine.IMVS_NODE_TREE_INFO tree = new ImvsSdkDefine.IMVS_NODE_TREE_INFO
		{
			nChildNodeNum = 0,
			astChildNodeInfo = new ImvsSdkDefine.IMVS_MODULE_INFO[Capacity]
		};
		for (int i = 0; i < Capacity; i++)
		{
			tree.astChildNodeInfo[i] = new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				strDisplayName = new byte[256],
				strModuleName = new byte[64],
				strModuleGUID = new byte[256],
				nReserved = new uint[4]
			};
		}
		int index = 0;
		foreach (JsonElement item in items.EnumerateArray())
		{
			if (index >= Capacity)
			{
				break;
			}
			uint nodeId = item.TryGetProperty("nodeId", out JsonElement idElement) && idElement.TryGetUInt32(out uint v) ? v : 0u;
			string displayName = item.TryGetProperty("displayName", out JsonElement dn) ? dn.GetString() : null;
			string moduleName = item.TryGetProperty("moduleName", out JsonElement mn) ? mn.GetString() : null;
			uint moduleType = item.TryGetProperty("moduleType", out JsonElement mt) && mt.TryGetUInt32(out uint t) ? t : 0u;
			tree.astChildNodeInfo[index] = new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				nNodeID = nodeId,
				strDisplayName = StringUtil.UTF8GetFixLenBytes(displayName ?? string.Empty, 256),
				strModuleName = StringUtil.UTF8GetFixLenBytes(moduleName ?? string.Empty, 64),
				nModuleType = moduleType,
				nProcessID = objectId,
				strModuleGUID = new byte[256],
				nReserved = new uint[4]
			};
			index++;
		}
		tree.nChildNodeNum = index;
		Marshal.StructureToPtr(tree, buffer, false);
		return true;
	}

	public IList<SevModuleIoPort> GetModuleIoPorts(uint moduleId, int ioClass)
	{
		PlatformResponse response = _client.Send("QuerySubContainIo", new { moduleId, ioClass = (uint)ioClass });
		if (response.Error != 0 || !response.Body.HasValue
			|| !response.Body.Value.TryGetProperty("ports", out JsonElement ports))
		{
			return null;
		}
		return DecodePorts(ports);
	}

	/// <summary>把服务端端口 JSON 还原成端口对象（组合端口递归子项）。</summary>
	private static IList<SevModuleIoPort> DecodePorts(JsonElement ports)
	{
		List<SevModuleIoPort> list = new List<SevModuleIoPort>();
		foreach (JsonElement item in ports.EnumerateArray())
		{
			SevModuleIoPort port = new SevModuleIoPort
			{
				Name = item.TryGetProperty("name", out JsonElement name) ? name.GetString() : null,
				TypeName = item.TryGetProperty("typeName", out JsonElement type) ? type.GetString() : null,
				IsCombination = item.TryGetProperty("isCombination", out JsonElement comb)
					&& comb.ValueKind == JsonValueKind.True,
				ExtraData = item.TryGetProperty("extraData", out JsonElement extra) ? extra.GetString() : null
			};
			if (item.TryGetProperty("children", out JsonElement children) && children.ValueKind == JsonValueKind.Array)
			{
				port.Children.AddRange(DecodePorts(children));
			}
			list.Add(port);
		}
		return list;
	}

	public bool TryGetUIParam(uint moduleId, string key, out byte[] value)
	{
		// 界面参数目前只有“写”命令；读返回 false（明确未支持），不返回空数组冒充成功。
		value = null;
		throw new NotSupportedException("远程后端尚未实现：TryGetUIParam（缺读取命令）");
	}

	public bool SetUIParam(uint moduleId, string key, byte[] value)
	{
		PlatformResponse response = _client.Send("SetMultiModuUiParam", new
		{
			moduleId,
			items = new object[] { new { name = key, data = Convert.ToBase64String(value ?? Array.Empty<byte>()) } }
		});
		return response.Error == 0;
	}

	public bool DeleteUIParam(uint moduleId, string key)
	{
		throw new NotSupportedException("远程后端尚未实现：DeleteUIParam");
	}

	public bool ClearUIParams(uint moduleId)
	{
		throw new NotSupportedException("远程后端尚未实现：ClearUIParams");
	}

	public bool TryGetParamValue(uint moduleId, string key, out string value)
	{
		PlatformResponse response = _client.Send("GetModuleParam", new { moduleId, name = key });
		value = null;
		if (response.Error != 0 || !response.Body.HasValue)
		{
			return false;
		}
		if (response.Body.Value.TryGetProperty("value", out JsonElement element) && element.ValueKind == JsonValueKind.String)
		{
			value = element.GetString();
		}
		return true;
	}

	public bool SetParamValue(uint moduleId, string key, string value)
	{
		PlatformResponse response = _client.Send("SetModuleParam", new { moduleId, name = key, value });
		return response.Error == 0;
	}

	public bool TryGetBinaryParam(uint moduleId, string key, out byte[] value)
	{
		throw new NotSupportedException("远程后端尚未实现：TryGetBinaryParam");
	}

	public bool SetBinaryParam(uint moduleId, string key, byte[] value)
	{
		throw new NotSupportedException("远程后端尚未实现：SetBinaryParam");
	}

	public bool TryExecuteProcedure(uint processId, out bool isNormal, out uint executeCount)
	{
		PlatformResponse response = _client.Send("ExecuteOnce", new { procedureId = processId });
		if (response.Error != 0)
		{
			isNormal = false;
			executeCount = 0u;
			return false;
		}
		JsonElement body = response.Body ?? JsonSerializer.SerializeToElement(new { });
		isNormal = body.TryGetProperty("isNormal", out JsonElement ok) && ok.ValueKind == JsonValueKind.True;
		uint parsedCount = 0u;
		if (body.TryGetProperty("executeCount", out JsonElement count))
		{
			count.TryGetUInt32(out parsedCount);
		}
		executeCount = parsedCount;
		return true;
	}

	public bool TryExecuteModule(uint moduleId)
	{
		throw new NotSupportedException("远程后端尚未实现：TryExecuteModule");
	}

	public bool TryQueryModuleResults(uint moduleId, uint executeCount, int index, int requestNum, out IList<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> results, out int totalNum)
	{
		throw new NotSupportedException("远程后端尚未实现：TryQueryModuleResults");
	}

	public bool TryGetModuleProcessId(uint moduleId, out uint processId)
	{
		throw new NotSupportedException("远程后端尚未实现：TryGetModuleProcessId");
	}

	public IList<KeyValuePair<uint, string>> GetProcesses()
	{
		PlatformResponse response = _client.Send("GetProceduresInfo", new { });
		List<KeyValuePair<uint, string>> list = new List<KeyValuePair<uint, string>>();
		if (response.Error != 0 || !response.Body.HasValue
			|| !response.Body.Value.TryGetProperty("items", out JsonElement items))
		{
			return list;
		}
		foreach (JsonElement item in items.EnumerateArray())
		{
			uint id = item.TryGetProperty("procedureId", out JsonElement idElement) && idElement.TryGetUInt32(out uint v) ? v : 0u;
			string name = item.TryGetProperty("procedureName", out JsonElement nameElement) ? nameElement.GetString() : null;
			if (id != 0u)
			{
				list.Add(new KeyValuePair<uint, string>(id, name ?? string.Empty));
			}
		}
		return list;
	}

	public bool TryGetAutoSaveSolState(out uint state)
	{
		throw new NotSupportedException("远程后端尚未实现：TryGetAutoSaveSolState");
	}

	public bool TrySetAutoSaveSolState(uint state)
	{
		throw new NotSupportedException("远程后端尚未实现：TrySetAutoSaveSolState");
	}

	public bool TryGetGlobalConfig(uint moduleId, string name, out string value)
	{
		throw new NotSupportedException("远程后端尚未实现：TryGetGlobalConfig");
	}

	public bool TrySetGlobalConfig(uint moduleId, string name, string value)
	{
		throw new NotSupportedException("远程后端尚未实现：TrySetGlobalConfig");
	}

	public bool TryGetSaveImageModuBigFile(uint moduleId, out string path, out bool enable)
	{
		throw new NotSupportedException("远程后端尚未实现：TryGetSaveImageModuBigFile");
	}

	public bool TrySetSaveImageModuBigFile(uint moduleId, string path, bool enable)
	{
		throw new NotSupportedException("远程后端尚未实现：TrySetSaveImageModuBigFile");
	}

	public bool TryGetSolModify(out uint state)
	{
		throw new NotSupportedException("远程后端尚未实现：TryGetSolModify");
	}

	public bool SetSolModify(uint state)
	{
		throw new NotSupportedException("远程后端尚未实现：SetSolModify");
	}

	public bool TryExportProcess(uint processId, string path)
	{
		throw new NotSupportedException("远程后端尚未实现：TryExportProcess");
	}

	public bool TryExportGroupModule(uint groupId, string path)
	{
		throw new NotSupportedException("远程后端尚未实现：TryExportGroupModule");
	}

	public bool TryGetProcedureReentrant(out bool enable, out uint num)
	{
		PlatformResponse response = _client.Send("GetProcedureReentrant", new { });
		enable = false;
		num = 0u;
		if (response.Error != 0 || !response.Body.HasValue)
		{
			return false;
		}
		JsonElement body = response.Body.Value;
		if (body.TryGetProperty("enable", out JsonElement e))
		{
			enable = e.ValueKind == JsonValueKind.True;
		}
		if (body.TryGetProperty("num", out JsonElement n))
		{
			n.TryGetUInt32(out num);
		}
		return true;
	}

	public bool TrySetProcedureReentrant(bool enable, uint num)
	{
		PlatformResponse response = _client.Send("SetProcedureReentrant", new { enable, num });
		return response.Error == 0;
	}

	public bool TryGetProcedureRunPolicy(out ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY policy)
	{
		throw new NotSupportedException("远程后端尚未实现：TryGetProcedureRunPolicy");
	}

	public bool TrySetProcedureRunPolicy(ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY policy)
	{
		throw new NotSupportedException("远程后端尚未实现：TrySetProcedureRunPolicy");
	}

	public bool TryGetModuleResultBuffer(out bool enable, out uint num)
	{
		throw new NotSupportedException("远程后端尚未实现：TryGetModuleResultBuffer");
	}

	public bool TrySetModuleResultBuffer(bool enable, uint num)
	{
		throw new NotSupportedException("远程后端尚未实现：TrySetModuleResultBuffer");
	}

	public bool SetReportModuleResult(int mode, uint moduleId, bool enable)
	{
		throw new NotSupportedException("远程后端尚未实现：SetReportModuleResult");
	}

	public bool SetReportModuleWhitelist(uint[] moduleIds)
	{
		throw new NotSupportedException("远程后端尚未实现：SetReportModuleWhitelist");
	}

	public bool TrySaveSolution(string path, string password)
	{
		PlatformResponse response = _client.Send("SaveSolution", new { path });
		return response.Error == 0;
	}

	public bool TryLoadSolution(string path, string password)
	{
		PlatformResponse response = _client.Send("LoadSolution", new { path });
		return response.Error == 0;
	}

	public bool TryValidateSolution(string path, out bool hasPassword, out bool validFormat)
	{
		throw new NotSupportedException("远程后端尚未实现：TryValidateSolution");
	}

	public bool TryGetSolutionVersion(string path, out string targetVersion, out string currentVersion)
	{
		throw new NotSupportedException("远程后端尚未实现：TryGetSolutionVersion");
	}

	public bool TryGetSolutionPath(out string path, out string password)
	{
		PlatformResponse response = _client.Send("GetSolutionInfo", new { });
		path = string.Empty;
		password = string.Empty;
		if (response.Error != 0 || !response.Body.HasValue)
		{
			return false;
		}
		if (response.Body.Value.TryGetProperty("path", out JsonElement value) && value.ValueKind == JsonValueKind.String)
		{
			path = value.GetString() ?? string.Empty;
		}
		return true;
	}

	public bool TryLightSaveSolution()
	{
		// 轻量保存 = 保存到当前方案路径，路径取服务端当前方案信息。
		PlatformResponse response = _client.Send("SaveSolution", new { });
		return response.Error == 0;
	}

	public bool TryGetFileVersion(string path, out string version)
	{
		throw new NotSupportedException("远程后端尚未实现：TryGetFileVersion");
	}

	public bool TryGetObjectLimits(out uint maxProcessNum, out uint maxModuleNum)
	{
		throw new NotSupportedException("远程后端尚未实现：TryGetObjectLimits");
	}

	public bool TrySetMaxModuleNum(uint maxModuleNum)
	{
		throw new NotSupportedException("远程后端尚未实现：TrySetMaxModuleNum");
	}

}