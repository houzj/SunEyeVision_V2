using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.Json;
using SunEyeVision.PlatformProtocol;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.PlatformClient;

/// <summary>
/// 远程平台后端：把 <see cref="ISevPlatformHostBackend"/> 的每次调用转成一条平台服务命令。
///
/// 与进程内后端（<c>SevCorePlatformBackend</c>）的契约完全一致：返回 false 表示对象图里
/// 没有该对象这类**真实事实**，调用方（seam）据此报错；不用 true + 空数据冒充成功。
/// 缓冲区类方法（模块列表/状态列表/节点树/流程列表）在客户端按原厂结构写回非托管内存，
/// 服务端只回条目 JSON，结构布局仍只有一套。
/// </summary>
public sealed class RemotePlatformBackend : ISevPlatformHostBackend
{
	/// <summary>模块列表容量，与 <c>IMVS_MODULE_INFO_LIST.astModuleInfo</c> 的 SizeConst 一致。</summary>
	private const int ModuleCapacity = 2064;

	/// <summary>流程列表容量，与 <c>IMVS_PROCESS_INFO_LIST.astProcessInfo</c> 的 SizeConst 一致。</summary>
	private const int ProcessCapacity = 1000;

	/// <summary>
	/// 引擎重活（执行、导入/导出、方案读写）的应答等待上限。
	/// 这些命令在服务端同步跑引擎，首次执行还要加载工具模块与算法库，
	/// 15 秒的普通上限会把「慢」误判成「无应答」。
	/// </summary>
	private const int EngineTimeoutMs = 180000;

	private readonly PlatformClient _client;

	public RemotePlatformBackend(PlatformClient client)
	{
		_client = client ?? throw new ArgumentNullException(nameof(client));
	}

	/// <summary>
	/// 跨进程传路径必须传绝对路径：服务端按自己的工作目录解析相对路径，
	/// 客户端的工作目录与服务端不同，相对路径会指向服务端目录里的另一个（不存在）文件。
	/// </summary>
	private static string AbsolutePath(string path)
	{
		return string.IsNullOrWhiteSpace(path) ? path : System.IO.Path.GetFullPath(path);
	}

	/// <summary>发命令并取回 body；错误码非 0 或没有 body 时返回 false（由调用方转成后端 false）。</summary>
	private bool TrySend(string command, object body, out JsonElement result)
	{
		return TrySend(command, body, 15000, out result);
	}

	private bool TrySend(string command, object body, int timeoutMs, out JsonElement result)
	{
		PlatformResponse response = _client.Send(command, body, timeoutMs);
		if (response.Error != 0 || !response.Body.HasValue)
		{
			result = default;
			return false;
		}
		result = response.Body.Value;
		return true;
	}

	public bool TryFillModuleList(uint processId, IntPtr buffer)
	{
		if (!TrySend("GetFirstLayerModule", new { objectId = processId }, out JsonElement body))
		{
			return false;
		}
		return FillModuleInfoList(body, buffer, processId);
	}

	public bool TryFillAllModuleList(IntPtr buffer)
	{
		if (!TrySend("GetAllModuleList", new { }, out JsonElement body))
		{
			return false;
		}
		return FillModuleInfoList(body, buffer, 0u);
	}

	public bool TryFillModuleListByType(uint moduleType, IntPtr buffer)
	{
		if (!TrySend("GetModuleListByType", new { moduleType }, out JsonElement body))
		{
			return false;
		}
		return FillModuleInfoList(body, buffer, 0u);
	}

	/// <summary>把服务端条目 JSON 写成 IMVS_MODULE_INFO_LIST（与服务端同一结构布局）。</summary>
	private static bool FillModuleInfoList(JsonElement body, IntPtr buffer, uint fallbackProcessId)
	{
		if (buffer == IntPtr.Zero
			|| body.ValueKind != JsonValueKind.Object
			|| !body.TryGetProperty("items", out JsonElement items)
			|| items.ValueKind != JsonValueKind.Array)
		{
			return false;
		}
		ImvsSdkDefine.IMVS_MODULE_INFO_LIST list = new ImvsSdkDefine.IMVS_MODULE_INFO_LIST
		{
			nNum = 0u,
			astModuleInfo = new ImvsSdkDefine.IMVS_MODULE_INFO[ModuleCapacity],
			nReserved = new uint[4]
		};
		for (int i = 0; i < ModuleCapacity; i++)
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
			if (index >= ModuleCapacity)
			{
				break;
			}
			uint processId = ReadUInt(item, "processId");
			list.astModuleInfo[index] = new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				nNodeID = ReadUInt(item, "nodeId"),
				strDisplayName = StringUtil.UTF8GetFixLenBytes(ReadString(item, "displayName") ?? string.Empty, 256),
				strModuleName = StringUtil.UTF8GetFixLenBytes(ReadString(item, "moduleName") ?? string.Empty, 64),
				nIsFatherLoop = ReadUInt(item, "isFatherLoop"),
				nAlgorithmInitResult = ReadUInt(item, "algorithmInitResult"),
				nProcessID = processId != 0u ? processId : fallbackProcessId,
				nModuleType = ReadUInt(item, "moduleType"),
				strModuleGUID = new byte[256],
				nReserved = new uint[4]
			};
			index++;
		}
		list.nNum = (uint)index;
		Marshal.StructureToPtr(list, buffer, false);
		return true;
	}

	public bool TryFillModuleStateList(uint[] moduleIds, IntPtr buffer)
	{
		if (buffer == IntPtr.Zero || moduleIds == null || moduleIds.Length == 0)
		{
			return false;
		}
		if (!TrySend("GetModuleState", new { moduleIds }, out JsonElement body)
			|| !body.TryGetProperty("items", out JsonElement items))
		{
			return false;
		}
		ImvsSdkDefine.IMVS_MODULE_STATE_LIST list = new ImvsSdkDefine.IMVS_MODULE_STATE_LIST
		{
			nNum = 0,
			astModuState = new ImvsSdkDefine.IMVS_MODULE_STATE_INFO[ModuleCapacity],
			nReserved = new uint[4]
		};
		int index = 0;
		foreach (JsonElement item in items.EnumerateArray())
		{
			if (index >= ModuleCapacity)
			{
				break;
			}
			list.astModuState[index] = new ImvsSdkDefine.IMVS_MODULE_STATE_INFO
			{
				nModuleId = ReadUInt(item, "moduleId"),
				nEnable = ReadUInt(item, "enable"),
				nCallback = ReadUInt(item, "callback")
			};
			index++;
		}
		list.nNum = index;
		Marshal.StructureToPtr(list, buffer, false);
		return true;
	}

	public bool TryFillExecutableProcessList(IntPtr buffer)
	{
		return TryFillProcessList(buffer);
	}

	/// <summary>全部流程列表（原厂 IMVS_GetAllProcessList）：服务端 GetProceduresInfo 返回全部流程。</summary>
	public bool TryFillProcessList(IntPtr buffer)
	{
		if (!TrySend("GetProceduresInfo", new { }, out JsonElement body)
			|| !body.TryGetProperty("items", out JsonElement items))
		{
			return false;
		}
		ImvsSdkDefine.IMVS_PROCESS_INFO_LIST list = new ImvsSdkDefine.IMVS_PROCESS_INFO_LIST
		{
			nNum = 0u,
			astProcessInfo = new ImvsSdkDefine.IMVS_PROCESS_INFO[ProcessCapacity],
			nReserved = new uint[4]
		};
		for (int i = 0; i < ProcessCapacity; i++)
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
			if (index >= ProcessCapacity)
			{
				break;
			}
			list.astProcessInfo[index] = new ImvsSdkDefine.IMVS_PROCESS_INFO
			{
				nProcID = ReadUInt(item, "procedureId"),
				strProcName = StringUtil.UTF8GetFixLenBytes(ReadString(item, "procedureName") ?? string.Empty, 64),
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
		List<object> encoded = new List<object>();
		foreach (object value in values ?? Array.Empty<object>())
		{
			switch (value)
			{
				case int intValue:
					encoded.Add(new { t = "i", v = intValue });
					break;
				case float floatValue:
					encoded.Add(new { t = "f", v = (double)floatValue });
					break;
				case string stringValue:
					encoded.Add(new { t = "s", v = stringValue });
					break;
				default:
					throw new NotSupportedException(
						"远程输入值只支持 int/float/string，收到：" + value?.GetType().FullName);
			}
		}
		return _client.Send("SetInputValue", new { moduleId, name, values = encoded }).Error == 0;
	}

	public bool SetModuleInputPixels(uint moduleId, string name, byte[] pixels)
	{
		return _client.Send("SetInputImage", new
		{
			moduleId,
			name,
			data = Convert.ToBase64String(pixels ?? Array.Empty<byte>())
		}).Error == 0;
	}

	public uint[] GetFirstLayerModuleIds(uint processId)
	{
		if (!TrySend("GetFirstLayerModuleConnect", new { procedureId = processId }, out JsonElement body)
			|| !body.TryGetProperty("moduleIds", out JsonElement array)
			|| array.ValueKind != JsonValueKind.Array)
		{
			return null;
		}
		List<uint> ids = new List<uint>();
		foreach (JsonElement item in array.EnumerateArray())
		{
			if (item.TryGetUInt32(out uint id))
			{
				ids.Add(id);
			}
		}
		return ids.ToArray();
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
			uint value = ReadUInt(item, "procedureId");
			if (value != 0u)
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
		if (!TrySend("GetParamList", new { objectId }, out JsonElement body)
			|| !body.TryGetProperty("exists", out JsonElement exists)
			|| exists.ValueKind != JsonValueKind.True)
		{
			return null;
		}
		List<KeyValuePair<string, byte[]>> list = new List<KeyValuePair<string, byte[]>>();
		if (body.TryGetProperty("items", out JsonElement items) && items.ValueKind == JsonValueKind.Array)
		{
			foreach (JsonElement item in items.EnumerateArray())
			{
				list.Add(new KeyValuePair<string, byte[]>(
					ReadString(item, "name"),
					ReadBytes(item, "data")));
			}
		}
		return list;
	}

	public bool TrySetKeepLastResult(uint moduleId, bool keepLast)
	{
		return _client.Send("KeepModuleLastResult", new { moduleId, keepLast }).Error == 0;
	}

	public bool TryAddDynamicParam(uint objectId, string name)
	{
		return _client.Send("AddDynamicParam", new { objectId, name }).Error == 0;
	}

	public bool TryModifyDynamicParam(uint objectId, string oldName, string newName)
	{
		return _client.Send("ModifyDynamicParam", new { objectId, oldName, newName }).Error == 0;
	}

	public bool TryDeleteDynamicParam(uint objectId, string name)
	{
		return _client.Send("DeleteDynamicParam", new { objectId, name }).Error == 0;
	}

	public bool TryGetAllDynamicParam(uint objectId, out string[] names)
	{
		names = null;
		if (!TrySend("GetAllDynamicParam", new { objectId }, out JsonElement body)
			|| !body.TryGetProperty("names", out JsonElement array)
			|| array.ValueKind != JsonValueKind.Array)
		{
			return false;
		}
		List<string> list = new List<string>();
		foreach (JsonElement item in array.EnumerateArray())
		{
			if (item.ValueKind == JsonValueKind.String)
			{
				list.Add(item.GetString());
			}
		}
		names = list.ToArray();
		return true;
	}

	public bool TryAddDynamicParamRelation(uint destId, string destName, uint sourceId, string sourceName)
	{
		return _client.Send("AddDynamicParamRelation", new { destId, destName, sourceId, sourceName }).Error == 0;
	}

	public bool TryDeleteDynamicParamRelation(uint destId, string destName, uint sourceId, string sourceName)
	{
		return _client.Send("DeleteDynamicParamRelation", new { destId, destName, sourceId, sourceName }).Error == 0;
	}

	public bool TryGetDynamicParamRelations(uint objectId, string name, out IList<KeyValuePair<uint, string>> sources)
	{
		sources = null;
		if (!TrySend("GetDynamicParamRelationByKey", new { objectId, name }, out JsonElement body)
			|| !body.TryGetProperty("items", out JsonElement items)
			|| items.ValueKind != JsonValueKind.Array)
		{
			return false;
		}
		List<KeyValuePair<uint, string>> list = new List<KeyValuePair<uint, string>>();
		foreach (JsonElement item in items.EnumerateArray())
		{
			list.Add(new KeyValuePair<uint, string>(ReadUInt(item, "sourceId"), ReadString(item, "sourceName")));
		}
		sources = list;
		return true;
	}

	public bool TrySetGroupIo(uint groupId, string[] inputNames, string[] outputNames)
	{
		return _client.Send("SetGroupIO", new { groupId, inputNames, outputNames }).Error == 0;
	}

	public bool TrySetProcedureIo(uint procedureId, string[] inputNames, string[] outputNames)
	{
		return _client.Send("SetProcedureIO", new { procedureId, inputNames, outputNames }).Error == 0;
	}

	public bool TryRenameModuleInput(uint moduleId, string oldName, string newName)
	{
		return _client.Send("ModifyModuleSubInputName", new { moduleId, oldName, newName }).Error == 0;
	}

	public bool TryCopyModuleParams(uint sourceId, uint destId, bool algorithmOnly)
	{
		string command = algorithmOnly ? "CopyModuleAlgParam" : "CopyModuleParam_V320";
		return _client.Send(command, new { sourceId, destId }).Error == 0;
	}

	public bool TryResetModuleParams(uint moduleId)
	{
		return _client.Send("ResetModuleAlgParam", new { moduleId }).Error == 0;
	}

	public bool NextModuleId(out uint moduleId)
	{
		moduleId = 0u;
		if (!TrySend("GetNextModuleId", new { }, out JsonElement body))
		{
			return false;
		}
		// 0 是合法模块 ID（与原厂一致），成功与否只看应答是否带字段，不能按值判。
		moduleId = ReadUInt(body, "moduleId");
		return body.TryGetProperty("moduleId", out _);
	}

	public bool TryGetContainerRelateModule(uint containerId, int relateModuleType, out uint relateModuleId, out string relateModuleName)
	{
		relateModuleId = 0u;
		relateModuleName = string.Empty;
		if (!TrySend("ContainerRelateModule", new { containerId, relateModuleType = (uint)relateModuleType }, out JsonElement body))
		{
			return false;
		}
		if (!body.TryGetProperty("found", out JsonElement found) || found.ValueKind != JsonValueKind.True)
		{
			return false;
		}
		relateModuleId = ReadUInt(body, "relateModuleId");
		relateModuleName = ReadString(body, "relateModuleName") ?? string.Empty;
		return relateModuleId != 0u;
	}

	public bool TryAddModule(uint processId, string moduleName, out uint moduleId)
	{
		moduleId = 0u;
		if (!TrySend("AddModule", new { procedureId = processId, moduleName, displayName = moduleName }, out JsonElement body))
		{
			return false;
		}
		moduleId = ReadUInt(body, "moduleId");
		return moduleId != 0u;
	}

	public bool TryCreateModule(uint parentId, uint parentNodeType, string moduleName, string displayName, out uint moduleId, out string createdDisplayName)
	{
		moduleId = 0u;
		createdDisplayName = string.IsNullOrEmpty(displayName) ? moduleName : displayName;
		if (!TrySend("AddModule", new
		{
			parentId,
			parentNodeType,
			moduleName,
			// 原厂 VmModule.cs:2337-2338 传的是 GetLang 后的显示名，不是英文类型名。
			displayName = createdDisplayName
		}, out JsonElement body))
		{
			return false;
		}
		moduleId = ReadUInt(body, "moduleId");
		string returnedName = ReadString(body, "displayName");
		if (!string.IsNullOrEmpty(returnedName))
		{
			createdDisplayName = returnedName;
		}
		return moduleId != 0u;
	}

	public bool TryExportModulesToBytes(uint[] moduleIds, out byte[] payload)
	{
		payload = null;
		if (!TrySend("ExportMultiModuleData", new { moduleIds }, EngineTimeoutMs, out JsonElement body))
		{
			return false;
		}
		payload = ReadBytes(body, "data");
		return payload != null && payload.Length > 0;
	}

	public bool TryImportProcess(string path, out uint processId, out string processName)
	{
		processId = 0u;
		processName = string.Empty;
		if (!TrySend("FrameImportProcedure", new { path = AbsolutePath(path) }, EngineTimeoutMs, out JsonElement body))
		{
			return false;
		}
		processId = ReadUInt(body, "procedureId");
		processName = ReadString(body, "procedureName") ?? string.Empty;
		return processId != 0u;
	}

	public bool TryImportGroupModule(uint processId, uint groupId, string path, out uint newGroupId, out string newGroupName)
	{
		newGroupId = 0u;
		newGroupName = string.Empty;
		if (!TrySend("FrameImportGroup", new { processId, groupId, path = AbsolutePath(path) }, EngineTimeoutMs, out JsonElement body))
		{
			return false;
		}
		newGroupId = ReadUInt(body, "groupId");
		newGroupName = ReadString(body, "groupName") ?? string.Empty;
		return newGroupId != 0u;
	}

	public bool TryImportIndependentGroup(uint processId, string path, out uint newGroupId, out string newGroupName)
	{
		newGroupId = 0u;
		newGroupName = string.Empty;
		if (!TrySend("ImportIndependentGroup", new { processId, path = AbsolutePath(path) }, EngineTimeoutMs, out JsonElement body))
		{
			return false;
		}
		newGroupId = ReadUInt(body, "groupId");
		newGroupName = ReadString(body, "groupName") ?? string.Empty;
		return newGroupId != 0u;
	}

	public bool TryImportModuleDataEx(uint parentId, string displayName, byte[] payload, out uint moduleId, out string moduleName, out uint moduleType, out uint processId)
	{
		moduleId = 0u;
		moduleName = string.Empty;
		moduleType = 0u;
		processId = 0u;
		if (!TrySend("ImportModuleDataEx", new
		{
			parentId,
			displayName,
			data = Convert.ToBase64String(payload ?? Array.Empty<byte>())
		}, EngineTimeoutMs, out JsonElement body))
		{
			return false;
		}
		moduleId = ReadUInt(body, "moduleId");
		moduleName = ReadString(body, "moduleName") ?? string.Empty;
		moduleType = ReadUInt(body, "moduleType");
		processId = ReadUInt(body, "processId");
		return moduleId != 0u;
	}

	public bool TrySetGroupIoReportMode(uint groupId, uint mode)
	{
		return _client.Send("SetGroupIOReportMode", new { groupId, mode }).Error == 0;
	}

	public bool TryGetGroupIoReportMode(uint groupId, out uint mode)
	{
		mode = 0u;
		if (!TrySend("GetGroupIOReportMode", new { groupId }, out JsonElement body))
		{
			return false;
		}
		mode = ReadUInt(body, "mode");
		return true;
	}

	public bool TryGetModuleErrors(uint processId, out IList<(uint ModuleId, int ErrorCode, string ModuleName, string DisplayName)> errors)
	{
		errors = null;
		if (!TrySend("GetModuErrorInfoList", new { procedureId = processId }, out JsonElement body)
			|| !body.TryGetProperty("items", out JsonElement items)
			|| items.ValueKind != JsonValueKind.Array)
		{
			return false;
		}
		List<(uint, int, string, string)> list = new List<(uint, int, string, string)>();
		foreach (JsonElement item in items.EnumerateArray())
		{
			int code = item.TryGetProperty("errorCode", out JsonElement errorElement) && errorElement.TryGetInt32(out int parsed)
				? parsed : 0;
			list.Add((ReadUInt(item, "moduleId"), code,
				ReadString(item, "moduleName") ?? string.Empty,
				ReadString(item, "displayName") ?? string.Empty));
		}
		errors = list;
		return true;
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
		// 原厂 DeleteGroupAndSons：删组本身连同子模块，服务端 DeleteOneModuleById 同一语义。
		PlatformResponse response = _client.Send("DeleteOneModuleById", new { moduleId = groupId });
		return response.Error == 0;
	}

	public bool TrySetCustomOutputSubscription(uint processId, int outputType, string inputName, uint publishModuleId, string outputName, int ifDelete)
	{
		return _client.Send("SetOutputFilter", new
		{
			procedureId = processId,
			outputType = (uint)outputType,
			inputName,
			publishModuleId,
			outputName,
			ifDelete = (uint)ifDelete
		}).Error == 0;
	}

	public bool TryClearCustomOutputs(uint processId)
	{
		return _client.Send("ClearProcOutputFilter", new { procedureId = processId }).Error == 0;
	}

	/// <summary>登记/撤销结果订阅（原厂 IMVS_SubscribeResultEx / IMVS_UnSubscribeResultEx）。</summary>
	public bool SetResultSubscription(SevResultSubscribe subscription, bool delete)
	{
		if (subscription == null)
		{
			return false;
		}
		return _client.Send(delete ? "UnsubscribeResult" : "SubscribeResult", new
		{
			subModuleId = subscription.SubModuleId,
			subInput = subscription.SubInput,
			pubModuleId = subscription.PubModuleId,
			pubOutput = subscription.PubOutput,
			isPubConstant = subscription.IsPubConstant,
			indexModuleId = subscription.IndexModuleId,
			index = subscription.Index,
			isIndexConstant = subscription.IsIndexConstant
		}, EngineTimeoutMs).Error == 0;
	}

	/// <summary>查询结果订阅（原厂 IMVS_GetMultiModuleSubscribe）；返回 null 表示服务端不可用。</summary>
	public IList<SevResultSubscribe> GetResultSubscriptions(uint[] moduleIds)
	{
		if (!TrySend("GetSubscribeResult", new { moduleIds }, out JsonElement body)
			|| !body.TryGetProperty("subscriptions", out JsonElement items)
			|| items.ValueKind != JsonValueKind.Array)
		{
			return null;
		}
		List<SevResultSubscribe> list = new List<SevResultSubscribe>();
		foreach (JsonElement item in items.EnumerateArray())
		{
			list.Add(new SevResultSubscribe
			{
				SubModuleId = item.TryGetProperty("subModuleId", out JsonElement subId) && subId.TryGetUInt32(out uint sm) ? sm : 0u,
				SubInput = item.TryGetProperty("subInput", out JsonElement subInput) ? subInput.GetString() : null,
				PubModuleId = item.TryGetProperty("pubModuleId", out JsonElement pubId) && pubId.TryGetUInt32(out uint pm) ? pm : 0u,
				PubOutput = item.TryGetProperty("pubOutput", out JsonElement pubOutput) ? pubOutput.GetString() : null,
				IsPubConstant = item.TryGetProperty("isPubConstant", out JsonElement pubConst) && pubConst.TryGetUInt32(out uint pc) ? pc : 0u,
				IndexModuleId = item.TryGetProperty("indexModuleId", out JsonElement indexId) && indexId.TryGetUInt32(out uint im) ? im : 0u,
				Index = item.TryGetProperty("index", out JsonElement index) ? index.GetString() : null,
				IsIndexConstant = item.TryGetProperty("isIndexConstant", out JsonElement indexConst) && indexConst.TryGetUInt32(out uint ic) ? ic : 0u
			});
		}
		return list;
	}

	/// <summary>删除某模块输入端口上的订阅（原厂 IMVS_DeleteIOBeSubscribedByParams）。</summary>
	public bool DeleteIoSubscribedByParams(uint moduleId, string ioName)
	{
		return _client.Send("DeleteIoSubscribed", new { moduleId, ioName }, EngineTimeoutMs).Error == 0;
	}

	/// <summary>登记/撤销参数绑定（原厂 IMVS_BindGlobalVarParam / IMVS_SetModuleParamBinding）。</summary>
	public bool SetParamBinding(bool globalVar, uint moduleId, string paramName, byte[] item)
	{
		if (item == null || item.Length == 0)
		{
			return false;
		}
		return _client.Send("SetParamBinding", new
		{
			globalVar,
			moduleId,
			paramName,
			data = Convert.ToBase64String(item)
		}, EngineTimeoutMs).Error == 0;
	}

	public bool DeleteParamBinding(bool globalVar, uint moduleId, string paramName)
	{
		return _client.Send("DelParamBinding", new { globalVar, moduleId, paramName }, EngineTimeoutMs).Error == 0;
	}

	/// <summary>取某模块的全部参数绑定项（每项为结构体原始字节）；返回 null 表示服务端不可用。</summary>
	public IList<byte[]> GetParamBindings(uint moduleId, bool globalVar)
	{
		if (!TrySend("GetParamBindings", new { moduleId, globalVar }, out JsonElement body)
			|| !body.TryGetProperty("items", out JsonElement items)
			|| items.ValueKind != JsonValueKind.Array)
		{
			return null;
		}
		List<byte[]> list = new List<byte[]>();
		foreach (JsonElement item in items.EnumerateArray())
		{
			string data = item.ValueKind == JsonValueKind.String ? item.GetString() : null;
			if (!string.IsNullOrEmpty(data))
			{
				list.Add(Convert.FromBase64String(data));
			}
		}
		return list;
	}

	/// <summary>登记模块连接边（原厂 IMVS_ConnectOneModule）。</summary>
	public bool ConnectModules(uint preModuleId, uint nextModuleId)
	{
		return _client.Send("ConnectModules", new { preModuleId, nextModuleId }).Error == 0;
	}

	/// <summary>撤销模块连接边（原厂 IMVS_DisConnectOneModule）。</summary>
	public bool DisconnectModules(uint preModuleId, uint nextModuleId)
	{
		return _client.Send("DisconnectModules", new { preModuleId, nextModuleId }).Error == 0;
	}

	/// <summary>查询模块连接边（原厂 IMVS_GetMultiModuleConnect）；返回 null 表示服务端不可用。</summary>
	public IList<(uint PreModuleId, uint NextModuleId)> GetModuleConnects(uint[] moduleIds)
	{
		if (!TrySend("GetModuleConnects", new { moduleIds }, out JsonElement body)
			|| !body.TryGetProperty("edges", out JsonElement items)
			|| items.ValueKind != JsonValueKind.Array)
		{
			return null;
		}
		List<(uint, uint)> list = new List<(uint, uint)>();
		foreach (JsonElement item in items.EnumerateArray())
		{
			// 0 是合法模块 ID，字段存在即计入（不再按值过滤）。
			if (item.TryGetProperty("preModuleId", out JsonElement p) && p.TryGetUInt32(out uint pm)
				&& item.TryGetProperty("nextModuleId", out JsonElement n) && n.TryGetUInt32(out uint nm))
			{
				list.Add((pm, nm));
			}
		}
		return list;
	}

	public bool TryFillFirstLayerTree(uint objectId, uint objectType, IntPtr buffer)
	{
		PlatformResponse response = _client.Send("GetFirstLayerModule", new { objectId });
		if (response.Error != 0 || !response.Body.HasValue
			|| !response.Body.Value.TryGetProperty("items", out JsonElement items))
		{
			return false;
		}
		ImvsSdkDefine.IMVS_NODE_TREE_INFO tree = new ImvsSdkDefine.IMVS_NODE_TREE_INFO
		{
			nChildNodeNum = 0,
			astChildNodeInfo = new ImvsSdkDefine.IMVS_MODULE_INFO[ModuleCapacity]
		};
		for (int i = 0; i < ModuleCapacity; i++)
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
			if (index >= ModuleCapacity)
			{
				break;
			}
			tree.astChildNodeInfo[index] = new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				nNodeID = ReadUInt(item, "nodeId"),
				strDisplayName = StringUtil.UTF8GetFixLenBytes(ReadString(item, "displayName") ?? string.Empty, 256),
				strModuleName = StringUtil.UTF8GetFixLenBytes(ReadString(item, "moduleName") ?? string.Empty, 64),
				nModuleType = ReadUInt(item, "moduleType"),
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
				Name = ReadString(item, "name"),
				TypeName = ReadString(item, "typeName"),
				IsCombination = item.TryGetProperty("isCombination", out JsonElement comb)
					&& comb.ValueKind == JsonValueKind.True,
				ExtraData = ReadString(item, "extraData")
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
		value = null;
		if (!TrySend("GetParamList", new { objectId = moduleId, name = key }, out JsonElement body))
		{
			return false;
		}
		if (!body.TryGetProperty("exists", out JsonElement exists) || exists.ValueKind != JsonValueKind.True)
		{
			return false;
		}
		if (body.TryGetProperty("found", out JsonElement found) && found.ValueKind == JsonValueKind.True)
		{
			value = ReadBytes(body, "items", "data");
		}
		return true;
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
		return _client.Send("DeleteUIParam", new { moduleId, name = key }).Error == 0;
	}

	public bool ClearUIParams(uint moduleId)
	{
		return _client.Send("ClearUIParam", new { moduleId }).Error == 0;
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
		value = null;
		if (!TrySend("GetBinaryParam", new { moduleId, name = key }, out JsonElement body))
		{
			return false;
		}
		if (body.TryGetProperty("exists", out JsonElement exists) && exists.ValueKind == JsonValueKind.True)
		{
			value = ReadBytes(body, "data");
		}
		return true;
	}

	public bool SetBinaryParam(uint moduleId, string key, byte[] value)
	{
		return _client.Send("SetBinaryParam", new
		{
			moduleId,
			name = key,
			data = Convert.ToBase64String(value ?? Array.Empty<byte>())
		}).Error == 0;
	}

	public bool TryExecuteProcedure(uint processId, out bool isNormal, out uint executeCount)
	{
		PlatformResponse response = _client.Send("ExecuteOnce", new { procedureId = processId }, EngineTimeoutMs);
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
		return _client.Send("SelfExecuteOneModule", new { moduleId }, EngineTimeoutMs).Error == 0;
	}

	public bool TryQueryModuleResults(uint moduleId, uint executeCount, int index, int requestNum, out IList<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> results, out int totalNum)
	{
		results = null;
		totalNum = 0;
		if (!TrySend("QueryModuleHistoryResult", new { moduleId, executeCount, index, requestNum }, out JsonElement body))
		{
			return false;
		}
		if (body.TryGetProperty("totalNum", out JsonElement total) && total.TryGetInt32(out int parsedTotal))
		{
			totalNum = parsedTotal;
		}
		List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> list =
			new List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data>();
		if (body.TryGetProperty("items", out JsonElement items) && items.ValueKind == JsonValueKind.Array)
		{
			foreach (JsonElement record in items.EnumerateArray())
			{
				List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data> infos =
					new List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data>();
				if (record.TryGetProperty("values", out JsonElement values) && values.ValueKind == JsonValueKind.Array)
				{
					foreach (JsonElement value in values.EnumerateArray())
					{
						infos.Add(DecodeResultValue(value));
					}
				}
				list.Add(new ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data
				{
					nModuleID = moduleId,
					nExecuteCount = ReadUInt(record, "executeCount"),
					nResultNum = infos.Count,
					pInfo = infos.ToArray(),
					strReCommand = new byte[16],
					nReserved = new uint[3],
					nReservedEx = new uint[4]
				});
			}
		}
		results = list;
		return true;
	}

	/// <summary>把一条结果值 JSON 还原成原厂结果结构（raw 数组按类型填，text 仅为显示辅助）。</summary>
	private static ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data DecodeResultValue(JsonElement value)
	{
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data info = new ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data
		{
			strParamName = ReadString(value, "name") ?? string.Empty,
			nParamType = (int)ReadUInt(value, "paramType"),
			nValueStatus = (int)ReadUInt(value, "status"),
			nValueNum = (int)ReadUInt(value, "num"),
			nReserved = new uint[4]
		};
		if (value.TryGetProperty("ints", out JsonElement ints) && ints.ValueKind == JsonValueKind.Array)
		{
			List<int> numbers = new List<int>();
			foreach (JsonElement item in ints.EnumerateArray())
			{
				if (item.TryGetInt32(out int number))
				{
					numbers.Add(number);
				}
			}
			info.pIntValue = numbers.ToArray();
		}
		if (value.TryGetProperty("floats", out JsonElement floats) && floats.ValueKind == JsonValueKind.Array)
		{
			List<float> numbers = new List<float>();
			foreach (JsonElement item in floats.EnumerateArray())
			{
				if (item.TryGetSingle(out float number))
				{
					numbers.Add(number);
				}
			}
			info.pFloatValue = numbers.ToArray();
		}
		if (value.TryGetProperty("doubles", out JsonElement doubles) && doubles.ValueKind == JsonValueKind.Array)
		{
			List<double> numbers = new List<double>();
			foreach (JsonElement item in doubles.EnumerateArray())
			{
				if (item.TryGetDouble(out double number))
				{
					numbers.Add(number);
				}
			}
			info.pDoubleValue = numbers.ToArray();
		}
		if (value.TryGetProperty("strings", out JsonElement strings) && strings.ValueKind == JsonValueKind.Array)
		{
			List<ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX> items =
				new List<ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX>();
			foreach (JsonElement item in strings.EnumerateArray())
			{
				items.Add(new ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX
				{
					strValue = item.ValueKind == JsonValueKind.String ? item.GetString() : null,
					nReserved = new uint[4]
				});
			}
			info.pStringValue = items.ToArray();
		}
		byte[] bytes = ReadBytes(value, "data");
		if (bytes != null)
		{
			info.pByteValue = new[]
			{
				new ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX_Data
				{
					hexValue = bytes,
					nReserved = new uint[4]
				}
			};
		}
		return info;
	}

	public bool TryGetModuleProcessId(uint moduleId, out uint processId)
	{
		processId = 0u;
		if (!TrySend("GetModuleInfo", new { moduleId }, out JsonElement body))
		{
			return false;
		}
		processId = ReadUInt(body, "processId");
		return true;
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
			uint id = ReadUInt(item, "procedureId");
			if (id != 0u)
			{
				list.Add(new KeyValuePair<uint, string>(id, ReadString(item, "procedureName") ?? string.Empty));
			}
		}
		return list;
	}

	public bool TryGetAutoSaveSolState(out uint state)
	{
		state = 0u;
		if (!TrySend("AutoSaveSol", new { action = "get" }, out JsonElement body))
		{
			return false;
		}
		state = ReadUInt(body, "state");
		return true;
	}

	public bool TrySetAutoSaveSolState(uint state)
	{
		return _client.Send("AutoSaveSol", new { action = "set", state }).Error == 0;
	}

	public bool TryGetGlobalConfig(uint moduleId, string name, out string value)
	{
		value = null;
		if (!TrySend("GlobalConfig", new { action = "get", moduleId, name }, out JsonElement body))
		{
			return false;
		}
		value = body.TryGetProperty("value", out JsonElement element) && element.ValueKind == JsonValueKind.String
			? element.GetString() : null;
		return true;
	}

	public bool TrySetGlobalConfig(uint moduleId, string name, string value)
	{
		return _client.Send("GlobalConfig", new { action = "set", moduleId, name, value }).Error == 0;
	}

	public bool TryGetSaveImageModuBigFile(uint moduleId, out string path, out bool enable)
	{
		path = null;
		enable = false;
		if (!TrySend("GetSaveImageModuleBigfile", new { moduleId }, out JsonElement body))
		{
			return false;
		}
		path = ReadString(body, "path");
		enable = body.TryGetProperty("enable", out JsonElement flag) && flag.ValueKind == JsonValueKind.True;
		return true;
	}

	public bool TrySetSaveImageModuBigFile(uint moduleId, string path, bool enable)
	{
		return _client.Send("SetSaveImageModuleBigfile", new { moduleId, path, enable }).Error == 0;
	}

	public bool TryGetSolModify(out uint state)
	{
		state = 0u;
		if (!TrySend("SolModify", new { action = "get" }, out JsonElement body))
		{
			return false;
		}
		state = ReadUInt(body, "state");
		return true;
	}

	public bool SetSolModify(uint state)
	{
		return _client.Send("SolModify", new { action = "set", state }).Error == 0;
	}

	public bool TryExportProcess(uint processId, string path)
	{
		return _client.Send("FrameExportProcedure", new { procedureId = processId, path = AbsolutePath(path) }, EngineTimeoutMs).Error == 0;
	}

	public bool TryExportGroupModule(uint groupId, string path)
	{
		return _client.Send("FrameExportGroup", new { groupId, path = AbsolutePath(path) }, EngineTimeoutMs).Error == 0;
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
		policy = default;
		if (!TrySend("GetProcRunPolicy", new { }, out JsonElement body)
			|| !body.TryGetProperty("policy", out JsonElement element))
		{
			return false;
		}
		policy = DecodeRunPolicy(element);
		return true;
	}

	public bool TrySetProcedureRunPolicy(ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY policy)
	{
		return _client.Send("ControlSetRunParam", new { policy = EncodeRunPolicy(policy) }).Error == 0;
	}

	private static object EncodeRunPolicy(ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY policy)
	{
		List<object> custom = new List<object>();
		ImvsSdkDefine.IMVS_PROCEDURE_CUSTOM_RUN_POLICY_LIST list = policy.stCustomRunPolicy;
		if (list.stPolicyList != null)
		{
			int count = Math.Min(Math.Max(list.nNum, 0), list.stPolicyList.Length);
			for (int i = 0; i < count; i++)
			{
				ImvsSdkDefine.IMVS_PROCEDURE_CUSTOM_RUN_POLICY item = list.stPolicyList[i];
				custom.Add(new
				{
					processId = item.nProcessID,
					threadNum = item.nThreadNum,
					cpuCore = StringUtil.UTF8GetString(item.chCpuCore)
				});
			}
		}
		return new { runPolicy = policy.nRunPolicy, customIndex = policy.nCustomIndex, custom };
	}

	private static ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY DecodeRunPolicy(JsonElement element)
	{
		ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY policy = default;
		policy.nReserved = new uint[4];
		policy.stCustomRunPolicy = new ImvsSdkDefine.IMVS_PROCEDURE_CUSTOM_RUN_POLICY_LIST
		{
			nNum = 0,
			stPolicyList = new ImvsSdkDefine.IMVS_PROCEDURE_CUSTOM_RUN_POLICY[32],
			nReserved = new uint[4]
		};
		if (element.TryGetProperty("runPolicy", out JsonElement runPolicy) && runPolicy.TryGetInt32(out int parsedPolicy))
		{
			policy.nRunPolicy = parsedPolicy;
		}
		if (element.TryGetProperty("customIndex", out JsonElement customIndex) && customIndex.TryGetInt32(out int parsedIndex))
		{
			policy.nCustomIndex = parsedIndex;
		}
		if (element.TryGetProperty("custom", out JsonElement custom) && custom.ValueKind == JsonValueKind.Array)
		{
			int index = 0;
			foreach (JsonElement item in custom.EnumerateArray())
			{
				if (index >= policy.stCustomRunPolicy.stPolicyList.Length)
				{
					break;
				}
				ImvsSdkDefine.IMVS_PROCEDURE_CUSTOM_RUN_POLICY entry = new ImvsSdkDefine.IMVS_PROCEDURE_CUSTOM_RUN_POLICY
				{
					chCpuCore = new byte[1024],
					nReserved = new uint[4]
				};
				if (item.TryGetProperty("processId", out JsonElement processId) && processId.TryGetInt32(out int parsedProcess))
				{
					entry.nProcessID = parsedProcess;
				}
				if (item.TryGetProperty("threadNum", out JsonElement threadNum) && threadNum.TryGetInt32(out int parsedThread))
				{
					entry.nThreadNum = parsedThread;
				}
				if (item.TryGetProperty("cpuCore", out JsonElement cpuCore) && cpuCore.ValueKind == JsonValueKind.String)
				{
					entry.chCpuCore = StringUtil.UTF8GetFixLenBytes(cpuCore.GetString(), 1024);
				}
				policy.stCustomRunPolicy.stPolicyList[index] = entry;
				index++;
			}
			policy.stCustomRunPolicy.nNum = index;
		}
		return policy;
	}

	public bool TryGetModuleResultBuffer(out bool enable, out uint num)
	{
		enable = false;
		num = 0u;
		if (!TrySend("ModuleResultBuffer", new { action = "get" }, out JsonElement body))
		{
			return false;
		}
		enable = body.TryGetProperty("enable", out JsonElement flag) && flag.ValueKind == JsonValueKind.True;
		num = ReadUInt(body, "num");
		return true;
	}

	public bool TrySetModuleResultBuffer(bool enable, uint num)
	{
		return _client.Send("ModuleResultBuffer", new { action = "set", enable, num }).Error == 0;
	}

	public bool SetReportModuleResult(int mode, uint moduleId, bool enable)
	{
		string command = mode switch
		{
			1 => "ReportNoneResult",
			2 => "ReportAllResult",
			3 => "ReportSelectResult",
			_ => null
		};
		if (command == null)
		{
			return false;
		}
		return _client.Send(command, mode == 3 ? new { moduleId, enable } : new { }).Error == 0;
	}

	public bool SetReportModuleWhitelist(uint[] moduleIds)
	{
		return _client.Send("SetReportWhitelist", new { moduleIds }).Error == 0;
	}

	public bool TrySaveSolution(string path, string password)
	{
		PlatformResponse response = _client.Send("SaveSolution", new { path = AbsolutePath(path) }, EngineTimeoutMs);
		return response.Error == 0;
	}

	public bool TryLoadSolution(string path, string password)
	{
		PlatformResponse response = _client.Send("LoadSolution", new { path = AbsolutePath(path) }, EngineTimeoutMs);
		return response.Error == 0;
	}

	public bool TryValidateSolution(string path, out bool hasPassword, out bool validFormat)
	{
		hasPassword = false;
		validFormat = false;
		if (!TrySend("CheckSolution", new { path = AbsolutePath(path) }, out JsonElement body))
		{
			return false;
		}
		hasPassword = body.TryGetProperty("hasPassword", out JsonElement password) && password.ValueKind == JsonValueKind.True;
		validFormat = body.TryGetProperty("validFormat", out JsonElement format) && format.ValueKind == JsonValueKind.True;
		return body.TryGetProperty("valid", out JsonElement valid) && valid.ValueKind == JsonValueKind.True;
	}

	public bool TryGetSolutionVersion(string path, out string targetVersion, out string currentVersion)
	{
		targetVersion = null;
		currentVersion = null;
		if (!TrySend("GetSolutionVersion", new { path = AbsolutePath(path) }, out JsonElement body))
		{
			return false;
		}
		targetVersion = ReadString(body, "targetVersion");
		currentVersion = ReadString(body, "currentVersion");
		return true;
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
		PlatformResponse response = _client.Send("SaveSolution", new { }, EngineTimeoutMs);
		return response.Error == 0;
	}

	public bool TryGetFileVersion(string path, out string version)
	{
		version = null;
		if (!TrySend("GetFileVersion", new { path = AbsolutePath(path) }, out JsonElement body))
		{
			return false;
		}
		version = ReadString(body, "version");
		return version != null;
	}

	public bool TryGetObjectLimits(out uint maxProcessNum, out uint maxModuleNum)
	{
		maxProcessNum = 0u;
		maxModuleNum = 0u;
		if (!TrySend("ObjectLimits", new { }, out JsonElement body))
		{
			return false;
		}
		maxProcessNum = ReadUInt(body, "maxProcessNum");
		maxModuleNum = ReadUInt(body, "maxModuleNum");
		return true;
	}

	public bool TrySetMaxModuleNum(uint maxModuleNum)
	{
		return _client.Send("SetMaxModuleNum", new { maxModuleNum }).Error == 0;
	}

	private static uint ReadUInt(JsonElement element, string property)
	{
		return element.TryGetProperty(property, out JsonElement value) && value.TryGetUInt32(out uint result)
			? result : 0u;
	}

	private static string ReadString(JsonElement element, string property)
	{
		return element.TryGetProperty(property, out JsonElement value) && value.ValueKind == JsonValueKind.String
			? value.GetString() : null;
	}

	/// <summary>从 base64 字段还原字节；字段缺失返回 null（区别于「空字节」）。</summary>
	private static byte[] ReadBytes(JsonElement element, string property)
	{
		string text = ReadString(element, property);
		if (text == null)
		{
			return null;
		}
		return Convert.FromBase64String(text);
	}

	/// <summary>取 items[0].property 的 base64（单键查询用）。</summary>
	private static byte[] ReadBytes(JsonElement element, string arrayProperty, string property)
	{
		if (!element.TryGetProperty(arrayProperty, out JsonElement array)
			|| array.ValueKind != JsonValueKind.Array)
		{
			return null;
		}
		foreach (JsonElement item in array.EnumerateArray())
		{
			byte[] bytes = ReadBytes(item, property);
			if (bytes != null)
			{
				return bytes;
			}
		}
		return null;
	}
}
