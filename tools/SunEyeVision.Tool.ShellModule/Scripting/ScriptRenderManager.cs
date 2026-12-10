using System;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using SunEyeVision.Core;
using SunEyeVision.Data.ShapeDefine;
using ShapeCircle = SunEyeVision.Data.ShapeDefine.Circle;
using ShapeEllipse = SunEyeVision.Data.ShapeDefine.Ellipse;
using ShapeLine = SunEyeVision.Data.ShapeDefine.Line;
using ShapePoint = SunEyeVision.Data.ShapeDefine.Point;
using ShapePolygon = SunEyeVision.Data.ShapeDefine.Polygon;
using ShapeRect = SunEyeVision.Data.ShapeDefine.Rect;
using ShapeText = SunEyeVision.Data.ShapeDefine.Text;

namespace SunEyeVision.Tool.ShellModule.Scripting;

/// <summary>
/// 脚本渲染管理器（原厂 <c>Script.Render.RenderManager</c>，
/// <c>.tmp/t114-decomp/x_Script.Render/Script.Render/RenderManager.cs:10-319</c>）。
///
/// 原厂结构：单例 <c>Instance</c> 持有参数页注册的 <c>IRender</c>（<c>SetRenderControl</c>，
/// <c>RenderManager.cs:31-34</c>；参数页在 Loaded/Unloaded 注册/注销，
/// <c>ShellRun.xaml.cs:415/471</c>），脚本侧把图像/图形直接 <c>Dispatcher.BeginInvoke</c> 给该控件。
///
/// 本侧结构：脚本在服务端进程，参数页在主程序进程，没有同进程控件可拿；
/// 因此把 <c>IRender</c> 换成跨进程出口 <see cref="ISevScriptRenderSink"/>（见该接口注释）。
/// 未注册出口时，说明渲染链路未接入，调用直接抛 <see cref="NotSupportedException"/>，
/// 不用「返回 true」或记日志冒充已显示。
/// </summary>
public sealed class ScriptRenderManager
{
	private static readonly ScriptRenderManager _instance = new ScriptRenderManager();

	/// <summary>原厂 <c>RenderManager.Instance</c>（<c>RenderManager.cs:18</c>）。</summary>
	public static ScriptRenderManager Instance => _instance;

	/// <summary>
	/// 当前执行线程的渲染出口。原厂 <c>RenderManager</c> 是单例持有一个 UI 控件（单 UI 线程）；
	/// 本侧服务端可能并发执行多个流程，不同执行上下文若共用单例字段会互相覆盖，
	/// 因此按执行线程隔离，由 <see cref="ScriptMethods"/> 在 <c>ConfigureServices</c> 时设置。
	/// </summary>
	[ThreadStatic]
	private static ISevScriptRenderSink _threadSink;

	private ScriptRenderManager()
	{
	}

	/// <summary>是否已注册渲染出口（原厂对应 <c>renderControl != null</c>，<c>RenderManager.cs:39</c>）。</summary>
	public bool IsAttached => CurrentSink != null;

	private static ISevScriptRenderSink CurrentSink => _threadSink;

	/// <summary>
	/// 注册/注销当前执行线程的渲染出口（原厂 <c>SetRenderControl</c>，<c>RenderManager.cs:31-34</c>）；
	/// 参数页关闭时传 <c>null</c>，对应原厂 <c>SetRenderControl(null)</c>（<c>ShellRun.xaml.cs:471</c>）。
	/// </summary>
	public void SetRenderSink(ISevScriptRenderSink sink)
	{
		_threadSink = sink;
	}

	private static ISevScriptRenderSink RequireSink()
	{
		return CurrentSink ?? throw new NotSupportedException(
			"脚本 ShowImage/DrawShape 的渲染通道未接入：本侧脚本在服务端进程执行，参数页在主程序进程，"
			+ "没有同进程 IRender 控件（原厂 RenderManager 依赖它，RenderManager.cs:39-60）。"
			+ "依赖：宿主经 ShellScriptRuntimeServices.RenderSink 注册 ISevScriptRenderSink，"
			+ "把图像/图形经 SevScriptRenderManager 送回客户端参数页右栏；未注入该出口时不伪造显示成功。");
	}

	/// <summary>
	/// 显示图像（原厂 <c>RenderManager.ShowImage</c>，<c>RenderManager.cs:36-63</c>）。
	/// 参数合法性与原厂一致：宽高 &gt; 0、缓冲非空；<c>Gray8</c> 要求 <c>width*height</c>，
	/// 其它格式要求 <c>3*width*height</c>。未注册出口时抛 <see cref="NotSupportedException"/>。
	/// </summary>
	public bool ShowImage(int width, int height, byte[] buffer, string format)
	{
		ISevScriptRenderSink sink = RequireSink();
		bool valid = false;
		if (width > 0 && height > 0 && buffer != null)
		{
			if (string.Equals(format, "Gray8", StringComparison.Ordinal))
			{
				if (buffer.Length == width * height)
				{
					valid = true;
				}
			}
			else if (buffer.Length == 3 * width * height)
			{
				valid = true;
			}
		}
		// 原厂先算 result、再 BeginInvoke；这里只把校验通过的图像交给出口，返回出口的真实送达结果。
		return valid && sink.ShowImage(width, height, buffer, format);
	}

	/// <summary>画点（原厂 <c>DrawPoint</c>，<c>RenderManager.cs:65-86</c>）。</summary>
	public bool DrawPoint(float fPointX, float fPointY, string strColor, double dThickness, double dOpacity)
	{
		ISevScriptRenderSink sink = RequireSink();
		ShapePoint shape = new ShapePoint
		{
			CenterX = fPointX,
			CenterY = fPointY,
			Opacity = dOpacity,
			StrokeThickness = dThickness,
			Color = strColor
		};
		return sink.DrawShape(shape);
	}

	/// <summary>画线（原厂 <c>DrawLine</c>，<c>RenderManager.cs:88-112</c>）。</summary>
	public bool DrawLine(float fStartPointX, float fStartPointY, float fEndPointX, float fEndPointY, string strColor, double dThickness, double dOpacity, bool bIsThroughLine)
	{
		ISevScriptRenderSink sink = RequireSink();
		ShapeLine shape = new ShapeLine
		{
			StartLineX = fStartPointX,
			StartLineY = fStartPointY,
			EndLineX = fEndPointX,
			EndLineY = fEndPointY,
			Opacity = dOpacity,
			StrokeThickness = dThickness,
			Color = strColor,
			IsThroughLine = bIsThroughLine
		};
		return sink.DrawShape(shape);
	}

	/// <summary>画圆（原厂 <c>DrawCircle</c>，<c>RenderManager.cs:114-138</c>）。</summary>
	public bool DrawCircle(float fCenterX, float fCenterY, float fRadius, string strColor, string strFillColor, double dThickness, double dOpacity)
	{
		ISevScriptRenderSink sink = RequireSink();
		ShapeCircle shape = new ShapeCircle
		{
			CenterX = fCenterX,
			CenterY = fCenterY,
			MajorRadius = fRadius,
			MinorRadius = fRadius,
			Opacity = dOpacity,
			StrokeThickness = dThickness,
			Color = strColor,
			FillColor = strFillColor
		};
		return sink.DrawShape(shape);
	}

	/// <summary>画扇环（原厂 <c>DrawAnnular</c>，<c>RenderManager.cs:140-166</c>）。</summary>
	public bool DrawAnnular(float fCenterX, float fCenterY, float fInnerRadius, float fOuterRadius, float fStartAngle, float fAngleExtend, string strColor, string strFillColor, double dThickness, double dOpacity)
	{
		ISevScriptRenderSink sink = RequireSink();
		AnnularSector shape = new AnnularSector
		{
			CenterX = fCenterX,
			CenterY = fCenterY,
			InnerRadius = fInnerRadius,
			OuterRadius = fOuterRadius,
			StartAngle = fStartAngle,
			AngleRange = fAngleExtend,
			Opacity = dOpacity,
			StrokeThickness = dThickness,
			Color = strColor,
			FillColor = strFillColor
		};
		return sink.DrawShape(shape);
	}

	/// <summary>画带角度矩形（原厂 <c>DrawRect</c>，<c>RenderManager.cs:168-193</c>）。</summary>
	public bool DrawRect(float fCenterX, float fCenterY, float fWidth, float fHeight, float fAngle, string strColor, string strFillColor, double dThickness, double dOpacity)
	{
		ISevScriptRenderSink sink = RequireSink();
		ShapeRect shape = new ShapeRect
		{
			CenterX = fCenterX,
			CenterY = fCenterY,
			Width = fWidth,
			Height = fHeight,
			Angle = fAngle,
			Opacity = dOpacity,
			StrokeThickness = dThickness,
			Color = strColor,
			FillColor = strFillColor
		};
		return sink.DrawShape(shape);
	}

	/// <summary>画椭圆（原厂 <c>DrawEllipse</c>，<c>RenderManager.cs:195-220</c>）。</summary>
	public bool DrawEllipse(float fCenterX, float fCenterY, float fMajorRadius, float fMinorRadius, float fAngle, string strColor, string strFillColor, double dThickness, double dOpacity)
	{
		ISevScriptRenderSink sink = RequireSink();
		ShapeEllipse shape = new ShapeEllipse
		{
			CenterX = fCenterX,
			CenterY = fCenterY,
			MajorRadius = fMajorRadius,
			MinorRadius = fMinorRadius,
			Angle = fAngle,
			Opacity = dOpacity,
			StrokeThickness = dThickness,
			Color = strColor,
			FillColor = strFillColor
		};
		return sink.DrawShape(shape);
	}

	/// <summary>
	/// 画多边形（原厂 <c>DrawPolygon</c>，<c>RenderManager.cs:222-253</c>）：
	/// X/Y 数组为空、长度不等或顶点少于 3 直接返回 false（原件同样在入口拦截）。
	/// </summary>
	public bool DrawPolygon(float[] fPointXArray, float[] fPointYArray, string strColor, string strFillColor, double dThickness, double dOpacity)
	{
		ISevScriptRenderSink sink = RequireSink();
		if (fPointXArray == null || fPointYArray == null
			|| fPointXArray.Length != fPointYArray.Length
			|| fPointXArray.Length < 3)
		{
			return false;
		}
		ShapePolygon polygon = new ShapePolygon();
		for (int i = 0; i < fPointXArray.Length; i++)
		{
			polygon.PolygonPoints.Add(new System.Windows.Point
			{
				X = fPointXArray[i],
				Y = fPointYArray[i]
			});
		}
		polygon.Opacity = dOpacity;
		polygon.StrokeThickness = dThickness;
		polygon.Color = strColor;
		polygon.FillColor = strFillColor;
		return sink.DrawShape(polygon);
	}

	/// <summary>画文本（原厂 <c>DrawText</c>，<c>RenderManager.cs:255-277</c>）。</summary>
	public bool DrawText(string strContent, float fPositionX, float fPositionY, string strColor, int nFontSize, double dOpacity)
	{
		ISevScriptRenderSink sink = RequireSink();
		ShapeText shape = new ShapeText
		{
			Content = strContent,
			PositionX = fPositionX,
			PositionY = fPositionY,
			FontSize = nFontSize,
			Opacity = dOpacity,
			Color = strColor
		};
		return sink.DrawShape(shape);
	}

	/// <summary>
	/// 画点集（原厂 <c>DrawPointset</c>，<c>RenderManager.cs:279-302</c>）：
	/// 字节为空直接返回 false；<c>NgColorA</c> 固定 <c>#ff0000</c>（原件同值）。
	/// </summary>
	public bool DrawPointset(byte[] byteArray, string strColor, double dThickness, double dOpacity)
	{
		ISevScriptRenderSink sink = RequireSink();
		if (byteArray == null || byteArray.Length == 0)
		{
			return false;
		}
		Outlinepoint outlinePoint = new Outlinepoint
		{
			BinaryPointData = byteArray,
			Opacity = dOpacity,
			StrokeThickness = dThickness,
			Color = strColor,
			NgColorA = "#ff0000"
		};
		return sink.DrawShape(outlinePoint);
	}

	/// <summary>
	/// 颜色换算（原厂 <c>ScriptMethods.ConvertColor</c>，<c>Script.Methods.decompiled.cs:1991-2229</c>）：
	/// 原件对每个成员返回 <c>System.Windows.Media.Colors.X.ToString()</c>（即 <c>#AARRGGBB</c>），
	/// <c>None</c> 返回 <c>null</c>。这里按枚举名反射取同名 <see cref="Colors"/> 属性，结果逐字节一致，
	/// 避免 141 个分支抄写漂移。
	/// </summary>
	internal static string ConvertColor(ShapeColor shapeColor)
	{
		if (shapeColor == ShapeColor.None)
		{
			return null;
		}
		PropertyInfo property = typeof(Colors).GetProperty(
			shapeColor.ToString(),
			BindingFlags.Public | BindingFlags.Static);
		if (property == null)
		{
			return null;
		}
		return ((Color)property.GetValue(null)).ToString();
	}
}
