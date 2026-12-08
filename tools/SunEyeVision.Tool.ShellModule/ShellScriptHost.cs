using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace SunEyeVision.Tool.ShellModule;

/// <summary>
/// 模块级 C# 脚本宿主（原厂 Script.Support + ScriptComponent 的编译/执行语义）。
///
/// 原厂取证（2026-12-08，Script.Support.decompiled.cs）：
///   :65  new CSharpCodeProvider()；:146 CompilerParameters；:182 CompileAssemblyFromSource(source, property, AssemblyMsg)
///   :1201 AssemblyManager 按源码哈希缓存编译结果；脚本约定 partial class UserScript : ScriptMethods, IProcessMethods，
///   入口 Init() / bool Process()；变量通过生成的属性访问（GenerateUserPropertyCs:663-680）。
/// .NET 10 已无 CodeDom 编译器，这里用 Roslyn 复现同样的编译-加载-调用语义（同一份源码拼接与属性生成规则）。
/// </summary>
internal static class ShellScriptHost
{
	private static readonly ConcurrentDictionary<string, Type> Cache = new ConcurrentDictionary<string, Type>(StringComparer.Ordinal);

	internal static bool IsAvailable
	{
		get
		{
			try
			{
				return Type.GetType("Microsoft.CodeAnalysis.CSharp.CSharpCompilation, Microsoft.CodeAnalysis.CSharp", throwOnError: false) != null;
			}
			catch (Exception)
			{
				return false;
			}
		}
	}

	internal static Type Compile(string script, IReadOnlyList<ShellScriptIoRow> inputs, IReadOnlyList<ShellScriptIoRow> outputs, out string diagnostics)
	{
		return Compile(script, inputs, outputs, null, out diagnostics);
	}

	internal static Type Compile(
		string script,
		IReadOnlyList<ShellScriptIoRow> inputs,
		IReadOnlyList<ShellScriptIoRow> outputs,
		IReadOnlyList<string> extraReferences,
		out string diagnostics)
	{
		diagnostics = string.Empty;
		string code = BuildSource(script, inputs, outputs);
		// 引用清单参与编译：原厂把列表直接写进 CompilerParameters.ReferencedAssemblies
		//（Script.Support.decompiled.cs:165），因此缓存键必须带上引用名，否则换了引用仍复用旧程序集。
		string key = BuildCacheKey(code, extraReferences);
		if (Cache.TryGetValue(key, out Type cached))
		{
			// 原厂预编译结果首行固定为「时间 : Compile complete -- N Errors, M Warnings」
			//（UserGlobalScriptSupport.decompiled.cs:326），参数页 IsCompileResultOK 按该行判定。
			diagnostics = BuildCompileComplete(0, 0);
			return cached;
		}

		SyntaxTree tree = CSharpSyntaxTree.ParseText(code, new CSharpParseOptions(LanguageVersion.Latest));
		List<string> unresolved = new List<string>();
		IReadOnlyList<MetadataReference> references = ResolveReferences(extraReferences, unresolved);
		CSharpCompilation compilation = CSharpCompilation.Create(
			"SunEyeVision.Script." + Math.Abs(key.GetHashCode()).ToString("X8", CultureInfo.InvariantCulture),
			new[] { tree },
			references,
			new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true));

		using MemoryStream stream = new MemoryStream();
		Microsoft.CodeAnalysis.Emit.EmitResult result = compilation.Emit(stream);
		List<string> warningLines = result.Diagnostics
			.Where(d => d.Severity == DiagnosticSeverity.Warning)
			.Select(d => $"Line:{d.Location.GetLineSpan().StartLinePosition.Line + 1} -- Warnings:{d.GetMessage(CultureInfo.InvariantCulture)}")
			.ToList();
		if (!result.Success)
		{
			List<string> errorLines = result.Diagnostics
				.Where(d => d.Severity == DiagnosticSeverity.Error)
				.Select(d => $"Line:{d.Location.GetLineSpan().StartLinePosition.Line + 1} -- Error:{d.GetMessage(CultureInfo.InvariantCulture)}")
				.ToList();
			List<string> detail = new List<string>();
			detail.AddRange(unresolved.Select(name => "引用程序集未找到：" + name));
			detail.AddRange(errorLines);
			diagnostics = BuildCompileComplete(errorLines.Count, warningLines.Count)
				+ Environment.NewLine + string.Join(Environment.NewLine, detail);
			throw new InvalidOperationException("脚本预编译失败：" + Environment.NewLine + diagnostics);
		}

		diagnostics = BuildCompileComplete(0, warningLines.Count);
		List<string> successDetail = new List<string>();
		successDetail.AddRange(unresolved.Select(name => "引用程序集未找到：" + name));
		successDetail.AddRange(warningLines);
		if (successDetail.Count > 0)
		{
			diagnostics += Environment.NewLine + string.Join(Environment.NewLine, successDetail);
		}
		stream.Position = 0;
		Assembly assembly = Assembly.Load(stream.ToArray());
		Type type = assembly.GetType("UserScript", throwOnError: true);
		Cache[key] = type;
		return type;
	}

	/// <summary>
	/// 预编译结果首行（原厂 <c>UserGlobalScriptSupport.GetErrorInfo</c>，
	/// <c>VM.GlobalScript.Support/UserGlobalScriptSupport.decompiled.cs:326</c>）：
	/// <c>{时间} : Compile complete -- {错误数} Errors, {警告数} Warnings</c>。
	/// </summary>
	private static string BuildCompileComplete(int errors, int warnings)
	{
		return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff", CultureInfo.InvariantCulture)
			+ " : Compile complete -- "
			+ errors.ToString(CultureInfo.InvariantCulture) + " Errors, "
			+ warnings.ToString(CultureInfo.InvariantCulture) + " Warnings ";
	}

	internal static void Execute(Type scriptType, ShellScriptVariableBridge bridge, SunEyeVision.Tool.ShellModule.Scripting.ShellScriptRuntimeServices services = null)
	{
		object instance = Activator.CreateInstance(scriptType);
		if (instance is SunEyeVision.Tool.ShellModule.Scripting.ScriptMethods methods)
		{
			methods.ConfigureServices(services);
		}
		ShellScriptVariableBridge.Current = bridge;
		try
		{
			scriptType.GetMethod("Init", BindingFlags.Public | BindingFlags.Instance)?.Invoke(instance, null);
			MethodInfo process = scriptType.GetMethod("Process", BindingFlags.Public | BindingFlags.Instance)
				?? throw new InvalidOperationException("脚本缺少入口方法 Process()，无法执行");
			object result;
			try
			{
				result = process.Invoke(instance, null);
			}
			catch (TargetInvocationException ex) when (ex.InnerException != null)
			{
				// 反射调用会把脚本内的业务异常包一层，这里还原成原始异常，保持报错语义与调用栈。
				System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
				throw;
			}
			if (result is bool ok && !ok)
			{
				throw new InvalidOperationException("脚本 Process() 返回 false，本次执行判定为失败");
			}
		}
		finally
		{
			ShellScriptVariableBridge.Current = null;
		}
	}

	private static string BuildSource(string script, IReadOnlyList<ShellScriptIoRow> inputs, IReadOnlyList<ShellScriptIoRow> outputs)
	{
		ValidateRowNames(inputs);
		ValidateRowNames(outputs);
		StringBuilder builder = new StringBuilder();
		builder.AppendLine("using System;");
		builder.AppendLine("using System.Collections.Generic;");
		builder.AppendLine("using System.Text;");
		builder.AppendLine("using SunEyeVision.Tool.ShellModule;");
		builder.AppendLine("using SunEyeVision.Tool.ShellModule.Scripting;");
		builder.AppendLine();
		builder.AppendLine(script);
		builder.AppendLine();
		// 属性代码由 Core 生成：与参数页「导出工程」写出的 UserProperty.cs
		// 是同一份生成器，避免两处类型映射漂移（原厂同为 GenerateUserPropertyCs 单实例）。
		builder.Append(SunEyeVision.Core.SevScriptPropertyCode.PartialClass(
			Rows(inputs),
			Rows(outputs)));
		return builder.ToString();
	}

	/// <summary>
	/// 变量名必须是 C# 标识符（原厂 ShellHepler.IsValidIdentifier 同一规则）：生成的是同名属性，
	/// 非法名会让 Roslyn 报 CS 错误且难以定位，这里在编译前给出可读异常。
	/// </summary>
	private static void ValidateRowNames(IReadOnlyList<ShellScriptIoRow> rows)
	{
		if (rows == null)
		{
			return;
		}
		foreach (ShellScriptIoRow row in rows)
		{
			if (!SunEyeVision.Core.SevScriptIdentifier.IsValid(row.Name))
			{
				throw new InvalidOperationException(
					$"脚本变量名不是合法标识符：{row.Name}（类型 {row.ValueType}）；"
					+ "变量名须以字母或下划线开头，只含字母、数字、下划线，且不能是 C# 关键字。");
			}
		}
	}

	private static (string Name, string ValueType)[] Rows(IReadOnlyList<ShellScriptIoRow> rows)
	{
		if (rows == null || rows.Count == 0)
		{
			return Array.Empty<(string, string)>();
		}
		(string Name, string ValueType)[] result = new (string, string)[rows.Count];
		for (int i = 0; i < rows.Count; i++)
		{
			result[i] = (rows[i].Name, rows[i].ValueType);
		}
		return result;
	}

	private static string BuildCacheKey(string code, IReadOnlyList<string> extraReferences)
	{
		if (extraReferences == null || extraReferences.Count == 0)
		{
			return code;
		}
		List<string> names = extraReferences
			.Where(name => !string.IsNullOrWhiteSpace(name))
			.Select(name => name.Trim())
			.ToList();
		return names.Count == 0
			? code
			: code + "\u0001" + string.Join("\u0001", names);
	}

	/// <summary>
	/// 组装编译引用。基线为本进程可信平台程序集 + 本工具与数据程序集；
	/// 用户引用清单（参数 <c>ScriptRefrence</c>）按名解析成文件后追加，
	/// 解析不到的记入 <paramref name="unresolved"/>（由调用方回写 CompileResult，不静默丢弃）。
	/// </summary>
	private static IReadOnlyList<MetadataReference> ResolveReferences(IReadOnlyList<string> extraReferences, List<string> unresolved)
	{
		List<MetadataReference> references = new List<MetadataReference>();
		HashSet<string> paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string trusted = AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string;
		string[] trustedPaths = string.IsNullOrEmpty(trusted)
			? Array.Empty<string>()
			: trusted.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);
		foreach (string path in trustedPaths)
		{
			AddReference(references, paths, path);
		}
		foreach (Assembly assembly in new[] { typeof(ShellScriptVariableBridge).Assembly, typeof(SunEyeVision.Data.ImageData).Assembly })
		{
			AddReference(references, paths, assembly.Location);
		}
		if (extraReferences == null)
		{
			return references;
		}
		foreach (string raw in extraReferences)
		{
			if (string.IsNullOrWhiteSpace(raw))
			{
				continue;
			}
			string name = raw.Trim();
			string resolved = FindReferencePath(name, trustedPaths);
			if (resolved == null)
			{
				unresolved.Add(name);
				continue;
			}
			AddReference(references, paths, resolved);
		}
		return references;
	}

	private static bool AddReference(List<MetadataReference> references, HashSet<string> paths, string path)
	{
		if (string.IsNullOrEmpty(path) || !File.Exists(path))
		{
			return false;
		}
		if (!paths.Add(path))
		{
			return true;
		}
		try
		{
			references.Add(MetadataReference.CreateFromFile(path));
			return true;
		}
		catch (Exception ex) when (ex is BadImageFormatException || ex is IOException)
		{
			// 原生 dll / 损坏文件不能作为编译引用：按未解析处理，由调用方回写 CompileResult。
			paths.Remove(path);
			return false;
		}
	}

	/// <summary>
	/// 引用名 → 程序集文件。候选顺序：绝对/相对文件、应用目录、本程序集目录、核心库目录、
	/// 已加载程序集名、可信平台程序集清单文件名（原厂按 <c>/lib:</c> 目录 + 名称解析）。
	/// </summary>
	private static string FindReferencePath(string name, string[] trustedPaths)
	{
		if (Path.IsPathRooted(name) && File.Exists(name))
		{
			return name;
		}
		string fileName = Path.GetFileName(name);
		if (fileName.Length == 0)
		{
			return null;
		}
		List<string> directories = new List<string>
		{
			AppContext.BaseDirectory,
			SunEyeVision.Core.SevScriptReferencePaths.Directory,
			Path.GetDirectoryName(typeof(ShellScriptHost).Assembly.Location),
			Path.GetDirectoryName(typeof(object).Assembly.Location)
		};
		// 桌面框架（System.Windows.Forms 等）与核心库同级不同框架目录：原厂脚本默认清单含
		// System.Windows.Forms.dll（ShellRun.xaml.cs:570），按运行库版本找同版本桌面框架目录。
		string coreDirectory = Path.GetDirectoryName(typeof(object).Assembly.Location);
		if (!string.IsNullOrEmpty(coreDirectory))
		{
			string sharedDirectory = Path.GetDirectoryName(coreDirectory);
			string version = Path.GetFileName(coreDirectory);
			if (!string.IsNullOrEmpty(sharedDirectory) && !string.IsNullOrEmpty(version))
			{
				string desktopDirectory = Path.Combine(sharedDirectory, "Microsoft.WindowsDesktop.App", version);
				if (System.IO.Directory.Exists(desktopDirectory))
				{
					directories.Add(desktopDirectory);
				}
			}
		}
		foreach (string directory in directories)
		{
			if (string.IsNullOrEmpty(directory))
			{
				continue;
			}
			string candidate = Path.Combine(directory, fileName);
			if (File.Exists(candidate))
			{
				return candidate;
			}
		}
		foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
		{
			if (!string.Equals(assembly.GetName().Name + ".dll", fileName, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			string location = assembly.Location;
			if (!string.IsNullOrEmpty(location) && File.Exists(location))
			{
				return location;
			}
		}
		foreach (string path in trustedPaths)
		{
			if (string.Equals(Path.GetFileName(path), fileName, StringComparison.OrdinalIgnoreCase) && File.Exists(path))
			{
				return path;
			}
		}
		return null;
	}
}

/// <summary>
/// 脚本与模块端口之间的变量桥：脚本属性与方法（<see cref="SunEyeVision.Tool.ShellModule.Scripting.ScriptMethods"/>）
/// 的读写都落到本模块的输入/输出端口。
/// </summary>
public class ShellScriptVariableBridge
{
	[ThreadStatic]
	private static ShellScriptVariableBridge _current;

	public static ShellScriptVariableBridge Current
	{
		get => _current;
		set => _current = value;
	}

	private readonly Func<string, object> _readInput;
	private readonly Action<string, object> _writeOutput;

	public ShellScriptVariableBridge(Func<string, object> readInput, Action<string, object> writeOutput)
	{
		_readInput = readInput;
		_writeOutput = writeOutput;
	}

	/// <summary>按变量名读端口值（脚本方法式 API 用）。</summary>
	public static object Read(string name)
	{
		ShellScriptVariableBridge bridge = Current ?? throw new InvalidOperationException("脚本变量桥未初始化");
		return bridge._readInput(name);
	}

	/// <summary>按变量名写端口值（脚本方法式 API 用）。</summary>
	public static void Write(string name, object value)
	{
		ShellScriptVariableBridge bridge = Current ?? throw new InvalidOperationException("脚本变量桥未初始化");
		bridge._writeOutput(name, value);
	}

	public static T Get<T>(string name)
	{
		ShellScriptVariableBridge bridge = Current ?? throw new InvalidOperationException("脚本变量桥未初始化");
		object value = bridge._readInput(name);
		if (value is null)
		{
			return default;
		}
		if (value is T typed)
		{
			return typed;
		}
		// 属性式脚本的 image 变量：端口承载是平台 ImageData，脚本侧类型是 Scripting.ImageData。
		if (typeof(T) == typeof(SunEyeVision.Tool.ShellModule.Scripting.ImageData)
			&& value is SunEyeVision.Data.ImageData image)
		{
			return (T)(object)SunEyeVision.Tool.ShellModule.Scripting.ImageData.From(image);
		}
		// 数组端口读出来是 object[]（ShellModuleModule 逐元素打包），脚本侧声明类型是 int[]/string[] 等：
		// 按元素类型转换，避免「值类型 Object[] 与声明类型 Int32[] 不一致」把数组变量判死。
		if (value is Array array && typeof(T).IsArray && value is not byte[])
		{
			Type elementType = typeof(T).GetElementType();
			if (elementType != null)
			{
				Array converted = Array.CreateInstance(elementType, array.Length);
				for (int i = 0; i < array.Length; i++)
				{
					object item = array.GetValue(i);
					converted.SetValue(
						item is null ? null : Convert.ChangeType(item, elementType, CultureInfo.InvariantCulture),
						i);
				}
				return (T)(object)converted;
			}
		}
		throw new InvalidOperationException(
			$"脚本变量 {name} 的值类型 {value.GetType().Name} 与脚本声明类型 {typeof(T).Name} 不一致");
	}

	public static void Set(string name, object value)
	{
		ShellScriptVariableBridge bridge = Current ?? throw new InvalidOperationException("脚本变量桥未初始化");
		if (value is SunEyeVision.Tool.ShellModule.Scripting.ImageData image)
		{
			bridge._writeOutput(name, image.ToPortValue());
			return;
		}
		bridge._writeOutput(name, value);
	}
}
