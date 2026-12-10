using System;
using System.Text.Json;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;
using DataShape = SunEyeVision.Data.ShapeDefine.Shape;
using DataPoint = SunEyeVision.Data.ShapeDefine.Point;
using DataLine = SunEyeVision.Data.ShapeDefine.Line;
using DataCircle = SunEyeVision.Data.ShapeDefine.Circle;
using DataAnnular = SunEyeVision.Data.ShapeDefine.AnnularSector;
using DataRect = SunEyeVision.Data.ShapeDefine.Rect;
using DataEllipse = SunEyeVision.Data.ShapeDefine.Ellipse;
using DataPolygon = SunEyeVision.Data.ShapeDefine.Polygon;
using DataText = SunEyeVision.Data.ShapeDefine.Text;
using DataOutlinePoint = SunEyeVision.Data.ShapeDefine.Outlinepoint;

namespace SunEyeVision.Core;

/// <summary>
/// 脚本渲染出口管理器（原厂 <c>Script.Render.RenderManager</c>，
/// <c>.tmp/t114-decomp/x_Script.Render/Script.Render/RenderManager.cs:18-63</c>）。
///
/// 原厂：单例持有参数页 <c>IRender</c>，脚本 ShowImage/DrawShape 经
/// <c>Dispatcher.BeginInvoke</c> 直接调用 <c>IRender.Image/DrawShape</c>。
/// 本侧：同一进程内照搬这条直连链；双进程时服务端进程没有参数页控件，
/// 把命令序列化后走平台既有的「服务端 → 客户端」推送帧（原厂 ParsePubBuf 的 5000 数据帧），
/// 客户端收到后仍交给已经注册的 <see cref="ISevScriptRenderSink"/>，即 SevRenderControl。
/// </summary>
public sealed class SevScriptRenderManager : ISevScriptRenderSink
{
	private static readonly SevScriptRenderManager _instance = new SevScriptRenderManager();

	private readonly object _sync = new object();
	private ISevScriptRenderSink _renderControl;

	static SevScriptRenderManager()
	{
		SevScriptRenderTransport.Received += OnTransportReceived;
	}

	private SevScriptRenderManager()
	{
	}

	public static SevScriptRenderManager Instance => _instance;

	/// <summary>对应原厂 <c>renderControl != null</c>（RenderManager.cs:39）。</summary>
	public bool HasRenderControl
	{
		get { lock (_sync) { return _renderControl != null; } }
	}

	/// <summary>渲染控件挂载状态变化，参数页据此调整左右栏宽度。</summary>
	public event Action RenderControlChanged;

	/// <summary>原厂 <c>SetRenderControl</c>（RenderManager.cs:31-34；ShellRun.xaml.cs:415/471）。</summary>
	public void SetRenderControl(ISevScriptRenderSink control)
	{
		lock (_sync)
		{
			_renderControl = control;
		}
		RenderControlChanged?.Invoke();
	}

	/// <summary>显示图像（原厂 <c>RenderManager.ShowImage</c>，RenderManager.cs:36-63）。</summary>
	public bool ShowImage(int width, int height, byte[] buffer, string format)
	{
		if (width <= 0 || height <= 0 || buffer == null)
		{
			return false;
		}
		ScriptRenderCommandDto command = new ScriptRenderCommandDto
		{
			Kind = ScriptRenderCommandDto.ImageKind,
			Width = width,
			Height = height,
			Buffer = buffer,
			Format = format ?? "Gray8"
		};
		return Dispatch(command);
	}

	/// <summary>绘制图形（原厂 <c>IRender.DrawShape(object)</c>，IRender.cs:11）。</summary>
	public bool DrawShape(object shape)
	{
		ScriptRenderCommandDto command = ScriptRenderCommandDto.FromShape(shape);
		return command != null && Dispatch(command);
	}

	private bool Dispatch(ScriptRenderCommandDto command)
	{
		ISevScriptRenderSink sink;
		lock (_sync)
		{
			sink = _renderControl;
		}

		// 进程内已有参数页控件：照搬原厂直连（RenderManager.cs:36-63）。
		if (sink != null)
		{
			return Deliver(sink, command);
		}

		// 服务端进程：经平台推送帧回灌客户端，客户端再走同一契约。
		try
		{
			return SevScriptRenderTransport.Publish(JsonSerializer.Serialize(command));
		}
		catch (Exception ex)
		{
			LogHelper.Error("脚本渲染命令回灌客户端失败：" + ex.Message);
			return false;
		}
	}

	private static void OnTransportReceived(string json)
	{
		ScriptRenderCommandDto command;
		try
		{
			command = JsonSerializer.Deserialize<ScriptRenderCommandDto>(json);
		}
		catch (Exception ex)
		{
			LogHelper.Error("脚本渲染命令反序列化失败：" + ex.Message);
			return;
		}
		if (command == null)
		{
			return;
		}
		ISevScriptRenderSink sink;
		lock (_instance._sync)
		{
			sink = _instance._renderControl;
		}
		if (sink != null)
		{
			Deliver(sink, command);
		}
	}

	private static bool Deliver(ISevScriptRenderSink sink, ScriptRenderCommandDto command)
	{
		try
		{
			if (string.Equals(command.Kind, ScriptRenderCommandDto.ImageKind, StringComparison.Ordinal))
			{
				return sink.ShowImage(command.Width, command.Height, command.Buffer, command.Format);
			}
			object shape = command.ToShape();
			return shape != null && sink.DrawShape(shape);
		}
		catch (Exception ex)
		{
			LogHelper.Error("脚本渲染命令送达渲染控件失败：" + ex.Message);
			return false;
		}
	}

	/// <summary>
	/// 渲染命令的跨进程载荷。字段逐项对应 ScriptRenderManager 构造的形状，
	/// 客户端按同一字段还原同一 <c>SunEyeVision.Data.ShapeDefine</c> 对象。
	/// </summary>
	internal sealed class ScriptRenderCommandDto
	{
		internal const string ImageKind = "Image";
		internal const string ShapeKind = "Shape";

		public string Kind { get; set; }
		public int Width { get; set; }
		public int Height { get; set; }
		public byte[] Buffer { get; set; }
		public string Format { get; set; }
		public string ShapeType { get; set; }
		public float CenterX { get; set; }
		public float CenterY { get; set; }
		public float X { get; set; }
		public float Y { get; set; }
		public float X2 { get; set; }
		public float Y2 { get; set; }
		public float Radius1 { get; set; }
		public float Radius2 { get; set; }
		public float WidthValue { get; set; }
		public float HeightValue { get; set; }
		public float Angle { get; set; }
		public float StartAngle { get; set; }
		public float AngleRange { get; set; }
		public double Opacity { get; set; }
		public double Thickness { get; set; }
		public string Color { get; set; }
		public string FillColor { get; set; }
		public string NgColor { get; set; }
		public bool ThroughLine { get; set; }
		public string Content { get; set; }
		public int FontSize { get; set; }
		public double[] PointsX { get; set; }
		public double[] PointsY { get; set; }
		public byte[] Binary { get; set; }

		internal static ScriptRenderCommandDto FromShape(object shape)
		{
			if (shape == null)
			{
				return null;
			}
			ScriptRenderCommandDto dto = new ScriptRenderCommandDto { Kind = ShapeKind };
			if (shape is DataPoint point)
			{
				dto.ShapeType = nameof(DataPoint);
				dto.CenterX = point.CenterX;
				dto.CenterY = point.CenterY;
			}
			else if (shape is DataLine line)
			{
				dto.ShapeType = nameof(DataLine);
				dto.X = line.StartLineX;
				dto.Y = line.StartLineY;
				dto.X2 = line.EndLineX;
				dto.Y2 = line.EndLineY;
				dto.ThroughLine = line.IsThroughLine;
			}
			else if (shape is DataCircle circle)
			{
				dto.ShapeType = nameof(DataCircle);
				dto.CenterX = circle.CenterX;
				dto.CenterY = circle.CenterY;
				dto.Radius1 = circle.MajorRadius;
				dto.Radius2 = circle.MinorRadius;
			}
			else if (shape is DataAnnular annular)
			{
				dto.ShapeType = nameof(DataAnnular);
				dto.CenterX = annular.CenterX;
				dto.CenterY = annular.CenterY;
				dto.Radius1 = annular.InnerRadius;
				dto.Radius2 = annular.OuterRadius;
				dto.StartAngle = annular.StartAngle;
				dto.AngleRange = annular.AngleRange;
			}
			else if (shape is DataRect rect)
			{
				dto.ShapeType = nameof(DataRect);
				dto.CenterX = rect.CenterX;
				dto.CenterY = rect.CenterY;
				dto.WidthValue = rect.Width;
				dto.HeightValue = rect.Height;
				dto.Angle = rect.Angle;
			}
			else if (shape is DataEllipse ellipse)
			{
				dto.ShapeType = nameof(DataEllipse);
				dto.CenterX = ellipse.CenterX;
				dto.CenterY = ellipse.CenterY;
				dto.Radius1 = ellipse.MajorRadius;
				dto.Radius2 = ellipse.MinorRadius;
				dto.Angle = ellipse.Angle;
			}
			else if (shape is DataPolygon polygon)
			{
				dto.ShapeType = nameof(DataPolygon);
				dto.PointsX = new double[polygon.PolygonPoints.Count];
				dto.PointsY = new double[polygon.PolygonPoints.Count];
				for (int i = 0; i < polygon.PolygonPoints.Count; i++)
				{
					dto.PointsX[i] = polygon.PolygonPoints[i].X;
					dto.PointsY[i] = polygon.PolygonPoints[i].Y;
				}
			}
			else if (shape is DataText text)
			{
				dto.ShapeType = nameof(DataText);
				dto.Content = text.Content;
				dto.X = text.PositionX;
				dto.Y = text.PositionY;
				dto.FontSize = text.FontSize;
			}
			else if (shape is DataOutlinePoint outline)
			{
				dto.ShapeType = nameof(DataOutlinePoint);
				dto.Binary = outline.BinaryPointData;
				dto.NgColor = outline.NgColorA;
			}
			else
			{
				return null;
			}
			dto.Opacity = shape is DataShape style ? style.Opacity : 0d;
			dto.Thickness = shape is DataShape stroke ? stroke.StrokeThickness : 0d;
			dto.Color = shape is DataShape color ? color.Color : null;
			dto.FillColor = shape is DataShape fill ? fill.FillColor : null;
			return dto;
		}

		internal object ToShape()
		{
			DataShape shape;
			switch (ShapeType)
			{
				case nameof(DataPoint):
					shape = new DataPoint { CenterX = CenterX, CenterY = CenterY };
					break;
				case nameof(DataLine):
					shape = new DataLine
					{
						StartLineX = X, StartLineY = Y, EndLineX = X2, EndLineY = Y2,
						IsThroughLine = ThroughLine
					};
					break;
				case nameof(DataCircle):
					shape = new DataCircle { CenterX = CenterX, CenterY = CenterY, MajorRadius = Radius1, MinorRadius = Radius2 };
					break;
				case nameof(DataAnnular):
					shape = new DataAnnular
					{
						CenterX = CenterX, CenterY = CenterY, InnerRadius = Radius1, OuterRadius = Radius2,
						StartAngle = StartAngle, AngleRange = AngleRange
					};
					break;
				case nameof(DataRect):
					shape = new DataRect
					{
						CenterX = CenterX, CenterY = CenterY, Width = WidthValue, Height = HeightValue, Angle = Angle
					};
					break;
				case nameof(DataEllipse):
					shape = new DataEllipse
					{
						CenterX = CenterX, CenterY = CenterY, MajorRadius = Radius1, MinorRadius = Radius2, Angle = Angle
					};
					break;
				case nameof(DataPolygon):
					DataPolygon polygon = new DataPolygon();
					if (PointsX != null && PointsY != null && PointsX.Length == PointsY.Length)
					{
						for (int i = 0; i < PointsX.Length; i++)
						{
							polygon.PolygonPoints.Add(new System.Windows.Point(PointsX[i], PointsY[i]));
						}
					}
					shape = polygon;
					break;
				case nameof(DataText):
					shape = new DataText { Content = Content, PositionX = X, PositionY = Y, FontSize = FontSize };
					break;
				case nameof(DataOutlinePoint):
					return new DataOutlinePoint { BinaryPointData = Binary, NgColorA = NgColor };
				default:
					return null;
			}
			shape.Opacity = Opacity;
			shape.StrokeThickness = Thickness;
			shape.Color = Color;
			shape.FillColor = FillColor;
			return shape;
		}
	}
}
