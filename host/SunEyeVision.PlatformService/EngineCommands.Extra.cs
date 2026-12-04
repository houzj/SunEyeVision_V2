using System;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Text.Json;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Core;
using SunEyeVision.Log;
using SunEyeVision.PlatformProtocol;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.PlatformService;

/// <summary>
/// 引擎命令处理器（第二批）：批量流程/模块、组内增删、批量连线、退订、界面参数、
/// 全员连续执行、清空模块、连续执行间隔、更新流程。
/// 未覆盖的 <c>AddRelatedModule</c> / <c>ResetRelatedModule</c> / <c>AddLoop</c> / <c>GetBinaryDataLen</c>
/// 保持不注册——调用方收到 0xE0000007 与命令名，而不是假的成功。
/// </summary>
internal static partial class EngineCommands
{
	private static void RegisterExtra(PlatformServer server)
	{
		server.Register("AddProcedureList", AddProcedureList);
		// 同步形态：本产品建模块本身就是同步返回，语义等价，直接复用同一处理器。
		server.Register("AddModuleSync", AddModule);
		server.Register("AddOneModuleSync", AddModule);
		server.Register("AddSonModule", AddSonModule);
		server.Register("RemoveSonModule", RemoveSonModule);
		server.Register("ConnectMap", ConnectMap);
		server.Register("UnSubscribe", UnSubscribe);
		server.Register("SetMultiModuUiParam", SetMultiModuUiParam);
		// Ex 版在原厂是带扩展参数的执行；本产品执行参数已由 body 承载，直接复用。
		server.Register("ExecuteOnceEx", ExecuteOnce);
		server.Register("StartRun", StartRun);
		server.Register("StopRun", StopRun);
		server.Register("DeleteAllModule", DeleteAllModule);
		server.Register("SetContinueExecuteTimeGap", SetContinueExecuteTimeGap);
		server.Register("DeleteModule", DeleteOneModule);
		server.Register("UpdateProcedure", UpdateProcedure);
		server.Register("LoadSolution", LoadSolution);
		server.Register("SaveSolution", SaveSolution);
		server.Register("GetSolutionInfo", GetSolutionInfo);
		server.Register("GetProceduresInfo", GetProceduresInfo);
		server.Register("SetProcRunParam", SetProcRunParam);
		server.Register("GetProcRunParam", GetProcRunParam);
		server.Register("SetProcedureReentrant", SetProcedureReentrant);
		server.Register("GetProcedureReentrant", GetProcedureReentrant);
		server.Register("QuerySubContainIo", QuerySubContainIo);
		server.Register("GetFirstLayerModule", GetFirstLayerModule);
		// 结果订阅表（原厂由平台服务端维护）：登记/撤销/查询/按端口删除。
		server.Register("SubscribeResult", SubscribeResult);
		server.Register("UnsubscribeResult", UnsubscribeResult);
		server.Register("GetSubscribeResult", GetSubscribeResult);
		server.Register("DeleteIoSubscribed", DeleteIoSubscribed);
		// 模块连接边（原厂 IMVS_ConnectOneModule / IMVS_DisConnectOneModule / IMVS_GetMultiModuleConnect）。
		server.Register("ConnectModules", ConnectModules);
		server.Register("DisconnectModules", DisconnectModules);
		server.Register("GetModuleConnects", GetModuleConnects);
		// 参数绑定表（原厂 IMVS_BindGlobalVarParam / IMVS_SetModuleParamBinding 三兄弟）。
		server.Register("SetParamBinding", SetParamBinding);
		server.Register("DelParamBinding", DelParamBinding);
		server.Register("GetParamBindings", GetParamBindings);
	}

	/// <summary>批量建流程（原厂 AddProcedureList）。body{procedures:[{procedureName}]}。</summary>
	private static PlatformResponse AddProcedureList(PlatformRequest request)
	{
		if (!request.Body.HasValue
			|| !request.Body.Value.TryGetProperty("procedures", out JsonElement items)
			|| items.ValueKind != JsonValueKind.Array)
		{
			return Error(PlatformCommand.ParamInvalid, "procedures 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			List<object> created = new List<object>();
			foreach (JsonElement element in items.EnumerateArray())
			{
				string name = element.TryGetProperty("procedureName", out JsonElement nameElement)
					? nameElement.GetString() : null;
				if (string.IsNullOrWhiteSpace(name))
				{
					return Error(PlatformCommand.ParamInvalid, "procedures 中存在空 procedureName");
				}
				uint id = EngineHost.NextModuleId();
				ImvsSdkDefine.IMVS_PROCESS_INFO info = new ImvsSdkDefine.IMVS_PROCESS_INFO
				{
					nProcID = id,
					strProcName = StringUtil.UTF8GetFixLenBytes(name, 64),
					nModuleType = 1u,
					strProcGUID = new byte[256],
					nInitErrorCode = 0,
					nReserved = new uint[4]
				};
#pragma warning disable CS0618
				SevProcedure procedure = SevSolution.Instance.CreateProcedure(info);
#pragma warning restore CS0618
				if (procedure == null)
				{
					return Error(PlatformCommand.NotSupported, "建流程失败：" + name);
				}
				created.Add(new { procedureId = procedure.ID, procedureName = procedure.Name });
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { count = created.Count, items = created })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "批量建流程异常：" + ex.Message);
		}
	}

	/// <summary>把模块加入组（原厂 AddSonModule）。body{groupId, moduleIds[]}。</summary>
	private static PlatformResponse AddSonModule(PlatformRequest request)
	{
		return ChangeGroupSons(request, isAdd: true);
	}

	/// <summary>把模块从组移除（原厂 RemoveSonModule）。body{groupId, moduleIds[]}。</summary>
	private static PlatformResponse RemoveSonModule(PlatformRequest request)
	{
		return ChangeGroupSons(request, isAdd: false);
	}

	private static PlatformResponse ChangeGroupSons(PlatformRequest request, bool isAdd)
	{
		uint groupId = ReadUInt(request.Body, "groupId");
		if (groupId == 0u || !request.Body.HasValue
			|| !request.Body.Value.TryGetProperty("moduleIds", out JsonElement ids)
			|| ids.ValueKind != JsonValueKind.Array)
		{
			return Error(PlatformCommand.ParamInvalid, "groupId 与 moduleIds 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			List<uint> moduleIds = new List<uint>();
			foreach (JsonElement element in ids.EnumerateArray())
			{
				if (!element.TryGetUInt32(out uint id))
				{
					return Error(PlatformCommand.ParamInvalid, "moduleIds 中存在非数字项");
				}
				moduleIds.Add(id);
			}
			ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
			bool ok = isAdd
				? backend.TryAddGroupSonModule(groupId, moduleIds.ToArray())
				: backend.TryRemoveGroupSonModule(groupId, moduleIds.ToArray());
			if (!ok)
			{
				return Error(PlatformCommand.NotSupported,
					(isAdd ? "加入组失败" : "移出组失败") + "：组不存在 " + groupId);
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { groupId, count = moduleIds.Count })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "组操作异常：" + ex.Message);
		}
	}

	/// <summary>批量连线（原厂 ConnectMap）。body{connects:[{srcModuleId,srcPortName,dstModuleId,dstPortName}]}。</summary>
	private static PlatformResponse ConnectMap(PlatformRequest request)
	{
		if (!request.Body.HasValue
			|| !request.Body.Value.TryGetProperty("connects", out JsonElement items)
			|| items.ValueKind != JsonValueKind.Array)
		{
			return Error(PlatformCommand.ParamInvalid, "connects 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			List<object> done = new List<object>();
			foreach (JsonElement element in items.EnumerateArray())
			{
				uint srcModuleId = element.TryGetProperty("srcModuleId", out JsonElement s) && s.TryGetUInt32(out uint sm) ? sm : 0u;
				uint dstModuleId = element.TryGetProperty("dstModuleId", out JsonElement d) && d.TryGetUInt32(out uint dm) ? dm : 0u;
				string srcPort = element.TryGetProperty("srcPortName", out JsonElement sp) ? sp.GetString() : null;
				string dstPort = element.TryGetProperty("dstPortName", out JsonElement dp) ? dp.GetString() : null;
				if (srcModuleId == 0u || dstModuleId == 0u || string.IsNullOrEmpty(srcPort) || string.IsNullOrEmpty(dstPort))
				{
					return Error(PlatformCommand.ParamInvalid, "connects 中存在缺项");
				}
				SevModule source = SevSolution.Instance.GetModule(srcModuleId);
				SevModule target = SevSolution.Instance.GetModule(dstModuleId);
				if (source == null || target == null)
				{
					return Error(PlatformCommand.NotSupported,
						"模块不存在：" + (source == null ? srcModuleId : dstModuleId));
				}
				SevIO output = ResolvePort(source.Outputs, srcPort);
				SevIO input = ResolvePort(target.Inputs, dstPort);
				if (output == null || input == null)
				{
					return Error(PlatformCommand.NotSupported,
						"端口不存在：" + (output == null ? srcPort : dstPort));
				}
				input.InitRelateIO(output);
				done.Add(new { srcModuleId, srcPortName = srcPort, dstModuleId, dstPortName = dstPort });
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { count = done.Count, connects = done })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "批量连线异常：" + ex.Message);
		}
	}

	/// <summary>关闭模块结果上报（原厂 UnSubscribe）。body{moduleId}。</summary>
	private static PlatformResponse UnSubscribe(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		if (moduleId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "moduleId 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			// 上报模式按模块（PART）：关闭后结果仍进缓存，只是不再推给客户端。
			bool ok = SevPlatformHostBackend.Current.SetReportModuleResult(1, moduleId, false);
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { moduleId, subscribed = false, ok })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "退订异常：" + ex.Message);
		}
	}

	/// <summary>批量写界面参数（原厂 SetMultiModuUiParam）。body{moduleId, items:[{name,data(base64)}]}。</summary>
	private static PlatformResponse SetMultiModuUiParam(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		if (moduleId == 0u || !request.Body.HasValue
			|| !request.Body.Value.TryGetProperty("items", out JsonElement items)
			|| items.ValueKind != JsonValueKind.Array)
		{
			return Error(PlatformCommand.ParamInvalid, "moduleId 与 items 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			SevModule module = SevSolution.Instance.GetModule(moduleId);
			if (module == null)
			{
				// 写界面参数的对象不在对象图里：日志带上 id 与 key，便于判断是客户端用了错的 id 还是对象被换掉。
				LogHelper.Error($"[写界面参数] 模块不存在 id={moduleId} keys={ReadItemKeys(items)}");
				return Error(PlatformCommand.NotSupported, "模块不存在：" + moduleId);
			}
			int applied = 0;
			foreach (JsonElement element in items.EnumerateArray())
			{
				string name = element.TryGetProperty("name", out JsonElement n) ? n.GetString() : null;
				string data = element.TryGetProperty("data", out JsonElement d) ? d.GetString() : null;
				if (string.IsNullOrEmpty(name) || data == null)
				{
					return Error(PlatformCommand.ParamInvalid, "items 中存在空 name/data");
				}
				if (!SevPlatformHostBackend.Current.SetUIParam(moduleId, name, Convert.FromBase64String(data)))
				{
					LogHelper.Error($"[写界面参数] 写入失败 id={moduleId} key={name}");
					return Error(PlatformCommand.NotSupported, "写界面参数失败：" + name);
				}
				applied++;
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { moduleId, applied })
			};
		}
		catch (FormatException)
		{
			return Error(PlatformCommand.ParamInvalid, "items 中存在非法 base64");
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "写界面参数异常：" + ex.Message);
		}
	}

	/// <summary>启动全部流程连续执行（原厂 StartRun）：body{interval?}。</summary>
	private static PlatformResponse StartRun(PlatformRequest request)
	{
		uint interval = ReadUInt(request.Body, "interval");
		try
		{
			EngineHost.Initialize();
			int started = 0;
			PlatformServer server = PlatformServer.Current;
			foreach (uint procedureId in SevPlatformHostBackend.Current.GetProcedureIds() ?? Array.Empty<uint>())
			{
				if (SevSolution.Instance.GetModule(procedureId) is not SevProcedure procedure)
				{
					continue;
				}
				if (interval > 0u)
				{
					procedure.SetContinousRunInterval(interval);
				}
				procedure.ContinuousRunEnable = true;
				started++;
				// 原厂 infoType 771：流程连续执行开始（客户端 ProcessManager 据此更新流程运行状态）。
				server?.ReportPlatformInfo(771u, StructBytes(new ImvsSdkDefine.IMVS_STATUS_PROCESS_START_CONTINUOUSLY_INFO
				{
					nStatus = 1u,
					nProcessID = procedureId,
					nReserved = new uint[4]
				}));
			}
			ReportProcedureRunStatuses();
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { started })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "启动异常：" + ex.Message);
		}
	}

	/// <summary>
	/// 上报全部流程的连续执行状态（原厂 infoType 774，载荷 IMVS_PROC_CONTIEXECUTE_INFO_LIST）。
	/// 客户端 ProcessManager 用它整体刷新「流程是否在连续执行」。
	/// </summary>
	private static void ReportProcedureRunStatuses()
	{
		PlatformServer server = PlatformServer.Current;
		if (server == null)
		{
			return;
		}
		uint[] ids = SevPlatformHostBackend.Current?.GetProcedureIds() ?? Array.Empty<uint>();
		ImvsSdkDefine.IMVS_PROC_CONTIEXECUTE_INFO_LIST list = new ImvsSdkDefine.IMVS_PROC_CONTIEXECUTE_INFO_LIST
		{
			nNum = (uint)Math.Min(ids.Length, 1000),
			stProcExecuteInfo = new ImvsSdkDefine.IMVS_PROC_CONTIEXECUTE_INFO[1000],
			nReserved = new uint[4]
		};
		for (int i = 0; i < list.nNum; i++)
		{
			uint runStatus = 0u;
			if (SevSolution.Instance.GetModule(ids[i]) is SevProcedure procedure && procedure.ContinuousRunEnable)
			{
				runStatus = 1u;
			}
			list.stProcExecuteInfo[i] = new ImvsSdkDefine.IMVS_PROC_CONTIEXECUTE_INFO
			{
				nProcessID = ids[i],
				nProcRunStatus = runStatus,
				nReserved = new uint[4]
			};
		}
		server.ReportPlatformInfo(774u, StructBytes(list));
	}

	/// <summary>停止全部流程连续执行（原厂 StopRun）。</summary>
	private static PlatformResponse StopRun(PlatformRequest request)
	{
		try
		{
			EngineHost.Initialize();
			int stopped = 0;
			PlatformServer server = PlatformServer.Current;
			foreach (uint procedureId in SevPlatformHostBackend.Current.GetProcedureIds() ?? Array.Empty<uint>())
			{
				if (SevSolution.Instance.GetModule(procedureId) is not SevProcedure procedure)
				{
					continue;
				}
				procedure.ContinuousRunEnable = false;
				stopped++;
				// 原厂 infoType 772：流程连续执行停止。
				server?.ReportPlatformInfo(772u, StructBytes(new ImvsSdkDefine.IMVS_STATUS_PROCESS_STOP_INFO
				{
					nProcessID = procedureId,
					nStopAction = 0u,
					nReserved = new uint[3]
				}));
			}
			ReportProcedureRunStatuses();
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { stopped })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "停止异常：" + ex.Message);
		}
	}

	/// <summary>清空流程下全部模块（原厂 DeleteAllModule）。body{procedureId}。</summary>
	private static PlatformResponse DeleteAllModule(PlatformRequest request)
	{
		uint procedureId = ReadUInt(request.Body, "procedureId");
		if (procedureId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "procedureId 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			if (SevSolution.Instance.GetModule(procedureId) is not SevModuleSet set)
			{
				return Error(PlatformCommand.NotSupported, "流程不存在：" + procedureId);
			}
			uint[] childIds = new uint[set.Modules.Count];
			for (int i = 0; i < set.Modules.Count; i++)
			{
				childIds[i] = set.Modules[i].ID;
			}
			int deleted = 0;
			foreach (uint childId in childIds)
			{
				if (SevSolution.Instance.DeleteModule(childId))
				{
					deleted++;
				}
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { procedureId, deleted })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "清空模块异常：" + ex.Message + " | " + ex.StackTrace);
		}
	}

	/// <summary>设置连续执行间隔（原厂 SetContinueExecuteTimeGap）。body{procedureId, interval}。</summary>
	private static PlatformResponse SetContinueExecuteTimeGap(PlatformRequest request)
	{
		uint procedureId = ReadUInt(request.Body, "procedureId");
		uint interval = ReadUInt(request.Body, "interval");
		if (procedureId == 0u || interval == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "procedureId 与 interval 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			if (SevSolution.Instance.GetModule(procedureId) is not SevProcedure procedure)
			{
				return Error(PlatformCommand.NotSupported, "流程不存在：" + procedureId);
			}
			procedure.SetContinousRunInterval(interval);
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { procedureId, interval })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "设置间隔异常：" + ex.Message);
		}
	}

	/// <summary>
	/// 第一层模块列表（原厂 GetFirstLayerModule）。body{objectId}：
	/// 返回直属子节点 id / 显示名 / 模块名 / 类型 / 所属对象。
	/// </summary>
	private static PlatformResponse GetFirstLayerModule(PlatformRequest request)
	{
		uint objectId = ReadUInt(request.Body, "objectId");
		if (objectId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "objectId 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			uint[] ids = SevPlatformHostBackend.Current.GetFirstLayerModuleIds(objectId);
			if (ids == null)
			{
				return Error(PlatformCommand.NotSupported, "对象不存在：" + objectId);
			}
			List<object> items = new List<object>();
			foreach (uint id in ids)
			{
				SevModule node = SevSolution.Instance.GetModule(id);
				if (node == null)
				{
					continue;
				}
				items.Add(new
				{
					nodeId = id,
					displayName = node.Name,
					moduleName = node.StrModuleName,
					moduleType = ((ISevModule)node).ModuleType,
					processId = objectId
				});
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { objectId, count = items.Count, items })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "取第一层模块异常：" + ex.Message);
		}
	}

	/// <summary>
	/// 查询模块端口（原厂 QuerySubContainIo）。body{moduleId, ioClass}：1=输入，2=输出。
	/// 端口来自模块声明的 Categorys，组合端口带子项。
	/// </summary>
	private static PlatformResponse QuerySubContainIo(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		uint ioClass = ReadUInt(request.Body, "ioClass");
		if (moduleId == 0u || (ioClass != 1u && ioClass != 2u))
		{
			return Error(PlatformCommand.ParamInvalid, "moduleId 与 ioClass(1输入/2输出) 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			IList<SevModuleIoPort> ports = SevPlatformHostBackend.Current.GetModuleIoPorts(moduleId, (int)ioClass);
			if (ports == null)
			{
				return Error(PlatformCommand.NotSupported, "模块不存在：" + moduleId);
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new
				{
					moduleId,
					ioClass,
					count = ports.Count,
					ports = ConvertPorts(ports)
				})
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "查端口异常：" + ex.Message);
		}
	}

	/// <summary>端口列表转可序列化结构（组合端口递归子项）。</summary>
	private static List<object> ConvertPorts(IList<SevModuleIoPort> ports)
	{
		List<object> list = new List<object>();
		foreach (SevModuleIoPort port in ports)
		{
			list.Add(new
			{
				name = port.Name,
				typeName = port.TypeName,
				isCombination = port.IsCombination,
				extraData = port.ExtraData,
				children = port.Children == null ? new List<object>() : ConvertPorts(port.Children)
			});
		}
		return list;
	}

	/// <summary>设置流程 NG 停止动作（原厂 SetProcRunParam）。body{procedureId, stopAction}。</summary>
	private static PlatformResponse SetProcRunParam(PlatformRequest request)
	{
		uint procedureId = ReadUInt(request.Body, "procedureId");
		if (procedureId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "procedureId 不能为空");
		}
		uint stopAction = ReadUInt(request.Body, "stopAction");
		try
		{
			EngineHost.Initialize();
			if (!SevPlatformHostBackend.Current.TrySetProcStopOnNg(procedureId, stopAction))
			{
				return Error(PlatformCommand.NotSupported, "流程不存在：" + procedureId);
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { procedureId, stopAction })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "设置 NG 动作异常：" + ex.Message);
		}
	}

	/// <summary>读流程 NG 停止动作（原厂 GetProcRunParam）。body{procedureId}。</summary>
	private static PlatformResponse GetProcRunParam(PlatformRequest request)
	{
		uint procedureId = ReadUInt(request.Body, "procedureId");
		if (procedureId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "procedureId 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			if (!SevPlatformHostBackend.Current.TryGetProcStopOnNg(procedureId, out uint stopAction))
			{
				return Error(PlatformCommand.NotSupported, "流程不存在：" + procedureId);
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { procedureId, stopAction })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "读 NG 动作异常：" + ex.Message);
		}
	}

	/// <summary>设置流程重入（原厂 SetProcedureReentrant）。body{enable, num}。</summary>
	private static PlatformResponse SetProcedureReentrant(PlatformRequest request)
	{
		bool? enable = ReadBool(request.Body, "enable");
		if (!enable.HasValue)
		{
			return Error(PlatformCommand.ParamInvalid, "enable 不能为空");
		}
		uint num = ReadUInt(request.Body, "num");
		try
		{
			EngineHost.Initialize();
			if (!SevPlatformHostBackend.Current.TrySetProcedureReentrant(enable.Value, num))
			{
				return Error(PlatformCommand.NotSupported, "设置重入失败");
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { enable = enable.Value, num })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "设置重入异常：" + ex.Message);
		}
	}

	/// <summary>读流程重入（原厂 GetProcedureReentrant）。</summary>
	private static PlatformResponse GetProcedureReentrant(PlatformRequest request)
	{
		try
		{
			EngineHost.Initialize();
			if (!SevPlatformHostBackend.Current.TryGetProcedureReentrant(out bool enable, out uint num))
			{
				return Error(PlatformCommand.NotSupported, "读取重入失败");
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { enable, num })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "读重入异常：" + ex.Message);
		}
	}

	/// <summary>加载方案（原厂 LoadSolution）。body{path}：容器不可读返回明确错误。</summary>
	private static PlatformResponse LoadSolution(PlatformRequest request)
	{
		string path = ReadString(request.Body, "path");
		if (string.IsNullOrWhiteSpace(path))
		{
			return Error(PlatformCommand.ParamInvalid, "path 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			PlatformServer server = PlatformServer.Current;
			// 原厂顺序：先关旧方案（832，客户端 nClientType!=0 时重建），再报加载开始，
			// 加载过程中报流程/模块注册，最后报加载结束。客户端就靠这几段建立并收尾对象图。
			server?.ReportPlatformInfo(832u, StructBytes(new ImvsSdkDefine.IMVS_CLOSE_SOLUTION_STATUS_INFO
			{
				nClientType = 1,
				nReserved = new uint[4]
			}));
			server?.ReportPlatformInfo(19u, StructBytes(new ImvsSdkDefine.IMVS_SOLUTION_LOAD_BEGEIN_INFO
			{
				nClientType = 0u,
				strSolPath = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(path, 780),
				nReserved = new uint[4]
			}));
			if (!SevSolutionInfo.Load(path))
			{
				server?.ReportPlatformInfo(20u, StructBytes(new ImvsSdkDefine.IMVS_SOLUTION_LOAD_END_INFO
				{
					nClientType = 0u,
					nStatus = 1u,
					strSolPath = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(path, 780),
					nReserved = new uint[4]
				}));
				return Error(PlatformCommand.ParamInvalid, "方案容器不可读：" + path);
			}
			SevSolutionInfo.GetInfo(out string current, out int procedures, out int modules);
			server?.ReportPlatformInfo(20u, StructBytes(new ImvsSdkDefine.IMVS_SOLUTION_LOAD_END_INFO
			{
				nClientType = 0u,
				nStatus = 0u,
				strSolPath = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(path, 780),
				nReserved = new uint[4]
			}));
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new
				{
					path = current,
					procedureCount = procedures,
					moduleCount = modules
				})
			};
		}
		catch (Exception ex)
		{
			SunEyeVision.Log.LogHelper.Error("[加载异常] " + ex.GetType().Name + ": " + ex.Message + " " + ex.StackTrace);
			return Error(PlatformCommand.NotSupported, "加载方案异常：" + ex.Message);
		}
	}

	/// <summary>保存方案（原厂 SaveSolution）。body{path}（缺省保存到当前路径）。</summary>
	private static PlatformResponse SaveSolution(PlatformRequest request)
	{
		string path = ReadString(request.Body, "path");
		try
		{
			EngineHost.Initialize();
			if (string.IsNullOrWhiteSpace(path))
			{
				SevSolutionInfo.GetInfo(out string current, out int _, out int _);
				path = current;
			}
			if (string.IsNullOrWhiteSpace(path))
			{
				return Error(PlatformCommand.ParamInvalid, "未给出路径且当前方案没有路径");
			}
			// 原厂保存是「命令受理 + 16/17 上报」两段：16 = 保存开始，17 = 保存结束
			// （18 是保存进度；客户端 CVmObjectBase.cs:769 把 17 解成 IMVS_SOLUTION_SAVE_END_INFO，
			// 并靠它置 mWaitSaveSolutionFlag，发 18 会让 SyncSaveSolution 永远等下去）。
			PlatformServer server = PlatformServer.Current;
			server?.ReportPlatformInfo(16u, StructBytes(new ImvsSdkDefine.IMVS_SOLUTION_SAVE_BEGEIN_INFO
			{
				nClientType = 0u,
				strSolPath = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(path, 780),
				nReserved = new uint[4]
			}));
			try
			{
				SevSolutionInfo.Save(path);
			}
			catch (Exception saveEx)
			{
				server?.ReportPlatformInfo(17u, StructBytes(new ImvsSdkDefine.IMVS_SOLUTION_SAVE_END_INFO
				{
					nClientType = 0u,
					nStatus = 1u,
					strSolPath = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(path, 780),
					nReserved = new uint[4]
				}));
				throw saveEx;
			}
			server?.ReportPlatformInfo(17u, StructBytes(new ImvsSdkDefine.IMVS_SOLUTION_SAVE_END_INFO
			{
				nClientType = 0u,
				nStatus = 0u,
				strSolPath = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(path, 780),
				nReserved = new uint[4]
			}));
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { path, saved = true })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "保存方案异常：" + ex.Message);
		}
	}

	/// <summary>方案概要（原厂 GetSolutionInfo）。</summary>
	private static PlatformResponse GetSolutionInfo(PlatformRequest request)
	{
		try
		{
			EngineHost.Initialize();
			SevSolutionInfo.GetInfo(out string path, out int procedures, out int modules);
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new
				{
					path,
					procedureCount = procedures,
					moduleCount = modules
				})
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "取方案信息异常：" + ex.Message);
		}
	}

	/// <summary>全部流程概要（原厂 GetProceduresInfo）：id + 名称 + 启用状态。</summary>
	private static PlatformResponse GetProceduresInfo(PlatformRequest request)
	{
		try
		{
			EngineHost.Initialize();
			List<object> items = new List<object>();
			foreach (uint procedureId in SevPlatformHostBackend.Current.GetProcedureIds() ?? Array.Empty<uint>())
			{
				if (SevSolution.Instance.GetModule(procedureId) is not SevProcedure procedure)
				{
					continue;
				}
				items.Add(new
				{
					procedureId,
					procedureName = procedure.Name,
					enable = !procedure.IsForbidden,
					running = procedure.IsRunning
				});
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { count = items.Count, items })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "取流程列表异常：" + ex.Message);
		}
	}

	/// <summary>更新流程（原厂 UpdateProcedure）：body{procedureId, procedureName}。</summary>
	private static PlatformResponse UpdateProcedure(PlatformRequest request)
	{
		uint procedureId = ReadUInt(request.Body, "procedureId");
		string name = ReadString(request.Body, "procedureName");
		if (procedureId == 0u || string.IsNullOrWhiteSpace(name))
		{
			return Error(PlatformCommand.ParamInvalid, "procedureId 与 procedureName 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			if (SevSolution.Instance.GetModule(procedureId) is not SevProcedure procedure)
			{
				return Error(PlatformCommand.NotSupported, "流程不存在：" + procedureId);
			}
			procedure.Name = name;
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { procedureId, procedureName = procedure.Name })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "更新流程异常：" + ex.Message);
		}
	}

	/// <summary>结构体 → 原始字节（上报载荷按原厂结构体传，客户端按同一结构体反序列化）。</summary>
	internal static byte[] StructBytes<T>(T value) where T : struct
	{
		int size = Marshal.SizeOf<T>();
		IntPtr buffer = Marshal.AllocHGlobal(size);
		try
		{
			Marshal.StructureToPtr(value, buffer, false);
			byte[] bytes = new byte[size];
			Marshal.Copy(buffer, bytes, 0, size);
			return bytes;
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	/// <summary>登记结果订阅（原厂 IMVS_SubscribeResultEx）。body{subModuleId,subInput,pubModuleId,pubOutput,...}</summary>
	private static PlatformResponse SubscribeResult(PlatformRequest request)
	{
		return ApplyResultSubscription(request, delete: false);
	}

	/// <summary>撤销结果订阅（原厂 IMVS_UnSubscribeResultEx）。body 同 SubscribeResult。</summary>
	private static PlatformResponse UnsubscribeResult(PlatformRequest request)
	{
		return ApplyResultSubscription(request, delete: true);
	}

	private static PlatformResponse ApplyResultSubscription(PlatformRequest request, bool delete)
	{
		uint subModuleId = ReadUInt(request.Body, "subModuleId");
		string subInput = ReadString(request.Body, "subInput");
		if (subModuleId == 0u || string.IsNullOrWhiteSpace(subInput))
		{
			return Error(PlatformCommand.ParamInvalid, "subModuleId 与 subInput 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			SevResultSubscribe subscription = new SevResultSubscribe
			{
				SubModuleId = subModuleId,
				SubInput = subInput,
				PubModuleId = ReadUInt(request.Body, "pubModuleId"),
				PubOutput = ReadString(request.Body, "pubOutput"),
				IsPubConstant = ReadUInt(request.Body, "isPubConstant"),
				IndexModuleId = ReadUInt(request.Body, "indexModuleId"),
				Index = ReadString(request.Body, "index"),
				IsIndexConstant = ReadUInt(request.Body, "isIndexConstant")
			};
			ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
			if (backend == null)
			{
				return Error(PlatformCommand.NotSupported, "平台后端未注册");
			}
			if (!backend.SetResultSubscription(subscription, delete))
			{
				return Error(PlatformCommand.NotSupported,
					delete ? "订阅不存在：" + subModuleId + "[" + subInput + "]" : "订阅登记失败");
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new
				{
					subModuleId,
					subInput,
					pubModuleId = subscription.PubModuleId,
					pubOutput = subscription.PubOutput,
					deleted = delete
				})
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "订阅处理异常：" + ex.Message);
		}
	}

	/// <summary>查询结果订阅（原厂 IMVS_GetMultiModuleSubscribe）。body{moduleIds:[...]}</summary>
	private static PlatformResponse GetSubscribeResult(PlatformRequest request)
	{
		if (!request.Body.HasValue
			|| !request.Body.Value.TryGetProperty("moduleIds", out JsonElement items)
			|| items.ValueKind != JsonValueKind.Array)
		{
			return Error(PlatformCommand.ParamInvalid, "moduleIds 不能为空");
		}
		List<uint> ids = new List<uint>();
		foreach (JsonElement item in items.EnumerateArray())
		{
			if (item.TryGetUInt32(out uint id) && id != 0u)
			{
				ids.Add(id);
			}
		}
		try
		{
			EngineHost.Initialize();
			ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
			if (backend == null)
			{
				return Error(PlatformCommand.NotSupported, "平台后端未注册");
			}
			IList<SevResultSubscribe> subscriptions = backend.GetResultSubscriptions(ids.ToArray());
			if (subscriptions == null)
			{
				return Error(PlatformCommand.NotSupported, "对象图不可用");
			}
			List<object> payload = new List<object>(subscriptions.Count);
			foreach (SevResultSubscribe item in subscriptions)
			{
				payload.Add(new
				{
					subModuleId = item.SubModuleId,
					subInput = item.SubInput,
					pubModuleId = item.PubModuleId,
					pubOutput = item.PubOutput,
					isPubConstant = item.IsPubConstant,
					indexModuleId = item.IndexModuleId,
					index = item.Index,
					isIndexConstant = item.IsIndexConstant
				});
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { subscriptions = payload })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "订阅查询异常：" + ex.Message);
		}
	}

	/// <summary>登记一条参数绑定（原厂 IMVS_BindGlobalVarParam / IMVS_SetModuleParamBinding）。body{globalVar,moduleId,paramName,data(base64)}</summary>
	private static PlatformResponse SetParamBinding(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		string paramName = ReadString(request.Body, "paramName");
		string data = ReadString(request.Body, "data");
		bool globalVar = ReadBool(request.Body, "globalVar") ?? false;
		if (moduleId == 0u || string.IsNullOrWhiteSpace(paramName) || string.IsNullOrEmpty(data))
		{
			return Error(PlatformCommand.ParamInvalid, "moduleId / paramName / data 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
			if (backend == null)
			{
				return Error(PlatformCommand.NotSupported, "平台后端未注册");
			}
			bool ok = backend.SetParamBinding(globalVar, moduleId, paramName, Convert.FromBase64String(data));
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { moduleId, paramName, globalVar, ok })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "绑定异常：" + ex.Message);
		}
	}

	/// <summary>删除一条参数绑定（原厂 IMVS_UnBindGlobalVarParam / IMVS_DelModuleParamBinding）。body{globalVar,moduleId,paramName}</summary>
	private static PlatformResponse DelParamBinding(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		string paramName = ReadString(request.Body, "paramName");
		bool globalVar = ReadBool(request.Body, "globalVar") ?? false;
		if (moduleId == 0u || string.IsNullOrWhiteSpace(paramName))
		{
			return Error(PlatformCommand.ParamInvalid, "moduleId / paramName 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
			if (backend == null)
			{
				return Error(PlatformCommand.NotSupported, "平台后端未注册");
			}
			bool ok = backend.DeleteParamBinding(globalVar, moduleId, paramName);
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { moduleId, paramName, globalVar, deleted = ok })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "解绑异常：" + ex.Message);
		}
	}

	/// <summary>取某模块的全部参数绑定项（原厂 IMVS_GetBindGlobalVarParam / IMVS_GetModuleParamBindingList）。body{moduleId,globalVar}</summary>
	private static PlatformResponse GetParamBindings(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		bool globalVar = ReadBool(request.Body, "globalVar") ?? false;
		if (moduleId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "moduleId 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
			if (backend == null)
			{
				return Error(PlatformCommand.NotSupported, "平台后端未注册");
			}
			IList<byte[]> items = backend.GetParamBindings(moduleId, globalVar);
			if (items == null)
			{
				return Error(PlatformCommand.NotSupported, "对象图不可用");
			}
			List<string> payload = new List<string>(items.Count);
			foreach (byte[] item in items)
			{
				payload.Add(item == null ? null : Convert.ToBase64String(item));
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { moduleId, globalVar, items = payload })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "查询绑定异常：" + ex.Message);
		}
	}

	/// <summary>取 items 里的参数名列表（仅用于失败日志）。</summary>
	private static string ReadItemKeys(JsonElement items)
	{
		List<string> keys = new List<string>();
		foreach (JsonElement element in items.EnumerateArray())
		{
			keys.Add(element.TryGetProperty("name", out JsonElement n) ? n.GetString() : "?");
		}
		return string.Join(",", keys);
	}

	/// <summary>登记模块连接边（原厂 IMVS_ConnectOneModule）。body{preModuleId,nextModuleId}</summary>
	private static PlatformResponse ConnectModules(PlatformRequest request)
	{
		return ApplyModuleEdge(request, connect: true);
	}

	/// <summary>撤销模块连接边（原厂 IMVS_DisConnectOneModule）。body 同 ConnectModules。</summary>
	private static PlatformResponse DisconnectModules(PlatformRequest request)
	{
		return ApplyModuleEdge(request, connect: false);
	}

	private static PlatformResponse ApplyModuleEdge(PlatformRequest request, bool connect)
	{
		uint preModuleId = ReadUInt(request.Body, "preModuleId");
		uint nextModuleId = ReadUInt(request.Body, "nextModuleId");
		if (preModuleId == 0u || nextModuleId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "preModuleId 与 nextModuleId 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
			if (backend == null)
			{
				return Error(PlatformCommand.NotSupported, "平台后端未注册");
			}
			bool ok = connect
				? backend.ConnectModules(preModuleId, nextModuleId)
				: backend.DisconnectModules(preModuleId, nextModuleId);
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { preModuleId, nextModuleId, connected = connect, ok })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "连接边处理异常：" + ex.Message);
		}
	}

	/// <summary>查询模块连接边（原厂 IMVS_GetMultiModuleConnect）。body{moduleIds:[...]}</summary>
	private static PlatformResponse GetModuleConnects(PlatformRequest request)
	{
		if (!request.Body.HasValue
			|| !request.Body.Value.TryGetProperty("moduleIds", out JsonElement items)
			|| items.ValueKind != JsonValueKind.Array)
		{
			return Error(PlatformCommand.ParamInvalid, "moduleIds 不能为空");
		}
		List<uint> ids = new List<uint>();
		foreach (JsonElement item in items.EnumerateArray())
		{
			if (item.TryGetUInt32(out uint id) && id != 0u)
			{
				ids.Add(id);
			}
		}
		try
		{
			EngineHost.Initialize();
			ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
			if (backend == null)
			{
				return Error(PlatformCommand.NotSupported, "平台后端未注册");
			}
			IList<(uint PreModuleId, uint NextModuleId)> edges = backend.GetModuleConnects(ids.ToArray());
			if (edges == null)
			{
				return Error(PlatformCommand.NotSupported, "对象图不可用");
			}
			List<object> payload = new List<object>(edges.Count);
			foreach ((uint pre, uint next) in edges)
			{
				payload.Add(new { preModuleId = pre, nextModuleId = next });
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { edges = payload })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "连接边查询异常：" + ex.Message);
		}
	}

	/// <summary>按端口删除订阅（原厂 IMVS_DeleteIOBeSubscribedByParams）。body{moduleId,ioName}</summary>
	private static PlatformResponse DeleteIoSubscribed(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		string ioName = ReadString(request.Body, "ioName");
		if (moduleId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "moduleId 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
			if (backend == null)
			{
				return Error(PlatformCommand.NotSupported, "平台后端未注册");
			}
			bool ok = backend.DeleteIoSubscribedByParams(moduleId, ioName);
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { moduleId, ioName, deleted = ok })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "删除订阅异常：" + ex.Message);
		}
	}

}
