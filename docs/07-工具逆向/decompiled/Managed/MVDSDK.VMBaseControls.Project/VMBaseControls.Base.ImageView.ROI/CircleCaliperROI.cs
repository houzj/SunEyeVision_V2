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

[ROIDisplayForInterfaceType(typeof(ICircleCaliperROI))]
public class CircleCaliperROI : ROIControlBase
{
	private double LeftCursorAngle = double.NaN;

	private Cursor _LeftCursor;

	private double TopCursorAngle = double.NaN;

	private Cursor _TopCursor;

	private double RightTopCursorAngle = double.NaN;

	private Cursor _RightTopCursor;

	private static CircleCaliperROISubstitute ROISubstitute;

	public static readonly DependencyProperty ContainerWidthProperty;

	public static readonly DependencyProperty ContainerHeightProperty;

	public static readonly DependencyProperty CircleRadiusProperty;

	public static readonly DependencyProperty StartAngleProperty;

	public static readonly DependencyProperty CircleCenterPointProperty;

	private Grid move;

	private System.Windows.Shapes.Rectangle sizeRect;

	private System.Windows.Shapes.Rectangle caliperRect;

	private DrawingCanvas drawCanvas;

	private System.Windows.Point clickPoint;

	private RotateTransform caliperRotate = new RotateTransform();

	private ImageViewItemsPage parent;

	private System.Windows.Shapes.Rectangle left;

	private System.Windows.Shapes.Rectangle top;

	private System.Windows.Shapes.Rectangle right;

	private System.Windows.Shapes.Rectangle bottom;

	private double curRadius;

	public static readonly DependencyProperty CaliperHeightProperty;

	public static readonly DependencyProperty CaliperWidthProperty;

	public static readonly DependencyProperty CaliperNumProperty;

	public static readonly DependencyProperty IsLimitFlagProperty;

	public static readonly DependencyProperty CaliperRotateAngleProperty;

	private System.Windows.Point RectCenterPoint;

	private System.Windows.Media.Brush brush = System.Windows.Media.Brushes.Transparent;

	private System.Windows.Media.Pen pen = new System.Windows.Media.Pen();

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

	public System.Windows.Point CircleCenterPoint
	{
		get
		{
			return (System.Windows.Point)GetValue(CircleCenterPointProperty);
		}
		set
		{
			SetValue(CircleCenterPointProperty, value);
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

	static CircleCaliperROI()
	{
		ContainerWidthProperty = DependencyProperty.Register("ContainerWidth", typeof(double), typeof(CircleCaliperROI), new PropertyMetadata(0.0));
		ContainerHeightProperty = DependencyProperty.Register("ContainerHeight", typeof(double), typeof(CircleCaliperROI), new PropertyMetadata(0.0));
		CircleRadiusProperty = DependencyProperty.Register("CircleRadius", typeof(double), typeof(CircleCaliperROI), new PropertyMetadata(0.0, OnCircleRadiusChanged));
		StartAngleProperty = DependencyProperty.Register("StartAngle", typeof(double), typeof(CircleCaliperROI), new PropertyMetadata(0.0, OnStartAngleChanged));
		CircleCenterPointProperty = DependencyProperty.Register("CircleCenterPoint", typeof(System.Windows.Point), typeof(CircleCaliperROI), new PropertyMetadata(default(System.Windows.Point), OnCircleCenterPointChanged));
		CaliperHeightProperty = DependencyProperty.Register("CaliperHeight", typeof(double), typeof(CircleCaliperROI), new PropertyMetadata(OnCaliperHeightChanged));
		CaliperWidthProperty = DependencyProperty.Register("CaliperWidth", typeof(double), typeof(CircleCaliperROI), new PropertyMetadata(OnCaliperWidthChanged));
		CaliperNumProperty = DependencyProperty.Register("CaliperNum", typeof(uint), typeof(CircleCaliperROI), new PropertyMetadata(OnCaliperNumChanged));
		IsLimitFlagProperty = DependencyProperty.Register("IsLimitFlag", typeof(bool), typeof(CircleCaliperROI), new PropertyMetadata(true));
		CaliperRotateAngleProperty = DependencyProperty.Register("CaliperRotateAngle", typeof(double), typeof(CircleCaliperROI));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(CircleCaliperROI), new FrameworkPropertyMetadata(typeof(CircleCaliperROI)));
	}

	~CircleCaliperROI()
	{
		_TopCursor?.Dispose();
		_LeftCursor?.Dispose();
		_RightTopCursor?.Dispose();
	}

	public static void Draw(FrameworkElement parent, Type roiDataType)
	{
		ROIControlBase.BaseBeforeDraw(parent, roiDataType);
		ROISubstitute = new CircleCaliperROISubstitute();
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
			System.Windows.Point position = e.GetPosition(sender as IInputElement);
			ROISubstitute.Radius = (position - ROIControlBase.mouseOffset).Length;
		}
	}

	private static void Parent_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (ROISubstitute != null)
		{
			if (ROIControlBase.IsMoved)
			{
				System.Windows.Point centerPoint = ROISubstitute.CenterPoint;
				double radius = ROISubstitute.Radius;
				double controlToImageRadio = ROISubstitute.ControlToImageRadio;
				ICircleCaliperROI obj = Activator.CreateInstance(ROIControlBase.drawRoiType) as ICircleCaliperROI;
				obj.CenterPoint = new System.Windows.Point(centerPoint.X / controlToImageRadio - 0.5, centerPoint.Y / controlToImageRadio - 0.5);
				obj.Radius = radius / controlToImageRadio;
				obj.CaliperNum = 30u;
				obj.CaliperHeight = obj.Radius / 3.0;
				obj.CaliperWidth = obj.CaliperHeight / 2.0;
				ROIControlBase.CompleteDraw(obj);
			}
			FrameworkElement frameworkElement = sender as FrameworkElement;
			frameworkElement.MouseMove -= Parent_MouseMove;
			frameworkElement.MouseLeftButtonUp -= Parent_MouseLeftButtonUp;
			ROIControlBase.BaseFinishDraw(ROISubstitute, frameworkElement);
		}
	}

	private static void OnCircleRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CircleCaliperROI obj = d as CircleCaliperROI;
		obj.ChangeContainerSize();
		obj.ChangeContainerPosition();
		obj.DrawCaliper();
	}

	private static void OnStartAngleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as CircleCaliperROI).DrawCaliper();
	}

	private static void OnCircleCenterPointChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as CircleCaliperROI).ChangeContainerPosition();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		move = Template.FindName("move", this) as Grid;
		move.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		sizeRect = Template.FindName("sizeRect", this) as System.Windows.Shapes.Rectangle;
		sizeRect.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		caliperRect = Template.FindName("caliperRect", this) as System.Windows.Shapes.Rectangle;
		caliperRect.RenderTransform = caliperRotate;
		caliperRect.MouseLeftButtonDown += Move_MouseLeftButtonDown;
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
		curRadius = CircleRadius;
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
		Vector vector = (position - clickPoint) / ControlToImageRadio;
		bool flag = false;
		if (position.X / ControlToImageRadio < CircleCenterPoint.X)
		{
			flag = true;
		}
		switch (obj.Name)
		{
		case "move":
			CircleCenterPoint += vector;
			clickPoint = position;
			break;
		case "sizeRect":
		{
			if (curRadius <= 0.0)
			{
				curRadius = 1.0;
			}
			Vector vector2 = new Vector(curRadius, 0.0);
			vector2.Normalize();
			if (flag)
			{
				vector2.Negate();
			}
			curRadius += vector * vector2;
			curRadius = Math.Abs(curRadius);
			CircleRadius = curRadius;
			clickPoint = position;
			break;
		}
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
		}
	}

	private void SetCaliperSize(System.Windows.Point curPoint, bool width, bool height)
	{
		curPoint = parent.TranslatePoint(curPoint, this);
		Vector vector = new Vector(RectCenterPoint.X - ContainerWidth / 2.0, RectCenterPoint.Y - ContainerHeight / 2.0);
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

	private double GetDistance(double A_x, double A_y, double B_x, double B_y)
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
			ChangeContainerSize();
			ChangeContainerPosition();
			DrawCaliper();
		}
	}

	private void ChangeContainerSize()
	{
		ContainerWidth = CircleRadius * ControlToImageRadio * 2.0;
		ContainerHeight = ContainerWidth;
	}

	private void ChangeContainerPosition()
	{
		double x = (CircleCenterPoint.X - CircleRadius + 0.5) * ControlToImageRadio;
		double y = (CircleCenterPoint.Y - CircleRadius + 0.5) * ControlToImageRadio;
		ContainerPosition = new System.Windows.Point(x, y);
	}

	private static void OnCaliperHeightChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as CircleCaliperROI).DrawCaliper();
	}

	private static void OnCaliperWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as CircleCaliperROI).DrawCaliper();
	}

	private static void OnCaliperNumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as CircleCaliperROI).DrawCaliper();
	}

	private void DrawCaliper()
	{
		if (drawCanvas == null)
		{
			return;
		}
		drawCanvas.ClearVisuals();
		if (CircleRadius <= 0.0)
		{
			(DataContext as ICircleCaliperROI).CaliperWidth = 0.0;
			(DataContext as ICircleCaliperROI).CaliperHeight = 0.0;
			RectCenterPoint = new System.Windows.Point(0.0, 0.0);
			caliperRect.Visibility = Visibility.Hidden;
			SetRect();
			return;
		}
		if (caliperRect.Visibility == Visibility.Hidden)
		{
			caliperRect.Visibility = Visibility.Visible;
		}
		int num = 500;
		if (CaliperWidth > (double)num)
		{
			(DataContext as ICircleCaliperROI).CaliperWidth = num;
			return;
		}
		if (IsLimitFlag)
		{
			double num2 = 2.0 * CircleRadius;
			if (CaliperHeight > num2)
			{
				(DataContext as ICircleCaliperROI).CaliperHeight = num2;
				return;
			}
		}
		pen.Thickness = StrokeThickness;
		if (pen.Brush == null)
		{
			pen.Brush = (System.Windows.Media.Brush)GetResource("ROIBaseColor");
		}
		double num3 = 360.0 / (double)CaliperNum;
		for (int i = 1; i < CaliperNum + 1; i++)
		{
			double angle = num3 * (double)(i - 1) + num3 / 2.0 + StartAngle;
			System.Windows.Point point = new RotateTransform
			{
				CenterX = ContainerWidth / 2.0,
				CenterY = ContainerWidth / 2.0,
				Angle = angle
			}.Transform(new System.Windows.Point(ContainerWidth, ContainerHeight / 2.0));
			double num4 = CaliperWidth * ControlToImageRadio;
			double num5 = CaliperHeight * ControlToImageRadio;
			double num6 = point.Y - num5 / 2.0;
			double num7 = point.X - num4 / 2.0;
			double rotate = GetRotate(point);
			RotateTransform rotateTransform = new RotateTransform();
			rotateTransform.CenterX = num7 + num4 / 2.0;
			rotateTransform.CenterY = num6 + num5 / 2.0;
			rotateTransform.Angle = rotate;
			DrawingVisual drawingVisual = new DrawingVisual();
			using (DrawingContext drawingContext = drawingVisual.RenderOpen())
			{
				drawingContext.DrawRectangle(brush, pen, new Rect(new System.Windows.Point(num7, num6), new System.Windows.Size(num4, num5)));
			}
			drawingVisual.Transform = rotateTransform;
			if ((double)i == Math.Ceiling((double)(CaliperNum * 3) / 4.0 - StartAngle / num3))
			{
				CaliperRotateAngle = rotate;
				caliperRect.SetValue(Canvas.TopProperty, num6);
				caliperRect.SetValue(Canvas.LeftProperty, num7 + num4);
				caliperRotate.CenterX = (caliperRect.ActualWidth - num4) / 2.0;
				caliperRotate.CenterY = (caliperRect.ActualHeight + num5) / 2.0;
				caliperRotate.Angle = CaliperRotateAngle;
				RectCenterPoint = point;
			}
			else
			{
				drawCanvas.AddVisual(drawingVisual);
			}
			SetRect();
		}
	}

	private void SetRect()
	{
		OnPropertyChanged("RectWidth");
		OnPropertyChanged("RectHeight");
		OnPropertyChanged("RectTopLeft");
		OnPropertyChanged("TopCursor");
		OnPropertyChanged("LeftCursor");
		OnPropertyChanged("RightTopCursor");
	}

	private double GetRotate(System.Windows.Point p)
	{
		return Vector.AngleBetween(vector2: new Vector(p.X - ContainerWidth / 2.0, p.Y - ContainerHeight / 2.0), vector1: new Vector(0.0, -1.0));
	}
}
