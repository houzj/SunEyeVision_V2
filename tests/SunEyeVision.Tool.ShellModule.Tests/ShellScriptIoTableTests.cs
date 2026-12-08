using System;
using System.Collections.Generic;
using System.Text;
using SunEyeVision.Tool.ShellModule;
using Xunit;

namespace SunEyeVision.Tool.ShellModule.Tests;

/// <summary>
/// 脚本模块参数通道自测。契约来源：反编译 ButtonSelecter_Shell.cs:439-524（SetIOParams）——
/// 变量行 = <c>名称:类型:叶子1\r叶子2\n</c>，写入 AddInputParam / AddOutputParam（UTF-8，Shell 侧补 0 字节）。
/// </summary>
public class ShellScriptIoTableTests
{
	[Fact]
	public void Parse_SplitsRowsAndLeafPorts()
	{
		string text = "in0:int:InImage\rInImageWidth\nout0:float:\n";

		List<ShellScriptIoRow> rows = ShellScriptIoTable.Parse(text);

		Assert.Equal(2, rows.Count);
		Assert.Equal("in0", rows[0].Name);
		Assert.Equal("int", rows[0].ValueType);
		Assert.Equal(new string[2] { "InImage", "InImageWidth" }, rows[0].Leaves);
		Assert.Equal("out0", rows[1].Name);
		Assert.Empty(rows[1].Leaves);
	}

	[Fact]
	public void Parse_StopsAtZeroPadding()
	{
		byte[] raw = Encoding.UTF8.GetBytes("out0:string:\n\0\0");

		List<ShellScriptIoRow> rows = ShellScriptIoTable.Parse(raw);

		Assert.Single(rows);
		Assert.Equal("out0", rows[0].Name);
		Assert.Equal("string", rows[0].ValueType);
	}

	[Fact]
	public void Parse_EmptyParam_YieldsNoRows()
	{
		Assert.Empty(ShellScriptIoTable.Parse((byte[])null));
		Assert.Empty(ShellScriptIoTable.Parse(new byte[0]));
		Assert.Empty(ShellScriptIoTable.Parse(string.Empty));
	}

	[Theory]
	[InlineData("in0:int:")]
	[InlineData("in0:float[]:InImage")]
	[InlineData("in0:IMAGE:InImage")]
	[InlineData("in0:RECT:")]
	[InlineData("in0:pointset:")]
	public void Parse_AcceptsOemValueTypes(string line)
	{
		List<ShellScriptIoRow> rows = ShellScriptIoTable.Parse(line);

		Assert.Single(rows);
		Assert.Equal(line.Split(':')[1], rows[0].ValueType);
	}

	[Theory]
	[InlineData("in0:double:")]
	[InlineData("in0:INT:")]
	[InlineData("in0::")]
	public void Parse_RejectsUnsupportedType(string line)
	{
		Assert.Throws<InvalidOperationException>(() => ShellScriptIoTable.Parse(line));
	}

	[Theory]
	[InlineData("in0")]
	[InlineData(":int:")]
	public void Parse_RejectsMalformedLine(string line)
	{
		Assert.Throws<InvalidOperationException>(() => ShellScriptIoTable.Parse(line));
	}

	[Fact]
	public void Serialize_RoundTripsText()
	{
		List<ShellScriptIoRow> rows = new List<ShellScriptIoRow>
		{
			new ShellScriptIoRow { Name = "in0", ValueType = "int", Leaves = new string[2] { "InImage", "InImageWidth" } },
			new ShellScriptIoRow { Name = "out0", ValueType = "float[]", Leaves = new string[0] }
		};

		string text = ShellScriptIoTable.Serialize(rows);

		Assert.Equal("in0:int:InImage\rInImageWidth\nout0:float[]:\n", text);
		List<ShellScriptIoRow> reparsed = ShellScriptIoTable.Parse(text);
		Assert.Equal(2, reparsed.Count);
		Assert.Equal(rows[0].Leaves, reparsed[0].Leaves);
		Assert.Equal("float[]", reparsed[1].ValueType);
	}

	[Fact]
	public void IsReservedOutput_MatchesFrameworkOutputs()
	{
		Assert.True(ShellScriptIoTable.IsReservedOutput("ModuRunTime"));
		Assert.True(ShellScriptIoTable.IsReservedOutput("ModuStatus"));
		Assert.True(ShellScriptIoTable.IsReservedOutput("ResultShow"));
		Assert.False(ShellScriptIoTable.IsReservedOutput("out0"));
	}

	/// <summary>端口映射：变量行声明了但端口不存在时必须报出来，不能静默跳过。</summary>
	[Fact]
	public void FindMissingPorts_ReportsOnlyDeclaredButAbsent()
	{
		List<ShellScriptIoRow> rows = ShellScriptIoTable.Parse("in0:int:\nin1:float:\nout0:string:\n");
		HashSet<string> ports = new HashSet<string>(new string[2] { "in0", "out0" }, StringComparer.Ordinal);

		List<string> missing = ShellScriptIoTable.FindMissingPorts(rows, ports.Contains);

		Assert.Equal(new string[1] { "in1" }, missing);
		Assert.Empty(ShellScriptIoTable.FindMissingPorts(rows, name => true));
	}

	[Fact]
	public void Runtime_ReportsUnavailable_WithDependencies()
	{
		Assert.False(ShellScriptRuntime.IsAvailable);

		NotSupportedException exception = ShellScriptRuntime.CreateNotAvailable();

		Assert.Contains("脚本执行能力未具备", exception.Message);
		Assert.Contains("Roslyn", exception.Message);
		Assert.Contains("CPython", exception.Message);
		// 依赖两条都要说清楚，避免主线误以为只是「没接线」。
		Assert.Contains("模块级 C# 脚本宿主", exception.Message);
		Assert.Contains("Python 运行时", exception.Message);
	}
}
