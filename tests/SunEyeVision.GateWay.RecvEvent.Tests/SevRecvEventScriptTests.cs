using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using SunEyeVision.GateWay.Server;
using Xunit;
using Def = SunEyeVision.GateWay.Server.GatewaySdkDefine;

namespace SunEyeVision.GateWay.RecvEvent.Tests;

/// <summary>
/// 脚本型接收事件（原厂 GateWayFrame.dll 内嵌 CPython 3.7 链路）。
/// 证据：<c>CRecvEventNode::SetRecvEventSrciptPath@0x18002e390</c>、<c>GetOutputParam@0x18002edc0</c>、
/// <c>FUN_18002f260@0x18002f260</c>；脚本模板 <c>ModuleProxy\x64\RecvEventTest.py</c>。
/// 依赖本机 CPython：通过环境变量 <c>SUNEYEVISION_PYTHON_DLL</c> 指向 python3*.dll，
/// 或把运行时放到测试输出目录 python\ 下。
/// </summary>
public class SevRecvEventScriptTests
{
	private const string PythonDllVariable = "SUNEYEVISION_PYTHON_DLL";

	[Fact]
	public void Script_ExecutesAllFourOutputTypes()
	{
		PreparePython();
		using TempScript script = TempScript.Create(
			"recv_all_types",
			"import struct\n"
			+ "def getOutputParam():\n"
			+ "    return {'count': 'int', 'rate': 'float', 'label': 'string', 'raw': 'byte'}\n"
			+ "def handleMessage(info):\n"
			+ "    return [struct.pack('i', 42), struct.pack('f', 1.5), 'hello', b'\\x01\\x02']\n");

		SevEventScriptModule module = Load(script.Path);
		try
		{
			byte[] data = Encoding.UTF8.GetBytes("ignored");

			bool ok = module.TryExecute(data, out Def.RECV_EVENT_OUTPUT_RESULT_SINGLE[] results, out string reason);

			Assert.True(ok, reason);
			Assert.Equal(4, results.Length);
			Assert.Equal("count", ReadName(results[0]));
			Assert.Equal(42, BitConverter.ToInt32(results[0].uOutPutValue, 0));
			Assert.Equal("rate", ReadName(results[1]));
			Assert.Equal(1.5f, BitConverter.ToSingle(results[1].uOutPutValue, 0));
			Assert.Equal("label", ReadName(results[2]));
			Assert.Equal("hello", Encoding.UTF8.GetString(results[2].uOutPutValue).TrimEnd('\0'));
			Assert.Equal(0, results[2].nValueLen);
			Assert.Equal("raw", ReadName(results[3]));
			Assert.Equal(2, results[3].nValueLen);
			Assert.Equal(new byte[] { 1, 2 }, results[3].uOutPutValue.Take(2).ToArray());
		}
		finally
		{
			module.Dispose();
		}
	}

	[Fact]
	public void Script_OutputCountMismatch_Rejected()
	{
		PreparePython();
		using TempScript script = TempScript.Create(
			"recv_count_mismatch",
			"def getOutputParam():\n"
			+ "    return {'a': 'int'}\n"
			+ "def handleMessage(info):\n"
			+ "    return []\n");

		SevEventScriptModule module = Load(script.Path);
		try
		{
			bool ok = module.TryExecute(new byte[] { 1 }, out _, out string reason);

			Assert.False(ok);
			Assert.Contains("不一致", reason);
			Assert.Contains("0xE0000018", reason);
		}
		finally
		{
			module.Dispose();
		}
	}

	[Fact]
	public void Script_UnknownOutputType_LoadFails()
	{
		PreparePython();
		using TempScript script = TempScript.Create(
			"recv_bad_type",
			"def getOutputParam():\n"
			+ "    return {'a': 'double'}\n"
			+ "def handleMessage(info):\n"
			+ "    return []\n");

		string error;
		SevEventScriptModule module = SevEventScriptHost.Load(script.Path, SevEventScriptDirection.Receive, out error);

		Assert.Null(module);
		Assert.Contains("中止解析", error);
	}

	[Fact]
	public void Script_MissingHandleMessage_LoadFails()
	{
		PreparePython();
		using TempScript script = TempScript.Create(
			"recv_no_handle",
			"def getOutputParam():\n"
			+ "    return {'a': 'int'}\n");

		string error;
		SevEventScriptModule module = SevEventScriptHost.Load(script.Path, SevEventScriptDirection.Receive, out error);

		Assert.Null(module);
		Assert.Contains("handleMessage", error);
		Assert.Contains("0xE0000018", error);
	}

	[Fact]
	public void Script_NotLoaded_RejectedByProcessor()
	{
		SevRecvEventProcessor.Context context = new SevRecvEventProcessor.Context
		{
			HandleType = 2,
			EventType = 1
		};

		bool ok = SevRecvEventProcessor.TryProcess(context, Array.Empty<Def.RECV_EVENT_INPUT_TEXT_RULE>(),
			Array.Empty<Def.RECV_EVENT_OUTPUT_TEXT_RULE>(), Array.Empty<Def.RECV_EVENT_INPUT_BYTES_RULE>(),
			new byte[] { 1 }, 1, out _, out string reason);

		Assert.False(ok);
		Assert.Contains("未加载脚本", reason);
	}

	[Fact]
	public void Script_ProcessorUsesLoadedScript()
	{
		PreparePython();
		using TempScript script = TempScript.Create(
			"recv_processor",
			"def getOutputParam():\n"
			+ "    return {'value': 'int'}\n"
			+ "def handleMessage(info):\n"
			+ "    return [info]\n");
		SevEventScriptModule module = Load(script.Path);
		try
		{
			SevRecvEventProcessor.Context context = new SevRecvEventProcessor.Context
			{
				HandleType = 2,
				EventType = 1,
				ScriptPath = script.Path,
				Script = module
			};
			byte[] data = BitConverter.GetBytes(7);

			bool ok = SevRecvEventProcessor.TryProcess(context, Array.Empty<Def.RECV_EVENT_INPUT_TEXT_RULE>(),
				Array.Empty<Def.RECV_EVENT_OUTPUT_TEXT_RULE>(), Array.Empty<Def.RECV_EVENT_INPUT_BYTES_RULE>(),
				data, data.Length, out Def.RECV_EVENT_OUTPUT_RESULT_SINGLE[] results, out string reason);

			Assert.True(ok, reason);
			Assert.Single(results);
			Assert.Equal(7, BitConverter.ToInt32(results[0].uOutPutValue, 0));
		}
		finally
		{
			module.Dispose();
		}
	}

	[Fact]
	public void SendScript_SetScriptPath_FillsInputRules()
	{
		// 原厂 CSendEventNode::SetSendEventSrciptPath@0x1800324c0 编译脚本后取 getInputParam，
		// 由 GetOutputParam@0x180032cc0 解析并写输入规则表；界面经 GW_GetSendEventInputRule 读到。
		PreparePython();
		using TempScript script = TempScript.Create(
			"send_rule_fill",
			"def getInputParam():\n"
			+ "    return {'first': 'int', 'second': 'string'}\n"
			+ "def handleMessage(values):\n"
			+ "    return b''\n");

		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(false, "127.0.0.1", 0);
		uint eventId = 0;
		Assert.Equal(0, runtime.AddSendEvent("event", ref eventId));
		try
		{
			Assert.Equal(0, runtime.SetNormalParam(eventId, BuildParamList(GatewaySdkDefine.SrciptPath, script.Path)));

			IntPtr buffer = Marshal.AllocHGlobal(Marshal.SizeOf<Def.SEND_EVENT_INPUT_RULE>() * 4);
			try
			{
				int realNum = 0;
				int code = runtime.GetSendEventInputRule(eventId, buffer, 4, ref realNum);

				Assert.Equal(0, code);
				Assert.Equal(2, realNum);
				Def.SEND_EVENT_INPUT_RULE first = Marshal.PtrToStructure<Def.SEND_EVENT_INPUT_RULE>(buffer);
				Def.SEND_EVENT_INPUT_RULE second = Marshal.PtrToStructure<Def.SEND_EVENT_INPUT_RULE>(
					new IntPtr(buffer.ToInt64() + Marshal.SizeOf<Def.SEND_EVENT_INPUT_RULE>()));
				Assert.Equal("first", ReadFixed(first.strParamName));
				Assert.Equal(Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT, first.eFieldType);
				Assert.Equal("second", ReadFixed(second.strParamName));
				Assert.Equal(Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING, second.eFieldType);
			}
			finally
			{
				Marshal.FreeHGlobal(buffer);
			}
		}
		finally
		{
			runtime.DeleteSendEvent(eventId);
			runtime.DeInit();
		}
	}

	[Fact]
	public void SendScript_NameTooLong_LoadFailsWithOriginalCode()
	{
		PreparePython();
		string longName = new string('a', 128);
		using TempScript script = TempScript.Create(
			"send_name_too_long",
			"def getInputParam():\n"
			+ "    return {'" + longName + "': 'int'}\n"
			+ "def handleMessage(values):\n"
			+ "    return b''\n");

		string error;
		SevEventScriptModule module = SevEventScriptHost.Load(script.Path, SevEventScriptDirection.Send, out error);

		Assert.Null(module);
		Assert.Contains("0xE0000001", error);
	}

	[Fact]
	public void SendScript_UnknownType_LoadFailsWithOriginalCode()
	{
		PreparePython();
		using TempScript script = TempScript.Create(
			"send_bad_type",
			"def getInputParam():\n"
			+ "    return {'a': 'double'}\n"
			+ "def handleMessage(values):\n"
			+ "    return b''\n");

		string error;
		SevEventScriptModule module = SevEventScriptHost.Load(script.Path, SevEventScriptDirection.Send, out error);

		Assert.Null(module);
		Assert.Contains("0xE0000018", error);
	}

	[Fact]
	public void SendScript_MissingGetInputParam_LoadFails()
	{
		PreparePython();
		using TempScript script = TempScript.Create(
			"send_no_declare",
			"def getOutputParam():\n"
			+ "    return {'a': 'int'}\n"
			+ "def handleMessage(values):\n"
			+ "    return b''\n");

		string error;
		SevEventScriptModule module = SevEventScriptHost.Load(script.Path, SevEventScriptDirection.Send, out error);

		Assert.Null(module);
		Assert.Contains("getInputParam", error);
	}

	[Fact]
	public void SendScript_HandleMessage_ReceivesTypedValuesAndReturnsBytes()
	{
		// 发送脚本执行（原厂 CSendEventNode::HandleOutputByPython@0x180033a30）：
		// 入参按 getInputParam 声明类型构造，handleMessage(list) 返回字节后交设备写。
		PreparePython();
		using TempScript script = TempScript.Create(
			"send_execute",
			"import struct\n"
			+ "def getInputParam():\n"
			+ "    return {'count': 'int', 'raw': 'byte'}\n"
			+ "def handleMessage(values):\n"
			+ "    return struct.pack('i', values[0]) + values[1]\n");

		SevEventScriptModule module = SevEventScriptHost.Load(script.Path, SevEventScriptDirection.Send, out string error);
		Assert.True(module != null, error);
		try
		{
			List<SevSendValue> values = new List<SevSendValue>
			{
				new SevSendValue { Name = "count", Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT, Length = 4, Value = BitConverter.GetBytes(7) },
				new SevSendValue { Name = "raw", Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE, Length = 2, Value = new byte[] { 0xAA, 0xBB } }
			};

			bool ok = module.TryExecuteSend(values, out byte[] payload, out string reason);

			Assert.True(ok, reason);
			Assert.Equal(BitConverter.GetBytes(7).Concat(new byte[] { 0xAA, 0xBB }), payload);
		}
		finally
		{
			module.Dispose();
		}
	}

	[Fact]
	public void SendScript_ValueCountMismatch_Rejected()
	{
		PreparePython();
		using TempScript script = TempScript.Create(
			"send_count_mismatch",
			"def getInputParam():\n"
			+ "    return {'a': 'int'}\n"
			+ "def handleMessage(values):\n"
			+ "    return b''\n");

		SevEventScriptModule module = SevEventScriptHost.Load(script.Path, SevEventScriptDirection.Send, out string error);
		Assert.True(module != null, error);
		try
		{
			bool ok = module.TryExecuteSend(new List<SevSendValue>(), out _, out string reason);

			Assert.False(ok);
			Assert.Contains("0xE0000018", reason);
		}
		finally
		{
			module.Dispose();
		}
	}

	[Fact]
	public void RecvScript_EndToEnd_FiresCallback()
	{
		// 整链：事件参数（模块/地址/HandleType/脚本路径）→ 收到数据 → 脚本执行 → 回调上报。
		// 对应原厂 CRecvEventMgr::DoRecvDataWork@0x18002a850 的 模块/地址 匹配 + FUN_18002f260 + ReportRecvEventResult。
		PreparePython();
		using TempScript script = TempScript.Create(
			"recv_end_to_end",
			"def getOutputParam():\n"
			+ "    return {'value': 'int'}\n"
			+ "def handleMessage(info):\n"
			+ "    return [info]\n");

		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(false, "127.0.0.1", 0);
		uint eventId = 0;
		Assert.Equal(0, runtime.AddRecvEvent("event", ref eventId));
		int receivedCount = 0;
		string receivedName = null;
		int receivedValue = 0;
		delegateRecvEventCallBack callback = (id, pName, pType, nNum, pData, userData) =>
		{
			receivedCount = nNum;
			Def.RECV_EVENT_OUTPUT_RESULT_SINGLE item =
				Marshal.PtrToStructure<Def.RECV_EVENT_OUTPUT_RESULT_SINGLE>(pData);
			receivedName = ReadFixed(item.byParamName);
			receivedValue = BitConverter.ToInt32(item.uOutPutValue, 0);
		};
		try
		{
			Assert.Equal(0, runtime.SetNormalParam(eventId, BuildParamList("SelectDeviceID", "1")));
			Assert.Equal(0, runtime.SetNormalParam(eventId, BuildParamList("SelectAddressID", "2")));
			Assert.Equal(0, runtime.SetNormalParam(eventId, BuildParamList("HandleType", "2")));
			Assert.Equal(0, runtime.SetNormalParam(eventId, BuildParamList(GatewaySdkDefine.SrciptPath, script.Path)));
			Assert.Equal(0, runtime.SetRecvEventCallback(callback, IntPtr.Zero));

			byte[] data = BitConverter.GetBytes(7);
			runtime.FireRecvEvents(1, 2, data, data.Length);

			Assert.Equal(1, receivedCount);
			Assert.Equal("value", receivedName);
			Assert.Equal(7, receivedValue);
		}
		finally
		{
			runtime.SetRecvEventCallback(null, IntPtr.Zero);
			runtime.DeleteRecvEvent(eventId);
			runtime.DeInit();
		}
	}

	[Fact]
	public void Script_SetScriptPath_FillsOutputRules()
	{
		PreparePython();
		using TempScript script = TempScript.Create(
			"recv_rule_fill",
			"def getOutputParam():\n"
			+ "    return {'first': 'int', 'second': 'string'}\n"
			+ "def handleMessage(info):\n"
			+ "    return [info, info]\n");

		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(false, "127.0.0.1", 0);
		uint eventId = 0;
		Assert.Equal(0, runtime.AddRecvEvent("event", ref eventId));
		try
		{
			Assert.Equal(0, runtime.SetNormalParam(eventId, BuildParamList(GatewaySdkDefine.SrciptPath, script.Path)));

			IntPtr buffer = Marshal.AllocHGlobal(Marshal.SizeOf<Def.RECV_EVENT_OUTPUT_TEXT_RULE>() * 4);
			try
			{
				int realNum = 0;
				int code = runtime.GetRecvEventOutputRule(eventId, buffer, 4, ref realNum);

				Assert.Equal(0, code);
				Assert.Equal(2, realNum);
				Def.RECV_EVENT_OUTPUT_TEXT_RULE first =
					Marshal.PtrToStructure<Def.RECV_EVENT_OUTPUT_TEXT_RULE>(buffer);
				Def.RECV_EVENT_OUTPUT_TEXT_RULE second =
					Marshal.PtrToStructure<Def.RECV_EVENT_OUTPUT_TEXT_RULE>(
						new IntPtr(buffer.ToInt64() + Marshal.SizeOf<Def.RECV_EVENT_OUTPUT_TEXT_RULE>()));
				Assert.Equal("first", ReadFixed(first.byParamName));
				Assert.Equal(Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT, first.eFieldType);
				Assert.Equal("second", ReadFixed(second.byParamName));
				Assert.Equal(Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING, second.eFieldType);
			}
			finally
			{
				Marshal.FreeHGlobal(buffer);
			}
		}
		finally
		{
			runtime.DeleteRecvEvent(eventId);
			runtime.DeInit();
		}
	}

	private static SevEventScriptModule Load(string path)
	{
		string error;
		SevEventScriptModule module = SevEventScriptHost.Load(path, SevEventScriptDirection.Receive, out error);
		Assert.True(module != null, error);
		return module;
	}

	private static void PreparePython()
	{
		string pythonDll = ResolvePythonDll();
		if (pythonDll == null)
		{
			Assert.Fail("未找到 CPython 运行时：请部署 libs/python/runtime（python3*.dll + Lib + DLLs），"
				+ "或设置环境变量 " + PythonDllVariable + " 指向 python3*.dll。");
		}
		Environment.SetEnvironmentVariable(PythonDllVariable, pythonDll);
		Assert.True(SevEventScriptHost.IsAvailable, SevEventScriptHost.InitError);
	}

	private static string ResolvePythonDll()
	{
		string explicitPath = Environment.GetEnvironmentVariable(PythonDllVariable);
		if (!string.IsNullOrEmpty(explicitPath) && File.Exists(explicitPath))
		{
			return explicitPath;
		}

		List<string> directories = new List<string>
		{
			Path.Combine(AppContext.BaseDirectory, "python")
		};
		DirectoryInfo directory = new DirectoryInfo(AppContext.BaseDirectory);
		while (directory != null)
		{
			directories.Add(Path.Combine(directory.FullName, "libs", "python", "runtime"));
			directory = directory.Parent;
		}

		foreach (string candidate in directories)
		{
			if (!Directory.Exists(candidate))
			{
				continue;
			}
			string found = Directory.GetFiles(candidate, "python3*.dll")
				.Where(path => Path.GetFileNameWithoutExtension(path).Length > 7)
				.OrderByDescending(path => path, StringComparer.OrdinalIgnoreCase)
				.FirstOrDefault();
			if (found != null)
			{
				return found;
			}
		}
		return null;
	}

	private static IntPtr BuildParamList(string name, string value)
	{
		Def.PARAM_VALUE_INFO_LIST list = new Def.PARAM_VALUE_INFO_LIST
		{
			nParamNum = 1,
			stModuleParam = new Def.GW_PF_PARAM_VALUE_INFO[128]
		};
		list.stModuleParam[0].strParamName = Fixed(name, 128);
		list.stModuleParam[0].strParamValue = Fixed(value, 512);
		IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf(list));
		Marshal.StructureToPtr(list, ptr, false);
		return ptr;
	}

	private static byte[] Fixed(string value, int length)
	{
		byte[] target = new byte[length];
		byte[] bytes = Encoding.UTF8.GetBytes(value ?? string.Empty);
		Array.Copy(bytes, target, Math.Min(bytes.Length, length - 1));
		return target;
	}

	private static string ReadName(Def.RECV_EVENT_OUTPUT_RESULT_SINGLE result)
	{
		return ReadFixed(result.byParamName);
	}

	private static string ReadFixed(byte[] value)
	{
		return Encoding.UTF8.GetString(value ?? Array.Empty<byte>()).TrimEnd('\0');
	}

	/// <summary>临时脚本文件；用于让 <c>Load</c> 走真实的「读文件 + 编译模块」路径。</summary>
	private sealed class TempScript : IDisposable
	{
		private TempScript(string path)
		{
			Path = path;
		}

		internal string Path { get; }

		internal static TempScript Create(string name, string content)
		{
			string directory = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "SevRecvEventScriptTests", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(directory);
			string path = System.IO.Path.Combine(directory, name + ".py");
			File.WriteAllText(path, content, new UTF8Encoding(false));
			return new TempScript(path);
		}

		public void Dispose()
		{
			try
			{
				string directory = System.IO.Path.GetDirectoryName(Path);
				if (directory != null && Directory.Exists(directory))
				{
					Directory.Delete(directory, true);
				}
			}
			catch (IOException)
			{
				// 临时目录清理失败不影响用例结论。
			}
		}
	}
}
