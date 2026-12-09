using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Nodes;

using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// cmd 通道的命令分派：按命令名把 JSON 载荷还原成引擎调用（<see cref="SevGatewayRuntime"/>），
/// 再把结果写回 JSON。原厂这一层在服务侧（<c>GW-PlatformSDK.dll</c> 只做「组包 → 发服务 → 解包」），
/// 因此分派逻辑只允许出现在服务端进程。
/// <para>
/// 返回值语义与引擎一致：0 成功，非 0 为原厂错误码（<see cref="SevGatewayRuntime.InvalidParam"/> 等），
/// <c>errorDesc</c> 给出可读原因。引擎未初始化、参数缺失、命令未迁移都是显式错误，不做静默成功。
/// </para>
/// </summary>
internal static class SevGatewayRpcDispatcher
{
	/// <summary>一次分派的结果：错误码 + 可读原因 + 应答载荷。</summary>
	internal readonly struct Result
	{
		internal Result(int code, JsonObject body, string errorDesc)
		{
			Code = code;
			Body = body ?? new JsonObject();
			ErrorDesc = code == 0 ? null : errorDesc;
		}

		internal int Code { get; }

		internal JsonObject Body { get; }

		internal string ErrorDesc { get; }

		internal static Result Ok(JsonObject body = null)
		{
			return new Result(0, body, null);
		}

		internal static Result Fail(int code, string errorDesc)
		{
			return new Result(code, null, errorDesc);
		}

		/// <summary>失败但带载荷（两段式协议：缓冲区不足时仍要回 <c>realNum</c>）。</summary>
		internal static Result Fail(int code, string errorDesc, JsonObject body)
		{
			return new Result(code, body, errorDesc);
		}
	}

	/// <summary>分派一条命令。<paramref name="operation"/> 必须是命令表里的名字。</summary>
	internal static Result Dispatch(string operation, JsonObject args)
	{
		args ??= new JsonObject();
		try
		{
			return DispatchCore(operation, args);
		}
		catch (Exception ex)
		{
			// 分派过程内的异常一律转成错误应答：cmd 通道不能因为单条命令把连接线程打死。
			LogHelper.objLog.Error($"[网关cmd] 命令 {operation} 执行异常：{ex}");
			return Result.Fail(SevGatewayRuntime.InvalidParam, "命令执行异常：" + ex.Message);
		}
	}

	private static Result DispatchCore(string operation, JsonObject args)
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;

		// 会话/方案级命令之外都要求引擎就绪（服务端进程启动时由 SevGatewayEngine.Initialize 置位）。
		if (operation != SevGatewayCommandTable.GetPubAddress && !runtime.IsInitialized)
		{
			return Result.Fail(SevGatewayWire.ErrorEngineNotReady, "通信网关引擎未初始化");
		}

		switch (operation)
		{
			#region 模块

			case SevGatewayCommandTable.AddModule:
			{
				if (!TryString(args, "name", out string name))
				{
					return Missing("name");
				}
				if (!TryString(args, "displayName", out string displayName))
				{
					return Missing("displayName");
				}
				uint moduleId = 0;
				int code = runtime.AddModule(name, displayName, ref moduleId);
				if (code != 0)
				{
					return Result.Fail(code, "AddModule 失败");
				}
				return Result.Ok(new JsonObject { ["moduleId"] = (long)moduleId });
			}

			case "UpdateModule":
			{
				if (!TryUInt(args, "moduleId", out uint moduleId))
				{
					return Missing("moduleId");
				}
				if (!TryString(args, "displayName", out string displayName))
				{
					return Missing("displayName");
				}
				int code = runtime.UpdateModule(moduleId, displayName);
				return code == 0 ? Result.Ok() : Result.Fail(code, "UpdateModule 失败");
			}

			case "DeleteModule":
			{
				if (!TryUInt(args, "moduleId", out uint moduleId))
				{
					return Missing("moduleId");
				}
				int code = runtime.DeleteModule(moduleId);
				return code == 0 ? Result.Ok() : Result.Fail(code, "DeleteModule 失败");
			}

			case "GetModuleInfo":
			{
				if (!TryUInt(args, "moduleId", out uint moduleId))
				{
					return Missing("moduleId");
				}
				GatewaySdkDefine.MODULE_INFO info = default;
				int code = runtime.GetModuleInfo(moduleId, ref info);
				if (code != 0)
				{
					return Result.Fail(code, "GetModuleInfo 失败");
				}
				return Result.Ok(new JsonObject { ["info"] = SevGatewayWireCodec.ToNode(info) });
			}

			case SevGatewayCommandTable.GetAllModules:
			{
				if (!TryInt(args, "arraySize", out int arraySize))
				{
					return Missing("arraySize");
				}
				int elementSize = Marshal.SizeOf(typeof(GatewaySdkDefine.GW_PF_MODULE_INFO));
				IntPtr buffer = IntPtr.Zero;
				try
				{
					if (arraySize > 0)
					{
						buffer = Marshal.AllocHGlobal(elementSize * arraySize);
					}
					int realNum = 0;
					int code = runtime.GetAllModules(buffer, arraySize, ref realNum);
					JsonArray items = new JsonArray();
					// 缓冲区不足时引擎返回非 0 并回填 realNum（两段式协议），此时不带元素。
					if (code == 0 && buffer != IntPtr.Zero)
					{
						System.Array values = SevGatewayWireCodec.ReadArrayFromBuffer(
							typeof(GatewaySdkDefine.GW_PF_MODULE_INFO), buffer, Math.Min(realNum, arraySize));
						items = SevGatewayWireCodec.ToArrayNode(values);
					}
					JsonObject body = new JsonObject
					{
						["realNum"] = realNum,
						["items"] = items
					};
					return code == 0 ? Result.Ok(body) : Result.Fail(code, "GetAllModules 缓冲区不足", body);
				}
				finally
				{
					if (buffer != IntPtr.Zero)
					{
						Marshal.FreeHGlobal(buffer);
					}
				}
			}

			#endregion

			#region 地址

			case "AddModuleAddress":
			{
				if (!TryUInt(args, "moduleId", out uint moduleId))
				{
					return Missing("moduleId");
				}
				if (!TryString(args, "name", out string addressName))
				{
					return Missing("name");
				}
				int addressId = 0;
				int code = runtime.AddModuleAddress(moduleId, addressName, ref addressId);
				return code == 0
					? Result.Ok(new JsonObject { ["addressId"] = addressId })
					: Result.Fail(code, "AddModuleAddress 失败");
			}

			case "DeleteModuleAddress":
			{
				if (!TryUInt(args, "moduleId", out uint moduleId))
				{
					return Missing("moduleId");
				}
				if (!TryUInt(args, "addressId", out uint addressId))
				{
					return Missing("addressId");
				}
				int code = runtime.DeleteModuleAddress(moduleId, addressId);
				return code == 0 ? Result.Ok() : Result.Fail(code, "DeleteModuleAddress 失败");
			}

			case "GetModuleAllAddressInfo":
			{
				if (!TryInt(args, "moduleId", out int moduleId))
				{
					return Missing("moduleId");
				}
				if (!TryInt(args, "arraySize", out int arraySize))
				{
					return Missing("arraySize");
				}
				int elementSize = Marshal.SizeOf(typeof(GatewaySdkDefine.ADDRESS_INFO));
				IntPtr buffer = IntPtr.Zero;
				try
				{
					if (arraySize > 0)
					{
						buffer = Marshal.AllocHGlobal(elementSize * arraySize);
					}
					int realNum = 0;
					int code = runtime.GetModuleAllAddressInfo(moduleId, buffer, arraySize, ref realNum);
					JsonArray items = new JsonArray();
					if (code == 0 && buffer != IntPtr.Zero)
					{
						System.Array values = SevGatewayWireCodec.ReadArrayFromBuffer(
							typeof(GatewaySdkDefine.ADDRESS_INFO), buffer, Math.Min(realNum, arraySize));
						items = SevGatewayWireCodec.ToArrayNode(values);
					}
					JsonObject body = new JsonObject
					{
						["realNum"] = realNum,
						["items"] = items
					};
					return code == 0 ? Result.Ok(body) : Result.Fail(code, "GetModuleAllAddressInfo 缓冲区不足", body);
				}
				finally
				{
					if (buffer != IntPtr.Zero)
					{
						Marshal.FreeHGlobal(buffer);
					}
				}
			}

			#endregion

			#region 模块参数

			case SevGatewayCommandTable.SetModuleParam:
			{
				if (!TryUInt(args, "moduleId", out uint moduleId))
				{
					return Missing("moduleId");
				}
				int addressId = GetAddressId(args);
				if (!TryParamList(args, out GatewaySdkDefine.PARAM_VALUE_INFO_LIST list, out Result error))
				{
					return error;
				}
				int code = SevGatewayWireCodec.WithStruct(list, pointer => runtime.SetModuleParam(moduleId, pointer, addressId));
				return code == 0 ? Result.Ok() : Result.Fail(code, "SetModuleParam 失败");
			}

			case SevGatewayCommandTable.GetModuleParam:
			case "GetAllParam":
			{
				if (!TryUInt(args, "moduleId", out uint moduleId))
				{
					return Missing("moduleId");
				}
				int addressId = GetAddressId(args);
				if (!TryParamList(args, out GatewaySdkDefine.PARAM_VALUE_INFO_LIST list, out Result error))
				{
					return error;
				}
				GatewaySdkDefine.PARAM_VALUE_INFO_LIST result = list;
				int code = WithStructOut(list,
					pointer => runtime.GetModuleParam(moduleId, pointer, addressId),
					out result);
				if (code != 0)
				{
					return Result.Fail(code, "GetModuleParam 失败");
				}
				return Result.Ok(new JsonObject { ["params"] = SevGatewayWireCodec.ToParamList(result) });
			}

			case "SetNormalParam":
			{
				if (!TryUInt(args, "eventId", out uint eventId))
				{
					return Missing("eventId");
				}
				if (!TryParamList(args, out GatewaySdkDefine.PARAM_VALUE_INFO_LIST list, out Result error))
				{
					return error;
				}
				int code = SevGatewayWireCodec.WithStruct(list, pointer => runtime.SetNormalParam(eventId, pointer));
				return code == 0 ? Result.Ok() : Result.Fail(code, "SetNormalParam 失败");
			}

			case "GetNormalParam":
			{
				if (!TryInt(args, "eventId", out int eventId))
				{
					return Missing("eventId");
				}
				if (!TryParamList(args, out GatewaySdkDefine.PARAM_VALUE_INFO_LIST list, out Result error))
				{
					return error;
				}
				GatewaySdkDefine.PARAM_VALUE_INFO_LIST result = list;
				int code = WithStructOut(list,
					pointer => runtime.GetNormalParam(eventId, pointer),
					out result);
				if (code != 0)
				{
					return Result.Fail(code, "GetNormalParam 失败");
				}
				return Result.Ok(new JsonObject { ["params"] = SevGatewayWireCodec.ToParamList(result) });
			}

			#endregion

			#region 数据面

			case "WriteString":
			{
				if (!TryUInt(args, "moduleId", out uint moduleId))
				{
					return Missing("moduleId");
				}
				if (!TryString(args, "text", out string text))
				{
					return Missing("text");
				}
				int code = runtime.WriteString(moduleId, GetAddressId(args), text);
				return code == 0 ? Result.Ok() : Result.Fail(code, "WriteString 失败");
			}

			case SevGatewayCommandTable.WriteInt:
			case SevGatewayCommandTable.WriteFloat:
			{
				if (!TryUInt(args, "moduleId", out uint moduleId))
				{
					return Missing("moduleId");
				}
				if (!TryUInt(args, "addressId", out uint addressId))
				{
					return Missing("addressId");
				}
				if (!TryInt(args, "count", out int count))
				{
					return Missing("count");
				}
				if (!TryString(args, "text", out string text))
				{
					return Missing("text");
				}
				// 原厂 WriteInt=2007 / WriteFloat=2008 是两个不同组包函数，按命令名分派。
				int code = string.Equals(operation, SevGatewayCommandTable.WriteFloat, StringComparison.Ordinal)
					? runtime.WriteFloat(moduleId, addressId, count, text)
					: runtime.WriteInt(moduleId, addressId, count, text);
				return code == 0 ? Result.Ok() : Result.Fail(code, operation + " 失败");
			}

			case "WriteBytes":
			{
				if (!TryUInt(args, "moduleId", out uint moduleId))
				{
					return Missing("moduleId");
				}
				byte[] payload = DecodeBase64(args, "data");
				if (payload == null || payload.Length == 0)
				{
					return Missing("data");
				}
				int code = runtime.WriteBytesBuffer(moduleId, GetAddressId(args), payload);
				return code == 0 ? Result.Ok() : Result.Fail(code, "WriteBytes 失败");
			}

			case SevGatewayCommandTable.WriteBySendEvent:
			{
				if (!TryUInt(args, "eventId", out uint eventId))
				{
					return Missing("eventId");
				}
				JsonArray values = SevGatewayWire.GetArray(args, "values");
				GatewaySdkDefine.SEND_EVENT_VALUE_SINGLE[] items =
					values == null || values.Count == 0
						? Array.Empty<GatewaySdkDefine.SEND_EVENT_VALUE_SINGLE>()
						: SevGatewayWireCodec.FromArrayNode<GatewaySdkDefine.SEND_EVENT_VALUE_SINGLE>(values);
				int code = runtime.WriteBySendEvent(eventId, items, items.Length);
				return code == 0 ? Result.Ok() : Result.Fail(code, "WriteBySendEvent 失败");
			}

			case "ReadData":
			{
				if (!TryUInt(args, "moduleId", out uint moduleId))
				{
					return Missing("moduleId");
				}
				if (!TryInt(args, "size", out int size) || size <= 0)
				{
					return Missing("size");
				}
				int code = runtime.ReadDataBytes(moduleId, GetAddressId(args), size, out byte[] payload);
				if (code != 0)
				{
					return Result.Fail(code, "ReadData 失败");
				}
				return Result.Ok(new JsonObject
				{
					["length"] = payload?.Length ?? 0,
					["data"] = payload == null ? string.Empty : Convert.ToBase64String(payload)
				});
			}

			#endregion

			#region 环境枚举

			case SevGatewayCommandTable.GetSerialList:
			{
				int bufferSize = 0;
				TryInt(args, "bufferSize", out bufferSize);
				if (bufferSize <= 0)
				{
					bufferSize = 4096;
				}
				IntPtr buffer = Marshal.AllocHGlobal(bufferSize);
				try
				{
					int dataLen = 0;
					int code = runtime.GetSerialList(buffer, bufferSize, ref dataLen);
					if (code != 0)
					{
						return Result.Fail(code, "GetSerialList 失败");
					}
					byte[] payload = new byte[Math.Min(dataLen, bufferSize)];
					if (payload.Length > 0)
					{
						Marshal.Copy(buffer, payload, 0, payload.Length);
					}
					return Result.Ok(new JsonObject
					{
						["text"] = Encoding.UTF8.GetString(payload),
						["length"] = payload.Length
					});
				}
				finally
				{
					Marshal.FreeHGlobal(buffer);
				}
			}

			case "GetSvcSerialMode":
			case "SetSvcSerialMode":
			case "GetGeneralLightList":
				return NotMigrated(operation, "服务端串口模式/灯控枚举未迁移");

			#endregion

			#region 事件

			case SevGatewayCommandTable.GetEventId:
			{
				if (!TryInt(args, "eventType", out int eventType))
				{
					return Missing("eventType");
				}
				GatewaySdkDefine.EVENT_ID ids = default;
				ids.EventID = new int[990];
				ids.nReserved = new byte[64];
				int code = runtime.GetEventId(eventType, ref ids);
				if (code != 0)
				{
					return Result.Fail(code, "GetEventId 失败");
				}
				return Result.Ok(new JsonObject { ["ids"] = SevGatewayWireCodec.ToEventIdList(ids) });
			}

			case "AddHeart":
			{
				int heartId = 0;
				int code = runtime.AddHeart(ref heartId);
				return code == 0
					? Result.Ok(new JsonObject { ["heartId"] = heartId })
					: Result.Fail(code, "AddHeart 失败");
			}

			case "DeleteHeart":
			{
				if (!TryInt(args, "heartId", out int heartId))
				{
					return Missing("heartId");
				}
				int code = runtime.DeleteHeart(heartId);
				return code == 0 ? Result.Ok() : Result.Fail(code, "DeleteHeart 失败");
			}

			case "AddRecvEvent":
			{
				if (!TryString(args, "name", out string name))
				{
					return Missing("name");
				}
				uint eventId = 0;
				int code = runtime.AddRecvEvent(name, ref eventId);
				return code == 0
					? Result.Ok(new JsonObject { ["eventId"] = (long)eventId })
					: Result.Fail(code, "AddRecvEvent 失败");
			}

			case "DeleteRecvEvent":
			{
				if (!TryUInt(args, "eventId", out uint eventId))
				{
					return Missing("eventId");
				}
				int code = runtime.DeleteRecvEvent(eventId);
				return code == 0 ? Result.Ok() : Result.Fail(code, "DeleteRecvEvent 失败");
			}

			case "SetRecvEventInputRule":
			{
				if (!TryUInt(args, "eventId", out uint eventId))
				{
					return Missing("eventId");
				}
				GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE[] rules =
					ReadRules<GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE>(args, "rules", out Result error);
				if (error.Code != 0)
				{
					return error;
				}
				int code = runtime.SetRecvEventInputRule(eventId, rules, rules.Length);
				return code == 0 ? Result.Ok() : Result.Fail(code, "SetRecvEventInputRule 失败");
			}

			case "GetRecvEventInputRule":
				return ReadRulesResult<GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE>(
					args, "rules", (uint eventId, IntPtr buffer, int arraySize, ref int realNum) =>
						runtime.GetRecvEventInputRule(eventId, buffer, arraySize, ref realNum));

			case "SetRecvEventOutputRule":
			{
				if (!TryUInt(args, "eventId", out uint eventId))
				{
					return Missing("eventId");
				}
				GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE[] rules =
					ReadRules<GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE>(args, "rules", out Result error);
				if (error.Code != 0)
				{
					return error;
				}
				int code = runtime.SetRecvEventOutputRule(eventId, rules, rules.Length);
				return code == 0 ? Result.Ok() : Result.Fail(code, "SetRecvEventOutputRule 失败");
			}

			case "GetRecvEventOutputRule":
				return ReadRulesResult<GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE>(
					args, "rules", (uint eventId, IntPtr buffer, int arraySize, ref int realNum) =>
						runtime.GetRecvEventOutputRule(eventId, buffer, arraySize, ref realNum));

			case "SetRecvEventInputBytesParam":
			{
				if (!TryUInt(args, "eventId", out uint eventId))
				{
					return Missing("eventId");
				}
				GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE[] rules =
					ReadRules<GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE>(args, "rules", out Result error);
				if (error.Code != 0)
				{
					return error;
				}
				int code = runtime.SetRecvEventInputBytesParam(eventId, rules, rules.Length);
				return code == 0 ? Result.Ok() : Result.Fail(code, "SetRecvEventInputBytesParam 失败");
			}

			case "GetRecvEventInputBytesParam":
				return ReadRulesResult<GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE>(
					args, "rules", (uint eventId, IntPtr buffer, int arraySize, ref int realNum) =>
						runtime.GetRecvEventInputBytesParam(eventId, buffer, arraySize, ref realNum));

			case "AddSendEvent":
			{
				if (!TryString(args, "name", out string name))
				{
					return Missing("name");
				}
				uint eventId = 0;
				int code = runtime.AddSendEvent(name, ref eventId);
				return code == 0
					? Result.Ok(new JsonObject { ["eventId"] = (long)eventId })
					: Result.Fail(code, "AddSendEvent 失败");
			}

			case "DeleteSendEvent":
			{
				if (!TryUInt(args, "eventId", out uint eventId))
				{
					return Missing("eventId");
				}
				int code = runtime.DeleteSendEvent(eventId);
				return code == 0 ? Result.Ok() : Result.Fail(code, "DeleteSendEvent 失败");
			}

			case "SetSendEventInputRule":
			{
				if (!TryUInt(args, "eventId", out uint eventId))
				{
					return Missing("eventId");
				}
				GatewaySdkDefine.SEND_EVENT_INPUT_RULE[] rules =
					ReadRules<GatewaySdkDefine.SEND_EVENT_INPUT_RULE>(args, "rules", out Result error);
				if (error.Code != 0)
				{
					return error;
				}
				int code = runtime.SetSendEventInputRule(eventId, rules, rules.Length);
				return code == 0 ? Result.Ok() : Result.Fail(code, "SetSendEventInputRule 失败");
			}

			case "GetSendEventInputRule":
				return ReadRulesResult<GatewaySdkDefine.SEND_EVENT_INPUT_RULE>(
					args, "rules", (uint eventId, IntPtr buffer, int arraySize, ref int realNum) =>
						runtime.GetSendEventInputRule(eventId, buffer, arraySize, ref realNum));

			case "SetSendEventOutputRule":
			{
				if (!TryUInt(args, "eventId", out uint eventId))
				{
					return Missing("eventId");
				}
				GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE[] rules =
					ReadRules<GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE>(args, "rules", out Result error);
				if (error.Code != 0)
				{
					return error;
				}
				int code = runtime.SetSendEventOutputRule(eventId, rules, rules.Length);
				return code == 0 ? Result.Ok() : Result.Fail(code, "SetSendEventOutputRule 失败");
			}

			case "GetSendEventOutputRule":
				return ReadRulesResult<GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE>(
					args, "rules", (uint eventId, IntPtr buffer, int arraySize, ref int realNum) =>
						runtime.GetSendEventOutputRule(eventId, buffer, arraySize, ref realNum));

			case "GetSendEventSrciptPath":
				return NotMigrated(operation, "发送事件脚本路径读取未迁移");

			case "GetRecvEventOutputExternalRule":
				return NotMigrated(operation, "接收事件外部输出规则未迁移");

			#endregion

			#region 方案与环境地址

			case "SaveSolution":
			{
				if (!TryString(args, "path", out string path))
				{
					return Missing("path");
				}
				int code = runtime.SaveSolution(path);
				return code == 0 ? Result.Ok() : Result.Fail(code, "SaveSolution 失败");
			}

			case "LoadSolution":
			{
				if (!TryString(args, "path", out string path))
				{
					return Missing("path");
				}
				int code = runtime.LoadSolution(path);
				return code == 0 ? Result.Ok() : Result.Fail(code, "LoadSolution 失败");
			}

			case "CloseSolution":
				return NotMigrated(operation, "关闭方案未迁移");

			case SevGatewayCommandTable.GetPubAddress:
			{
				// 原厂命令码有证据、语义未取证：按命令名给出 pub 监听地址（cmd 端口 + 1），
				// 与原件 GP_Init(1, nPort, nPort + 1) 的代理端口布局一致（GatewaySdkManager.GW_Prox_Init）。
				return Result.Ok(new JsonObject
				{
					["ip"] = SevGatewayRuntime.Instance.CmdIp,
					["port"] = SevGatewayRuntime.Instance.CmdPort + 1
				});
			}

			#endregion

			default:
				return Result.Fail(SevGatewayWire.ErrorUnknownCommand, "未知命令：" + operation);
		}
	}

	#region 参数与结果工具

	private static Result Missing(string name)
	{
		return Result.Fail(SevGatewayWire.ErrorMissingArgument, "缺少参数：" + name);
	}

	private static int GetAddressId(JsonObject args)
	{
		// 原厂地址号缺省 -1（设备级）。调用方给 0 时按 0 处理，只有缺字段才用 -1。
		return SevGatewayWire.TryGetInt(args, "addressId", out int addressId) ? addressId : -1;
	}

	private static bool TryInt(JsonObject args, string name, out int value)
	{
		return SevGatewayWire.TryGetInt(args, name, out value);
	}

	private static bool TryUInt(JsonObject args, string name, out uint value)
	{
		value = 0;
		if (!SevGatewayWire.TryGetInt(args, name, out int raw) || raw < 0)
		{
			return false;
		}
		value = (uint)raw;
		return true;
	}

	private static bool TryString(JsonObject args, string name, out string value)
	{
		value = SevGatewayWire.GetString(args, name);
		return value != null;
	}

	private static byte[] DecodeBase64(JsonObject args, string name)
	{
		string text = SevGatewayWire.GetString(args, name);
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

	private static bool TryParamList(
		JsonObject args,
		out GatewaySdkDefine.PARAM_VALUE_INFO_LIST list,
		out Result error)
	{
		list = default;
		error = default;
		JsonObject node = SevGatewayWire.GetObject(args, "params");
		if (node == null)
		{
			error = Missing("params");
			return false;
		}
		list = SevGatewayWireCodec.FromParamList(node);
		return true;
	}

	private static T[] ReadRules<T>(JsonObject args, string name, out Result error) where T : struct
	{
		error = default;
		JsonArray node = SevGatewayWire.GetArray(args, name);
		if (node == null)
		{
			error = Missing(name);
			return null;
		}
		try
		{
			return SevGatewayWireCodec.FromArrayNode<T>(node);
		}
		catch (FormatException ex)
		{
			error = Result.Fail(SevGatewayWire.ErrorMalformedMessage, ex.Message);
			return null;
		}
	}

	private static Result ReadRulesResult<T>(
		JsonObject args,
		string name,
		ReadRuleBuffer<T> read) where T : struct
	{
		if (!TryUInt(args, "eventId", out uint eventId))
		{
			return Missing("eventId");
		}
		if (!TryInt(args, "arraySize", out int arraySize))
		{
			return Missing("arraySize");
		}
		int elementSize = Marshal.SizeOf(typeof(T));
		IntPtr buffer = IntPtr.Zero;
		try
		{
			if (arraySize > 0)
			{
				buffer = Marshal.AllocHGlobal(elementSize * arraySize);
			}
			int realNum = 0;
			int code = read(eventId, buffer, arraySize, ref realNum);
			JsonArray items = new JsonArray();
			if (code == 0 && buffer != IntPtr.Zero)
			{
				System.Array values = SevGatewayWireCodec.ReadArrayFromBuffer(
					typeof(T), buffer, Math.Min(realNum, arraySize));
				items = SevGatewayWireCodec.ToArrayNode(values);
			}
			JsonObject body = new JsonObject
			{
				["realNum"] = realNum,
				[name] = items
			};
			return code == 0 ? Result.Ok(body) : Result.Fail(code, "读取规则缓冲区不足", body);
		}
		finally
		{
			if (buffer != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(buffer);
			}
		}
	}

	private delegate int ReadRuleBuffer<T>(uint eventId, IntPtr buffer, int arraySize, ref int realNum);

	private static Result NotMigrated(string operation, string detail)
	{
		LogHelper.objLog.Error($"[网关cmd] 命令 {operation} 未迁移：{detail}（返回显式错误，不做静默成功）");
		return Result.Fail(SevGatewayRuntime.InvalidParam, "未迁移：" + detail);
	}

	/// <summary>把结构体放进临时缓冲区执行调用，并在调用后把引擎写回的缓冲区读回（ref 参数语义）。</summary>
	private static int WithStructOut<T>(T value, Func<IntPtr, int> call, out T result) where T : struct
	{
		int size = Marshal.SizeOf(typeof(T));
		IntPtr buffer = Marshal.AllocHGlobal(size);
		try
		{
			Marshal.StructureToPtr(value, buffer, false);
			int code = call(buffer);
			result = (T)Marshal.PtrToStructure(buffer, typeof(T));
			return code;
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	#endregion
}
