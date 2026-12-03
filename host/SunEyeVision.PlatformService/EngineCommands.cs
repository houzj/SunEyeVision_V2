using System;
using System.Text.Json;
using SunEyeVision.Core;
using SunEyeVision.PlatformProtocol;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.PlatformService;

/// <summary>
/// 引擎命令处理器注册点。每条命令对应原厂 <c>CModuleJson::BuildXxx</c> 的一条命令名，
/// 参数从 <see cref="PlatformRequest.Body"/> 取，结果写入 <see cref="PlatformResponse.Body"/>。
/// 未接入的命令由 <see cref="PlatformServer.Dispatch"/> 明确返回 0xE0000007，不做静默成功。
/// </summary>
internal static class EngineCommands
{
	public static void Register(PlatformServer server)
	{
		server.Register("AddOneProcedure", AddOneProcedure);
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
}
