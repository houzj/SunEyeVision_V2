using System;
using System.Windows;
using System.Windows.Threading;
using Apps.Data;
using Apps.Data.ShapeDefine;
using UIVersionControlManager;

namespace Script.Render;

public class RenderManager
{
	private object renderControl;

	private const int MinPointNumOfPolygon = 3;

	private static readonly RenderManager instance;

	public static RenderManager Instance => instance;

	public bool IsForbiddenRender => UIVersionControlManagerCS.IsDongleLowerThanConfig(UIVersionControlManagerCS.ProLevel);

	static RenderManager()
	{
		instance = new RenderManager();
	}

	private RenderManager()
	{
	}

	public void SetRenderControl(object control)
	{
		renderControl = control;
	}

	public bool ShowImage(int width, int height, byte[] buffer, string format)
	{
		bool result = false;
		IRender render = renderControl as IRender;
		if (render != null && render.Dispatcher is Dispatcher dispatcher)
		{
			if (width > 0 && height > 0 && buffer != null)
			{
				if (format.Equals("Gray8"))
				{
					if (buffer.Length == width * height)
					{
						result = true;
					}
				}
				else if (buffer.Length == 3 * width * height)
				{
					result = true;
				}
			}
			dispatcher.BeginInvoke((Action)(() =>
			{
				ImageData image = new ImageData(width, height, buffer, format);
				render.Image = image;
			}));
		}
		return result;
	}

	public bool DrawPoint(float fPointX, float fPointY, string strColor, double dThickness, double dOpacity)
	{
		bool result = false;
		IRender render = renderControl as IRender;
		if (render != null && render.Dispatcher is Dispatcher dispatcher)
		{
			result = true;
			dispatcher.BeginInvoke((Action)(() =>
			{
				Apps.Data.ShapeDefine.Point shape = new Apps.Data.ShapeDefine.Point
				{
					CenterX = fPointX,
					CenterY = fPointY,
					Opacity = dOpacity,
					StrokeThickness = dThickness,
					Color = strColor
				};
				render.DrawShape(shape);
			}));
		}
		return result;
	}

	public bool DrawLine(float fStartPointX, float fStartPointY, float fEndPointX, float fEndPointY, string strColor, double dThickness, double dOpacity, bool bIsThroughLine)
	{
		bool result = false;
		IRender render = renderControl as IRender;
		if (render != null && render.Dispatcher is Dispatcher dispatcher)
		{
			result = true;
			dispatcher.BeginInvoke((Action)(() =>
			{
				Line shape = new Line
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
				render.DrawShape(shape);
			}));
		}
		return result;
	}

	public bool DrawCircle(float fCenterX, float fCenterY, float fRadius, string strColor, string strFillColor, double dThickness, double dOpacity)
	{
		bool result = false;
		IRender render = renderControl as IRender;
		if (render != null && render.Dispatcher is Dispatcher dispatcher)
		{
			result = true;
			dispatcher.BeginInvoke((Action)(() =>
			{
				Circle shape = new Circle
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
				render.DrawShape(shape);
			}));
		}
		return result;
	}

	public bool DrawAnnular(float fCenterX, float fCenterY, float fInnerRadius, float fOuterRadius, float fStartAngle, float fAngleExtend, string strColor, string strFillColor, double dThickness, double dOpacity)
	{
		bool result = false;
		IRender render = renderControl as IRender;
		if (render != null && render.Dispatcher is Dispatcher dispatcher)
		{
			result = true;
			dispatcher.BeginInvoke((Action)(() =>
			{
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
				render.DrawShape(shape);
			}));
		}
		return result;
	}

	public bool DrawRect(float fCenterX, float fCenterY, float fWidth, float fHeight, float fAngle, string strColor, string strFillColor, double dThickness, double dOpacity)
	{
		bool result = false;
		IRender render = renderControl as IRender;
		if (render != null && render.Dispatcher is Dispatcher dispatcher)
		{
			result = true;
			dispatcher.BeginInvoke((Action)(() =>
			{
				Apps.Data.ShapeDefine.Rect shape = new Apps.Data.ShapeDefine.Rect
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
				render.DrawShape(shape);
			}));
		}
		return result;
	}

	public bool DrawEllipse(float fCenterX, float fCenterY, float fMajorRadius, float fMinorRadius, float fAngle, string strColor, string strFillColor, double dThickness, double dOpacity)
	{
		bool result = false;
		IRender render = renderControl as IRender;
		if (render != null && render.Dispatcher is Dispatcher dispatcher)
		{
			result = true;
			dispatcher.BeginInvoke((Action)(() =>
			{
				Ellipse shape = new Ellipse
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
				render.DrawShape(shape);
			}));
		}
		return result;
	}

	public bool DrawPolygon(float[] fPointXArray, float[] fPointYArray, string strColor, string strFillColor, double dThickness, double dOpacity)
	{
		if (fPointXArray == null || fPointYArray == null || fPointXArray.Length != fPointYArray.Length || fPointXArray.Length < 3)
		{
			return false;
		}
		bool result = false;
		IRender render = renderControl as IRender;
		if (render != null && render.Dispatcher is Dispatcher dispatcher)
		{
			result = true;
			dispatcher.BeginInvoke((Action)(() =>
			{
				Polygon polygon = new Polygon();
				for (int i = 0; i < fPointXArray.Length; i++)
				{
					System.Windows.Point item = new System.Windows.Point
					{
						X = fPointXArray[i],
						Y = fPointYArray[i]
					};
					polygon.PolygonPoints.Add(item);
				}
				polygon.Opacity = dOpacity;
				polygon.StrokeThickness = dThickness;
				polygon.Color = strColor;
				polygon.FillColor = strFillColor;
				render.DrawShape(polygon);
			}));
		}
		return result;
	}

	public bool DrawText(string strContent, float fPositionX, float fPositionY, string strColor, int nFontSize, double dOpacity)
	{
		bool result = false;
		IRender render = renderControl as IRender;
		if (render != null && render.Dispatcher is Dispatcher dispatcher)
		{
			result = true;
			dispatcher.BeginInvoke((Action)(() =>
			{
				Text shape = new Text
				{
					Content = strContent,
					PositionX = fPositionX,
					PositionY = fPositionY,
					FontSize = nFontSize,
					Opacity = dOpacity,
					Color = strColor
				};
				render.DrawShape(shape);
			}));
		}
		return result;
	}

	public bool DrawPointset(byte[] byteArray, string strColor, double dThickness, double dOpacity)
	{
		if (byteArray == null || byteArray.Length == 0)
		{
			return false;
		}
		bool result = false;
		IRender render = renderControl as IRender;
		if (render != null && render.Dispatcher is Dispatcher dispatcher)
		{
			result = true;
			Outlinepoint outlinePoint = new Outlinepoint();
			outlinePoint.BinaryPointData = byteArray;
			outlinePoint.Opacity = dOpacity;
			outlinePoint.StrokeThickness = dThickness;
			outlinePoint.Color = strColor;
			outlinePoint.NgColorA = "#ff0000";
			dispatcher.BeginInvoke((Action)(() =>
			{
				render.DrawShape(outlinePoint);
			}));
		}
		return result;
	}

	public bool CheckVersion()
	{
		if (IsForbiddenRender)
		{
			IRender render = renderControl as IRender;
			if (render != null && render.Dispatcher is Dispatcher dispatcher)
			{
				dispatcher.BeginInvoke((Action)(() =>
				{
					render.ShowVersionWarn();
				}));
			}
		}
		return IsForbiddenRender;
	}
}
