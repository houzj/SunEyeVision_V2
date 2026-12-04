using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.Json;
using SunEyeVision.PlatformProtocol;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.PlatformService;

/// <summary>
/// 后端命令族（第三批）：把 <see cref="ISevPlatformHostBackend"/> 剩余入口原样挂到协议上。
///
/// 服务进程本身就是引擎宿主，<see cref="SevPlatformHostBackend.Current"/> 在服务端指向
/// 托管对象图实现（<c>SevCorePlatformBackend</c>）。因此这里的处理器全部是**薄转发**：
/// 语义只有一份（对象图里的那一份），远端与进程内调用不会出现两套行为。
/// 后端返回 false 表示「对象图里没有这个对象 / 没有该端口」这类真实事实，
/// 处理器回明确错误码，绝不返回假成功。
///
/// 命令名来源（逐条可查 <c>PlatformManager.dll</c> 的 <c>CModuleJson::Build*</c> 字面量）：
/// 能对上的直接沿用 — GetAllModuleList/GetModuleState/GetParamList/KeepModuleLastResult?
/// 其中带 Build 字面量的有：GetModuleState、GetParamList、ResetModuleAlgParam、
/// CopyModuleParam_V320、CopyModuleAlgParam、SetGroupIO(Set<..>IO 族无独立字面量，按 SDK 入口)、
/// ContainerRelateModule、GetModuleInfo、FrameImportProcedure、FrameImportGroup、
/// GetModuErrorInfoList(无 Build 字面量，按 IMVS_ 入口)、SetOutputFilter、ClearProcOutputFilter、
/// SelfExecuteOneModule、AutoSaveSol、GetSaveImageModuleBigfile? (BuildGetSaveImageModuleBigfile)、
/// SetSaveImageModuleBigfile、FrameExportProcedure(FrameImport 族对称)、FrameExportGroup、
/// GetProcRunPolicy、ControlSetRunParam、ModuleResultBuffer(无字面量，按 SDK 入口)、
/// ReportAllResult、ReportNoneResult、ReportSelectResult、CheckSolution(按 IMVS_ 入口)、
/// GetAllModuleList / GetModuleListByType / GetFirstLayerModuleConnect(按 IMVS_/SM_ 入口)。
/// 其余（动态参数、全局配置、方案修改标记、对象上限等）原厂经 PF_* 原生通道完成、
/// 没有 JSON 命令名字面量，这里按 SDK 入口命名并在下方各处理器注释里标明，不冒充原厂命令名。
/// </summary>
internal static partial class EngineCommands
{
	private static void RegisterBackend(PlatformServer server)
	{
		server.Register("GetAllModuleList", GetAllModuleList);
		server.Register("GetModuleListByType", GetModuleListByType);
		server.Register("GetModuleState", GetModuleState);
		server.Register("GetFirstLayerModuleConnect", GetFirstLayerModuleConnect);
		server.Register("SetInputValue", SetInputValue);
		server.Register("SetInputImage", SetInputImage);
		server.Register("GetParamList", GetParamList);
		server.Register("DeleteUIParam", DeleteUIParam);
		server.Register("ClearUIParam", ClearUIParam);
		server.Register("GetBinaryParam", GetBinaryParam);
		server.Register("GetBinaryDataLen", GetBinaryDataLen);
		server.Register("SetBinaryParam", SetBinaryParam);
		server.Register("KeepModuleLastResult", KeepModuleLastResult);
		server.Register("AddDynamicParam", AddDynamicParam);
		server.Register("ModifyDynamicParam", ModifyDynamicParam);
		server.Register("DeleteDynamicParam", DeleteDynamicParam);
		server.Register("GetAllDynamicParam", GetAllDynamicParam);
		server.Register("AddDynamicParamRelation", AddDynamicParamRelation);
		server.Register("DeleteDynamicParamRelation", DeleteDynamicParamRelation);
		server.Register("GetDynamicParamRelationByKey", GetDynamicParamRelationByKey);
		server.Register("SetGroupIO", SetGroupIO);
		server.Register("SetProcedureIO", SetProcedureIO);
		server.Register("ModifyModuleSubInputName", ModifyModuleSubInputName);
		server.Register("CopyModuleParam_V320", CopyModuleParam);
		server.Register("CopyModuleAlgParam", CopyModuleAlgParam);
		server.Register("ResetModuleAlgParam", ResetModuleAlgParam);
		server.Register("GetNextModuleId", GetNextModuleId);
		server.Register("ContainerRelateModule", ContainerRelateModule);
		server.Register("GetModuleInfo", GetModuleInfo);
		server.Register("FrameImportProcedure", FrameImportProcedure);
		server.Register("FrameImportGroup", FrameImportGroup);
		server.Register("ImportIndependentGroup", ImportIndependentGroup);
		server.Register("ImportModuleDataEx", ImportModuleDataEx);
		server.Register("SetGroupIOReportMode", SetGroupIOReportMode);
		server.Register("GetGroupIOReportMode", GetGroupIOReportMode);
		server.Register("GetModuErrorInfoList", GetModuErrorInfoList);
		server.Register("SetOutputFilter", SetOutputFilter);
		server.Register("ClearProcOutputFilter", ClearProcOutputFilter);
		server.Register("SelfExecuteOneModule", SelfExecuteOneModule);
		server.Register("AutoSaveSol", AutoSaveSol);
		server.Register("GlobalConfig", GlobalConfig);
		server.Register("GetSaveImageModuleBigfile", GetSaveImageModuleBigfile);
		server.Register("SetSaveImageModuleBigfile", SetSaveImageModuleBigfile);
		server.Register("SolModify", SolModify);
		server.Register("FrameExportProcedure", FrameExportProcedure);
		server.Register("FrameExportGroup", FrameExportGroup);
		server.Register("GetProcRunPolicy", GetProcRunPolicy);
		server.Register("ControlSetRunParam", ControlSetRunParam);
		server.Register("ModuleResultBuffer", ModuleResultBuffer);
		server.Register("ReportAllResult", ReportAllResult);
		server.Register("ReportNoneResult", ReportNoneResult);
		server.Register("ReportSelectResult", ReportSelectResult);
		server.Register("SetReportWhitelist", SetReportWhitelist);
		server.Register("CheckSolution", CheckSolution);
		server.Register("GetFileVersion", GetFileVersion);
		server.Register("ObjectLimits", ObjectLimits);
		server.Register("SetMaxModuleNum", SetMaxModuleNum);
	}

	/// <summary>引擎后端；未初始化时先初始化（与服务端其他命令同一入口）。</summary>
	private static ISevPlatformHostBackend Backend()
	{
		EngineHost.Initialize();
		return SevPlatformHostBackend.Current;
	}

	/// <summary>后端事实性 false → 明确错误码（不返回假成功）。</summary>
	private static PlatformResponse NotFound(string message)
	{
		return Error(PlatformCommand.NotSupported, message);
	}

	/// <summary>模块不存在（原厂 <c>0xE0000302</c>，见 moduleframe-pseudocode/03024_18010ad10）。</summary>
	private static PlatformResponse ModuleNotFound(uint moduleId)
	{
		return Error(PlatformCommand.ModuleNotFound, "模块不存在：" + moduleId);
	}

	/// <summary>流程不存在（原厂 <c>0xE0000316</c>，见 moduleframe-pseudocode/03058_180112290:13-16）。</summary>
	private static PlatformResponse ProcedureNotFound(uint procedureId)
	{
		return Error(PlatformCommand.ProcedureNotFound, "流程不存在：" + procedureId);
	}

	/// <summary>
	/// 用托管临时缓冲调用后端的结构体填充方法，再读回成 JSON 条目。
	/// 这样“哪些模块、什么名字、什么类型”只由对象图实现决定，服务端不重复一份遍历逻辑。
	/// </summary>
	private static List<object> ReadModuleInfoBuffer(Func<IntPtr, bool> fill)
	{
		int size = Marshal.SizeOf<ImvsSdkDefine.IMVS_MODULE_INFO_LIST>();
		IntPtr buffer = Marshal.AllocHGlobal(size);
		try
		{
			if (!fill(buffer))
			{
				return null;
			}
			ImvsSdkDefine.IMVS_MODULE_INFO_LIST list =
				Marshal.PtrToStructure<ImvsSdkDefine.IMVS_MODULE_INFO_LIST>(buffer);
			List<object> items = new List<object>((int)list.nNum);
			for (int i = 0; i < list.nNum; i++)
			{
				ImvsSdkDefine.IMVS_MODULE_INFO info = list.astModuleInfo[i];
				items.Add(new
				{
					nodeId = info.nNodeID,
					displayName = StringUtil.UTF8GetString(info.strDisplayName),
					moduleName = StringUtil.UTF8GetString(info.strModuleName),
					moduleType = info.nModuleType,
					processId = info.nProcessID,
					isFatherLoop = info.nIsFatherLoop,
					algorithmInitResult = info.nAlgorithmInitResult
				});
			}
			return items;
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	/// <summary>全部模块（原厂 IMVS_GetAllModuleList）。</summary>
	private static PlatformResponse GetAllModuleList(PlatformRequest request)
	{
		List<object> items = ReadModuleInfoBuffer(Backend().TryFillAllModuleList);
		if (items == null)
		{
			return NotFound("方案对象图不可用");
		}
		return new PlatformResponse
		{
			Body = JsonSerializer.SerializeToElement(new { count = items.Count, items })
		};
	}

	/// <summary>按模块类型过滤（原厂 IMVS_GetModuleListByType）。body{moduleType}。</summary>
	private static PlatformResponse GetModuleListByType(PlatformRequest request)
	{
		uint moduleType = ReadUInt(request.Body, "moduleType");
		List<object> items = ReadModuleInfoBuffer(buffer => Backend().TryFillModuleListByType(moduleType, buffer));
		if (items == null)
		{
			return NotFound("方案对象图不可用");
		}
		return new PlatformResponse
		{
			Body = JsonSerializer.SerializeToElement(new { moduleType, count = items.Count, items })
		};
	}

	/// <summary>
	/// 按模块 ID 批量读使能状态（原厂 IMVS_GetMultiModuEnableState / GetMultiObjectLoadState）。
	/// body{moduleIds[]} → items[{moduleId, enable, callback}]。
	/// </summary>
	private static PlatformResponse GetModuleState(PlatformRequest request)
	{
		uint[] moduleIds = ReadUIntArray(request.Body, "moduleIds");
		if (moduleIds == null || moduleIds.Length == 0)
		{
			return Error(PlatformCommand.ParamInvalid, "moduleIds 不能为空");
		}
		ISevPlatformHostBackend backend = Backend();
		int size = Marshal.SizeOf<ImvsSdkDefine.IMVS_MODULE_STATE_LIST>();
		IntPtr buffer = Marshal.AllocHGlobal(size);
		try
		{
			if (!backend.TryFillModuleStateList(moduleIds, buffer))
			{
				return NotFound("方案对象图不可用");
			}
			ImvsSdkDefine.IMVS_MODULE_STATE_LIST list =
				Marshal.PtrToStructure<ImvsSdkDefine.IMVS_MODULE_STATE_LIST>(buffer);
			List<object> items = new List<object>(list.nNum);
			for (int i = 0; i < list.nNum; i++)
			{
				ImvsSdkDefine.IMVS_MODULE_STATE_INFO info = list.astModuState[i];
				items.Add(new { moduleId = info.nModuleId, enable = info.nEnable, callback = info.nCallback });
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { count = items.Count, items })
			};
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	/// <summary>流程的直属模块 ID 列表（原厂 SM_GetFirstLayerModuleConnect 的输入范围）。body{procedureId}。</summary>
	private static PlatformResponse GetFirstLayerModuleConnect(PlatformRequest request)
	{
		uint procedureId = ReadUInt(request.Body, "procedureId");
		if (procedureId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "procedureId 不能为空");
		}
		uint[] ids = Backend().GetFirstLayerModuleIds(procedureId);
		if (ids == null)
		{
			return ProcedureNotFound(procedureId);
		}
		return new PlatformResponse
		{
			Body = JsonSerializer.SerializeToElement(new { procedureId, count = ids.Length, moduleIds = ids })
		};
	}

	/// <summary>
	/// 写模块输入值（原厂 IMVS_SetInputInt / SetInputFloat / SetInputString 三条入口的合并）。
	/// body{moduleId, name, values:[{t:"i"|"f"|"s", v}]}：值类型按入口区分，服务端还原成对应 CLR 类型。
	/// </summary>
	private static PlatformResponse SetInputValue(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		string name = ReadString(request.Body, "name");
		if (string.IsNullOrEmpty(name))
		{
			return Error(PlatformCommand.ParamInvalid, "moduleId 与 name 不能为空");
		}
		List<object> values = new List<object>();
		if (request.Body.HasValue
			&& request.Body.Value.TryGetProperty("values", out JsonElement array)
			&& array.ValueKind == JsonValueKind.Array)
		{
			foreach (JsonElement item in array.EnumerateArray())
			{
				string kind = item.TryGetProperty("t", out JsonElement t) ? t.GetString() : null;
				if (!item.TryGetProperty("v", out JsonElement v))
				{
					return Error(PlatformCommand.ParamInvalid, "values 项缺少 v");
				}
				switch (kind)
				{
					case "i":
						values.Add(v.GetInt32());
						break;
					case "f":
						values.Add((float)v.GetDouble());
						break;
					case "s":
						values.Add(v.GetString());
						break;
					default:
						return Error(PlatformCommand.ParamInvalid, "values 项类型必须是 i/f/s");
				}
			}
		}
		return Backend().SetModuleInputValues(moduleId, name, values.ToArray())
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { moduleId, name, count = values.Count }) }
			: NotFound("模块或输入端口不存在：" + moduleId + "/" + name);
	}

	/// <summary>用像素块替换图像端口像素（原厂 IMVS_SetInputImage）。body{moduleId,name,data(base64)}。</summary>
	private static PlatformResponse SetInputImage(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		string name = ReadString(request.Body, "name");
		byte[] pixels = ReadBase64(request.Body, "data");
		if (string.IsNullOrEmpty(name) || pixels == null)
		{
			return Error(PlatformCommand.ParamInvalid, "moduleId、name、data 不能为空");
		}
		return Backend().SetModuleInputPixels(moduleId, name, pixels)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { moduleId, name, length = pixels.Length }) }
			: ModuleNotFound(moduleId);
	}

	/// <summary>
	/// 读对象的界面参数（原厂 IMVS_GetUIParamValueByObject）。
	/// body{objectId} → 全部；body{objectId,name} → 单键（found 表示键是否存在）。
	/// </summary>
	private static PlatformResponse GetParamList(PlatformRequest request)
	{
		uint objectId = ReadUInt(request.Body, "objectId");
		string name = ReadString(request.Body, "name");
		System.Collections.Generic.IList<KeyValuePair<string, byte[]>> all = Backend().GetUiParams(objectId);
		if (all == null)
		{
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { exists = false, found = false, count = 0, items = Array.Empty<object>() })
			};
		}
		if (!string.IsNullOrEmpty(name))
		{
			foreach (KeyValuePair<string, byte[]> pair in all)
			{
				if (string.Equals(pair.Key, name, StringComparison.Ordinal))
				{
					return new PlatformResponse
					{
						Body = JsonSerializer.SerializeToElement(new
						{
							exists = true,
							found = true,
							count = 1,
							items = new[] { new { name = pair.Key, data = Convert.ToBase64String(pair.Value ?? Array.Empty<byte>()) } }
						})
					};
				}
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { exists = true, found = false, count = 0, items = Array.Empty<object>() })
			};
		}
		List<object> items = new List<object>(all.Count);
		foreach (KeyValuePair<string, byte[]> pair in all)
		{
			items.Add(new { name = pair.Key, data = Convert.ToBase64String(pair.Value ?? Array.Empty<byte>()) });
		}
		return new PlatformResponse
		{
			Body = JsonSerializer.SerializeToElement(new { exists = true, found = true, count = items.Count, items })
		};
	}

	/// <summary>删除单个界面参数（SDK 入口 IMVS_DeleteUIParam，原厂无 JSON 命令名字面量）。</summary>
	private static PlatformResponse DeleteUIParam(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		string name = ReadString(request.Body, "name");
		if (string.IsNullOrEmpty(name))
		{
			return Error(PlatformCommand.ParamInvalid, "moduleId 与 name 不能为空");
		}
		return Backend().DeleteUIParam(moduleId, name)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { moduleId, name }) }
			: ModuleNotFound(moduleId);
	}

	/// <summary>清空界面参数（SDK 入口 IMVS_ClearUIParam，原厂无 JSON 命令名字面量）。</summary>
	private static PlatformResponse ClearUIParam(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		return Backend().ClearUIParams(moduleId)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { moduleId }) }
			: ModuleNotFound(moduleId);
	}

	/// <summary>读模块二进制参数（SDK 入口 IMVS_GetBinaryData，原厂二进制走共享内存通道）。</summary>
	private static PlatformResponse GetBinaryParam(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		string name = ReadString(request.Body, "name");
		if (string.IsNullOrEmpty(name))
		{
			return Error(PlatformCommand.ParamInvalid, "moduleId 与 name 不能为空");
		}
		if (!Backend().TryGetBinaryParam(moduleId, name, out byte[] value))
		{
			return ModuleNotFound(moduleId);
		}
		return new PlatformResponse
		{
			Body = JsonSerializer.SerializeToElement(new
			{
				moduleId,
				name,
				exists = value != null,
				length = value?.Length ?? 0,
				data = value == null ? null : Convert.ToBase64String(value)
			})
		};
	}

	/// <summary>
	/// 读模块二进制参数长度（原厂 <c>IMVS_PF_GET_BINARY_DATA_LEN_INFO</c>：
	/// 入参 nModuleID + strParamName，出参 nDataLength，
	/// 见 iMVS-6000PlatformSDKDefine.h:797-804）。与 <see cref="GetBinaryParam"/> 同源，
	/// 只回长度、不搬数据本体。取不到时回明确错误码：原厂对该情形的 nDataLength 取值未取证，
	/// 不按 0 冒充成功。
	/// </summary>
	private static PlatformResponse GetBinaryDataLen(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		string name = ReadString(request.Body, "name");
		if (moduleId == 0u || string.IsNullOrEmpty(name))
		{
			return Error(PlatformCommand.ParamInvalid, "moduleId 与 name 不能为空");
		}
		if (!Backend().TryGetBinaryParam(moduleId, name, out byte[] value) || value == null)
		{
			return ModuleNotFound(moduleId);
		}
		return new PlatformResponse
		{
			Body = JsonSerializer.SerializeToElement(new
			{
				moduleId,
				name,
				length = value.Length
			})
		};
	}

	/// <summary>写模块二进制参数（SDK 入口 IMVS_SetBinaryData）。body{moduleId,name,data(base64)}。</summary>
	private static PlatformResponse SetBinaryParam(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		string name = ReadString(request.Body, "name");
		byte[] value = ReadBase64(request.Body, "data");
		if (string.IsNullOrEmpty(name) || value == null)
		{
			return Error(PlatformCommand.ParamInvalid, "moduleId、name、data 不能为空");
		}
		return Backend().SetBinaryParam(moduleId, name, value)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { moduleId, name, length = value.Length }) }
			: ModuleNotFound(moduleId);
	}

	/// <summary>模块「失败时保留上次结果」（原厂 IMVS_KeepModuleLastResult）。body{moduleId,keepLast}。</summary>
	private static PlatformResponse KeepModuleLastResult(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		bool? keepLast = ReadBool(request.Body, "keepLast");
		if (!keepLast.HasValue)
		{
			return Error(PlatformCommand.ParamInvalid, "moduleId 与 keepLast 不能为空");
		}
		return Backend().TrySetKeepLastResult(moduleId, keepLast.Value)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { moduleId, keepLast = keepLast.Value }) }
			: ModuleNotFound(moduleId);
	}

	/// <summary>登记动态参数（原厂 IMVS_AddDynamicParam，PF_* 原生通道，无 JSON 命令名）。</summary>
	private static PlatformResponse AddDynamicParam(PlatformRequest request)
	{
		return DynamicParamResult(request, "objectId", "name", null,
			(backend, objectId, name, newName) => backend.TryAddDynamicParam(objectId, name));
	}

	/// <summary>动态参数改名（原厂 IMVS_ModifyDynamicParam）。body{objectId,oldName,newName}。</summary>
	private static PlatformResponse ModifyDynamicParam(PlatformRequest request)
	{
		return DynamicParamResult(request, "objectId", "oldName", "newName",
			(backend, objectId, oldName, newName) => backend.TryModifyDynamicParam(objectId, oldName, newName));
	}

	/// <summary>删除动态参数（原厂 IMVS_DeleteDynamicParam）。</summary>
	private static PlatformResponse DeleteDynamicParam(PlatformRequest request)
	{
		return DynamicParamResult(request, "objectId", "name", null,
			(backend, objectId, name, newName) => backend.TryDeleteDynamicParam(objectId, name));
	}

	private static PlatformResponse DynamicParamResult(PlatformRequest request, string idKey, string nameKey, string newNameKey,
		Func<ISevPlatformHostBackend, uint, string, string, bool> action)
	{
		uint objectId = ReadUInt(request.Body, idKey);
		string name = ReadString(request.Body, nameKey);
		string newName = newNameKey == null ? null : ReadString(request.Body, newNameKey);
		if (string.IsNullOrEmpty(name) || (newNameKey != null && string.IsNullOrEmpty(newName)))
		{
			return Error(PlatformCommand.ParamInvalid, idKey + "、 " + nameKey + (newNameKey == null ? string.Empty : "、" + newNameKey) + " 不能为空");
		}
		return action(Backend(), objectId, name, newName)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { objectId, name, newName }) }
			: NotFound("动态参数操作失败：" + objectId + "/" + name);
	}

	/// <summary>列出动态参数名（原厂 IMVS_GetAllDynamicParam）。body{objectId}。</summary>
	private static PlatformResponse GetAllDynamicParam(PlatformRequest request)
	{
		uint objectId = ReadUInt(request.Body, "objectId");
		if (!Backend().TryGetAllDynamicParam(objectId, out string[] names))
		{
			return NotFound("对象不存在：" + objectId);
		}
		return new PlatformResponse
		{
			Body = JsonSerializer.SerializeToElement(new { objectId, count = names?.Length ?? 0, names = names ?? Array.Empty<string>() })
		};
	}

	/// <summary>登记动态参数来源关系（原厂 IMVS_AddDynamicParamRelation）。</summary>
	private static PlatformResponse AddDynamicParamRelation(PlatformRequest request)
	{
		return RelationResult(request, (backend, destId, destName, sourceId, sourceName) =>
			backend.TryAddDynamicParamRelation(destId, destName, sourceId, sourceName));
	}

	/// <summary>删除动态参数来源关系（原厂 IMVS_DeleteDynamicParamRelation）。</summary>
	private static PlatformResponse DeleteDynamicParamRelation(PlatformRequest request)
	{
		return RelationResult(request, (backend, destId, destName, sourceId, sourceName) =>
			backend.TryDeleteDynamicParamRelation(destId, destName, sourceId, sourceName));
	}

	private static PlatformResponse RelationResult(PlatformRequest request,
		Func<ISevPlatformHostBackend, uint, string, uint, string, bool> action)
	{
		uint destId = ReadUInt(request.Body, "destId");
		string destName = ReadString(request.Body, "destName");
		uint sourceId = ReadUInt(request.Body, "sourceId");
		string sourceName = ReadString(request.Body, "sourceName");
		if (string.IsNullOrEmpty(destName) || string.IsNullOrEmpty(sourceName))
		{
			return Error(PlatformCommand.ParamInvalid, "destId、destName、sourceId、sourceName 不能为空");
		}
		return action(Backend(), destId, destName, sourceId, sourceName)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { destId, destName, sourceId, sourceName }) }
			: NotFound("动态参数关系操作失败：" + destId + "/" + destName);
	}

	/// <summary>查目标参数的来源列表（原厂 IMVS_GetDynamicParamRelationByKey）。body{objectId,name}。</summary>
	private static PlatformResponse GetDynamicParamRelationByKey(PlatformRequest request)
	{
		uint objectId = ReadUInt(request.Body, "objectId");
		string name = ReadString(request.Body, "name");
		if (string.IsNullOrEmpty(name))
		{
			return Error(PlatformCommand.ParamInvalid, "objectId 与 name 不能为空");
		}
		if (!Backend().TryGetDynamicParamRelations(objectId, name, out System.Collections.Generic.IList<KeyValuePair<uint, string>> sources))
		{
			return NotFound("动态参数不存在：" + objectId + "/" + name);
		}
		List<object> items = new List<object>(sources.Count);
		foreach (KeyValuePair<uint, string> pair in sources)
		{
			items.Add(new { sourceId = pair.Key, sourceName = pair.Value });
		}
		return new PlatformResponse
		{
			Body = JsonSerializer.SerializeToElement(new { objectId, name, count = items.Count, items })
		};
	}

	/// <summary>登记组的自定义 IO（原厂 IMVS_SetGroupIO）。body{groupId,inputNames[],outputNames[]}。</summary>
	private static PlatformResponse SetGroupIO(PlatformRequest request)
	{
		uint groupId = ReadUInt(request.Body, "groupId");
		string[] inputs = ReadStringArray(request.Body, "inputNames");
		string[] outputs = ReadStringArray(request.Body, "outputNames");
		if (groupId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "groupId 不能为空");
		}
		return Backend().TrySetGroupIo(groupId, inputs, outputs)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { groupId, inputCount = inputs?.Length ?? 0, outputCount = outputs?.Length ?? 0 }) }
			: ModuleNotFound(groupId);
	}

	/// <summary>登记流程的自定义 IO（原厂 IMVS_SetProcedureIO）。body{procedureId,inputNames[],outputNames[]}。</summary>
	private static PlatformResponse SetProcedureIO(PlatformRequest request)
	{
		uint procedureId = ReadUInt(request.Body, "procedureId");
		string[] inputs = ReadStringArray(request.Body, "inputNames");
		string[] outputs = ReadStringArray(request.Body, "outputNames");
		if (procedureId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "procedureId 不能为空");
		}
		return Backend().TrySetProcedureIo(procedureId, inputs, outputs)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { procedureId, inputCount = inputs?.Length ?? 0, outputCount = outputs?.Length ?? 0 }) }
			: ProcedureNotFound(procedureId);
	}

	/// <summary>改模块输入端口名（原厂 IMVS_ModifyModuleSubInputName）。body{moduleId,oldName,newName}。</summary>
	private static PlatformResponse ModifyModuleSubInputName(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		string oldName = ReadString(request.Body, "oldName");
		string newName = ReadString(request.Body, "newName");
		if (string.IsNullOrEmpty(oldName) || string.IsNullOrEmpty(newName))
		{
			return Error(PlatformCommand.ParamInvalid, "moduleId、oldName、newName 不能为空");
		}
		return Backend().TryRenameModuleInput(moduleId, oldName, newName)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { moduleId, oldName, newName }) }
			: ModuleNotFound(moduleId);
	}

	/// <summary>复制模块参数（原厂 BuildCopyModuleParam_V320）。body{sourceId,destId}。</summary>
	private static PlatformResponse CopyModuleParam(PlatformRequest request)
	{
		uint sourceId = ReadUInt(request.Body, "sourceId");
		uint destId = ReadUInt(request.Body, "destId");
		return Backend().TryCopyModuleParams(sourceId, destId, false)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { sourceId, destId, algorithmOnly = false }) }
			: ModuleNotFound(sourceId);
	}

	/// <summary>只复制算法参数（原厂 BuildCopyModuleAlgParam）。body{sourceId,destId}。</summary>
	private static PlatformResponse CopyModuleAlgParam(PlatformRequest request)
	{
		uint sourceId = ReadUInt(request.Body, "sourceId");
		uint destId = ReadUInt(request.Body, "destId");
		return Backend().TryCopyModuleParams(sourceId, destId, true)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { sourceId, destId, algorithmOnly = true }) }
			: ModuleNotFound(sourceId);
	}

	/// <summary>恢复模块默认参数（原厂 BuildResetModuleAlgParam）。body{moduleId}。</summary>
	private static PlatformResponse ResetModuleAlgParam(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		return Backend().TryResetModuleParams(moduleId)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { moduleId }) }
			: ModuleNotFound(moduleId);
	}

	/// <summary>
	/// 分配新模块 ID。原厂由服务端在 BuildAddOneModule 应答里回 nNodeID；
	/// 本产品客户端需先取号再建（多处节点创建路径共用），故补一条查询命令，无原厂字面量。
	/// </summary>
	private static PlatformResponse GetNextModuleId(PlatformRequest request)
	{
		if (!Backend().NextModuleId(out uint moduleId))
		{
			return NotFound("模块 ID 分配失败");
		}
		return new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { moduleId }) };
	}

	/// <summary>容器下的关联模块（原厂 BuildContainerRelateModule）。body{containerId,relateModuleType}。</summary>
	private static PlatformResponse ContainerRelateModule(PlatformRequest request)
	{
		uint containerId = ReadUInt(request.Body, "containerId");
		int relateType = (int)ReadUInt(request.Body, "relateModuleType");
		if (relateType == 0)
		{
			return Error(PlatformCommand.ParamInvalid, "containerId 与 relateModuleType 不能为空");
		}
		bool found = Backend().TryGetContainerRelateModule(containerId, relateType,
			out uint relateModuleId, out string relateModuleName);
		return new PlatformResponse
		{
			Body = JsonSerializer.SerializeToElement(new { containerId, relateModuleType = relateType, found, relateModuleId, relateModuleName })
		};
	}

	/// <summary>模块归属流程（原厂 BuildGetModuleInfo）。body{moduleId}。</summary>
	private static PlatformResponse GetModuleInfo(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		if (!Backend().TryGetModuleProcessId(moduleId, out uint processId))
		{
			return ModuleNotFound(moduleId);
		}
		return new PlatformResponse
		{
			Body = JsonSerializer.SerializeToElement(new { moduleId, processId })
		};
	}

	/// <summary>导入流程文件（原厂 BuildFrameImportProcedure 的服务端侧动作）。body{path}。</summary>
	private static PlatformResponse FrameImportProcedure(PlatformRequest request)
	{
		string path = ReadString(request.Body, "path");
		if (string.IsNullOrWhiteSpace(path))
		{
			return Error(PlatformCommand.ParamInvalid, "path 不能为空");
		}
		return Backend().TryImportProcess(path, out uint processId, out string processName)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { path, procedureId = processId, procedureName = processName }) }
			: NotFound("导入流程失败：" + path);
	}

	/// <summary>导入组文件（原厂 BuildFrameImportGroup）。body{processId,groupId,path}。</summary>
	private static PlatformResponse FrameImportGroup(PlatformRequest request)
	{
		uint processId = ReadUInt(request.Body, "processId");
		uint groupId = ReadUInt(request.Body, "groupId");
		string path = ReadString(request.Body, "path");
		if (string.IsNullOrWhiteSpace(path) || (processId == 0u && groupId == 0u))
		{
			return Error(PlatformCommand.ParamInvalid, "path 不能为空，且 processId/groupId 至少给一个");
		}
		return Backend().TryImportGroupModule(processId, groupId, path, out uint newGroupId, out string newGroupName)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { groupId = newGroupId, groupName = newGroupName }) }
			: NotFound("导入组失败：" + path);
	}

	/// <summary>独立组导入（原厂 IMVS_ImportIndependentGroup）。body{processId,path}。</summary>
	private static PlatformResponse ImportIndependentGroup(PlatformRequest request)
	{
		uint processId = ReadUInt(request.Body, "processId");
		string path = ReadString(request.Body, "path");
		if (string.IsNullOrWhiteSpace(path))
		{
			return Error(PlatformCommand.ParamInvalid, "path 不能为空");
		}
		return Backend().TryImportIndependentGroup(processId, path, out uint newGroupId, out string newGroupName)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { groupId = newGroupId, groupName = newGroupName }) }
			: NotFound("独立组导入失败：" + path);
	}

	/// <summary>按导出数据建模块（原厂 IMVS_ImportModuleDataEx）。body{parentId,displayName,data(base64)}。</summary>
	private static PlatformResponse ImportModuleDataEx(PlatformRequest request)
	{
		uint parentId = ReadUInt(request.Body, "parentId");
		string displayName = ReadString(request.Body, "displayName");
		byte[] payload = ReadBase64(request.Body, "data");
		if (payload == null)
		{
			return Error(PlatformCommand.ParamInvalid, "data 不能为空");
		}
		return Backend().TryImportModuleDataEx(parentId, displayName, payload,
			out uint moduleId, out string moduleName, out uint moduleType, out uint processId)
			? new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { moduleId, moduleName, moduleType, processId })
			}
			: Error(PlatformCommand.ModuleCreateFailed, "导入模块失败：父节点不存在或数据不可读");
	}

	/// <summary>写组 IO 上报模式（原厂 IMVS_SetGroupIOReportMode）。body{groupId,mode}。</summary>
	private static PlatformResponse SetGroupIOReportMode(PlatformRequest request)
	{
		uint groupId = ReadUInt(request.Body, "groupId");
		uint mode = ReadUInt(request.Body, "mode");
		if (groupId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "groupId 不能为空");
		}
		return Backend().TrySetGroupIoReportMode(groupId, mode)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { groupId, mode }) }
			: ModuleNotFound(groupId);
	}

	/// <summary>读组 IO 上报模式（原厂 IMVS_GetGroupIOReportMode）。body{groupId}。</summary>
	private static PlatformResponse GetGroupIOReportMode(PlatformRequest request)
	{
		uint groupId = ReadUInt(request.Body, "groupId");
		if (groupId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "groupId 不能为空");
		}
		if (!Backend().TryGetGroupIoReportMode(groupId, out uint mode))
		{
			return ModuleNotFound(groupId);
		}
		return new PlatformResponse
		{
			Body = JsonSerializer.SerializeToElement(new { groupId, mode })
		};
	}

	/// <summary>流程最近一次执行的失败模块列表（原厂 IMVS_GetModuErrorInfoList）。body{procedureId}。</summary>
	private static PlatformResponse GetModuErrorInfoList(PlatformRequest request)
	{
		uint procedureId = ReadUInt(request.Body, "procedureId");
		if (procedureId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "procedureId 不能为空");
		}
		if (!Backend().TryGetModuleErrors(procedureId,
			out System.Collections.Generic.IList<(uint ModuleId, int ErrorCode, string ModuleName, string DisplayName)> errors))
		{
			return ProcedureNotFound(procedureId);
		}
		List<object> items = new List<object>(errors.Count);
		foreach ((uint moduleId, int errorCode, string moduleName, string displayName) in errors)
		{
			items.Add(new { moduleId, errorCode, moduleName, displayName });
		}
		return new PlatformResponse
		{
			Body = JsonSerializer.SerializeToElement(new { procedureId, count = items.Count, items })
		};
	}

	/// <summary>
	/// 登记/撤销自定义输出订阅（原厂 BuildSetOutputFilter / BuildDeleteOutputFilter）。
	/// body{procedureId,outputType,inputName,publishModuleId,outputName,ifDelete}。
	/// </summary>
	private static PlatformResponse SetOutputFilter(PlatformRequest request)
	{
		uint procedureId = ReadUInt(request.Body, "procedureId");
		int outputType = (int)ReadUInt(request.Body, "outputType");
		string inputName = ReadString(request.Body, "inputName");
		uint publishModuleId = ReadUInt(request.Body, "publishModuleId");
		string outputName = ReadString(request.Body, "outputName");
		int ifDelete = (int)ReadUInt(request.Body, "ifDelete");
		if (procedureId == 0u || string.IsNullOrEmpty(inputName))
		{
			return Error(PlatformCommand.ParamInvalid, "procedureId 与 inputName 不能为空");
		}
		return Backend().TrySetCustomOutputSubscription(procedureId, outputType, inputName, publishModuleId, outputName, ifDelete)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { procedureId, inputName, ifDelete }) }
			: NotFound("自定义输出订阅操作失败：" + procedureId + "/" + inputName);
	}

	/// <summary>清空流程自定义输出订阅（原厂 BuildClearProcOutputFilter）。body{procedureId}。</summary>
	private static PlatformResponse ClearProcOutputFilter(PlatformRequest request)
	{
		uint procedureId = ReadUInt(request.Body, "procedureId");
		if (procedureId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "procedureId 不能为空");
		}
		return Backend().TryClearCustomOutputs(procedureId)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { procedureId }) }
			: ProcedureNotFound(procedureId);
	}

	/// <summary>单模块自执行（原厂 BuildSelfExecuteOneModule）。body{moduleId}。</summary>
	private static PlatformResponse SelfExecuteOneModule(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		return Backend().TryExecuteModule(moduleId)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { moduleId, executed = true }) }
			: ModuleNotFound(moduleId);
	}

	/// <summary>方案自动保存开关（原厂 BuildAutoSaveSol）。body{action:"get"|"set", state}。</summary>
	private static PlatformResponse AutoSaveSol(PlatformRequest request)
	{
		string action = ReadString(request.Body, "action");
		ISevPlatformHostBackend backend = Backend();
		if (string.Equals(action, "set", StringComparison.Ordinal))
		{
			uint state = ReadUInt(request.Body, "state");
			return backend.TrySetAutoSaveSolState(state)
				? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { state }) }
				: NotFound("方案对象不可用");
		}
		if (!backend.TryGetAutoSaveSolState(out uint current))
		{
			return NotFound("方案对象不可用");
		}
		return new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { state = current }) };
	}

	/// <summary>服务端全局配置项（SDK 入口 IMVS_Get/SetGlobalConfig，原厂走 PF_* 通道）。</summary>
	private static PlatformResponse GlobalConfig(PlatformRequest request)
	{
		string action = ReadString(request.Body, "action");
		uint moduleId = ReadUInt(request.Body, "moduleId");
		string name = ReadString(request.Body, "name");
		if (string.IsNullOrEmpty(name))
		{
			return Error(PlatformCommand.ParamInvalid, "name 不能为空");
		}
		ISevPlatformHostBackend backend = Backend();
		if (string.Equals(action, "set", StringComparison.Ordinal))
		{
			string value = ReadString(request.Body, "value");
			return backend.TrySetGlobalConfig(moduleId, name, value)
				? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { name, value }) }
				: NotFound("全局配置写入失败：" + name);
		}
		if (!backend.TryGetGlobalConfig(moduleId, name, out string current))
		{
			return NotFound("全局配置读取失败：" + name);
		}
		return new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { name, value = current }) };
	}

	/// <summary>读「保存图像大文件」开关与路径（原厂 BuildGetSaveImageModuleBigfile）。</summary>
	private static PlatformResponse GetSaveImageModuleBigfile(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		if (!Backend().TryGetSaveImageModuBigFile(moduleId, out string path, out bool enable))
		{
			return NotFound("保存图像大文件配置不可用");
		}
		return new PlatformResponse
		{
			Body = JsonSerializer.SerializeToElement(new { path, enable })
		};
	}

	/// <summary>写「保存图像大文件」开关与路径（原厂 BuildSetSaveImageModuleBigfile）。</summary>
	private static PlatformResponse SetSaveImageModuleBigfile(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		string path = ReadString(request.Body, "path");
		bool? enable = ReadBool(request.Body, "enable");
		if (!enable.HasValue)
		{
			return Error(PlatformCommand.ParamInvalid, "enable 不能为空");
		}
		return Backend().TrySetSaveImageModuBigFile(moduleId, path, enable.Value)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { path, enable = enable.Value }) }
			: NotFound("保存图像大文件配置不可写");
	}

	/// <summary>方案修改标记（SDK 入口 IMVS_Get/SetSolModify，原厂走 PF_* 通道）。body{action,state}。</summary>
	private static PlatformResponse SolModify(PlatformRequest request)
	{
		string action = ReadString(request.Body, "action");
		ISevPlatformHostBackend backend = Backend();
		if (string.Equals(action, "set", StringComparison.Ordinal))
		{
			uint state = ReadUInt(request.Body, "state");
			return backend.SetSolModify(state)
				? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { state }) }
				: NotFound("方案对象不可用");
		}
		if (!backend.TryGetSolModify(out uint current))
		{
			return NotFound("方案对象不可用");
		}
		return new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { state = current }) };
	}

	/// <summary>导出流程（原厂 BuildNotifyFrameExportProcedure 的服务端侧动作）。body{procedureId,path}。</summary>
	private static PlatformResponse FrameExportProcedure(PlatformRequest request)
	{
		uint procedureId = ReadUInt(request.Body, "procedureId");
		string path = ReadString(request.Body, "path");
		if (procedureId == 0u || string.IsNullOrWhiteSpace(path))
		{
			return Error(PlatformCommand.ParamInvalid, "procedureId 与 path 不能为空");
		}
		// 原厂导出流程是「805 开始 → 806 结束」两段上报；客户端按这两段收尾导出界面。
		PlatformServer server = PlatformServer.Current;
		server?.ReportPlatformInfo(805u, StructBytes(new ImvsSdkDefine.IMVS_EXPORT_PROCESS_BEGIN_INFO
		{
			nProcessId = procedureId,
			nClientType = 0u,
			nReserved = new uint[4]
		}));
		bool ok = Backend().TryExportProcess(procedureId, path);
		server?.ReportPlatformInfo(806u, StructBytes(new ImvsSdkDefine.IMVS_EXPORT_PROCESS_END_INFO
		{
			nProcessId = procedureId,
			nClientType = 0u,
			strProcPath = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(path, 780),
			nErrorCode = ok ? 0 : unchecked((int)0xE0000007),
			nReserved = new uint[4]
		}));
		return ok
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { procedureId, path }) }
			: NotFound("导出流程失败：" + procedureId);
	}

	/// <summary>导出组模块（原厂 BuildNotifyFrameExportGroup）。body{groupId,path}。</summary>
	private static PlatformResponse FrameExportGroup(PlatformRequest request)
	{
		uint groupId = ReadUInt(request.Body, "groupId");
		string path = ReadString(request.Body, "path");
		if (groupId == 0u || string.IsNullOrWhiteSpace(path))
		{
			return Error(PlatformCommand.ParamInvalid, "groupId 与 path 不能为空");
		}
		return Backend().TryExportGroupModule(groupId, path)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { groupId, path }) }
			: NotFound("导出组失败：" + groupId);
	}

	/// <summary>读流程运行策略（原厂 BuildGetProcRunPolicy）。</summary>
	private static PlatformResponse GetProcRunPolicy(PlatformRequest request)
	{
		if (!Backend().TryGetProcedureRunPolicy(out ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY policy))
		{
			return NotFound("方案对象不可用");
		}
		return new PlatformResponse
		{
			Body = JsonSerializer.SerializeToElement(new { policy = EncodeRunPolicy(policy) })
		};
	}

	/// <summary>写流程运行策略（原厂 BuildControlSetRunParam）。</summary>
	private static PlatformResponse ControlSetRunParam(PlatformRequest request)
	{
		ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY policy = DecodeRunPolicy(request.Body);
		return Backend().TrySetProcedureRunPolicy(policy)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { policy = EncodeRunPolicy(policy) }) }
			: NotFound("方案对象不可用");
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
		return new
		{
			runPolicy = policy.nRunPolicy,
			customIndex = policy.nCustomIndex,
			custom
		};
	}

	private static ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY DecodeRunPolicy(JsonElement? body)
	{
		ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY policy = default;
		policy.nReserved = new uint[4];
		policy.stCustomRunPolicy = new ImvsSdkDefine.IMVS_PROCEDURE_CUSTOM_RUN_POLICY_LIST
		{
			nNum = 0,
			stPolicyList = new ImvsSdkDefine.IMVS_PROCEDURE_CUSTOM_RUN_POLICY[32],
			nReserved = new uint[4]
		};
		if (!body.HasValue
			|| !body.Value.TryGetProperty("policy", out JsonElement element)
			|| element.ValueKind != JsonValueKind.Object)
		{
			return policy;
		}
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

	/// <summary>模块结果缓存开关与数量（SDK 入口 IMVS_Get/SetModuleResultBuffer）。body{action,enable,num}。</summary>
	private static PlatformResponse ModuleResultBuffer(PlatformRequest request)
	{
		string action = ReadString(request.Body, "action");
		ISevPlatformHostBackend backend = Backend();
		if (string.Equals(action, "set", StringComparison.Ordinal))
		{
			bool? enable = ReadBool(request.Body, "enable");
			uint num = ReadUInt(request.Body, "num");
			if (!enable.HasValue)
			{
				return Error(PlatformCommand.ParamInvalid, "enable 不能为空");
			}
			return backend.TrySetModuleResultBuffer(enable.Value, num)
				? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { enable = enable.Value, num }) }
				: NotFound("方案对象不可用");
		}
		if (!backend.TryGetModuleResultBuffer(out bool currentEnable, out uint currentNum))
		{
			return NotFound("方案对象不可用");
		}
		return new PlatformResponse
		{
			Body = JsonSerializer.SerializeToElement(new { enable = currentEnable, num = currentNum })
		};
	}

	/// <summary>结果全部上报（原厂 BuildReportAllResult）。</summary>
	private static PlatformResponse ReportAllResult(PlatformRequest request)
	{
		return Backend().SetReportModuleResult(2, 0u, true)
			? new PlatformResponse { Body = PlatformServer.EmptyBody() }
			: NotFound("结果上报开关设置失败");
	}

	/// <summary>结果全部不上报（原厂 BuildReportNoneResult）。</summary>
	private static PlatformResponse ReportNoneResult(PlatformRequest request)
	{
		return Backend().SetReportModuleResult(1, 0u, false)
			? new PlatformResponse { Body = PlatformServer.EmptyBody() }
			: NotFound("结果上报开关设置失败");
	}

	/// <summary>单模块结果上报开关（原厂 BuildReportSelectResult）。body{moduleId,enable}。</summary>
	private static PlatformResponse ReportSelectResult(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		bool? enable = ReadBool(request.Body, "enable");
		if (!enable.HasValue)
		{
			return Error(PlatformCommand.ParamInvalid, "moduleId 与 enable 不能为空");
		}
		return Backend().SetReportModuleResult(3, moduleId, enable.Value)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { moduleId, enable = enable.Value }) }
			: ModuleNotFound(moduleId);
	}

	/// <summary>结果上报白名单（SDK 入口 IMVS_SetReportModuleResult 的白名单形态）。body{moduleIds[]}。</summary>
	private static PlatformResponse SetReportWhitelist(PlatformRequest request)
	{
		uint[] moduleIds = ReadUIntArray(request.Body, "moduleIds");
		if (moduleIds == null)
		{
			return Error(PlatformCommand.ParamInvalid, "moduleIds 不能为空（允许空数组表示无白名单）");
		}
		return Backend().SetReportModuleWhitelist(moduleIds)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { count = moduleIds.Length }) }
			: NotFound("上报白名单设置失败");
	}

	/// <summary>校验方案文件（原厂 IMVS_CheckSolution）。body{path}。</summary>
	private static PlatformResponse CheckSolution(PlatformRequest request)
	{
		string path = ReadString(request.Body, "path");
		if (string.IsNullOrWhiteSpace(path))
		{
			return Error(PlatformCommand.ParamInvalid, "path 不能为空");
		}
		bool valid = Backend().TryValidateSolution(path, out bool hasPassword, out bool validFormat);
		return new PlatformResponse
		{
			Body = JsonSerializer.SerializeToElement(new { valid, hasPassword, validFormat })
		};
	}

	/// <summary>读流程/组导出文件的版本（原厂 IMVS_GetPrcVersion / GetGroVersion）。body{path}。</summary>
	private static PlatformResponse GetFileVersion(PlatformRequest request)
	{
		string path = ReadString(request.Body, "path");
		if (string.IsNullOrWhiteSpace(path))
		{
			return Error(PlatformCommand.ParamInvalid, "path 不能为空");
		}
		return Backend().TryGetFileVersion(path, out string version)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { path, version }) }
			: Error(PlatformCommand.ModuleCreateFailed, "文件不存在或不是本产品导出格式：" + path);
	}

	/// <summary>对象数量上限（SDK 入口 IMVS_GetObjectLimit，原厂按授权狗给出）。</summary>
	private static PlatformResponse ObjectLimits(PlatformRequest request)
	{
		if (!Backend().TryGetObjectLimits(out uint maxProcessNum, out uint maxModuleNum))
		{
			return NotFound("对象上限不可用");
		}
		return new PlatformResponse
		{
			Body = JsonSerializer.SerializeToElement(new { maxProcessNum, maxModuleNum })
		};
	}

	/// <summary>写模块数量上限（SDK 入口 IMVS_SetMaxModuleNum）。body{maxModuleNum}。</summary>
	private static PlatformResponse SetMaxModuleNum(PlatformRequest request)
	{
		if (!request.Body.HasValue
			|| !request.Body.Value.TryGetProperty("maxModuleNum", out JsonElement element)
			|| !element.TryGetUInt32(out uint maxModuleNum))
		{
			return Error(PlatformCommand.ParamInvalid, "maxModuleNum 不能为空");
		}
		return Backend().TrySetMaxModuleNum(maxModuleNum)
			? new PlatformResponse { Body = JsonSerializer.SerializeToElement(new { maxModuleNum }) }
			: NotFound("模块上限不可写");
	}

	private static uint[] ReadUIntArray(JsonElement? body, string property)
	{
		if (!body.HasValue || body.Value.ValueKind != JsonValueKind.Object
			|| !body.Value.TryGetProperty(property, out JsonElement array)
			|| array.ValueKind != JsonValueKind.Array)
		{
			return null;
		}
		List<uint> values = new List<uint>();
		foreach (JsonElement item in array.EnumerateArray())
		{
			if (!item.TryGetUInt32(out uint value))
			{
				return null;
			}
			values.Add(value);
		}
		return values.ToArray();
	}

	private static string[] ReadStringArray(JsonElement? body, string property)
	{
		if (!body.HasValue || body.Value.ValueKind != JsonValueKind.Object
			|| !body.Value.TryGetProperty(property, out JsonElement array)
			|| array.ValueKind != JsonValueKind.Array)
		{
			return Array.Empty<string>();
		}
		List<string> values = new List<string>();
		foreach (JsonElement item in array.EnumerateArray())
		{
			if (item.ValueKind == JsonValueKind.String)
			{
				values.Add(item.GetString());
			}
		}
		return values.ToArray();
	}

	private static byte[] ReadBase64(JsonElement? body, string property)
	{
		string text = ReadString(body, property);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		try
		{
			return Convert.FromBase64String(text);
		}
		catch (FormatException)
		{
			return null;
		}
	}
}
