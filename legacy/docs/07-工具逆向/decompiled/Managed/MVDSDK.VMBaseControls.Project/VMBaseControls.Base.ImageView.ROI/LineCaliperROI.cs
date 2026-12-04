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

[ROIDisplayForInterfaceType(typeof(ILineCaliperROI))]
public class LineCaliperROI : ROIControlBase
{
	private static LineCaliperROISubstitute ROISubstitute;

	public static readonly DependencyProperty ContainerWidthProperty;

	public static readonly DependencyProperty ContainerHeightProperty;

	public static readonly DependencyProperty StartPointProperty;

	public static readonly DependencyProperty EndPointProperty;

	public static readonly DependencyProperty CaliperHeightProperty;

	public static readonly DependencyProperty CaliperWidthProperty;

	public static readonly DependencyProperty CaliperNumProperty;

	public static readonly DependencyProperty CaliperRotateAngleProperty;

	private double LeftCursorAngle = double.NaN;

	private Cursor _LeftCursor;

	private double TopCursorAngle = double.NaN;

	private Cursor _TopCursor;

	private double RightTopCursorAngle = double.NaN;

	private Cursor _RightTopCursor;

	private Canvas move;

	private Arrow line;

	private System.Windows.Shapes.Rectangle left;

	private System.Windows.Shapes.Rectangle top;

	private System.Windows.Shapes.Rectangle right;

	private System.Windows.Shapes.Rectangle bottom;

	private System.Windows.Shapes.Rectangle caliperRect;

	private Ellipse startPoint;

	private Ellipse endPoint;

	private DrawingCanvas drawCanvas;

	private System.Windows.Point clickPoint;

	private System.Windows.Point curStartPoint;

	private System.Windows.Point curEndPoint;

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

	public System.Windows.Point Start => GetControlPoint(StartPoint);

	public System.Windows.Point End => GetControlPoint(EndPoint);

	static LineCaliperROI()
	{
		ContainerWidthProperty = DependencyProperty.Register("ContainerWidth", typeof(double), typeof(LineCaliperROI), new PropertyMetadata(0.0));
		ContainerHeightProperty = DependencyProperty.Register("ContainerHeight", typeof(double), typeof(LineCaliperROI), new PropertyMetadata(0.0));
		StartPointProperty = DependencyProperty.Register("StartPoint", typeof(System.Windows.Point), typeof(LineCaliperROI), new PropertyMetadata(new System.Windows.Point(0.0, 0.0), OnStartPointChanged));
		EndPointProperty = DependencyProperty.Register("EndPoint", typeof(System.Windows.Point), typeof(LineCaliperROI), new PropertyMetadata(new System.Windows.Point(0.0, 0.0), OnEndPointChanged));
		CaliperHeightProperty = DependencyProperty.Register("CaliperHeight", typeof(double), typeof(LineCaliperROI), new PropertyMetadata(OnCaliperHeightChanged));
		CaliperWidthProperty = DependencyProperty.Register("CaliperWidth", typeof(double), typeof(LineCaliperROI), new PropertyMetadata(OnCaliperWidthChanged));
		CaliperNumProperty = DependencyProperty.Register("CaliperNum", typeof(uint), typeof(LineCaliperROI), new PropertyMetadata(OnCaliperNumChanged));
		CaliperRotateAngleProperty = DependencyProperty.Register("CaliperRotateAngle", typeof(double), typeof(LineCaliperROI));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(LineCaliperROI), new FrameworkPropertyMetadata(typeof(LineCaliperROI)));
	}

	~LineCaliperROI()
	{
		_TopCursor?.Dispose();
		_LeftCursor?.Dispose();
		_RightTopCursor?.Dispose();
	}

	public static void Draw(FrameworkElement parent, Type roiDataType)
	{
		ROIControlBase.BaseBeforeDraw(parent, roiDataType);
		ROISubstitute = new LineCaliperROISubstitute();
		ROISubstitute.StartPoint = ROIControlBase.mouseOffset;
		ROISubstitute.EndPoint = ROIControlBase.mouseOffset;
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
			ROISubstitute.EndPoint = position;
		}
	}

	private static void Parent_MouseDown(object sender, MouseButtonEventArgs e)
	{
		if (ROISubstitute != null)
		{
			if (ROIControlBase.IsMoved)
			{
				System.Windows.Point point = ROISubstitute.StartPoint;
				System.Windows.Point point2 = ROISubstitute.EndPoint;
				double controlToImageRadio = ROISubstitute.ControlToImageRadio;
				ILineCaliperROI lineCaliperROI = Activator.CreateInstance(ROIControlBase.drawRoiType) as ILineCaliperROI;
				lineCaliperROI.StartPoint = new System.Windows.Point(point.X / controlToImageRadio - 0.5, point.Y / controlToImageRadio - 0.5);
				lineCaliperROI.EndPoint = new System.Windows.Point(point2.X / controlToImageRadio - 0.5, point2.Y / controlToImageRadio - 0.5);
				lineCaliperROI.CaliperNum = 6u;
				lineCaliperROI.CaliperWidth = GetDistance(point.X, point.Y, point2.X, point2.Y) / ((double)((lineCaliperROI.CaliperNum + 1) * 2) * controlToImageRadio);
				lineCaliperROI.CaliperHeight = 2.0 * lineCaliperROI.CaliperWidth;
				lineCaliperROI.CaliperRotateAngle = GetRotate(point, point2);
				ROIControlBase.CompleteDraw(lineCaliperROI);
			}
			FrameworkElement frameworkElement = sender as FrameworkElement;
			frameworkElement.MouseMove -= Parent_MouseMove;
			frameworkElement.MouseDown -= Parent_MouseDown;
			ROIControlBase.BaseFinishDraw(ROISubstitute, frameworkElement);
		}
	}

	private static double GetRotate(System.Windows.Point StartPoint, System.Windows.Point EndPoint)
	{
		Vector vector = new Vector(EndPoint.X - StartPoint.X, EndPoint.Y - StartPoint.Y);
		Vector vector2 = new Vector(0.0, -10.0);
		double num = Math.Abs(Vector.AngleBetween(vector, vector2));
		if (EndPoint.X >= StartPoint.X && EndPoint.Y >= StartPoint.Y)
		{
			return num - 90.0;
		}
		if (EndPoint.X >= StartPoint.X && EndPoint.Y < StartPoint.Y)
		{
			return num + 270.0;
		}
		return 270.0 - num;
	}

	private static void OnStartPointChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as LineCaliperROI).OnPropertyChanged("Start");
		(d as LineCaliperROI).DrawCaliper();
	}

	private static void OnEndPointChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as LineCaliperROI).OnPropertyChanged("End");
		(d as LineCaliperROI).DrawCaliper();
	}

	private static void OnCaliperHeightChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as LineCaliperROI).DrawCaliper();
	}

	private static void OnCaliperWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as LineCaliperROI).DrawCaliper();
	}

	private static void OnCaliperNumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as LineCaliperROI).DrawCaliper();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		move = Template.FindName("move", this) as Canvas;
		move.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		line = Template.FindName("line", this) as Arrow;
		caliperRect = Template.FindName("caliperRect", this) as System.Windows.Shapes.Rectangle;
		caliperRect.RenderTransform = caliperRotate;
		caliperRect.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		startPoint = Template.FindName("startPoint", this) as Ellipse;
		startPoint.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		endPoint = Template.FindName("endPoint", this) as Ellipse;
		endPoint.MouseLeftButtonDown += Move_MouseLeftButtonDown;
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
		obj.CaptureMouse();
		obj.MouseMove += Move_MouseMove;
		obj.MouseLeftButtonUp += Move_MouseLeftButtonUp;
		e.Handled = true;
	}

	private void Move_MouseMove(object sender, MouseEventArgs e)
	{
		if (e.LeftButton == MouseButtonState.Pressed)
		{
			FrameworkElement obj = sender as FrameworkElement;
			System.Windows.Point position = e.GetPosition(parent);
			switch (obj.Name)
			{
			case "move":
			{
				double num = (position.Y - clickPoint.Y) / ControlToImageRadio;
				double num2 = (position.X - clickPoint.X) / ControlToImageRadio;
				double x = curStartPoint.X + num2;
				double y = curStartPoint.Y + num;
				double x2 = curEndPoint.X + num2;
				double y2 = curEndPoint.Y + num;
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
			case "top":
			case "bottom":
				SetCaliperSize(position, width: false, height: true);
				break;
			case "left":
			case "right":
				SetCaliperSize(position, width: true, height: false);
				break;
			case "caliperRect":
				SetCaliperSize(position, width: true, height: true);
				break;
			}
		}
	}

	private void SetCaliperSize(System.Windows.Point curPoint, bool width, bool height)
	{
		Vector vector = new Vector(End.X - Start.X, End.Y - Start.Y);
		Vector vector2 = new Vector(curPoint.X - RectCenterPoint.X, curPoint.Y - RectCenterPoint.Y);
		double num = Math.Abs(Vector.AngleBetween(vector, vector2)) * Math.PI / 180.0;
		double distance = GetDistance(curPoint.X, curPoint.Y, RectCenterPoint.X, RectCenterPoint.Y);
		if (width)
		{
			CaliperWidth = 2.0 * distance * Math.Abs(Math.Cos(num)) / ControlToImageRadio;
		}
		if (height)
		{
			CaliperHeight = 2.0 * distance * Math.Abs(Math.Sin(num)) / ControlToImageRadio;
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
				ChangeArrow();
			}
		}
		else
		{
			OnPropertyChanged("Start");
			OnPropertyChanged("End");
			DrawCaliper();
		}
	}

	private void ChangeArrow()
	{
		if (line != null)
		{
			line.HeadHeight = 2.0 * HotStrokeThickness;
			line.HeadWidth = 3.0 * line.HeadHeight;
		}
	}

	private void DrawCaliper()
	{
		if (drawCanvas == null)
		{
			return;
		}
		drawCanvas.ClearVisuals();
		pen.Thickness = StrokeThickness;
		if (pen.Brush == null)
		{
			pen.Brush = (System.Windows.Media.Brush)GetResource("ROIBaseColor");
		}
		System.Windows.Point start = Start;
		System.Windows.Point end = End;
		double num = end.Y - start.Y;
		double num2 = (end.X - start.X) / (double)(CaliperNum + 1);
		double num3 = num / (double)(CaliperNum + 1);
		double num4 = 2.0 * Math.Sqrt(num2 * num2 + num3 * num3) / ControlToImageRadio;
		CaliperMaxWidth = ((num4 > 500.0) ? 500.0 : num4);
		if (CaliperWidth > CaliperMaxWidth)
		{
			(DataContext as ILineCaliperROI).CaliperWidth = CaliperMaxWidth;
			return;
		}
		CaliperRotateAngle = GetRotate(start, end);
		double num5 = CaliperWidth * ControlToImageRadio;
		double num6 = CaliperHeight * ControlToImageRadio;
		for (int i = 1; i < CaliperNum + 1; i++)
		{
			double num7 = start.X + num2 * (double)i;
			double num8 = start.Y + num3 * (double)i;
			double num9 = num8 - num6 / 2.0;
			double num10 = num7 - num5 / 2.0;
			RotateTransform rotateTransform = new RotateTransform();
			rotateTransform.CenterX = num10 + num5 / 2.0;
			rotateTransform.CenterY = num9 + num6 / 2.0;
			rotateTransform.Angle = CaliperRotateAngle;
			DrawingVisual drawingVisual = new DrawingVisual();
			using (DrawingContext drawingContext = drawingVisual.RenderOpen())
			{
				drawingContext.DrawRectangle(brush, pen, new Rect(new System.Windows.Point(num10, num9), new System.Windows.Size(num5, num6)));
			}
			drawingVisual.Transform = rotateTransform;
			if ((double)i == Math.Ceiling((double)CaliperNum / 2.0))
			{
				caliperRect.SetValue(Canvas.TopProperty, num9);
				caliperRect.SetValue(Canvas.LeftProperty, num10 + num5);
				caliperRotate.CenterX = (caliperRect.ActualWidth - num5) / 2.0;
				caliperRotate.CenterY = (caliperRect.ActualHeight + num6) / 2.0;
				caliperRotate.Angle = CaliperRotateAngle;
				RectCenterPoint = new System.Windows.Point(num7, num8);
			}
			else
			{
				drawCanvas.AddVisual(drawingVisual);
			}
		}
		double distance = GetDistance(start.X, start.Y, end.X, end.Y);
		double num11 = (start.X + end.X) / 2.0;
		double num12 = (start.Y + end.Y) / 2.0;
		double y = num12 - num6 / 2.0;
		double x = num11 - distance / 2.0;
		RotateTransform rotateTransform2 = new RotateTransform();
		rotateTransform2.CenterX = num11;
		rotateTransform2.CenterY = num12;
		rotateTransform2.Angle = CaliperRotateAngle;
		DrawingVisual drawingVisual2 = new DrawingVisual();
		using (DrawingContext drawingContext2 = drawingVisual2.RenderOpen())
		{
			drawingContext2.DrawRectangle(brush, pen2, new Rect(new System.Windows.Point(x, y), new System.Windows.Size(distance, num6)));
		}
		drawingVisual2.Transform = rotateTransform2;
		drawCanvas.AddVisual(drawingVisual2);
		OnPropertyChanged("RectWidth");
		OnPropertyChanged("RectHeight");
		OnPropertyChanged("RectTopLeft");
		OnPropertyChanged("TopCursor");
		OnPropertyChanged("LeftCursor");
		OnPropertyChanged("RightTopCursor");
	}
}
