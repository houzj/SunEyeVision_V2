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
		diagnostics = string.Empty;
		string code = BuildSource(script, inputs, outputs);
		string key = code;
		if (Cache.TryGetValue(key, out Type cached))
		{
			return cached;
		}

		SyntaxTree tree = CSharpSyntaxTree.ParseText(code, new CSharpParseOptions(LanguageVersion.Latest));
		IReadOnlyList<MetadataReference> references = ResolveReferences();
		CSharpCompilation compilation = CSharpCompilation.Create(
			"SunEyeVision.Script." + Math.Abs(key.GetHashCode()).ToString("X8", CultureInfo.InvariantCulture),
			new[] { tree },
			references,
			new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true));

		using MemoryStream stream = new MemoryStream();
		Microsoft.CodeAnalysis.Emit.EmitResult result = compilation.Emit(stream);
		if (!result.Success)
		{
			diagnostics = string.Join(Environment.NewLine, result.Diagnostics
				.Where(d => d.Severity == DiagnosticSeverity.Error)
				.Select(d => $"Line:{d.Location.GetLineSpan().StartLinePosition.Line + 1} -- Error:{d.GetMessage(CultureInfo.InvariantCulture)}"));
			throw new InvalidOperationException("脚本预编译失败：" + Environment.NewLine + diagnostics);
		}

		stream.Position = 0;
		Assembly assembly = Assembly.Load(stream.ToArray());
		Type type = assembly.GetType("UserScript", throwOnError: true);
		Cache[key] = type;
		return type;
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
		StringBuilder builder = new StringBuilder();
		builder.AppendLine("using System;");
		builder.AppendLine("using System.Collections.Generic;");
		builder.AppendLine("using System.Text;");
		builder.AppendLine("using SunEyeVision.Tool.ShellModule;");
		builder.AppendLine("using SunEyeVision.Tool.ShellModule.Scripting;");
		builder.AppendLine();
		builder.AppendLine(script);
		builder.AppendLine();
		builder.AppendLine("public partial class UserScript");
		builder.AppendLine("{");
		foreach (ShellScriptIoRow row in inputs)
		{
			builder.AppendLine(PropertyCode(row, isInput: true));
		}
		foreach (ShellScriptIoRow row in outputs)
		{
			builder.AppendLine(PropertyCode(row, isInput: false));
		}
		builder.AppendLine("}");
		return builder.ToString();
	}

	private static string PropertyCode(ShellScriptIoRow row, bool isInput)
	{
		string type = ClrTypeOf(row.ValueType, row.Name);
		if (isInput)
		{
			return $"    public {type} {row.Name} {{ get {{ return ShellScriptVariableBridge.Get<{type}>(\"{row.Name}\"); }} }}";
		}
		return $"    public {type} {row.Name} {{ set {{ ShellScriptVariableBridge.Set(\"{row.Name}\", value); }} }}";
	}

	private static string ClrTypeOf(string valueType, string varName)
	{
		switch ((valueType ?? string.Empty).ToLowerInvariant())
		{
			case "int": return "int";
			case "int[]": return "int[]";
			case "float": return "float";
			case "float[]": return "float[]";
			case "string": return "string";
			case "string[]": return "string[]";
			case "byte": return "byte[]";
			// 原厂脚本侧图像类型是 Script.Methods.ImageData（Buffer/Width/Height/PixelFormat），
			// 不是平台渲染用的 Apps.Data.ImageData；两者在桥里互转。
			case "image": return "SunEyeVision.Tool.ShellModule.Scripting.ImageData";
			// 原厂 GenerateUserPropertyCs（Script.Support.decompiled.cs:734-790）的类型映射：
			// roibox 是标量，其余 ROI 全是数组；pointset 属性是 byte[]（点集块）。
			case "roibox": return "RoiboxData";
			case "roibox[]": return "RoiboxData[]";
			case "annulus": return "AnnulusData[]";
			case "polygon": return "PolygonData[]";
			case "point": return "PointData[]";
			case "line": return "LineData[]";
			case "fixture": return "FixtureData[]";
			case "rect": return "RectData[]";
			case "ellipse": return "EllipseData[]";
			case "pointset": return "byte[]";
			default:
				throw new NotSupportedException(
					$"脚本变量 {varName} 的类型 {valueType} 暂未接入模块脚本宿主（当前支持 int/int[]/float/float[]/string/string[]/byte）。");
		}
	}

	private static IReadOnlyList<MetadataReference> ResolveReferences()
	{
		List<MetadataReference> references = new List<MetadataReference>();
		string trusted = AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string;
		if (!string.IsNullOrEmpty(trusted))
		{
			foreach (string path in trusted.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
			{
				references.Add(MetadataReference.CreateFromFile(path));
			}
		}
		foreach (Assembly assembly in new[] { typeof(ShellScriptVariableBridge).Assembly, typeof(SunEyeVision.Data.ImageData).Assembly })
		{
			string location = assembly.Location;
			if (string.IsNullOrEmpty(location))
			{
				continue;
			}
			if (references.Any(r => string.Equals((r as PortableExecutableReference)?.FilePath, location, StringComparison.OrdinalIgnoreCase)))
			{
				continue;
			}
			references.Add(MetadataReference.CreateFromFile(location));
		}
		return references;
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
