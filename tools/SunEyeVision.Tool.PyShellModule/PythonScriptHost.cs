using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Python.Runtime;

namespace SunEyeVision.Tool.PyShellModule;

/// <summary>
/// Python 脚本解释器宿主（原厂 Logic/PyShellModule 进程内 CPython 的等价实现）。
///
/// 原厂 PyShellModule.dll 用 CPython C API（Py_CompileStringExFlags / Py_BuildValue）在进程内执行脚本，
/// 解释器位于 ModuleProxy/x64（python37.dll + Lib + DLLs）。本产品用 pythonnet 在进程内嵌 CPython，
/// 执行入口与变量契约保持一致：
///
///     Process(data) -&gt; int    // 0 成功，其它值失败
///     data[0..3] = 输入句柄 / 输出句柄 / 模块句柄 / 模块 ID
///     data[4..7] = 模块输入变量 / 输出变量 / 全局变量 / 局部变量元数据
///
/// 解释器按以下顺序定位，找不到时给出明确错误，不做静默降级：
///   1) 环境变量 SUNEYEVISION_PYTHON_DLL
///   2) 应用目录 python\python3*.dll
///   3) 应用目录 ModuleProxy\x64\python3*.dll
///   4) 应用目录根 python3*.dll
/// </summary>
internal static class PythonScriptHost
{
	private const string PythonDllEnvironmentVariable = "SUNEYEVISION_PYTHON_DLL";

	private static readonly object SyncRoot = new object();

	private static readonly Regex PythonDllPattern = new Regex(@"^python3\d+$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

	private static bool _initialized;

	private static string _initError;

	private static string _pythonDll;

	private static readonly HashSet<string> SearchPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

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
	/// 执行脚本：编译脚本正文、调用 Process(data)、回传输出变量，返回脚本返回值。
	/// 脚本语法错误与运行异常向上抛出（带 Python traceback），不吞异常。
	/// </summary>
	internal static int Execute(
		string script,
		string moduleDirectory,
		int moduleId,
		PyIoHandle inHandle,
		PyIoHandle outHandle,
		PyIoHandle moduleHandle,
		IReadOnlyList<ShellScriptIoRow> inputRows,
		IReadOnlyList<ShellScriptIoRow> outputRows)
	{
		EnsureInitialized();
		if (_initError != null)
		{
			throw new InvalidOperationException(_initError);
		}

		using (Py.GIL())
		{
			EnsureSearchPath(moduleDirectory);

			using PyModule scope = Py.CreateScope("sev_pyshell_" + moduleId.ToString());
			using PyDict inputMeta = BuildVarMeta(inputRows);
			using PyDict outputMeta = BuildVarMeta(outputRows);
			using PyDict globalMeta = new PyDict();
			using PyDict localMeta = new PyDict();
			using PyList data = new PyList();
			using (PyObject inHandleObject = inHandle.ToPython())
			using (PyObject outHandleObject = outHandle.ToPython())
			using (PyObject moduleHandleObject = moduleHandle.ToPython())
			using (PyObject moduleIdObject = moduleId.ToPython())
			{
				data.Append(inHandleObject);
				data.Append(outHandleObject);
				data.Append(moduleHandleObject);
				data.Append(moduleIdObject);
			}
			data.Append(inputMeta);
			data.Append(outputMeta);
			data.Append(globalMeta);
			data.Append(localMeta);

			scope.Exec(script);

			if (!scope.HasAttr("Process"))
			{
				throw new InvalidOperationException("Python 脚本必须定义 Process(data) 入口方法");
			}

			using PyObject process = scope.GetAttr("Process");
			if (!process.IsCallable())
			{
				throw new InvalidOperationException("Python 脚本的 Process 不是可调用方法");
			}

			try
			{
				using PyObject result = process.Invoke(data);
				return result.As<int>();
			}
			finally
			{
				// 原厂在 IoHelper 析构时回传输出变量；宿主显式触发，避免依赖 Python 垃圾回收时机。
				using PyObject ioHelper = Py.Import("ioHelper");
				using PyObject flushed = ioHelper.InvokeMethod("flush_all");
			}
		}
	}

	/// <summary>
	/// 参数页预编译（原厂 Python 控件「预编译」按钮：写 <c>ShellContent</c> 后轮询 <c>CompileResult</c> 3×100ms，
	/// <c>PyShellModuleControl/Apps.XmlParser.ParamTab/ButtonSelecter_PyShell.cs:386-428</c>）。
	/// 只做语法检查（<c>builtins.compile</c>），不执行脚本；结果首行按原厂格式
	/// <c>时间 : Compile complete -- N Errors, M Warnings</c>。
	/// </summary>
	internal static bool TryCompile(string script, out string diagnostics)
	{
		EnsureInitialized();
		if (_initError != null)
		{
			diagnostics = BuildCompileResult(1, _initError);
			return false;
		}
		using (Py.GIL())
		{
			try
			{
				using PyObject builtins = Py.Import("builtins");
				using PyObject compile = builtins.GetAttr("compile");
				using PyObject source = (script ?? string.Empty).ToPython();
				using PyObject filename = "<shell>".ToPython();
				using PyObject mode = "exec".ToPython();
				using PyObject result = compile.Invoke(source, filename, mode);
				diagnostics = BuildCompileResult(0, null);
				return true;
			}
			catch (PythonException ex)
			{
				diagnostics = BuildCompileResult(1, ex.Message);
				return false;
			}
			catch (Exception ex)
			{
				diagnostics = BuildCompileResult(1, ex.Message);
				return false;
			}
		}
	}

	/// <summary>原厂编译结果首行（<c>UserGlobalScriptSupport.decompiled.cs:326</c>），明细追加在下一行。</summary>
	private static string BuildCompileResult(int errors, string detail)
	{
		string header = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff", System.Globalization.CultureInfo.InvariantCulture)
			+ " : Compile complete -- "
			+ errors.ToString(System.Globalization.CultureInfo.InvariantCulture)
			+ " Errors, 0 Warnings ";
		return string.IsNullOrWhiteSpace(detail) ? header : header + Environment.NewLine + detail;
	}

	/// <summary>把脚本资产目录加入 sys.path（只加一次），并关闭 pyc 落盘。</summary>
	private static void EnsureSearchPath(string moduleDirectory)
	{
		if (!SearchPaths.Add(moduleDirectory))
		{
			return;
		}
		using PyObject sys = Py.Import("sys");
		using (PyObject noBytecode = true.ToPython())
		{
			sys.SetAttr("dont_write_bytecode", noBytecode);
		}
		using PyObject path = sys.GetAttr("path");
		PyList paths = path.As<PyList>();
		using (PyObject directory = moduleDirectory.ToPython())
		{
			paths.Insert(0, directory);
		}
	}

	/// <summary>按原厂约定构造变量元数据：{"%name%": {"type": 类型, "value": 子字段名列表}}。</summary>
	private static PyDict BuildVarMeta(IReadOnlyList<ShellScriptIoRow> rows)
	{
		PyDict meta = new PyDict();
		foreach (ShellScriptIoRow row in rows)
		{
			using PyDict info = new PyDict();
			using (PyObject typeObject = row.ValueType.ToPython())
			using (PyObject valueObject = string.Join("\r", row.Leaves ?? new string[0]).ToPython())
			{
				info.SetItem("type", typeObject);
				info.SetItem("value", valueObject);
			}
			using (PyObject nameObject = ("%" + row.Name + "%").ToPython())
			{
				meta.SetItem(nameObject, info);
			}
		}
		return meta;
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
				if (PythonDllPattern.IsMatch(Path.GetFileNameWithoutExtension(file)))
				{
					return file;
				}
			}
		}

		throw new FileNotFoundException("未找到 Python 运行时（查找目录：" + string.Join("; ", searched) + "）");
	}
}
