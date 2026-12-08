using System;
using System.Collections.Generic;
using System.Text;
using SunEyeVision.Tool.PyShellModule;
using Xunit;

namespace SunEyeVision.Tool.PyShellModule.Tests;

/// <summary>
/// Python 脚本模块参数通道自测。契约来源：反编译 ButtonSelecter_PyShell.cs:263-356（SetIOParams）——
/// 变量行 = <c>名称:类型:叶子1\r叶子2\n</c>，写入 AddInputParam / AddOutputParam（UTF-8，Python 侧不补 0 字节）；
/// 类型白名单取 PyShell 的 ShellDynamicIO.IoSelectValueTypes（14 个标量类型，无 [] 形态）。
/// </summary>
public class ShellScriptIoTableTests
{
	[Fact]
	public void Parse_SplitsRowsAndLeafPorts()
	{
		string text = "in0:float:InImage\nin1:int:\nout0:string:\n";

		List<ShellScriptIoRow> rows = ShellScriptIoTable.Parse(text);

		Assert.Equal(3, rows.Count);
		Assert.Equal("in0", rows[0].Name);
		Assert.Equal("float", rows[0].ValueType);
		Assert.Equal(new string[1] { "InImage" }, rows[0].Leaves);
		Assert.Empty(rows[1].Leaves);
	}

	[Fact]
	public void Parse_StopsAtZeroPadding()
	{
		byte[] raw = Encoding.UTF8.GetBytes("out0:string:\n\0");

		List<ShellScriptIoRow> rows = ShellScriptIoTable.Parse(raw);

		Assert.Single(rows);
		Assert.Equal("out0", rows[0].Name);
	}

	[Fact]
	public void Parse_EmptyParam_YieldsNoRows()
	{
		Assert.Empty(ShellScriptIoTable.Parse((byte[])null));
		Assert.Empty(ShellScriptIoTable.Parse(string.Empty));
	}

	[Theory]
	[InlineData("in0:int:")]
	[InlineData("in0:float:")]
	[InlineData("in0:string:")]
	[InlineData("in0:byte:")]
	[InlineData("in0:IMAGE:")]
	[InlineData("in0:ROIBOX:")]
	[InlineData("in0:ANNULUS:")]
	[InlineData("in0:POLYGON:")]
	[InlineData("in0:ROIPOLYGON:")]
	[InlineData("in0:POINT:")]
	[InlineData("in0:LINE:")]
	[InlineData("in0:FIXTURE:")]
	[InlineData("in0:RECT:")]
	[InlineData("in0:ELLIPSE:")]
	[InlineData("in0:pointset:")]
	public void Parse_AcceptsPythonScalarTypes(string line)
	{
		List<ShellScriptIoRow> rows = ShellScriptIoTable.Parse(line);

		Assert.Single(rows);
	}

	/// <summary>与 C# 脚本的差别：PyShell 变量类型不提供 [] 数组形态（数组语义在端口层）。</summary>
	[Theory]
	[InlineData("in0:float[]:")]
	[InlineData("in0:int[]:")]
	[InlineData("in0:ROIBOX[]:")]
	public void Parse_RejectsArrayType(string line)
	{
		Assert.Throws<InvalidOperationException>(() => ShellScriptIoTable.Parse(line));
		Assert.False(ShellScriptIoTable.IsSupportedType(line.Split(':')[1]));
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
			new ShellScriptIoRow { Name = "in0", ValueType = "float", Leaves = new string[1] { "InImage" } },
			new ShellScriptIoRow { Name = "out0", ValueType = "string", Leaves = new string[0] }
		};

		string text = ShellScriptIoTable.Serialize(rows);

		Assert.Equal("in0:float:InImage\nout0:string:\n", text);
		List<ShellScriptIoRow> reparsed = ShellScriptIoTable.Parse(text);
		Assert.Equal(2, reparsed.Count);
		Assert.Equal("InImage", reparsed[0].Leaves[0]);
	}

	[Fact]
	public void IsReservedOutput_MatchesFrameworkOutputs()
	{
		Assert.True(ShellScriptIoTable.IsReservedOutput("ModuRunTime"));
		Assert.True(ShellScriptIoTable.IsReservedOutput("ModuStatus"));
		Assert.False(ShellScriptIoTable.IsReservedOutput("out0"));
	}

	/// <summary>端口映射：变量行声明了但端口不存在时必须报出来，不能静默跳过。</summary>
	[Fact]
	public void FindMissingPorts_ReportsOnlyDeclaredButAbsent()
	{
		List<ShellScriptIoRow> rows = ShellScriptIoTable.Parse("in0:float:\nout0:string:\nout1:int:\n");
		HashSet<string> ports = new HashSet<string>(new string[2] { "in0", "out0" }, StringComparer.Ordinal);

		List<string> missing = ShellScriptIoTable.FindMissingPorts(rows, ports.Contains);

		Assert.Equal(new string[1] { "out1" }, missing);
		Assert.Empty(ShellScriptIoTable.FindMissingPorts(rows, name => true));
	}

	[Fact]
	public void Runtime_ReportsUnavailable_WithRuntimeGuidance()
	{
		// 测试进程目录不带 CPython 运行时，此时只能明确报「运行时不可用 + 定位指引」，不得静默成功。
		if (PythonScriptHost.IsAvailable)
		{
			Assert.NotNull(PythonScriptHost.PythonDll);
			return;
		}

		Assert.False(ShellScriptRuntime.IsAvailable);
		Assert.Contains("Python 运行时不可用", ShellScriptRuntime.UnavailableReason);
		Assert.Contains("python", ShellScriptRuntime.UnavailableReason, StringComparison.OrdinalIgnoreCase);
	}
}
