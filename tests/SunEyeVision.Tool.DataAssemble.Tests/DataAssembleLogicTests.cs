using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SunEyeVision.Tool.DataAssemble;
using SunEyeVision.Tool.DataScripting;
using Xunit;

namespace SunEyeVision.Tool.DataAssemble.Tests;

public class DataAssembleLogicTests
{
	private static Func<string, string> Params(Dictionary<string, string> values)
	{
		return key => values.TryGetValue(key, out string value) ? value : null;
	}

	private static Dictionary<string, string> Defaults()
	{
		return new Dictionary<string, string>
		{
			{ "AssembleType", "0" },
			{ "Separator", "," },
			{ "SubscribeField", "in1\rin2\r" },
			{ "PyScriptPath", "cmd" }
		};
	}

	[Fact]
	public void ParseRequest_ReadsTextMode()
	{
		DataAssembleRequest request = DataAssembleLogic.ParseRequest(Params(Defaults()));

		Assert.Equal(DataAssembleMode.Text, request.Mode);
		Assert.Equal(",", request.Separator);
		Assert.Equal("in1\rin2\r", request.SubscribeField);
	}

	[Fact]
	public void ParseRequest_RejectsUnknownMode()
	{
		Dictionary<string, string> values = Defaults();
		values["AssembleType"] = "2";

		InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
			() => DataAssembleLogic.ParseRequest(Params(values)));

		Assert.Contains("AssembleType", exception.Message);
	}

	[Fact]
	public void ParseSubscribeField_PreservesOrderAndRejectsDuplicates()
	{
		Assert.Equal(new[] { "a", "b", "c" }, DataAssembleLogic.ParseSubscribeField("a\rb\nc\r"));
		Assert.Throws<InvalidOperationException>(() => DataAssembleLogic.ParseSubscribeField("a\ra\r"));
	}

	[Fact]
	public void ParseInputs_UsesPersistedTypesAndDefaultsToString()
	{
		List<DataAssembleInput> inputs = DataAssembleLogic.ParseInputs("a\rb\rc\r", "a:int\nb:float\n");

		Assert.Equal(3, inputs.Count);
		Assert.Equal("int", inputs[0].TypeName);
		Assert.Equal("float", inputs[1].TypeName);
		Assert.Equal("string", inputs[2].TypeName);
		Assert.Equal("a:int\nb:float\nc:string\n", DataAssembleLogic.FormatInputTypes(inputs));
	}

	[Fact]
	public void ParseInputTypes_RejectsUnsupportedType()
	{
		InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
			() => DataAssembleLogic.ParseInputTypes("a:bool\n"));
		Assert.Contains("int/float/string", exception.Message);
	}

	[Fact]
	public void ToScriptText_UsesInvariantCulture()
	{
		Assert.Equal("12", DataAssembleLogic.ToScriptText(12, "int"));
		Assert.Equal("3.45", DataAssembleLogic.ToScriptText(3.45f, "float"));
		Assert.Equal("abc", DataAssembleLogic.ToScriptText("abc", "string"));
	}

	[Fact]
	public void AssembleText_JoinsWithSeparatorAndProducesUtf8Bytes()
	{
		DataAssembleScriptResult result = DataAssembleLogic.AssembleText(new[] { "12", "34", "3.45" }, ",");

		Assert.Equal("12,34,3.45", result.Text);
		Assert.Equal(Encoding.UTF8.GetBytes("12,34,3.45"), result.Payload);
	}

	[Fact]
	public void AssembleText_EmptySeparatorConcatenates()
	{
		DataAssembleScriptResult result = DataAssembleLogic.AssembleText(new[] { "A", "B" }, string.Empty);

		Assert.Equal("AB", result.Text);
	}

	[Fact]
	public void DecodeSeparator_MapsEscapes()
	{
		Assert.Equal("\r\n", DataAssembleLogic.DecodeSeparator("\\r\\n"));
		Assert.Equal(";", DataAssembleLogic.DecodeSeparator(";"));
	}

	[Fact]
	public void ScriptRunner_SendPyPacksBinaryFrame()
	{
		if (!TestPython.TryPrepare())
		{
			return;
		}
		string script = TestPython.ModuleScript("Send.py");

		DataAssembleScriptResult result = DataAssembleScriptRunner.Run(
			script, Path.GetDirectoryName(script), new[] { "1", "2" });

		// Send.py: struct.Struct('>HBii') → 10 00 | 3A | 00000001 | 00000002
		Assert.Equal(new byte[] { 0x10, 0x00, 0x3A, 0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x02 }, result.Payload);
		Assert.Contains("x10", result.Text);
	}

	[Fact]
	public void ScriptRunner_SendPyPacksConfiguredValues()
	{
		if (!TestPython.TryPrepare())
		{
			return;
		}
		string script = TestPython.ModuleScript("Send.py");

		DataAssembleScriptResult result = DataAssembleScriptRunner.Run(
			script, Path.GetDirectoryName(script), new[] { "12", "34" });

		Assert.Equal(new byte[] { 0x10, 0x00, 0x3A, 0x00, 0x00, 0x00, 0x0C, 0x00, 0x00, 0x00, 0x22 }, result.Payload);
	}

	[Fact]
	public void ScriptRunner_MissingEntryFailsExplicitly()
	{
		if (!TestPython.TryPrepare())
		{
			return;
		}
		string directory = TestPython.CreateTempScript("NoEntry.py", "def other(info):\n    return b'\\x00'\n");
		try
		{
			InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
				() => DataAssembleScriptRunner.Run(Path.Combine(directory, "NoEntry.py"), directory, new[] { "1" }));
			Assert.Contains("packMessage", exception.Message);
		}
		finally
		{
			Directory.Delete(directory, true);
		}
	}

	[Fact]
	public void ScriptRunner_NonByteReturnFailsExplicitly()
	{
		if (!TestPython.TryPrepare())
		{
			return;
		}
		string directory = TestPython.CreateTempScript("BadReturn.py", "def packMessage(info):\n    return 123\n");
		try
		{
			InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
				() => DataAssembleScriptRunner.Run(Path.Combine(directory, "BadReturn.py"), directory, new[] { "1" }));
			Assert.Contains("不是字节串或字符串", exception.Message);
		}
		finally
		{
			Directory.Delete(directory, true);
		}
	}

	[Fact]
	public void ResolveScriptPath_MissingFileFailsExplicitly()
	{
		string directory = Path.Combine(Path.GetTempPath(), "sev-das-" + Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(directory);
		try
		{
			FileNotFoundException exception = Assert.Throws<FileNotFoundException>(
				() => PythonDataScriptHost.ResolveScriptPath("Missing.py", directory));
			Assert.Contains("Missing.py", exception.Message);
		}
		finally
		{
			Directory.Delete(directory, true);
		}
	}
}

/// <summary>测试用 Python 运行时与随包脚本定位。</summary>
internal static class TestPython
{
	private const string PythonDllVariable = "SUNEYEVISION_PYTHON_DLL";

	internal static bool TryPrepare()
	{
		string pythonDll = ResolvePythonDll();
		if (pythonDll == null)
		{
			Assert.Fail("未找到 CPython 运行时：请部署 libs/python/runtime（python3*.dll + Lib + DLLs），"
				+ "或设置环境变量 " + PythonDllVariable + " 指向 python3*.dll。");
		}
		Environment.SetEnvironmentVariable(PythonDllVariable, pythonDll);
		Assert.True(PythonDataScriptHost.IsAvailable, PythonDataScriptHost.InitError);
		return true;
	}

	internal static string ModuleScript(string fileName)
	{
		string path = Path.Combine(FindRepositoryRoot(), "modules", "Communication", "DataAssembleModule", fileName);
		Assert.True(File.Exists(path), "未找到随包脚本：" + path);
		return path;
	}

	internal static string CreateTempScript(string fileName, string content)
	{
		string directory = Path.Combine(Path.GetTempPath(), "sev-das-" + Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(directory);
		File.WriteAllText(Path.Combine(directory, fileName), content, new UTF8Encoding(false));
		return directory;
	}

	private static string ResolvePythonDll()
	{
		string explicitPath = Environment.GetEnvironmentVariable(PythonDllVariable);
		if (!string.IsNullOrEmpty(explicitPath) && File.Exists(explicitPath))
		{
			return explicitPath;
		}
		string runtime = Path.Combine(FindRepositoryRoot(), "libs", "python", "runtime");
		if (Directory.Exists(runtime))
		{
			string found = Directory.GetFiles(runtime, "python3*.dll")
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

	private static string FindRepositoryRoot()
	{
		DirectoryInfo directory = new DirectoryInfo(AppContext.BaseDirectory);
		while (directory != null)
		{
			if (Directory.Exists(Path.Combine(directory.FullName, "modules"))
				&& File.Exists(Path.Combine(directory.FullName, "SunEyeVision.slnx")))
			{
				return directory.FullName;
			}
			directory = directory.Parent;
		}
		throw new InvalidOperationException("未找到仓库根目录（包含 modules 与 SunEyeVision.slnx）");
	}
}
