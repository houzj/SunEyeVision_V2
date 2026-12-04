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

	/// <summary>流程处于忙碌状态（原厂 IMVS_EC_MODULE_BUSY）。</summary>
	public const int ProcedureBusy = unchecked((int)0xE0000300);

	/// <summary>模块不存在（原厂 IMVS_EC_MODULE_NOT_FOUND）。</summary>
	public const int ModuleNotFound = unchecked((int)0xE0000302);

	/// <summary>模块输入无法找到（原厂 IMVS_EC_MODULE_INPUT_NOT_FOUND）。</summary>
	public const int ModuleInputNotFound = unchecked((int)0xE0000309);

	/// <summary>导入数据格式错误（原厂 IMVS_EC_MODULE_IMPORT_DATA）。</summary>
	public const int ImportDataInvalid = unchecked((int)0xE0000310);

	/// <summary>模块数量为 0（原厂 IMVS_EC_MODULE_EMPTY）。</summary>
	public const int ModuleEmpty = unchecked((int)0xE0000304);

	/// <summary>未找到订阅结果值（原厂 IMVS_EC_MODULE_SUB_RST_NOT_FOUND）。</summary>
	public const int SubscriptionResultNotFound = unchecked((int)0xE0000314);

	/// <summary>流程不存在（原厂 IMVS_EC_MODULE_PROCEDURE_NOT_FOUND）。</summary>
	public const int ProcedureNotFound = unchecked((int)0xE0000316);

	/// <summary>创建算法模块失败（原厂 IMVS_EC_MODULE_CREATE_ALG_MODULE_FAILED）。</summary>
	public const int ModuleCreateFailed = unchecked((int)0xE0000318);

	/// <summary>循环不存在（原厂 IMVS_EC_MODULE_LOOP_NOT_FOUND）。</summary>
	public const int LoopNotFound = unchecked((int)0xE000031A);

	/// <summary>
	/// 命令名与编号的<b>显式固定</b>对照。编号一旦发布不得改动（客户端按名+编号双校验，
	/// 服务端按名查编号核对 nCmd）；新增命令只能追加新编号，不能复用或重排。
	/// </summary>
	private static readonly (int Id, string Name)[] Table =
	{
		(1, "AddProcedureList"),
		(2, "AddOneProcedure"),
		(3, "UpdateProcedure"),
		(4, "DeleteProcedure"),
		(5, "AddModule"),
		(6, "AddModuleSync"),
		(7, "AddOneModuleSync"),
		(8, "AddModuleList"),
		(9, "UpdateModule"),
		(10, "DeleteModule"),
		(11, "AddSonModule"),
		(12, "RemoveSonModule"),
		(13, "AddRelatedModule"),
		(14, "ResetRelatedModule"),
		(15, "AddLoop"),
		(16, "Connect"),
		(17, "Disconnect"),
		(18, "ConnectMap"),
		(19, "GetModuleParam"),
		(20, "SetModuleParam"),
		(21, "SetParameters"),
		(22, "GetBinaryDataLen"),
		(23, "UnSubscribe"),
		(24, "ExportMultiModuleData"),
		(25, "ImportMultiModuleData"),
		(26, "CheckModuleSet"),
		(27, "SetMultiModuUiParam"),
		(28, "ExecuteOnce"),
		(29, "ExecuteOnceEx"),
		(30, "ContinueExecuteStart"),
		(31, "ContinueExecuteStop"),
		(32, "StartRun"),
		(33, "StopRun"),
		(34, "DeleteOneModuleById"),
		(35, "DeleteAllModule"),
		(36, "SetContinueExecuteTimeGap"),
		(37, "GetContinueExecuteState"),
		(38, "SetRunWaitTime"),
		(39, "QueryModuleHistoryResult"),
		(40, "GetSolutionVersion"),
		(41, "LoadSolution"),
		(42, "SaveSolution"),
		(43, "GetSolutionInfo"),
		(44, "GetProceduresInfo"),
		(45, "SetProcRunParam"),
		(46, "GetProcRunParam"),
		(47, "SetProcedureReentrant"),
		(48, "GetProcedureReentrant"),
		(49, "QuerySubContainIo"),
		(50, "GetFirstLayerModule"),
		// 51 起为第二阶段：把平台后端剩余的 SDK 入口全部落到协议上。
		// 名字凡能对上原厂 CModuleJson::Build* 字面量的直接用该字面量（去掉 Build 前缀）；
		// 对不上的（原厂经 PF_* 原生通道或客户端本地完成，无 JSON 命令名）按 SDK 入口命名，
		// 并在 EngineCommands.Backend.cs 顶部逐条注明来源，不冒充原厂命令名。
		(51, "GetAllModuleList"),
		(52, "GetModuleListByType"),
		(53, "GetModuleState"),
		(54, "GetFirstLayerModuleConnect"),
		(55, "SetInputValue"),
		(56, "SetInputImage"),
		(57, "GetParamList"),
		(58, "DeleteUIParam"),
		(59, "ClearUIParam"),
		(60, "GetBinaryParam"),
		(61, "SetBinaryParam"),
		(62, "KeepModuleLastResult"),
		(63, "AddDynamicParam"),
		(64, "ModifyDynamicParam"),
		(65, "DeleteDynamicParam"),
		(66, "GetAllDynamicParam"),
		(67, "AddDynamicParamRelation"),
		(68, "DeleteDynamicParamRelation"),
		(69, "GetDynamicParamRelationByKey"),
		(70, "SetGroupIO"),
		(71, "SetProcedureIO"),
		(72, "ModifyModuleSubInputName"),
		(73, "CopyModuleParam_V320"),
		(74, "CopyModuleAlgParam"),
		(75, "ResetModuleAlgParam"),
		(76, "GetNextModuleId"),
		(77, "ContainerRelateModule"),
		(78, "GetModuleInfo"),
		(79, "FrameImportProcedure"),
		(80, "FrameImportGroup"),
		(81, "ImportIndependentGroup"),
		(82, "ImportModuleDataEx"),
		(83, "SetGroupIOReportMode"),
		(84, "GetGroupIOReportMode"),
		(85, "GetModuErrorInfoList"),
		(86, "SetOutputFilter"),
		(87, "ClearProcOutputFilter"),
		(88, "SelfExecuteOneModule"),
		(89, "AutoSaveSol"),
		(90, "GlobalConfig"),
		(91, "GetSaveImageModuleBigfile"),
		(92, "SetSaveImageModuleBigfile"),
		(93, "SolModify"),
		(94, "FrameExportProcedure"),
		(95, "FrameExportGroup"),
		(96, "GetProcRunPolicy"),
		(97, "ControlSetRunParam"),
		(98, "ModuleResultBuffer"),
		(99, "ReportAllResult"),
		(100, "ReportNoneResult"),
		(101, "ReportSelectResult"),
		(102, "SetReportWhitelist"),
		(103, "CheckSolution"),
		(104, "GetFileVersion"),
		(105, "ObjectLimits"),
		(106, "SetMaxModuleNum"),
		// 107 起：订阅表与模块连接边（原厂由平台服务端维护，这里各开一条命令承载）。
		(107, "SubscribeResult"),
		(108, "UnsubscribeResult"),
		(109, "GetSubscribeResult"),
		(110, "DeleteIoSubscribed"),
		(111, "ConnectModules"),
		(112, "DisconnectModules"),
		(113, "GetModuleConnects"),
		// 114 起：参数绑定表（原厂由服务端维护，随方案保存）。
		(114, "SetParamBinding"),
		(115, "DelParamBinding"),
		(116, "GetParamBindings")
	};

	private static readonly Dictionary<string, int> IdByName = new Dictionary<string, int>(StringComparer.Ordinal);

	private static readonly List<string> NameList = new List<string>();

	static PlatformCommand()
	{
		foreach ((int id, string name) in Table)
		{
			if (id <= 0)
			{
				throw new InvalidOperationException("命令编号必须为正：" + name);
			}
			if (IdByName.ContainsKey(name))
			{
				throw new InvalidOperationException("命令名重复：" + name);
			}
			if (IdByName.ContainsValue(id))
			{
				throw new InvalidOperationException("命令编号重复：" + id + "（" + name + "）");
			}
			IdByName[name] = id;
			NameList.Add(name);
		}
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

	public static IReadOnlyList<string> AllNames => NameList;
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
