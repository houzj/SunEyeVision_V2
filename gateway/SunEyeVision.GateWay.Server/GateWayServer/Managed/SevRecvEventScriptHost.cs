using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Python.Runtime;
using Def = SunEyeVision.GateWay.Server.GatewaySdkDefine;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 接收事件脚本宿主。逐项对照原厂 <c>GateWayFrame.dll</c>（sha256 <c>317e638d…</c>）的内嵌 CPython 3.7 链路：
/// <list type="bullet">
/// <item><c>CRecvEventNode::SetRecvEventSrciptPath@0x18002e390</c>：脚本路径设置时读文件正文，
/// 以「文件名去 .py」为模块名执行（<c>Py_CompileStringExFlags</c> 的 <c>Py_file_input</c> + <c>PyImport_ExecCodeModule</c>），
/// 随后取 <c>getOutputParam</c>、<c>handleMessage</c> 两个可调用对象；缺失时记录
/// <c>pyModule load is error</c> / <c>could not find function,name:handleMessage</c> 并返回失败。</item>
/// <item><c>CRecvEventNode::GetOutputParam@0x18002edc0</c>：调用 <c>getOutputParam()</c>，结果必须是 <c>dict</c>；
/// 逐键取值：键与值都必须是字符串，键名 UTF-8 长度 &lt; 0x80，值映射
/// <c>int</c>→1、<c>float</c>→2、<c>string</c>→3、<c>byte</c>→4（枚举值见
/// <c>GW_PF_eFIELD_TYPE</c>）；其它类型值在原厂会中止整轮解析。</item>
/// <item><c>FUN_18002f260@0x18002f260</c>：<c>Py_BuildValue("y#", 数据, 长度)</c> 传入原始字节，
/// 调 <c>handleMessage</c>；返回列表长度必须等于输出规则条数，否则返回 <c>0xE0000018</c>；
/// 元素按 <c>"s#"</c> 取字节（长度上限 <c>0x1ff</c>）：类型 1/2 取前 4 字节，
/// 类型 3 拷字节不写长度，类型 4 写长度再拷字节。</item>
/// </list>
/// 原厂脚本模板见 <c>C:\Program Files\VisionMaster4.4.0\Applications\ModuleProxy\x64\RecvEventTest.py</c>。
/// 解释器按以下顺序定位，找不到时给出明确错误，不做静默降级：
///   1) 环境变量 <c>SUNEYEVISION_PYTHON_DLL</c>
///   2) 应用目录 <c>python\python3*.dll</c>
///   3) 应用目录 <c>ModuleProxy\x64\python3*.dll</c>
///   4) 应用目录根 <c>python3*.dll</c>
/// </summary>
internal static class SevRecvEventScriptHost
{
	private const string PythonDllEnvironmentVariable = "SUNEYEVISION_PYTHON_DLL";

	/// <summary>原厂 <c>FUN_18002f260</c> 的单个输出值长度上限（<c>0x1ff</c>）。</summary>
	internal const int MaxValueLength = 0x1ff;

	/// <summary>原厂 <c>GetOutputParam</c> 只接受长度 &lt; 0x80 的输出参数名。</summary>
	internal const int MaxNameLength = 0x7f;

	/// <summary>解释器与脚本模块共用锁（原厂用命名互斥体 <c>VM_Python_Mutex</c> 串行化 GIL 之外的调用）。</summary>
	internal static readonly object SyncRoot = new object();

	private static bool _initialized;

	private static string _initError;

	private static string _pythonDll;

	/// <summary>解释器是否可用（加载不到运行时返回 false，不抛异常）。</summary>
	internal static bool IsAvailable
	{
		get
		{
			EnsureInitialized();
			return _initError == null;
		}
	}

	/// <summary>不可用时的原因。</summary>
	internal static string InitError
	{
		get
		{
			EnsureInitialized();
			return _initError;
		}
	}

	/// <summary>实际使用的解释器路径。</summary>
	internal static string PythonDll
	{
		get
		{
			EnsureInitialized();
			return _pythonDll;
		}
	}

	/// <summary>
	/// 加载脚本：读正文、按原厂方式执行模块、解析输出参数并取 <c>handleMessage</c>。
	/// 失败返回 <c>null</c> 并给出原因，不抛异常（调用方按原厂打日志、保留空规则）。
	/// </summary>
	internal static SevRecvEventScriptModule Load(string scriptPath, out string error)
	{
		error = null;
		EnsureInitialized();
		if (_initError != null)
		{
			error = _initError;
			return null;
		}
		if (string.IsNullOrWhiteSpace(scriptPath))
		{
			// 原厂 FUN_18002f260 在路径为空/模块未加载时返回 0xE00000FF。
			error = "脚本路径为空（原厂错误码 0xE00000FF）";
			return null;
		}
		if (!File.Exists(scriptPath))
		{
			error = "脚本文件不存在：" + scriptPath;
			return null;
		}

		string source;
		try
		{
			source = File.ReadAllText(scriptPath, Encoding.UTF8);
		}
		catch (Exception ex)
		{
			error = "读取脚本失败：" + ex.Message;
			return null;
		}

		string moduleName = Path.GetFileNameWithoutExtension(scriptPath);
		lock (SyncRoot)
		{
			try
			{
				using (Py.GIL())
				{
					PyModule scope = Py.CreateScope(moduleName);
					PyObject handleMessage = null;
					try
					{
						scope.Exec(source);
						if (!scope.HasAttr("getOutputParam"))
						{
							throw new InvalidOperationException("脚本未定义 getOutputParam（原厂错误码 0xE0000018）");
						}
						using (PyObject getOutputParam = scope.GetAttr("getOutputParam"))
						{
							if (!getOutputParam.IsCallable())
							{
								throw new InvalidOperationException("脚本的 getOutputParam 不可调用");
							}
							using PyObject declared = getOutputParam.Invoke();
							List<SevRecvEventScriptOutput> outputs = ReadOutputParam(declared);
							if (!scope.HasAttr("handleMessage"))
							{
								throw new InvalidOperationException("脚本未定义 handleMessage（原厂错误码 0xE0000018）");
							}
							handleMessage = scope.GetAttr("handleMessage");
							if (!handleMessage.IsCallable())
							{
								handleMessage.Dispose();
								handleMessage = null;
								throw new InvalidOperationException("脚本的 handleMessage 不可调用");
							}
							return new SevRecvEventScriptModule(scriptPath, scope, handleMessage, outputs);
						}
					}
					catch
					{
						handleMessage?.Dispose();
						scope.Dispose();
						throw;
					}
				}
			}
			catch (Exception ex)
			{
				error = "加载脚本失败（" + scriptPath + "）：" + ex.Message;
				return null;
			}
		}
	}

	/// <summary>
	/// 原厂 <c>CRecvEventNode::GetOutputParam</c> 的解析口径：
	/// 非字符串键/值跳过；空键、键名长度 &gt;= 0x80 跳过；
	/// 空值或未知类型值中止整轮解析（原厂从循环里直接跳出口）。
	/// </summary>
	private static List<SevRecvEventScriptOutput> ReadOutputParam(PyObject value)
	{
		if (value == null || value.IsNone())
		{
			throw new InvalidOperationException("getOutputParam 未返回字典（原厂 get dict is error）");
		}
		using (PyType valueType = value.GetPythonType())
		{
			if (valueType.Name != "dict")
			{
				throw new InvalidOperationException("getOutputParam 返回值不是字典（原厂 get dict is error）");
			}
		}

		List<SevRecvEventScriptOutput> outputs = new List<SevRecvEventScriptOutput>();
		using (PyDict declared = value.As<PyDict>())
		using (PyObject keysObject = declared.Keys())
		using (PyList keys = keysObject.As<PyList>())
		{
			int count = (int)keys.Length();
			for (int i = 0; i < count; i++)
			{
				using PyObject key = keys[i];
				if (!PyString.IsStringType(key))
				{
					continue;
				}
				string name = key.As<string>();
				if (string.IsNullOrEmpty(name))
				{
					continue;
				}
				if (Encoding.UTF8.GetByteCount(name) >= MaxNameLength + 1)
				{
					continue;
				}
				using PyObject item = declared.GetItem(name);
				if (item == null || item.IsNone() || !PyString.IsStringType(item))
				{
					continue;
				}
				string typeName = item.As<string>();
				if (string.IsNullOrEmpty(typeName))
				{
					throw new InvalidOperationException("getOutputParam 的 [" + name + "] 类型为空，原厂在此中止解析");
				}
				Def.GW_PF_eFIELD_TYPE fieldType;
				switch (typeName)
				{
					case "int":
						fieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT;
						break;
					case "float":
						fieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT;
						break;
					case "string":
						fieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING;
						break;
					case "byte":
						fieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE;
						break;
					default:
						// 原厂：值不是四种类型之一时直接跳出遍历，已写名字但未递增计数。
						throw new InvalidOperationException(
							"getOutputParam 的 [" + name + "] 类型为 " + typeName
							+ "，原厂只接受 int/float/string/byte 并在遇到其它类型时中止解析");
				}
				outputs.Add(new SevRecvEventScriptOutput(name, fieldType));
			}
		}
		return outputs;
	}

	private static void EnsureInitialized()
	{
		if (_initialized)
		{
			return;
		}
		lock (SyncRoot)
		{
			if (_initialized)
			{
				return;
			}
			try
			{
				if (PythonEngine.IsInitialized)
				{
					// 同进程内 PyShell 模块可能已经初始化解释器（原厂同样是单解释器 + VM_Python_Mutex 互斥）。
					_pythonDll = Runtime.PythonDLL;
				}
				else
				{
					_pythonDll = ResolvePythonDll();
					string pythonHome = Path.GetDirectoryName(_pythonDll);
					Runtime.PythonDLL = _pythonDll;
					// 随包运行时是「dll + Lib + DLLs」平铺目录，需显式指定家目录与搜索路径，
					// 否则标准库只能靠系统安装位置的注册表信息才能找到。
					PythonEngine.PythonHome = pythonHome;
					string libraryDirectory = Path.Combine(pythonHome, "Lib");
					if (Directory.Exists(libraryDirectory))
					{
						PythonEngine.PythonPath = string.Join(
							Path.PathSeparator.ToString(),
							pythonHome,
							libraryDirectory,
							Path.Combine(pythonHome, "DLLs"),
							Path.Combine(libraryDirectory, "site-packages"));
					}
					PythonEngine.Initialize();
					PythonEngine.BeginAllowThreads();
				}
			}
			catch (Exception ex)
			{
				_initError = "Python 运行时不可用：" + ex.Message
					+ Environment.NewLine + "请把 CPython 运行时（python3*.dll + Lib + DLLs）放到应用目录 python\\ 下，"
					+ "或用环境变量 " + PythonDllEnvironmentVariable + " 指定 python3*.dll 的完整路径。";
			}
			finally
			{
				_initialized = true;
			}
		}
	}

	private static string ResolvePythonDll()
	{
		string explicitPath = Environment.GetEnvironmentVariable(PythonDllEnvironmentVariable);
		if (!string.IsNullOrWhiteSpace(explicitPath))
		{
			if (!File.Exists(explicitPath))
			{
				throw new FileNotFoundException(PythonDllEnvironmentVariable + " 指向的文件不存在：" + explicitPath);
			}
			return explicitPath;
		}

		string baseDirectory = AppContext.BaseDirectory;
		string[] directories =
		{
			Path.Combine(baseDirectory, "python"),
			Path.Combine(baseDirectory, "ModuleProxy", "x64"),
			baseDirectory
		};

		List<string> searched = new List<string>();
		foreach (string directory in directories)
		{
			searched.Add(directory);
			if (!Directory.Exists(directory))
			{
				continue;
			}
			foreach (string file in Directory.GetFiles(directory, "python3*.dll").OrderByDescending(Path.GetFileName, StringComparer.OrdinalIgnoreCase))
			{
				if (IsPythonDll(Path.GetFileNameWithoutExtension(file)))
				{
					return file;
				}
			}
		}

		throw new FileNotFoundException("未找到 Python 运行时（查找目录：" + string.Join("; ", searched) + "）");
	}

	private static bool IsPythonDll(string name)
	{
		if (string.IsNullOrEmpty(name) || !name.StartsWith("python3", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		for (int i = "python3".Length; i < name.Length; i++)
		{
			if (!char.IsDigit(name[i]))
			{
				return false;
			}
		}
		return name.Length > "python3".Length;
	}
}

/// <summary>脚本声明的单个输出参数（名字 + 原厂类型枚举）。</summary>
internal sealed class SevRecvEventScriptOutput
{
	internal SevRecvEventScriptOutput(string name, Def.GW_PF_eFIELD_TYPE type)
	{
		Name = name;
		Type = type;
	}

	internal string Name { get; }

	internal Def.GW_PF_eFIELD_TYPE Type { get; }
}

/// <summary>
/// 已加载的接收事件脚本模块。持有脚本作用域与 <c>handleMessage</c>，等价于原厂节点在设置脚本路径时
/// 常驻的 <c>+0x3f8</c>（handleMessage）与 <c>+1000</c>（pyModule）引用。
/// </summary>
internal sealed class SevRecvEventScriptModule : IDisposable
{
	private readonly PyObject _scope;

	private readonly PyObject _handleMessage;

	private readonly List<SevRecvEventScriptOutput> _outputs;

	private bool _disposed;

	internal SevRecvEventScriptModule(string scriptPath, PyObject scope, PyObject handleMessage,
		List<SevRecvEventScriptOutput> outputs)
	{
		ScriptPath = scriptPath;
		_scope = scope;
		_handleMessage = handleMessage;
		_outputs = outputs;
	}

	internal string ScriptPath { get; }

	internal IReadOnlyList<SevRecvEventScriptOutput> Outputs => _outputs;

	/// <summary>
	/// 原厂 <c>FUN_18002f260</c>：把原始接收字节交给 <c>handleMessage</c>，按输出规则逐项取列表元素。
	/// 返回 <c>false</c> 表示本次不产生回调（脚本异常、返回结构不符或输出个数不一致）。
	/// </summary>
	internal bool TryExecute(byte[] data, out Def.RECV_EVENT_OUTPUT_RESULT_SINGLE[] results, out string reason)
	{
		results = null;
		reason = null;
		if (_disposed)
		{
			reason = "脚本模块已释放";
			return false;
		}
		if (data == null || data.Length == 0)
		{
			// 原厂 FUN_18002f260 在数据为空时返回 0xE0000001。
			reason = "脚本型接收事件的数据为空（原厂错误码 0xE0000001）";
			return false;
		}
		if (!PythonEngine.IsInitialized)
		{
			reason = "Python 运行时未初始化";
			return false;
		}

		lock (SevRecvEventScriptHost.SyncRoot)
		{
			using (Py.GIL())
			{
				try
				{
					// 原厂 Py_BuildValue("y#", data, len)：脚本收到的是 bytes。
					// pythonnet 对 byte[] 直接 ToPython 会得到 CLR 数组包装（Python 侧类型不是 bytes），
					// 必须经 builtins.bytes(...) 转成真正的 bytes，与脚本模板 RecvEventTest.py 的 info 类型一致。
					using PyObject argument = CreateBytesArgument(data);
					using PyObject returned = _handleMessage.Invoke(argument);
					if (returned == null || returned.IsNone())
					{
						reason = "脚本 handleMessage 未返回值（原厂错误码 0xE0000018）";
						return false;
					}
					using (PyType returnedType = returned.GetPythonType())
					{
						if (returnedType.Name != "list")
						{
							reason = "脚本 handleMessage 返回值不是列表（原厂错误码 0xE0000018）";
							return false;
						}
					}
					using PyList list = returned.As<PyList>();
					int count = (int)list.Length();
					if (count != _outputs.Count)
					{
						reason = "脚本返回 " + count + " 项，与 getOutputParam 声明的 " + _outputs.Count
							+ " 项不一致（原厂错误码 0xE0000018）";
						return false;
					}
					Def.RECV_EVENT_OUTPUT_RESULT_SINGLE[] items = new Def.RECV_EVENT_OUTPUT_RESULT_SINGLE[count];
					for (int i = 0; i < count; i++)
					{
						using PyObject element = list[i];
						byte[] raw = ReadElementBytes(element, _outputs[i].Name);
						if (raw.Length > SevRecvEventScriptHost.MaxValueLength)
						{
							// 原厂 local_70[0] 上限 0x1ff，超出部分截断。
							Array.Resize(ref raw, SevRecvEventScriptHost.MaxValueLength);
						}
						items[i] = BuildResult(_outputs[i], raw, out string itemError);
						if (itemError != null)
						{
							reason = itemError;
							return false;
						}
					}
					results = items;
					return true;
				}
				catch (Exception ex)
				{
					reason = "脚本执行失败：" + ex.Message;
					return false;
				}
			}
		}
	}

	/// <summary>把托管字节数组转成 Python <c>bytes</c>（原厂 <c>Py_BuildValue("y#", …)</c>）。</summary>
	private static PyObject CreateBytesArgument(byte[] data)
	{
		using PyObject managed = data.ToPython();
		using PyObject builtins = Py.Import("builtins");
		using PyObject bytesConstructor = builtins.GetAttr("bytes");
		return bytesConstructor.Invoke(managed);
	}

	/// <summary>原厂 <c>PyArg_Parse(item, "s#", …)</c>：接受字符串（UTF-8）与 bytes（原样）。</summary>
	private static byte[] ReadElementBytes(PyObject element, string name)
	{
		if (element == null || element.IsNone())
		{
			throw new InvalidOperationException("输出 [" + name + "] 的值为空");
		}
		using (PyType type = element.GetPythonType())
		{
			string typeName = type.Name;
			if (typeName == "bytes" || typeName == "bytearray")
			{
				return element.As<byte[]>();
			}
			if (PyString.IsStringType(element))
			{
				return Encoding.UTF8.GetBytes(element.As<string>());
			}
		}
		throw new InvalidOperationException("输出 [" + name + "] 的值不是字符串或字节串（原厂 PyArg_Parse \"s#\" 失败）");
	}

	private static Def.RECV_EVENT_OUTPUT_RESULT_SINGLE BuildResult(SevRecvEventScriptOutput output,
		byte[] raw, out string error)
	{
		error = null;
		Def.RECV_EVENT_OUTPUT_RESULT_SINGLE item = default;
		item.byParamName = SevGatewayRuntime.FixedBytes(output.Name, 128);
		item.eFieldType = output.Type;
		item.uOutPutValue = new byte[512];
		item.byReserve = new byte[64];

		if (output.Type == Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT
			|| output.Type == Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT)
		{
			// 原厂类型 1/2：直接把脚本给的前 4 字节写进输出值。
			if (raw.Length < 4)
			{
				error = "输出 [" + output.Name + "] 的脚本返回值不足 4 字节（" + raw.Length + "），无法按"
					+ (output.Type == Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT ? "整数" : "浮点") + "读取";
				return item;
			}
			Array.Copy(raw, item.uOutPutValue, 4);
			item.nValueLen = 0;
			return item;
		}

		if (output.Type == Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING)
		{
			// 原厂类型 3：拷字节、不写长度（读取方按 NUL 结尾）。
			int copy = Math.Min(raw.Length, item.uOutPutValue.Length - 1);
			Array.Copy(raw, item.uOutPutValue, copy);
			item.nValueLen = 0;
			return item;
		}

		// 原厂类型 4：写长度再拷字节。
		int byteCopy = Math.Min(raw.Length, item.uOutPutValue.Length);
		Array.Copy(raw, item.uOutPutValue, byteCopy);
		item.nValueLen = byteCopy;
		return item;
	}

	public void Dispose()
	{
		if (PythonEngine.IsInitialized)
		{
			try
			{
				// 与执行共用宿主锁：原厂设置脚本路径与接收数据在同一节点临界区内，
				// 避免「执行线程仍在使用 handleMessage 时被重新加载释放」。
				lock (SevRecvEventScriptHost.SyncRoot)
				{
					if (_disposed)
					{
						return;
					}
					_disposed = true;
					using (Py.GIL())
					{
						_handleMessage?.Dispose();
						_scope?.Dispose();
					}
				}
			}
			catch (Exception ex)
			{
				// 释放失败不改变业务结论，但要留痕（不静默吞掉）。
				SunEyeVision.GateWay.CommonLib.LogHelper.objLog?.Error("[网关托管] 释放接收事件脚本失败：" + ex.Message);
			}
			return;
		}
		_disposed = true;
	}
}
