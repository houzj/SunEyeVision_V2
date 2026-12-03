using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SunEyeVision.PlatformProtocol;

/// <summary>
/// 客户端与服务端之间的报文。形态按原厂取证实证：JSON 文本，
/// 请求含 <c>request</c>（命令名）与 <c>nCmd</c>，应答含 <c>response</c> 与 <c>nCmdRet</c>，
/// 二者不相等即协议错误（原厂日志 “Parse resp json fail, protocol error. nCmd[%d] != nCmdRet[%d]”）。
///
/// 名字（命令名、JSON 键）逐字沿用原厂；<c>nCmd</c> 数值为我方独立编号，避免与原厂编号冲突。
/// </summary>
public sealed class PlatformRequest
{
	[JsonPropertyName("request")]
	public string Request { get; set; }

	[JsonPropertyName("nCmd")]
	public int CommandId { get; set; }

	[JsonPropertyName("requestId")]
	public long RequestId { get; set; }

	[JsonPropertyName("procedureId")]
	public uint ProcedureId { get; set; }

	[JsonPropertyName("moduleId")]
	public uint ModuleId { get; set; }

	[JsonPropertyName("body")]
	public JsonElement? Body { get; set; }
}

/// <summary>应答报文。<c>nCmdRet</c> 必须回填请求的 <c>nCmd</c>。</summary>
public sealed class PlatformResponse
{
	[JsonPropertyName("response")]
	public string Response { get; set; }

	[JsonPropertyName("nCmdRet")]
	public int CommandId { get; set; }

	[JsonPropertyName("requestId")]
	public long RequestId { get; set; }

	/// <summary>0 成功；其余沿用产品错误码（如 0xE0000007 操作不支持）。</summary>
	[JsonPropertyName("error")]
	public int Error { get; set; }

	[JsonPropertyName("message")]
	public string Message { get; set; }

	[JsonPropertyName("body")]
	public JsonElement? Body { get; set; }
}

/// <summary>
/// 命令名与编号对照表。命令名取自原厂协议字面量；编号为我方独立取值（从 1 起），
/// 不使用原厂编号，避免与原厂服务端混淆。
/// </summary>
public static class PlatformCommand
{
	public const int NotSupported = unchecked((int)0xE0000007);

	public const int ParamInvalid = unchecked((int)0xE0000001);

	private static readonly string[] Names =
	{
		"AddProcedureList",
		"AddOneProcedure",
		"UpdateProcedure",
		"DeleteProcedure",
		"AddModule",
		"AddModuleSync",
		"AddOneModuleSync",
		"AddModuleList",
		"UpdateModule",
		"DeleteModule",
		"AddSonModule",
		"RemoveSonModule",
		"AddRelatedModule",
		"ResetRelatedModule",
		"AddLoop",
		"Connect",
		"Disconnect",
		"ConnectMap",
		"GetModuleParam",
		"SetModuleParam",
		"SetParameters",
		"GetBinaryDataLen",
		"UnSubscribe",
		"ExportMultiModuleData",
		"ImportMultiModuleData",
		"CheckModuleSet",
		"SetMultiModuUiParam",
		// 以下命令名同样取自 PlatformManager.dll 的 .rdata 字面量（执行/删除/连续执行）
		"ExecuteOnce",
		"ExecuteOnceEx",
		"ContinueExecuteStart",
		"ContinueExecuteStop",
		"StartRun",
		"StopRun",
		"DeleteOneModuleById",
		"DeleteAllModule",
		"SetContinueExecuteTimeGap",
		"GetContinueExecuteState",
		"SetRunWaitTime",
		"QueryModuleHistoryResult"
	};

	private static readonly Dictionary<string, int> IdByName = BuildMap();

	private static Dictionary<string, int> BuildMap()
	{
		Dictionary<string, int> map = new Dictionary<string, int>(Names.Length, StringComparer.Ordinal);
		for (int i = 0; i < Names.Length; i++)
		{
			map[Names[i]] = i + 1;
		}
		return map;
	}

	/// <summary>命令名 → 我方编号；未知命令返回 0。</summary>
	public static int GetId(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return 0;
		}
		return IdByName.TryGetValue(name, out int id) ? id : 0;
	}

	public static IReadOnlyList<string> AllNames => Names;
}

/// <summary>长度前缀（4 字节小端）+ UTF8 JSON 的分帧读写。</summary>
public static class PlatformFraming
{
	private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
	{
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
		Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	public static void WriteFrame(Stream stream, object message)
	{
		byte[] payload = JsonSerializer.SerializeToUtf8Bytes(message, message.GetType(), Options);
		Span<byte> header = stackalloc byte[4];
		BinaryPrimitives.WriteInt32LittleEndian(header, payload.Length);
		stream.Write(header);
		stream.Write(payload, 0, payload.Length);
		stream.Flush();
	}

	/// <summary>读一帧；对端关闭返回 null。长度非法直接抛异常（报错优先）。</summary>
	public static byte[] ReadFrame(Stream stream)
	{
		byte[] header = new byte[4];
		if (!ReadExact(stream, header, 4))
		{
			return null;
		}
		int length = BinaryPrimitives.ReadInt32LittleEndian(header);
		if (length <= 0 || length > 64 * 1024 * 1024)
		{
			throw new InvalidDataException("报文长度非法：" + length);
		}
		byte[] payload = new byte[length];
		if (!ReadExact(stream, payload, length))
		{
			return null;
		}
		return payload;
	}

	public static T ReadMessage<T>(byte[] payload)
	{
		return JsonSerializer.Deserialize<T>(payload, Options);
	}

	private static bool ReadExact(Stream stream, byte[] buffer, int count)
	{
		int offset = 0;
		while (offset < count)
		{
			int read = stream.Read(buffer, offset, count - offset);
			if (read <= 0)
			{
				return false;
			}
			offset += read;
		}
		return true;
	}
}
