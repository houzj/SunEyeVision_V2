using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using SunEyeVision.Tool.DataAnalysis;
using SunEyeVision.Tool.DataScripting;
using Xunit;

namespace SunEyeVision.Tool.DataAnalysis.Tests;

public class DataAnalysisLogicTests
{
	private static Func<string, string> Params(Dictionary<string, string> values)
	{
		return key => values.TryGetValue(key, out string value) ? value : null;
	}

	private static Dictionary<string, string> Defaults()
	{
		return new Dictionary<string, string>
		{
			{ "AnalysisType", "0" },
			{ "Separator", "," },
			{ "PyScriptPath", "cmd" },
			{ "AsciiToHex", "False" },
			{ "OutputField", "out1\nint\rout2\nfloat\rout3\nstring\r" }
		};
	}

	[Fact]
	public void ParseRequest_ReadsTextModeAndSeparator()
	{
		DataAnalysisRequest request = DataAnalysisLogic.ParseRequest(Params(Defaults()), null);

		Assert.Equal(DataAnalysisMode.Text, request.Mode);
		Assert.Equal(",", request.Separator);
		Assert.Equal("cmd", request.ScriptPath);
		Assert.False(request.AsciiToHex);
		Assert.Contains("out1", request.OutputField);
	}

	[Fact]
	public void ParseRequest_DecodesEscapedSeparators()
	{
		Dictionary<string, string> values = Defaults();
		values["Separator"] = "\\r\\n";

		DataAnalysisRequest request = DataAnalysisLogic.ParseRequest(Params(values), null);

		Assert.Equal("\r\n", request.Separator);
	}

	[Fact]
	public void ParseRequest_RejectsUnknownMode()
	{
		Dictionary<string, string> values = Defaults();
		values["AnalysisType"] = "3";

		InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
			() => DataAnalysisLogic.ParseRequest(Params(values), null));

		Assert.Contains("AnalysisType", exception.Message);
	}

	[Fact]
	public void ParseOutputField_ReadsNamesAndTypesInOrder()
	{
		List<DataAnalysisOutput> outputs = DataAnalysisLogic.ParseOutputField("a\nint\rb\nfloat\rc\nstring\r");

		Assert.Equal(3, outputs.Count);
		Assert.Equal("a", outputs[0].Name);
		Assert.Equal(DataValueType.Int, outputs[0].Type);
		Assert.Equal(DataValueType.Float, outputs[1].Type);
		Assert.Equal(DataValueType.String, outputs[2].Type);
		Assert.Equal("a\nint\rb\nfloat\rc\nstring\r", DataAnalysisLogic.FormatOutputField(outputs));
		Assert.Equal(2, DataAnalysisLogic.ParseOutputField("a\nint\r\nb\nfloat\r\n").Count);
	}

	[Fact]
	public void ParseOutputField_RejectsDuplicateAndUnknownType()
	{
		Assert.Throws<InvalidOperationException>(() => DataAnalysisLogic.ParseOutputField("a\nint\ra\nfloat\r"));
		Assert.Throws<InvalidOperationException>(() => DataAnalysisLogic.ParseOutputField("a\nbool\r"));
		Assert.Throws<InvalidOperationException>(() => DataAnalysisLogic.ParseOutputField("a\n"));
	}

	[Fact]
	public void ParseText_ConvertsByDeclaredType()
	{
		List<DataAnalysisOutput> outputs = DataAnalysisLogic.ParseOutputField("a\nint\rb\nfloat\rc\nstring\r");

		Dictionary<string, object> values = DataAnalysisLogic.ParseText("12,3.5,abc", ",", outputs);

		Assert.Equal(12, values["a"]);
		Assert.Equal(3.5f, values["b"]);
		Assert.Equal("abc", values["c"]);
	}

	[Fact]
	public void ParseText_CountMismatchFailsExplicitly()
	{
		List<DataAnalysisOutput> outputs = DataAnalysisLogic.ParseOutputField("a\nint\rb\nint\r");

		InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
			() => DataAnalysisLogic.ParseText("1,2,3", ",", outputs));

		Assert.Contains("不一致", exception.Message);
	}

	[Fact]
	public void ParseText_ConversionFailureFailsExplicitly()
	{
		List<DataAnalysisOutput> outputs = DataAnalysisLogic.ParseOutputField("a\nint\r");

		InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
			() => DataAnalysisLogic.ParseText("abc", ",", outputs));

		Assert.Contains("int", exception.Message);
	}

	[Fact]
	public void ParseText_EmptyDeclarationFails()
	{
		Assert.Throws<InvalidOperationException>(() => DataAnalysisLogic.ParseText("1", ",", new List<DataAnalysisOutput>()));
	}

	[Fact]
	public void ToHex_IsLowercaseWithoutSeparators()
	{
		Assert.Equal("0000006400000012", DataAnalysisLogic.ToHex(new byte[] { 0, 0, 0, 0x64, 0, 0, 0, 0x12 }));
		Assert.Equal(string.Empty, DataAnalysisLogic.ToHex(Array.Empty<byte>()));
	}

	[Fact]
	public void NormalizeInput_TreatsStringAndBytesAlike()
	{
		DataAnalysisLogic.NormalizeInput("AB", out string text, out byte[] bytes);

		Assert.Equal("AB", text);
		Assert.Equal(new byte[] { 0x41, 0x42 }, bytes);

		DataAnalysisLogic.NormalizeInput(new byte[] { 0x41, 0x42 }, out text, out bytes);

		Assert.Equal("AB", text);
		Assert.Equal(new byte[] { 0x41, 0x42 }, bytes);
	}

	[Fact]
	public void ParseByteRules_ReadsStructRecords()
	{
		byte[] payload = BuildRule("a", 0, 0, 3, 3)
			.Concat(BuildRule("b", 2, 4, 7, 1))
			.ToArray();

		List<DataByteRule> rules = DataAnalysisLogic.ParseByteRules(payload);

		Assert.Equal(2, rules.Count);
		Assert.Equal("a", rules[0].Name);
		Assert.Equal(DataValueType.Int, rules[0].Type);
		Assert.Equal(0, rules[0].Start);
		Assert.Equal(3, rules[0].End);
		Assert.Equal(3, rules[0].Order);
		Assert.Equal(DataValueType.String, rules[1].Type);
	}

	[Fact]
	public void ParseByteRules_EmptyPayloadReturnsEmpty()
	{
		Assert.Empty(DataAnalysisLogic.ParseByteRules(null));
		Assert.Empty(DataAnalysisLogic.ParseByteRules(Array.Empty<byte>()));
	}

	[Fact]
	public void ParseBytes_AbcdReadsBigEndianInt()
	{
		List<DataByteRule> rules = new List<DataByteRule>
		{
			new DataByteRule { Name = "v", Type = DataValueType.Int, Start = 0, End = 3, Order = 1 }
		};

		Dictionary<string, object> values = DataAnalysisLogic.ParseBytes(new byte[] { 0x00, 0x00, 0x00, 0x64 }, false, rules);

		Assert.Equal(100, values["v"]);
	}

	[Fact]
	public void ParseBytes_DcbaReversesToBigEndian()
	{
		List<DataByteRule> rules = new List<DataByteRule>
		{
			new DataByteRule { Name = "v", Type = DataValueType.Int, Start = 0, End = 3, Order = 3 }
		};

		Dictionary<string, object> values = DataAnalysisLogic.ParseBytes(new byte[] { 0x64, 0x00, 0x00, 0x00 }, false, rules);

		Assert.Equal(100, values["v"]);
	}

	[Fact]
	public void ParseBytes_BadcAndCdabReorderWords()
	{
		List<DataByteRule> badc = new List<DataByteRule>
		{
			new DataByteRule { Name = "v", Type = DataValueType.Int, Start = 0, End = 3, Order = 2 }
		};
		Assert.Equal(0x12345678, DataAnalysisLogic.ParseBytes(new byte[] { 0x34, 0x12, 0x78, 0x56 }, false, badc)["v"]);

		List<DataByteRule> cdab = new List<DataByteRule>
		{
			new DataByteRule { Name = "v", Type = DataValueType.Int, Start = 0, End = 3, Order = 4 }
		};
		Assert.Equal(0x12345678, DataAnalysisLogic.ParseBytes(new byte[] { 0x56, 0x78, 0x12, 0x34 }, false, cdab)["v"]);
	}

	[Fact]
	public void ParseBytes_FloatAndString()
	{
		List<DataByteRule> rules = new List<DataByteRule>
		{
			new DataByteRule { Name = "f", Type = DataValueType.Float, Start = 0, End = 3, Order = 1 },
			new DataByteRule { Name = "s", Type = DataValueType.String, Start = 4, End = 7, Order = 1 }
		};
		byte[] payload = { 0x40, 0x60, 0x00, 0x00, 0x41, 0x42, 0x00, 0x00 };

		Dictionary<string, object> values = DataAnalysisLogic.ParseBytes(payload, false, rules);

		Assert.Equal(3.5f, values["f"]);
		Assert.Equal("AB", values["s"]);
	}

	[Fact]
	public void ParseBytes_RangeOutOfBoundsFails()
	{
		List<DataByteRule> rules = new List<DataByteRule>
		{
			new DataByteRule { Name = "v", Type = DataValueType.Int, Start = 0, End = 7, Order = 1 }
		};

		InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
			() => DataAnalysisLogic.ParseBytes(new byte[] { 1, 2, 3, 4 }, false, rules));

		Assert.Contains("超出数据长度", exception.Message);
	}

	[Fact]
	public void ParseHexText_AcceptsSeparators()
	{
		Assert.Equal(new byte[] { 0x10, 0x00, 0x3A }, DataAnalysisLogic.ParseHexText("10 00-3A"));
		Assert.Throws<InvalidOperationException>(() => DataAnalysisLogic.ParseHexText("10 0"));
		Assert.Throws<InvalidOperationException>(() => DataAnalysisLogic.ParseHexText("10 ZZ"));
	}

	[Fact]
	public void ParseBytes_AsciiToHexConvertsBeforeSlicing()
	{
		List<DataByteRule> rules = new List<DataByteRule>
		{
			new DataByteRule { Name = "v", Type = DataValueType.Int, Start = 0, End = 3, Order = 1 }
		};

		Dictionary<string, object> values = DataAnalysisLogic.ParseBytes(
			Encoding.UTF8.GetBytes("00000064"), true, rules);

		Assert.Equal(100, values["v"]);
	}

	[Fact]
	public void ValidateOutputName_RejectsLongAndEmpty()
	{
		Assert.Throws<InvalidOperationException>(() => DataAnalysisLogic.ValidateOutputName(string.Empty, "test"));
		Assert.Throws<InvalidOperationException>(() => DataAnalysisLogic.ValidateOutputName(new string('a', 33), "test"));
	}

	[Fact]
	public void ResolveScriptPath_MissingFileListsSearchedLocations()
	{
		string directory = Path.Combine(Path.GetTempPath(), "sev-da-" + Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(directory);
		try
		{
			FileNotFoundException exception = Assert.Throws<FileNotFoundException>(
				() => PythonDataScriptHost.ResolveScriptPath("Missing.py", directory));
			Assert.Contains("Missing.py", exception.Message);
			Assert.Contains(directory, exception.Message);
		}
		finally
		{
			Directory.Delete(directory, true);
		}
	}

	[Fact]
	public void ResolveScriptPath_RelativeToModuleDirectory()
	{
		string directory = Path.Combine(Path.GetTempPath(), "sev-da-" + Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(directory);
		string script = Path.Combine(directory, "Local.py");
		File.WriteAllText(script, "x = 1", new UTF8Encoding(false));
		try
		{
			string resolved = PythonDataScriptHost.ResolveScriptPath("Local.py", directory);
			Assert.Equal(Path.GetFullPath(script), resolved);
		}
		finally
		{
			Directory.Delete(directory, true);
		}
	}

	[Fact]
	public void ScriptRunner_ReceivePyParsesHexPayload()
	{
		if (!TestPython.TryPrepare())
		{
			return;
		}
		string script = TestPython.ModuleScript("Receive.py");

		DataAnalysisScriptResult result = DataAnalysisScriptRunner.Run(script, Path.GetDirectoryName(script), "0000006400000012");

		Assert.Equal(3, result.Declared.Count);
		Assert.Equal(DataValueType.Int, result.Declared[0].Type);
		Assert.Equal(100, result.Values["outPut1"]);
		Assert.Equal(18f, result.Values["outPut2"]);
		// Receive.py 声明 outPut3 但示例只返回前两项：缺失项由模块按默认值输出。
		Assert.False(result.Values.ContainsKey("outPut3"));
	}

	[Fact]
	public void ScriptRunner_MissingEntryFailsExplicitly()
	{
		if (!TestPython.TryPrepare())
		{
			return;
		}
		string directory = TestPython.CreateTempScript("NoEntry.py", "def handleMessage(info):\n    return {}\n");
		try
		{
			InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
				() => DataAnalysisScriptRunner.Run(Path.Combine(directory, "NoEntry.py"), directory, "00"));
			Assert.Contains("getOutputParam", exception.Message);
		}
		finally
		{
			Directory.Delete(directory, true);
		}
	}

	[Fact]
	public void ScriptRunner_NonDictReturnFailsExplicitly()
	{
		if (!TestPython.TryPrepare())
		{
			return;
		}
		string directory = TestPython.CreateTempScript(
			"BadReturn.py",
			"def getOutputParam():\n    return {'a': 'int'}\n\ndef handleMessage(info):\n    return 'x'\n");
		try
		{
			InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
				() => DataAnalysisScriptRunner.Run(Path.Combine(directory, "BadReturn.py"), directory, "00"));
			Assert.Contains("不是字典", exception.Message);
		}
		finally
		{
			Directory.Delete(directory, true);
		}
	}

	[Fact]
	public void ScriptRunner_UndeclaredReturnKeyFailsExplicitly()
	{
		if (!TestPython.TryPrepare())
		{
			return;
		}
		string directory = TestPython.CreateTempScript(
			"ExtraKey.py",
			"def getOutputParam():\n    return {'a': 'int'}\n\ndef handleMessage(info):\n    return {'b': 1}\n");
		try
		{
			InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
				() => DataAnalysisScriptRunner.Run(Path.Combine(directory, "ExtraKey.py"), directory, "00"));
			Assert.Contains("未声明", exception.Message);
		}
		finally
		{
			Directory.Delete(directory, true);
		}
	}

	[Fact]
	public void ScriptRunner_WrongValueTypeFailsExplicitly()
	{
		if (!TestPython.TryPrepare())
		{
			return;
		}
		string directory = TestPython.CreateTempScript(
			"WrongType.py",
			"def getOutputParam():\n    return {'a': 'int'}\n\ndef handleMessage(info):\n    return {'a': '1'}\n");
		try
		{
			InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
				() => DataAnalysisScriptRunner.Run(Path.Combine(directory, "WrongType.py"), directory, "00"));
			Assert.Contains("PyLong_AsLong", exception.Message);
		}
		finally
		{
			Directory.Delete(directory, true);
		}
	}

	private static byte[] BuildRule(string name, int type, int start, int end, int order)
	{
		int size = Marshal.SizeOf<RuleNative>();
		Assert.Equal(112, size);
		byte[] record = new byte[size];
		byte[] nameBytes = Encoding.UTF8.GetBytes(name);
		Array.Copy(nameBytes, record, Math.Min(nameBytes.Length, 31));
		BitConverter.GetBytes(type).CopyTo(record, 32);
		BitConverter.GetBytes(start).CopyTo(record, 36);
		BitConverter.GetBytes(end).CopyTo(record, 40);
		BitConverter.GetBytes(order).CopyTo(record, 44);
		return record;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct RuleNative
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		public byte[] chName;

		public int eParamType;

		public int nStartIndex;

		public int nEndIndex;

		public int eOrderType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] byReserve;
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
		string path = Path.Combine(FindRepositoryRoot(), "modules", "Communication", "DataAnalysisModule", fileName);
		Assert.True(File.Exists(path), "未找到随包脚本：" + path);
		return path;
	}

	internal static string CreateTempScript(string fileName, string content)
	{
		string directory = Path.Combine(Path.GetTempPath(), "sev-da-" + Guid.NewGuid().ToString("N"));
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
		string root = FindRepositoryRoot();
		string runtime = Path.Combine(root, "libs", "python", "runtime");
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
