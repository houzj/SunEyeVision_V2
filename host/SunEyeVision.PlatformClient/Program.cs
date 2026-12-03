using System;
using System.Collections.Generic;
using System.Text.Json;
using SunEyeVision.PlatformProtocol;

namespace SunEyeVision.PlatformClient;

/// <summary>
/// 自检：连上平台服务，跑一遍“建流程 → 建模块 → 连线 → 设参 → 执行 → 查结果 → 收推送 → 删流程”。
/// 用途是双进程验收（服务端独立进程 + 客户端进程），不是产品功能。
/// </summary>
internal static class Program
{
	private static int _failed;

	private static int Main(string[] args)
	{
		Console.OutputEncoding = System.Text.Encoding.UTF8;
		string host = args.Length > 1 ? args[1] : "127.0.0.1";
		int port = args.Length > 2 && int.TryParse(args[2], out int parsed) ? parsed : 6556;
		using PlatformClient client = new PlatformClient(host, port);
		if (args.Length > 0 && args[0] == "backend")
		{
			return RunBackendTest(client);
		}
		List<string> pushes = new List<string>();
		client.Pushed += response => pushes.Add(response.Response ?? "<null>");

		uint procedureId = 0u;
		uint sourceId = 0u;
		uint binarizationId = 0u;
		try
		{
			JsonElement body = Send(client, "AddOneProcedure", new { procedureName = "SelfTest" });
			procedureId = ReadUInt(body, "procedureId");
			Check(procedureId > 0u, "建流程 procedureId=" + procedureId);

			body = Send(client, "AddModuleList", new
			{
				procedureId,
				items = new object[]
				{
					new { moduleName = "ImageSource", moduleTypeFullName = "SunEyeVision.Tool.ImageSource.ImageSourceModule" },
					new { moduleName = "ImageBinarization", moduleTypeFullName = "SunEyeVision.Tool.ImageBinarization.ImageBinarizationModule" }
				}
			});
			Check(ReadInt(body, "count") == 2, "批量建模块 count=" + ReadInt(body, "count"));
			foreach (JsonElement item in body.GetProperty("items").EnumerateArray())
			{
				string name = item.GetProperty("moduleName").GetString();
				uint id = item.GetProperty("moduleId").GetUInt32();
				if (name == "ImageSource")
				{
					sourceId = id;
				}
				else if (name == "ImageBinarization")
				{
					binarizationId = id;
				}
			}

			body = Send(client, "Connect", new
			{
				srcModuleId = sourceId,
				srcPortName = "ImageData",
				dstModuleId = binarizationId,
				dstPortName = "InputImage"
			});
			Check(body.ValueKind == JsonValueKind.Object, "连线成功");

			body = Send(client, "SetParameters", new
			{
				moduleId = binarizationId,
				items = new object[] { new { name = "Threshold", value = "128" } }
			});
			Check(ReadInt(body, "applied") == 1, "批量设参 applied=1");

			body = Send(client, "GetModuleParam", new { moduleId = binarizationId, name = "Threshold" });
			Check(ReadString(body, "value") == "128", "参数回读=" + ReadString(body, "value"));

			body = Send(client, "CheckModuleSet", new { moduleIds = new uint[] { sourceId, binarizationId, 999999u } });
			Check(!body.GetProperty("valid").GetBoolean(), "集合校验能报缺失");

			body = Send(client, "ExecuteOnce", new { procedureId });
			Check(ReadUInt(body, "executeCount") >= 1u, "执行 executeCount=" + ReadUInt(body, "executeCount"));

			body = Send(client, "QueryModuleHistoryResult", new { moduleId = sourceId, executeCount = 0, index = 0, requestNum = 5 });
			Check(ReadInt(body, "totalNum") >= 1, "历史结果 totalNum=" + ReadInt(body, "totalNum"));

			System.Threading.Thread.Sleep(300);
			Check(pushes.Count > 0, "收到结果推送 " + pushes.Count + " 条（" + string.Join(",", pushes) + "）");
			Check(pushes.Contains("ReportModuleResult"), "推送类型为 ReportModuleResult");

			body = Send(client, "DeleteProcedure", new { procedureId });
			Check(body.GetProperty("deleted").GetBoolean(), "删除流程");
		}
		catch (Exception ex)
		{
			Console.WriteLine("FAIL 异常：" + ex.Message);
			_failed++;
		}
		finally
		{
			if (procedureId != 0u)
			{
				try
				{
					client.Send("DeleteProcedure", new { procedureId });
				}
				catch (Exception)
				{
				}
			}
		}

		Console.WriteLine(_failed == 0 ? "ALL PASS" : "FAILED=" + _failed);
		return _failed == 0 ? 0 : 2;
	}

	/// <summary>远程后端自检：通过 RemotePlatformBackend 调后端方法，验证“后端方法 → 命令”这条转发链。</summary>
	private static int RunBackendTest(PlatformClient client)
	{
		RemotePlatformBackend backend = new RemotePlatformBackend(client);
		uint procedureId = ReadUInt(Send(client, "AddOneProcedure", new { procedureName = "RemoteBackend" }), "procedureId");
		try
		{
			Check(procedureId > 0u, "建流程 " + procedureId);
			Check(backend.TrySetProcedureWaitTime(procedureId, 150u), "TrySetProcedureWaitTime 成功");
			Check(backend.TryGetProcedureWaitTime(procedureId, out uint waitTime) && waitTime == 150u,
				"TryGetProcedureWaitTime 回读=" + waitTime);
			Check(backend.TryExecuteProcedure(procedureId, out bool isNormal, out uint executeCount),
				"TryExecuteProcedure 成功，isNormal=" + isNormal + " executeCount=" + executeCount);
		}
		finally
		{
			Send(client, "DeleteProcedure", new { procedureId });
		}
		Console.WriteLine(_failed == 0 ? "ALL PASS" : "FAILED=" + _failed);
		return _failed == 0 ? 0 : 2;
	}

	private static JsonElement Send(PlatformClient client, string command, object body)
	{
		PlatformResponse response = client.Send(command, body);
		if (response.Error != 0)
		{
			throw new InvalidOperationException(command + " 失败：" + response.Error + " " + response.Message);
		}
		return response.Body ?? JsonSerializer.SerializeToElement(new { });
	}

	private static void Check(bool ok, string message)
	{
		Console.WriteLine((ok ? "PASS " : "FAIL ") + message);
		if (!ok)
		{
			_failed++;
		}
	}

	private static uint ReadUInt(JsonElement body, string name)
	{
		return body.TryGetProperty(name, out JsonElement value) && value.TryGetUInt32(out uint result) ? result : 0u;
	}

	private static int ReadInt(JsonElement body, string name)
	{
		return body.TryGetProperty(name, out JsonElement value) && value.TryGetInt32(out int result) ? result : 0;
	}

	private static string ReadString(JsonElement body, string name)
	{
		return body.TryGetProperty(name, out JsonElement value) && value.ValueKind == JsonValueKind.String
			? value.GetString() : null;
	}
}
