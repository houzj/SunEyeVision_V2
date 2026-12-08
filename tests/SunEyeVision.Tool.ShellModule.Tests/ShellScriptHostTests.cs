using System;
using System.Collections.Generic;
using SunEyeVision.Tool.ShellModule;
using Xunit;

namespace SunEyeVision.Tool.ShellModule.Tests;

/// <summary>
/// 模块级 C# 脚本宿主：编译 → 反射调用 Process() → 变量经桥落到端口。
/// 语义对齐原厂 Script.Support（CodeDom 编译 + 生成变量属性 + 反射调用），实现换成 Roslyn。
/// </summary>
public class ShellScriptHostTests
{
	private static ShellScriptIoRow Row(string name, string type)
	{
		return new ShellScriptIoRow { Name = name, ValueType = type };
	}

	[Fact]
	public void Execute_ReadsInput_And_WritesOutput()
	{
		List<ShellScriptIoRow> inputs = new List<ShellScriptIoRow> { Row("in0", "int") };
		List<ShellScriptIoRow> outputs = new List<ShellScriptIoRow> { Row("out0", "int") };
		const string Script = "public partial class UserScript { public bool Process() { out0 = in0 + 1; return true; } }";

		Type type = ShellScriptHost.Compile(Script, inputs, outputs, out string diagnostics);
		Assert.True(string.IsNullOrEmpty(diagnostics));

		Dictionary<string, object> written = new Dictionary<string, object>(StringComparer.Ordinal);
		ShellScriptVariableBridge bridge = new ShellScriptVariableBridge(
			name => name == "in0" ? (object)41 : throw new InvalidOperationException(name),
			(name, value) => written[name] = value);

		ShellScriptHost.Execute(type, bridge);

		Assert.Equal(42, Assert.IsType<int>(written["out0"]));
	}

	[Fact]
	public void Compile_InvalidScript_ReportsLineNumber()
	{
		InvalidOperationException ex = Assert.Throws<InvalidOperationException>(
			() => ShellScriptHost.Compile("this is not c#", new List<ShellScriptIoRow>(), new List<ShellScriptIoRow>(), out _));
		Assert.Contains("Line:", ex.Message);
	}

	[Fact]
	public void Execute_PassesImageThrough()
	{
		List<ShellScriptIoRow> inputs = new List<ShellScriptIoRow> { Row("inImage", "IMAGE") };
		List<ShellScriptIoRow> outputs = new List<ShellScriptIoRow> { Row("outImage", "IMAGE") };
		const string Script = "public partial class UserScript { public bool Process() { outImage = inImage; return true; } }";

		Type type = ShellScriptHost.Compile(Script, inputs, outputs, out _);

		SunEyeVision.Data.ImageData image = new SunEyeVision.Data.ImageData(2, 2, new byte[4], "Mono8");
		Dictionary<string, object> written = new Dictionary<string, object>(StringComparer.Ordinal);
		ShellScriptVariableBridge bridge = new ShellScriptVariableBridge(
			name => image,
			(name, value) => written[name] = value);

		ShellScriptHost.Execute(type, bridge);

		Assert.Same(image, written["outImage"]);
	}

	[Fact]
	public void Compile_UnsupportedVariableType_ThrowsWithName()
	{
		List<ShellScriptIoRow> inputs = new List<ShellScriptIoRow> { Row("roi", "ROIBOX") };
		NotSupportedException ex = Assert.Throws<NotSupportedException>(
			() => ShellScriptHost.Compile("public partial class UserScript { public bool Process() { return true; } }",
				inputs, new List<ShellScriptIoRow>(), out _));
		Assert.Contains("roi", ex.Message);
	}
}
