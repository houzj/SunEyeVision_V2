using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Python.Runtime;

namespace SunEyeVision.Tool.DataScripting;

/// <summary>
/// 数据分析/数据组装两个模块共用的进程内 CPython 宿主。
///
/// 原厂证据：
///   · 两个原生模块都静态导入 <c>python37.dll</c>，且只使用 C API 子集：
///     DataAnalysisModule.dll 导入 Py_BuildValue / PyObject_CallObject / PyObject_GetAttrString /
///     PyDict_Keys / PyDict_GetItem / PyLong_AsLong / PyFloat_AsDouble / PyUnicode_AsUTF8 /
///     Py_CompileStringExFlags / PyImport_ExecCodeModule / PyGILState_Ensure（REA inspect_pe_imports）；
///     DataAssembleModule.dll 导入 Py_BuildValue / PyObject_Str / PyObject_CallObject /
///     PyArg_Parse / Py_CompileStringExFlags / PyImport_ExecCodeModule；
///   · 脚本入口名（原生字符串表）：DataAnalysisModule.dll 的 <c>getOutputParam</c> / <c>handleMessage</c>
///     （文件偏移 0x18e40 / 0x18b48 附近），DataAssembleModule.dll 的 <c>packMessage</c>（0x13bc8）；
///   · 原厂用命名互斥体 <c>VM_Python_Mutex</c> 串行化脚本调用（DataAnalysisModule.dll 字符串表）。
///
/// 本仓已有的同形态宿主：
///   · tools/SunEyeVision.Tool.PyShellModule/PythonScriptHost.cs:236-320（进程内 pythonnet 初始化）；
///   · gateway/SunEyeVision.SunEyeVision.GateWay.Server/.../SevEventScriptHost.cs:280-388（同款解释器定位）。
/// 本文件只做「解释器定位 + 脚本模块装载」，不新造运行时；两个模块分别按原厂入口名调用脚本函数。
/// 解释器按以下顺序定位，找不到时给出明确错误，不做静默降级：
///   1) 环境变量 SUNEYEVISION_PYTHON_DLL
///   2) 应用目录 python\python3*.dll
///   3) 应用目录 ModuleProxy\x64\python3*.dll
///   4) 应用目录根 python3*.dll
/// </summary>
internal static class PythonDataScriptHost
{
	private const string PythonDllEnvironmentVariable = "SUNEYEVISION_PYTHON_DLL";

	private static readonly object SyncRoot = new object();

	private static bool _initialized;

	private static string _initError;

	private static string _pythonDll;

	private static int _scopeCounter;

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

	/// <summary>
	/// 解析脚本路径：绝对路径直接使用；相对路径先按当前目录、再按模块声明目录、最后按应用目录解析。
	/// 任一处都不存在时抛 <see cref="FileNotFoundException"/>，并把查找过的位置写进消息。
	/// </summary>
	internal static string ResolveScriptPath(string scriptPath, string moduleDirectory)
	{
		if (string.IsNullOrWhiteSpace(scriptPath))
		{
			throw new InvalidOperationException("脚本解析未配置脚本路径（参数 PyScriptPath 为空）");
		}
		string candidate = scriptPath.Trim().Trim('"');
		List<string> searched = new List<string>();
		if (Path.IsPathRooted(candidate))
		{
			searched.Add(candidate);
			if (File.Exists(candidate))
			{
				return Path.GetFullPath(candidate);
			}
		}
		else
		{
			searched.Add(Path.GetFullPath(candidate));
			if (File.Exists(candidate))
			{
				return Path.GetFullPath(candidate);
			}
			if (!string.IsNullOrWhiteSpace(moduleDirectory))
			{
				string byModule = Path.Combine(moduleDirectory, candidate);
				searched.Add(byModule);
				if (File.Exists(byModule))
				{
					return Path.GetFullPath(byModule);
				}
			}
			string byBase = Path.Combine(AppContext.BaseDirectory, candidate);
			searched.Add(byBase);
			if (File.Exists(byBase))
			{
				return Path.GetFullPath(byBase);
			}
		}
		throw new FileNotFoundException(
			"脚本文件不存在：" + candidate + Environment.NewLine + "已查找：" + string.Join("; ", searched));
	}

	/// <summary>
	/// 装载脚本并按原厂方式执行模块顶层（<c>Py_CompileStringExFlags</c> + <c>PyImport_ExecCodeModule</c>），
	/// 在同一个 GIL 临界区内把作用域交给调用方取入口函数。脚本读取失败/语法错误/解释器缺失都抛异常。
	/// </summary>
	internal static T Execute<T>(string scriptPath, string moduleDirectory, Func<PyModule, T> body)
	{
		if (body == null)
		{
			throw new ArgumentNullException(nameof(body));
		}
		string path = ResolveScriptPath(scriptPath, moduleDirectory);
		EnsureInitialized();
		if (_initError != null)
		{
			throw new InvalidOperationException(_initError);
		}
		string source;
		try
		{
			source = File.ReadAllText(path, Encoding.UTF8);
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException("读取脚本失败（" + path + "）：" + ex.Message, ex);
		}
		string moduleName = "sev_data_script_" + Path.GetFileNameWithoutExtension(path) + "_"
			+ System.Threading.Interlocked.Increment(ref _scopeCounter).ToString(System.Globalization.CultureInfo.InvariantCulture);
		lock (SyncRoot)
		{
			using (Py.GIL())
			{
				// 原厂字符串表 sys.path.append(r'%s')：脚本所在目录进入 import 搜索路径。
				EnsureSearchPath(Path.GetDirectoryName(path));
				using PyModule scope = Py.CreateScope(moduleName);
				try
				{
					scope.Exec(source);
				}
				catch (PythonException ex)
				{
					throw new InvalidOperationException("脚本编译/执行失败（" + path + "）：" + ex.Message, ex);
				}
				return body(scope);
			}
		}
	}

	/// <summary>取脚本入口函数；不存在/不可调用时抛带入口名的明确异常。</summary>
	internal static PyObject RequireFunction(PyModule scope, string name, string scriptPath)
	{
		if (!scope.HasAttr(name))
		{
			throw new InvalidOperationException("脚本未定义入口函数 " + name + "（" + scriptPath + "，原厂 not find function,name:" + name + "）");
		}
		PyObject function = scope.GetAttr(name);
		if (!function.IsCallable())
		{
			function.Dispose();
			throw new InvalidOperationException("脚本入口 " + name + " 不是可调用函数（" + scriptPath + "）");
		}
		return function;
	}

	private static void EnsureSearchPath(string directory)
	{
		if (string.IsNullOrEmpty(directory) || !SearchPaths.Add(directory))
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
		using (PyObject item = directory.ToPython())
		{
			paths.Insert(0, item);
		}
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
					// 同进程内 PyShell/网关宿主可能已经初始化解释器（原厂同样是单解释器 + VM_Python_Mutex 互斥）。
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
