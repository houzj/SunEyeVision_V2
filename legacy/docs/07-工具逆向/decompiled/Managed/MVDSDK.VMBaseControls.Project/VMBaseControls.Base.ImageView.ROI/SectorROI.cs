using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Apps.UIHelper.Extern;
using VMControls.RenderInterface;

namespace VMBaseControls.Base.ImageView.ROI;

[ROIDisplayForInterfaceType(typeof(ISectorROI))]
public class SectorROI : ROIControlBase
{
	private static SectorROISubstitute ROISubstitute;

	public static readonly DependencyProperty ContainerWidthProperty;

	public static readonly DependencyProperty ContainerHeightProperty;

	public static readonly DependencyProperty MinEndPointProperty;

	public static readonly DependencyProperty MinStartPointProperty;

	public static readonly DependencyProperty MinMiddlePointProperty;

	public static readonly DependencyProperty IsLargeArcProperty;

	public static readonly DependencyProperty StartPointProperty;

	public static readonly DependencyProperty EndPointProperty;

	public static readonly DependencyProperty ArcPointProperty;

	public static readonly DependencyProperty MiddlePointProperty;

	public static readonly DependencyProperty MiddleStartPointProperty;

	public static readonly DependencyProperty MiddleEndPointProperty;

	public static readonly DependencyProperty MinSizeProperty;

	public static readonly DependencyProperty MaxSizeProperty;

	public static readonly DependencyProperty CircleRadiusProperty;

	public static readonly DependencyProperty MinRadiusProperty;

	private RotateTransform tlt = new RotateTransform();

	public static readonly DependencyProperty StartAngleProperty;

	public static readonly DependencyProperty EndAngleProperty;

	private bool IsFresh = true;

	public static readonly DependencyProperty CircleCenterPointProperty;

	private Grid move;

	private Rectangle minMiddlePoint;

	private Rectangle middlePoint;

	private Rectangle middleStartPoint;

	private Rectangle middleEndPoint;

	private Path arcPoint;

	private Path arcArrow;

	private Path startArrow;

	private Path endArrow;

	private Ellipse startPoint;

	private Ellipse endPoint;

	private Point clickPoint;

	private ImageViewItemsPage parent;

	private double curRadius;

	private double curMinRadius;

	public const double MaxRadius = 10000.0;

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

	public Point MinEndPoint
	{
		get
		{
			return (Point)GetValue(MinEndPointProperty);
		}
		set
		{
			SetValue(MinEndPointProperty, value);
		}
	}

	public Point MinStartPoint
	{
		get
		{
			return (Point)GetValue(MinStartPointProperty);
		}
		set
		{
			SetValue(MinStartPointProperty, value);
		}
	}

	public Point MinMiddlePoint
	{
		get
		{
			return (Point)GetValue(MinMiddlePointProperty);
		}
		set
		{
			SetValue(MinMiddlePointProperty, value);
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

	public Point StartPoint
	{
		get
		{
			return (Point)GetValue(StartPointProperty);
		}
		set
		{
			SetValue(StartPointProperty, value);
		}
	}

	public Point EndPoint
	{
		get
		{
			return (Point)GetValue(EndPointProperty);
		}
		set
		{
			SetValue(EndPointProperty, value);
		}
	}

	public Point ArcPoint
	{
		get
		{
			return (Point)GetValue(ArcPointProperty);
		}
		set
		{
			SetValue(ArcPointProperty, value);
		}
	}

	public Point MiddlePoint
	{
		get
		{
			return (Point)GetValue(MiddlePointProperty);
		}
		set
		{
			SetValue(MiddlePointProperty, value);
		}
	}

	public Point MiddleStartPoint
	{
		get
		{
			return (Point)GetValue(MiddleStartPointProperty);
		}
		set
		{
			SetValue(MiddleStartPointProperty, value);
		}
	}

	public Point MiddleEndPoint
	{
		get
		{
			return (Point)GetValue(MiddleEndPointProperty);
		}
		set
		{
			SetValue(MiddleEndPointProperty, value);
		}
	}

	public Size MinSize
	{
		get
		{
			return (Size)GetValue(MinSizeProperty);
		}
		set
		{
			SetValue(MinSizeProperty, value);
		}
	}

	public Size MaxSize
	{
		get
		{
			return (Size)GetValue(MaxSizeProperty);
		}
		set
		{
			SetValue(MaxSizeProperty, value);
		}
	}

	public double CircleRadius
	{
		get
		{
			return (double)GetValue(CircleRadiusProperty);
		}
		set
		{
			SetValue(CircleRadiusProperty, value);
		}
	}

	private double AngleForUI
	{
		get
		{
			double num = (StartAngle + EndAngle) / 2.0;
			if (!(EndAngle > StartAngle))
			{
				return num + 180.0;
			}
			return num;
		}
	}

	public double MinRadius
	{
		get
		{
			return (double)GetValue(MinRadiusProperty);
		}
		set
		{
			SetValue(MinRadiusProperty, value);
		}
	}

	public double StartAngle
	{
		get
		{
			return (double)GetValue(StartAngleProperty);
		}
		set
		{
			SetValue(StartAngleProperty, value);
		}
	}

	public double EndAngle
	{
		get
		{
			return (double)GetValue(EndAngleProperty);
		}
		set
		{
			SetValue(EndAngleProperty, value);
		}
	}

	public Point CircleCenterPoint
	{
		get
		{
			return (Point)GetValue(CircleCenterPointProperty);
		}
		set
		{
			SetValue(CircleCenterPointProperty, value);
		}
	}

	public double InnerCircleSize => MinRadius * ControlToImageRadio * 2.0;

	static SectorROI()
	{
		ContainerWidthProperty = DependencyProperty.Register("ContainerWidth", typeof(double), typeof(SectorROI), new PropertyMetadata(0.0));
		ContainerHeightProperty = DependencyProperty.Register("ContainerHeight", typeof(double), typeof(SectorROI), new PropertyMetadata(0.0));
		MinEndPointProperty = DependencyProperty.Register("MinEndPoint", typeof(Point), typeof(SectorROI), new PropertyMetadata(new Point(0.0, 0.0)));
		MinStartPointProperty = DependencyProperty.Register("MinStartPoint", typeof(Point), typeof(SectorROI), new PropertyMetadata(new Point(0.0, 0.0)));
		MinMiddlePointProperty = DependencyProperty.Register("MinMiddlePoint", typeof(Point), typeof(SectorROI), new PropertyMetadata(new Point(0.0, 0.0)));
		IsLargeArcProperty = DependencyProperty.Register("IsLargeArc", typeof(bool), typeof(SectorROI), new PropertyMetadata(false));
		StartPointProperty = DependencyProperty.Register("StartPoint", typeof(Point), typeof(SectorROI), new PropertyMetadata(new Point(100.0, 0.0), OnStartPointChanged));
		EndPointProperty = DependencyProperty.Register("EndPoint", typeof(Point), typeof(SectorROI), new PropertyMetadata(new Point(100.0, 0.0), OnEndPointChanged));
		ArcPointProperty = DependencyProperty.Register("ArcPoint", typeof(Point), typeof(SectorROI), new PropertyMetadata(new Point(0.0, 0.0)));
		MiddlePointProperty = DependencyProperty.Register("MiddlePoint", typeof(Point), typeof(SectorROI), new PropertyMetadata(new Point(0.0, 0.0)));
		MiddleStartPointProperty = DependencyProperty.Register("MiddleStartPoint", typeof(Point), typeof(SectorROI), new PropertyMetadata(new Point(0.0, 0.0)));
		MiddleEndPointProperty = DependencyProperty.Register("MiddleEndPoint", typeof(Point), typeof(SectorROI), new PropertyMetadata(new Point(0.0, 0.0)));
		MinSizeProperty = DependencyProperty.Register("MinSize", typeof(Size), typeof(SectorROI), new PropertyMetadata(new Size(0.0, 0.0)));
		MaxSizeProperty = DependencyProperty.Register("MaxSize", typeof(Size), typeof(SectorROI), new PropertyMetadata(new Size(0.0, 0.0)));
		CircleRadiusProperty = DependencyProperty.Register("CircleRadius", typeof(double), typeof(SectorROI), new PropertyMetadata(0.0, OnCircleRadiusChanged));
		MinRadiusProperty = DependencyProperty.Register("MinRadius", typeof(double), typeof(SectorROI), new PropertyMetadata(0.0, OnMinRadiusChanged));
		StartAngleProperty = DependencyProperty.Register("StartAngle", typeof(double), typeof(SectorROI), new PropertyMetadata(0.0, OnStartAngleChanged));
		EndAngleProperty = DependencyProperty.Register("EndAngle", typeof(double), typeof(SectorROI), new PropertyMetadata(0.0, OnEndAngleChanged));
		CircleCenterPointProperty = DependencyProperty.Register("CircleCenterPoint", typeof(Point), typeof(SectorROI), new PropertyMetadata(default(Point), OnCircleCenterPointChanged));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SectorROI), new FrameworkPropertyMetadata(typeof(SectorROI)));
	}

	private void Init()
	{
		CalPoints();
		ChangeStartAngleCursor();
		ChangeEndAngleCursor();
	}

	~SectorROI()
	{
	}

	public static void Draw(FrameworkElement parent, Type roiDataType)
	{
		ROIControlBase.BaseBeforeDraw(parent, roiDataType);
		ROISubstitute = new SectorROISubstitute();
		ROISubstitute.CenterPoint = ROIControlBase.mouseOffset;
		ROIControlBase.BaseAfterDraw(ROISubstitute, parent);
		parent.MouseMove += Parent_MouseMove;
		parent.MouseLeftButtonUp += Parent_MouseLeftButtonUp;
	}

	private static void Parent_MouseMove(object sender, MouseEventArgs e)
	{
		if (ROISubstitute != null && e.LeftButton == MouseButtonState.Pressed)
		{
			if (!ROIControlBase.IsMoved)
			{
				ROIControlBase.IsMoved = true;
			}
			Point position = e.GetPosition(sender as IInputElement);
			ROISubstitute.Radius = (position - ROIControlBase.mouseOffset).Length;
		}
	}

	private static void Parent_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (ROISubstitute != null)
		{
			if (ROIControlBase.IsMoved)
			{
				Point centerPoint = ROISubstitute.CenterPoint;
				double radius = ROISubstitute.Radius;
				double controlToImageRadio = ROISubstitute.ControlToImageRadio;
				ISectorROI obj = Activator.CreateInstance(ROIControlBase.drawRoiType) as ISectorROI;
				obj.CenterPoint = new Point(centerPoint.X / controlToImageRadio - 0.5, centerPoint.Y / controlToImageRadio - 0.5);
				obj.Radius = radius / controlToImageRadio;
				obj.StartAngle = 0.0;
				obj.AngleRange = 90.0;
				ROIControlBase.CompleteDraw(obj);
			}
			FrameworkElement frameworkElement = sender as FrameworkElement;
			frameworkElement.MouseMove -= Parent_MouseMove;
			frameworkElement.MouseLeftButtonUp -= Parent_MouseLeftButtonUp;
			ROIControlBase.BaseFinishDraw(ROISubstitute, frameworkElement);
		}
	}

	private static void OnStartPointChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
	}

	private static void OnEndPointChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
	}

	private static void OnCircleRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SectorROI obj = d as SectorROI;
		obj.ChangeContainerSize();
		obj.ChangeContainerPosition();
		obj.CalPoints();
	}

	private void CalPoints()
	{
		if (IsFresh)
		{
			MaxSize = new Size(ContainerWidth / 2.0, ContainerWidth / 2.0);
			tlt.CenterX = ContainerWidth / 2.0;
			tlt.CenterY = ContainerHeight / 2.0;
			tlt.Angle = StartAngle;
			Point point = new Point(ContainerWidth, ContainerHeight / 2.0);
			StartPoint = tlt.Transform(point);
			tlt.Angle = EndAngle;
			EndPoint = tlt.Transform(point);
			tlt.Angle = AngleForUI;
			MiddlePoint = tlt.Transform(point);
			SetArc();
			CalMinPoints();
		}
	}

	private static void OnMinRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as SectorROI).CalMinPoints();
	}

	private void CalMinPoints()
	{
		if (IsFresh)
		{
			MinSize = new Size(InnerCircleSize / 2.0, InnerCircleSize / 2.0);
			tlt.CenterX = ContainerWidth / 2.0;
			tlt.CenterY = ContainerHeight / 2.0;
			tlt.Angle = StartAngle;
			Point point = new Point(ContainerWidth / 2.0 + InnerCircleSize / 2.0, ContainerHeight / 2.0);
			MinStartPoint = tlt.Transform(point);
			tlt.Angle = EndAngle;
			MinEndPoint = tlt.Transform(point);
			tlt.Angle = AngleForUI;
			MinMiddlePoint = tlt.Transform(point);
			point = new Point((3.0 * ContainerWidth + InnerCircleSize) / 4.0, ContainerHeight / 2.0);
			tlt.Angle = StartAngle;
			MiddleStartPoint = tlt.Transform(point);
			tlt.Angle = EndAngle;
			MiddleEndPoint = tlt.Transform(point);
			SetArrow();
		}
	}

	private static void OnStartAngleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SectorROI obj = d as SectorROI;
		obj.CalPoints();
		obj.SetIsLargeArc();
		obj.ChangeStartAngleCursor();
	}

	private static void OnEndAngleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SectorROI obj = d as SectorROI;
		obj.CalPoints();
		obj.SetIsLargeArc();
		obj.ChangeEndAngleCursor();
	}

	private void ChangeEndAngleCursor()
	{
		if (middleEndPoint != null)
		{
			Vector vector = new Vector(EndPoint.X - ContainerWidth / 2.0, EndPoint.Y - ContainerHeight / 2.0);
			double num = Vector.AngleBetween(new Vector(1.0, 0.0), vector);
			Cursor cursor = BitmapCursor.CreateBmpCursor(ROIControlFrame.GetRotateImage(RectROI.GetBiArrowImage(), (int)num + 90));
			middleEndPoint.Cursor = cursor;
			middleEndPoint.RenderTransformOrigin = new Point(0.5, 0.5);
			middleEndPoint.RenderTransform = new RotateTransform(num);
			ChangeRadiusCursor();
		}
	}

	private void ChangeStartAngleCursor()
	{
		if (middleStartPoint != null)
		{
			Vector vector = new Vector(StartPoint.X - ContainerWidth / 2.0, StartPoint.Y - ContainerHeight / 2.0);
			double num = Vector.AngleBetween(new Vector(1.0, 0.0), vector);
			Cursor cursor = BitmapCursor.CreateBmpCursor(ROIControlFrame.GetRotateImage(RectROI.GetBiArrowImage(), (int)num + 90));
			middleStartPoint.Cursor = cursor;
			middleStartPoint.RenderTransformOrigin = new Point(0.5, 0.5);
			middleStartPoint.RenderTransform = new RotateTransform(num);
			ChangeRadiusCursor();
		}
	}

	private void ChangeRadiusCursor()
	{
		Vector vector = new Vector(MiddlePoint.X - ContainerWidth / 2.0, MiddlePoint.Y - ContainerHeight / 2.0);
		double num = Vector.AngleBetween(new Vector(1.0, 0.0), vector);
		Cursor cursor = BitmapCursor.CreateBmpCursor(ROIControlFrame.GetRotateImage(RectROI.GetBiArrowImage(), (int)num));
		minMiddlePoint.Cursor = cursor;
		middlePoint.Cursor = cursor;
		minMiddlePoint.RenderTransformOrigin = new Point(0.5, 0.5);
		minMiddlePoint.RenderTransform = new RotateTransform(num);
		middlePoint.RenderTransformOrigin = new Point(0.5, 0.5);
		middlePoint.RenderTransform = new RotateTransform(num);
	}

	private void SetIsLargeArc()
	{
		if (IsFresh)
		{
			double num = ((EndAngle <= 0.0) ? (0.0 - EndAngle) : (360.0 - EndAngle));
			if ((((StartAngle < 0.0) ? (360.0 + StartAngle) : StartAngle) + num) % 360.0 > 180.0)
			{
				IsLargeArc = false;
			}
			else
			{
				IsLargeArc = true;
			}
		}
	}

	private static void OnCircleCenterPointChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as SectorROI).ChangeContainerPosition();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		move = Template.FindName("move", this) as Grid;
		move.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		minMiddlePoint = Template.FindName("minMiddlePoint", this) as Rectangle;
		minMiddlePoint.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		middlePoint = Template.FindName("middlePoint", this) as Rectangle;
		middlePoint.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		middleStartPoint = Template.FindName("middleStartPoint", this) as Rectangle;
		middleStartPoint.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		middleEndPoint = Template.FindName("middleEndPoint", this) as Rectangle;
		middleEndPoint.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		arcPoint = Template.FindName("arcPoint", this) as Path;
		arcPoint.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		arcArrow = Template.FindName("arcArrow", this) as Path;
		arcArrow.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		startArrow = Template.FindName("startArrow", this) as Path;
		startArrow.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		endArrow = Template.FindName("endArrow", this) as Path;
		endArrow.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		startPoint = Template.FindName("startPoint", this) as Ellipse;
		startPoint.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		endPoint = Template.FindName("endPoint", this) as Ellipse;
		endPoint.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		parent = this.GetParent<ImageViewItemsPage>();
		Init();
	}

	private void Move_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		FrameworkElement obj = sender as FrameworkElement;
		clickPoint = e.GetPosition(parent);
		curRadius = CircleRadius;
		curMinRadius = MinRadius;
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
		Point position = e.GetPosition(parent);
		Vector vector = (position - clickPoint) / ControlToImageRadio;
		Vector vector2 = new Vector(MiddlePoint.X - ContainerWidth / 2.0, MiddlePoint.Y - ContainerHeight / 2.0);
		if (vector2.X == 0.0 && vector2.Y == 0.0)
		{
			vector2 = new Vector(1.0, 1.0);
		}
		vector2.Normalize();
		switch (obj.Name)
		{
		case "move":
			CircleCenterPoint += vector;
			clickPoint = position;
			break;
		case "minMiddlePoint":
			curMinRadius += vector * vector2;
			curMinRadius = Math.Abs(curMinRadius);
			if (curMinRadius > CircleRadius)
			{
				curMinRadius = CircleRadius;
			}
			MinRadius = curMinRadius;
			clickPoint = position;
			break;
		case "middlePoint":
			curRadius += vector * vector2;
			curRadius = Math.Abs(curRadius);
			if (curRadius < MinRadius)
			{
				curRadius = MinRadius;
			}
			CircleRadius = curRadius;
			clickPoint = position;
			break;
		case "middleStartPoint":
		{
			double num5 = Math.Atan2(clickPoint.Y - (ContainerPosition.Y + ContainerHeight / 2.0), clickPoint.X - (ContainerPosition.X + ContainerWidth / 2.0)) * 180.0 / Math.PI;
			double num6 = Math.Atan2(position.Y - (ContainerPosition.Y + ContainerHeight / 2.0), position.X - (ContainerPosition.X + ContainerWidth / 2.0)) * 180.0 / Math.PI;
			StartAngle += num6 - num5;
			clickPoint = position;
			break;
		}
		case "middleEndPoint":
		{
			double num12 = Math.Atan2(clickPoint.Y - (ContainerPosition.Y + ContainerHeight / 2.0), clickPoint.X - (ContainerPosition.X + ContainerWidth / 2.0)) * 180.0 / Math.PI;
			double num13 = Math.Atan2(position.Y - (ContainerPosition.Y + ContainerHeight / 2.0), position.X - (ContainerPosition.X + ContainerWidth / 2.0)) * 180.0 / Math.PI;
			EndAngle += num13 - num12;
			clickPoint = position;
			break;
		}
		case "arcPoint":
		{
			if (curRadius <= 0.0)
			{
				break;
			}
			Point point9 = position;
			_ = MiddlePoint;
			_ = StartPoint;
			_ = EndPoint;
			Point containerPosition2 = ContainerPosition;
			Point point10 = StartPoint + new Vector(containerPosition2.X, containerPosition2.Y);
			Point point11 = EndPoint + new Vector(containerPosition2.X, containerPosition2.Y);
			Vector vector6 = new Vector(point11.X - point10.X, point11.Y - point10.Y);
			Vector vector7 = new Vector(point10.X - point9.X, point10.Y - point9.Y);
			Vector vector8 = new Vector(point11.X - point9.X, point11.Y - point9.Y);
			double num7 = 0.0;
			double num8 = 0.0;
			Vector vector9;
			if (vector6.Length == 0.0)
			{
				num7 = vector7.Length;
				if (num7 == 0.0)
				{
					break;
				}
				num8 = (num7 * num7 + Math.Pow(vector6.Length / 2.0, 2.0)) / (2.0 * num7);
				vector9 = -vector7;
				vector6 = new Vector(vector9.Y, 0.0 - vector9.X);
				if (Vector.CrossProduct(vector6, vector9) > 0.0)
				{
					vector6 = -vector6;
				}
			}
			else
			{
				num7 = Math.Abs(Vector.CrossProduct(vector7, vector8) / vector6.Length);
				if (num7 == 0.0)
				{
					break;
				}
				num8 = (num7 * num7 + Math.Pow(vector6.Length / 2.0, 2.0)) / (2.0 * num7);
				vector9 = new Vector(vector6.Y, 0.0 - vector6.X);
				if (Vector.CrossProduct(vector9, vector6) < 0.0)
				{
					vector9 = -vector9;
				}
			}
			Vector vector10 = vector7 + vector8;
			vector10.Normalize();
			if (!(Vector.CrossProduct(vector10, vector6) < 0.0))
			{
				vector9 = -vector9;
				Point point12 = point10;
				point10 = point11;
				point11 = point12;
			}
			vector9.Normalize();
			double num9 = 10000.0 * ControlToImageRadio;
			if (!(num8 >= num9) && !(num8 - (curRadius - curMinRadius) >= num9))
			{
				Vector vector11 = vector9 * num7;
				Point p = new Point((point11.X + point10.X) / 2.0, (point11.Y + point10.Y) / 2.0) + vector11 + -vector9 * num8;
				double num10 = num8 / ControlToImageRadio;
				double num11 = num10 - (curRadius - curMinRadius);
				double minRadius2 = ((num11 > 0.0) ? num11 : 0.0);
				double startAngle2 = Math.Atan2(point10.Y - p.Y, point10.X - p.X) * 180.0 / Math.PI;
				double endAngle2 = Math.Atan2(point11.Y - p.Y, point11.X - p.X) * 180.0 / Math.PI;
				IsFresh = false;
				CircleCenterPoint = GetImagePoint(p);
				CircleRadius = num10;
				MinRadius = minRadius2;
				StartAngle = startAngle2;
				EndAngle = endAngle2;
				IsFresh = true;
				SetNewShape();
			}
			break;
		}
		case "endPoint":
		{
			Point point13 = new Point(MiddlePoint.X, MiddlePoint.Y);
			Point point14 = StartPoint;
			Point point15 = EndPoint;
			Point containerPosition3 = ContainerPosition;
			Point point16 = StartPoint + new Vector(containerPosition3.X, containerPosition3.Y);
			_ = EndPoint + new Vector(containerPosition3.X, containerPosition3.Y);
			Point point17 = new Point((point14.X + point15.X) / 2.0, (point14.Y + point15.Y) / 2.0);
			double length2 = new Vector(point17.X - point13.X, point17.Y - point13.Y).Length;
			if (length2 == 0.0)
			{
				break;
			}
			Point point18 = position;
			Vector vector12 = new Vector(point18.X - point16.X, point18.Y - point16.Y);
			double num14 = (length2 * length2 + Math.Pow(vector12.Length / 2.0, 2.0)) / (2.0 * length2);
			double num15 = 10000.0 * ControlToImageRadio;
			if (num14 >= num15 || num14 - (curRadius - curMinRadius) >= num15)
			{
				break;
			}
			Point point19 = new Point((CircleCenterPoint.X + 0.5) * ControlToImageRadio, (CircleCenterPoint.Y + 0.5) * ControlToImageRadio);
			Vector vector13;
			if (vector12.Length == 0.0)
			{
				vector13 = -new Vector(point16.X - point19.X, point16.Y - point19.Y);
				vector12 = new Vector(vector13.Y, 0.0 - vector13.X);
				if (Vector.CrossProduct(vector12, vector13) > 0.0)
				{
					vector12 = -vector12;
				}
			}
			else
			{
				vector13 = new Vector(vector12.Y, 0.0 - vector12.X);
			}
			if (Vector.CrossProduct(vector13, vector12) < 0.0)
			{
				vector13 = -vector13;
			}
			vector13.Normalize();
			Vector vector14 = vector13 * length2;
			point19 = new Point((point18.X + point16.X) / 2.0, (point18.Y + point16.Y) / 2.0) + vector14 + -vector13 * num14;
			double num16 = num14 / ControlToImageRadio;
			double num17 = num16 - (curRadius - curMinRadius);
			double minRadius3 = ((num17 > 0.0) ? num17 : 0.0);
			double startAngle3 = Math.Atan2(point16.Y - point19.Y, point16.X - point19.X) * 180.0 / Math.PI;
			double endAngle3 = Math.Atan2(point18.Y - point19.Y, point18.X - point19.X) * 180.0 / Math.PI;
			IsFresh = false;
			CircleCenterPoint = GetImagePoint(point19);
			CircleRadius = num16;
			MinRadius = minRadius3;
			StartAngle = startAngle3;
			EndAngle = endAngle3;
			IsFresh = true;
			SetNewShape();
			break;
		}
		case "startPoint":
		{
			Point point = new Point(MiddlePoint.X, MiddlePoint.Y);
			Point point2 = StartPoint;
			Point point3 = EndPoint;
			Point containerPosition = ContainerPosition;
			Point point4 = StartPoint + new Vector(containerPosition.X, containerPosition.Y);
			Point point5 = EndPoint + new Vector(containerPosition.X, containerPosition.Y);
			Point point6 = new Point((point2.X + point3.X) / 2.0, (point2.Y + point3.Y) / 2.0);
			double length = new Vector(point6.X - point.X, point6.Y - point.Y).Length;
			if (length == 0.0)
			{
				break;
			}
			Point point7 = position;
			Vector vector3 = new Vector(point7.X - point5.X, point7.Y - point5.Y);
			double num = (length * length + Math.Pow(vector3.Length / 2.0, 2.0)) / (2.0 * length);
			double num2 = 10000.0 * ControlToImageRadio;
			if (num >= num2 || num - (curRadius - curMinRadius) >= num2)
			{
				break;
			}
			Point point8 = new Point((CircleCenterPoint.X + 0.5) * ControlToImageRadio, (CircleCenterPoint.Y + 0.5) * ControlToImageRadio);
			Vector vector4;
			if (vector3.Length == 0.0)
			{
				vector4 = -new Vector(point4.X - point8.X, point4.Y - point8.Y);
				vector3 = new Vector(vector4.Y, 0.0 - vector4.X);
				if (Vector.CrossProduct(vector3, vector4) < 0.0)
				{
					vector3 = -vector3;
				}
			}
			else
			{
				vector4 = new Vector(vector3.Y, 0.0 - vector3.X);
			}
			if (Vector.CrossProduct(vector4, vector3) > 0.0)
			{
				vector4 = -vector4;
			}
			vector4.Normalize();
			Vector vector5 = vector4 * length;
			point8 = new Point((point7.X + point5.X) / 2.0, (point7.Y + point5.Y) / 2.0) + vector5 + -vector4 * num;
			double num3 = num / ControlToImageRadio;
			double num4 = num3 - (curRadius - curMinRadius);
			double minRadius = ((num4 > 0.0) ? num4 : 0.0);
			double startAngle = Math.Atan2(point7.Y - point8.Y, point7.X - point8.X) * 180.0 / Math.PI;
			double endAngle = Math.Atan2(point5.Y - point8.Y, point5.X - point8.X) * 180.0 / Math.PI;
			IsFresh = false;
			CircleCenterPoint = GetImagePoint(point8);
			CircleRadius = num3;
			MinRadius = minRadius;
			StartAngle = startAngle;
			EndAngle = endAngle;
			IsFresh = true;
			SetNewShape();
			break;
		}
		}
	}

	private void SetNewShape()
	{
		ChangeContainerPosition();
		ChangeContainerSize();
		SetIsLargeArc();
		CalPoints();
	}

	private double GetY(Point a, Point b, double x)
	{
		new Point((a.X + b.X) / 2.0, (a.Y + b.Y) / 2.0);
		double num = (b.Y - a.Y) / (b.X - a.X);
		return (0.0 - 1.0 / num) * (x - (a.X + b.X) / 2.0) + (a.Y + b.Y) / 2.0;
	}

	public static double AngleBetween(Vector vector1, Vector vector2)
	{
		double y = vector1.X * vector2.Y - vector2.X * vector1.Y;
		double x = vector1.X * vector2.X + vector1.Y * vector2.Y;
		return Math.Atan2(y, x) * (180.0 / Math.PI);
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
				SetArc();
				SetArrow();
			}
		}
		else
		{
			ChangeContainerSize();
			ChangeContainerPosition();
			OnPropertyChanged("InnerCircleSize");
			Init();
		}
	}

	private void SetArc()
	{
		if (arcPoint != null)
		{
			arcPoint.Width = 6.0 * StrokeThickness;
			arcPoint.Height = 6.0 * StrokeThickness;
			Canvas.SetLeft(arcPoint, ContainerWidth);
			Canvas.SetTop(arcPoint, 0.5 * ContainerHeight - arcPoint.Height / 2.0);
			arcPoint.RenderTransform = new RotateTransform(AngleForUI, (0.0 - ContainerWidth) / 2.0, arcPoint.Height / 2.0);
		}
	}

	private void SetArrow()
	{
		if (startArrow != null && endArrow != null && arcArrow != null)
		{
			Point point = new Point(ContainerWidth / 2.0 + InnerCircleSize / 2.0 + 0.375 * ContainerWidth - 0.75 * InnerCircleSize / 2.0, ContainerHeight / 2.0);
			startArrow.Width = ArrowWidth;
			startArrow.Height = 2.0 * startArrow.Width;
			Canvas.SetLeft(startArrow, point.X);
			Canvas.SetTop(startArrow, point.Y - startArrow.Height / 2.0);
			startArrow.RenderTransform = new RotateTransform(StartAngle, ContainerWidth / 2.0 - point.X, startArrow.Height / 2.0);
			endArrow.Width = ArrowWidth;
			endArrow.Height = 2.0 * endArrow.Width;
			Canvas.SetLeft(endArrow, point.X);
			Canvas.SetTop(endArrow, point.Y - endArrow.Height / 2.0);
			endArrow.RenderTransform = new RotateTransform(EndAngle, ContainerWidth / 2.0 - point.X, endArrow.Height / 2.0);
			arcArrow.Width = 2.0 * ArrowWidth;
			arcArrow.Height = 0.5 * arcArrow.Width;
			Canvas.SetLeft(arcArrow, ContainerWidth - arcArrow.Width / 2.0);
			Canvas.SetTop(arcArrow, ContainerHeight * 0.5);
			double angle = AngleForUI + (AngleForUI - StartAngle) / 2.0;
			arcArrow.RenderTransform = new RotateTransform(angle, arcArrow.Width / 2.0 - ContainerWidth / 2.0, 0.0);
		}
	}

	private void ChangeContainerSize()
	{
		if (IsFresh)
		{
			ContainerWidth = CircleRadius * ControlToImageRadio * 2.0;
			ContainerHeight = ContainerWidth;
		}
	}

	private void ChangeContainerPosition()
	{
		if (IsFresh)
		{
			double x = (CircleCenterPoint.X - CircleRadius + 0.5) * ControlToImageRadio;
			double y = (CircleCenterPoint.Y - CircleRadius + 0.5) * ControlToImageRadio;
			ContainerPosition = new Point(x, y);
		}
	}
}
