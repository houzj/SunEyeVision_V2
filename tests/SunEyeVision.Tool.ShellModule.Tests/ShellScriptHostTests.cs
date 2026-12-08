using System;
using System.Collections.Generic;
using SunEyeVision.Tool.ShellModule;
using SunEyeVision.Tool.ShellModule.Scripting;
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
		Assert.Contains("Compile complete -- 0 Errors", diagnostics);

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
	public void Compile_Success_DiagnosticsUseOriginalHeader()
	{
		// 原厂首行：{时间} : Compile complete -- N Errors, M Warnings
		//（UserGlobalScriptSupport.decompiled.cs:326），参数页 IsCompileResultOK 按该行判定。
		const string Script = "public partial class UserScript { public bool Process() { return true; } }";
		ShellScriptHost.Compile(Script, new List<ShellScriptIoRow>(), new List<ShellScriptIoRow>(), out string diagnostics);

		Assert.Contains("Compile complete -- 0 Errors", diagnostics);
		Assert.Contains("Warnings", diagnostics.Split('\r')[0]);
	}

	[Fact]
	public void Compile_Failure_DiagnosticsCountErrors()
	{
		InvalidOperationException ex = Assert.Throws<InvalidOperationException>(
			() => ShellScriptHost.Compile("this is not c#", new List<ShellScriptIoRow>(), new List<ShellScriptIoRow>(), out _));

		Assert.Contains("Compile complete --", ex.Message);
		Assert.DoesNotContain("Compile complete -- 0 Errors", ex.Message);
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

		// 脚本侧类型是 Scripting.ImageData（Buffer/Width/Height/PixelFormat），
		// 写回端口时转成平台 ImageData，像素与协议码保持不变。
		SunEyeVision.Data.ImageData output = Assert.IsType<SunEyeVision.Data.ImageData>(written["outImage"]);
		Assert.Equal(2, output.Width);
		Assert.Equal(2, output.Height);
		Assert.Equal(4, output.ImageBuffer.Length);
		Assert.Equal(17301505u, output.DetailedPixelFormat);
	}

	[Fact]
	public void Execute_MethodApi_ReadsScalar_AndWritesArray()
	{
		List<ShellScriptIoRow> inputs = new List<ShellScriptIoRow> { Row("in0", "int"), Row("in1", "float[]") };
		List<ShellScriptIoRow> outputs = new List<ShellScriptIoRow> { Row("out0", "float[]") };

		// 原厂 ScriptDemo.cs 的调用形态：GetIntValue(name, ref v) / GetFloatArrayValue / SetFloatArrayValue。
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        int a = 0;
        GetIntValue(""in0"", ref a);
        float[] values = null;
        int count = 0;
        GetFloatArrayValue(""in1"", ref values, ref count);
        for (int i = 0; i < count; i++) { values[i] = values[i] + a; }
        SetFloatArrayValue(""out0"", values, 0, count);
        return true;
    }
}";

		Type type = ShellScriptHost.Compile(Script, inputs, outputs, out string diagnostics);
		Assert.Contains("Compile complete -- 0 Errors", diagnostics);

		Dictionary<string, object> written = new Dictionary<string, object>(StringComparer.Ordinal);
		ShellScriptVariableBridge bridge = new ShellScriptVariableBridge(
			name => name == "in0" ? (object)5 : new object[] { 1f, 2f },
			(name, value) => written[name] = value);

		ShellScriptHost.Execute(type, bridge);

		object[] result = Assert.IsType<object[]>(written["out0"]);
		Assert.Equal(new object[] { 6f, 7f }, result);
	}

	[Fact]
	public void Execute_MethodApi_ReadsAndWritesImage()
	{
		List<ShellScriptIoRow> inputs = new List<ShellScriptIoRow> { Row("inImage", "IMAGE") };
		List<ShellScriptIoRow> outputs = new List<ShellScriptIoRow> { Row("outImage", "IMAGE") };

		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        ImageData image = null;
        GetImageValue(""inImage"", ref image);
        image.Buffer[0] = 9;
        SetImageValue(""outImage"", image);
        return true;
    }
}";

		Type type = ShellScriptHost.Compile(Script, inputs, outputs, out _);

		Dictionary<string, object> written = new Dictionary<string, object>(StringComparer.Ordinal);
		ShellScriptVariableBridge bridge = new ShellScriptVariableBridge(
			name => new SunEyeVision.Data.ImageData(2, 2, new byte[4], "Mono8"),
			(name, value) => written[name] = value);

		ShellScriptHost.Execute(type, bridge);

		SunEyeVision.Data.ImageData output = Assert.IsType<SunEyeVision.Data.ImageData>(written["outImage"]);
		Assert.Equal(9, output.ImageBuffer[0]);
		Assert.Equal(17301505u, output.DetailedPixelFormat);
	}

	[Fact]
	public void Execute_MethodApi_RejectsImageWithMismatchedSize()
	{
		List<ShellScriptIoRow> outputs = new List<ShellScriptIoRow> { Row("outImage", "IMAGE") };
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        ImageData image = new ImageData();
        image.Width = 3;
        image.Height = 2;
        image.Buffer = new byte[4];
        SetImageValue(""outImage"", image);
        return true;
    }
}";

		Type type = ShellScriptHost.Compile(Script, new List<ShellScriptIoRow>(), outputs, out _);
		ShellScriptVariableBridge bridge = new ShellScriptVariableBridge(
			name => throw new InvalidOperationException(name),
			(name, value) => { });

		InvalidOperationException ex = Assert.Throws<InvalidOperationException>(
			() => ShellScriptHost.Execute(type, bridge));
		Assert.Contains("不一致", ex.Message);
	}

	[Fact]
	public void Compile_DefaultTemplate_WithMethodApi()
	{
		// 与 modules/Logic/ShellModule/ShellModuleAlgorithmTab.xml 的默认正文一致（命名空间已中立化）。
		const string Script = @"using SunEyeVision.Tool.ShellModule.Scripting;
public partial class UserScript:ScriptMethods,IProcessMethods
{
    int processCount;
    public void Init()
    {
        processCount = 0;
    }
    public bool Process()
    {
        return true;
    }
}";

		Type type = ShellScriptHost.Compile(Script, new List<ShellScriptIoRow>(), new List<ShellScriptIoRow>(), out string diagnostics);

		Assert.Contains("Compile complete -- 0 Errors", diagnostics);
		Assert.NotNull(type.GetMethod("Process"));
		Assert.NotNull(type.GetMethod("Init"));
	}

	[Theory]
	[InlineData("ROIBOX", true, "float x = roi.CenterX;")]
	[InlineData("ROIBOX[]", false, "roi = new RoiboxData[0];")]
	[InlineData("ANNULUS", false, "roi = new AnnulusData[0];")]
	[InlineData("POLYGON", false, "roi = new PolygonData[0];")]
	[InlineData("POINT", false, "roi = new PointData[0];")]
	[InlineData("LINE", false, "roi = new LineData[0];")]
	[InlineData("FIXTURE", false, "roi = new FixtureData[0];")]
	[InlineData("RECT", false, "roi = new RectData[0];")]
	[InlineData("ELLIPSE", false, "roi = new EllipseData[0];")]
	[InlineData("pointset", false, "roi = new byte[0];")]
	public void Compile_RoiPropertyTypes_UseOriginalDataClasses(string valueType, bool isInput, string statement)
	{
		// 原厂 GenerateUserPropertyCs（Script.Support.decompiled.cs:734-790）的类型映射：
		// roibox 标量、其余 ROI 数组、pointset 为 byte[]；输入属性只有 getter、输出属性只有 setter。
		ShellScriptIoRow row = Row("roi", valueType);
		List<ShellScriptIoRow> inputs = isInput ? new List<ShellScriptIoRow> { row } : new List<ShellScriptIoRow>();
		List<ShellScriptIoRow> outputs = isInput ? new List<ShellScriptIoRow>() : new List<ShellScriptIoRow> { row };
		string script = "public partial class UserScript { public bool Process() { " + statement + " return true; } }";

		Type type = ShellScriptHost.Compile(script, inputs, outputs, out string diagnostics);

		Assert.Contains("Compile complete -- 0 Errors", diagnostics);
		Assert.NotNull(type);
	}

	[Fact]
	public void Execute_MethodApi_RoiboxRoundTrip()
	{
		List<ShellScriptIoRow> inputs = new List<ShellScriptIoRow> { Row("inRoi", "ROIBOX") };
		List<ShellScriptIoRow> outputs = new List<ShellScriptIoRow> { Row("outRoi", "ROIBOX") };

		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        RoiboxData roi = null;
        GetRoiboxValue(""inRoi"", ref roi);
        roi.CenterX = roi.CenterX + 2f;
        SetRoiboxValue(""outRoi"", roi);
        return true;
    }
}";

		Type type = ShellScriptHost.Compile(Script, inputs, outputs, out _);

		Dictionary<string, object> written = new Dictionary<string, object>(StringComparer.Ordinal);
		ShellScriptVariableBridge bridge = new ShellScriptVariableBridge(
			name => new SunEyeVision.Tool.ShellModule.Scripting.RoiboxData { CenterX = 5f, CenterY = 6f, Width = 7f, Height = 8f, Angle = 9f },
			(name, value) => written[name] = value);

		ShellScriptHost.Execute(type, bridge);

		SunEyeVision.Tool.ShellModule.Scripting.RoiboxData result =
			Assert.IsType<SunEyeVision.Tool.ShellModule.Scripting.RoiboxData>(written["outRoi"]);
		Assert.Equal(7f, result.CenterX);
	}

	[Fact]
	public void Execute_MethodApi_ReadsModuleThroughCurrentProcess()
	{
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        object height = CurrentProcess.GetModule(""图像源1"").GetValue(""Height"");
        SetIntValue(""out0"", (int)height);
        CurrentProcess.GetModule(""组合模块1.图像源1"").SetValue(""FindNum"", ""4"");
        return true;
    }
}";

		List<ShellScriptIoRow> outputs = new List<ShellScriptIoRow> { Row("out0", "int") };
		Type type = ShellScriptHost.Compile(Script, new List<ShellScriptIoRow>(), outputs, out _);

		Dictionary<string, object> written = new Dictionary<string, object>(StringComparer.Ordinal);
		Dictionary<string, string> parameters = new Dictionary<string, string>(StringComparer.Ordinal);
		ShellScriptRuntimeServices services = new ShellScriptRuntimeServices
		{
			ResolveModule = name => new ModuleBase(
				param => param == "Height" ? (object)480 : throw new InvalidOperationException(param),
				(param, value) => parameters[param] = value)
		};
		ShellScriptVariableBridge bridge = new ShellScriptVariableBridge(
			name => throw new InvalidOperationException(name),
			(name, value) => written[name] = value);

		ShellScriptHost.Execute(type, bridge, services);

		Assert.Equal(480, Assert.IsType<int>(written["out0"]));
		Assert.Equal("4", parameters["FindNum"]);
	}

	[Fact]
	public void Execute_GlobalVariableModule_UsesInjectedChannel()
	{
		// 原厂 GlobalVariableModule 固定模块 ID 13000（Script.Methods.decompiled.cs:954）；
		// GetValue 失败返回 null、SetValue 返回错误码（同文件 :2927-2940）。
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        SetIntValue(""out0"", GlobalVariableModule.SetValue(""var1"", ""323""));
        object value = GlobalVariableModule.GetValue(""var1"");
        SetStringValue(""out1"", Convert.ToString(value));
        return true;
    }
}";

		List<ShellScriptIoRow> outputs = new List<ShellScriptIoRow> { Row("out0", "int"), Row("out1", "string") };
		Type type = ShellScriptHost.Compile(Script, new List<ShellScriptIoRow>(), outputs, out string diagnostics);
		Assert.Contains("Compile complete -- 0 Errors", diagnostics);

		uint capturedId = 0;
		string capturedName = null;
		string capturedValue = null;
		ShellScriptRuntimeServices services = new ShellScriptRuntimeServices
		{
			WriteVariable = (id, name, value) =>
			{
				capturedId = id;
				capturedName = name;
				capturedValue = value;
				return 0;
			},
			ReadVariable = (id, name) => id == 13000u && name == "var1" ? "323" : null
		};
		Dictionary<string, object> written = new Dictionary<string, object>(StringComparer.Ordinal);
		ShellScriptVariableBridge bridge = new ShellScriptVariableBridge(
			name => throw new InvalidOperationException(name),
			(name, value) => written[name] = value);

		ShellScriptHost.Execute(type, bridge, services);

		Assert.Equal(13000u, capturedId);
		Assert.Equal("var1", capturedName);
		Assert.Equal("323", capturedValue);
		Assert.Equal(0, Assert.IsType<int>(written["out0"]));
		Assert.Equal("323", Assert.IsType<string>(written["out1"]));
	}

	[Fact]
	public void Execute_LocalVariable_WithoutResolver_ReportsNotSupported()
	{
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        LocalVariable.SetValue(""var1"", ""1"");
        return true;
    }
}";

		Type type = ShellScriptHost.Compile(Script, new List<ShellScriptIoRow>(), new List<ShellScriptIoRow>(), out _);
		ShellScriptVariableBridge bridge = new ShellScriptVariableBridge(
			name => throw new InvalidOperationException(name),
			(name, value) => { });

		NotSupportedException ex = Assert.Throws<NotSupportedException>(
			() => ShellScriptHost.Execute(type, bridge));
		Assert.Contains("LocalVariable", ex.Message);
	}

	[Fact]
	public void Execute_LocalVariable_ResolverReturnsZero_ReportsMissingModule()
	{
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        LocalVariable.SetValue(""var1"", ""1"");
        return true;
    }
}";

		Type type = ShellScriptHost.Compile(Script, new List<ShellScriptIoRow>(), new List<ShellScriptIoRow>(), out _);
		ShellScriptRuntimeServices services = new ShellScriptRuntimeServices
		{
			ResolveLocalVariableModuleId = () => 0u
		};
		ShellScriptVariableBridge bridge = new ShellScriptVariableBridge(
			name => throw new InvalidOperationException(name),
			(name, value) => { });

		InvalidOperationException ex = Assert.Throws<InvalidOperationException>(
			() => ShellScriptHost.Execute(type, bridge, services));
		Assert.Contains("局部变量模块", ex.Message);
	}

	[Fact]
	public void CurrentProcess_WithoutServices_ReportsNotSupported()
	{
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        object height = CurrentProcess.GetModule(""图像源1"").GetValue(""Height"");
        return height != null;
    }
}";

		Type type = ShellScriptHost.Compile(Script, new List<ShellScriptIoRow>(), new List<ShellScriptIoRow>(), out _);
		ShellScriptVariableBridge bridge = new ShellScriptVariableBridge(
			name => throw new InvalidOperationException(name),
			(name, value) => { });

		NotSupportedException ex = Assert.Throws<NotSupportedException>(
			() => ShellScriptHost.Execute(type, bridge));
		Assert.Contains("未注入", ex.Message);
	}

	[Fact]
	public void Compile_AllWhitelistedTypes_AreMappedToScriptTypes()
	{
		// 参数页白名单里的每个类型都必须能生成脚本属性；缺映射时用户能选类型但预编译必失败。
		// 这里逐个编译，任何 NotSupportedException 都会暴露映射缺口。
		const string Script = "public partial class UserScript { public bool Process() { return true; } }";

		foreach (string valueType in ShellScriptIoTable.SupportedTypes)
		{
			List<ShellScriptIoRow> outputs = new List<ShellScriptIoRow> { Row("v0", valueType) };
			Type type = ShellScriptHost.Compile(Script, new List<ShellScriptIoRow>(), outputs, out string diagnostics);
			Assert.Contains("Compile complete -- 0 Errors", diagnostics);
			Assert.NotNull(type);
		}
	}

	/// <summary>
	/// 引用清单参与编译：解析不到的项必须回写到诊断文本（参数页可见），
	/// 不能静默忽略（原厂把列表直接塞进 ReferencedAssemblies，编译失败可见）。
	/// </summary>
	[Fact]
	public void Compile_UnresolvedReference_ReportsInDiagnostics()
	{
		const string Script = "public partial class UserScript { public bool Process() { return true; } }";

		Type type = ShellScriptHost.Compile(
			Script,
			new List<ShellScriptIoRow>(),
			new List<ShellScriptIoRow>(),
			new[] { "NoSuchScriptReference.dll" },
			out string diagnostics);

		Assert.NotNull(type);
		Assert.Contains("NoSuchScriptReference.dll", diagnostics);
		Assert.Contains("引用程序集未找到", diagnostics);
	}

	/// <summary>能解析到的引用不产生诊断，且该脚本仍可编译执行。</summary>
	[Fact]
	public void Compile_ResolvedReference_HasNoDiagnostics()
	{
		const string Script = "public partial class UserScript { public bool Process() { return true; } }";
		string ownAssembly = typeof(ShellScriptHost).Assembly.GetName().Name + ".dll";

		Type type = ShellScriptHost.Compile(
			Script,
			new List<ShellScriptIoRow>(),
			new List<ShellScriptIoRow>(),
			new[] { ownAssembly },
			out string diagnostics);

		Assert.NotNull(type);
		Assert.Contains("Compile complete -- 0 Errors", diagnostics);
	}

	/// <summary>
	/// 原厂 C# 脚本的默认引用清单必须全部可解析（ShellRun.xaml.cs:548-577），
	/// 否则用户一打开引用对话框、点确定，之后每次执行都会报「引用程序集未找到」。
	/// </summary>
	[Fact]
	public void Compile_DefaultReferenceList_AllResolve()
	{
		const string Script = "public partial class UserScript { public bool Process() { return true; } }";
		string[] defaults =
		{
			"mscorlib.dll",
			"System.dll",
			"System.Core.dll",
			"System.Windows.Forms.dll",
			// 参数页默认清单的末项与部署文件必须一致（值取自 Core 单一口径）。
			SunEyeVision.Core.SevScriptReferencePaths.ScriptModuleAssemblyFileName
		};

		Type type = ShellScriptHost.Compile(
			Script,
			new List<ShellScriptIoRow>(),
			new List<ShellScriptIoRow>(),
			defaults,
			out string diagnostics);

		Assert.NotNull(type);
		Assert.Contains("Compile complete -- 0 Errors", diagnostics);
	}

	[Fact]
	public void Execute_InputArrayProperty_ConvertsToDeclaredArrayType()
	{
		// 数组端口读出来是 object[]（模块逐元素打包），属性声明类型是 int[]：
		// 桥必须按元素类型转换，否则脚本里 inArr.Length 直接抛类型不一致。
		List<ShellScriptIoRow> inputs = new List<ShellScriptIoRow> { Row("inArr", "int[]") };
		List<ShellScriptIoRow> outputs = new List<ShellScriptIoRow> { Row("out0", "int") };
		const string Script = @"
public partial class UserScript
{
    public bool Process()
    {
        int sum = 0;
        foreach (int v in inArr)
        {
            sum += v;
        }
        out0 = sum;
        return true;
    }
}";

		Type type = ShellScriptHost.Compile(Script, inputs, outputs, out string diagnostics);
		Assert.Contains("Compile complete -- 0 Errors", diagnostics);

		Dictionary<string, object> written = new Dictionary<string, object>(StringComparer.Ordinal);
		ShellScriptVariableBridge bridge = new ShellScriptVariableBridge(
			name => new object[] { 1, 2, 3 },
			(name, value) => written[name] = value);

		ShellScriptHost.Execute(type, bridge);

		Assert.Equal(6, Assert.IsType<int>(written["out0"]));
	}

	[Fact]
	public void TryExpandArray_ExpandsTypedArrays_ButKeepsBytesAndScalars()
	{
		Assert.True(ShellModuleModule.TryExpandArray(new[] { 7, 8 }, out object[] ints));
		Assert.Equal(new object[] { 7, 8 }, ints);

		Assert.True(ShellModuleModule.TryExpandArray(new[] { "a", "b" }, out object[] strings));
		Assert.Equal(new object[] { "a", "b" }, strings);

		// byte[] 是二进制载荷（byte 变量/点集），必须保持单值。
		Assert.False(ShellModuleModule.TryExpandArray(new byte[] { 1, 2 }, out _));
		Assert.False(ShellModuleModule.TryExpandArray(5, out _));
		Assert.False(ShellModuleModule.TryExpandArray(null, out _));
	}

	[Theory]
	[InlineData("in0", true)]
	[InlineData("_x", true)]
	[InlineData("a1", true)]
	[InlineData("@class", true)]
	[InlineData("", false)]
	[InlineData("1abc", false)]
	[InlineData("in-1", false)]
	[InlineData("in 1", false)]
	[InlineData("class", false)]
	[InlineData("@", false)]
	public void IsValidIdentifier_MatchesCSharpRules(string name, bool expected)
	{
		// 原厂 ShellHepler.IsValidIdentifier（脚本变量名必须能当 C# 属性名）。
		Assert.Equal(expected, SunEyeVision.Core.SevScriptIdentifier.IsValid(name));
	}

	[Fact]
	public void Compile_InvalidVariableName_ThrowsReadableError()
	{
		List<ShellScriptIoRow> inputs = new List<ShellScriptIoRow> { Row("in-1", "int") };

		InvalidOperationException ex = Assert.Throws<InvalidOperationException>(
			() => ShellScriptHost.Compile("public partial class UserScript { public bool Process() { return true; } }",
				inputs, new List<ShellScriptIoRow>(), out _));

		Assert.Contains("in-1", ex.Message);
		Assert.Contains("标识符", ex.Message);
	}

	[Fact]
	public void Compile_UnsupportedVariableType_ThrowsWithName()
	{
		List<ShellScriptIoRow> inputs = new List<ShellScriptIoRow> { Row("roi", "CIRCLE") };
		NotSupportedException ex = Assert.Throws<NotSupportedException>(
			() => ShellScriptHost.Compile("public partial class UserScript { public bool Process() { return true; } }",
				inputs, new List<ShellScriptIoRow>(), out _));
		Assert.Contains("roi", ex.Message);
	}
}
