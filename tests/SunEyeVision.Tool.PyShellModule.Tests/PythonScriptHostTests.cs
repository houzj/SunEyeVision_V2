using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SunEyeVision.Tool.PyShellModule;
using Xunit;

namespace SunEyeVision.Tool.PyShellModule.Tests;

/// <summary>
/// Python 脚本执行链测试。
///
/// 依赖本机 CPython：通过环境变量 <c>SUNEYEVISION_PYTHON_DLL</c> 指向 python3*.dll，
/// 或把运行时放到测试输出目录 python\ 下；两者都没有时跳过执行类用例（能力判定用例仍生效）。
/// </summary>
public class PythonScriptHostTests
{
	private const string PythonDllVariable = "SUNEYEVISION_PYTHON_DLL";

	[Fact]
	public void TryCompile_ValidScript_ReportsZeroErrors()
	{
		if (!TryPreparePython())
		{
			return;
		}

		bool ok = PythonScriptHost.TryCompile("def Process(data):\n    return 0\n", out string diagnostics);

		Assert.True(ok, diagnostics);
		Assert.Contains("Compile complete -- 0 Errors", diagnostics);
	}

	[Fact]
	public void TryCompile_SyntaxError_ReportsOneError()
	{
		if (!TryPreparePython())
		{
			return;
		}

		bool ok = PythonScriptHost.TryCompile("def Process(data)\n    return 0\n", out string diagnostics);

		Assert.False(ok);
		Assert.Contains("Compile complete -- 1 Errors", diagnostics);
		Assert.Contains("line 1", diagnostics);
	}

	[Fact]
	public void Execute_WritesScalarOutput_FromInputVariable()
	{
		if (!TryPreparePython())
		{
			return;
		}

		List<ShellScriptIoRow> inputs = ShellScriptIoTable.Parse("in0:int:\nin1:float:\nin2:string:\n");
		List<ShellScriptIoRow> outputs = ShellScriptIoTable.Parse("out0:int:\nout1:float:\nout2:string:\n");

		Dictionary<string, object> source = new Dictionary<string, object>
		{
			["in0"] = 41,
			["in1"] = 1.5,
			["in2"] = "abc"
		};
		Dictionary<string, object> target = new Dictionary<string, object>(StringComparer.Ordinal);
		PyIoHandle inHandle = CreateHandle(source, null);
		PyIoHandle outHandle = CreateHandle(null, target);

		string script = string.Join(Environment.NewLine, new[]
		{
			"from ioHelper import *",
			"",
			"def Process(data) -> int:",
			"    moduleVar = IoHelper(data, INIT_MODULE_VAR)",
			"    moduleVar.out0 = moduleVar.in0 + 1",
			"    moduleVar.out1 = moduleVar.in1 * 2",
			"    moduleVar.out2 = moduleVar.in2 + '-out'",
			"    return 0"
		});

		int code = PythonScriptHost.Execute(script, AppContext.BaseDirectory, 1, inHandle, outHandle, CreateHandle(null, null), inputs, outputs);

		Assert.Equal(0, code);
		Assert.Equal(42, Convert.ToInt32(target["out0"]));
		Assert.Equal(3.0, Convert.ToDouble(target["out1"]), 3);
		Assert.Equal("abc-out", Convert.ToString(target["out2"]));
	}

	[Fact]
	public void Execute_NonZeroReturn_IsReportedByCaller()
	{
		if (!TryPreparePython())
		{
			return;
		}

		List<ShellScriptIoRow> inputs = ShellScriptIoTable.Parse("in0:int:\n");
		List<ShellScriptIoRow> outputs = ShellScriptIoTable.Parse("out0:int:\n");
		Dictionary<string, object> source = new Dictionary<string, object> { ["in0"] = 1 };
		Dictionary<string, object> target = new Dictionary<string, object>(StringComparer.Ordinal);

		string script = string.Join(Environment.NewLine, new[]
		{
			"def Process(data) -> int:",
			"    return 7"
		});

		int code = PythonScriptHost.Execute(script, AppContext.BaseDirectory, 2,
			CreateHandle(source, null), CreateHandle(null, target), CreateHandle(null, null), inputs, outputs);

		Assert.Equal(7, code);
	}

	[Fact]
	public void Execute_ScriptWithoutProcess_ThrowsExplicitMessage()
	{
		if (!TryPreparePython())
		{
			return;
		}

		InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
			PythonScriptHost.Execute("x = 1", AppContext.BaseDirectory, 3,
				CreateHandle(new Dictionary<string, object>(), null),
				CreateHandle(null, new Dictionary<string, object>()),
				CreateHandle(null, null),
				new List<ShellScriptIoRow>(),
				new List<ShellScriptIoRow>()));

		Assert.Contains("Process", exception.Message);
	}

	private static bool TryPreparePython()
	{
		string pythonDll = ResolvePythonDll();
		if (pythonDll == null)
		{
			Assert.Fail("未找到 CPython 运行时：请部署 libs/python/runtime（python3*.dll + Lib + DLLs），"
				+ "或设置环境变量 " + PythonDllVariable + " 指向 python3*.dll。");
		}
		Environment.SetEnvironmentVariable(PythonDllVariable, pythonDll);
		Assert.True(PythonScriptHost.IsAvailable, PythonScriptHost.InitError);
		return true;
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

	private static PyIoHandle CreateHandle(IDictionary<string, object> source, IDictionary<string, object> target)
	{
		return new PyIoHandle(
			name => source != null && source.TryGetValue(name, out object value) ? value : null,
			(name, value) => target?[name] = value,
			name => throw new NotSupportedException(name),
			(name, value) => throw new NotSupportedException(name),
			(moduleId, name) => throw new NotSupportedException(name),
			(moduleId, name, value) => throw new NotSupportedException(name),
			(moduleId, name) => throw new NotSupportedException(name),
			(moduleId, name, value) => throw new NotSupportedException(name),
			message => Console.WriteLine(message));
	}
}
