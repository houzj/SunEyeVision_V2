using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.WpfCustomPlot.Draw;
using SunEyeVision.WpfCustomPlot.PlotBaseData;

namespace SunEyeVision.WpfCustomPlot;

public partial class WCustomPlotControl : Control, IComponentConnector
{
	public delegate void ScaleChangeEvent(double Scale);

	public delegate void DrawCompleteEvent(double count1, double count2, double time, string remark);

	public delegate void SelectPointChangeEvent(double x, double y);

	private DrawingCanvas vCanvas;

	private DrawingVisual drawingVisual = new DrawingVisual();

	public WCustomPolt wCustomPolt = new WCustomPolt();

	private double halfThickness = 0.0;

	public bool isNeedTimerDraw = false;

	private double pm = 1.0;

	private double maxYValue = 0.0;

	private double minYValue = 0.0;

	private Drawer drawer_Mid_Vert = new Drawer();

	private Drawer drawer_Side_Vert = new Drawer();

	private Drawer drawer_Base_Bottom = new Drawer();

	private Drawer drawer_Tick_Bottom = new Drawer();

	private Drawer drawer_SubTick_Bottom = new Drawer();

	private Drawer drawer_TickLable_Bottom = new Drawer();

	private Drawer drawer_Mid_Hori = new Drawer();

	private Drawer drawer_Side_Hori = new Drawer();

	private Drawer drawer_Base_Left = new Drawer();

	private Drawer drawer_Tick_Left = new Drawer();

	private Drawer drawer_SubTick_Left = new Drawer();

	private Drawer drawer_TickLable_Left = new Drawer();

	private double time = 0.0;

	private bool isShowRectInfo = true;

	private string msgtext = "";

	private bool isDragging = false;

	private Point mouseOffset;

	private double theTop;

	private double theLeft;

	private PlotPoint curMovePoint;

	private double x_upperMax;

	private double x_lowerMin;

	private double y_upperMax;

	private double y_lowerMin;

	public static readonly DependencyProperty PlotPointDataProperty = DependencyProperty.Register("PlotPointData", typeof(ObservableCollection<WPlotPoint>), typeof(WCustomPlotControl), new PropertyMetadata(new ObservableCollection<WPlotPoint>(), PlotPointDataPropertyChanged));

	public static readonly DependencyProperty UpperPlotPointDataProperty = DependencyProperty.Register("UpperPlotPointData", typeof(ObservableCollection<WPlotPoint>), typeof(WCustomPlotControl), new PropertyMetadata(new ObservableCollection<WPlotPoint>(), UpperPlotPointDataPropertyChanged));

	public static readonly DependencyProperty LowerPlotPointDataProperty = DependencyProperty.Register("LowerPlotPointData", typeof(ObservableCollection<WPlotPoint>), typeof(WCustomPlotControl), new PropertyMetadata(new ObservableCollection<WPlotPoint>(), LowerPlotPointDataPropertyChanged));

	public static readonly DependencyProperty LineColorProperty = DependencyProperty.Register("LineColor", typeof(Brush), typeof(WCustomPlotControl), new PropertyMetadata(Brushes.Green, LineColorPropertyChanged));

	public static readonly DependencyProperty PointColorProperty = DependencyProperty.Register("PointColor", typeof(Brush), typeof(WCustomPlotControl), new PropertyMetadata(Brushes.Green, PointColorPropertyChanged));

	public static readonly DependencyProperty AxisColorrProperty = DependencyProperty.Register("AxisColor", typeof(Brush), typeof(WCustomPlotControl), new PropertyMetadata(Brushes.Green, AxisColorPropertyChanged));

	public static readonly DependencyProperty UpperLimitsColorProperty = DependencyProperty.Register("UpperLimitsColor", typeof(Brush), typeof(WCustomPlotControl), new PropertyMetadata(Brushes.Green, UpperLimitsColorPropertyChanged));

	public static readonly DependencyProperty LowerLimitsColorProperty = DependencyProperty.Register("LowerLimitsColor", typeof(Brush), typeof(WCustomPlotControl), new PropertyMetadata(Brushes.Green, LowerLimitsColorPropertyChanged));

	public static readonly DependencyProperty PlotBackgroundProperty = DependencyProperty.Register("PlotBackground", typeof(Brush), typeof(WCustomPlotControl), new PropertyMetadata(new SolidColorBrush(Color.FromRgb(56, 58, 60))));

	public static readonly DependencyProperty IsOpenLimitProperty = DependencyProperty.Register("IsOpenLimit", typeof(bool), typeof(WCustomPlotControl), new PropertyMetadata(false, IsOpenLimitPropertyChanged));

	public static readonly DependencyProperty LimitUpperValueProperty = DependencyProperty.Register("LimitUpperValue", typeof(float), typeof(WCustomPlotControl), new PropertyMetadata(0f, LimitUpperValuePropertyChanged));

	public static readonly DependencyProperty LimitLowerValueProperty = DependencyProperty.Register("LimitLowerValue", typeof(float), typeof(WCustomPlotControl), new PropertyMetadata(0f, LimitLowerValuePropertyChanged));

	private double lbWidth_left
	{
		get
		{
			return wCustomPolt._lbWidth_left;
		}
		set
		{
			wCustomPolt._lbWidth_left = value;
		}
	}

	public ObservableCollection<WPlotPoint> PlotPointData
	{
		get
		{
			return (ObservableCollection<WPlotPoint>)GetValue(PlotPointDataProperty);
		}
		set
		{
			SetValue(PlotPointDataProperty, value);
		}
	}

	public ObservableCollection<WPlotPoint> UpperPlotPointData
	{
		get
		{
			return (ObservableCollection<WPlotPoint>)GetValue(UpperPlotPointDataProperty);
		}
		set
		{
			SetValue(UpperPlotPointDataProperty, value);
		}
	}

	public ObservableCollection<WPlotPoint> LowerPlotPointData
	{
		get
		{
			return (ObservableCollection<WPlotPoint>)GetValue(LowerPlotPointDataProperty);
		}
		set
		{
			SetValue(LowerPlotPointDataProperty, value);
		}
	}

	public Brush LineColor
	{
		get
		{
			return (Brush)GetValue(LineColorProperty);
		}
		set
		{
			SetValue(LineColorProperty, value);
		}
	}

	public Brush PointColor
	{
		get
		{
			return (Brush)GetValue(PointColorProperty);
		}
		set
		{
			SetValue(PointColorProperty, value);
		}
	}

	public Brush AxisColor
	{
		get
		{
			return (Brush)GetValue(AxisColorrProperty);
		}
		set
		{
			SetValue(AxisColorrProperty, value);
		}
	}

	public Brush UpperLimitsColor
	{
		get
		{
			return (Brush)GetValue(UpperLimitsColorProperty);
		}
		set
		{
			SetValue(UpperLimitsColorProperty, value);
		}
	}

	public Brush LowerLimitsColor
	{
		get
		{
			return (Brush)GetValue(LowerLimitsColorProperty);
		}
		set
		{
			SetValue(LowerLimitsColorProperty, value);
		}
	}

	public Brush PlotBackground
	{
		get
		{
			return (Brush)GetValue(PlotBackgroundProperty);
		}
		set
		{
			SetValue(PlotBackgroundProperty, value);
		}
	}

	public bool IsOpenLimit
	{
		get
		{
			return (bool)GetValue(IsOpenLimitProperty);
		}
		set
		{
			SetValue(IsOpenLimitProperty, value);
		}
	}

	public float LimitUpperValue
	{
		get
		{
			return (float)GetValue(LimitUpperValueProperty);
		}
		set
		{
			SetValue(LimitUpperValueProperty, value);
		}
	}

	public float LimitLowerValue
	{
		get
		{
			return (float)GetValue(LimitLowerValueProperty);
		}
		set
		{
			SetValue(LimitLowerValueProperty, value);
		}
	}

	public event ScaleChangeEvent OnScaleChange;

	public event DrawCompleteEvent OnDrawComplete;

	public event SelectPointChangeEvent OnSelectPointChangeEvent;

	public void Init()
	{
		wCustomPolt.wCustomPlotControl = this;
	}

	public WCustomPlotControl()
	{
		InitializeComponent();
	}

	internal void TriggerOnSelectPointChange(double x, double y)
	{
		OnSelectPointChangeEvent?.Invoke(x, y);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		vCanvas = GetTemplateChild("vCanvas") as DrawingCanvas;
		vCanvas.AddVisual(drawingVisual);
		PresentationSource presentationSource = PresentationSource.FromVisual(this);
		if (presentationSource?.CompositionTarget != null)
		{
			pm = presentationSource.CompositionTarget.TransformFromDevice.M11;
		}
		Init();
		halfThickness = pm * 0.5;
		QCPParam._instrance.SetParam(pm, halfThickness);
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		Size newSize = sizeInfo.NewSize;
		double num = newSize.Height - 25.0 - 15.0;
		double num2 = newSize.Width - 15.0 - 15.0;
		newSize.Height = ((num <= 0.0) ? 1.0 : num);
		newSize.Width = ((num2 <= 0.0) ? 1.0 : num2);
		wCustomPolt.Update_iRect(newSize);
		Draw();
		OnScaleChange?.Invoke(GetScale());
	}

	public void Draw()
	{
		try
		{
			AxisClear();
			DrawingContext drawingContext = drawingVisual.RenderOpen();
			AxisDraw(drawingContext);
			PlotDraw(drawingContext);
			drawingContext.Close();
		}
		catch (Exception)
		{
		}
	}

	public void TimerDraw()
	{
		isNeedTimerDraw = true;
	}

	private void PlotDraw(DrawingContext dc)
	{
		msgtext = "";
		DateTime now = DateTime.Now;
		for (int i = 0; i < Enumerable.Count(wCustomPolt.wCPGraphs); i++)
		{
			wCustomPolt.wCPGraphs[i].Clear();
			wCustomPolt.wCPGraphs[i].Draw(dc);
			msgtext += string.Format("{0}\n Draw耗时【{1}】\n", DateTime.Now.ToString("HH:mm:ss fff"), (DateTime.Now - now).TotalMilliseconds.ToString("0.0"));
			now = DateTime.Now;
			wCustomPolt.wCPGraphs[i].GetMouseClosePoint(curMovePoint);
			now = DateTime.Now;
			if (curMovePoint != null && isShowRectInfo && curMovePoint.x >= wCustomPolt.defaultAxisRect.Left() && curMovePoint.x <= wCustomPolt.defaultAxisRect.Right() && curMovePoint.y <= wCustomPolt.defaultAxisRect.Bottom() && curMovePoint.y >= wCustomPolt.defaultAxisRect.Top())
			{
				wCustomPolt.wCPGraphs[i].DrawFollowRect(dc);
			}
		}
	}

	private void AxisDraw(DrawingContext dc)
	{
		int num = -1;
		double num2 = 0.0;
		if (lbWidth_left == 0.0)
		{
			wCustomPolt.Update();
		}
		lbWidth_left = GetMaxTickLabelSize();
		wCustomPolt.Update_mRect();
		wCustomPolt.xAxis.mAxisRect.SetOrigonX(lbWidth_left + wCustomPolt.xAxis.mAxisRect.iRect.Left);
		int count = wCustomPolt.xAxis.mTickVector.Count;
		if (wCustomPolt.xAxis.mRange.Lower < 0.0 && wCustomPolt.xAxis.mRange.Upper > 0.0)
		{
			for (int i = 0; i < count; i++)
			{
				double num3 = wCustomPolt.xAxis.mRange.Size * 1E-06;
				if (Math.Abs(wCustomPolt.xAxis.mTickVector[i]) < num3)
				{
					num = i;
					num2 = (int)Math.Round(wCustomPolt.xAxis.CoordToPixel(wCustomPolt.xAxis.mTickVector[i]));
					DrawLine(num2 + halfThickness, (double)(int)Math.Round(wCustomPolt.xAxis.mAxisRect.Bottom()) + halfThickness, num2 + halfThickness, (double)(int)Math.Round(wCustomPolt.xAxis.mAxisRect.Top()) + halfThickness, drawer_Mid_Vert);
				}
			}
		}
		drawer_Mid_Vert.Draw(dc);
		for (int j = 0; j < count; j++)
		{
			if (j != num)
			{
				num2 = (int)Math.Round(wCustomPolt.xAxis.CoordToPixel(wCustomPolt.xAxis.mTickVector[j]));
				DrawLine(num2 + halfThickness, (double)(int)Math.Round(wCustomPolt.xAxis.mAxisRect.Bottom()) + halfThickness, num2 + halfThickness, (double)(int)Math.Round(wCustomPolt.xAxis.mAxisRect.Top()) + halfThickness, drawer_Side_Vert);
			}
		}
		drawer_Side_Vert.Draw(dc);
		num = -1;
		int count2 = wCustomPolt.yAxis.mTickVector.Count;
		if (wCustomPolt.yAxis.mRange.Lower < 0.0 && wCustomPolt.yAxis.mRange.Upper > 0.0)
		{
			for (int k = 0; k < count2; k++)
			{
				double num4 = wCustomPolt.yAxis.mRange.Size * 1E-06;
				if (Math.Abs(wCustomPolt.yAxis.mTickVector[k]) < num4)
				{
					num = k;
					num2 = (int)Math.Round(wCustomPolt.yAxis.CoordToPixel(wCustomPolt.yAxis.mTickVector[k]));
					DrawLine((double)(int)Math.Round(wCustomPolt.yAxis.mAxisRect.Left()) + halfThickness, num2 + halfThickness, (double)(int)Math.Round(wCustomPolt.yAxis.mAxisRect.Right()) + halfThickness, num2 + halfThickness, drawer_Mid_Hori);
				}
			}
		}
		drawer_Mid_Hori.Draw(dc);
		for (int l = 0; l < count2; l++)
		{
			if (l != num)
			{
				num2 = (int)Math.Round(wCustomPolt.yAxis.CoordToPixel(wCustomPolt.yAxis.mTickVector[l]));
				DrawLine((double)(int)Math.Round(wCustomPolt.yAxis.mAxisRect.Left()) + halfThickness, num2 + halfThickness, (double)(int)Math.Round(wCustomPolt.yAxis.mAxisRect.Right()) + halfThickness, num2 + halfThickness, drawer_Side_Hori);
			}
		}
		drawer_Side_Hori.Draw(dc);
		double num5 = 0.0;
		double num6 = 0.0;
		int num7 = 0;
		Point origin = default;
		Rect mRect = wCustomPolt.xAxis.mAxisRect.mRect;
		double offset = 0.0;
		GetOrignPoint(WCPAxis.AxisType.atBottom, mRect, offset, out origin);
		DrawLine((double)(int)Math.Round(origin.X) + halfThickness, (double)(int)Math.Round(origin.Y) + halfThickness, (double)(int)Math.Round(origin.X + mRect.Width) + halfThickness, (double)(int)Math.Round(origin.Y) + halfThickness, drawer_Base_Bottom);
		drawer_Base_Bottom.Draw(dc);
		List<double> list = new List<double>();
		for (int m = 0; m < wCustomPolt.xAxis.mTickVector.Count; m++)
		{
			list.Add(wCustomPolt.xAxis.CoordToPixel(wCustomPolt.xAxis.mTickVector[m]));
		}
		double num8 = 5.0;
		double num9 = 0.0;
		int tickDir = 1;
		GetTickDir(WCPAxis.AxisType.atBottom, out tickDir);
		foreach (double item in list)
		{
			DrawLine((double)(int)Math.Round(item + num5) + halfThickness, (double)(int)Math.Round(origin.Y - num9 * (double)tickDir + num6) + halfThickness, (double)(int)Math.Round(item + num5) + halfThickness, (double)(int)Math.Round(origin.Y + num8 * (double)tickDir + num6) + halfThickness, drawer_Tick_Bottom);
		}
		drawer_Tick_Bottom.Draw(dc);
		double num10 = 2.0;
		double num11 = 0.0;
		List<double> list2 = new List<double>();
		for (int n = 0; n < wCustomPolt.xAxis.mSubTickVector.Count; n++)
		{
			list2.Add(wCustomPolt.xAxis.CoordToPixel(wCustomPolt.xAxis.mSubTickVector[n]));
		}
		foreach (double item2 in list2)
		{
			DrawLine((double)(int)Math.Round(item2 + num5) + halfThickness, (double)(int)Math.Round(origin.Y - num11 * (double)tickDir + num6) + halfThickness, (double)(int)Math.Round(item2 + num5) + halfThickness, (double)(int)Math.Round(origin.Y + num10 * (double)tickDir + num6) + halfThickness, drawer_SubTick_Bottom);
		}
		drawer_SubTick_Bottom.Draw(dc);
		List<string> list3 = new List<string>();
		for (int num12 = 0; num12 < wCustomPolt.xAxis.mTickVector.Count; num12++)
		{
			list3.Add(wCustomPolt.xAxis.mTickVectorLabels[num12]);
		}
		Size tickLabelsSize = default;
		if (wCustomPolt.xAxis.mTickVectorLabels.Count > 0)
		{
			int num13 = Math.Min(list.Count, list3.Count);
			int distanceToAxis = 3;
			for (int num14 = 0; num14 < num13; num14++)
			{
				PlaceTickLabel(drawer_TickLable_Bottom, list[num14], distanceToAxis, list3[num14], WCPAxis.AxisType.atBottom, ref tickLabelsSize, dc);
			}
		}
		GetOrignPoint(WCPAxis.AxisType.atLeft, mRect, offset, out origin);
		DrawLine((double)(int)Math.Round(origin.X) + halfThickness, (double)(int)Math.Round(origin.Y) + halfThickness, (double)(int)Math.Round(origin.X) + halfThickness, (double)(int)Math.Round(origin.Y - mRect.Height) + halfThickness, drawer_Base_Left);
		drawer_Base_Left.Draw(dc);
		list.Clear();
		for (int num15 = 0; num15 < wCustomPolt.yAxis.mTickVector.Count; num15++)
		{
			list.Add(wCustomPolt.yAxis.CoordToPixel(wCustomPolt.yAxis.mTickVector[num15]));
		}
		GetTickDir(WCPAxis.AxisType.atLeft, out tickDir);
		foreach (double item3 in list)
		{
			DrawLine((double)(int)Math.Round(origin.X - num9 * (double)tickDir + num6) + halfThickness, (double)(int)Math.Round(item3 + num6) + halfThickness, (double)(int)Math.Round(origin.X + num8 * (double)tickDir + num6) + halfThickness, (double)(int)Math.Round(item3 + num6) + halfThickness, drawer_Tick_Left);
		}
		drawer_Tick_Left.Draw(dc);
		list2.Clear();
		for (int num16 = 0; num16 < wCustomPolt.yAxis.mSubTickVector.Count; num16++)
		{
			list2.Add(wCustomPolt.yAxis.CoordToPixel(wCustomPolt.yAxis.mSubTickVector[num16]));
		}
		foreach (double item4 in list2)
		{
			DrawLine((double)(int)Math.Round(origin.X - num11 * (double)tickDir + num6) + halfThickness, (double)(int)Math.Round(item4 + num6) + halfThickness, (double)(int)Math.Round(origin.X + num10 * (double)tickDir + num6) + halfThickness, (double)(int)Math.Round(item4 + num6) + halfThickness, drawer_SubTick_Left);
		}
		drawer_SubTick_Left.Draw(dc);
		List<string> list4 = new List<string>();
		for (int num17 = 0; num17 < wCustomPolt.yAxis.mTickVector.Count; num17++)
		{
			list4.Add(wCustomPolt.yAxis.mTickVectorLabels[num17]);
		}
		Size tickLabelsSize2 = default;
		if (wCustomPolt.yAxis.mTickVectorLabels.Count > 0)
		{
			int num18 = Math.Min(list.Count, list4.Count);
			int distanceToAxis2 = 7;
			for (int num19 = 0; num19 < num18; num19++)
			{
				PlaceTickLabel(drawer_TickLable_Left, list[num19], distanceToAxis2, list4[num19], WCPAxis.AxisType.atLeft, ref tickLabelsSize2, dc);
			}
		}
	}

	private void GetOrignPoint(WCPAxis.AxisType type, Rect rect, double offset, out Point origin)
	{
		origin = default;
		switch (type)
		{
		case WCPAxis.AxisType.atLeft:
			origin = new Point(0.0 - offset, 0.0);
			origin.Offset(rect.BottomLeft.X, rect.BottomLeft.Y);
			break;
		case WCPAxis.AxisType.atRight:
			origin = new Point(offset, 0.0);
			origin.Offset(rect.BottomRight.X, rect.BottomRight.Y);
			break;
		case WCPAxis.AxisType.atTop:
			origin = new Point(0.0, 0.0 - offset);
			origin.Offset(rect.TopLeft.X, rect.TopLeft.Y);
			break;
		case WCPAxis.AxisType.atBottom:
			origin = new Point(0.0, offset);
			origin.Offset(rect.BottomLeft.X, rect.BottomLeft.Y);
			break;
		}
	}

	private void GetTickDir(WCPAxis.AxisType type, out int tickDir)
	{
		tickDir = ((type != WCPAxis.AxisType.atBottom && type != WCPAxis.AxisType.atRight) ? 1 : (-1));
	}

	private void AxisClear()
	{
		drawer_Mid_Vert.Clear();
		drawer_Side_Vert.Clear();
		drawer_Base_Bottom.Clear();
		drawer_Tick_Bottom.Clear();
		drawer_SubTick_Bottom.Clear();
		drawer_TickLable_Bottom.Clear();
		drawer_Mid_Hori.Clear();
		drawer_Side_Hori.Clear();
		drawer_Base_Left.Clear();
		drawer_Tick_Left.Clear();
		drawer_SubTick_Left.Clear();
		drawer_TickLable_Left.Clear();
	}

	private TickLabelData GetTickLabelData(FormattedText front)
	{
		TickLabelData tickLabelData = new TickLabelData();
		Size finalSize = new Size(front.Width, front.Height);
		tickLabelData.FinalSize = finalSize;
		return tickLabelData;
	}

	private double GetMaxTickLabelSize()
	{
		double num = 0.0;
		if (wCustomPolt.yAxis.mTickVectorLabels == null)
		{
			wCustomPolt.Update();
		}
		foreach (string mTickVectorLabel in wCustomPolt.yAxis.mTickVectorLabels)
		{
			FormattedText formattedText = new FormattedText(mTickVectorLabel, CultureInfo.GetCultureInfo("en-us"), FlowDirection.LeftToRight, new Typeface("Ubuntu"), 11.0, new SolidColorBrush((Color)ColorConverter.ConvertFromString("#bebebe")));
			if (num <= formattedText.Width)
			{
				num = formattedText.Width;
			}
		}
		return num;
	}

	private void PlaceTickLabel(Drawer drawer_TickLable, double position, int distanceToAxis, string text, WCPAxis.AxisType type, ref Size tickLabelsSize, DrawingContext dc)
	{
		if (!string.IsNullOrEmpty(text))
		{
			Point point = default;
			Rect mRect = wCustomPolt.yAxis.mAxisRect.mRect;
			int num = 0;
			FormattedText formattedText = new FormattedText(text, CultureInfo.GetCultureInfo("en-us"), FlowDirection.LeftToRight, new Typeface("Ubuntu"), 11.0, new SolidColorBrush((Color)ColorConverter.ConvertFromString("#bebebe")));
			TickLabelData tickLabelData = GetTickLabelData(formattedText);
			tickLabelsSize = tickLabelData.FinalSize;
			switch (type)
			{
			case WCPAxis.AxisType.atLeft:
				point = new Point(mRect.Left - tickLabelData.FinalSize.Width - (double)distanceToAxis - (double)num, position - tickLabelData.FinalSize.Height / 2.0);
				break;
			case WCPAxis.AxisType.atRight:
				point = new Point(mRect.Right + (double)distanceToAxis + (double)num, position - tickLabelData.FinalSize.Height / 2.0);
				break;
			case WCPAxis.AxisType.atTop:
				point = new Point(position - tickLabelData.FinalSize.Width / 2.0, mRect.Top - (double)distanceToAxis - (double)num);
				break;
			case WCPAxis.AxisType.atBottom:
				point = new Point(position - tickLabelData.FinalSize.Width / 2.0, mRect.Bottom + (double)distanceToAxis + (double)num);
				break;
			}
			dc.DrawText(formattedText, new Point(point.X, (double)(int)point.Y + halfThickness));
		}
	}

	private void DrawLine(double x1, double y1, double x2, double y2, Drawer drawer)
	{
		PathFigure pathFigure = new PathFigure
		{
			IsClosed = false,
			IsFilled = false
		};
		pathFigure.StartPoint = new Point(x1, y1);
		LineSegment lineSegment = new LineSegment();
		lineSegment.Point = new Point
		{
			X = x2,
			Y = y2
		};
		PathSegmentCollection pathSegmentCollection = new PathSegmentCollection();
		pathSegmentCollection.Add(lineSegment);
		pathFigure.Segments = pathSegmentCollection;
		drawer.AddFigure(pathFigure);
	}

	private void Control_MouseMove(object sender, MouseEventArgs e)
	{
		Point position = e.GetPosition(this);
		position = new Point(Math.Round(position.X), Math.Round(position.Y));
		curMovePoint = new PlotPoint(position.X, position.Y);
		if (isDragging)
		{
			if (e.LeftButton != MouseButtonState.Pressed)
			{
				isDragging = false;
				return;
			}
			for (int i = 0; i < wCustomPolt.defaultAxisRect.mRangeDragHorzAxis.Count; i++)
			{
				WCPAxis wCPAxis = wCustomPolt.defaultAxisRect.mRangeDragHorzAxis[i];
				double num = wCPAxis.PixelToCoord(mouseOffset.X) - wCPAxis.PixelToCoord(position.X);
				WCPRange wCPRange = wCustomPolt.defaultAxisRect.mDragStartHorzRange[i];
				wCPAxis.SetRange(wCPRange.Lower + num, wCPRange.Upper + num);
			}
			for (int j = 0; j < wCustomPolt.defaultAxisRect.mRangeDragVertAxis.Count; j++)
			{
				WCPAxis wCPAxis2 = wCustomPolt.defaultAxisRect.mRangeDragVertAxis[j];
				double num2 = wCPAxis2.PixelToCoord(mouseOffset.Y) - wCPAxis2.PixelToCoord(position.Y);
				WCPRange wCPRange2 = wCustomPolt.defaultAxisRect.mDragStartVertRange[j];
				wCPAxis2.SetRange(wCPRange2.Lower + num2, wCPRange2.Upper + num2);
			}
			wCustomPolt.Update();
		}
		wCustomPolt.GraphNearest(curMovePoint);
		if (isShowRectInfo || isDragging)
		{
			Draw();
		}
		if (isDragging)
		{
			OnScaleChange?.Invoke(GetScale());
		}
	}

	private void Control_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		theTop = (double)vCanvas.GetValue(Canvas.TopProperty);
		theLeft = (double)vCanvas.GetValue(Canvas.LeftProperty);
		mouseOffset = e.GetPosition(vCanvas);
		mouseOffset = new Point(Math.Round(mouseOffset.X), Math.Round(mouseOffset.Y));
		isDragging = true;
		wCustomPolt.ChangeSelected();
		Draw();
		wCustomPolt.defaultAxisRect.mDragStartHorzRange.Clear();
		foreach (WCPAxis item in wCustomPolt.defaultAxisRect.mRangeDragHorzAxis)
		{
			wCustomPolt.defaultAxisRect.mDragStartHorzRange.Add(item.mRange);
		}
		wCustomPolt.defaultAxisRect.mDragStartVertRange.Clear();
		foreach (WCPAxis item2 in wCustomPolt.defaultAxisRect.mRangeDragVertAxis)
		{
			wCustomPolt.defaultAxisRect.mDragStartVertRange.Add(item2.mRange);
		}
		(sender as FrameworkElement).CaptureMouse();
	}

	private void Control_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (isDragging)
		{
			isDragging = false;
		}
		(sender as FrameworkElement).ReleaseMouseCapture();
	}

	private void Control_MouseWheel(object sender, MouseWheelEventArgs e)
	{
		double delta = e.Delta;
		Point position = e.GetPosition(vCanvas);
		ScaleChange(delta, position);
		OnScaleChange?.Invoke(GetScale());
	}

	public void ScaleChange(double delta, Point point)
	{
		Point point2 = point;
		point2 = new Point(Math.Round(point2.X), Math.Round(point2.Y));
		double y = delta / 120.0;
		if (point2.X >= wCustomPolt.defaultAxisRect.mRect.X && point2.X <= wCustomPolt.defaultAxisRect.mRect.X + wCustomPolt.defaultAxisRect.mRect.Width)
		{
			double factor = Math.Pow(wCustomPolt.defaultAxisRect.mRangeZoomFactorHorz, y);
			foreach (WCPAxis item in wCustomPolt.defaultAxisRect.mRangeZoomHorzAxis)
			{
				item.ScaleRange(factor, item.PixelToCoord(point2.X));
			}
		}
		if (point2.Y >= wCustomPolt.defaultAxisRect.mRect.Y && point2.Y <= wCustomPolt.defaultAxisRect.mRect.Y + wCustomPolt.defaultAxisRect.mRect.Height)
		{
			double factor = Math.Pow(wCustomPolt.defaultAxisRect.mRangeZoomFactorVert, y);
			foreach (WCPAxis item2 in wCustomPolt.defaultAxisRect.mRangeZoomVertAxis)
			{
				item2.ScaleRange(factor, item2.PixelToCoord(point2.Y));
			}
		}
		wCustomPolt.Update();
		Draw();
	}

	public double GetScale()
	{
		return wCustomPolt.xAxis.mRange.Size / wCustomPolt.xAxis.mAxisRect.Width();
	}

	public double GetScaleX()
	{
		return wCustomPolt.xAxis.mRange.Size / wCustomPolt.xAxis.mAxisRect.Width();
	}

	public double GetScaleY()
	{
		return wCustomPolt.yAxis.mRange.Size / wCustomPolt.yAxis.mAxisRect.Height();
	}

	public void Enlarge()
	{
		double delta = 120.0;
		double x = wCustomPolt.defaultAxisRect.mRect.Left + wCustomPolt.defaultAxisRect.mRect.Width / 2.0;
		double y = wCustomPolt.defaultAxisRect.mRect.Top + wCustomPolt.defaultAxisRect.mRect.Height / 2.0;
		ScaleChange(delta, new Point(x, y));
		OnScaleChange?.Invoke(GetScale());
	}

	public void Shrink()
	{
		double delta = -120.0;
		double x = wCustomPolt.defaultAxisRect.mRect.Left + wCustomPolt.defaultAxisRect.mRect.Width / 2.0;
		double y = wCustomPolt.defaultAxisRect.mRect.Top + wCustomPolt.defaultAxisRect.mRect.Height / 2.0;
		ScaleChange(delta, new Point(x, y));
		OnScaleChange?.Invoke(GetScale());
	}

	public void Restore()
	{
		x_upperMax = double.MinValue;
		x_lowerMin = double.MaxValue;
		y_upperMax = double.MinValue;
		y_lowerMin = double.MaxValue;
		foreach (WCPGraph wCPGraph in wCustomPolt.wCPGraphs)
		{
			wCPGraph.GetDataRange(out var x_upper, out var x_lower, out var y_upper, out var y_lower);
			if (x_upper > x_upperMax)
			{
				x_upperMax = x_upper;
			}
			if (x_lower < x_lowerMin)
			{
				x_lowerMin = x_lower;
			}
			if (y_upper > y_upperMax)
			{
				y_upperMax = y_upper;
			}
			if (y_lower < y_lowerMin)
			{
				y_lowerMin = y_lower;
			}
		}
		if (x_upperMax != double.MinValue && x_lowerMin != double.MaxValue && y_upperMax != double.MinValue && y_lowerMin != double.MaxValue)
		{
			wCustomPolt.xAxis.mRange.Upper = x_upperMax;
			wCustomPolt.xAxis.mRange.Lower = x_lowerMin;
			wCustomPolt.yAxis.mRange.Upper = y_upperMax;
			wCustomPolt.yAxis.mRange.Lower = y_lowerMin;
			wCustomPolt.Update();
			OnScaleChange?.Invoke(GetScale());
		}
	}

	public void RestoreXYSame()
	{
		x_upperMax = double.MinValue;
		x_lowerMin = double.MaxValue;
		y_upperMax = double.MinValue;
		y_lowerMin = double.MaxValue;
		foreach (WCPGraph wCPGraph in wCustomPolt.wCPGraphs)
		{
			wCPGraph.GetDataRange(out var x_upper, out var x_lower, out var y_upper, out var y_lower);
			if (x_upper > x_upperMax)
			{
				x_upperMax = x_upper;
			}
			if (x_lower < x_lowerMin)
			{
				x_lowerMin = x_lower;
			}
			if (y_upper > y_upperMax)
			{
				y_upperMax = y_upper;
			}
			if (y_lower < y_lowerMin)
			{
				y_lowerMin = y_lower;
			}
		}
		if (x_upperMax != double.MinValue && x_lowerMin != double.MaxValue && y_upperMax != double.MinValue && y_lowerMin != double.MaxValue)
		{
			double num = Math.Abs(x_upperMax - x_lowerMin);
			double num2 = Math.Abs(y_upperMax - y_lowerMin);
			double num3 = Math.Max(num, num2);
			double num4 = wCustomPolt.defaultAxisRect.Height();
			double num5 = wCustomPolt.defaultAxisRect.Width();
			double num6 = num / num5;
			double num7 = num2 / num4;
			double num8 = num5 / num4;
			double num9 = num2 / 2.0 + y_lowerMin;
			double num10 = num / 2.0 + x_lowerMin;
			if (num6 > num7)
			{
				wCustomPolt.yAxis.mRange.Upper = num9 + num4 * num6 / 2.0;
				wCustomPolt.yAxis.mRange.Lower = num9 - num4 * num6 / 2.0;
				wCustomPolt.xAxis.mRange.Upper = num10 + num5 * num6 / 2.0;
				wCustomPolt.xAxis.mRange.Lower = num10 - num5 * num6 / 2.0;
			}
			else
			{
				wCustomPolt.xAxis.mRange.Upper = num10 + num5 * num7 / 2.0;
				wCustomPolt.xAxis.mRange.Lower = num10 - num5 * num7 / 2.0;
				wCustomPolt.yAxis.mRange.Upper = num9 + num4 * num7 / 2.0;
				wCustomPolt.yAxis.mRange.Lower = num9 - num4 * num7 / 2.0;
			}
			wCustomPolt.Update();
			OnScaleChange?.Invoke(GetScale());
		}
	}

	public void DrawRestore()
	{
		RestoreXYSame();
		Draw();
	}

	public void PointPixelToCoord(Point pixPoint, out Point cooPoint)
	{
		cooPoint = default;
		bool flag = false;
		cooPoint.X = wCustomPolt.xAxis.PixelToCoord(pixPoint.X);
		cooPoint.Y = wCustomPolt.yAxis.PixelToCoord(pixPoint.Y);
	}

	public void PointCoordToPixel(Point cooPoint, out Point pixPoint)
	{
		pixPoint = default;
		bool flag = false;
		pixPoint.X = wCustomPolt.xAxis.CoordToPixel(cooPoint.X);
		pixPoint.Y = wCustomPolt.yAxis.CoordToPixel(cooPoint.Y);
	}

	public void SetAxisRange_X(double lower, double upper)
	{
		wCustomPolt.xAxis.mRange.Lower = lower;
		wCustomPolt.xAxis.mRange.Upper = upper;
		wCustomPolt.Update();
		OnScaleChange?.Invoke(GetScale());
	}

	public void SetAxisRange_XAndAutoY(double lower, double upper)
	{
		wCustomPolt.xAxis.mRange.Lower = lower;
		wCustomPolt.xAxis.mRange.Upper = upper;
		wCustomPolt.Update();
		OnScaleChange?.Invoke(GetScale());
	}

	public void SetAxisRange_Y(double lower, double upper)
	{
		wCustomPolt.yAxis.mRange.Lower = lower;
		wCustomPolt.yAxis.mRange.Upper = upper;
		wCustomPolt.Update();
		OnScaleChange?.Invoke(GetScale());
	}

	public void SetSelectedPoint(float x, float y)
	{
		double x2 = wCustomPolt.xAxis.CoordToPixel(x);
		double y2 = wCustomPolt.yAxis.CoordToPixel(y);
		curMovePoint = new PlotPoint(x2, y2);
	}

	public void SetRectInfoShow(bool isShow)
	{
		isShowRectInfo = isShow;
	}

	private static void PlotPointDataPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		WCustomPlotControl wCustomPlotControl = d as WCustomPlotControl;
		ObservableCollection<WPlotPoint> observableCollection = e.NewValue as ObservableCollection<WPlotPoint>;
		if (e.OldValue != null)
		{
			CollectionChangedEventManager.RemoveHandler(e.OldValue as INotifyCollectionChanged, wCustomPlotControl.PlotPointList_CollectionChanged);
		}
		if (observableCollection != null)
		{
			CollectionChangedEventManager.AddHandler(observableCollection, wCustomPlotControl.PlotPointList_CollectionChanged);
		}
	}

	private void PlotPointList_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			List<double> lstx = new List<double>();
			List<double> lsty = new List<double>();
			ObservableCollection<WPlotPoint> lstdata = sender as ObservableCollection<WPlotPoint>;
			if (lstdata == null || lstdata.Count < 1)
			{
				break;
			}
			foreach (WPlotPoint item in lstdata)
			{
				lstx.Add(item.x);
				lsty.Add(item.y);
			}
			Dispatcher.Invoke(() =>
			{
				if (Enumerable.Count(wCustomPolt.wCPGraphs) == 0)
				{
					wCustomPolt.AddGraph();
				}
				wCustomPolt.wCPGraphs[0].SetData(lstx, lsty);
				int num = Enumerable.Count(lstdata);
				if (lstdata[num - 1].x <= 50.0)
				{
					wCustomPolt.wCustomPlotControl.SetAxisRange_X(0.0, 50.0);
				}
				if (lstdata[num - 1].x > 50.0)
				{
					wCustomPolt.wCustomPlotControl.SetAxisRange_X(lstdata[num - 1].x - 50.0, lstdata[num - 1].x);
				}
				if (lsty.Max() <= minYValue)
				{
					minYValue = lsty.Max();
					if (minYValue == maxYValue)
					{
						wCustomPolt.wCustomPlotControl.SetAxisRange_Y(minYValue * 2.0, 50.0);
					}
					else
					{
						wCustomPolt.wCustomPlotControl.SetAxisRange_Y(minYValue * 2.0, maxYValue * 2.0);
					}
				}
				else if (lsty.Max() > maxYValue)
				{
					maxYValue = lsty.Max();
					wCustomPolt.wCustomPlotControl.SetAxisRange_Y(minYValue * 2.0, maxYValue * 2.0);
				}
				wCustomPolt.wCustomPlotControl.Draw();
			});
			break;
		}
		case NotifyCollectionChangedAction.Remove:
			Dispatcher.Invoke(() =>
			{
				wCustomPolt.wCPGraphs[0].RemoveData();
			});
			break;
		case NotifyCollectionChangedAction.Reset:
			break;
		case NotifyCollectionChangedAction.Replace:
		case NotifyCollectionChangedAction.Move:
			break;
		}
	}

	private static void UpperPlotPointDataPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		WCustomPlotControl wCustomPlotControl = d as WCustomPlotControl;
		ObservableCollection<WPlotPoint> observableCollection = e.NewValue as ObservableCollection<WPlotPoint>;
		if (e.OldValue != null)
		{
			CollectionChangedEventManager.RemoveHandler(e.OldValue as INotifyCollectionChanged, wCustomPlotControl.UpperPlotPointList_CollectionChanged);
		}
		if (observableCollection != null)
		{
			CollectionChangedEventManager.AddHandler(observableCollection, wCustomPlotControl.UpperPlotPointList_CollectionChanged);
		}
	}

	private void UpperPlotPointList_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			List<double> lstx = new List<double>();
			List<double> lsty = new List<double>();
			ObservableCollection<WPlotPoint> lstdata = sender as ObservableCollection<WPlotPoint>;
			if (lstdata == null || lstdata.Count < 1)
			{
				break;
			}
			foreach (WPlotPoint item in lstdata)
			{
				lstx.Add(item.x);
				lsty.Add(item.y);
			}
			Dispatcher.Invoke(() =>
			{
				if (Enumerable.Count(wCustomPolt.wCPGraphs) == 1)
				{
					wCustomPolt.AddGraph();
				}
				wCustomPolt.wCPGraphs[1].SetData(lstx, lsty);
				int num = Enumerable.Count(lstdata);
				if (lstdata[num - 1].x <= 50.0)
				{
					wCustomPolt.wCustomPlotControl.SetAxisRange_X(0.0, 50.0);
				}
				if (lstdata[num - 1].x > 50.0)
				{
					wCustomPolt.wCustomPlotControl.SetAxisRange_X(lstdata[num - 1].x - 50.0, lstdata[num - 1].x);
				}
				if (lsty.Max() <= minYValue)
				{
					wCustomPolt.wCustomPlotControl.SetAxisRange_Y(minYValue * 2.0, maxYValue * 2.0);
				}
				else if (lsty.Max() > maxYValue)
				{
					maxYValue = lsty.Max();
					wCustomPolt.wCustomPlotControl.SetAxisRange_Y(minYValue * 2.0, maxYValue * 2.0);
				}
				wCustomPolt.wCustomPlotControl.Draw();
			});
			break;
		}
		case NotifyCollectionChangedAction.Remove:
			Dispatcher.Invoke(() =>
			{
				wCustomPolt.wCPGraphs[1].RemoveData();
			});
			break;
		case NotifyCollectionChangedAction.Reset:
			break;
		case NotifyCollectionChangedAction.Replace:
		case NotifyCollectionChangedAction.Move:
			break;
		}
	}

	private static void LowerPlotPointDataPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		WCustomPlotControl wCustomPlotControl = d as WCustomPlotControl;
		ObservableCollection<WPlotPoint> observableCollection = e.NewValue as ObservableCollection<WPlotPoint>;
		if (e.OldValue != null)
		{
			CollectionChangedEventManager.RemoveHandler(e.OldValue as INotifyCollectionChanged, wCustomPlotControl.LowerPlotPointList_CollectionChanged);
		}
		if (observableCollection != null)
		{
			CollectionChangedEventManager.AddHandler(observableCollection, wCustomPlotControl.LowerPlotPointList_CollectionChanged);
		}
	}

	private void LowerPlotPointList_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			List<double> lstx = new List<double>();
			List<double> lsty = new List<double>();
			ObservableCollection<WPlotPoint> lstdata = sender as ObservableCollection<WPlotPoint>;
			if (lstdata == null || lstdata.Count < 1)
			{
				break;
			}
			foreach (WPlotPoint item in lstdata)
			{
				lstx.Add(item.x);
				lsty.Add(item.y);
			}
			Dispatcher.Invoke(() =>
			{
				if (Enumerable.Count(wCustomPolt.wCPGraphs) == 2)
				{
					wCustomPolt.AddGraph();
				}
				wCustomPolt.wCPGraphs[2].SetData(lstx, lsty);
				int num = Enumerable.Count(lstdata);
				if (lstdata[num - 1].x <= 50.0)
				{
					wCustomPolt.wCustomPlotControl.SetAxisRange_X(0.0, 50.0);
				}
				if (lstdata[num - 1].x > 50.0)
				{
					wCustomPolt.wCustomPlotControl.SetAxisRange_X(lstdata[num - 1].x - 50.0, lstdata[num - 1].x);
				}
				wCustomPolt.wCustomPlotControl.Draw();
			});
			break;
		}
		case NotifyCollectionChangedAction.Remove:
			Dispatcher.Invoke(() =>
			{
				wCustomPolt.wCPGraphs[2].RemoveData();
			});
			break;
		case NotifyCollectionChangedAction.Reset:
			break;
		case NotifyCollectionChangedAction.Replace:
		case NotifyCollectionChangedAction.Move:
			break;
		}
	}

	private static void LineColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		WCustomPlotControl wCustomPlotControl = d as WCustomPlotControl;
		Brush lineColor = e.NewValue as Brush;
		if (Enumerable.Count(wCustomPlotControl.wCustomPolt.wCPGraphs) == 0)
		{
			wCustomPlotControl.wCustomPolt.AddGraph();
		}
		wCustomPlotControl.wCustomPolt.wCPGraphs[0].SetLineColor(lineColor);
	}

	private static void PointColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		WCustomPlotControl wCustomPlotControl = d as WCustomPlotControl;
		Brush pointColor = e.NewValue as Brush;
		if (Enumerable.Count(wCustomPlotControl.wCustomPolt.wCPGraphs) == 0)
		{
			wCustomPlotControl.wCustomPolt.AddGraph();
		}
		wCustomPlotControl.wCustomPolt.wCPGraphs[0].SetPointColor(pointColor);
	}

	private static void AxisColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		WCustomPlotControl wCustomPlotControl = d as WCustomPlotControl;
		Brush brush = e.NewValue as Brush;
		Pen pen = new Pen();
		pen.Thickness = wCustomPlotControl.pm;
		pen.Brush = brush;
		Pen pen2 = new Pen();
		pen2.Thickness = wCustomPlotControl.pm;
		pen2.DashStyle = new DashStyle(new double[2] { 5.0, 7.0 }, 1.0);
		pen2.Brush = brush;
		Pen pen3 = new Pen();
		pen3.Thickness = wCustomPlotControl.pm;
		pen3.Brush = brush;
		wCustomPlotControl.drawer_Mid_Vert.SetPen(pen);
		wCustomPlotControl.drawer_Side_Vert.SetPen(pen2);
		wCustomPlotControl.drawer_Base_Bottom.SetPen(pen);
		wCustomPlotControl.drawer_Tick_Bottom.SetPen(pen);
		wCustomPlotControl.drawer_SubTick_Bottom.SetPen(pen);
		wCustomPlotControl.drawer_TickLable_Bottom.SetPen(pen3);
		wCustomPlotControl.drawer_Mid_Hori.SetPen(pen);
		wCustomPlotControl.drawer_Side_Hori.SetPen(pen2);
		wCustomPlotControl.drawer_Base_Left.SetPen(pen);
		wCustomPlotControl.drawer_Tick_Left.SetPen(pen);
		wCustomPlotControl.drawer_SubTick_Left.SetPen(pen);
		wCustomPlotControl.drawer_TickLable_Left.SetPen(pen3);
		wCustomPlotControl.Draw();
	}

	private static void UpperLimitsColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		WCustomPlotControl wCustomPlotControl = d as WCustomPlotControl;
		Brush lineColor = e.NewValue as Brush;
		if (Enumerable.Count(wCustomPlotControl.wCustomPolt.wCPGraphs) == 1)
		{
			wCustomPlotControl.wCustomPolt.AddGraph();
		}
		wCustomPlotControl.wCustomPolt.wCPGraphs[1].SetLineColor(lineColor);
	}

	private static void LowerLimitsColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		WCustomPlotControl wCustomPlotControl = d as WCustomPlotControl;
		Brush lineColor = e.NewValue as Brush;
		if (Enumerable.Count(wCustomPlotControl.wCustomPolt.wCPGraphs) == 2)
		{
			wCustomPlotControl.wCustomPolt.AddGraph();
		}
		wCustomPlotControl.wCustomPolt.wCPGraphs[2].SetLineColor(lineColor);
	}

	private static void IsOpenLimitPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		WCustomPlotControl wCustomPlotControl = d as WCustomPlotControl;
		bool isLimit = (bool)e.NewValue;
		if (Enumerable.Count(wCustomPlotControl.wCustomPolt.wCPGraphs) == 0)
		{
			wCustomPlotControl.wCustomPolt.AddGraph();
		}
		wCustomPlotControl.wCustomPolt.wCPGraphs[0].SetIsLimit(isLimit);
	}

	private static void LimitUpperValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
	}

	private static void LimitLowerValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
	}
}
