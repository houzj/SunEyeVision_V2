using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using SunEyeVision.WpfCustomPlot.Draw;
using SunEyeVision.WpfCustomPlot.PlotBaseData;

namespace SunEyeVision.WpfCustomPlot;

public class WCPGraph
{
	public bool isSelected = true;

	public bool isNearest = true;

	public bool isNeedTimerDraw = false;

	public int MaxCount = 100000;

	private List<WCPGraphData> wCPGraphDatas = new List<WCPGraphData>();

	private Drawer drawer_Scatters = new Drawer();

	private Drawer drawer_Line = new Drawer();

	private Drawer drawer_RectText = new Drawer();

	private Drawer drawer_RectPoint = new Drawer();

	private Drawer drawer_CrossPoint = new Drawer();

	private Drawer drawer_RectShapePoint = new Drawer();

	private Drawer drawer_CircleShapePoint = new Drawer();

	private Drawer drawer_PolygonShapePoint = new Drawer();

	private Drawer drawer_LineShapePoint = new Drawer();

	private Drawer drawer_TextShapePoint = new Drawer();

	private Drawer drawer_MicroPoints = new Drawer();

	private Pen pen_Scatters = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#139833")), QCPParam._instrance.pm);

	private Pen pen_Line = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00FF00")), QCPParam._instrance.pm);

	private Pen pen_Line_Weight = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF")), QCPParam._instrance.pm);

	private Pen pen_RectText = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF")), QCPParam._instrance.pm);

	private Pen pen_RectPoint = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F76900")), QCPParam._instrance.pm);

	private Pen pen_drawer_CrossPoint = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000")), QCPParam._instrance.pm * 3.0);

	private Pen pen_drawer_RectShapePoint = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000")), QCPParam._instrance.pm * 3.0);

	private Pen pen_drawer_CircleShapePoint = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000")), QCPParam._instrance.pm * 3.0);

	private Pen pen_drawer_PolygonShapePoint = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000")), QCPParam._instrance.pm * 3.0);

	private Pen pen_drawer_LineShapePoint = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000")), QCPParam._instrance.pm * 3.0);

	private Pen pen_drawer_TextShapePoint = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000")), QCPParam._instrance.pm * 3.0);

	private WCPAxis mKeyAxis;

	private WCPAxis mValueAxis;

	private WCustomPolt mWCustomPolt;

	private List<PlotPoint> curDrawPoints = new List<PlotPoint>();

	private DrawShowTypeEnum drawShowType = DrawShowTypeEnum.All;

	private bool isDrawCrossPointEnable = false;

	private bool isDrawRectShapePointEnable = false;

	private bool isDrawCircleShapePointEnable = false;

	private bool isDrawPolygonShapePointEnable = false;

	private bool isDrawLineShapePointEnable = false;

	private bool isDrawTextShapePointEnable = false;

	private bool isDrawMicroPointEnable = false;

	public double upper;

	public double lower;

	public string ranColor;

	public bool isLimit;

	private double halfThickness = QCPParam._instrance.halfThickness;

	internal double rangeCount;

	internal int nearestIndex = -1;

	private int mScatterSkip = 0;

	private bool mAdaptiveSampling = true;

	private double pm => QCPParam._instrance.pm;

	internal PlotPoint nearestData
	{
		get
		{
			if (nearestIndex >= Enumerable.Count(curDrawPoints) || nearestIndex < 0)
			{
				return new PlotPoint(double.MaxValue, double.MaxValue);
			}
			return curDrawPoints[nearestIndex];
		}
	}

	internal WCPGraph(WCPAxis _keyAxis, WCPAxis _valueAxis, WCustomPolt _wCustomPolt)
	{
		mKeyAxis = _keyAxis;
		mValueAxis = _valueAxis;
		mWCustomPolt = _wCustomPolt;
	}

	public void SetData(List<double> keys, List<double> values)
	{
		if (keys != null && values != null)
		{
			int num = Math.Min(keys.Count, values.Count);
			ClearData();
			WCPGraphData[] array = new WCPGraphData[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = new WCPGraphData(keys[i], values[i], i);
			}
			wCPGraphDatas = array.OrderBy((WCPGraphData c) => c?.key).ToList();
		}
	}

	public void SetData(double[] keys, double[] values)
	{
		if (keys != null && values != null)
		{
			int num = Math.Min(keys.Length, values.Length);
			ClearData();
			List<WCPGraphData> list = new List<WCPGraphData>();
			for (int i = 0; i < num; i++)
			{
				list.Add(new WCPGraphData(keys[i], values[i], i));
			}
			wCPGraphDatas = list.OrderBy((WCPGraphData c) => c.key).ToList();
		}
	}

	public void SetData(float?[] keys, float?[] values)
	{
		if (keys == null || values == null)
		{
			return;
		}
		int num = Math.Min(keys.Length, values.Length);
		ClearData();
		List<WCPGraphData> list = new List<WCPGraphData>();
		for (int i = 0; i < num; i++)
		{
			if (keys[i].HasValue && values[i].HasValue)
			{
				double key = Convert.ToSingle(keys[i]);
				double value = Convert.ToSingle(values[i]);
				list.Add(new WCPGraphData(key, value, i));
			}
		}
		wCPGraphDatas = list.OrderBy((WCPGraphData c) => c.key).ToList();
	}

	public void SetData(float?[] values)
	{
		if (values == null)
		{
			return;
		}
		ClearData();
		WCPGraphData[] temp = new WCPGraphData[values.Length];
		Parallel.For(0, values.Length, (int i) =>
		{
			if (values[i].HasValue)
			{
				double key = i;
				double value = Convert.ToSingle(values[i]);
				temp[i] = new WCPGraphData(key, value, i);
			}
		});
		wCPGraphDatas = (from c in temp
			where c != null
			orderby c.key
			select c).ToList();
	}

	public void SetMaxCount()
	{
	}

	public void AddData(double key, double value)
	{
		wCPGraphDatas.Add(new WCPGraphData(key, value));
	}

	public void RemoveData()
	{
		if (wCPGraphDatas.Count > 0)
		{
			wCPGraphDatas.RemoveAt(0);
		}
	}

	public void ClearData()
	{
		curDrawPoints.Clear();
		wCPGraphDatas.Clear();
	}

	public void Clear()
	{
		drawer_Scatters.Clear();
		drawer_Line.Clear();
		drawer_RectText.Clear();
		drawer_RectPoint.Clear();
		drawer_CrossPoint.Clear();
		drawer_RectShapePoint.Clear();
		drawer_CircleShapePoint.Clear();
		drawer_PolygonShapePoint.Clear();
		drawer_LineShapePoint.Clear();
		drawer_TextShapePoint.Clear();
		drawer_MicroPoints.Clear();
	}

	public void Draw(DrawingContext dc)
	{
		switch (drawShowType)
		{
		case DrawShowTypeEnum.All:
			DrawScatterPlot();
			DrawLinePlot();
			break;
		case DrawShowTypeEnum.Line:
			DrawScatterPlot();
			DrawLinePlot();
			break;
		case DrawShowTypeEnum.Point:
			DrawScatterPlot();
			break;
		default:
			curDrawPoints.Clear();
			break;
		}
		if (isDrawCrossPointEnable)
		{
			DrawCrossPoint();
		}
		if (isDrawRectShapePointEnable)
		{
			DrawRectPoint();
		}
		if (isDrawCircleShapePointEnable)
		{
			DrawCirclePoint();
		}
		if (isDrawPolygonShapePointEnable)
		{
			DrawPolygonPoint();
		}
		if (isDrawLineShapePointEnable)
		{
			DrawShapeLinePoint();
		}
		if (isDrawTextShapePointEnable)
		{
			DrawShapeTextPoint();
		}
		if (isDrawMicroPointEnable)
		{
			DrawMicroPoint();
		}
		if (isDrawCrossPointEnable)
		{
			drawer_CrossPoint.Draw(dc);
		}
		if (isDrawRectShapePointEnable)
		{
			drawer_RectShapePoint.Draw(dc);
		}
		if (isDrawCircleShapePointEnable)
		{
			drawer_CircleShapePoint.Draw(dc);
		}
		if (isDrawPolygonShapePointEnable)
		{
			drawer_PolygonShapePoint.Draw(dc);
		}
		if (isDrawLineShapePointEnable)
		{
			drawer_LineShapePoint.Draw(dc);
		}
		if (isDrawTextShapePointEnable)
		{
			drawer_TextShapePoint.Draw(dc);
		}
		if (isDrawMicroPointEnable)
		{
			drawer_MicroPoints.Draw(dc);
		}
		drawer_Line.upper = mValueAxis.CoordToPixel(lower) + halfThickness;
		drawer_Line.lower = mValueAxis.CoordToPixel(upper) + halfThickness;
		drawer_Scatters.Draw(dc);
		drawer_Line.Draw(dc);
	}

	internal void DrawScatterPlot()
	{
		List<PlotPoint> scatters = new List<PlotPoint>();
		WCPDataRange dataRange = new WCPDataRange(0, wCPGraphDatas.Count);
		GetScatters(ref scatters, ref dataRange);
		Pen pen = new Pen();
		pen.Brush = pen_Scatters.Brush;
		drawer_Scatters.SetPen(pen);
		Pen pen2 = new Pen();
		pen2.Brush = pen_Line_Weight.Brush;
		pen2.Thickness = pm * 1.0;
		drawer_Scatters.SetWeightPen(pen2);
		OverData(scatters, out var overlst);
		drawer_Scatters.AddOverPoint(overlst);
		drawer_Scatters.AddPoint(scatters);
	}

	internal void DrawCrossPoint()
	{
		if (wCPGraphDatas.Count == 0)
		{
			return;
		}
		List<CrossPoint> list = new List<CrossPoint>();
		foreach (WCPGraphData wCPGraphData in wCPGraphDatas)
		{
			if (wCPGraphData.plotShapeType == PlotShapeTypeEnum.CrossPoint)
			{
				CrossPoint crossPoint = new CrossPoint(mKeyAxis.CoordToPixel(wCPGraphData.key) + halfThickness, mValueAxis.CoordToPixel(wCPGraphData.value) + halfThickness, 5);
				crossPoint.color = wCPGraphData.shapeColor;
				crossPoint.fillColor = wCPGraphData.shapeFillColor;
				crossPoint.opacity = wCPGraphData.shapeOpacity;
				crossPoint.strokeThickness = wCPGraphData.shapeStrokeThickness;
				crossPoint.tip = wCPGraphData.shapeTip;
				list.Add(crossPoint);
			}
		}
		Pen pen = new Pen();
		pen.Brush = pen_drawer_CrossPoint.Brush;
		drawer_CrossPoint.SetPen(pen);
		drawer_CrossPoint.AddCrossPoint(list);
	}

	internal void DrawRectPoint()
	{
		if (wCPGraphDatas.Count == 0)
		{
			return;
		}
		List<RectPoint> list = new List<RectPoint>();
		foreach (WCPGraphData wCPGraphData in wCPGraphDatas)
		{
			if (wCPGraphData.plotShapeType == PlotShapeTypeEnum.RectAnglePoint || wCPGraphData.plotShapeType == PlotShapeTypeEnum.RectCenterPoint)
			{
				RectPoint rectPoint = new RectPoint(mKeyAxis.CoordToPixel(wCPGraphData.key) + halfThickness, mValueAxis.CoordToPixel(wCPGraphData.value) + halfThickness, wCPGraphData.plotShapeType, wCPGraphData.shapeGroupID);
				rectPoint.angle = wCPGraphData.shapeAngle;
				rectPoint.height = wCPGraphData.shapeHeight;
				rectPoint.width = wCPGraphData.shapeWidth;
				rectPoint.color = wCPGraphData.shapeColor;
				rectPoint.fillColor = wCPGraphData.shapeFillColor;
				rectPoint.opacity = wCPGraphData.shapeOpacity;
				rectPoint.strokeThickness = wCPGraphData.shapeStrokeThickness;
				rectPoint.tip = wCPGraphData.shapeTip;
				list.Add(rectPoint);
			}
		}
		Pen pen = new Pen();
		pen.Brush = pen_drawer_RectShapePoint.Brush;
		drawer_RectShapePoint.SetPen(pen);
		drawer_RectShapePoint.AddRect(list);
	}

	internal void DrawCirclePoint()
	{
		if (wCPGraphDatas.Count == 0)
		{
			return;
		}
		List<CirclePoint> list = new List<CirclePoint>();
		foreach (WCPGraphData wCPGraphData in wCPGraphDatas)
		{
			if (wCPGraphData.plotShapeType == PlotShapeTypeEnum.CircleCornerPoint || wCPGraphData.plotShapeType == PlotShapeTypeEnum.CircleCenterPoint)
			{
				CirclePoint circlePoint = new CirclePoint(mKeyAxis.CoordToPixel(wCPGraphData.key) + halfThickness, mValueAxis.CoordToPixel(wCPGraphData.value) + halfThickness, wCPGraphData.plotShapeType, wCPGraphData.shapeGroupID);
				circlePoint.color = wCPGraphData.shapeColor;
				circlePoint.fillColor = wCPGraphData.shapeFillColor;
				circlePoint.opacity = wCPGraphData.shapeOpacity;
				circlePoint.strokeThickness = wCPGraphData.shapeStrokeThickness;
				circlePoint.tip = wCPGraphData.shapeTip;
				list.Add(circlePoint);
			}
		}
		Pen pen = new Pen();
		pen.Brush = pen_drawer_CircleShapePoint.Brush;
		drawer_CircleShapePoint.SetPen(pen);
		drawer_CircleShapePoint.AddCircle(list);
	}

	internal void DrawPolygonPoint()
	{
		if (wCPGraphDatas.Count == 0)
		{
			return;
		}
		List<PolygonPoint> list = new List<PolygonPoint>();
		foreach (WCPGraphData wCPGraphData in wCPGraphDatas)
		{
			if (wCPGraphData.plotShapeType == PlotShapeTypeEnum.PolygonFirstPoint || wCPGraphData.plotShapeType == PlotShapeTypeEnum.PolygonNodePoint)
			{
				PolygonPoint polygonPoint = new PolygonPoint(mKeyAxis.CoordToPixel(wCPGraphData.key) + halfThickness, mValueAxis.CoordToPixel(wCPGraphData.value) + halfThickness, wCPGraphData.plotShapeType, wCPGraphData.shapeGroupID);
				polygonPoint.color = wCPGraphData.shapeColor;
				polygonPoint.fillColor = wCPGraphData.shapeFillColor;
				polygonPoint.opacity = wCPGraphData.shapeOpacity;
				polygonPoint.strokeThickness = wCPGraphData.shapeStrokeThickness;
				polygonPoint.tip = wCPGraphData.shapeTip;
				list.Add(polygonPoint);
			}
		}
		Pen pen = new Pen();
		pen.Brush = pen_drawer_PolygonShapePoint.Brush;
		drawer_PolygonShapePoint.SetPen(pen);
		drawer_PolygonShapePoint.AddPolygon(list);
	}

	internal void DrawShapeLinePoint()
	{
		if (wCPGraphDatas.Count == 0)
		{
			return;
		}
		List<LinePoint> list = new List<LinePoint>();
		foreach (WCPGraphData wCPGraphData in wCPGraphDatas)
		{
			if (wCPGraphData.plotShapeType == PlotShapeTypeEnum.LineStartPoint || wCPGraphData.plotShapeType == PlotShapeTypeEnum.LineEndPoint)
			{
				LinePoint linePoint = new LinePoint(mKeyAxis.CoordToPixel(wCPGraphData.key) + halfThickness, mValueAxis.CoordToPixel(wCPGraphData.value) + halfThickness, wCPGraphData.plotShapeType, wCPGraphData.shapeGroupID);
				linePoint.color = wCPGraphData.shapeColor;
				linePoint.fillColor = wCPGraphData.shapeFillColor;
				linePoint.opacity = wCPGraphData.shapeOpacity;
				linePoint.strokeThickness = wCPGraphData.shapeStrokeThickness;
				linePoint.tip = wCPGraphData.shapeTip;
				list.Add(linePoint);
			}
		}
		Pen pen = new Pen();
		pen.Brush = pen_drawer_LineShapePoint.Brush;
		drawer_LineShapePoint.SetPen(pen);
		drawer_LineShapePoint.AddShapeLine(list);
	}

	internal void DrawShapeTextPoint()
	{
		if (wCPGraphDatas.Count == 0)
		{
			return;
		}
		List<TextPoint> list = new List<TextPoint>();
		foreach (WCPGraphData wCPGraphData in wCPGraphDatas)
		{
			if (wCPGraphData.plotShapeType == PlotShapeTypeEnum.TextPoint)
			{
				TextPoint textPoint = new TextPoint(mKeyAxis.CoordToPixel(wCPGraphData.key) + halfThickness, mValueAxis.CoordToPixel(wCPGraphData.value) + halfThickness, wCPGraphData.plotShapeType);
				textPoint.color = wCPGraphData.shapeColor;
				textPoint.fillColor = wCPGraphData.shapeFillColor;
				textPoint.opacity = wCPGraphData.shapeOpacity;
				textPoint.strokeThickness = wCPGraphData.shapeStrokeThickness;
				textPoint.tip = wCPGraphData.shapeTip;
				textPoint.fontSize = wCPGraphData.shapeFontsize;
				textPoint.showText = wCPGraphData.shapeShowText;
				list.Add(textPoint);
			}
		}
		Pen pen = new Pen();
		pen.Brush = pen_drawer_TextShapePoint.Brush;
		drawer_TextShapePoint.SetPen(pen);
		drawer_TextShapePoint.AddText(list);
	}

	private void DrawMicroPoint()
	{
		List<PlotPoint> microPoints = new List<PlotPoint>();
		WCPDataRange dataRange = new WCPDataRange(0, wCPGraphDatas.Count);
		GetMicroPoints(ref microPoints, ref dataRange);
		Pen pen = new Pen();
		pen.Brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F76900"));
		drawer_MicroPoints.SetPen(pen);
		drawer_MicroPoints.AddPoint(microPoints);
	}

	internal void DrawLinePlot()
	{
		List<PlotPoint> lines = new List<PlotPoint>();
		WCPDataRange dataRange = new WCPDataRange(0, wCPGraphDatas.Count);
		GetLines(ref lines, ref dataRange);
		if (isSelected)
		{
			Pen pen = new Pen();
			pen.Brush = pen_Line.Brush;
			pen.Thickness = pm * 3.0;
			drawer_Line.SetPen(pen);
			Pen pen2 = new Pen();
			pen2.Brush = pen_Line_Weight.Brush;
			pen2.Thickness = pm * 1.0;
			drawer_Line.SetWeightPen(pen2);
		}
		else if (isNearest)
		{
			Pen pen3 = new Pen();
			pen3.Brush = pen_Line.Brush;
			pen3.Thickness = pm * 2.0;
			drawer_Line.SetPen(pen3);
			Pen pen4 = new Pen();
			pen4.Brush = pen_Line_Weight.Brush;
			pen4.Thickness = pm * 1.0;
			drawer_Line.SetWeightPen(pen4);
		}
		else
		{
			Pen pen5 = new Pen();
			pen5.Brush = pen_Line.Brush;
			pen5.Thickness = pm * 1.0;
			drawer_Line.SetPen(pen5);
			Pen pen6 = new Pen();
			pen6.Brush = pen_Line_Weight.Brush;
			pen6.Thickness = pm * 1.0;
			drawer_Line.SetWeightPen(pen6);
		}
		OverData(lines, out var overlst);
		drawer_Line.AddOverPoint(overlst);
		drawer_Line.AddLine(lines);
	}

	public void OverData(List<PlotPoint> source, out List<PlotPoint> overlst)
	{
		overlst = new List<PlotPoint>();
		if (!isLimit)
		{
			return;
		}
		foreach (PlotPoint item in source)
		{
			double num = mValueAxis.PixelToCoord(item.y - halfThickness);
			if (num < lower || num > upper)
			{
				overlst.Add(item);
			}
		}
	}

	internal void GetLines(ref List<PlotPoint> lines, ref WCPDataRange dataRange)
	{
		if (lines == null)
		{
			return;
		}
		WCPAxis wCPAxis = mKeyAxis;
		WCPAxis wCPAxis2 = mValueAxis;
		GetVisibleDataBounds(out var begin, out var end, dataRange);
		int count = wCPGraphDatas.Count;
		if (begin == count || end == -1 || begin > end)
		{
			return;
		}
		GetOptimizedScatterData(out var scatterData, begin, end);
		curDrawPoints.Clear();
		for (int i = 0; i < scatterData.Count; i++)
		{
			if (scatterData[i] == null || scatterData[i].plotShapeType != PlotShapeTypeEnum.PlotPoint)
			{
				continue;
			}
			PlotPoint plotPoint = new PlotPoint(scatterData[i].key, scatterData[i].value);
			curDrawPoints.Add(plotPoint);
			if (plotPoint.y < mValueAxis.mRange.Lower || plotPoint.y > mValueAxis.mRange.Upper || plotPoint.x < mKeyAxis.mRange.Lower || plotPoint.x > mKeyAxis.mRange.Upper)
			{
				plotPoint.isOverRange = true;
				lines.Add(new PlotPoint(wCPAxis.CoordToPixel(scatterData[i].key) + halfThickness, wCPAxis2.CoordToPixel(scatterData[i].value) + halfThickness, plotPoint.isOverRange));
			}
			else
			{
				plotPoint.isOverRange = false;
				lines.Add(new PlotPoint(wCPAxis.CoordToPixel(scatterData[i].key) + halfThickness, wCPAxis2.CoordToPixel(scatterData[i].value) + halfThickness, plotPoint.isOverRange));
			}
			if (i > scatterData.Count - 2)
			{
				continue;
			}
			PlotPoint plotPoint2 = new PlotPoint(scatterData[i + 1].key, scatterData[i + 1].value);
			if (plotPoint.x == plotPoint2.x && plotPoint.y == plotPoint2.y)
			{
				continue;
			}
			CalLineFormula(plotPoint2.x, plotPoint.x, plotPoint2.y, plotPoint.y, out var A, out var B, out var C);
			if (plotPoint.y < mValueAxis.mRange.Lower)
			{
				if (plotPoint2.y >= mValueAxis.mRange.Lower)
				{
					CalLineXPoint(mValueAxis.mRange.Lower, A, B, C, out var x);
					double y = mValueAxis.mRange.Lower;
					AddRangeLinesPoint(x, y, plotPoint.x, plotPoint.y, ref lines);
				}
				if (plotPoint2.y >= mValueAxis.mRange.Upper)
				{
					CalLineXPoint(mValueAxis.mRange.Upper, A, B, C, out var x2);
					double y2 = mValueAxis.mRange.Upper;
					AddRangeLinesPoint(x2, y2, plotPoint.x, plotPoint.y, ref lines);
				}
			}
			if (plotPoint.y >= mValueAxis.mRange.Lower && plotPoint.y <= mValueAxis.mRange.Upper)
			{
				if (plotPoint2.y < mValueAxis.mRange.Lower)
				{
					CalLineXPoint(mValueAxis.mRange.Lower, A, B, C, out var x3);
					double y3 = mValueAxis.mRange.Lower;
					AddRangeLinesPoint(x3, y3, plotPoint.x, plotPoint.y, ref lines);
				}
				if (plotPoint2.y > mValueAxis.mRange.Upper)
				{
					CalLineXPoint(mValueAxis.mRange.Upper, A, B, C, out var x4);
					double y4 = mValueAxis.mRange.Upper;
					AddRangeLinesPoint(x4, y4, plotPoint.x, plotPoint.y, ref lines);
				}
			}
			if (plotPoint.y > mValueAxis.mRange.Upper)
			{
				if (plotPoint2.y <= mValueAxis.mRange.Upper)
				{
					CalLineXPoint(mValueAxis.mRange.Upper, A, B, C, out var x5);
					double y5 = mValueAxis.mRange.Upper;
					AddRangeLinesPoint(x5, y5, plotPoint.x, plotPoint.y, ref lines);
				}
				if (plotPoint2.y <= mValueAxis.mRange.Lower)
				{
					CalLineXPoint(mValueAxis.mRange.Lower, A, B, C, out var x6);
					double y6 = mValueAxis.mRange.Lower;
					AddRangeLinesPoint(x6, y6, plotPoint.x, plotPoint.y, ref lines);
				}
			}
			if (plotPoint.x < mKeyAxis.mRange.Lower)
			{
				if (plotPoint2.x >= mKeyAxis.mRange.Lower)
				{
					double x7 = mKeyAxis.mRange.Lower;
					CalLineYPoint(mKeyAxis.mRange.Lower, A, B, C, out var y7);
					AddRangeLinesPoint(x7, y7, plotPoint.x, plotPoint.y, ref lines);
				}
				if (plotPoint2.x >= mKeyAxis.mRange.Upper)
				{
					double x8 = mKeyAxis.mRange.Upper;
					CalLineYPoint(mKeyAxis.mRange.Upper, A, B, C, out var y8);
					AddRangeLinesPoint(x8, y8, plotPoint.x, plotPoint.y, ref lines);
				}
			}
			if (plotPoint.x > mKeyAxis.mRange.Lower && plotPoint.x < mKeyAxis.mRange.Upper && plotPoint2.x > mKeyAxis.mRange.Upper)
			{
				double x9 = mKeyAxis.mRange.Upper;
				CalLineYPoint(mKeyAxis.mRange.Upper, A, B, C, out var y9);
				AddRangeLinesPoint(x9, y9, plotPoint.x, plotPoint.y, ref lines);
			}
		}
	}

	internal bool AddRangeLinesPoint(double x, double y, double sx, double sy, ref List<PlotPoint> lines)
	{
		WCPAxis wCPAxis = mKeyAxis;
		WCPAxis wCPAxis2 = mValueAxis;
		if (y < mValueAxis.mRange.Lower || y > mValueAxis.mRange.Upper || x < mKeyAxis.mRange.Lower || x > mKeyAxis.mRange.Upper)
		{
			return false;
		}
		PlotPoint plotPoint = new PlotPoint(wCPAxis.CoordToPixel(x) + halfThickness, wCPAxis2.CoordToPixel(y) + halfThickness, _isOverRange: false);
		plotPoint.isRangePoint = true;
		plotPoint.rangeSourcePointX = wCPAxis.CoordToPixel(sx) + halfThickness;
		plotPoint.rangeSourcePointY = wCPAxis2.CoordToPixel(sy) + halfThickness;
		lines.Add(plotPoint);
		return true;
	}

	internal void GetScatters(ref List<PlotPoint> scatters, ref WCPDataRange dataRange)
	{
		if (scatters == null)
		{
			return;
		}
		WCPAxis wCPAxis = mKeyAxis;
		WCPAxis wCPAxis2 = mValueAxis;
		GetVisibleDataBounds(out var begin, out var end, dataRange);
		int count = wCPGraphDatas.Count;
		if (begin == count || end == -1 || begin > end)
		{
			scatters.Clear();
			return;
		}
		rangeCount = end - begin;
		GetOptimizedScatterData(out var scatterData, begin, end);
		curDrawPoints.Clear();
		for (int i = 0; i < scatterData.Count; i++)
		{
			if (scatterData[i] != null && (scatterData[i].plotShapeType == PlotShapeTypeEnum.PlotPoint || scatterData[i].plotShapeType == PlotShapeTypeEnum.CrossPoint) && !(scatterData[i].value > wCPAxis2.mRange.Upper) && !(scatterData[i].value < wCPAxis2.mRange.Lower) && !(scatterData[i].key > wCPAxis.mRange.Upper) && !(scatterData[i].key < wCPAxis.mRange.Lower))
			{
				curDrawPoints.Add(new PlotPoint(scatterData[i].key, scatterData[i].value));
				scatters.Add(new PlotPoint(wCPAxis.CoordToPixel(scatterData[i].key) + halfThickness, wCPAxis2.CoordToPixel(scatterData[i].value) + halfThickness, _isOverRange: false));
			}
		}
	}

	internal void GetMicroPoints(ref List<PlotPoint> microPoints, ref WCPDataRange dataRange)
	{
		if (microPoints == null)
		{
			return;
		}
		WCPAxis wCPAxis = mKeyAxis;
		WCPAxis wCPAxis2 = mValueAxis;
		GetVisibleDataBounds(out var begin, out var end, dataRange);
		int count = wCPGraphDatas.Count;
		if (begin == count || end == -1 || begin > end)
		{
			microPoints.Clear();
			return;
		}
		rangeCount = end - begin;
		GetOptimizedScatterData(out var scatterData, begin, end);
		curDrawPoints.Clear();
		for (int i = 0; i < scatterData.Count; i++)
		{
			if (scatterData[i] != null && scatterData[i].plotShapeType == PlotShapeTypeEnum.MicroPoint && !(scatterData[i].value > wCPAxis2.mRange.Upper) && !(scatterData[i].value < wCPAxis2.mRange.Lower) && !(scatterData[i].key > wCPAxis.mRange.Upper) && !(scatterData[i].key < wCPAxis.mRange.Lower))
			{
				curDrawPoints.Add(new PlotPoint(scatterData[i].key, scatterData[i].value));
				microPoints.Add(new PlotPoint(wCPAxis.CoordToPixel(scatterData[i].key) + halfThickness, wCPAxis2.CoordToPixel(scatterData[i].value) + halfThickness, _isOverRange: false));
			}
		}
	}

	internal void DrawFollowRect(DrawingContext dc)
	{
		if (!isSelected || nearestIndex < 0 || nearestIndex >= curDrawPoints.Count)
		{
			return;
		}
		PlotPoint plotPoint = curDrawPoints[nearestIndex];
		if (plotPoint.isOverRange)
		{
			return;
		}
		WCPAxis wCPAxis = mKeyAxis;
		WCPAxis wCPAxis2 = mValueAxis;
		if (wCPAxis != null && wCPAxis2 != null)
		{
			double num = wCPAxis.CoordToPixel(plotPoint.x) + halfThickness;
			double num2 = wCPAxis2.CoordToPixel(plotPoint.y) + halfThickness;
			string textToFormat = "x:" + plotPoint.x.ToString("0.00");
			string textToFormat2 = "value:" + plotPoint.y.ToString("0.00");
			FormattedText formattedText = new FormattedText(textToFormat, CultureInfo.GetCultureInfo("en-us"), FlowDirection.LeftToRight, new Typeface("Ubuntu"), 11.0, Brushes.White);
			FormattedText formattedText2 = new FormattedText(textToFormat2, CultureInfo.GetCultureInfo("en-us"), FlowDirection.LeftToRight, new Typeface("Ubuntu"), 11.0, Brushes.White);
			double num3 = Math.Max(formattedText.Width, formattedText2.Width) + pm * 10.0;
			double num4 = formattedText.Height + formattedText2.Height + pm * 10.0;
			double num5 = num + num3;
			double num6 = num2 + num4;
			Point center = new Point(num, num2);
			mWCustomPolt.SelectPoint = new PlotPoint(plotPoint.x, plotPoint.y);
			if (num5 > wCPAxis.mAxisRect.Right())
			{
				num -= num3;
				num5 = num + num3;
			}
			if (num6 > wCPAxis.mAxisRect.Bottom())
			{
				num2 -= num4;
				num6 = num2 + num4;
			}
			drawer_RectText.Clear();
			drawer_RectPoint.Clear();
			Pen pen = new Pen();
			pen.Brush = pen_RectPoint.Brush;
			drawer_RectPoint.SetPen(pen);
			drawer_RectPoint.SetBrush(pen_RectPoint.Brush);
			pen = new Pen();
			pen.Brush = pen_RectText.Brush;
			drawer_RectText.SetPen(pen);
			drawer_RectPoint.AddGeometry(new EllipseGeometry(center, pm * 3.0, pm * 3.0));
			drawer_RectPoint.Draw(dc);
			Point point = new Point(num, num2);
			Point point2 = new Point(num5, num6);
			point.X += pm * 5.0;
			point.Y += pm * 5.0;
			RectangleGeometry geometry = new RectangleGeometry(new Rect(point, point2));
			drawer_RectText.AddGeometry(geometry);
			drawer_RectText.Draw(dc);
			point.X += pm * 2.0;
			point.Y += pm * 2.0;
			dc.DrawText(formattedText, point);
			dc.DrawText(formattedText2, new Point(point.X, point.Y + formattedText.Height));
		}
	}

	internal void GetVisibleDataBounds(out int begin, out int end, WCPDataRange dataRange)
	{
		begin = 0;
		end = 0;
		if (dataRange.IsEmpty())
		{
			end = 0;
			begin = end;
			return;
		}
		WCPAxis wCPAxis = mKeyAxis;
		WCPAxis wCPAxis2 = mValueAxis;
		begin = FindBegin(wCPAxis.mRange.Lower);
		end = FindEnd(wCPAxis.mRange.Upper);
	}

	internal int FindBegin(double sortKey)
	{
		int count = wCPGraphDatas.Count;
		int num = 0;
		for (int i = 0; i < wCPGraphDatas.Count; i++)
		{
			if (wCPGraphDatas[i].key >= sortKey)
			{
				if (num > 0)
				{
					num--;
				}
				return num;
			}
			num++;
		}
		return num;
	}

	internal int FindEnd(double sortKey)
	{
		int count = wCPGraphDatas.Count;
		int num = count;
		for (int num2 = count - 1; num2 >= 0; num2--)
		{
			if (wCPGraphDatas[num2].key <= sortKey)
			{
				if (num < count - 1)
				{
					num++;
				}
				return num;
			}
			num--;
		}
		return num;
	}

	private void SetAdaptiveSampling(bool enabled)
	{
		mAdaptiveSampling = enabled;
	}

	internal void GetOptimizedScatterData(out List<WCPGraphData> scatterData, int begin, int end)
	{
		scatterData = new List<WCPGraphData>();
		WCPAxis wCPAxis = mKeyAxis;
		WCPAxis wCPAxis2 = mValueAxis;
		if (wCPAxis == null || wCPAxis2 == null)
		{
			return;
		}
		int num = mScatterSkip + 1;
		bool flag = mScatterSkip > 0;
		int num2 = begin;
		while (flag && begin != end && num2 % num != 0)
		{
			num2++;
			begin++;
		}
		if (begin == end)
		{
			return;
		}
		int num3 = end - begin;
		int num4 = int.MaxValue;
		if (num3 <= 200)
		{
			mAdaptiveSampling = false;
		}
		else
		{
			mAdaptiveSampling = true;
		}
		if (mAdaptiveSampling)
		{
			int num5 = (int)Math.Abs(wCPAxis.CoordToPixel(wCPGraphDatas[begin].key) - wCPAxis.CoordToPixel(wCPGraphDatas[end - 1].key));
			num4 = num5 / 2 + 2;
		}
		if (mAdaptiveSampling && num3 >= num4)
		{
			double num6 = wCPAxis2.mRange.Upper;
			double num7 = wCPAxis2.mRange.Lower;
			int num8 = begin;
			int num9 = num2;
			double value = wCPGraphDatas[num2].value;
			double value2 = wCPGraphDatas[num2].value;
			int num10 = num8;
			int num11 = num8;
			int num12 = num8;
			int num13 = -1;
			int num14 = ((num13 == -1) ? 1 : 0);
			double num15 = wCPAxis.PixelToCoord((int)(wCPAxis.CoordToPixel(wCPGraphDatas[num2].key) + (double)num14));
			double num16 = Math.Abs(num15 - wCPAxis.PixelToCoord(wCPAxis.CoordToPixel(num15) + 1.0 * (double)num13));
			bool flag2 = false;
			int num17 = 1;
			if (!flag)
			{
				num8++;
			}
			else
			{
				num9 += num;
				if (num9 < end)
				{
					num8 += num;
				}
				else
				{
					num8 = end;
					num9 = end;
				}
			}
			while (num8 < end)
			{
				WCPGraphData wCPGraphData = wCPGraphDatas[num8];
				if (wCPGraphData.key < num15 + num16)
				{
					if (wCPGraphData.value < value && wCPGraphData.value > num7 && wCPGraphData.value < num6)
					{
						value = wCPGraphData.value;
						num10 = num8;
					}
					else if (wCPGraphData.value > value2 && wCPGraphData.value > num7 && wCPGraphData.value <= num6)
					{
						value2 = wCPGraphData.value;
						num11 = num8;
					}
					num17++;
				}
				else
				{
					if (num17 >= 3)
					{
						double num18 = Math.Abs(wCPAxis2.CoordToPixel(value) - wCPAxis2.CoordToPixel(value2));
						int num19 = (int)Math.Max(1.0, Math.Round((double)num17 / (num18 / 4.0)));
						int num20 = num12;
						int num21 = 0;
						while (num20 < num8)
						{
							if (num21 % num19 == 0 || num20 == num10 || num20 == num11)
							{
								scatterData.Add(wCPGraphDatas[num20]);
							}
							num21++;
							num20 = (flag ? (num20 + num) : (num20 + 1));
						}
					}
					else
					{
						scatterData.Add(wCPGraphDatas[num12]);
					}
					value = wCPGraphData.value;
					value2 = wCPGraphData.value;
					num12 = num8;
					num15 = wCPAxis.PixelToCoord((int)(wCPAxis.CoordToPixel(wCPGraphData.key) + (double)num14));
					if (flag2)
					{
						num16 = Math.Abs(num15 - wCPAxis.PixelToCoord(wCPAxis.CoordToPixel(num15) + 1.0 * (double)num13));
					}
					num17 = 1;
				}
				if (!flag)
				{
					num8++;
					continue;
				}
				num9 += num;
				if (num9 < end)
				{
					num8 += num;
					continue;
				}
				num8 = end;
				num9 = end;
			}
			if (num17 >= 2)
			{
				double num22 = Math.Abs(wCPAxis2.CoordToPixel(value) - wCPAxis2.CoordToPixel(value2));
				int num23 = (int)Math.Max(1.0, Math.Round((double)num17 / (num22 / 4.0)));
				int num24 = num12;
				int num25 = num24 - begin;
				int num26 = 0;
				while (num24 != num8)
				{
					if (num26 % num23 == 0 || num24 == num10 || num24 == num11)
					{
						scatterData.Add(wCPGraphDatas[num24]);
					}
					num26++;
					if (!flag)
					{
						num24++;
						continue;
					}
					num25 += num;
					if (num25 < num9)
					{
						num24 += num;
						continue;
					}
					num24 = num8;
					num25 = num9;
				}
			}
			else
			{
				scatterData.Add(wCPGraphDatas[num12]);
			}
			return;
		}
		int num27 = begin;
		int num28 = num2;
		while (num27 < end)
		{
			scatterData.Add(wCPGraphDatas[num27]);
			if (!flag)
			{
				num27++;
				continue;
			}
			num28 += num;
			if (num28 < end)
			{
				num27 += num;
				continue;
			}
			num27 = end;
			num28 = end;
		}
	}

	internal void GetOptimizedLineData(out List<WCPGraphData> lineData, int begin, int end)
	{
		lineData = new List<WCPGraphData>();
		WCPAxis wCPAxis = mKeyAxis;
		WCPAxis wCPAxis2 = mValueAxis;
		if (begin == end)
		{
			return;
		}
		int num = end - begin;
		int num2 = int.MaxValue;
		if (mAdaptiveSampling)
		{
			double num3 = Math.Abs(wCPAxis.CoordToPixel(wCPGraphDatas[begin].key) - wCPAxis.CoordToPixel(wCPGraphDatas[end - 1].key));
			if (2.0 * num3 + 2.0 < double.MaxValue)
			{
				num2 = (int)(2.0 * num3 + 2.0);
			}
		}
		if (mAdaptiveSampling && num >= num2)
		{
			int num4 = begin;
			double value = wCPGraphDatas[num4].value;
			double value2 = wCPGraphDatas[num4].value;
			int index = num4;
			int num5 = 1;
			int num6 = ((num5 == -1) ? 1 : 0);
			double num7 = wCPAxis.PixelToCoord((int)(wCPAxis.CoordToPixel(wCPGraphDatas[begin].key) + (double)num6));
			double num8 = num7;
			double num9 = Math.Abs(num7 - wCPAxis.PixelToCoord(wCPAxis.CoordToPixel(num7) + 1.0 * (double)num5));
			bool flag = false;
			int num10 = 1;
			for (num4++; num4 != end; num4++)
			{
				if (wCPGraphDatas[num4].key < num7 + num9)
				{
					if (wCPGraphDatas[num4].value < value)
					{
						value = wCPGraphDatas[num4].value;
					}
					else if (wCPGraphDatas[num4].value > value2)
					{
						value2 = wCPGraphDatas[num4].value;
					}
					num10++;
					continue;
				}
				if (num10 >= 2)
				{
					if (num8 < num7 - num9)
					{
						lineData.Add(new WCPGraphData(num7 + num9 * 0.2, wCPGraphDatas[index].value));
					}
					lineData.Add(new WCPGraphData(num7 + num9 * 0.25, value));
					lineData.Add(new WCPGraphData(num7 + num9 * 0.75, value2));
					if (wCPGraphDatas[num4].key > num7 + num9 * 2.0)
					{
						lineData.Add(new WCPGraphData(num7 + num9 * 0.8, wCPGraphDatas[num4 - 1].value));
					}
				}
				else
				{
					lineData.Add(new WCPGraphData(wCPGraphDatas[index].key, wCPGraphDatas[index].value));
				}
				num8 = wCPGraphDatas[num4 - 1].key;
				value = wCPGraphDatas[num4].value;
				value2 = wCPGraphDatas[num4].value;
				index = num4;
				num7 = wCPAxis.PixelToCoord((int)(wCPAxis.CoordToPixel(wCPGraphDatas[num4].key) + (double)num6));
				if (flag)
				{
					num9 = Math.Abs(num7 - wCPAxis.PixelToCoord(wCPAxis.CoordToPixel(num7) + 1.0 * (double)num5));
				}
				num10 = 1;
			}
			if (num10 >= 2)
			{
				if (num8 < num7 - num9)
				{
					lineData.Add(new WCPGraphData(num7 + num9 * 0.2, wCPGraphDatas[index].value));
				}
				lineData.Add(new WCPGraphData(num7 + num9 * 0.25, value));
				lineData.Add(new WCPGraphData(num7 + num9 * 0.75, value2));
			}
			else
			{
				lineData.Add(new WCPGraphData(wCPGraphDatas[index].key, wCPGraphDatas[index].value));
			}
		}
		else
		{
			for (int i = begin; i < end; i++)
			{
				lineData.Add(wCPGraphDatas[i]);
			}
		}
	}

	internal void GetOptimizedPointData(out List<WCPGraphData> pointData, int begin, int end)
	{
		pointData = new List<WCPGraphData>();
		WCPAxis wCPAxis = mKeyAxis;
		WCPAxis wCPAxis2 = mValueAxis;
		double num = 1.0;
		double num2 = wCPAxis.PixelToCoord((int)(wCPAxis.CoordToPixel(wCPGraphDatas[begin].key) + num));
		for (int i = begin; i <= end; i++)
		{
		}
	}

	internal int GetMouseClosePoint(PlotPoint point)
	{
		if (point == null)
		{
			return -1;
		}
		WCPAxis wCPAxis = mKeyAxis;
		WCPAxis wCPAxis2 = mValueAxis;
		double x = point.x;
		double y = point.y;
		int result = -1;
		double num = double.MaxValue;
		for (int i = 0; i < Enumerable.Count(curDrawPoints); i++)
		{
			double num2 = (wCPAxis.CoordToPixel(curDrawPoints[i].x) - x) * (wCPAxis.CoordToPixel(curDrawPoints[i].x) - x) + (wCPAxis2.CoordToPixel(curDrawPoints[i].y) - y) * (wCPAxis2.CoordToPixel(curDrawPoints[i].y) - y);
			if (num2 < num)
			{
				num = num2;
				result = i;
			}
		}
		nearestIndex = result;
		return result;
	}

	public int GetDrwaPointCount()
	{
		return Enumerable.Count(curDrawPoints);
	}

	public int GetDataSize()
	{
		return Enumerable.Count(wCPGraphDatas);
	}

	public void SetDrawShowType(DrawShowTypeEnum showTypeEnum)
	{
		drawShowType = showTypeEnum;
	}

	public void SetLineColor(Brush brush)
	{
		pen_Line.Brush = brush;
	}

	public void SetPointColor(Brush brush)
	{
		pen_Scatters.Brush = brush;
	}

	public void Restore()
	{
		GetDataRange(out var x_upper, out var x_lower, out var y_upper, out var y_lower);
		mKeyAxis.mRange.Upper = x_upper;
		mKeyAxis.mRange.Lower = x_lower;
		mValueAxis.mRange.Upper = y_upper;
		mValueAxis.mRange.Lower = y_lower;
		mWCustomPolt.Update();
	}

	internal void GetDataRange(out double x_upper, out double x_lower, out double y_upper, out double y_lower)
	{
		if (wCPGraphDatas.Count > 0)
		{
			List<WCPGraphData> source = wCPGraphDatas.ToList();
			x_upper = Math.Ceiling(source.Max((WCPGraphData c) => c.key));
			y_upper = Math.Ceiling(source.Max((WCPGraphData c) => c.value));
			x_lower = Math.Floor(source.Min((WCPGraphData c) => c.key));
			y_lower = Math.Floor(source.Min((WCPGraphData c) => c.value));
			if (x_upper == x_lower)
			{
				x_upper++;
				x_lower--;
			}
			if (y_upper == y_lower)
			{
				y_upper++;
				y_lower--;
			}
		}
		else
		{
			x_upper = mKeyAxis.iRange.Upper;
			y_upper = mValueAxis.iRange.Upper;
			x_lower = mKeyAxis.iRange.Lower;
			y_lower = mValueAxis.iRange.Lower;
		}
	}

	public bool CalLineFormula(double x1, double x2, double y1, double y2, out double A, out double B, out double C)
	{
		A = 0.0;
		B = 0.0;
		C = 0.0;
		if (x1 == x2 && y1 == y2)
		{
			return false;
		}
		A = y2 - y1;
		B = x1 - x2;
		C = y1 * x2 - x1 * y2;
		return true;
	}

	public bool CalLineYPoint(double x, double A, double B, double C, out double y)
	{
		if (B != 0.0)
		{
			y = 0.0 - (C + A * x) / B;
		}
		else
		{
			y = 0.0 - C / A;
		}
		return true;
	}

	public bool CalLineXPoint(double y, double A, double B, double C, out double x)
	{
		if (A != 0.0)
		{
			x = 0.0 - (C + B * y) / A;
		}
		else
		{
			x = 0.0 - C / B;
		}
		return true;
	}

	public void SetIsLimit(bool isLimit)
	{
		drawer_Line.SetIsLimit(isLimit);
		drawer_Scatters.SetIsLimit(isLimit);
		this.isLimit = isLimit;
	}

	public void SetWeightColor(Brush brush)
	{
		pen_Line_Weight.Brush = brush;
		pen_Scatters.Brush = brush;
	}

	public void SetUpper(double upper)
	{
		this.upper = upper;
		drawer_Line.SetUpper(mValueAxis.CoordToPixel(upper) + halfThickness);
		drawer_Scatters.SetUpper(mValueAxis.CoordToPixel(upper) + halfThickness);
	}

	public void SetLower(double lower)
	{
		this.lower = lower;
		drawer_Line.SetLower(mValueAxis.CoordToPixel(lower) + halfThickness);
		drawer_Scatters.SetLower(mValueAxis.CoordToPixel(lower) + halfThickness);
	}

	public void CreatePlotCrossPoint(double x, double y, string color, string fillColor, double Opacity, double StrokeThickness, string Tips)
	{
		isDrawCrossPointEnable = true;
		wCPGraphDatas.Add(new WCPGraphData(x, y)
		{
			plotShapeType = PlotShapeTypeEnum.CrossPoint,
			shapeColor = color,
			shapeFillColor = fillColor,
			shapeOpacity = Opacity,
			shapeStrokeThickness = StrokeThickness,
			shapeTip = Tips
		});
	}

	public void ClearPlotCrossPoint()
	{
		isDrawCrossPointEnable = false;
		wCPGraphDatas.RemoveAll((WCPGraphData c) => c.plotShapeType == PlotShapeTypeEnum.CrossPoint);
	}

	public void CreateMicroPoint(double x, double y, string color, string fillColor, double Opacity, double StrokeThickness, string Tips)
	{
		isDrawMicroPointEnable = true;
		wCPGraphDatas.Add(new WCPGraphData(x, y)
		{
			plotShapeType = PlotShapeTypeEnum.MicroPoint,
			shapeColor = color,
			shapeFillColor = fillColor,
			shapeOpacity = Opacity,
			shapeStrokeThickness = StrokeThickness,
			shapeTip = Tips
		});
	}

	public void ClearMicroPoint()
	{
		isDrawMicroPointEnable = false;
		wCPGraphDatas.RemoveAll((WCPGraphData c) => c.plotShapeType == PlotShapeTypeEnum.MicroPoint);
	}

	public void CreatePlotRect(double x, double y, double height, double width, double angle, string color, string fillColor, double Opacity, double StrokeThickness, string Tips)
	{
		isDrawRectShapePointEnable = true;
		double num = angle * Math.PI / 180.0;
		double key = x - (width / 2.0 * Math.Cos(num) - height / 2.0 * Math.Sin(num));
		double value = y - (height / 2.0 * Math.Cos(num) + width / 2.0 * Math.Sin(num));
		double key2 = x + (width / 2.0 * Math.Cos(num) + height / 2.0 * Math.Sin(num));
		double value2 = y - (height / 2.0 * Math.Cos(num) - width / 2.0 * Math.Sin(num));
		double key3 = x + (width / 2.0 * Math.Cos(num) - height / 2.0 * Math.Sin(num));
		double value3 = y + (height / 2.0 * Math.Cos(num) + width / 2.0 * Math.Sin(num));
		double key4 = x - (width / 2.0 * Math.Cos(num) + height / 2.0 * Math.Sin(num));
		double value4 = y + (height / 2.0 * Math.Cos(num) - width / 2.0 * Math.Sin(num));
		wCPGraphDatas.Add(new WCPGraphData(x, y)
		{
			plotShapeType = PlotShapeTypeEnum.RectCenterPoint,
			shapeGroupID = RectPoint.CreatRectID(x, y, height, width, angle, 0.0),
			shapeAngle = angle,
			shapeHeight = height,
			shapeWidth = width,
			shapeColor = color,
			shapeFillColor = fillColor,
			shapeOpacity = Opacity,
			shapeStrokeThickness = StrokeThickness,
			shapeTip = Tips
		});
		wCPGraphDatas.Add(new WCPGraphData(key, value)
		{
			plotShapeType = PlotShapeTypeEnum.RectAnglePoint,
			shapeGroupID = RectPoint.CreatRectID(x, y, height, width, angle, 1.0),
			shapeColor = color
		});
		wCPGraphDatas.Add(new WCPGraphData(key2, value2)
		{
			plotShapeType = PlotShapeTypeEnum.RectAnglePoint,
			shapeGroupID = RectPoint.CreatRectID(x, y, height, width, angle, 2.0),
			shapeColor = color
		});
		wCPGraphDatas.Add(new WCPGraphData(key3, value3)
		{
			plotShapeType = PlotShapeTypeEnum.RectAnglePoint,
			shapeGroupID = RectPoint.CreatRectID(x, y, height, width, angle, 3.0),
			shapeColor = color
		});
		wCPGraphDatas.Add(new WCPGraphData(key4, value4)
		{
			plotShapeType = PlotShapeTypeEnum.RectAnglePoint,
			shapeGroupID = RectPoint.CreatRectID(x, y, height, width, angle, 4.0),
			shapeColor = color
		});
	}

	public void ClearPlotRect()
	{
		isDrawRectShapePointEnable = false;
		wCPGraphDatas.RemoveAll((WCPGraphData c) => c.plotShapeType == PlotShapeTypeEnum.RectCenterPoint || c.plotShapeType == PlotShapeTypeEnum.RectAnglePoint);
	}

	public void CreatePlotCircle(double x, double y, double xRadius, double yRadius, double angle, string color, string fillColor, double Opacity, double StrokeThickness, string Tips)
	{
		isDrawCircleShapePointEnable = true;
		double num = x - xRadius;
		double num2 = y - yRadius;
		double num3 = x + xRadius;
		double num4 = y - yRadius;
		double num5 = x + xRadius;
		double num6 = y + yRadius;
		double num7 = x - xRadius;
		double num8 = y + yRadius;
		double key = (num - x) * Math.Cos(angle * Math.PI / 180.0) - (num2 - y) * Math.Sin(angle * Math.PI / 180.0) + x;
		double value = (num - x) * Math.Sin(angle * Math.PI / 180.0) - (num2 - y) * Math.Cos(angle * Math.PI / 180.0) + y;
		double key2 = (num3 - x) * Math.Cos(angle * Math.PI / 180.0) - (num4 - y) * Math.Sin(angle * Math.PI / 180.0) + x;
		double value2 = (num3 - x) * Math.Sin(angle * Math.PI / 180.0) - (num4 - y) * Math.Cos(angle * Math.PI / 180.0) + y;
		double key3 = (num5 - x) * Math.Cos(angle * Math.PI / 180.0) - (num6 - y) * Math.Sin(angle * Math.PI / 180.0) + x;
		double value3 = (num5 - x) * Math.Sin(angle * Math.PI / 180.0) - (num6 - y) * Math.Cos(angle * Math.PI / 180.0) + y;
		double key4 = (num7 - x) * Math.Cos(angle * Math.PI / 180.0) - (num8 - y) * Math.Sin(angle * Math.PI / 180.0) + x;
		double value4 = (num7 - x) * Math.Sin(angle * Math.PI / 180.0) - (num8 - y) * Math.Cos(angle * Math.PI / 180.0) + y;
		wCPGraphDatas.Add(new WCPGraphData(x, y)
		{
			plotShapeType = PlotShapeTypeEnum.CircleCenterPoint,
			shapeGroupID = CirclePoint.CreateShapeID(x, y, xRadius, yRadius, angle, 0.0),
			shapeWidth = xRadius,
			shapeHeight = yRadius,
			shapeColor = color,
			shapeFillColor = fillColor,
			shapeOpacity = Opacity,
			shapeStrokeThickness = StrokeThickness,
			shapeTip = Tips
		});
		wCPGraphDatas.Add(new WCPGraphData(key, value)
		{
			plotShapeType = PlotShapeTypeEnum.CircleCornerPoint,
			shapeGroupID = CirclePoint.CreateShapeID(x, y, xRadius, yRadius, angle, 1.0),
			shapeWidth = xRadius,
			shapeHeight = yRadius,
			shapeColor = color
		});
		wCPGraphDatas.Add(new WCPGraphData(key2, value2)
		{
			plotShapeType = PlotShapeTypeEnum.CircleCornerPoint,
			shapeGroupID = CirclePoint.CreateShapeID(x, y, xRadius, yRadius, angle, 2.0),
			shapeWidth = xRadius,
			shapeHeight = yRadius,
			shapeColor = color
		});
		wCPGraphDatas.Add(new WCPGraphData(key3, value3)
		{
			plotShapeType = PlotShapeTypeEnum.CircleCornerPoint,
			shapeGroupID = CirclePoint.CreateShapeID(x, y, xRadius, yRadius, angle, 3.0),
			shapeWidth = xRadius,
			shapeHeight = yRadius,
			shapeColor = color
		});
		wCPGraphDatas.Add(new WCPGraphData(key4, value4)
		{
			plotShapeType = PlotShapeTypeEnum.CircleCornerPoint,
			shapeGroupID = CirclePoint.CreateShapeID(x, y, xRadius, yRadius, angle, 4.0),
			shapeWidth = xRadius,
			shapeHeight = yRadius,
			shapeColor = color
		});
	}

	public void ClearPlotCircle()
	{
		isDrawCircleShapePointEnable = false;
		wCPGraphDatas.RemoveAll((WCPGraphData c) => c.plotShapeType == PlotShapeTypeEnum.CircleCenterPoint || c.plotShapeType == PlotShapeTypeEnum.CircleCornerPoint);
	}

	public void CreatePlotPolygon(double[] xArg, double[] yArg, string color, string fillColor, double Opacity, double StrokeThickness, string Tips)
	{
		isDrawPolygonShapePointEnable = true;
		if (xArg != null && yArg != null && xArg.Count() >= 3 && yArg.Count() >= 3)
		{
			int num = Math.Max(xArg.Count(), yArg.Count());
			wCPGraphDatas.Add(new WCPGraphData(xArg[0], yArg[0])
			{
				plotShapeType = PlotShapeTypeEnum.PolygonFirstPoint,
				shapeGroupID = PolygonPoint.CreatePolygonID(xArg[0], yArg[0], xArg[1], yArg[1], xArg[num - 1], yArg[num - 1], num, 0.0),
				shapeColor = color,
				shapeFillColor = fillColor,
				shapeOpacity = Opacity,
				shapeStrokeThickness = StrokeThickness,
				shapeTip = Tips
			});
			for (int i = 1; i <= num - 1; i++)
			{
				wCPGraphDatas.Add(new WCPGraphData(xArg[i], yArg[i])
				{
					plotShapeType = PlotShapeTypeEnum.PolygonNodePoint,
					shapeGroupID = PolygonPoint.CreatePolygonID(xArg[0], yArg[0], xArg[1], yArg[1], xArg[num - 1], yArg[num - 1], num, i),
					shapeColor = color
				});
			}
		}
	}

	public void ClearPlotPolygon()
	{
		isDrawPolygonShapePointEnable = false;
		wCPGraphDatas.RemoveAll((WCPGraphData c) => c.plotShapeType == PlotShapeTypeEnum.PolygonFirstPoint || c.plotShapeType == PlotShapeTypeEnum.PolygonNodePoint);
	}

	public void CreatePlotLine(double x1, double y1, double x2, double y2, string color, string fillColor, double Opacity, double StrokeThickness, string Tips)
	{
		isDrawLineShapePointEnable = true;
		wCPGraphDatas.Add(new WCPGraphData(x1, y1)
		{
			plotShapeType = PlotShapeTypeEnum.LineStartPoint,
			shapeGroupID = LinePoint.CreateLineID(x1, y1, x2, y2, 0.0),
			shapeColor = color,
			shapeFillColor = fillColor,
			shapeOpacity = Opacity,
			shapeStrokeThickness = StrokeThickness,
			shapeTip = Tips
		});
		wCPGraphDatas.Add(new WCPGraphData(x2, y2)
		{
			plotShapeType = PlotShapeTypeEnum.LineEndPoint,
			shapeGroupID = LinePoint.CreateLineID(x1, y1, x2, y2, 1.0),
			shapeColor = color
		});
	}

	public void ClearPlotLine()
	{
		isDrawLineShapePointEnable = false;
		wCPGraphDatas.RemoveAll((WCPGraphData c) => c.plotShapeType == PlotShapeTypeEnum.LineStartPoint || c.plotShapeType == PlotShapeTypeEnum.LineEndPoint);
	}

	public void CreatePlotShowText(double x1, double y1, string showText, string color, double Opacity, double fontSize)
	{
		isDrawTextShapePointEnable = true;
		wCPGraphDatas.Add(new WCPGraphData(x1, y1)
		{
			plotShapeType = PlotShapeTypeEnum.TextPoint,
			shapeGroupID = TextPoint.CreateTextPointID(x1, y1),
			shapeColor = color,
			shapeOpacity = Opacity,
			shapeFontsize = fontSize,
			shapeShowText = showText
		});
	}

	public void ClearPlotShowText()
	{
		isDrawTextShapePointEnable = false;
		wCPGraphDatas.RemoveAll((WCPGraphData c) => c.plotShapeType == PlotShapeTypeEnum.TextPoint);
	}
}
