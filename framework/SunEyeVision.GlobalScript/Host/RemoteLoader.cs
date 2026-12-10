using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.CSharp;
using SunEyeVision.GlobalScript.Methods;

namespace SunEyeVision.GlobalScript.Support;

public class RemoteLoader : MarshalByRefObject
{
	private Type _Type = null;

	private Assembly _objAssembly = null;

	private object _objectClass = null;

	private IScriptMethods _iProcessClass = null;

	private const string OUT_ASSEMBLY_NAME = "GlobalUserScript.dll";

	/// <summary>
	/// 本次编译输出的程序集路径。.NET Core 不能卸载已加载的程序集，固定文件名会让第二次编译
	/// 覆盖失败（实测：The process cannot access the file 'GlobalUserScript.dll'），
	/// 故每次编译输出到带序号的独立文件，旧文件随进程退出回收。
	/// </summary>
	private string _outputAssemblyPath;

	// CodeDom 的编译能力在 .NET 10 不可用（实测 PlatformNotSupportedException），
	// 编译后端改用 Roslyn；输入（源码 + 引用清单）与输出（程序集 + 错误列表）契约不变。

	private string ApplicationPath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase;

	public RemoteLoader(string applicatPath)
	{
		ApplicationPath = applicatPath;
	}

	public RemoteLoader()
	{
	}

	public void LoadAssembly(string assemblyFile, string typeName)
	{
		try
		{
			if (!string.IsNullOrEmpty(assemblyFile) && !string.IsNullOrEmpty(typeName))
			{
				_objAssembly = Assembly.LoadFrom(assemblyFile);
				_Type = _objAssembly.GetType(typeName);
				if (!(_Type == null))
				{
					_objectClass = Activator.CreateInstance(_Type);
				}
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public void Unload()
	{
		_iProcessClass = null;
		_objectClass = null;
		_objAssembly = null;
	}

	public override object InitializeLifetimeService()
	{
		return null;
	}

	public void CreateInstance(string assemblyFile, string typeName, object[] constructArgs)
	{
		if (_Type == null)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(assemblyFile);
			AppDomain.CurrentDomain.Load(fileNameWithoutExtension);
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			Assembly[] array = assemblies;
			foreach (Assembly assembly in array)
			{
				if (!(assembly == null) && Path.GetFileName(assembly.Location).Equals(assemblyFile, StringComparison.CurrentCultureIgnoreCase))
				{
					_objAssembly = assembly;
				}
			}
			if (_objAssembly == null)
			{
				return;
			}
			Type[] types = _objAssembly.GetTypes();
			Type type = null;
			Type[] array2 = types;
			foreach (Type type2 in array2)
			{
				if (!(type2 == null))
				{
					if (type2.FullName == typeName)
					{
						type = type2;
						break;
					}
					if (type2.BaseType != null && type2.BaseType.FullName == typeName)
					{
						type = type2;
						break;
					}
					if (type2.GetInterface(typeName) != null)
					{
						type = type2;
						break;
					}
				}
			}
			if (type == null)
			{
				return;
			}
			_Type = type;
		}
		_objectClass = Activator.CreateInstance(_Type);
	}

	public bool CreateInstanceFromByte(string assemblyFile, string typeName, object[] constructArgs)
	{
		try
		{
			if (_Type == null)
			{
				if (_objAssembly == null)
				{
					byte[] array = null;
					using (FileStream fileStream = new FileStream(assemblyFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
					{
						int num = (int)fileStream.Length;
						array = new byte[num];
						int num2 = fileStream.Read(array, 0, array.Length);
					}
					if (array != null)
					{
						_objAssembly = Assembly.Load(array);
					}
				}
				if (_objAssembly == null)
				{
					return false;
				}
				Type[] types = _objAssembly.GetTypes();
				if (types == null)
				{
					return false;
				}
				Type type = null;
				Type[] array2 = types;
				foreach (Type type2 in array2)
				{
					if (!(type2 == null))
					{
						if (type2.FullName == typeName)
						{
							type = type2;
							break;
						}
						if (type2.BaseType != null && type2.BaseType.FullName == typeName)
						{
							type = type2;
							break;
						}
						if (type2.GetInterface(typeName) != null)
						{
							type = type2;
							break;
						}
					}
				}
				if (type == null)
				{
					return false;
				}
				_Type = type;
			}
			_objectClass = Activator.CreateInstance(_Type);
			return _objectClass != null;
		}
		catch (Exception ex)
		{
			LogHelper.Error("CreateInstance " + ex.ToString());
			return false;
		}
	}

	public bool Compile(string source, ArrayList references, bool compileDebug, out ArrayList ResultInfo, ref DateTime lastDateTime)
	{
		LogHelper.Debug("user compile start");
		ResultInfo = new ArrayList();
		if (references == null)
		{
			ResultInfo.Add(new HikCompileMessage("LanguageCompileExeception", 0, 0, warning: false));
			return false;
		}
		try
		{
			GC.Collect();
			// 引用解析：原厂清单给的是程序集路径或文件名；文件存在按路径，否则按文件名在当前运行里找。
			List<Microsoft.CodeAnalysis.MetadataReference> metadata =
				new List<Microsoft.CodeAnalysis.MetadataReference>();
			HashSet<string> added = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			string selfLocation = typeof(HikCompileMessage).Assembly.Location;
			if (!references.Contains(selfLocation))
			{
				references.Add(selfLocation);
			}
			foreach (object reference in references)
			{
				string value = reference as string;
				string resolved = ResolveReferencePath(value);
				if (resolved != null && added.Add(resolved))
				{
					metadata.Add(Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(resolved));
				}
				else
				{
					LogHelper.Error($"[脚本编译] 引用未解析：{value}");
				}
			}
			LogHelper.Info($"[脚本编译] 清单引用 {metadata.Count} 个：{string.Join(",", references.OfType<string>().Select(Path.GetFileName))}");
			// 补当前运行已加载的 BCL 与平台程序集，保证脚本能 using System / 平台类型。
			foreach (Assembly loaded in AppDomain.CurrentDomain.GetAssemblies())
			{
				if (loaded.IsDynamic || string.IsNullOrEmpty(loaded.Location))
				{
					continue;
				}
				if (added.Add(loaded.Location))
				{
					metadata.Add(Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(loaded.Location));
				}
			}
			string scriptOutputDir = Path.Combine(ApplicationPath, "GlobalUserScript");
			Directory.CreateDirectory(scriptOutputDir);
			// .NET 10 不能卸载已加载程序集，故每次编译输出独立时间戳文件（见 _outputAssemblyPath 注释）。
			// 但历史文件必须回收，否则每次编译都留一个、长期堆积（实测曾累积 272 个在 exe 根目录）。
			// 只清本类自己产生的 "GlobalUserScript_<时间戳>_<线程>.dll"，不碰 GlobalUserScript.dll 或其它文件。
			// 被占用的文件跳过（随进程退出回收），不阻塞本次编译；跳过数写入日志保持可见。
			int recycled = 0;
			int locked = 0;
			foreach (string stale in Directory.GetFiles(scriptOutputDir, "GlobalUserScript_*.dll"))
			{
				try
				{
					File.Delete(stale);
					recycled++;
				}
				catch (IOException)
				{
					locked++;
				}
				catch (UnauthorizedAccessException)
				{
					locked++;
				}
			}
			if (recycled > 0 || locked > 0)
			{
				LogHelper.Info($"[脚本编译] 回收历史输出 {recycled} 个，占用跳过 {locked} 个（随进程退出回收）");
			}
			string outputAssembly = Path.Combine(
				scriptOutputDir,
				"GlobalUserScript_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + "_" +
				Environment.CurrentManagedThreadId + ".dll");
			_outputAssemblyPath = outputAssembly;
			Microsoft.CodeAnalysis.Emit.EmitResult emit;
			using (FileStream peStream = new FileStream(outputAssembly, FileMode.Create, FileAccess.Write))
			{
				LogHelper.Debug("Roslyn compile start");
				Microsoft.CodeAnalysis.CSharp.CSharpCompilation compilation =
					Microsoft.CodeAnalysis.CSharp.CSharpCompilation.Create(
						"GlobalUserScript",
						new[] { Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree.ParseText(source ?? string.Empty) },
						metadata,
						new Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions(
							Microsoft.CodeAnalysis.OutputKind.DynamicallyLinkedLibrary,
							allowUnsafe: true));
				emit = compilation.Emit(peStream);
				LogHelper.Debug("Roslyn compile end");
			}
			if (File.Exists(outputAssembly))
			{
				lastDateTime = new FileInfo(outputAssembly).LastWriteTime;
			}
			else
			{
				lastDateTime = DateTime.Now;
			}
			bool hasError = false;
			foreach (Microsoft.CodeAnalysis.Diagnostic diagnostic in emit.Diagnostics)
			{
				Microsoft.CodeAnalysis.DiagnosticSeverity severity = diagnostic.Severity;
				if (severity == Microsoft.CodeAnalysis.DiagnosticSeverity.Hidden)
				{
					continue;
				}
				bool isWarning = severity != Microsoft.CodeAnalysis.DiagnosticSeverity.Error;
				if (!isWarning)
				{
					hasError = true;
				}
				Microsoft.CodeAnalysis.FileLinePositionSpan span = diagnostic.Location.GetLineSpan();
				ResultInfo.Add(new HikCompileMessage(
					diagnostic.GetMessage(),
					span.StartLinePosition.Line + 1,
					span.StartLinePosition.Character + 1,
					isWarning));
			}
			if (hasError || !emit.Success)
			{
				return false;
			}
			LogHelper.Debug("user compile end");
		}
		catch (Exception ex2)
		{
			ResultInfo.Add(new HikCompileMessage("LanguageCompileExeception，" + ex2.Message, 0, 0, warning: false));
			LogHelper.Error("编译异常信息:" + ex2.ToString());
			_objAssembly = null;
			_objectClass = null;
			return false;
		}
		return true;
	}

	/// <summary>
	/// 解析引用：绝对/相对路径且存在则直接用；否则按文件名在当前目录、模块目录与已加载程序集里找。
	/// 找不到返回 null（该引用被跳过，缺失的类型会在编译诊断里报出来，不静默成功）。
	/// </summary>
	private string ResolveReferencePath(string reference)
	{
		if (string.IsNullOrEmpty(reference))
		{
			return null;
		}
		if (File.Exists(reference))
		{
			return Path.GetFullPath(reference);
		}
		string candidate = Path.Combine(ApplicationPath, reference);
		if (File.Exists(candidate))
		{
			return candidate;
		}
		string fileName = Path.GetFileName(reference);
		foreach (Assembly loaded in AppDomain.CurrentDomain.GetAssemblies())
		{
			if (loaded.IsDynamic || string.IsNullOrEmpty(loaded.Location))
			{
				continue;
			}
			if (string.Equals(Path.GetFileName(loaded.Location), fileName, StringComparison.OrdinalIgnoreCase))
			{
				return loaded.Location;
			}
		}
		return null;
	}

	public bool CreateShellInstance(ref ArrayList ResultInfo)
	{
		if (!CreateInstanceFromByte(ResolveOutputAssemblyPath(), "UserGlobalScript", null))
		{
			return false;
		}
		return CheckClass(out ResultInfo);
	}

	/// <summary>本次编译产物路径；未编译过时退回固定文件名（旧产物/兼容调用）。</summary>
	private string ResolveOutputAssemblyPath()
	{
		return string.IsNullOrEmpty(_outputAssemblyPath)
			? ApplicationPath + OUT_ASSEMBLY_NAME
			: _outputAssemblyPath;
	}

	public bool CreateShellInstance(string source, ArrayList references, bool compileDebug, out ArrayList ResultInfo, ref DateTime lastDateTime, bool isCompile)
	{
		bool flag = false;
		ResultInfo = new ArrayList();
		if (isCompile)
		{
			Assembly exitAssembly = AssemblyManager.GetExitAssembly(source);
			if (exitAssembly != null)
			{
				_objAssembly = exitAssembly;
				flag = CreateShellInstance(ref ResultInfo);
			}
			else
			{
				flag = Compile(source, references, compileDebug, out ResultInfo, ref lastDateTime);
				if (flag)
				{
					flag = CreateShellInstance(ref ResultInfo);
					if (flag)
					{
						AssemblyManager.AddAssembly(source, _objAssembly);
					}
				}
			}
		}
		else
		{
			flag = CreateShellInstance(ref ResultInfo);
		}
		return flag;
	}

	public bool GetIsReLoadAssembly(ref DateTime ldatetime)
	{
		string outputAssembly = ResolveOutputAssemblyPath();
		if (!File.Exists(outputAssembly))
		{
			return false;
		}
		FileInfo fileInfo = new FileInfo(outputAssembly);
		DateTime lastWriteTime = fileInfo.LastWriteTime;
		if (lastWriteTime.Subtract(ldatetime).TotalSeconds > 5.0)
		{
			ldatetime = lastWriteTime;
			return true;
		}
		return false;
	}

	public bool CheckClass(out ArrayList myResut)
	{
		myResut = new ArrayList();
		if (_objectClass == null)
		{
			myResut.Add(new HikCompileMessage("LanguageCompileCreateObjectError UserGlobalScript", 0, 0, warning: false));
			_objAssembly = null;
			return false;
		}
		if (null == _objectClass.GetType().GetMethod("Init"))
		{
			myResut.Add(new HikCompileMessage("LanguageCompileMissFunctionError Init()", 0, 0, warning: false));
			_objAssembly = null;
			_objectClass = null;
			return false;
		}
		if (null == _objectClass.GetType().GetMethod("Process"))
		{
			myResut.Add(new HikCompileMessage("LanguageCompileMissFunctionError Process()", 0, 0, warning: false));
			_objAssembly = null;
			_objectClass = null;
			return false;
		}
		_iProcessClass = (IScriptMethods)_objectClass;
		try
		{
			if (_iProcessClass != null)
			{
				int num = _iProcessClass.Init();
				if (num != 0)
				{
					myResut.Add(new HikCompileMessage("LanguageCompileExecuteError Init()，" + num, 0, 0, warning: false));
					_objAssembly = null;
					_objectClass = null;
					return false;
				}
			}
			else
			{
				_objectClass.GetType().InvokeMember("Init", BindingFlags.InvokeMethod, null, _objectClass, null);
			}
		}
		catch (Exception ex)
		{
			myResut.Add(new HikCompileMessage("LanguageCompileExecuteError Init()，" + ex.Message, 0, 0, warning: false));
			_objAssembly = null;
			_objectClass = null;
			return false;
		}
		return true;
	}

	/// <summary>
	/// 把平台句柄交给脚本侧。原厂经 AppDomain.SetData 跨域传值；
	/// .NET 10 无跨域，改为显式传参（调用方取 PlatformSdkFunction 的当前句柄）。
	/// </summary>
	public void SetObjData(IntPtr sdkHandle)
	{
		PlatformSdkFunction.GetInstance().m_operateHandle = sdkHandle;
	}

	public uint GetScriptContinusExecuteInterval()
	{
		return PlatformSdkFunction.GetInstance().ScriptContinusExecuteInterval;
	}

	public object ExecuteMethod(string methodName, object[] args, ref bool bReturn)
	{
		bReturn = false;
		if (_objectClass == null)
		{
			bReturn = false;
			return null;
		}
		try
		{
			bReturn = true;
			return _objectClass.GetType().InvokeMember(methodName, BindingFlags.InvokeMethod, null, _objectClass, args);
		}
		catch (Exception)
		{
			bReturn = false;
			return null;
		}
	}

	public bool ExecuteProcessMethod(ref int errorCode)
	{
		errorCode = 0;
		if (_objectClass == null || _objAssembly == null)
		{
			errorCode = -536870911;
			return false;
		}
		try
		{
			if (_iProcessClass != null)
			{
				errorCode = _iProcessClass.Process();
			}
			else
			{
				object obj = _objectClass.GetType().InvokeMember("Process", BindingFlags.InvokeMethod, null, _objectClass, null);
				if (obj != null)
				{
					int.TryParse(obj.ToString(), out errorCode);
				}
			}
			if ((long)errorCode != 0)
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			errorCode = -536870657;
			LogHelper.Error("process is exception:" + ex.ToString());
			Debugger.Log(0, null, "process is exception:" + ex.ToString());
			return false;
		}
	}
}
