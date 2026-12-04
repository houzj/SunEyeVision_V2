using System;
using System.Linq;
using System.Text.Json;
using SunEyeVision.Core;
using SunEyeVision.Log;
using SunEyeVision.PlatformProtocol;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.PlatformService;

/// <summary>
/// 引擎命令处理器注册点。每条命令对应原厂 <c>CModuleJson::BuildXxx</c> 的一条命令名，
/// 参数从 <see cref="PlatformRequest.Body"/> 取，结果写入 <see cref="PlatformResponse.Body"/>。
/// 未接入的命令由 <see cref="PlatformServer.Dispatch"/> 明确返回 0xE0000007，不做静默成功。
/// </summary>
internal static partial class EngineCommands
{
	public static void Register(PlatformServer server)
	{
		server.Register("AddOneProcedure", AddOneProcedure);
		server.Register("AddModule", AddModule);
		server.Register("GetModuleParam", GetModuleParam);
		server.Register("SetModuleParam", SetModuleParam);
		server.Register("Connect", Connect);
		server.Register("ExecuteOnce", ExecuteOnce);
		server.Register("DeleteOneModuleById", DeleteOneModule);
		server.Register("QueryModuleHistoryResult", QueryModuleHistoryResult);
		server.Register("SetRunWaitTime", SetRunWaitTime);
		server.Register("GetContinueExecuteState", GetContinueExecuteState);
		server.Register("ContinueExecuteStart", ContinueExecuteStart);
		server.Register("ContinueExecuteStop", ContinueExecuteStop);
		server.Register("DeleteProcedure", DeleteProcedure);
		server.Register("UpdateModule", UpdateModule);
		server.Register("AddModuleList", AddModuleList);
		server.Register("SetParameters", SetParameters);
		server.Register("Disconnect", Disconnect);
		server.Register("CheckModuleSet", CheckModuleSet);
		server.Register("GetSolutionVersion", GetSolutionVersion);
		RegisterExtra(server);
		RegisterBackend(server);
		server.Register("ExportMultiModuleData", ExportMultiModuleData);
		server.Register("ImportMultiModuleData", ImportMultiModuleData);
	}

	/// <summary>建流程（原厂 BuildAddOneProcedure）。body: {"procedureName": "..."}。</summary>
	private static PlatformResponse AddOneProcedure(PlatformRequest request)
	{
		string name = ReadString(request.Body, "procedureName");
		if (string.IsNullOrWhiteSpace(name))
		{
			return Error(PlatformCommand.ParamInvalid, "procedureName 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			// 流程 ID 走 10000 段（原厂实机 pId=10001/10002），不使用模块池。
			uint id = SevSolution.NextProcedureId();
			ImvsSdkDefine.IMVS_PROCESS_INFO info = new ImvsSdkDefine.IMVS_PROCESS_INFO
			{
				nProcID = id,
				strProcName = StringUtil.UTF8GetFixLenBytes(name, 64),
				nModuleType = 1u,
				strProcGUID = new byte[256],
				nInitErrorCode = 0,
				nReserved = new uint[4]
			};
			// CreateProcedure 的 [Obsolete] 来自原厂迁移副本，本产品公开面没有等价入口；
			// 这里按原厂语义调用，仅抑制该条告警。
#pragma warning disable CS0618
			SevProcedure procedure = SevSolution.Instance.CreateProcedure(info);
#pragma warning restore CS0618
			if (procedure == null)
			{
				return Error(PlatformCommand.NotSupported, "流程创建失败：" + name);
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new
				{
					procedureId = procedure.ID,
					procedureName = procedure.Name
				})
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "建流程异常：" + ex.Message);
		}
	}

	/// <summary>建模块（原厂 BuildAddOneModule）。body: {"procedureId": N, "moduleName": "...", "displayName": "..."}。</summary>
	private static PlatformResponse AddModule(PlatformRequest request)
	{
		uint procedureId = ReadUInt(request.Body, "procedureId");
		// 原厂 IMVS_AddOneModule 传的是父节点类型/id（1 + 10999 = 在解决方案根下建流程）。
		uint parentId = ReadUInt(request.Body, "parentId");
		uint parentNodeType = ReadUInt(request.Body, "parentNodeType");
		if (parentId != 0u)
		{
			procedureId = parentId;
		}
		string moduleName = ReadString(request.Body, "moduleName");
		string displayName = ReadString(request.Body, "displayName");
		// 真实工具模块按类型全名创建（与 ToolBoxItemData 同路径）；不给则按模块名走工厂链。
		string typeFullName = ReadString(request.Body, "moduleTypeFullName");
		bool createProcedure = parentNodeType == 1u && (procedureId == 0u || procedureId == 10999u);
		if ((!createProcedure && procedureId == 0u) || string.IsNullOrWhiteSpace(moduleName))
		{
			return Error(PlatformCommand.ParamInvalid, "procedureId 与 moduleName 不能为空");
		}
		if (string.IsNullOrWhiteSpace(displayName))
		{
			displayName = moduleName;
		}
		try
		{
			EngineHost.Initialize();
			if (createProcedure)
			{
				// 统一走 backend：服务端权威分配 id，并对默认流程名自动编号（流程1、流程2…）。
				// 原来这里直接 CreateProcedure，绕过了编号逻辑，界面只显示「流程」。
				if (SevPlatformHostBackend.Current == null
					|| !SevPlatformHostBackend.Current.TryCreateModule(10999u, 1u, moduleName, displayName,
						out uint createdId, out string createdName))
				{
					return Error(PlatformCommand.ParamInvalid, "建流程失败：" + moduleName);
				}
				return new PlatformResponse
				{
					Body = JsonSerializer.SerializeToElement(new { moduleId = createdId, displayName = createdName })
				};
			}
			// 原厂实机（V4.4.0）：第一个图像源节点名是「图像源1」，状态栏「添加模块: 流程1.图像源1」。
			// 基础名由 GetLang(类型名) 给出，服务端按**直接父容器内同类**计数从 1 开始加后缀
			// （实测：组内两个图像源是「图像源1」「图像源2」，与流程里已用到的序号无关）。
			// SDK 只透传不生成编号（Ghidra: FUN_180663ab0，%[^*]*%d）。
			SevModule parentModule = ((ISevEngineGraph)SevSolution.Instance).FindModule(procedureId);
			SevModuleSet nameScope = parentModule as SevModuleSet ?? SevSolution.Instance;
			// 只有「工具箱默认基础名」才追加同序号：原厂 CreateToModuleSet 传的是
			// GetLang(类型名)，客户端实测请求 display=[图像源]。用户显式指定/导入带回的名字必须原样保留，
			// 否则改名、导入都会被追加后缀。
			string defaultBaseName = SunEyeVision.Localization.AppLocalizationService.GetLang(moduleName);
			bool useDefaultName = string.Equals(displayName, moduleName, StringComparison.Ordinal)
				|| string.Equals(displayName, defaultBaseName, StringComparison.Ordinal);
			if (useDefaultName)
			{
				displayName = SevSolution.NextNameIn(nameScope, displayName);
			}
			// 组走 21000 段（原厂实机 pType=1 + dll=[IMVSGroup]，拿到 id=21000）。
			// 判据是模块自身是否为 IMVSGroup，不是父节点类型。
			bool isGroup = string.Equals(moduleName, "IMVSGroup", StringComparison.Ordinal);
			uint id = isGroup ? SevSolution.NextGroupId() : EngineHost.NextModuleId();
			ImvsSdkDefine.IMVS_MODULE_INFO info = new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				nNodeID = id,
				strDisplayName = StringUtil.UTF8GetFixLenBytes(displayName, 256),
				strModuleName = StringUtil.UTF8GetFixLenBytes(moduleName, 64),
				nIsFatherLoop = 0u,
				nAlgorithmInitResult = 0u,
				nProcessID = procedureId,
				nModuleType = isGroup ? 20u : 0u,
				strModuleGUID = new byte[256],
				nReserved = new uint[4]
			};
			SevModule module = string.IsNullOrEmpty(typeFullName)
				? SevSolution.Instance.CreateModule(procedureId, info)
				: SevSolution.Instance.CreateModuleByType(procedureId, typeFullName, info);
			if (module == null)
			{
				// 原厂 CTopoDataMgr::AddOneModuleImpl（.testdata/rea/moduleframe-pseudocode/
				// 03067_180113340:424-428）在算法模块加载失败时返回 0xE0000318。
				return Error(PlatformCommand.ModuleCreateFailed, "父节点不存在或建模块失败：" + procedureId);
			}
			LogHelper.Info($"[建模块] id={module.ID} name={module.Name} parent={procedureId} type={module.StrModuleName}");
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new
				{
					moduleId = module.ID,
					moduleName = module.StrModuleName,
					displayName = module.Name
				})
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "建模块异常：" + ex.Message + " | " + ex.StackTrace);
		}
	}

	/// <summary>取模块参数（原厂 ParseGetModuleParam）。body: {"moduleId": N, "name": "..."}。</summary>
	private static PlatformResponse GetModuleParam(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		string name = ReadString(request.Body, "name");
		if (string.IsNullOrEmpty(name))
		{
			return Error(PlatformCommand.ParamInvalid, "moduleId 与 name 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			SevModule module = SevSolution.Instance.GetModule(moduleId);
			if (module == null)
			{
				return ModuleNotFound(moduleId);
			}
			string value = module.Params[name];
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { name, value })
			};
		}
		catch (Exception ex)
		{
			// 原厂 CUserModuleDelegate::GetInt 对参数不存在返回 0xE0000314（未找到订阅结果，
			// 见 moduleframe-pseudocode/03161_18011e990:302），本方索引器 bThrowException:true
			// 抛异常；按同一语义返回，不静默给空串冒充成功。
			return Error(PlatformCommand.SubscriptionResultNotFound, "取参数失败：" + name + " " + ex.Message);
		}
	}

	/// <summary>设模块参数（原厂 BuildSetModuleParam）。body: {"moduleId": N, "name": "...", "value": "..."}。</summary>
	private static PlatformResponse SetModuleParam(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		string name = ReadString(request.Body, "name");
		string value = ReadString(request.Body, "value");
		if (string.IsNullOrEmpty(name) || value == null)
		{
			return Error(PlatformCommand.ParamInvalid, "moduleId / name / value 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			SevModule module = SevSolution.Instance.GetModule(moduleId);
			if (module == null)
			{
				return ModuleNotFound(moduleId);
			}
			module.Params[name] = value;
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { name, value })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "设参数异常：" + ex.Message);
		}
	}

	/// <summary>
	/// 连线（原厂 BuildConnectModule）。body: {"srcModuleId":N,"srcPortName":"...","dstModuleId":N,"dstPortName":"..."}。
	/// 通过目标输入端口的 InitRelateIO 建立关联，与界面连线的落点一致。
	/// </summary>
	private static PlatformResponse Connect(PlatformRequest request)
	{
		uint srcModuleId = ReadUInt(request.Body, "srcModuleId");
		uint dstModuleId = ReadUInt(request.Body, "dstModuleId");
		string srcPort = ReadString(request.Body, "srcPortName");
		string dstPort = ReadString(request.Body, "dstPortName");
		if (string.IsNullOrEmpty(srcPort) || string.IsNullOrEmpty(dstPort))
		{
			return Error(PlatformCommand.ParamInvalid, "srcModuleId / dstModuleId / 端口名不能为空");
		}
		try
		{
			EngineHost.Initialize();
			SevModule source = SevSolution.Instance.GetModule(srcModuleId);
			SevModule target = SevSolution.Instance.GetModule(dstModuleId);
			if (source == null || target == null)
			{
				return Error(PlatformCommand.NotSupported, "模块不存在：" + (source == null ? srcModuleId : dstModuleId));
			}
			// 端口可以是嵌套通路（工具里按 imageDataPort.Children["Image"] 发布），
			// 因此按 "/" 分段逐层解析：先在集合里取第一段，再沿 Children 取子端口。
			SevIO output = ResolvePort(source.Outputs, srcPort);
			SevIO input = ResolvePort(target.Inputs, dstPort);
			if (output == null || input == null)
			{
				// 诊断信息：端口集合实际条数与模块目录，用于区分“模块目录没解析到”与“声明里没有端口”。
				string declInfo;
				try
				{
					ISevPlatformHostBackend be = SevPlatformHostBackend.Current;
					int outDecl = be?.GetModuleIoPorts(srcModuleId, 2)?.Count ?? -1;
					int inDecl = be?.GetModuleIoPorts(dstModuleId, 1)?.Count ?? -1;
					declInfo = "declOut=" + outDecl + ",declIn=" + inDecl;
				}
				catch (Exception dex)
				{
					declInfo = "declErr=" + dex.GetType().Name + ":" + dex.Message;
				}
				System.Text.StringBuilder sb = new System.Text.StringBuilder();
				foreach (SevIO p in source.Outputs) { sb.Append(p.Name).Append('/'); }
				string srcNames = sb.ToString();
				sb.Clear();
				foreach (SevIO p in target.Inputs) { sb.Append(p.Name).Append('/'); }
				string dstNames = sb.ToString();
				string diag = "srcOut=" + source.Outputs.Count + ",dstIn=" + target.Inputs.Count + "," + declInfo
					+ ",srcNames=" + srcNames + ",dstNames=" + dstNames
					+ ",srcDir=" + (((SunEyeVision.Controls.Interface.ISevModule)source).ModuleDir ?? "<null>")
					+ ",dstDir=" + (((SunEyeVision.Controls.Interface.ISevModule)target).ModuleDir ?? "<null>");
				return Error(PlatformCommand.NotSupported,
					"端口不存在：" + (output == null ? srcPort : dstPort) + " | " + diag);
			}
			if (!SevCorePlatformBackend.ApplyPortRelation(input, output))
			{
				return Error(PlatformCommand.NotSupported,
					"端口不能关联（类型或子端口数量不一致）：" + srcPort + " -> " + dstPort);
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { srcModuleId, srcPortName = srcPort, dstModuleId, dstPortName = dstPort })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "连线异常：" + ex.Message);
		}
	}

	/// <summary>单次执行流程（原厂 ExecuteOnce）。body: {"procedureId": N}。</summary>
	private static PlatformResponse ExecuteOnce(PlatformRequest request)
	{
		uint procedureId = ReadUInt(request.Body, "procedureId");
		if (procedureId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "procedureId 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
			// 原厂 CTopoDataMgr::UpdateProcedureTopology（.testdata/rea/moduleframe-pseudocode/
			// 03027_18010b280:175-188）对流程内没有模块时打
			// "Procedure[id=%d] contains none modules" 并返回 0xE0000304。
			SevModule executing = SevSolution.Instance.GetModule(procedureId);
			if (executing is not SevProcedure)
			{
				return ProcedureNotFound(procedureId);
			}
			if (executing is SevModuleSet emptySet && emptySet.Modules.Count == 0)
			{
				return Error(PlatformCommand.ModuleEmpty, "流程内没有模块：" + procedureId);
			}
			if (!backend.TryExecuteProcedure(procedureId, out bool isNormal, out uint executeCount))
			{
				return Error(PlatformCommand.NotSupported, "流程无法执行：" + procedureId);
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { procedureId, isNormal, executeCount })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "执行异常：" + ex.Message);
		}
	}

	/// <summary>按 ID 删除模块（原厂 DeleteOneModuleById）。body: {"moduleId": N}。</summary>
	private static PlatformResponse DeleteOneModule(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		try
		{
			EngineHost.Initialize();
			if (!SevSolution.Instance.DeleteModule(moduleId))
			{
				return ModuleNotFound(moduleId);
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { moduleId, deleted = true })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "删除异常：" + ex.Message);
		}
	}

	/// <summary>
	/// 查询模块历史结果（原厂 CModuleRstCache::QueryModuleHistoryResult）。
	/// body: {"moduleId":N,"executeCount":0,"index":0,"requestNum":50}；executeCount=0 表示不按执行号过滤。
	/// </summary>
	private static PlatformResponse QueryModuleHistoryResult(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		uint executeCount = ReadUInt(request.Body, "executeCount");
		int index = (int)ReadUInt(request.Body, "index");
		int requestNum = (int)ReadUInt(request.Body, "requestNum");
		// 原厂 CModuleRstCache::QueryModuleHistoryResult 对空入参直接返回 0xE0000001
		// （.testdata/rea/moduleframe-pseudocode/02267_1800cdd80:57-59），不按默认值兜底。
		if (requestNum <= 0)
		{
			return Error(PlatformCommand.ParamInvalid, "requestNum 必须大于 0");
		}
		try
		{
			EngineHost.Initialize();
			ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
			if (!backend.TryQueryModuleResults(moduleId, executeCount, index, requestNum,
				out IList<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> results, out int totalNum))
			{
				return ModuleNotFound(moduleId);
			}
			List<object> items = new List<object>();
			if (results != null)
			{
				foreach (ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data record in results)
				{
					List<object> values = new List<object>();
					foreach (ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data item in record.pInfo)
					{
						// text 供界面直接显示；ints/floats/strings/data 供远程后端还原成原厂结果结构，
						// 两者同源同批，避免“能看不能用”。
						values.Add(new
						{
							name = item.strParamName,
							paramType = item.nParamType,
							status = item.nValueStatus,
							num = item.nValueNum,
							text = DescribeValues(item),
							ints = item.pIntValue,
							floats = item.pFloatValue,
							strings = item.pStringValue == null
								? null
								: Array.ConvertAll(item.pStringValue, v => v.strValue),
							doubles = item.pDoubleValue,
							data = item.pByteValue == null
								? null
								: Convert.ToBase64String(Array.ConvertAll(item.pByteValue, v => v.hexValue ?? Array.Empty<byte>())
									.SelectMany(v => v).ToArray())
						});
					}
					items.Add(new { executeCount = record.nExecuteCount, values });
				}
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { moduleId, totalNum, count = items.Count, items })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "查结果异常：" + ex.Message);
		}
	}

	/// <summary>构造推送给客户端的结果体（服务端主动上报用，字段与查询结果一致）。</summary>
	internal static object BuildPushBody(uint moduleId, uint executeCount, object record)
	{
		List<object> values = new List<object>();
		if (record is ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data data)
		{
			foreach (ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data item in data.pInfo)
			{
				values.Add(new
				{
					name = item.strParamName,
					paramType = item.nParamType,
					status = item.nValueStatus,
					num = item.nValueNum,
					text = DescribeValues(item)
				});
			}
			executeCount = data.nExecuteCount;
		}
		return new { moduleId, executeCount, values };
	}

	/// <summary>结果值转文本（int/float/string 直出，byte 报长度，图像/点集走共享内存不在文本里）。</summary>
	private static string DescribeValues(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data item)
	{
		if (item.nValueStatus == 0)
		{
			return string.Empty;
		}
		switch (item.nParamType)
		{
			case 1:
				return item.pIntValue == null ? string.Empty : string.Join(",", item.pIntValue);
			case 2:
				return item.pFloatValue == null ? string.Empty
					: string.Join(",", Array.ConvertAll(item.pFloatValue, v => v.ToString("0.####")));
			case 3:
				return item.pStringValue == null ? string.Empty
					: string.Join(",", Array.ConvertAll(item.pStringValue, v => v.strValue));
			case 6:
				return item.pByteValue == null ? string.Empty : "bytes:" + item.pByteValue.Length;
			default:
				return string.Empty;
		}
	}

	/// <summary>设置流程执行等待时间（原厂 SetRunWaitTime，单位毫秒，上限取 SevProcedure.MaxProcessWaitTime）。</summary>
	private static PlatformResponse SetRunWaitTime(PlatformRequest request)
	{
		uint procedureId = ReadUInt(request.Body, "procedureId");
		uint waitTime = ReadUInt(request.Body, "waitTime");
		if (procedureId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "procedureId 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			if (SevSolution.Instance.GetModule(procedureId) is not SevProcedure procedure)
			{
				return Error(PlatformCommand.NotSupported, "流程不存在：" + procedureId);
			}
			procedure.ProcessWaitTime = Math.Min(waitTime == 0u ? SevProcedure.DefaultProcessWaitTime : waitTime,
				SevProcedure.MaxProcessWaitTime);
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { procedureId, waitTime = procedure.ProcessWaitTime })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "设置等待时间异常：" + ex.Message);
		}
	}

	/// <summary>取连续执行状态（原厂 GetContinueExecuteState）。</summary>
	private static PlatformResponse GetContinueExecuteState(PlatformRequest request)
	{
		uint procedureId = ReadUInt(request.Body, "procedureId");
		if (procedureId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "procedureId 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			if (SevSolution.Instance.GetModule(procedureId) is not SevProcedure procedure)
			{
				return Error(PlatformCommand.NotSupported, "流程不存在：" + procedureId);
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new
				{
					procedureId,
					enabled = procedure.ContinuousRunEnable,
					waitTime = procedure.ProcessWaitTime
				})
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "取连续执行状态异常：" + ex.Message);
		}
	}

	/// <summary>
	/// 开始连续执行（原厂 ContinueExecuteStart）。body{procedureId, interval(ms, 可选)}。
	/// 走 <see cref="SevProcedure.ContinuousRunEnable"/> 的 setter——它会经平台 seam 启动连续执行，
	/// 与界面上的连续按钮同一条路径，不另建调度。
	/// </summary>
	private static PlatformResponse ContinueExecuteStart(PlatformRequest request)
	{
		uint procedureId = ReadUInt(request.Body, "procedureId");
		uint interval = ReadUInt(request.Body, "interval");
		if (procedureId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "procedureId 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			if (SevSolution.Instance.GetModule(procedureId) is not SevProcedure procedure)
			{
				return Error(PlatformCommand.NotSupported, "流程不存在：" + procedureId);
			}
			if (interval > 0u)
			{
				procedure.SetContinousRunInterval(interval);
			}
			procedure.ContinuousRunEnable = true;
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { procedureId, enabled = procedure.ContinuousRunEnable })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "连续执行启动异常：" + ex.Message);
		}
	}

	/// <summary>停止连续执行（原厂 ContinueExecuteStop）。</summary>
	private static PlatformResponse ContinueExecuteStop(PlatformRequest request)
	{
		uint procedureId = ReadUInt(request.Body, "procedureId");
		if (procedureId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "procedureId 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			if (SevSolution.Instance.GetModule(procedureId) is not SevProcedure procedure)
			{
				return Error(PlatformCommand.NotSupported, "流程不存在：" + procedureId);
			}
			procedure.ContinuousRunEnable = false;
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { procedureId, enabled = procedure.ContinuousRunEnable })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "连续执行停止异常：" + ex.Message);
		}
	}

	/// <summary>删除流程（原厂 DeleteProcedure）。body{procedureId}：与删模块同一套摘除+释放。</summary>
	private static PlatformResponse DeleteProcedure(PlatformRequest request)
	{
		uint procedureId = ReadUInt(request.Body, "procedureId");
		if (procedureId == 0u)
		{
			return Error(PlatformCommand.ParamInvalid, "procedureId 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			if (SevSolution.Instance.GetModule(procedureId) is not SevProcedure)
			{
				return ProcedureNotFound(procedureId);
			}
			// 原厂 CTopoDataMgr::DeleteProcedure（.testdata/rea/moduleframe-pseudocode/
			// 03015_180108fc0:316）对正在执行的流程返回 0xE0000300（流程处于忙碌状态）。
			if (SevSolution.IsProcedureRunning(procedureId))
			{
				return Error(PlatformCommand.ProcedureBusy, "流程正在执行，不能删除：" + procedureId);
			}
			bool deleted = SevSolution.Instance.DeleteModule(procedureId);
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { procedureId, deleted })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "删除流程异常：" + ex.Message);
		}
	}

	/// <summary>更新模块（原厂 UpdateModule）：body{moduleId, displayName?, enable?}。</summary>
	private static PlatformResponse UpdateModule(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		string displayName = ReadString(request.Body, "displayName");
		bool? enable = ReadBool(request.Body, "enable");
		try
		{
			EngineHost.Initialize();
			SevModule module = SevSolution.Instance.GetModule(moduleId);
			if (module == null)
			{
				return ModuleNotFound(moduleId);
			}
			if (!string.IsNullOrEmpty(displayName))
			{
				module.Name = displayName;
			}
			if (enable.HasValue)
			{
				module.IsForbidden = !enable.Value;
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new
				{
					moduleId,
					displayName = module.Name,
					enable = !module.IsForbidden
				})
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "更新模块异常：" + ex.Message);
		}
	}

	/// <summary>批量建模块（原厂 AddModuleList）：body{procedureId, items:[{moduleName,moduleTypeFullName,displayName}]}。</summary>
	private static PlatformResponse AddModuleList(PlatformRequest request)
	{
		uint procedureId = ReadUInt(request.Body, "procedureId");
		if (procedureId == 0u || !request.Body.HasValue
			|| !request.Body.Value.TryGetProperty("items", out JsonElement items)
			|| items.ValueKind != JsonValueKind.Array)
		{
			return Error(PlatformCommand.ParamInvalid, "procedureId 与 items 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			List<object> created = new List<object>();
			foreach (JsonElement element in items.EnumerateArray())
			{
				string moduleName = element.TryGetProperty("moduleName", out JsonElement nameElement)
					? nameElement.GetString() : null;
				string typeFullName = element.TryGetProperty("moduleTypeFullName", out JsonElement typeElement)
					? typeElement.GetString() : null;
				string displayName = element.TryGetProperty("displayName", out JsonElement displayElement)
					? displayElement.GetString() : null;
				if (string.IsNullOrWhiteSpace(moduleName))
				{
					return Error(PlatformCommand.ParamInvalid, "items 中存在空 moduleName");
				}
				uint id = EngineHost.NextModuleId();
				// 与 AddModule 同一套命名规则：只有默认基础名才追加同序号，显式名原样保留。
				string itemName = string.IsNullOrWhiteSpace(displayName) ? moduleName : displayName;
				SevModule itemParent = ((ISevEngineGraph)SevSolution.Instance).FindModule(procedureId);
				SevModuleSet itemScope = itemParent as SevModuleSet ?? SevSolution.Instance;
				string itemBase = SunEyeVision.Localization.AppLocalizationService.GetLang(moduleName);
				if (string.Equals(itemName, moduleName, StringComparison.Ordinal)
					|| string.Equals(itemName, itemBase, StringComparison.Ordinal))
				{
					itemName = SevSolution.NextNameIn(itemScope, itemName);
				}
				ImvsSdkDefine.IMVS_MODULE_INFO info = new ImvsSdkDefine.IMVS_MODULE_INFO
				{
					nNodeID = id,
					strDisplayName = StringUtil.UTF8GetFixLenBytes(itemName, 256),
					strModuleName = StringUtil.UTF8GetFixLenBytes(moduleName, 64),
					nProcessID = procedureId,
					nModuleType = 0u,
					strModuleGUID = new byte[256],
					nReserved = new uint[4]
				};
				SevModule module = string.IsNullOrEmpty(typeFullName)
					? SevSolution.Instance.CreateModule(procedureId, info)
					: SevSolution.Instance.CreateModuleByType(procedureId, typeFullName, info);
				if (module == null)
				{
					return Error(PlatformCommand.ModuleCreateFailed, "建模块失败：" + moduleName);
				}
				created.Add(new { moduleId = module.ID, moduleName = module.StrModuleName });
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { procedureId, count = created.Count, items = created })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "批量建模块异常：" + ex.Message);
		}
	}

	/// <summary>批量设参数（原厂 SetParameters）。body{moduleId, items:[{name,value}]}。</summary>
	private static PlatformResponse SetParameters(PlatformRequest request)
	{
		uint moduleId = ReadUInt(request.Body, "moduleId");
		if (!request.Body.HasValue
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
				return ModuleNotFound(moduleId);
			}
			int applied = 0;
			foreach (JsonElement element in items.EnumerateArray())
			{
				string name = element.TryGetProperty("name", out JsonElement nameElement) ? nameElement.GetString() : null;
				string value = element.TryGetProperty("value", out JsonElement valueElement) ? valueElement.GetString() : null;
				if (string.IsNullOrEmpty(name) || value == null)
				{
					return Error(PlatformCommand.ParamInvalid, "items 中存在空 name/value");
				}
				module.Params[name] = value;
				applied++;
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { moduleId, applied })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "批量设参异常：" + ex.Message);
		}
	}

	/// <summary>断开连线（原厂 Disconnect）：把目标输入端口的关联清空。</summary>
	private static PlatformResponse Disconnect(PlatformRequest request)
	{
		uint srcModuleId = ReadUInt(request.Body, "srcModuleId");
		uint dstModuleId = ReadUInt(request.Body, "dstModuleId");
		string dstPort = ReadString(request.Body, "dstPortName");
		if (string.IsNullOrEmpty(dstPort))
		{
			return Error(PlatformCommand.ParamInvalid, "dstModuleId 与 dstPortName 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			SevModule target = SevSolution.Instance.GetModule(dstModuleId);
			if (target == null)
			{
				return Error(PlatformCommand.NotSupported, "模块不存在：" + dstModuleId);
			}
			SevIO input = ResolvePort(target.Inputs, dstPort);
			if (input == null)
			{
				return Error(PlatformCommand.ModuleInputNotFound, "端口不存在：" + dstPort);
			}
			input.RelateIO = null;
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { srcModuleId, dstModuleId, dstPortName = dstPort, disconnected = true })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "断开异常：" + ex.Message);
		}
	}

	/// <summary>
	/// 校验模块集合（原厂 CheckModuleSet）：body{moduleIds:[...]}，
	/// 返回存在的与缺失的模块 ID，缺任何一个都算校验不通过（调用方据此报错）。
	/// </summary>
	private static PlatformResponse CheckModuleSet(PlatformRequest request)
	{
		if (!request.Body.HasValue
			|| !request.Body.Value.TryGetProperty("moduleIds", out JsonElement ids)
			|| ids.ValueKind != JsonValueKind.Array)
		{
			return Error(PlatformCommand.ParamInvalid, "moduleIds 不能为空");
		}
		try
		{
			EngineHost.Initialize();
			List<uint> existing = new List<uint>();
			List<uint> missing = new List<uint>();
			foreach (JsonElement element in ids.EnumerateArray())
			{
				if (!element.TryGetUInt32(out uint id))
				{
					return Error(PlatformCommand.ParamInvalid, "moduleIds 中存在非数字项");
				}
				if (SevSolution.Instance.GetModule(id) != null)
				{
					existing.Add(id);
				}
				else
				{
					missing.Add(id);
				}
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new
				{
					valid = missing.Count == 0,
					existing,
					missing
				})
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "校验模块集合异常：" + ex.Message);
		}
	}

	/// <summary>
	/// 读方案文件版本（原厂 IMVS_GetSolutionVersion）。body{path}：
	/// 返回文件记录版本与当前产品版本；文件不可识别时返回明确错误码。
	/// </summary>
	private static PlatformResponse GetSolutionVersion(PlatformRequest request)
	{
		string path = ReadString(request.Body, "path");
		if (string.IsNullOrWhiteSpace(path))
		{
			return Error(PlatformCommand.ParamInvalid, "path 不能为空");
		}
		try
		{
			if (!SevSolutionInfo.TryReadProductVersion(path, out string targetVersion, out string currentVersion))
			{
				return Error(PlatformCommand.ParamInvalid, "方案文件不存在或不是本产品格式：" + path);
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { path, targetVersion, currentVersion })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "读方案版本异常：" + ex.Message);
		}
	}

	/// <summary>导出模块为容器字节（原厂 ExportMultiModuleData）。body{moduleIds[]} → base64。</summary>
	private static PlatformResponse ExportMultiModuleData(PlatformRequest request)
	{
		if (!request.Body.HasValue
			|| !request.Body.Value.TryGetProperty("moduleIds", out JsonElement ids)
			|| ids.ValueKind != JsonValueKind.Array)
		{
			return Error(PlatformCommand.ParamInvalid, "moduleIds 不能为空");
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
			if (!SevPlatformHostBackend.Current.TryExportModulesToBytes(moduleIds.ToArray(), out byte[] payload))
			{
				return Error(PlatformCommand.ModuleNotFound, "导出失败：模块不存在或无可导出内容");
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new
				{
					count = moduleIds.Count,
					length = payload.Length,
					data = Convert.ToBase64String(payload)
				})
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "导出异常：" + ex.Message);
		}
	}

	/// <summary>按容器字节导入模块（原厂 ImportMultiModuleData）。body{parentId, data(base64)}。</summary>
	private static PlatformResponse ImportMultiModuleData(PlatformRequest request)
	{
		uint parentId = ReadUInt(request.Body, "parentId");
		string data = ReadString(request.Body, "data");
		if (string.IsNullOrWhiteSpace(data))
		{
			return Error(PlatformCommand.ParamInvalid, "data 不能为空");
		}
		byte[] payload;
		try
		{
			payload = Convert.FromBase64String(data);
		}
		catch (FormatException)
		{
			return Error(PlatformCommand.ParamInvalid, "data 不是合法 base64");
		}
		try
		{
			EngineHost.Initialize();
			if (!SevSolution.Instance.ImportModules(parentId, payload, out uint importedId, out string importedName))
			{
				return Error(PlatformCommand.ImportDataInvalid, "导入失败：容器不可读或父节点不存在");
			}
			return new PlatformResponse
			{
				Body = JsonSerializer.SerializeToElement(new { parentId, importedId, importedName })
			};
		}
		catch (Exception ex)
		{
			return Error(PlatformCommand.NotSupported, "导入异常：" + ex.Message);
		}
	}

	/// <summary>按 "父端口/子端口/..." 逐层解析端口；任一段不存在返回 null。</summary>
	private static SevIO ResolvePort(SevIOCollection collection, string path)
	{
		if (collection == null || string.IsNullOrEmpty(path))
		{
			return null;
		}
		string[] segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
		SevIO current = collection[segments[0]];
		for (int i = 1; i < segments.Length && current != null; i++)
		{
			current = current.Children[segments[i]];
		}
		return current;
	}

	private static PlatformResponse Error(int code, string message)
	{
		return new PlatformResponse
		{
			Error = code,
			Message = message
		};
	}

	private static string ReadString(JsonElement? body, string property)
	{
		if (body.HasValue && body.Value.ValueKind == JsonValueKind.Object
			&& body.Value.TryGetProperty(property, out JsonElement element)
			&& element.ValueKind == JsonValueKind.String)
		{
			return element.GetString();
		}
		return null;
	}

	private static bool? ReadBool(JsonElement? body, string property)
	{
		if (body.HasValue && body.Value.ValueKind == JsonValueKind.Object
			&& body.Value.TryGetProperty(property, out JsonElement element)
			&& (element.ValueKind == JsonValueKind.True || element.ValueKind == JsonValueKind.False))
		{
			return element.GetBoolean();
		}
		return null;
	}

	/// <summary>
	/// 判断 JSON body 里是否**显式提供**了该数值字段。
	/// 用于区分「没传字段」和「传了 0」——0 是合法模块 ID（原厂 ID 从 0 起），
	/// 只有字段缺失才算参数错误。
	/// </summary>
	private static bool HasUInt(JsonElement? body, string property)
	{
		return body.HasValue && body.Value.ValueKind == JsonValueKind.Object
			&& body.Value.TryGetProperty(property, out JsonElement element)
			&& element.ValueKind == JsonValueKind.Number;
	}

	private static uint ReadUInt(JsonElement? body, string property)
	{
		if (body.HasValue && body.Value.ValueKind == JsonValueKind.Object
			&& body.Value.TryGetProperty(property, out JsonElement element)
			&& element.ValueKind == JsonValueKind.Number
			&& element.TryGetUInt32(out uint value))
		{
			return value;
		}
		return 0u;
	}
}
