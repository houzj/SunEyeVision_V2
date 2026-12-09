using System;
using System.Collections.Generic;
using SunEyeVision.Core;
using SunEyeVision.Data.ShapeDefine;
using SunEyeVision.Tool.ShellModule;
using SunEyeVision.Tool.ShellModule.Scripting;
using Xunit;

namespace SunEyeVision.Tool.ShellModule.Tests;

/// <summary>
/// 脚本 ShowImage / DrawShape（T88）。
/// 证据：原厂 <c>Script.Methods.decompiled.cs:1492-1953</c>（脚本入口与形状分派）、
/// <c>.tmp/t114-decomp/x_Script.Render/Script.Render/RenderManager.cs:36-302</c>（渲染管理器）、
/// <c>ShellRun.xaml.cs:415/471</c>（参数页注册/注销渲染控件）、<c>ShellRun.xaml:138</c>（右栏默认 Collapsed）。
/// </summary>
public class ScriptRenderTests
{
	private sealed class CapturingSink : ISevScriptRenderSink
	{
		public List<(int Width, int Height, byte[] Buffer, string Format)> Images { get; } = new();

		public List<object> Shapes { get; } = new();

		public bool ImageResult { get; set; } = true;

		public bool ShapeResult { get; set; } = true;

		public bool ShowImage(int width, int height, byte[] buffer, string format)
		{
			Images.Add((width, height, buffer, format));
			return ImageResult;
		}

		public bool DrawShape(object shape)
		{
			Shapes.Add(shape);
			return ShapeResult;
		}
	}

	private static Dictionary<string, object> Execute(string script, ISevScriptRenderSink sink, out Type type)
	{
		Type compiled = ShellScriptHost.Compile(
			script,
			new List<ShellScriptIoRow>(),
			new List<ShellScriptIoRow>(),
			out string diagnostics);
		Assert.Contains("Compile complete -- 0 Errors", diagnostics);
		Dictionary<string, object> unused = new Dictionary<string, object>(StringComparer.Ordinal);
		ShellScriptVariableBridge bridge = new ShellScriptVariableBridge(
			name => throw new InvalidOperationException(name),
			(name, value) => unused[name] = value);
		ShellScriptRuntimeServices services = new ShellScriptRuntimeServices { RenderSink = sink };
		ShellScriptHost.Execute(compiled, bridge, services);
		type = compiled;
		return unused;
	}

	private const string ShowImageScript = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        ImageData image = new ImageData();
        image.Width = 2;
        image.Height = 2;
        image.Buffer = new byte[4];
        image.PixelFormat = ImagePixelFormate.MONO8;
        return ShowImage(image);
    }
}";

	[Fact]
	public void ShowImage_WithoutRenderSink_ReportsNotSupported()
	{
		// 本侧脚本在服务端进程，无同进程 IRender；渲染通道未接入必须显式报错，不返回 true。
		Type type = ShellScriptHost.Compile(
			ShowImageScript,
			new List<ShellScriptIoRow>(),
			new List<ShellScriptIoRow>(),
			out _);
		ShellScriptVariableBridge bridge = new ShellScriptVariableBridge(
			name => throw new InvalidOperationException(name),
			(name, value) => { });

		NotSupportedException ex = Assert.Throws<NotSupportedException>(
			() => ShellScriptHost.Execute(type, bridge));

		Assert.Contains("渲染通道未接入", ex.Message);
		Assert.Contains("ISevScriptRenderSink", ex.Message);
	}

	[Fact]
	public void DrawShape_WithoutRenderSink_ReportsNotSupported()
	{
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        return DrawShape(new CircleData { CenterX = 1f, CenterY = 2f, Radius = 3f });
    }
}";
		Type type = ShellScriptHost.Compile(Script, new List<ShellScriptIoRow>(), new List<ShellScriptIoRow>(), out _);
		ShellScriptVariableBridge bridge = new ShellScriptVariableBridge(
			name => throw new InvalidOperationException(name),
			(name, value) => { });

		NotSupportedException ex = Assert.Throws<NotSupportedException>(
			() => ShellScriptHost.Execute(type, bridge));

		Assert.Contains("渲染通道未接入", ex.Message);
	}

	[Fact]
	public void ShowImage_Mono8_PassesGray8WithOriginalBuffer()
	{
		CapturingSink sink = new CapturingSink();
		Execute(ShowImageScript, sink, out _);

		Assert.Single(sink.Images);
		(int width, int height, byte[] buffer, string format) = sink.Images[0];
		Assert.Equal(2, width);
		Assert.Equal(2, height);
		Assert.Equal(4, buffer.Length);
		Assert.Equal("Gray8", format);
	}

	[Fact]
	public void ShowImage_Rgb24_UsesRgb24Format_And_RequiresThreeBytesPerPixel()
	{
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        ImageData image = new ImageData();
        image.Width = 2;
        image.Height = 2;
        image.PixelFormat = ImagePixelFormate.RGB24;
        image.Buffer = new byte[12];
        bool ok = ShowImage(image);
        image.Buffer = new byte[4];
        bool bad = ShowImage(image);
        return ok && !bad;
    }
}";
		CapturingSink sink = new CapturingSink();
		Execute(Script, sink, out _);

		// 校验失败的图像不送出口（原厂返回 false 的口径一致：RenderManager.cs:42-55）。
		Assert.Single(sink.Images);
		Assert.Equal("Rgb24", sink.Images[0].Format);
		Assert.Equal(12, sink.Images[0].Buffer.Length);
	}

	[Fact]
	public void ShowImage_NullImage_ReturnsFalse_AndDoesNotDispatch()
	{
		// 原厂 imageData==null 时下发 0×0 空图（Script.Methods.decompiled.cs:1507），
		// ShowImage 的宽高校验使结果恒为 false（RenderManager.cs:42）。
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        if (ShowImage(null)) { throw new Exception(""空图应返回 false""); }
        return true;
    }
}";
		CapturingSink sink = new CapturingSink();
		Execute(Script, sink, out _);

		Assert.Empty(sink.Images);
	}

	[Fact]
	public void DrawShape_Circle_WithoutConfig_UsesOriginalDefaults()
	{
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        return DrawShape(new CircleData { CenterX = 1.5f, CenterY = 2.5f, Radius = 3.5f });
    }
}";
		CapturingSink sink = new CapturingSink();
		Execute(Script, sink, out _);

		Circle circle = Assert.IsType<Circle>(Assert.Single(sink.Shapes));
		Assert.Equal(1.5f, circle.CenterX);
		Assert.Equal(2.5f, circle.CenterY);
		Assert.Equal(3.5f, circle.MajorRadius);
		Assert.Equal(3.5f, circle.MinorRadius);
		// 原厂 DrawCircle 默认 LightGreen / None / 1.0 / 100（Script.Methods.decompiled.cs:1861）。
		Assert.Equal(System.Windows.Media.Colors.LightGreen.ToString(), circle.Color);
		Assert.Equal(1.0, circle.StrokeThickness);
		Assert.Equal(1.0, circle.Opacity);
		Assert.Null(circle.FillColor);
	}

	[Fact]
	public void DrawShape_Roibox_WithoutConfig_UsesBlueRectWithAngle()
	{
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        return DrawShape(new RoiboxData { CenterX = 10f, CenterY = 20f, Width = 30f, Height = 40f, Angle = 45f });
    }
}";
		CapturingSink sink = new CapturingSink();
		Execute(Script, sink, out _);

		Rect rect = Assert.IsType<Rect>(Assert.Single(sink.Shapes));
		Assert.Equal(10f, rect.CenterX);
		Assert.Equal(20f, rect.CenterY);
		Assert.Equal(30f, rect.Width);
		Assert.Equal(40f, rect.Height);
		Assert.Equal(45f, rect.Angle);
		Assert.Equal(System.Windows.Media.Colors.Blue.ToString(), rect.Color);
		Assert.Equal(2.0, rect.StrokeThickness);
	}

	[Fact]
	public void DrawShape_Polygon_WithFewerThanThreePoints_ReturnsFalse_AndDoesNotDispatch()
	{
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        PolygonData polygon = new PolygonData();
        polygon.PointXArray = new float[] { 1f, 2f };
        polygon.PointYArray = new float[] { 3f, 4f };
        if (DrawShape(polygon)) { throw new Exception(""少于 3 点应返回 false""); }
        return true;
    }
}";
		CapturingSink sink = new CapturingSink();
		Execute(Script, sink, out _);

		// 原厂 DrawPolygon 少于 3 点返回 false（RenderManager.cs:224-227）。
		Assert.Empty(sink.Shapes);
	}

	[Fact]
	public void DrawShape_Polygon_WithConfig_DefaultsFillToOrangeRed()
	{
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        PolygonData polygon = new PolygonData();
        polygon.PointXArray = new float[] { 1f, 2f, 3f };
        polygon.PointYArray = new float[] { 4f, 5f, 6f };
        return DrawShape(polygon, new ShapeConfig());
    }
}";
		CapturingSink sink = new CapturingSink();
		Execute(Script, sink, out _);

		Polygon polygon = Assert.IsType<Polygon>(Assert.Single(sink.Shapes));
		Assert.Equal(3, polygon.PolygonPoints.Count);
		Assert.Equal(System.Windows.Media.Colors.Blue.ToString(), polygon.Color);
		Assert.Equal(System.Windows.Media.Colors.OrangeRed.ToString(), polygon.FillColor);
		// 原厂 DrawShape 带 config 时取 config.Opacity：ShapeConfig 默认 100 → 1.0；
		// Thickness 默认 2.0（Script.Methods.decompiled.cs:3386-3388/1782-1792）。
		Assert.Equal(2.0, polygon.StrokeThickness);
		Assert.Equal(1.0, polygon.Opacity);
	}

	[Fact]
	public void DrawShape_TextConfig_AppliesPositionFont_AndClampsLowValues()
	{
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        TextConfig config = new TextConfig();
        config.PositionX = -5f;
        config.PositionY = -6f;
        config.FontSize = 2;
        config.Opacity = 150;
        return DrawShape(""hello"", config);
    }
}";
		CapturingSink sink = new CapturingSink();
		Execute(Script, sink, out _);

		Text text = Assert.IsType<Text>(Assert.Single(sink.Shapes));
		Assert.Equal("hello", text.Content);
		// 原厂 DrawText：负坐标归 0、字号夹到 [6,72]、透明度夹到 [0,100]
		//（Script.Methods.decompiled.cs:1921-1989）。
		Assert.Equal(0f, text.PositionX);
		Assert.Equal(0f, text.PositionY);
		Assert.Equal(6, text.FontSize);
		Assert.Equal(1.0, text.Opacity);
	}

	[Fact]
	public void DrawShape_LineConfig_CarriesIsThroughLine()
	{
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        LineConfig config = new LineConfig();
        config.IsThroughLine = true;
        config.Color = ShapeColor.Red;
        return DrawShape(new LineData { StartPointX = 1f, StartPointY = 2f, EndPointX = 3f, EndPointY = 4f }, config);
    }
}";
		CapturingSink sink = new CapturingSink();
		Execute(Script, sink, out _);

		Line line = Assert.IsType<Line>(Assert.Single(sink.Shapes));
		Assert.True(line.IsThroughLine);
		Assert.Equal(System.Windows.Media.Colors.Red.ToString(), line.Color);
	}

	[Fact]
	public void DrawShape_FixtureConfig_DrawsInitAndRunPointsWithConfiguredColors()
	{
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        FixtureConfig config = new FixtureConfig();
        config.InitColor = ShapeColor.Yellow;
        config.RunColor = ShapeColor.Magenta;
        return DrawShape(new FixtureData { InitPointX = 1f, InitPointY = 2f, RunPointX = 3f, RunPointY = 4f }, config);
    }
}";
		CapturingSink sink = new CapturingSink();
		Execute(Script, sink, out _);

		Assert.Equal(2, sink.Shapes.Count);
		SunEyeVision.Data.ShapeDefine.Point init = Assert.IsType<SunEyeVision.Data.ShapeDefine.Point>(sink.Shapes[0]);
		SunEyeVision.Data.ShapeDefine.Point run = Assert.IsType<SunEyeVision.Data.ShapeDefine.Point>(sink.Shapes[1]);
		Assert.Equal(System.Windows.Media.Colors.Yellow.ToString(), init.Color);
		Assert.Equal(System.Windows.Media.Colors.Magenta.ToString(), run.Color);
	}

	[Fact]
	public void DrawShape_ByteArray_DrawsPointsetWithOriginalNgColor()
	{
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        return DrawShape(new byte[] { 1, 2, 3, 4 });
    }
}";
		CapturingSink sink = new CapturingSink();
		Execute(Script, sink, out _);

		Outlinepoint pointset = Assert.IsType<Outlinepoint>(Assert.Single(sink.Shapes));
		Assert.Equal(new byte[] { 1, 2, 3, 4 }, pointset.BinaryPointData);
		// 原厂固定 NgColorA="#ff0000"、LightGreen、1.0（RenderManager.cs:290-295）。
		Assert.Equal("#ff0000", pointset.NgColorA);
		Assert.Equal(System.Windows.Media.Colors.LightGreen.ToString(), pointset.Color);
		Assert.Equal(1.0, pointset.StrokeThickness);
	}

	[Fact]
	public void DrawShape_UnsupportedType_ReturnsFalse()
	{
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        if (DrawShape(new object())) { throw new Exception(""不支持的类型应返回 false""); }
        return true;
    }
}";
		CapturingSink sink = new CapturingSink();
		Execute(Script, sink, out _);

		Assert.Empty(sink.Shapes);
	}

	[Fact]
	public void ShowImage_ReturnsSinkDeliveryResult_WhenSinkReportsFailure()
	{
		// 出口返回 false（客户端无订阅者/通道不可用）时，脚本 API 不得把它翻成 true。
		const string Script = @"
public partial class UserScript : ScriptMethods, IProcessMethods
{
    public void Init() { }
    public bool Process()
    {
        ImageData image = new ImageData();
        image.Width = 1;
        image.Height = 1;
        image.Buffer = new byte[1];
        if (ShowImage(image)) { throw new Exception(""出口返回 false 时脚本 API 不得为 true""); }
        return true;
    }
}";
		CapturingSink sink = new CapturingSink { ImageResult = false };
		Execute(Script, sink, out _);

		Assert.Single(sink.Images);
	}

	[Fact]
	public void ConvertColor_AllEnumMembersExceptNone_MapToWpfColors()
	{
		foreach (ShapeColor color in Enum.GetValues(typeof(ShapeColor)))
		{
			string text = ScriptRenderManager.ConvertColor(color);
			if (color == ShapeColor.None)
			{
				Assert.Null(text);
				continue;
			}
			Assert.NotNull(text);
			Assert.StartsWith("#", text);
		}
		Assert.Equal(System.Windows.Media.Colors.AliceBlue.ToString(), ScriptRenderManager.ConvertColor(ShapeColor.AliceBlue));
	}
}
