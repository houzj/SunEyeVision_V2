using System;
using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 网关 cmd/pub 通道的行式 JSON 报文（原厂 <c>GW-PlatformSDK</c> 的线上形态）。
/// <para>
/// 证据（验收文档第 105 节）：<c>GW-PlatformSDK.log</c> 记录 <c>tcp://127.0.0.1:10000</c>（cmd）与
/// <c>tcp://0.0.0.0:10001</c>（pubsub），报文为一行 JSON：
/// <c>{"head":{"command":1001,"description":"AddModule","type":"request","requestId":1001},"body":{...}}</c>，
/// 应答 <c>{"head":{"command":1001,"type":"response","responseId":1001,"errorCode":0,"errorDesc":"ok"}}</c>。
/// </para>
/// <para>
/// 本类只负责报文封装/解析与协议层错误码；分派见 <see cref="SevGatewayCommandTable"/> 与
/// <see cref="SevGatewayRpcDispatcher"/>。协议层错误码为产品自有（原厂封包错误码未取证），
/// 与引擎业务错误码（<see cref="SevGatewayRuntime.InvalidParam"/> 等）分开，便于调用方分辨
/// 「通道坏了」与「引擎拒绝了这条命令」。
/// </para>
/// </summary>
internal static class SevGatewayWire
{
	/// <summary>请求报文 <c>head.type</c>。</summary>
	internal const string TypeRequest = "request";

	/// <summary>应答报文 <c>head.type</c>。</summary>
	internal const string TypeResponse = "response";

	/// <summary>pub 通道推送报文 <c>head.type</c>（原厂 pubsub 语义，帧细节未取证）。</summary>
	internal const string TypePublish = "publish";

	/// <summary>非法 JSON、缺 <c>head</c>、字段类型不符。</summary>
	internal const int ErrorMalformedMessage = -0x1ffffd01;

	/// <summary>命令码既不在证据表内、也没有可识别的 <c>description</c>。</summary>
	internal const int ErrorUnknownCommand = -0x1ffffd02;

	/// <summary>服务端引擎未初始化（cmd 通道在监听但引擎未就绪）。</summary>
	internal const int ErrorEngineNotReady = -0x1ffffd03;

	/// <summary>命令已知但缺少必需参数。</summary>
	internal const int ErrorMissingArgument = -0x1ffffd04;

	/// <summary>传输失败（连接断开、写读异常、端口不可达）。</summary>
	internal const int ErrorTransport = -0x1ffffd05;

	/// <summary>单条报文上限（防止对端灌入超大行把进程拖死）。</summary>
	internal const int MaxMessageLength = 8 * 1024 * 1024;

	private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
	{
		// 中文参数名/显示名在线上保持可读（本地回环，不涉及跨信任域），仍是无损 JSON。
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
		WriteIndented = false
	};

	#region 报文构造

	/// <summary>构造请求报文。</summary>
	internal static JsonObject CreateRequest(string operation, int command, long requestId, JsonObject body)
	{
		JsonObject head = new JsonObject
		{
			["command"] = command,
			["description"] = operation,
			["type"] = TypeRequest,
			["requestId"] = requestId
		};
		return new JsonObject
		{
			["head"] = head,
			["body"] = body ?? new JsonObject()
		};
	}

	/// <summary>构造应答报文（<paramref name="errorCode"/> 为 0 时 <c>errorDesc</c> 记 <c>ok</c>）。</summary>
	internal static JsonObject CreateResponse(
		int command, string operation, long requestId, int errorCode, string errorDesc, JsonObject body)
	{
		JsonObject head = new JsonObject
		{
			["command"] = command,
			["description"] = operation ?? string.Empty,
			["type"] = TypeResponse,
			["responseId"] = requestId,
			["errorCode"] = errorCode,
			["errorDesc"] = errorCode == 0
				? (string.IsNullOrEmpty(errorDesc) ? "ok" : errorDesc)
				: (errorDesc ?? string.Empty)
		};
		return new JsonObject
		{
			["head"] = head,
			["body"] = body ?? new JsonObject()
		};
	}

	/// <summary>构造 pub 推送报文。</summary>
	internal static JsonObject CreatePublish(string kind, JsonObject body)
	{
		JsonObject head = new JsonObject
		{
			["type"] = TypePublish,
			["description"] = kind
		};
		return new JsonObject
		{
			["head"] = head,
			["body"] = body ?? new JsonObject()
		};
	}

	#endregion

	#region 序列化

	/// <summary>序列化为单行 JSON（内含换行会按 JSON 规则转义为 <c>\n</c>，不破坏行式分帧）。</summary>
	internal static string Serialize(JsonObject message)
	{
		return message.ToJsonString(SerializerOptions);
	}

	/// <summary>解析一行 JSON；失败返回 null 并给出原因，绝不吞掉错误。</summary>
	internal static JsonObject TryParse(string line, out string error)
	{
		error = null;
		if (string.IsNullOrWhiteSpace(line))
		{
			error = "空报文";
			return null;
		}
		if (line.Length > MaxMessageLength)
		{
			error = $"报文超长：{line.Length} 字符（上限 {MaxMessageLength}）";
			return null;
		}
		try
		{
			if (JsonNode.Parse(line) is not JsonObject root)
			{
				error = "顶层不是 JSON 对象";
				return null;
			}
			return root;
		}
		catch (JsonException ex)
		{
			error = "JSON 解析失败：" + ex.Message;
			return null;
		}
	}

	#endregion

	#region 头部读取

	/// <summary>报文头部（原厂 <c>head</c> 节点）。应答缺省字段按 0/空处理。</summary>
	internal readonly struct Head
	{
		internal Head(int command, string description, string type, long requestId, int errorCode, string errorDesc)
		{
			Command = command;
			Description = description;
			Type = type;
			RequestId = requestId;
			ErrorCode = errorCode;
			ErrorDesc = errorDesc;
		}

		/// <summary>命令码；无证据的命令为 0（由 <see cref="Description"/> 定位）。</summary>
		internal int Command { get; }

		/// <summary>命令名（原厂用 API 名，如 <c>AddModule</c>）。</summary>
		internal string Description { get; }

		internal string Type { get; }

		internal long RequestId { get; }

		internal int ErrorCode { get; }

		internal string ErrorDesc { get; }
	}

	/// <summary>读取报文头部；缺 <c>head</c> 或字段类型不符时返回 false 并给出原因。</summary>
	internal static bool TryReadHead(JsonObject message, out Head head, out string error)
	{
		head = default;
		error = null;
		if (message == null)
		{
			error = "报文为空";
			return false;
		}
		if (message["head"] is not JsonObject node)
		{
			error = "缺 head 节点";
			return false;
		}
		if (!TryGetInt(node, "command", out int command))
		{
			error = "head.command 不是整数";
			return false;
		}
		string description = GetString(node, "description");
		string type = GetString(node, "type");
		long requestId = TryGetInt(node, "requestId", out int rid) ? rid : 0L;
		if (TryGetInt(node, "responseId", out int respId) && respId != 0)
		{
			requestId = respId;
		}
		int errorCode = TryGetInt(node, "errorCode", out int code) ? code : 0;
		string errorDesc = GetString(node, "errorDesc");
		head = new Head(command, description, type, requestId, errorCode, errorDesc);
		return true;
	}

	#endregion

	#region 字段读取工具

	/// <summary>取整数字段（兼容写成字符串或长整数的对端）。</summary>
	internal static bool TryGetInt(JsonObject source, string name, out int value)
	{
		value = 0;
		if (source == null || name == null || !source.TryGetPropertyValue(name, out JsonNode node) || node == null)
		{
			return false;
		}
		return TryConvertToInt(node, out value);
	}

	internal static bool TryConvertToInt(JsonNode node, out int value)
	{
		value = 0;
		if (node == null)
		{
			return false;
		}
		try
		{
			if (node is JsonValue scalar)
			{
				if (scalar.TryGetValue(out int direct))
				{
					value = direct;
					return true;
				}
				if (scalar.TryGetValue(out long wide))
				{
					value = unchecked((int)wide);
					return true;
				}
				if (scalar.TryGetValue(out string text)
					&& int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
				{
					value = parsed;
					return true;
				}
			}
		}
		catch (InvalidOperationException)
		{
			// 落到下面的失败分支，由调用方按「参数缺失/类型不符」处理。
		}
		return false;
	}

	/// <summary>取字符串字段（数字按不变文化输出，null 返回 null）。</summary>
	internal static string GetString(JsonObject source, string name)
	{
		if (source == null || name == null || !source.TryGetPropertyValue(name, out JsonNode node))
		{
			return null;
		}
		return GetText(node);
	}

	/// <summary>取节点文本（字符串原样、数字按不变文化、对象/数组按 JSON 文本）。</summary>
	internal static string GetText(JsonNode node)
	{
		if (node == null)
		{
			return null;
		}
		if (node is JsonValue scalar)
		{
			if (scalar.TryGetValue(out string text))
			{
				return text;
			}
			if (scalar.TryGetValue(out int number))
			{
				return number.ToString(CultureInfo.InvariantCulture);
			}
			if (scalar.TryGetValue(out long wide))
			{
				return wide.ToString(CultureInfo.InvariantCulture);
			}
			if (scalar.TryGetValue(out double real))
			{
				return real.ToString("R", CultureInfo.InvariantCulture);
			}
			if (scalar.TryGetValue(out bool flag))
			{
				return flag ? "true" : "false";
			}
		}
		return node.ToJsonString(SerializerOptions);
	}

	/// <summary>取布尔字段；缺失时返回 <paramref name="fallback"/>。</summary>
	internal static bool GetBool(JsonObject source, string name, bool fallback = false)
	{
		return GetBoolNode(source?[name], fallback);
	}

	/// <summary>取布尔节点值（接受 true/false 与字符串形式）。</summary>
	internal static bool GetBoolNode(JsonNode node, bool fallback = false)
	{
		if (node is JsonValue scalar)
		{
			if (scalar.TryGetValue(out bool direct))
			{
				return direct;
			}
			if (scalar.TryGetValue(out string text) && bool.TryParse(text, out bool parsed))
			{
				return parsed;
			}
		}
		return fallback;
	}

	/// <summary>取子对象；缺失时返回 null。</summary>
	internal static JsonObject GetObject(JsonObject source, string name)
	{
		return source?[name] as JsonObject;
	}

	/// <summary>取数组；缺失时返回 null。</summary>
	internal static JsonArray GetArray(JsonObject source, string name)
	{
		return source?[name] as JsonArray;
	}

	#endregion
}
