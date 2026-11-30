using System;
using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Apps.UIHelper.Extern;
using VMControls.RenderInterface;

namespace VMBaseControls.Base.ImageView.ROI;

[ROIDisplayForInterfaceType(typeof(ISectorCaliperROI))]
public class SectorCaliperROI : ROIControlBase
{
	private double LeftCursorAngle = double.NaN;

	private Cursor _LeftCursor;

	private double TopCursorAngle = double.NaN;

	private Cursor _TopCursor;

	private double RightTopCursorAngle = double.NaN;

	private Cursor _RightTopCursor;

	private static SectorCaliperROISubstitute ROISubstitute;

	public static readonly DependencyProperty ContainerWidthProperty;

	public static readonly DependencyProperty ContainerHeightProperty;

	public static readonly DependencyProperty IsLargeArcProperty;

	public static readonly DependencyProperty IsClockwiseProperty;

	public static readonly DependencyProperty RadiusProperty;

	public static readonly DependencyProperty StartPointProperty;

	public static readonly DependencyProperty EndPointProperty;

	public static readonly DependencyProperty CaliperHeightProperty;

	public static readonly DependencyProperty CaliperWidthProperty;

	public static readonly DependencyProperty CaliperNumProperty;

	public static readonly DependencyProperty CaliperRotateAngleProperty;

	public static readonly DependencyProperty IsLimitFlagProperty;

	private bool _IsCircle;

	private System.Windows.Shapes.Rectangle left;

	private System.Windows.Shapes.Rectangle top;

	private System.Windows.Shapes.Rectangle right;

	private System.Windows.Shapes.Rectangle bottom;

	private Ellipse startPoint;

	private Ellipse endPoint;

	private Canvas move;

	private System.Windows.Shapes.Rectangle caliperRect;

	private System.Windows.Shapes.Rectangle arcRect;

	private DrawingCanvas drawCanvas;

	private System.Windows.Point clickPoint;

	private System.Windows.Point curStartPoint;

	private System.Windows.Point curEndPoint;

	private Vector startVector;

	private bool curWise;

	private RotateTransform caliperRotate = new RotateTransform();

	private ImageViewItemsPage parent;

	private System.Windows.Media.Brush brush = System.Windows.Media.Brushes.Transparent;

	private System.Windows.Media.Pen pen = new System.Windows.Media.Pen();

	private System.Windows.Media.Pen pen2 = new System.Windows.Media.Pen
	{
		Thickness = 0.0
	};

	private double CaliperMaxWidth;

	private System.Windows.Point RectCenterPoint;

	public double RectWidth => CaliperWidth * ControlToImageRadio;

	public double RectHeight => CaliperHeight * ControlToImageRadio;

	public System.Windows.Point RectTopLeft => new System.Windows.Point(RectCenterPoint.X - RectWidth / 2.0, RectCenterPoint.Y - RectHeight / 2.0);

	public Cursor LeftCursor
	{
		get
		{
			if (LeftCursorAngle != CaliperRotateAngle)
			{
				LeftCursorAngle = CaliperRotateAngle;
				_LeftCursor?.Dispose();
				Bitmap rotateImage = ROIControlFrame.GetRotateImage(RectROI.GetBiArrowImage(), (int)CaliperRotateAngle);
				_LeftCursor = BitmapCursor.CreateBmpCursor(rotateImage);
			}
			return _LeftCursor;
		}
	}

	public Cursor TopCursor
	{
		get
		{
			if (TopCursorAngle != CaliperRotateAngle)
			{
				TopCursorAngle = CaliperRotateAngle;
				_TopCursor?.Dispose();
				Bitmap rotateImage = ROIControlFrame.GetRotateImage(RectROI.GetBiArrowImage(), (int)CaliperRotateAngle + 90);
				_TopCursor = BitmapCursor.CreateBmpCursor(rotateImage);
			}
			return _TopCursor;
		}
	}

	public Cursor RightTopCursor
	{
		get
		{
			if (RightTopCursorAngle != CaliperRotateAngle)
			{
				RightTopCursorAngle = CaliperRotateAngle;
				_RightTopCursor?.Dispose();
				Bitmap rotateImage = ROIControlFrame.GetRotateImage(RectROI.GetBiArrowImage(), (int)CaliperRotateAngle - 45);
				_RightTopCursor = BitmapCursor.CreateBmpCursor(rotateImage);
			}
			return _RightTopCursor;
		}
	}

	public double ContainerWidth
	{
		get
		{
			return (double)GetValue(ContainerWidthProperty);
		}
		set
		{
			SetValue(ContainerWidthProperty, value);
		}
	}

	public double ContainerHeight
	{
		get
		{
			return (double)GetValue(ContainerHeightProperty);
		}
		set
		{
			SetValue(ContainerHeightProperty, value);
		}
	}

	public bool IsLargeArc
	{
		get
		{
			return (bool)GetValue(IsLargeArcProperty);
		}
		set
		{
			SetValue(IsLargeArcProperty, value);
		}
	}

	public bool IsClockwise
	{
		get
		{
			return (bool)GetValue(IsClockwiseProperty);
		}
		set
		{
			SetValue(IsClockwiseProperty, value);
		}
	}

	public SweepDirection Wise
	{
		get
		{
			if (!IsClockwise)
			{
				return SweepDirection.Counterclockwise;
			}
			return SweepDirection.Clockwise;
		}
	}

	public double Radius
	{
		get
		{
			return (double)GetValue(RadiusProperty);
		}
		set
		{
			SetValue(RadiusProperty, value);
		}
	}

	public System.Windows.Point StartPoint
	{
		get
		{
			return (System.Windows.Point)GetValue(StartPointProperty);
		}
		set
		{
			SetValue(StartPointProperty, value);
		}
	}

	public System.Windows.Point EndPoint
	{
		get
		{
			return (System.Windows.Point)GetValue(EndPointProperty);
		}
		set
		{
			SetValue(EndPointProperty, value);
		}
	}

	public double CaliperHeight
	{
		get
		{
			return (double)GetValue(CaliperHeightProperty);
		}
		set
		{
			SetValue(CaliperHeightProperty, value);
		}
	}

	public double CaliperWidth
	{
		get
		{
			return (double)GetValue(CaliperWidthProperty);
		}
		set
		{
			SetValue(CaliperWidthProperty, value);
		}
	}

	public uint CaliperNum
	{
		get
		{
			return (uint)GetValue(CaliperNumProperty);
		}
		set
		{
			SetValue(CaliperNumProperty, value);
		}
	}

	public double CaliperRotateAngle
	{
		get
		{
			return (double)GetValue(CaliperRotateAngleProperty);
		}
		set
		{
			SetValue(CaliperRotateAngleProperty, value);
		}
	}

	public bool IsLimitFlag
	{
		get
		{
			return (bool)GetValue(IsLimitFlagProperty);
		}
		set
		{
			SetValue(IsLimitFlagProperty, value);
		}
	}

	public System.Windows.Point Start => GetControlPoint(StartPoint);

	public System.Windows.Point End => GetControlPoint(EndPoint);

	public System.Windows.Point CircleCenter => GetCenterPoint();

	public bool IsCircle
	{
		get
		{
			return _IsCircle;
		}
		set
		{
			if (_IsCircle != value)
			{
				_IsCircle = value;
				OnPropertyChanged("IsCircle");
			}
		}
	}

	public System.Windows.Size ArcSize => new System.Windows.Size(Radius * ControlToImageRadio, Radius * ControlToImageRadio);

	static SectorCaliperROI()
	{
		ContainerWidthProperty = DependencyProperty.Register("ContainerWidth", typeof(double), typeof(SectorCaliperROI), new PropertyMetadata(0.0));
		ContainerHeightProperty = DependencyProperty.Register("ContainerHeight", typeof(double), typeof(SectorCaliperROI), new PropertyMetadata(0.0));
		IsLargeArcProperty = DependencyProperty.Register("IsLargeArc", typeof(bool), typeof(SectorCaliperROI), new PropertyMetadata(false, OnIsLargeArcChanged));
		IsClockwiseProperty = DependencyProperty.Register("IsClockwise", typeof(bool), typeof(SectorCaliperROI), new PropertyMetadata(true, OnIsClockwiseChanged));
		RadiusProperty = DependencyProperty.Register("Radius", typeof(double), typeof(SectorCaliperROI), new PropertyMetadata(0.0, OnCircleRadiusChanged));
		StartPointProperty = DependencyProperty.Register("StartPoint", typeof(System.Windows.Point), typeof(SectorCaliperROI), new PropertyMetadata(new System.Windows.Point(0.0, 0.0), OnStartPointChanged));
		EndPointProperty = DependencyProperty.Register("EndPoint", typeof(System.Windows.Point), typeof(SectorCaliperROI), new PropertyMetadata(new System.Windows.Point(0.0, 0.0), OnEndPointChanged));
		CaliperHeightProperty = DependencyProperty.Register("CaliperHeight", typeof(double), typeof(SectorCaliperROI), new PropertyMetadata(OnCaliperHeightChanged));
		CaliperWidthProperty = DependencyProperty.Register("CaliperWidth", typeof(double), typeof(SectorCaliperROI), new PropertyMetadata(OnCaliperWidthChanged));
		CaliperNumProperty = DependencyProperty.Register("CaliperNum", typeof(uint), typeof(SectorCaliperROI), new PropertyMetadata(OnCaliperNumChanged));
		CaliperRotateAngleProperty = DependencyProperty.Register("CaliperRotateAngle", typeof(double), typeof(SectorCaliperROI));
		IsLimitFlagProperty = DependencyProperty.Register("IsLimitFlag", typeof(bool), typeof(SectorCaliperROI), new PropertyMetadata(true));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SectorCaliperROI), new FrameworkPropertyMetadata(typeof(SectorCaliperROI)));
	}

	~SectorCaliperROI()
	{
		_TopCursor?.Dispose();
		_LeftCursor?.Dispose();
		_RightTopCursor?.Dispose();
	}

	public static void Draw(FrameworkElement parent, Type roiDataType)
	{
		ROIControlBase.BaseBeforeDraw(parent, roiDataType);
		ROISubstitute = new SectorCaliperROISubstitute();
		ROISubstitute.Start = ROIControlBase.mouseOffset;
		ROISubstitute.End = ROIControlBase.mouseOffset;
		ROIControlBase.BaseAfterDraw(ROISubstitute, parent);
		parent.MouseMove += Parent_MouseMove;
		parent.MouseDown += Parent_MouseDown;
	}

	private static void Parent_MouseMove(object sender, MouseEventArgs e)
	{
		if (ROISubstitute != null)
		{
			if (!ROIControlBase.IsMoved)
			{
				ROIControlBase.IsMoved = true;
			}
			System.Windows.Point position = e.GetPosition(sender as IInputElement);
			ROISubstitute.End = position;
			double radius = (position - ROIControlBase.mouseOffset).Length / 2.0 * 2.0;
			ROISubstitute.Radius = radius;
		}
	}

	private static void Parent_MouseDown(object sender, MouseButtonEventArgs e)
	{
		if (ROISubstitute != null)
		{
			if (ROIControlBase.IsMoved)
			{
				System.Windows.Point start = ROISubstitute.Start;
				System.Windows.Point end = ROISubstitute.End;
				double radius = ROISubstitute.Radius;
				double controlToImageRadio = ROISubstitute.ControlToImageRadio;
				ISectorCaliperROI obj = Activator.CreateInstance(ROIControlBase.drawRoiType) as ISectorCaliperROI;
				obj.StartPoint = new System.Windows.Point(start.X / controlToImageRadio - 0.5, start.Y / controlToImageRadio - 0.5);
				obj.EndPoint = new System.Windows.Point(end.X / controlToImageRadio - 0.5, end.Y / controlToImageRadio - 0.5);
				obj.Radius = radius / controlToImageRadio;
				obj.CaliperNum = 6u;
				obj.CaliperHeight = obj.Radius / 4.0;
				obj.CaliperWidth = obj.CaliperHeight / 2.0;
				ROIControlBase.CompleteDraw(obj);
			}
			FrameworkElement frameworkElement = sender as FrameworkElement;
			frameworkElement.MouseMove -= Parent_MouseMove;
			frameworkElement.MouseDown -= Parent_MouseDown;
			ROIControlBase.BaseFinishDraw(ROISubstitute, frameworkElement);
		}
	}

	private static void OnIsLargeArcChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as SectorCaliperROI).DrawCaliper();
	}

	private static void OnIsClockwiseChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SectorCaliperROI obj = d as SectorCaliperROI;
		obj.OnPropertyChanged("Wise");
		obj.DrawCaliper();
	}

	private static void OnCircleRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SectorCaliperROI obj = d as SectorCaliperROI;
		obj.OnPropertyChanged("ArcSize");
		obj.DrawCaliper();
	}

	private static void OnStartPointChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as SectorCaliperROI).OnPropertyChanged("Start");
		(d as SectorCaliperROI).DrawCaliper();
	}

	private static void OnEndPointChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as SectorCaliperROI).OnPropertyChanged("End");
		(d as SectorCaliperROI).DrawCaliper();
	}

	private static void OnCaliperHeightChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as SectorCaliperROI).DrawCaliper();
	}

	private static void OnCaliperWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as SectorCaliperROI).DrawCaliper();
	}

	private static void OnCaliperNumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as SectorCaliperROI).DrawCaliper();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		move = Template.FindName("move", this) as Canvas;
		move.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		caliperRect = Template.FindName("caliperRect", this) as System.Windows.Shapes.Rectangle;
		caliperRect.RenderTransform = caliperRotate;
		caliperRect.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		startPoint = Template.FindName("startPoint", this) as Ellipse;
		startPoint.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		endPoint = Template.FindName("endPoint", this) as Ellipse;
		endPoint.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		arcRect = Template.FindName("arcRect", this) as System.Windows.Shapes.Rectangle;
		arcRect.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		drawCanvas = Template.FindName("drawCanvas", this) as DrawingCanvas;
		parent = this.GetParent<ImageViewItemsPage>();
		left = Template.FindName("left", this) as System.Windows.Shapes.Rectangle;
		left.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		top = Template.FindName("top", this) as System.Windows.Shapes.Rectangle;
		top.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		right = Template.FindName("right", this) as System.Windows.Shapes.Rectangle;
		right.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		bottom = Template.FindName("bottom", this) as System.Windows.Shapes.Rectangle;
		bottom.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		DrawCaliper();
	}

	private void Move_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		FrameworkElement obj = sender as FrameworkElement;
		clickPoint = e.GetPosition(parent);
		curStartPoint = StartPoint;
		curEndPoint = EndPoint;
		System.Windows.Point point = new System.Windows.Point((End.X + Start.X) / 2.0, (End.Y + Start.Y) / 2.0);
		startVector = new Vector(clickPoint.X - point.X, clickPoint.Y - point.Y);
		curWise = IsClockwise;
		obj.CaptureMouse();
		obj.MouseMove += Move_MouseMove;
		obj.MouseLeftButtonUp += Move_MouseLeftButtonUp;
		e.Handled = true;
	}

	private void Move_MouseMove(object sender, MouseEventArgs e)
	{
		if (e.LeftButton != MouseButtonState.Pressed)
		{
			return;
		}
		FrameworkElement obj = sender as FrameworkElement;
		System.Windows.Point position = e.GetPosition(parent);
		switch (obj.Name)
		{
		case "move":
		{
			double num3 = (position.Y - clickPoint.Y) / ControlToImageRadio;
			double num4 = (position.X - clickPoint.X) / ControlToImageRadio;
			double x = curStartPoint.X + num4;
			double y = curStartPoint.Y + num3;
			double x2 = curEndPoint.X + num4;
			double y2 = curEndPoint.Y + num3;
			StartPoint = new System.Windows.Point(x, y);
			EndPoint = new System.Windows.Point(x2, y2);
			break;
		}
		case "startPoint":
			StartPoint = GetImagePoint(position);
			break;
		case "endPoint":
			EndPoint = GetImagePoint(position);
			break;
		case "caliperRect":
			SetCaliperSize(position, width: true, height: true);
			break;
		case "top":
		case "bottom":
			SetCaliperSize(position, width: false, height: true);
			break;
		case "left":
		case "right":
			SetCaliperSize(position, width: true, height: false);
			break;
		case "arcRect":
		{
			System.Windows.Point point = new System.Windows.Point((End.X + Start.X) / 2.0, (End.Y + Start.Y) / 2.0);
			Vector vector = new Vector(End.X - Start.X, End.Y - Start.Y);
			Vector vector2 = new Vector(position.X - point.X, position.Y - point.Y);
			double num = vector.Length / 2.0;
			double length = vector2.Length;
			if (length == 0.0)
			{
				break;
			}
			if (Math.Abs(Vector.AngleBetween(startVector, vector2)) > 90.0)
			{
				IsClockwise = !curWise;
			}
			else
			{
				IsClockwise = curWise;
			}
			double num2 = (num * num + length * length) / (2.0 * length);
			if (num2 < length)
			{
				if (!IsLargeArc)
				{
					IsLargeArc = true;
				}
			}
			else if (IsLargeArc)
			{
				IsLargeArc = false;
			}
			num2 /= ControlToImageRadio;
			num2 = ((num2 > 10000.0) ? 10000.0 : num2);
			Radius = num2;
			break;
		}
		}
	}

	private void SetCaliperSize(System.Windows.Point curPoint, bool width, bool height)
	{
		System.Windows.Point centerPoint = GetCenterPoint();
		Vector vector = new Vector(RectCenterPoint.X - centerPoint.X, RectCenterPoint.Y - centerPoint.Y);
		Vector vector2 = new Vector(curPoint.X - RectCenterPoint.X, curPoint.Y - RectCenterPoint.Y);
		double num = Math.Abs(Vector.AngleBetween(vector, vector2)) * Math.PI / 180.0;
		double distance = GetDistance(curPoint.X, curPoint.Y, RectCenterPoint.X, RectCenterPoint.Y);
		if (width)
		{
			CaliperWidth = 2.0 * distance * Math.Abs(Math.Sin(num)) / ControlToImageRadio;
		}
		if (height)
		{
			CaliperHeight = 2.0 * distance * Math.Abs(Math.Cos(num)) / ControlToImageRadio;
		}
	}

	private static double GetDistance(double A_x, double A_y, double B_x, double B_y)
	{
		double num = Math.Abs(B_x - A_x);
		double num2 = Math.Abs(B_y - A_y);
		return Math.Sqrt(num * num + num2 * num2);
	}

	private void Move_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		FrameworkElement obj = sender as FrameworkElement;
		obj.MouseMove -= Move_MouseMove;
		obj.MouseLeftButtonUp -= Move_MouseLeftButtonUp;
		obj.ReleaseMouseCapture();
		DataChangedCommand?.Execute(DataContext);
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		string name = e.Property.Name;
		if (!(name == "ControlToImageRadio"))
		{
			if (name == "StrokeThickness")
			{
				DrawCaliper();
			}
		}
		else
		{
			OnPropertyChanged("ArcSize");
			OnPropertyChanged("Start");
			OnPropertyChanged("End");
			DrawCaliper();
		}
	}

	private void DrawCaliper()
	{
		if (drawCanvas == null)
		{
			return;
		}
		drawCanvas.ClearVisuals();
		int num = 500;
		if (CaliperWidth > (double)num)
		{
			(DataContext as ISectorCaliperROI).CaliperWidth = num;
			return;
		}
		if (IsLimitFlag)
		{
			double num2 = 2.0 * Radius;
			if (CaliperHeight > num2)
			{
				(DataContext as ISectorCaliperROI).CaliperHeight = num2;
				return;
			}
		}
		double num3 = GetDistance(StartPoint.X, StartPoint.Y, EndPoint.X, EndPoint.Y) / 2.0;
		if (Radius < num3)
		{
			(DataContext as ISectorCaliperROI).Radius = num3;
			return;
		}
		pen.Thickness = StrokeThickness;
		if (pen.Brush == null)
		{
			pen.Brush = (System.Windows.Media.Brush)GetResource("ROIBaseColor");
		}
		System.Windows.Point start = Start;
		System.Windows.Point centerPoint = GetCenterPoint();
		double angleRange = GetAngleRange(centerPoint);
		double num4 = angleRange / (double)CaliperNum;
		RotateTransform rotateTransform = new RotateTransform();
		rotateTransform.CenterX = centerPoint.X;
		rotateTransform.CenterY = centerPoint.Y;
		rotateTransform.Angle = (IsClockwise ? (angleRange / 2.0) : ((0.0 - angleRange) / 2.0));
		System.Windows.Point point = rotateTransform.Transform(start);
		arcRect.SetValue(Canvas.LeftProperty, point.X);
		arcRect.SetValue(Canvas.TopProperty, point.Y);
		SetArcRectAngle(point, centerPoint);
		for (int i = 1; i < CaliperNum + 1; i++)
		{
			double num5 = num4 * (double)(i - 1) + num4 / 2.0;
			num5 = (IsClockwise ? num5 : (0.0 - num5));
			rotateTransform.CenterX = centerPoint.X;
			rotateTransform.CenterY = centerPoint.Y;
			rotateTransform.Angle = num5;
			point = rotateTransform.Transform(start);
			double num6 = CaliperWidth * ControlToImageRadio;
			double num7 = CaliperHeight * ControlToImageRadio;
			double num8 = point.Y - num7 / 2.0;
			double num9 = point.X - num6 / 2.0;
			double rotate = GetRotate(point, centerPoint);
			RotateTransform rotateTransform2 = new RotateTransform();
			rotateTransform2.CenterX = num9 + num6 / 2.0;
			rotateTransform2.CenterY = num8 + num7 / 2.0;
			rotateTransform2.Angle = rotate;
			DrawingVisual drawingVisual = new DrawingVisual();
			using (DrawingContext drawingContext = drawingVisual.RenderOpen())
			{
				drawingContext.DrawRectangle(brush, pen, new Rect(new System.Windows.Point(num9, num8), new System.Windows.Size(num6, num7)));
			}
			drawingVisual.Transform = rotateTransform2;
			if (i == CaliperNum / 2 + 1)
			{
				CaliperRotateAngle = rotate;
				caliperRect.SetValue(Canvas.TopProperty, num8);
				caliperRect.SetValue(Canvas.LeftProperty, num9 + num6);
				caliperRotate.CenterX = (caliperRect.ActualWidth - num6) / 2.0;
				caliperRotate.CenterY = (caliperRect.ActualHeight + num7) / 2.0;
				caliperRotate.Angle = rotate;
				RectCenterPoint = point;
			}
			else
			{
				drawCanvas.AddVisual(drawingVisual);
			}
		}
		OnPropertyChanged("RectWidth");
		OnPropertyChanged("RectHeight");
		OnPropertyChanged("RectTopLeft");
		OnPropertyChanged("TopCursor");
		OnPropertyChanged("LeftCursor");
		OnPropertyChanged("RightTopCursor");
		DrawCircle();
	}

	private void SetArcRectAngle(System.Windows.Point point, System.Windows.Point circleCenter)
	{
		double num = Vector.AngleBetween(vector2: new Vector(point.X - circleCenter.X, point.Y - circleCenter.Y), vector1: new Vector(0.0, 1.0));
		Cursor cursor = BitmapCursor.CreateBmpCursor(ROIControlFrame.GetRotateImage(RectROI.GetBiArrowImage(), (int)num + 90));
		arcRect.Cursor = cursor;
		arcRect.RenderTransformOrigin = new System.Windows.Point(0.5, 0.5);
		arcRect.RenderTransform = new RotateTransform(num);
	}

	private double GetAngleRange(System.Windows.Point circleCenter)
	{
		Vector vector = new Vector(Start.X - circleCenter.X, Start.Y - circleCenter.Y);
		Vector vector2 = new Vector(End.X - circleCenter.X, End.Y - circleCenter.Y);
		double num = Math.Abs(Vector.AngleBetween(vector, vector2));
		if (!IsLargeArc)
		{
			return num;
		}
		return 360.0 - num;
	}

	private System.Windows.Point GetCenterPoint()
	{
		Vector vector = new Vector(End.X - Start.X, End.Y - Start.Y);
		Vector vector2;
		if (vector.X != 0.0)
		{
			vector2 = new Vector((0.0 - vector.Y) / vector.X, 1.0);
			if (vector.X < 0.0)
			{
				vector2.Negate();
			}
		}
		else
		{
			vector2 = new Vector(-1.0, 0.0);
			if (vector.Y < 0.0)
			{
				vector2.Negate();
			}
		}
		if (IsLargeArc && IsClockwise)
		{
			vector2.Negate();
		}
		else if ((!IsLargeArc || IsClockwise) && (IsLargeArc || !IsClockwise) && !IsLargeArc && !IsClockwise)
		{
			vector2.Negate();
		}
		vector2.Normalize();
		double num = vector.Length / 2.0;
		double num2 = Radius * ControlToImageRadio;
		double num3 = Math.Sqrt(Math.Abs(num2 * num2 - num * num));
		return new System.Windows.Point((End.X + Start.X) / 2.0, (End.Y + Start.Y) / 2.0) + vector2 * num3;
	}

	private double GetRotate(System.Windows.Point p, System.Windows.Point center)
	{
		return Vector.AngleBetween(vector2: new Vector(p.X - center.X, p.Y - center.Y), vector1: new Vector(0.0, -1.0));
	}

	private void DrawCircle()
	{
		if (StartPoint == EndPoint && IsLargeArc)
		{
			IsCircle = true;
			OnPropertyChanged("CircleCenter");
		}
		else
		{
			IsCircle = false;
		}
	}
}
