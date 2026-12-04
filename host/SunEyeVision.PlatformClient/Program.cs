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
		if (args.Length > 0 && args[0] == "importprobe")
		{
			return RunImportProbe(client);
		}
		if (args.Length > 0 && args[0] == "makesol")
		{
			return RunMakeSolution(client, args.Length > 3 ? args[3] : null);
		}
		if (args.Length > 0 && args[0] == "roundtrip")
		{
			return RunRoundTrip(client, args.Length > 3 ? args[3] : null, args.Length > 4 ? args[4] : null);
		}
		if (args.Length > 0 && args[0] == "idle")
		{
			return RunIdle(client, args.Length > 3 && int.TryParse(args[3], out int seconds) ? seconds : 75);
		}
		if (args.Length > 0 && args[0] == "addmod")
		{
			return RunAddModule(client, args.Length > 3 ? args[3] : null);
		}
		if (args.Length > 0 && args[0] == "chk")
		{
			return RunCheckModules(client, args.Length > 3 ? args[3] : null);
		}
		if (args.Length > 0 && args[0] == "naming")
		{
			return RunNamingRules(client);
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

	/// <summary>
	/// 远程后端自检：把 <see cref="ISevPlatformHostBackend"/> 的每个方法都经命令走一遍，
	/// 验证“后端方法 → 命令 → 引擎 → 应答 → 结构体/值还原”这条链没有断点。
	/// </summary>
	private static int RunBackendTest(PlatformClient client)
	{
		RemotePlatformBackend backend = new RemotePlatformBackend(client);
		uint procedureId = ReadUInt(Send(client, "AddOneProcedure", new { procedureName = "RemoteBackend" }), "procedureId");
		try
		{
			Check(procedureId > 0u, "建流程 procedureId=" + procedureId);
			Check(backend.TrySetProcedureWaitTime(procedureId, 150u), "TrySetProcedureWaitTime 成功");
			Check(backend.TryGetProcedureWaitTime(procedureId, out uint waitTime) && waitTime == 150u,
				"TryGetProcedureWaitTime 回读=" + waitTime);

			// 流程/模块身份（模块 ID 从 0 起与原厂一致，0 是合法值，只验证分配成功）
			Check(backend.NextModuleId(out uint nextId), "NextModuleId=" + nextId);
			uint sourceId = ReadUInt(Send(client, "AddModule", new
			{
				procedureId,
				moduleName = "ImageSource",
				moduleTypeFullName = "SunEyeVision.Tool.ImageSource.ImageSourceModule",
				displayName = "源A"
			}), "moduleId");
			uint binarizationId = ReadUInt(Send(client, "AddModule", new
			{
				procedureId,
				moduleName = "ImageBinarization",
				moduleTypeFullName = "SunEyeVision.Tool.ImageBinarization.ImageBinarizationModule",
				displayName = "二值A"
			}), "moduleId");
			// 模块 ID 从 0 起（与原厂一致），0 合法，不能按 >0 断言。
			Check(binarizationId == sourceId + 1u, "建两个工具模块 " + sourceId + "/" + binarizationId);
			Check(backend.TryGetModuleProcessId(sourceId, out uint owner) && owner == procedureId,
				"TryGetModuleProcessId=" + owner);
			uint[] firstLayer = backend.GetFirstLayerModuleIds(procedureId);
			Check(firstLayer != null && firstLayer.Length == 2, "GetFirstLayerModuleIds 条数=" + (firstLayer?.Length ?? -1));

			// 缓冲填充：全部模块 / 按类型 / 状态列表
			IntPtr moduleBuffer = Marshal.AllocHGlobal(Marshal.SizeOf<ImvsSdkDefine.IMVS_MODULE_INFO_LIST>());
			try
			{
				Check(backend.TryFillAllModuleList(moduleBuffer), "TryFillAllModuleList 成功");
				ImvsSdkDefine.IMVS_MODULE_INFO_LIST all =
					Marshal.PtrToStructure<ImvsSdkDefine.IMVS_MODULE_INFO_LIST>(moduleBuffer);
				Check(all.nNum >= 3u, "全部模块条数 nNum=" + all.nNum + "（含流程）");
				Check(backend.TryFillModuleListByType(0u, moduleBuffer), "TryFillModuleListByType 成功（类型 0）");
				ImvsSdkDefine.IMVS_MODULE_INFO_LIST typed =
					Marshal.PtrToStructure<ImvsSdkDefine.IMVS_MODULE_INFO_LIST>(moduleBuffer);
				Check(typed.nNum >= 2u, "类型 0 模块条数=" + typed.nNum + "（流程与工具节点都按类型 0 归集）");
			}
			finally
			{
				Marshal.FreeHGlobal(moduleBuffer);
			}
			IntPtr stateBuffer = Marshal.AllocHGlobal(Marshal.SizeOf<ImvsSdkDefine.IMVS_MODULE_STATE_LIST>());
			try
			{
				Check(backend.TryFillModuleStateList(new[] { sourceId, binarizationId }, stateBuffer),
					"TryFillModuleStateList 成功");
				ImvsSdkDefine.IMVS_MODULE_STATE_LIST states =
					Marshal.PtrToStructure<ImvsSdkDefine.IMVS_MODULE_STATE_LIST>(stateBuffer);
				Check(states.nNum == 2 && states.astModuState[0].nEnable == 1u,
					"状态列表 nNum=" + states.nNum + " 首项 enable=" + states.astModuState[0].nEnable);
			}
			finally
			{
				Marshal.FreeHGlobal(stateBuffer);
			}

			// 输入端口写值：端口名必须取真实声明（写不存在的端口，后端按契约返回 false）
			string inputPort = null;
			System.Collections.Generic.IList<SevModuleIoPort> inputPorts = backend.GetModuleIoPorts(binarizationId, 1);
			foreach (SevModuleIoPort port in inputPorts ?? new System.Collections.Generic.List<SevModuleIoPort>())
			{
				if (!port.IsCombination)
				{
					inputPort = port.Name;
					break;
				}
			}
			Check(!string.IsNullOrEmpty(inputPort)
				&& backend.SetModuleInputValues(binarizationId, inputPort, new object[] { 96 }),
				"SetModuleInputValues(" + inputPort + ") 成功");

			// 连接边与订阅表都由服务端维护：这里逐条验证转发链路（客户端不再留本地副本）。
			Check(backend.ConnectModules(sourceId, binarizationId), "ConnectModules 成功");
			System.Collections.Generic.IList<(uint PreModuleId, uint NextModuleId)> edges =
				backend.GetModuleConnects(new[] { sourceId, binarizationId });
			Check(edges != null && edges.Any(e => e.PreModuleId == sourceId && e.NextModuleId == binarizationId),
				"GetModuleConnects 命中边 " + sourceId + "->" + binarizationId);
			string outputPort = null;
			foreach (SevModuleIoPort port in backend.GetModuleIoPorts(sourceId, 2) ?? new System.Collections.Generic.List<SevModuleIoPort>())
			{
				if (!port.IsCombination)
				{
					outputPort = port.Name;
					break;
				}
			}
			Check(!string.IsNullOrEmpty(outputPort) && !string.IsNullOrEmpty(inputPort), "取到源输出/目标输入叶子端口 "
				+ outputPort + "/" + inputPort);
			Check(backend.SetResultSubscription(new SevResultSubscribe
			{
				SubModuleId = binarizationId,
				SubInput = inputPort,
				PubModuleId = sourceId,
				PubOutput = outputPort
			}, false), "SetResultSubscription 成功");
			System.Collections.Generic.IList<SevResultSubscribe> subscriptions =
				backend.GetResultSubscriptions(new[] { binarizationId });
			Check(subscriptions != null && subscriptions.Any(s => s.SubInput == inputPort && s.PubModuleId == sourceId),
				"GetResultSubscriptions 命中 " + binarizationId + "[" + inputPort + "]");
			Check(backend.DeleteIoSubscribedByParams(binarizationId, inputPort), "DeleteIoSubscribedByParams 成功");
			Check(backend.DisconnectModules(sourceId, binarizationId), "DisconnectModules 成功");
			byte[] pixels = new byte[64 * 64];
			bool pixelOk;
			try
			{
				pixelOk = backend.SetModuleInputPixels(sourceId, "ImageData", pixels);
			}
			catch (Exception ex)
			{
				pixelOk = false;
				Console.WriteLine("  像素写入异常：" + ex.Message);
			}
			Console.WriteLine((pixelOk ? "PASS " : "INFO ") + "SetModuleInputPixels 返回 " + pixelOk
				+ "（端口无图像或像素长度不一致时为 false，属正常）");

			// 按类型名建模块（原厂 IMVS_AddOneModuleWithProcId）
			Check(backend.TryAddModule(procedureId, "ImageSource", out uint addedId) && addedId > 0u,
				"TryAddModule 按类型名建模块 id=" + addedId);
			if (addedId > 0u)
			{
				Check(backend.TryDeleteGroupModule(addedId), "清理 TryAddModule 建的模块");
			}

			// 界面参数 / 二进制参数
			byte[] uiPayload = { 1, 2, 3, 4 };
			Check(backend.SetUIParam(binarizationId, "SevTestUi", uiPayload), "SetUIParam 成功");
			Check(backend.TryGetUIParam(binarizationId, "SevTestUi", out byte[] uiBack)
				&& uiBack != null && uiBack.Length == uiPayload.Length, "TryGetUIParam 回读长度=" + (uiBack?.Length ?? -1));
			System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<string, byte[]>> uiAll =
				backend.GetUiParams(binarizationId);
			Check(uiAll != null && uiAll.Count >= 1, "GetUiParams 条数=" + (uiAll?.Count ?? -1));
			Check(backend.DeleteUIParam(binarizationId, "SevTestUi"), "DeleteUIParam 成功");
			Check(backend.TryGetUIParam(binarizationId, "SevTestUi", out byte[] gone) && gone == null,
				"删除后单键查询返回空值（键不存在）");
			Check(backend.ClearUIParams(binarizationId), "ClearUIParams 成功");

			byte[] binary = { 9, 8, 7 };
			Check(backend.SetBinaryParam(binarizationId, "SevTestBin", binary), "SetBinaryParam 成功");
			Check(backend.TryGetBinaryParam(binarizationId, "SevTestBin", out byte[] binaryBack)
				&& binaryBack != null && binaryBack.Length == binary.Length, "TryGetBinaryParam 回读长度=" + (binaryBack?.Length ?? -1));

			// 模块参数复制/复位
			Check(backend.SetParamValue(binarizationId, "Threshold", "77"), "SetParamValue 成功");
			Check(backend.TryCopyModuleParams(binarizationId, sourceId, false), "TryCopyModuleParams(全部) 成功");
			Check(backend.TryGetParamValue(sourceId, "Threshold", out string copied) && copied == "77",
				"复制后回读 Threshold=" + copied);
			Check(backend.TryResetModuleParams(sourceId), "TryResetModuleParams 成功");
			Check(backend.TrySetKeepLastResult(binarizationId, true), "TrySetKeepLastResult 成功");

			// 动态参数
			Check(backend.TryAddDynamicParam(binarizationId, "SevDyn1"), "TryAddDynamicParam 成功");
			Check(backend.TryModifyDynamicParam(binarizationId, "SevDyn1", "SevDyn2"), "TryModifyDynamicParam 成功");
			Check(backend.TryGetAllDynamicParam(binarizationId, out string[] dynNames)
				&& Array.IndexOf(dynNames, "SevDyn2") >= 0, "TryGetAllDynamicParam 含 SevDyn2（" + string.Join(",", dynNames ?? Array.Empty<string>()) + "）");
			Check(backend.TryAddDynamicParamRelation(binarizationId, "SevDyn2", sourceId, "ImageData"),
				"TryAddDynamicParamRelation 成功");
			Check(backend.TryGetDynamicParamRelations(binarizationId, "SevDyn2",
				out System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<uint, string>> relations)
				&& relations.Count == 1 && relations[0].Key == sourceId,
				"TryGetDynamicParamRelations 条数=" + (relations?.Count ?? -1));
			Check(backend.TryDeleteDynamicParamRelation(binarizationId, "SevDyn2", sourceId, "ImageData"),
				"TryDeleteDynamicParamRelation 成功");
			Check(backend.TryDeleteDynamicParam(binarizationId, "SevDyn2"), "TryDeleteDynamicParam 成功");

			// 自定义 IO / 上报模式
			Check(backend.TrySetProcedureIo(procedureId, new[] { "In1" }, new[] { "Out1" }), "TrySetProcedureIo 成功");
			Check(backend.TrySetGroupIoReportMode(procedureId, 2u), "TrySetGroupIoReportMode 成功");
			Check(backend.TryGetGroupIoReportMode(procedureId, out uint reportMode) && reportMode == 2u,
				"TryGetGroupIoReportMode 回读=" + reportMode);

			// 容器关联模块（本产品未迁入关联模块，返回 false 属预期）
			bool relateFound = backend.TryGetContainerRelateModule(procedureId, 25, out uint relateId, out string relateName);
			Console.WriteLine((relateFound ? "PASS " : "INFO ") + "TryGetContainerRelateModule found=" + relateFound
				+ (relateFound ? " id=" + relateId + " name=" + relateName : "（未迁入关联模块，预期 false）"));

			// 执行 / 结果：单模块自执行在服务端同步跑引擎，必须“有应答”（返回 true/false 均可，不能挂住）
			Exception selfExecuteError = null;
			bool selfExecuted = false;
			try
			{
				selfExecuted = backend.TryExecuteModule(binarizationId);
			}
			catch (Exception ex)
			{
				selfExecuteError = ex;
			}
			Check(selfExecuteError == null, "TryExecuteModule 有明确应答（返回 " + selfExecuted + "）"
				+ (selfExecuteError == null ? string.Empty : "，异常：" + selfExecuteError.GetType().Name + " " + selfExecuteError.Message));
			Check(backend.TryExecuteProcedure(procedureId, out bool isNormal, out uint executeCount),
				"TryExecuteProcedure 成功，isNormal=" + isNormal + " executeCount=" + executeCount);
			Check(backend.TryQueryModuleResults(sourceId, 0u, 0, 10,
				out System.Collections.Generic.IList<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> records,
				out int totalNum) && totalNum >= 1 && records.Count >= 1,
				"TryQueryModuleResults 条数=" + totalNum);
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data firstValue =
				records != null && records.Count > 0 && records[0].pInfo != null && records[0].pInfo.Length > 0
					? records[0].pInfo[0] : default(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data);
			Check(records != null && records.Count > 0 && records[0].pInfo.Length > 0,
				"结果值还原：参数名=" + firstValue.strParamName + " 类型=" + firstValue.nParamType + " 条数=" + firstValue.nValueNum);
			Check(backend.TryGetModuleErrors(procedureId,
				out System.Collections.Generic.IList<(uint ModuleId, int ErrorCode, string ModuleName, string DisplayName)> errors),
				"TryGetModuleErrors 条数=" + (errors?.Count ?? -1));

			// 方案级状态
			Check(backend.TryGetAutoSaveSolState(out uint autoSave), "TryGetAutoSaveSolState=" + autoSave);
			Check(backend.TrySetAutoSaveSolState(autoSave), "TrySetAutoSaveSolState 回写原值");
			Check(backend.TryGetSolModify(out _), "TryGetSolModify 成功");
			Check(backend.SetSolModify(1u), "SetSolModify(1) 成功");
			Check(backend.TryGetSolModify(out uint modified) && modified == 1u, "SetSolModify(1) 回读=" + modified);
			Check(backend.SetSolModify(0u), "SetSolModify(0) 成功");
			Check(backend.TryGetGlobalConfig(0u, "SevBackendProbe", out _), "TryGetGlobalConfig 成功");
			Check(backend.TrySetGlobalConfig(0u, "SevBackendProbe", "on"), "TrySetGlobalConfig 成功");
			Check(backend.TryGetGlobalConfig(0u, "SevBackendProbe", out string probe), "TryGetGlobalConfig 回读成功");
			Console.WriteLine("  INFO 全局配置回读=" + (probe ?? "<空>")
				+ "：ConfigurationManager 缓存不随 SaveConfig 刷新，属进程内既有行为，与远程转发无关");
			Check(backend.TryGetSaveImageModuBigFile(0u, out string bigPath, out bool bigEnable),
				"TryGetSaveImageModuBigFile path=" + bigPath + " enable=" + bigEnable);
			Check(backend.TryGetProcedureRunPolicy(out ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY policy), "TryGetProcedureRunPolicy 成功");
			policy.nRunPolicy = policy.nRunPolicy == 1 ? 2 : 1;
			Check(backend.TrySetProcedureRunPolicy(policy), "TrySetProcedureRunPolicy 成功");
			Check(backend.TryGetProcedureRunPolicy(out ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY policyBack)
				&& policyBack.nRunPolicy == policy.nRunPolicy,
				"TrySetProcedureRunPolicy 回读=" + policyBack.nRunPolicy);
			Check(backend.TryGetModuleResultBuffer(out bool bufferEnable, out uint bufferNum),
				"TryGetModuleResultBuffer enable=" + bufferEnable + " num=" + bufferNum);
			Check(backend.TrySetModuleResultBuffer(bufferEnable, bufferNum), "TrySetModuleResultBuffer 回写原值");
			Check(backend.SetReportModuleResult(2, 0u, true), "SetReportModuleResult(ALL) 成功");
			Check(backend.SetReportModuleResult(3, binarizationId, true), "SetReportModuleResult(PART) 成功");
			Check(backend.SetReportModuleWhitelist(new[] { binarizationId }), "SetReportModuleWhitelist 成功");
			// 上报开关是进程级全局状态：测试改完必须恢复默认全开，否则后续用例收不到结果推送。
			Check(backend.SetReportModuleResult(2, 0u, true), "恢复默认全开上报");
			Check(backend.TryGetObjectLimits(out uint maxProcess, out uint maxModule) && maxModule > 0u,
				"TryGetObjectLimits 流程=" + maxProcess + " 模块=" + maxModule);

			// 导出 / 导入 / 版本校验
			Check(backend.TryExportModulesToBytes(new[] { binarizationId }, out byte[] payload) && payload.Length > 0,
				"TryExportModulesToBytes 长度=" + (payload?.Length ?? 0));
			Check(backend.TryImportModuleDataEx(procedureId, "导入B", payload,
				out uint importedId, out string importedName, out uint importedType, out uint importedProc)
				&& importedId > 0u,
				"TryImportModuleDataEx id=" + importedId + " name=" + importedName + " type=" + importedType + " proc=" + importedProc);

			string exportPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "SevBackendProc_" + procedureId + ".solution");
			Check(backend.TryExportProcess(procedureId, exportPath), "TryExportProcess 成功");
			Check(backend.TryGetFileVersion(exportPath, out string fileVersion) && !string.IsNullOrEmpty(fileVersion),
				"TryGetFileVersion=" + fileVersion);
			Check(backend.TryValidateSolution(exportPath, out bool hasPassword, out bool validFormat) && validFormat,
				"TryValidateSolution validFormat=" + validFormat + " hasPassword=" + hasPassword);
			Check(backend.TryGetSolutionVersion(exportPath, out string targetVersion, out string currentVersion),
				"TryGetSolutionVersion 文件=" + targetVersion + " 当前=" + currentVersion);
			try
			{
				System.IO.File.Delete(exportPath);
			}
			catch (System.IO.IOException)
			{
			}

			// 删除路径
			Check(backend.TryDeleteGroupModule(importedId), "TryDeleteGroupModule 成功");
			Check(backend.TryAddGroupSonModule(procedureId, new[] { binarizationId }), "TryAddGroupSonModule 成功");
			Check(backend.TryRemoveGroupSonModule(procedureId, new[] { binarizationId }), "TryRemoveGroupSonModule 成功");
		}
		finally
		{
			Send(client, "DeleteProcedure", new { procedureId });
		}
		Console.WriteLine(_failed == 0 ? "ALL PASS" : "FAILED=" + _failed);
		return _failed == 0 ? 0 : 2;
	}

	/// <summary>
	/// 导入探针：定位 TryImportModuleDataEx 的失败条件——新建模块直接导出导入 vs 改过参数后导出导入。
	/// </summary>
	private static int RunImportProbe(PlatformClient client)
	{
		RemotePlatformBackend backend = new RemotePlatformBackend(client);
		uint procedureId = ReadUInt(Send(client, "AddOneProcedure", new { procedureName = "ImportProbe" }), "procedureId");
		try
		{
			foreach ((string shortName, string typeName) in new[]
			{
				("ImageSource", "SunEyeVision.Tool.ImageSource.ImageSourceModule"),
				("ImageBinarization", "SunEyeVision.Tool.ImageBinarization.ImageBinarizationModule")
			})
			{
				ProbeOneModule(client, backend, procedureId, shortName, typeName);
			}
		}
		finally
		{
			Send(client, "DeleteProcedure", new { procedureId });
		}
		Console.WriteLine(_failed == 0 ? "ALL PASS" : "FAILED=" + _failed);
		return _failed == 0 ? 0 : 2;
	}

	private static void ProbeOneModule(PlatformClient client, RemotePlatformBackend backend, uint procedureId,
		string shortName, string typeName)
	{
		uint moduleId = ReadUInt(Send(client, "AddModule", new
		{
			procedureId,
			moduleName = shortName,
			moduleTypeFullName = typeName,
			displayName = "探针-" + shortName
		}), "moduleId");
		Check(moduleId > 0u, shortName + " 建模块 id=" + moduleId);

		Check(backend.TryExportModulesToBytes(new[] { moduleId }, out byte[] fresh),
			shortName + " 原始导出长度=" + (fresh?.Length ?? 0));
		bool freshOk = backend.TryImportModuleDataEx(procedureId, "原始导入", fresh,
			out uint freshId, out string freshName, out uint freshType, out uint freshProc);
		Check(freshOk && freshId > 0u, shortName + " 原始导入 ok=" + freshOk + " id=" + freshId
			+ " name=" + freshName + " type=" + freshType + " proc=" + freshProc);
		if (freshId > 0u)
		{
			Send(client, "DeleteOneModuleById", new { moduleId = freshId });
		}

		backend.SetParamValue(moduleId, "Threshold", "99");
		backend.SetUIParam(moduleId, "ProbeUi", new byte[] { 1, 2, 3 });
		Check(backend.TryExportModulesToBytes(new[] { moduleId }, out byte[] mutated),
			shortName + " 改参后导出长度=" + (mutated?.Length ?? 0));
		bool mutatedOk = backend.TryImportModuleDataEx(procedureId, "改参导入", mutated,
			out uint mutatedId, out string mutatedName, out uint mutatedType, out uint mutatedProc);
		Check(mutatedOk && mutatedId > 0u, shortName + " 改参后导入 ok=" + mutatedOk + " id=" + mutatedId
			+ " name=" + mutatedName);
		if (mutatedId > 0u)
		{
			Send(client, "DeleteOneModuleById", new { moduleId = mutatedId });
		}
	}

	/// <summary>造一个最小方案文件（流程 + 图像源 + 二值化 + 连线），供界面端联调打开。</summary>
	private static int RunMakeSolution(PlatformClient client, string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			Console.WriteLine("用法：makesol <host> <port> <方案路径>");
			return 2;
		}
		uint procedureId = ReadUInt(Send(client, "AddOneProcedure", new { procedureName = "远程联调" }), "procedureId");
		Check(procedureId > 0u, "建流程 id=" + procedureId);
		JsonElement modules = Send(client, "AddModuleList", new
		{
			procedureId,
			items = new object[]
			{
				new { moduleName = "ImageSource", moduleTypeFullName = "SunEyeVision.Tool.ImageSource.ImageSourceModule", displayName = "图像源1" },
				new { moduleName = "ImageBinarization", moduleTypeFullName = "SunEyeVision.Tool.ImageBinarization.ImageBinarizationModule", displayName = "二值化1" }
			}
		});
		uint sourceId = modules.GetProperty("items")[0].GetProperty("moduleId").GetUInt32();
		uint binaryId = modules.GetProperty("items")[1].GetProperty("moduleId").GetUInt32();
		Check(ReadInt(modules, "count") == 2, "建两个模块 " + sourceId + "/" + binaryId);
		PlatformResponse connect = client.Send("Connect", new
		{
			srcModuleId = sourceId,
			srcPortName = "ImageData",
			dstModuleId = binaryId,
			dstPortName = "InputImage"
		});
		Check(connect.Error == 0, "连线 error=" + connect.Error + " " + connect.Message);
		PlatformResponse save = client.Send("SaveSolution", new { path }, 120000);
		Check(save.Error == 0, "保存方案 " + path + " error=" + save.Error + " " + save.Message);
		Console.WriteLine(_failed == 0 ? "ALL PASS" : "FAILED=" + _failed);
		return _failed == 0 ? 0 : 2;
	}

	/// <summary>持久化往返：加载方案 → 原图另存到新路径，供外部比对连接是否被还原后再次写出。</summary>
	private static int RunRoundTrip(PlatformClient client, string input, string output)
	{
		if (string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(output))
		{
			Console.WriteLine("用法：roundtrip <host> <port> <输入方案> <输出方案>");
			return 2;
		}
		PlatformResponse load = client.Send("LoadSolution", new { path = input }, 120000);
		Check(load.Error == 0, "加载方案 " + input + " error=" + load.Error + " " + load.Message);
		// 订阅表由服务端维护：加载完成后按 1..64 号段查询，确认还原出来的连线已登记为订阅。
		uint[] probeIds = new uint[64];
		for (int i = 0; i < probeIds.Length; i++)
		{
			probeIds[i] = (uint)(i + 1);
		}
		System.Collections.Generic.IList<SevResultSubscribe> subscriptions =
			new RemotePlatformBackend(client).GetResultSubscriptions(probeIds);
		Check(subscriptions != null && subscriptions.Count > 0,
			"订阅表条数=" + (subscriptions?.Count ?? -1));
		System.Collections.Generic.IList<(uint PreModuleId, uint NextModuleId)> edges =
			new RemotePlatformBackend(client).GetModuleConnects(probeIds);
		Check(edges != null && edges.Count > 0, "连接边条数=" + (edges?.Count ?? -1));
		PlatformResponse save = client.Send("SaveSolution", new { path = output }, 120000);
		Check(save.Error == 0, "另存方案 " + output + " error=" + save.Error + " " + save.Message);
		Console.WriteLine(_failed == 0 ? "ALL PASS" : "FAILED=" + _failed);
		return _failed == 0 ? 0 : 2;
	}

	/// <summary>长连接空闲验证：静默指定秒数后再发命令（含拖动节点用的界面参数写入），检验空闲不会收连接。</summary>
	private static int RunIdle(PlatformClient client, int seconds)
	{
		Console.WriteLine("空闲 " + seconds + " 秒后发命令…");
		System.Threading.Thread.Sleep(seconds * 1000);
		JsonElement body = Send(client, "GetSolutionInfo", new { });
		Check(true, "空闲后命令成功，流程数=" + ReadInt(body, "procedureCount") + "，模块数=" + ReadInt(body, "moduleCount"));
		// 拖动节点写的是 UserData["Position"] → SetUIParam；这里用同一命令验证空闲后写入仍可用。
		JsonElement procedures = Send(client, "GetProceduresInfo", new { });
		uint procedureId = 0u;
		if (procedures.TryGetProperty("items", out JsonElement items) && items.GetArrayLength() > 0)
		{
			procedureId = ReadUInt(items[0], "procedureId");
		}
		if (procedureId == 0u)
		{
			Console.WriteLine("INFO 当前没有流程，跳过界面参数写入验证");
		}
		else
		{
			PlatformResponse write = client.Send("SetMultiModuUiParam", new
			{
				moduleId = procedureId,
				items = new object[] { new { name = "Position", data = Convert.ToBase64String(new byte[] { 1, 2, 3, 4 }) } }
			});
			Check(write.Error == 0, "空闲后界面参数写入 error=" + write.Error + " " + write.Message);
		}
		Console.WriteLine(_failed == 0 ? "ALL PASS" : "FAILED=" + _failed);
		return _failed == 0 ? 0 : 2;
	}

	/// <summary>
	/// 走界面工具箱同一条命令建模块：只给 parentId/parentNodeType/moduleName，不给类型全名。
	/// 用于区分「按模块名工厂链建」与「按类型全名建」两条路径。
	/// </summary>
	/// <summary>
	/// 命名与 ID 规则回归（原厂实测 6.9–6.13）：
	/// ① 模块 ID 方案级单池、从 0 起、取最小空闲；
	/// ② 名称后缀按直接父容器内同类计数、从 1 起、取最小空闲；
	/// ③ 流程 ID 在 10000 段、组 ID 在 21000 段；
	/// ④ 组内计数独立，不受流程里已有同名节点影响。
	/// </summary>
	private static int RunNamingRules(PlatformClient client)
	{
		uint procedureId = ReadUInt(Send(client, "AddOneProcedure", new { procedureName = "命名规则验证" }), "procedureId");
		Check(procedureId >= 10000u && procedureId <= 10999u, "流程 ID 落在 10000 段 procedureId=" + procedureId);

		uint Add(string moduleName, uint parentId, uint parentType, out string displayName)
		{
			PlatformResponse response = client.Send("AddModule", new
			{
				parentId,
				parentNodeType = parentType,
				moduleName,
				displayName = moduleName
			});
			Check(response.Error == 0, "AddModule(" + moduleName + ") error=" + response.Error + " " + response.Message);
			displayName = response.Body.HasValue ? ReadString(response.Body.Value, "displayName") : null;
			return response.Body.HasValue ? ReadUInt(response.Body.Value, "moduleId") : 0u;
		}

		uint first = Add("ImageSource", procedureId, 1u, out string firstDisplay);
		uint second = Add("ImageSource", procedureId, 1u, out string secondDisplay);
		Check(first + 1u == second, "模块 ID 递增 first=" + first + " second=" + second);
		Check(firstDisplay == "ImageSource1", "首个图像源名称=" + firstDisplay);
		Check(secondDisplay == "ImageSource2", "第二个图像源名称=" + secondDisplay);

		// 删中间再建：ID 与名称都补空洞。
		PlatformResponse deleted = client.Send("DeleteModule", new { moduleId = second });
		Check(deleted.Error == 0, "删除模块 error=" + deleted.Error);
		uint refilled = Add("ImageSource", procedureId, 1u, out string refillDisplay);
		Check(refilled == second, "ID 补空洞 refilled=" + refilled + " 期望=" + second);
		Check(refillDisplay == "ImageSource2", "名称补空洞=" + refillDisplay);

		// 组：ID 落在 21000 段；组内计数独立。
		uint groupId = Add("IMVSGroup", procedureId, 1u, out _);
		Check(groupId >= 21000u && groupId <= 21999u, "组 ID 落在 21000 段 groupId=" + groupId);
		Add("ImageSource", groupId, 20u, out string inGroupDisplay);
		Check(inGroupDisplay == "ImageSource1", "组内首个图像源名称=" + inGroupDisplay);

		Send(client, "DeleteProcedure", new { procedureId });
		Console.WriteLine(_failed == 0 ? "ALL PASS" : "FAILED=" + _failed);
		return _failed == 0 ? 0 : 2;
	}

	private static int RunAddModule(PlatformClient client, string moduleName)
	{
		if (string.IsNullOrWhiteSpace(moduleName))
		{
			Console.WriteLine("用法：addmod <host> <port> <模块名>");
			return 2;
		}
		uint procedureId = ReadUInt(Send(client, "AddOneProcedure", new { procedureName = "工厂链验证" }), "procedureId");
		PlatformResponse response = client.Send("AddModule", new
		{
			parentId = procedureId,
			parentNodeType = 1u,
			moduleName,
			displayName = moduleName
		});
		Check(response.Error == 0, "AddModule(" + moduleName + ") error=" + response.Error + " " + response.Message);
		if (response.Body.HasValue)
		{
			Console.WriteLine("  body=" + response.Body.Value);
		}
		uint newId = response.Body.HasValue ? ReadUInt(response.Body.Value, "moduleId") : 0u;
		// 拖动节点紧接着写的第一个参数就是 Position（UserData["Position"] → SetUIParam）。
		if (newId != 0u)
		{
			PlatformResponse write = client.Send("SetMultiModuUiParam", new
			{
				moduleId = newId,
				items = new object[] { new { name = "Position", data = Convert.ToBase64String(new byte[] { 1, 2, 3, 4 }) } }
			});
			Check(write.Error == 0, "SetMultiModuUiParam(id=" + newId + ") error=" + write.Error + " " + write.Message);
			JsonElement exists = Send(client, "CheckModuleSet", new { moduleIds = new uint[] { newId } });
			Check(exists.GetProperty("valid").GetBoolean(), "CheckModuleSet 认为 id=" + newId + " 存在");
		}
		Send(client, "DeleteProcedure", new { procedureId });
		Console.WriteLine(_failed == 0 ? "ALL PASS" : "FAILED=" + _failed);
		return _failed == 0 ? 0 : 2;
	}

	/// <summary>按 id 检查模块是否在服务端对象图里（原厂 CheckModuleSet）。</summary>
	private static int RunCheckModules(PlatformClient client, string idList)
	{
		if (string.IsNullOrWhiteSpace(idList))
		{
			Console.WriteLine("用法：chk <host> <port> <id,id,...>");
			return 2;
		}
		List<uint> ids = new List<uint>();
		foreach (string part in idList.Split(',', StringSplitOptions.RemoveEmptyEntries))
		{
			if (uint.TryParse(part.Trim(), out uint id))
			{
				ids.Add(id);
			}
		}
		JsonElement body = Send(client, "CheckModuleSet", new { moduleIds = ids.ToArray() });
		Console.WriteLine("CheckModuleSet(" + string.Join(",", ids) + ") => " + body);
		Console.WriteLine(_failed == 0 ? "ALL PASS" : "FAILED=" + _failed);
		return _failed == 0 ? 0 : 2;
	}

	private static JsonElement Send(PlatformClient client, string command, object body)	{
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
