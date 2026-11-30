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

[ROIDisplayForInterfaceType(typeof(IEllipseROI))]
public class EllipseROI : ROIControlBase
{
	private static EllipseROISubstitute ROISubstitute;

	public static readonly DependencyProperty ContainerWidthProperty;

	public static readonly DependencyProperty ContainerHeightProperty;

	public static readonly DependencyProperty ContainerAngleProperty;

	public static readonly DependencyProperty EllipseRadiusXProperty;

	public static readonly DependencyProperty EllipseRadiusYProperty;

	public static readonly DependencyProperty EllipseCenterPointProperty;

	public static readonly DependencyProperty EllipseAngleProperty;

	private Grid move;

	private System.Windows.Shapes.Rectangle SizeRectX;

	private System.Windows.Shapes.Rectangle SizeRectY;

	private Path angle;

	private System.Windows.Point clickPoint;

	private ImageViewItemsPage parent;

	private double curRadiusX;

	private double curRadiusY;

	private RotateTransform rotateTransform = new RotateTransform();

	private double angleWidth = 9.0;

	private double angleHeight = 13.0;

	private double LeftCursorAngle = double.NaN;

	private Cursor _LeftCursor;

	private double TopCursorAngle = double.NaN;

	private Cursor _TopCursor;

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

	public double ContainerAngle
	{
		get
		{
			return (double)GetValue(ContainerAngleProperty);
		}
		set
		{
			SetValue(ContainerAngleProperty, value);
		}
	}

	public double EllipseRadiusX
	{
		get
		{
			return (double)GetValue(EllipseRadiusXProperty);
		}
		set
		{
			SetValue(EllipseRadiusXProperty, value);
		}
	}

	public double EllipseRadiusY
	{
		get
		{
			return (double)GetValue(EllipseRadiusYProperty);
		}
		set
		{
			SetValue(EllipseRadiusYProperty, value);
		}
	}

	public System.Windows.Point EllipseCenterPoint
	{
		get
		{
			return (System.Windows.Point)GetValue(EllipseCenterPointProperty);
		}
		set
		{
			SetValue(EllipseCenterPointProperty, value);
		}
	}

	public double EllipseAngle
	{
		get
		{
			return (double)GetValue(EllipseAngleProperty);
		}
		set
		{
			SetValue(EllipseAngleProperty, value);
		}
	}

	public Cursor AngleCursor => RectROI.AngleCursor;

	public Cursor LeftCursor
	{
		get
		{
			if (LeftCursorAngle != EllipseAngle)
			{
				LeftCursorAngle = EllipseAngle;
				_LeftCursor?.Dispose();
				Bitmap rotateImage = ROIControlFrame.GetRotateImage(RectROI.GetBiArrowImage(), (int)EllipseAngle);
				_LeftCursor = BitmapCursor.CreateBmpCursor(rotateImage);
			}
			return _LeftCursor;
		}
	}

	public Cursor TopCursor
	{
		get
		{
			if (TopCursorAngle != EllipseAngle)
			{
				TopCursorAngle = EllipseAngle;
				_TopCursor?.Dispose();
				Bitmap rotateImage = ROIControlFrame.GetRotateImage(RectROI.GetBiArrowImage(), (int)EllipseAngle + 90);
				_TopCursor = BitmapCursor.CreateBmpCursor(rotateImage);
			}
			return _TopCursor;
		}
	}

	public new double NegativeStrokeThickness => -1.0 * StrokeThickness;

	public double HotRectStrokeThickness => StrokeThickness * 2.0;

	public new Thickness MoveRectMargin => new Thickness(dwidth * NegativeStrokeThickness);

	public double AngleWidth => angleWidth * StrokeThickness;

	public double AngleHeight => angleHeight * StrokeThickness;

	public Thickness AngelMargin => new Thickness((0.0 - AngleWidth) / 2.0, 0.0 - AngleHeight, (0.0 - AngleWidth) / 2.0, 0.0);

	static EllipseROI()
	{
		ContainerWidthProperty = DependencyProperty.Register("ContainerWidth", typeof(double), typeof(EllipseROI), new PropertyMetadata(0.0));
		ContainerHeightProperty = DependencyProperty.Register("ContainerHeight", typeof(double), typeof(EllipseROI), new PropertyMetadata(0.0));
		ContainerAngleProperty = DependencyProperty.Register("ContainerAngle", typeof(double), typeof(EllipseROI), new PropertyMetadata(0.0));
		EllipseRadiusXProperty = DependencyProperty.Register("EllipseRadiusX", typeof(double), typeof(EllipseROI), new PropertyMetadata(0.0, OnEllipseRadiusXChanged));
		EllipseRadiusYProperty = DependencyProperty.Register("EllipseRadiusY", typeof(double), typeof(EllipseROI), new PropertyMetadata(0.0, OnEllipseRadiusYChanged));
		EllipseCenterPointProperty = DependencyProperty.Register("EllipseCenterPoint", typeof(System.Windows.Point), typeof(EllipseROI), new PropertyMetadata(default(System.Windows.Point), OnEllipseCenterPointChanged));
		EllipseAngleProperty = DependencyProperty.Register("EllipseAngle", typeof(double), typeof(EllipseROI), new PropertyMetadata(0.0, OnEllipseAngleChanged));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(EllipseROI), new FrameworkPropertyMetadata(typeof(EllipseROI)));
	}

	~EllipseROI()
	{
		_LeftCursor?.Dispose();
		_TopCursor?.Dispose();
	}

	public static void Draw(FrameworkElement parent, Type roiDataType)
	{
		ROIControlBase.BaseBeforeDraw(parent, roiDataType);
		ROISubstitute = new EllipseROISubstitute();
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
			Vector vector = e.GetPosition(sender as IInputElement) - ROIControlBase.mouseOffset;
			ROISubstitute.RadiusX = Math.Abs(vector.X);
			ROISubstitute.RadiusY = Math.Abs(vector.Y);
		}
	}

	private static void Parent_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (ROISubstitute != null)
		{
			if (ROIControlBase.IsMoved)
			{
				System.Windows.Point centerPoint = ROISubstitute.CenterPoint;
				double radiusX = ROISubstitute.RadiusX;
				double radiusY = ROISubstitute.RadiusY;
				double controlToImageRadio = ROISubstitute.ControlToImageRadio;
				IEllipseROI obj = Activator.CreateInstance(ROIControlBase.drawRoiType) as IEllipseROI;
				obj.CenterPoint = new System.Windows.Point(centerPoint.X / controlToImageRadio - 0.5, centerPoint.Y / controlToImageRadio - 0.5);
				obj.RadiusX = radiusX / controlToImageRadio;
				obj.RadiusY = radiusY / controlToImageRadio;
				ROIControlBase.CompleteDraw(obj);
			}
			FrameworkElement frameworkElement = sender as FrameworkElement;
			frameworkElement.MouseMove -= Parent_MouseMove;
			frameworkElement.MouseLeftButtonUp -= Parent_MouseLeftButtonUp;
			ROIControlBase.BaseFinishDraw(ROISubstitute, frameworkElement);
		}
	}

	private static void OnEllipseRadiusXChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		EllipseROI obj = d as EllipseROI;
		obj.ChangeContainerWidth();
		obj.ChangeContainerPosition();
	}

	private static void OnEllipseRadiusYChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		EllipseROI obj = d as EllipseROI;
		obj.ChangeContainerHeight();
		obj.ChangeContainerPosition();
	}

	private static void OnEllipseCenterPointChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as EllipseROI).ChangeContainerPosition();
	}

	private static void OnEllipseAngleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		EllipseROI obj = d as EllipseROI;
		double containerAngle = (double)e.NewValue;
		obj.ContainerAngle = containerAngle;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		move = Template.FindName("move", this) as Grid;
		move.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		SizeRectX = Template.FindName("SizeRectX", this) as System.Windows.Shapes.Rectangle;
		SizeRectX.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		SizeRectY = Template.FindName("SizeRectY", this) as System.Windows.Shapes.Rectangle;
		SizeRectY.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		angle = Template.FindName("angle", this) as Path;
		angle.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		parent = this.GetParent<ImageViewItemsPage>();
	}

	private void Move_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		FrameworkElement obj = sender as FrameworkElement;
		clickPoint = e.GetPosition(parent);
		curRadiusX = EllipseRadiusX;
		curRadiusY = EllipseRadiusY;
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
			Vector vector = (position - clickPoint) / ControlToImageRadio;
			rotateTransform.Angle = EllipseAngle;
			System.Windows.Point point = rotateTransform.Inverse.Transform(new System.Windows.Point(vector.X, vector.Y));
			Vector vector2 = new Vector(point.X, point.Y);
			switch (obj.Name)
			{
			case "move":
				EllipseCenterPoint += vector;
				clickPoint = position;
				break;
			case "SizeRectX":
				curRadiusX += vector2.X;
				EllipseRadiusX = Math.Abs(curRadiusX);
				clickPoint = position;
				break;
			case "SizeRectY":
				new Vector(0.0, 1.0);
				curRadiusY += vector.Y;
				EllipseRadiusY = Math.Abs(curRadiusY);
				clickPoint = position;
				break;
			case "angle":
			{
				Vector vector3 = new Vector(position.X / ControlToImageRadio - EllipseCenterPoint.X, position.Y / ControlToImageRadio - EllipseCenterPoint.Y);
				Vector vector4 = vector3 + vector;
				double num = Vector.AngleBetween(vector3, vector4);
				EllipseAngle += num;
				clickPoint = position;
				break;
			}
			}
		}
	}

	private void Move_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		FrameworkElement obj = sender as FrameworkElement;
		obj.MouseMove -= Move_MouseMove;
		obj.MouseLeftButtonUp -= Move_MouseLeftButtonUp;
		obj.ReleaseMouseCapture();
		if (obj.Name == "angle")
		{
			OnPropertyChanged("LeftCursor");
			OnPropertyChanged("TopCursor");
		}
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
				OnPropertyChanged("MoveRectMargin");
				OnPropertyChanged("NegativeStrokeThickness");
				OnPropertyChanged("HotRectStrokeThickness");
				OnPropertyChanged("AngleWidth");
				OnPropertyChanged("AngleHeight");
				OnPropertyChanged("AngelMargin");
			}
		}
		else
		{
			ChangeContainerWidth();
			ChangeContainerHeight();
			ChangeContainerPosition();
		}
	}

	private void ChangeContainerWidth()
	{
		ContainerWidth = EllipseRadiusX * ControlToImageRadio * 2.0;
	}

	private void ChangeContainerHeight()
	{
		ContainerHeight = EllipseRadiusY * ControlToImageRadio * 2.0;
	}

	private void ChangeContainerPosition()
	{
		double x = (EllipseCenterPoint.X - EllipseRadiusX + 0.5) * ControlToImageRadio;
		double y = (EllipseCenterPoint.Y - EllipseRadiusY + 0.5) * ControlToImageRadio;
		ContainerPosition = new System.Windows.Point(x, y);
	}
}
