using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace SunEyeVision.WpfCustomPlot.Draw;

internal class Drawer
{
	private PathGeometry pathGeometry = new PathGeometry();

	private Pen drawerPen = new Pen();

	private Pen weightPen = new Pen();

	private Brush fillBrush;

	private List<PlotPoint> overPoints = new List<PlotPoint>();

	private List<PlotPoint> points = new List<PlotPoint>();

	private List<PlotPoint> lines = new List<PlotPoint>();

	private List<CrossPoint> crossPoints = new List<CrossPoint>();

	private List<CirclePoint> circleShapes = new List<CirclePoint>();

	private List<RectPoint> rectShapes = new List<RectPoint>();

	private List<PolygonPoint> polygonShapes = new List<PolygonPoint>();

	private List<LinePoint> lineShapes = new List<LinePoint>();

	private List<TextPoint> textShapes = new List<TextPoint>();

	public double upper;

	public double lower;

	public bool isLimit;

	public Drawer()
	{
		pathGeometry.Figures = new PathFigureCollection();
		drawerPen.Brush = new SolidColorBrush(Color.FromRgb(200, 200, 200));
	}

	internal void Clear()
	{
		pathGeometry.Figures.Clear();
		points.Clear();
		lines.Clear();
		crossPoints.Clear();
		circleShapes.Clear();
		rectShapes.Clear();
		polygonShapes.Clear();
		lineShapes.Clear();
		textShapes.Clear();
		overPoints.Clear();
	}

	internal void AddFigure(PathFigure pathFigure)
	{
		pathGeometry.Figures.Add(pathFigure);
	}

	internal void AddGeometry(Geometry geometry)
	{
		pathGeometry.AddGeometry(geometry);
	}

	internal void AddCrossPoint(List<CrossPoint> pointList)
	{
		crossPoints.AddRange(pointList);
	}

	internal void AddCircle(List<CirclePoint> pointList)
	{
		circleShapes.AddRange(pointList);
	}

	internal void AddRect(List<RectPoint> pointList)
	{
		rectShapes.AddRange(pointList);
	}

	internal void AddPolygon(List<PolygonPoint> pointList)
	{
		polygonShapes.AddRange(pointList);
	}

	internal void AddShapeLine(List<LinePoint> pointList)
	{
		lineShapes.AddRange(pointList);
	}

	internal void AddText(List<TextPoint> pointList)
	{
		textShapes.AddRange(pointList);
	}

	internal void AddLine(List<PlotPoint> pointList)
	{
		lines.AddRange(pointList);
	}

	internal void AddPoint(List<PlotPoint> pointList)
	{
		points.AddRange(pointList);
	}

	internal void AddOverPoint(List<PlotPoint> pointList)
	{
		overPoints.AddRange(pointList);
	}

	internal void SetPen(Pen pen)
	{
		drawerPen = pen;
	}

	internal Pen GetPen()
	{
		return drawerPen;
	}

	internal void SetBrush(Brush brush)
	{
		fillBrush = brush;
	}

	public void SetIsLimit(bool isLimit)
	{
		this.isLimit = isLimit;
	}

	public void SetUpper(double upper)
	{
		this.upper = upper;
	}

	public void SetLower(double lower)
	{
		this.lower = lower;
	}

	internal void SetWeightPen(Pen pen)
	{
		weightPen = pen;
	}

	internal void Draw(DrawingContext dc)
	{
		drawerPen.Freeze();
		weightPen.Freeze();
		dc.DrawGeometry(fillBrush, drawerPen, pathGeometry);
		for (int i = 0; i < Enumerable.Count(points); i++)
		{
			PlotPoint plotPoint = points[i];
			if (overPoints.Contains(plotPoint))
			{
				dc.DrawLine(point0: new Point(plotPoint.x, plotPoint.y), point1: new Point(plotPoint.x + 1.0, plotPoint.y + 1.0), pen: weightPen);
				continue;
			}
			dc.DrawLine(point0: new Point(plotPoint.x, plotPoint.y), point1: new Point(plotPoint.x + 1.0, plotPoint.y + 1.0), pen: drawerPen);
		}
		for (int j = 0; j < Enumerable.Count(lines) - 1; j++)
		{
			if (lines[j].isOverRange || lines[j + 1].isOverRange)
			{
				continue;
			}
			if (isLimit)
			{
				PlotPoint plotPoint2 = lines[j];
				PlotPoint plotPoint3 = lines[j + 1];
				LineFormula.CalLineFormula((float)plotPoint2.x, (float)plotPoint2.y, (float)plotPoint3.x, (float)plotPoint3.y, out var A, out var B, out var C);
				if (plotPoint2.sorceY > upper)
				{
					if (plotPoint3.sorceY > upper)
					{
						dc.DrawLine(point0: new Point(plotPoint2.x, plotPoint2.y), point1: new Point(plotPoint3.x, plotPoint3.y), pen: weightPen);
					}
					else if (plotPoint3.sorceY < upper && plotPoint3.sorceY > lower)
					{
						LineFormula.CalLineXByY(A, B, C, (float)upper, out var x);
						Point point = new Point(plotPoint2.x, plotPoint2.y);
						Point point2 = new Point(x, upper);
						Point point3 = new Point(plotPoint3.x, plotPoint3.y);
						dc.DrawLine(weightPen, point, point2);
						dc.DrawLine(drawerPen, point2, point3);
					}
					else
					{
						LineFormula.CalLineXByY(A, B, C, (float)upper, out var x2);
						LineFormula.CalLineXByY(A, B, C, (float)lower, out var x3);
						Point point4 = new Point(plotPoint2.x, plotPoint2.y);
						Point point5 = new Point(x2, upper);
						Point point6 = new Point(x3, lower);
						Point point7 = new Point(plotPoint3.x, plotPoint3.y);
						dc.DrawLine(weightPen, point4, point5);
						dc.DrawLine(drawerPen, point5, point6);
						dc.DrawLine(weightPen, point6, point7);
					}
				}
				else if (plotPoint2.sorceY < upper && plotPoint2.sorceY > lower)
				{
					if (plotPoint3.sorceY > upper)
					{
						LineFormula.CalLineXByY(A, B, C, (float)upper, out var x4);
						Point point8 = new Point(plotPoint2.x, plotPoint2.y);
						Point point9 = new Point(x4, upper);
						Point point10 = new Point(plotPoint3.x, plotPoint3.y);
						dc.DrawLine(weightPen, point8, point9);
						dc.DrawLine(drawerPen, point9, point10);
					}
					else if (plotPoint3.sorceY < upper && plotPoint3.sorceY > lower)
					{
						dc.DrawLine(point0: new Point(plotPoint2.x, plotPoint2.y), point1: new Point(plotPoint3.x, plotPoint3.y), pen: weightPen);
					}
					else
					{
						LineFormula.CalLineXByY(A, B, C, (float)lower, out var x5);
						Point point11 = new Point(plotPoint2.x, plotPoint2.y);
						Point point12 = new Point(x5, lower);
						Point point13 = new Point(plotPoint3.x, plotPoint3.y);
						dc.DrawLine(weightPen, point11, point12);
						dc.DrawLine(drawerPen, point12, point13);
					}
				}
				else if (plotPoint3.sorceY > upper)
				{
					LineFormula.CalLineXByY(A, B, C, (float)lower, out var x6);
					LineFormula.CalLineXByY(A, B, C, (float)upper, out var x7);
					Point point14 = new Point(plotPoint2.x, plotPoint2.y);
					Point point15 = new Point(x6, lower);
					Point point16 = new Point(x7, upper);
					Point point17 = new Point(plotPoint3.x, plotPoint3.y);
					dc.DrawLine(weightPen, point14, point15);
					dc.DrawLine(drawerPen, point15, point16);
					dc.DrawLine(weightPen, point16, point17);
				}
				else if (!(plotPoint3.sorceY < upper) || !(plotPoint3.sorceY > lower))
				{
					dc.DrawLine(point0: new Point(plotPoint2.x, plotPoint2.y), point1: new Point(plotPoint3.x, plotPoint3.y), pen: weightPen);
				}
				else
				{
					LineFormula.CalLineXByY(A, B, C, (float)lower, out var x8);
					Point point18 = new Point(plotPoint2.x, plotPoint2.y);
					Point point19 = new Point(x8, lower);
					Point point20 = new Point(plotPoint3.x, plotPoint3.y);
					dc.DrawLine(weightPen, point18, point19);
					dc.DrawLine(drawerPen, point19, point20);
				}
			}
			else
			{
				dc.DrawLine(point0: new Point(lines[j].x, lines[j].y), point1: new Point(lines[j + 1].x, lines[j + 1].y), pen: drawerPen);
			}
		}
		for (int k = 0; k < Enumerable.Count(crossPoints); k++)
		{
			CrossPoint crossPoint = crossPoints[k];
			if (crossPoint == null)
			{
				continue;
			}
			dc.PushOpacity(crossPoint.opacity);
			Point point21 = new Point(crossPoint.x - (double)crossPoint.len, crossPoint.y);
			Point point22 = new Point(crossPoint.x + (double)crossPoint.len, crossPoint.y);
			Point point23 = new Point(crossPoint.x, crossPoint.y - (double)crossPoint.len);
			Point point24 = new Point(crossPoint.x, crossPoint.y + (double)crossPoint.len);
			Pen pen = drawerPen;
			if (!string.IsNullOrEmpty(crossPoint.color))
			{
				try
				{
					pen = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString(crossPoint.color)), QCPParam._instrance.pm * crossPoint.strokeThickness);
				}
				catch (Exception)
				{
				}
			}
			dc.DrawLine(pen, point21, point22);
			dc.DrawLine(pen, point23, point24);
			dc.Pop();
		}
		for (int l = 0; l < Enumerable.Count(circleShapes); l++)
		{
			CirclePoint circleshape = circleShapes[l];
			CirclePoint circlePoint = circleshape;
			if (circlePoint == null || circlePoint.plotShapeType != PlotShapeTypeEnum.CircleCenterPoint)
			{
				continue;
			}
			IEnumerable<CirclePoint> source = circleShapes.Where((CirclePoint c) => c.CircleID == circleshape.CircleID && c.plotShapeType == PlotShapeTypeEnum.CircleCornerPoint);
			CirclePoint circlePoint2 = circleShapes.Where((CirclePoint c) => c.CircleID == circleshape.CircleID && c.plotShapeType == PlotShapeTypeEnum.CircleCenterPoint).FirstOrDefault();
			if (source.Count() != 4)
			{
				continue;
			}
			CirclePoint circlePoint3 = source.First((CirclePoint c) => c.CircleSeq == "1");
			CirclePoint circlePoint4 = source.First((CirclePoint c) => c.CircleSeq == "2");
			CirclePoint circlePoint5 = source.First((CirclePoint c) => c.CircleSeq == "3");
			CirclePoint circlePoint6 = source.First((CirclePoint c) => c.CircleSeq == "4");
			if (circlePoint3 == null || circlePoint4 == null || circlePoint5 == null || circlePoint6 == null)
			{
				continue;
			}
			dc.PushOpacity(circleshape.opacity);
			Pen pen2 = drawerPen;
			Brush brush = fillBrush;
			if (!string.IsNullOrEmpty(circlePoint2.color))
			{
				try
				{
					pen2 = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString(circlePoint2.color)), QCPParam._instrance.pm * circleshape.strokeThickness);
				}
				catch (Exception)
				{
				}
			}
			if (!string.IsNullOrEmpty(circleshape.fillColor))
			{
				try
				{
					brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(circleshape.fillColor));
				}
				catch (Exception)
				{
				}
			}
			EllipseGeometry geometry = new EllipseGeometry(new Point(circleshape.x, circleshape.y), Math.Abs(circlePoint4.x - circlePoint3.x) / 2.0, Math.Abs(circlePoint6.y - circlePoint3.y) / 2.0);
			dc.DrawGeometry(brush, pen2, geometry);
			dc.Pop();
		}
		for (int num = 0; num < Enumerable.Count(rectShapes); num++)
		{
			RectPoint rectShape = rectShapes[num];
			RectPoint rectPoint = rectShape;
			if (rectPoint == null || rectPoint.plotShapeType != PlotShapeTypeEnum.RectCenterPoint)
			{
				continue;
			}
			IEnumerable<RectPoint> source2 = rectShapes.Where((RectPoint c) => c.RectID == rectShape.RectID && c.plotShapeType == PlotShapeTypeEnum.RectAnglePoint);
			if (source2.Count() != 4)
			{
				continue;
			}
			RectPoint rectPoint2 = source2.First((RectPoint c) => c.RectSeq == "1");
			RectPoint rectPoint3 = source2.First((RectPoint c) => c.RectSeq == "2");
			RectPoint rectPoint4 = source2.First((RectPoint c) => c.RectSeq == "3");
			RectPoint rectPoint5 = source2.First((RectPoint c) => c.RectSeq == "4");
			if (rectPoint2 == null || rectPoint3 == null || rectPoint4 == null || rectPoint5 == null)
			{
				continue;
			}
			dc.PushOpacity(rectShape.opacity);
			Pen pen3 = drawerPen;
			Brush brush2 = fillBrush;
			if (!string.IsNullOrEmpty(rectShape.color))
			{
				try
				{
					pen3 = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString(rectShape.color)), QCPParam._instrance.pm * rectShape.strokeThickness);
				}
				catch (Exception)
				{
				}
			}
			if (!string.IsNullOrEmpty(rectShape.fillColor))
			{
				try
				{
					brush2 = new SolidColorBrush((Color)ColorConverter.ConvertFromString(rectShape.fillColor));
				}
				catch (Exception)
				{
				}
			}
			Point point25 = new Point(rectPoint2.x, rectPoint2.y);
			Point point26 = new Point(rectPoint3.x, rectPoint3.y);
			Point point27 = new Point(rectPoint4.x, rectPoint4.y);
			Point point28 = new Point(rectPoint5.x, rectPoint5.y);
			List<PathSegment> list = new List<PathSegment>();
			LineSegment item = new LineSegment(point25, isStroked: true);
			LineSegment item2 = new LineSegment(point26, isStroked: true);
			LineSegment item3 = new LineSegment(point27, isStroked: true);
			LineSegment item4 = new LineSegment(point28, isStroked: true);
			list.Add(item);
			list.Add(item2);
			list.Add(item3);
			list.Add(item4);
			PathFigure item5 = new PathFigure(point25, list, closed: true);
			List<PathFigure> list2 = new List<PathFigure>();
			list2.Add(item5);
			PathGeometry geometry2 = new PathGeometry(list2);
			dc.DrawGeometry(brush2, pen3, geometry2);
			dc.Pop();
		}
		for (int num2 = 0; num2 < Enumerable.Count(polygonShapes); num2++)
		{
			PolygonPoint polygonShape = polygonShapes[num2];
			if (polygonShape.plotShapeType != PlotShapeTypeEnum.PolygonFirstPoint)
			{
				continue;
			}
			List<PolygonPoint> list3 = (from c in polygonShapes
				where c.PolygonID == polygonShape.PolygonID
				orderby c.PolygonSeq
				select c).ToList();
			PolygonPoint polygonPoint = polygonShapes.Where((PolygonPoint c) => c.PolygonID == polygonShape.PolygonID && c.plotShapeType == PlotShapeTypeEnum.PolygonFirstPoint).FirstOrDefault();
			if (Enumerable.Count(list3) < 3)
			{
				continue;
			}
			dc.PushOpacity(polygonPoint.opacity);
			Pen pen4 = drawerPen;
			Brush brush3 = fillBrush;
			if (!string.IsNullOrEmpty(polygonPoint.color))
			{
				try
				{
					pen4 = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString(polygonPoint.color)), QCPParam._instrance.pm * polygonPoint.strokeThickness);
				}
				catch (Exception)
				{
				}
			}
			if (!string.IsNullOrEmpty(polygonShape.fillColor))
			{
				try
				{
					brush3 = new SolidColorBrush((Color)ColorConverter.ConvertFromString(polygonPoint.fillColor));
				}
				catch (Exception)
				{
				}
			}
			List<PathSegment> list4 = new List<PathSegment>();
			List<PathFigure> list5 = new List<PathFigure>();
			for (int num3 = 0; num3 < Enumerable.Count(list3); num3++)
			{
				Point point29 = new Point(list3[num3].x, list3[num3].y);
				LineSegment item6 = new LineSegment(point29, isStroked: true);
				list4.Add(item6);
			}
			PathFigure item7 = new PathFigure(new Point(list3[0].x, list3[0].y), list4, closed: true);
			list5.Add(item7);
			PathGeometry geometry3 = new PathGeometry(list5);
			dc.DrawGeometry(brush3, pen4, geometry3);
			dc.Pop();
		}
		for (int num4 = 0; num4 < Enumerable.Count(lineShapes); num4++)
		{
			LinePoint lineShape = lineShapes[num4];
			if (lineShape.plotShapeType != PlotShapeTypeEnum.LineStartPoint)
			{
				continue;
			}
			List<LinePoint> list6 = lineShapes.Where((LinePoint c) => c.LineID == lineShape.LineID).ToList();
			if (Enumerable.Count(list6) != 2)
			{
				continue;
			}
			dc.PushOpacity(list6[0].opacity);
			Pen pen5 = drawerPen;
			Brush brush4 = fillBrush;
			if (!string.IsNullOrEmpty(list6[0].color))
			{
				try
				{
					pen5 = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString(list6[0].color)), QCPParam._instrance.pm * lineShape.strokeThickness);
				}
				catch (Exception)
				{
				}
			}
			if (!string.IsNullOrEmpty(list6[0].fillColor))
			{
				try
				{
					brush4 = new SolidColorBrush((Color)ColorConverter.ConvertFromString(list6[0].fillColor));
				}
				catch (Exception)
				{
				}
			}
			dc.DrawLine(pen5, new Point(list6[0].x, list6[0].y), new Point(list6[1].x, list6[1].y));
			dc.Pop();
		}
		DrawText(dc);
	}

	private void DrawText(DrawingContext dc)
	{
		if (Enumerable.Count(textShapes) > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Brush foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(textShapes[0].color));
			double fontSize = textShapes[0].fontSize;
			double opacity = textShapes[0].opacity;
			Point origin = new Point(textShapes[0].x, textShapes[0].y);
			for (int i = 0; i < Enumerable.Count(textShapes); i++)
			{
				TextPoint textPoint = textShapes[i];
				stringBuilder.Append(textPoint.showText);
				stringBuilder.Append("\n");
			}
			dc.PushOpacity(opacity);
			FormattedText formattedText = new FormattedText(stringBuilder.ToString(), CultureInfo.GetCultureInfo("en-us"), FlowDirection.LeftToRight, new Typeface("Ubuntu"), fontSize, foreground);
			dc.DrawText(formattedText, origin);
			dc.Pop();
		}
	}
}
