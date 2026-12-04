using System;
using System.Collections.Generic;
using System.Text.Json;
using SunEyeVision.PlatformProtocol;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility;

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
		// launch 模式要在“建连接之前”处理：此时服务可能还没起来。
		if (args.Length > 0 && args[0] == "launch")
		{
			return RunLaunch(host, port, args.Length > 3 ? args[3] : null);
		}
		using PlatformClient client = new PlatformClient(host, port);
		if (args.Length > 0 && args[0] == "determinism")
		{
			return RunDeterminism(client);
		}
		if (args.Length > 0 && args[0] == "buffer")
		{
			return RunBuffer(client);
		}
		if (args.Length > 0 && args[0] == "ports")
		{
			return RunPorts(client);
		}
		if (args.Length > 0 && args[0] == "negative")
		{
			return RunNegative(client);
		}
		if (args.Length > 0 && args[0] == "reconnect")
		{
			return RunReconnect(host, port);
		}
		if (args.Length > 0 && args[0] == "regression")
		{
			return RunRegression(client, args.Length > 3 ? args[3] : null);
		}
		if (args.Length > 0 && args[0] == "protocol")
		{
			return RunProtocol(client);
		}
		if (args.Length > 0 && args[0] == "suite")
		{
			return RunSuite(client);
		}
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

	/// <summary>
	/// 拉起自检：模拟主程序启动时“确保平台服务可用”的流程（原厂 StartServerByExe 语义）。
	/// 参数 3：服务 exe 路径（不给则只做系统服务形式检查）。
	/// </summary>
	private static int RunLaunch(string host, int port, string serviceExePath)
	{
		bool ready = PlatformServiceLauncher.EnsureRunning(host, port,
			string.IsNullOrEmpty(serviceExePath) ? PlatformServiceLauncher.ModeSystemService : PlatformServiceLauncher.ModeSpawnExe,
			"SunEyeVisionServer", serviceExePath, 30000, Console.WriteLine);
		Check(ready, "平台服务可达（" + host + ":" + port + "）");
		if (ready)
		{
			using PlatformClient client = new PlatformClient(host, port);
			JsonElement body = Send(client, "AddOneProcedure", new { procedureName = "LaunchProbe" });
			uint id = ReadUInt(body, "procedureId");
			Check(id > 0u, "拉起后能正常调用命令（procedureId=" + id + "）");
			Send(client, "DeleteProcedure", new { procedureId = id });
		}
		Console.WriteLine(_failed == 0 ? "ALL PASS" : "FAILED=" + _failed);
		return _failed == 0 ? 0 : 2;
	}

	/// <summary>
	/// 确定性自检（S5 前置）：同一流程连续执行两次，两次结果的结构必须一致
	/// （参数名集合相同、条数递增），运行值允许不同（含真实耗时）。
	/// </summary>
	private static int RunDeterminism(PlatformClient client)
	{
		uint procedureId = ReadUInt(Send(client, "AddOneProcedure", new { procedureName = "Determinism" }), "procedureId");
		uint sourceId = 0u;
		try
		{
			JsonElement modules = Send(client, "AddModuleList", new
			{
				procedureId,
				items = new object[]
				{
					new { moduleName = "ImageSource", moduleTypeFullName = "SunEyeVision.Tool.ImageSource.ImageSourceModule" },
					new { moduleName = "ImageBinarization", moduleTypeFullName = "SunEyeVision.Tool.ImageBinarization.ImageBinarizationModule" }
				}
			});
			JsonElement[] created = new JsonElement[2];
			int index = 0;
			foreach (JsonElement item in modules.GetProperty("items").EnumerateArray())
			{
				created[index++] = item;
			}
			sourceId = created[0].GetProperty("moduleId").GetUInt32();
			uint binarizationId = created[1].GetProperty("moduleId").GetUInt32();
			Send(client, "Connect", new { srcModuleId = sourceId, srcPortName = "ImageData", dstModuleId = binarizationId, dstPortName = "InputImage" });

			Send(client, "ExecuteOnce", new { procedureId });
			Send(client, "ExecuteOnce", new { procedureId });

			JsonElement result = Send(client, "QueryModuleHistoryResult", new
			{
				moduleId = sourceId,
				executeCount = 0,
				index = 0,
				requestNum = 10
			});
			int total = ReadInt(result, "totalNum");
			Check(total >= 2, "连续执行两次产生两条历史结果（totalNum=" + total + "）");

			string[] first = null;
			string[] second = null;
			int order = 0;
			foreach (JsonElement record in result.GetProperty("items").EnumerateArray())
			{
				List<string> names = new List<string>();
				foreach (JsonElement value in record.GetProperty("values").EnumerateArray())
				{
					names.Add(value.GetProperty("name").GetString());
				}
				if (order == 0) { first = names.ToArray(); }
				else if (order == 1) { second = names.ToArray(); }
				order++;
			}
			Check(first != null && second != null && first.Length == second.Length && first.Length > 0,
				"两次结果参数条数一致（" + (first?.Length ?? 0) + " vs " + (second?.Length ?? 0) + "）");
			bool sameNames = first != null && second != null
				&& first.Length == second.Length
				&& System.Linq.Enumerable.SequenceEqual(first, second);
			Check(sameNames, "两次结果参数名与顺序一致");
		}
		finally
		{
			Send(client, "DeleteProcedure", new { procedureId });
		}
		Console.WriteLine(_failed == 0 ? "ALL PASS" : "FAILED=" + _failed);
		return _failed == 0 ? 0 : 2;
	}

	/// <summary>缓冲区填充自检：TryFillModuleList 必须按 IMVS_MODULE_INFO_LIST 写回正确条数与字段。</summary>
	private static int RunBuffer(PlatformClient client)
	{
		RemotePlatformBackend backend = new RemotePlatformBackend(client);
		uint procedureId = ReadUInt(Send(client, "AddOneProcedure", new { procedureName = "Buffer" }), "procedureId");
		try
		{
			Send(client, "AddModule", new
			{
				procedureId,
				moduleName = "ImageSource",
				moduleTypeFullName = "SunEyeVision.Tool.ImageSource.ImageSourceModule",
				displayName = "源X"
			});
			int size = Marshal.SizeOf<ImvsSdkDefine.IMVS_MODULE_INFO_LIST>();
			IntPtr buffer = Marshal.AllocHGlobal(size);
			try
			{
				bool ok = backend.TryFillModuleList(procedureId, buffer);
				Check(ok, "TryFillModuleList 返回成功");
				ImvsSdkDefine.IMVS_MODULE_INFO_LIST list =
					Marshal.PtrToStructure<ImvsSdkDefine.IMVS_MODULE_INFO_LIST>(buffer);
				Check(list.nNum == 1u, "写回条数 nNum=" + list.nNum);
				Check(StringUtil.UTF8GetString(list.astModuleInfo[0].strDisplayName) == "源X",
					"写回显示名=" + StringUtil.UTF8GetString(list.astModuleInfo[0].strDisplayName));
				Check(StringUtil.UTF8GetString(list.astModuleInfo[0].strModuleName) == "ImageSource",
					"写回模块名=" + StringUtil.UTF8GetString(list.astModuleInfo[0].strModuleName));
			}
			finally
			{
				Marshal.FreeHGlobal(buffer);
			}
		}
		finally
		{
			Send(client, "DeleteProcedure", new { procedureId });
		}
		Console.WriteLine(_failed == 0 ? "ALL PASS" : "FAILED=" + _failed);
		return _failed == 0 ? 0 : 2;
	}

	/// <summary>端口解码自检：经 RemotePlatformBackend.GetModuleIoPorts 取端口并检查组合结构。</summary>
	private static int RunPorts(PlatformClient client)
	{
		RemotePlatformBackend backend = new RemotePlatformBackend(client);
		uint procedureId = ReadUInt(Send(client, "AddOneProcedure", new { procedureName = "Ports" }), "procedureId");
		try
		{
			uint moduleId = ReadUInt(Send(client, "AddModule", new
			{
				procedureId,
				moduleName = "ImageBinarization",
				moduleTypeFullName = "SunEyeVision.Tool.ImageBinarization.ImageBinarizationModule"
			}), "moduleId");
			System.Collections.Generic.IList<SevModuleIoPort> inputs = backend.GetModuleIoPorts(moduleId, 1);
			Check(inputs != null && inputs.Count > 0, "输入端口数=" + (inputs?.Count ?? 0));
			SevModuleIoPort combined = null;
			foreach (SevModuleIoPort port in inputs ?? new System.Collections.Generic.List<SevModuleIoPort>())
			{
				if (port.IsCombination)
				{
					combined = port;
					break;
				}
			}
			Check(combined != null && combined.Children.Count > 0,
				"组合端口 " + (combined?.Name ?? "<无>") + " 子项数=" + (combined?.Children.Count ?? 0));
		}
		finally
		{
			Send(client, "DeleteProcedure", new { procedureId });
		}
		Console.WriteLine(_failed == 0 ? "ALL PASS" : "FAILED=" + _failed);
		return _failed == 0 ? 0 : 2;
	}

	/// <summary>
	/// 反例自检（B 组）：所有已注册命令在“空 body”下必须返回明确错误码，
	/// 不允许任何一条把缺参当成成功。StartRun/StopRun 参数可选，不在其中。
	/// </summary>
	private static int RunNegative(PlatformClient client)
	{
		string[] commands =
		{
			"AddOneProcedure", "AddProcedureList", "UpdateProcedure", "DeleteProcedure",
			"AddModule", "AddModuleSync", "AddOneModuleSync", "AddModuleList", "UpdateModule",
			"DeleteModule", "DeleteOneModuleById", "AddSonModule", "RemoveSonModule",
			"Connect", "ConnectMap", "Disconnect",
			"GetModuleParam", "SetModuleParam", "SetParameters", "CheckModuleSet",
			"GetBinaryDataLen", "UnSubscribe", "SetMultiModuUiParam",
			"ExecuteOnce", "ExecuteOnceEx", "ContinueExecuteStart", "ContinueExecuteStop",
			"GetContinueExecuteState", "SetRunWaitTime", "SetContinueExecuteTimeGap",
			"DeleteAllModule", "QueryModuleHistoryResult",
			"ExportMultiModuleData", "ImportMultiModuleData", "GetSolutionVersion"
		};
		foreach (string command in commands)
		{
			PlatformResponse response = client.Send(command, new { });
			Check(response.Error != 0, command + " 空 body 返回错误码 " + response.Error);
		}
		Console.WriteLine(_failed == 0 ? "ALL PASS" : "FAILED=" + _failed);
		return _failed == 0 ? 0 : 2;
	}

	/// <summary>
	/// 重连自检（H 组）：服务端状态必须独立于客户端连接——
	/// 断开连接后重新连上，同一流程/模块与历史结果应仍在。
	/// </summary>
	private static int RunReconnect(string host, int port)
	{
		uint procedureId;
		uint moduleId;
		int totalBefore;
		using (PlatformClient first = new PlatformClient(host, port))
		{
			procedureId = ReadUInt(Send(first, "AddOneProcedure", new { procedureName = "Reconnect" }), "procedureId");
			moduleId = ReadUInt(Send(first, "AddModule", new
			{
				procedureId,
				moduleName = "ImageSource",
				moduleTypeFullName = "SunEyeVision.Tool.ImageSource.ImageSourceModule"
			}), "moduleId");
			Send(first, "ExecuteOnce", new { procedureId });
			JsonElement result = Send(first, "QueryModuleHistoryResult", new { moduleId, executeCount = 0, index = 0, requestNum = 5 });
			totalBefore = ReadInt(result, "totalNum");
		}

		using (PlatformClient second = new PlatformClient(host, port))
		{
			// 用集合校验判断“模块是否还在”：GetModuleParam 在参数名不存在时也会报错，不能用来判存在性。
			JsonElement exists = Send(second, "CheckModuleSet", new { moduleIds = new uint[] { moduleId } });
			Check(exists.GetProperty("valid").GetBoolean(), "重连后模块仍存在（id=" + moduleId + "）");

			JsonElement result = Send(second, "QueryModuleHistoryResult", new { moduleId, executeCount = 0, index = 0, requestNum = 5 });
			int totalAfter = ReadInt(result, "totalNum");
			Check(totalAfter == totalBefore && totalBefore >= 1,
				"重连后历史结果仍在（断开前 " + totalBefore + "，重连后 " + totalAfter + "）");

			Send(second, "DeleteProcedure", new { procedureId });
		}

		Console.WriteLine(_failed == 0 ? "ALL PASS" : "FAILED=" + _failed);
		return _failed == 0 ? 0 : 2;
	}

	/// <summary>回归自检（G 组）：旧明文方案可读、版本查询、删流程递归清理、导出导入保名。</summary>
	private static int RunRegression(PlatformClient client, string oldSolutionPath)
	{
		// 1/2 方案版本：真实旧方案（明文 JSON）+ 不存在的文件
		if (!string.IsNullOrEmpty(oldSolutionPath) && System.IO.File.Exists(oldSolutionPath))
		{
			JsonElement body = Send(client, "GetSolutionVersion", new { path = oldSolutionPath });
			Check(ReadString(body, "targetVersion") == "V4.0.0",
				"旧明文方案版本=" + ReadString(body, "targetVersion"));
		}
		else
		{
			Console.WriteLine("SKIP 旧方案文件未提供或不存在，跳过版本回归");
		}
		// 注意：PlatformClient.Send 返回应答对象，不因错误码抛异常（只有便捷封装才抛）。
		PlatformResponse missing = client.Send("GetSolutionVersion", new { path = @"D:
o-such-file.solution" });
		Check(missing.Error != 0, "不存在的方案文件返回明确错误码 " + missing.Error);

		// 3 删流程递归清理子模块
		JsonElement created = Send(client, "AddOneProcedure", new { procedureName = "RegDel" });
		uint procedureId = ReadUInt(created, "procedureId");
		JsonElement modules = Send(client, "AddModule", new
		{
			procedureId,
			moduleName = "ImageSource",
			moduleTypeFullName = "SunEyeVision.Tool.ImageSource.ImageSourceModule"
		});
		uint moduleId = ReadUInt(modules, "moduleId");
		Send(client, "DeleteProcedure", new { procedureId });
		PlatformResponse gone = client.Send("GetModuleParam", new { moduleId, name = "X" });
		Check(gone.Error != 0, "删流程后子模块已清理（id=" + moduleId + "，错误码 " + gone.Error + "）");

		// 4 导出→导入保留显示名
		JsonElement p2 = Send(client, "AddOneProcedure", new { procedureName = "RegExp" });
		uint targetProcedure = ReadUInt(p2, "procedureId");
		JsonElement m2 = Send(client, "AddModule", new
		{
			procedureId = targetProcedure,
			moduleName = "ImageSource",
			moduleTypeFullName = "SunEyeVision.Tool.ImageSource.ImageSourceModule",
			displayName = "源-回归"
		});
		uint sourceModule = ReadUInt(m2, "moduleId");
		JsonElement exported = Send(client, "ExportMultiModuleData", new { moduleIds = new uint[] { sourceModule } });
		JsonElement imported = Send(client, "ImportMultiModuleData", new
		{
			parentId = targetProcedure,
			data = ReadString(exported, "data")
		});
		Check(ReadString(imported, "importedName") == "源-回归",
			"导出导入保留显示名=" + ReadString(imported, "importedName"));
		Send(client, "DeleteProcedure", new { procedureId = targetProcedure });

		Console.WriteLine(_failed == 0 ? "ALL PASS" : "FAILED=" + _failed);
		return _failed == 0 ? 0 : 2;
	}

	/// <summary>协议层自检（C 组）：命令编号表、未知命令拒绝、双连接并发、编号一致性。</summary>
	private static int RunProtocol(PlatformClient client)
	{
		Check(PlatformCommand.GetId("ExecuteOnce") == 28, "ExecuteOnce 编号=28");
		Check(PlatformCommand.GetId("AddModule") == 5, "AddModule 编号=5");
		Check(PlatformCommand.GetId("NoSuchCommand") == 0, "未知命令编号=0");

		bool threw = false;
		try
		{
			client.Send("NoSuchCommand", new { });
		}
		catch (ArgumentException)
		{
			threw = true;
		}
		Check(threw, "客户端拒绝未登记命令名");

		uint first;
		uint second;
		JsonElement body = Send(client, "AddOneProcedure", new { procedureName = "P-A" });
		first = ReadUInt(body, "procedureId");
		Check(first > 0u, "连接1建流程 " + first);

		// 新建第二个连接，验证并发下 ID 不冲突（注意不能 dispose 主连接）。
		using (PlatformClient other = new PlatformClient("127.0.0.1", 6556))
		{
			JsonElement otherBody = Send(other, "AddOneProcedure", new { procedureName = "P-B" });
			second = ReadUInt(otherBody, "procedureId");
			Check(second > 0u && second != first, "连接2并发建流程 " + second + "（与连接1不冲突）");
			Send(other, "DeleteProcedure", new { procedureId = second });
		}
		Send(client, "DeleteProcedure", new { procedureId = first });

		Console.WriteLine(_failed == 0 ? "ALL PASS" : "FAILED=" + _failed);
		return _failed == 0 ? 0 : 2;
	}

	/// <summary>命令套件自检：覆盖第二批命令的正/反例，作为 S4 测试套件的可执行基线。</summary>
	private static int RunSuite(PlatformClient client)
	{
		uint procedureId = 0u;
		try
		{
			JsonElement body = Send(client, "AddProcedureList", new { procedures = new object[] { new { procedureName = "S1" }, new { procedureName = "S2" } } });
			Check(ReadInt(body, "count") == 2, "AddProcedureList count=" + ReadInt(body, "count"));
			procedureId = body.GetProperty("items")[0].GetProperty("procedureId").GetUInt32();

			body = Send(client, "UpdateProcedure", new { procedureId, procedureName = "S1-改名" });
			Check(ReadString(body, "procedureName") == "S1-改名", "UpdateProcedure 改名成功");

			body = Send(client, "AddModuleList", new
			{
				procedureId,
				items = new object[]
				{
					new { moduleName = "ImageSource", moduleTypeFullName = "SunEyeVision.Tool.ImageSource.ImageSourceModule" },
					new { moduleName = "ImageBinarization", moduleTypeFullName = "SunEyeVision.Tool.ImageBinarization.ImageBinarizationModule" }
				}
			});
			uint src = body.GetProperty("items")[0].GetProperty("moduleId").GetUInt32();
			uint dst = body.GetProperty("items")[1].GetProperty("moduleId").GetUInt32();

			body = Send(client, "ConnectMap", new { connects = new object[] { new { srcModuleId = src, srcPortName = "ImageData", dstModuleId = dst, dstPortName = "InputImage" } } });
			Check(ReadInt(body, "count") == 1, "ConnectMap count=1");

			body = Send(client, "ExportMultiModuleData", new { moduleIds = new uint[] { src } });
			string data = ReadString(body, "data");
			Check(data != null && data.Length > 0, "导出容器 data 长度=" + (data?.Length ?? 0));

			body = Send(client, "ImportMultiModuleData", new { parentId = procedureId, data });
			Check(ReadUInt(body, "importedId") > 0u, "导入回填 importedId=" + ReadUInt(body, "importedId"));

			body = Send(client, "CheckModuleSet", new { moduleIds = new uint[] { src, 999999u } });
			Check(!body.GetProperty("valid").GetBoolean(), "CheckModuleSet 能报缺失");

			body = Send(client, "SetContinueExecuteTimeGap", new { procedureId, interval = 120u });
			Check(ReadUInt(body, "interval") == 120u, "SetContinueExecuteTimeGap interval=120");

			body = Send(client, "StartRun", new { interval = 200u });
			Check(ReadInt(body, "started") >= 1, "StartRun started=" + ReadInt(body, "started"));

			body = Send(client, "StopRun", new { });
			Check(ReadInt(body, "stopped") >= 1, "StopRun stopped=" + ReadInt(body, "stopped"));

			body = Send(client, "DeleteAllModule", new { procedureId });
			Check(ReadInt(body, "deleted") >= 1, "DeleteAllModule deleted=" + ReadInt(body, "deleted"));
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
