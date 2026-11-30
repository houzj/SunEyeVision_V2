using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Apps.UIHelper.Extern;
using VMControls.RenderInterface;

namespace VMBaseControls.Base.ImageView.ROI;

[ROIDisplayForInterfaceType(typeof(IRectROI))]
public class RectROI : ROIControlBase
{
	private static RectROISubstitute ROISubstitute;

	public static readonly DependencyProperty ContainerWidthProperty;

	public static readonly DependencyProperty ContainerHeightProperty;

	public static readonly DependencyProperty ContainerAngleProperty;

	private Grid move;

	private System.Windows.Shapes.Rectangle rect1;

	private System.Windows.Shapes.Rectangle rect2;

	private System.Windows.Shapes.Rectangle rect3;

	private System.Windows.Shapes.Rectangle rect4;

	private System.Windows.Shapes.Rectangle left;

	private System.Windows.Shapes.Rectangle top;

	private System.Windows.Shapes.Rectangle right;

	private System.Windows.Shapes.Rectangle bottom;

	private Line line;

	private RotateArea topLeftRotate;

	private RotateArea topRightRotate;

	private RotateArea bottomLeftRotate;

	private RotateArea bottomRightRotate;

	private System.Windows.Point clickPoint;

	private ImageViewItemsPage parent;

	private static Cursor _AngleCursor;

	private double LeftCursorAngle = double.NaN;

	private Cursor _LeftCursor;

	private double LeftTopCursorAngle = double.NaN;

	private Cursor _LeftTopCursor;

	private double RightTopCursorAngle = double.NaN;

	private Cursor _RightTopCursor;

	private double TopCursorAngle = double.NaN;

	private Cursor _TopCursor;

	private static Bitmap image;

	private RotateTransform rotateTransform = new RotateTransform();

	private double angleWidth = 9.0;

	private double angleHeight = 13.0;

	private double arrowWidth = 6.0;

	public static readonly DependencyProperty RectWidthProperty;

	public static readonly DependencyProperty RectHeightProperty;

	public static readonly DependencyProperty RectCenterPointProperty;

	public static readonly DependencyProperty RectAngleProperty;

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

	public static Cursor AngleCursor
	{
		get
		{
			if (_AngleCursor == null)
			{
				Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("VMBaseControls.Resources.鼠标旋转箭头.png");
				Bitmap cursorBitmap = (Bitmap)System.Drawing.Image.FromStream(manifestResourceStream);
				manifestResourceStream.Dispose();
				_AngleCursor = BitmapCursor.CreateBmpCursor(cursorBitmap);
			}
			return _AngleCursor;
		}
	}

	public Cursor LeftCursor
	{
		get
		{
			if (LeftCursorAngle != RectAngle)
			{
				LeftCursorAngle = RectAngle;
				_LeftCursor?.Dispose();
				Bitmap rotateImage = ROIControlFrame.GetRotateImage(GetBiArrowImage(), (int)RectAngle);
				_LeftCursor = BitmapCursor.CreateBmpCursor(rotateImage);
			}
			return _LeftCursor;
		}
	}

	public Cursor LeftTopCursor
	{
		get
		{
			if (LeftTopCursorAngle != RectAngle)
			{
				LeftTopCursorAngle = RectAngle;
				_LeftTopCursor?.Dispose();
				Bitmap rotateImage = ROIControlFrame.GetRotateImage(GetBiArrowImage(), (int)RectAngle + 45);
				_LeftTopCursor = BitmapCursor.CreateBmpCursor(rotateImage);
			}
			return _LeftTopCursor;
		}
	}

	public Cursor RightTopCursor
	{
		get
		{
			if (RightTopCursorAngle != RectAngle)
			{
				RightTopCursorAngle = RectAngle;
				_RightTopCursor?.Dispose();
				Bitmap rotateImage = ROIControlFrame.GetRotateImage(GetBiArrowImage(), (int)RectAngle - 45);
				_RightTopCursor = BitmapCursor.CreateBmpCursor(rotateImage);
			}
			return _RightTopCursor;
		}
	}

	public Cursor TopCursor
	{
		get
		{
			if (TopCursorAngle != RectAngle)
			{
				TopCursorAngle = RectAngle;
				_TopCursor?.Dispose();
				Bitmap rotateImage = ROIControlFrame.GetRotateImage(GetBiArrowImage(), (int)RectAngle + 90);
				_TopCursor = BitmapCursor.CreateBmpCursor(rotateImage);
			}
			return _TopCursor;
		}
	}

	public double AngleWidth => angleWidth * StrokeThickness;

	public double AngleHeight => angleHeight * StrokeThickness;

	public Thickness AngelMargin => new Thickness((0.0 - AngleWidth) / 2.0, 0.0 - AngleHeight, (0.0 - AngleWidth) / 2.0, 0.0);

	public Thickness BottomArrowMargin => new Thickness(0.0 - ArrowWidth, 0.0 - ArrowWidth, 0.0, 0.0 - ArrowWidth);

	public double RectWidth
	{
		get
		{
			return (double)GetValue(RectWidthProperty);
		}
		set
		{
			SetValue(RectWidthProperty, value);
		}
	}

	public double RectHeight
	{
		get
		{
			return (double)GetValue(RectHeightProperty);
		}
		set
		{
			SetValue(RectHeightProperty, value);
		}
	}

	public System.Windows.Point RectCenterPoint
	{
		get
		{
			return (System.Windows.Point)GetValue(RectCenterPointProperty);
		}
		set
		{
			SetValue(RectCenterPointProperty, value);
		}
	}

	public double RectAngle
	{
		get
		{
			return (double)GetValue(RectAngleProperty);
		}
		set
		{
			SetValue(RectAngleProperty, value);
		}
	}

	public Thickness MoveRotateMargin => new Thickness(4.0 * dwidth * NegativeStrokeThickness);

	public System.Windows.Point StartPoint
	{
		get
		{
			System.Windows.Point point = new System.Windows.Point(ContainerWidth / 2.0, ContainerHeight / 2.0);
			return new System.Windows.Point(point.X - 1.5 * ContainerWidth, point.Y);
		}
	}

	public System.Windows.Point EndPoint
	{
		get
		{
			System.Windows.Point point = new System.Windows.Point(ContainerWidth / 2.0, ContainerHeight / 2.0);
			return new System.Windows.Point(point.X + 1.5 * ContainerWidth, point.Y);
		}
	}

	public bool IsSeqRect { get; set; }

	static RectROI()
	{
		ContainerWidthProperty = DependencyProperty.Register("ContainerWidth", typeof(double), typeof(RectROI), new PropertyMetadata(0.0));
		ContainerHeightProperty = DependencyProperty.Register("ContainerHeight", typeof(double), typeof(RectROI), new PropertyMetadata(0.0));
		ContainerAngleProperty = DependencyProperty.Register("ContainerAngle", typeof(double), typeof(RectROI), new PropertyMetadata(0.0));
		RectWidthProperty = DependencyProperty.Register("RectWidth", typeof(double), typeof(RectROI), new PropertyMetadata(0.0, OnRectWidthChanged));
		RectHeightProperty = DependencyProperty.Register("RectHeight", typeof(double), typeof(RectROI), new PropertyMetadata(0.0, OnRectHeightChanged));
		RectCenterPointProperty = DependencyProperty.Register("RectCenterPoint", typeof(System.Windows.Point), typeof(RectROI), new PropertyMetadata(default(System.Windows.Point), OnRectCenterPointChanged));
		RectAngleProperty = DependencyProperty.Register("RectAngle", typeof(double), typeof(RectROI), new PropertyMetadata(0.0, OnRectAngleChanged));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(RectROI), new FrameworkPropertyMetadata(typeof(RectROI)));
	}

	~RectROI()
	{
		_LeftCursor?.Dispose();
		_TopCursor?.Dispose();
		_LeftTopCursor?.Dispose();
		_RightTopCursor?.Dispose();
	}

	public static void Draw(FrameworkElement parent, Type roiDataType)
	{
		ROIControlBase.BaseBeforeDraw(parent, roiDataType);
		ROISubstitute = new RectROISubstitute();
		ROISubstitute.SubstituteRect = new Rect(ROIControlBase.mouseOffset.X, ROIControlBase.mouseOffset.Y, 0.0, 0.0);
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
			ROISubstitute.SubstituteRect = new Rect(ROIControlBase.mouseOffset, position - ROIControlBase.mouseOffset);
		}
	}

	private static void Parent_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (ROISubstitute != null)
		{
			if (ROIControlBase.IsMoved)
			{
				Rect substituteRect = ROISubstitute.SubstituteRect;
				double controlToImageRadio = ROISubstitute.ControlToImageRadio;
				IRectROI obj = Activator.CreateInstance(ROIControlBase.drawRoiType) as IRectROI;
				obj.CenterPoint = new System.Windows.Point((substituteRect.X + substituteRect.Width / 2.0) / controlToImageRadio - 0.5, (substituteRect.Y + substituteRect.Height / 2.0) / controlToImageRadio - 0.5);
				obj.Width = substituteRect.Width / controlToImageRadio;
				obj.Height = substituteRect.Height / controlToImageRadio;
				ROIControlBase.CompleteDraw(obj);
			}
			FrameworkElement frameworkElement = sender as FrameworkElement;
			frameworkElement.MouseMove -= Parent_MouseMove;
			frameworkElement.MouseLeftButtonUp -= Parent_MouseLeftButtonUp;
			ROIControlBase.BaseFinishDraw(ROISubstitute, frameworkElement);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		move = Template.FindName("move", this) as Grid;
		move.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		rect1 = Template.FindName("rect1", this) as System.Windows.Shapes.Rectangle;
		rect1.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		rect2 = Template.FindName("rect2", this) as System.Windows.Shapes.Rectangle;
		rect2.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		rect3 = Template.FindName("rect3", this) as System.Windows.Shapes.Rectangle;
		rect3.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		rect4 = Template.FindName("rect4", this) as System.Windows.Shapes.Rectangle;
		rect4.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		left = Template.FindName("left", this) as System.Windows.Shapes.Rectangle;
		left.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		top = Template.FindName("top", this) as System.Windows.Shapes.Rectangle;
		top.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		right = Template.FindName("right", this) as System.Windows.Shapes.Rectangle;
		right.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		bottom = Template.FindName("bottom", this) as System.Windows.Shapes.Rectangle;
		bottom.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		topLeftRotate = Template.FindName("topLeftRotate", this) as RotateArea;
		topLeftRotate.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		topRightRotate = Template.FindName("topRightRotate", this) as RotateArea;
		topRightRotate.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		bottomLeftRotate = Template.FindName("bottomLeftRotate", this) as RotateArea;
		bottomLeftRotate.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		bottomRightRotate = Template.FindName("bottomRightRotate", this) as RotateArea;
		bottomRightRotate.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		line = Template.FindName("line", this) as Line;
		parent = this.GetParent<ImageViewItemsPage>();
	}

	public static Bitmap GetBiArrowImage()
	{
		if (image == null)
		{
			Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("VMBaseControls.Resources.鼠标双向箭头.png");
			image = (Bitmap)System.Drawing.Image.FromStream(manifestResourceStream);
			manifestResourceStream.Dispose();
		}
		return image;
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		string name = e.Property.Name;
		if (!(name == "ControlToImageRadio"))
		{
			if (name == "StrokeThickness")
			{
				OnPropertyChanged("MoveRotateMargin");
				OnPropertyChanged("AngleWidth");
				OnPropertyChanged("AngleHeight");
				OnPropertyChanged("AngelMargin");
				OnPropertyChanged("ArrowWidth");
				OnPropertyChanged("BottomArrowMargin");
			}
		}
		else
		{
			ChangeContainerWidth();
			ChangeContainerHeight();
			ChangeContainerPosition();
		}
	}

	private void Move_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		FrameworkElement frameworkElement = sender as FrameworkElement;
		clickPoint = e.GetPosition(parent);
		frameworkElement.CaptureMouse();
		frameworkElement.MouseMove += Move_MouseMove;
		frameworkElement.MouseLeftButtonUp += Move_MouseLeftButtonUp;
		if (frameworkElement.Name == "move" && DataContext is IAngleEnable { IsAngleEnable: not false })
		{
			frameworkElement.MouseWheel += userControl_MouseWheel;
		}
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
		rotateTransform.Angle = RectAngle;
		System.Windows.Point point = rotateTransform.Inverse.Transform(new System.Windows.Point(vector.X, vector.Y));
		Vector newOffSet = new Vector(point.X, point.Y);
		double rectWidth = RectWidth;
		double rectHeight = RectHeight;
		switch (obj.Name)
		{
		case "left":
		{
			rectWidth -= newOffSet.X;
			AdjustRect(position, rectWidth, rectHeight, ref newOffSet, isLeft: true, isTop: true);
			System.Windows.Point point4 = rotateTransform.Transform(new System.Windows.Point(newOffSet.X, 0.0));
			RectCenterPoint += new Vector(point4.X, point4.Y) / 2.0;
			break;
		}
		case "top":
		{
			rectHeight -= newOffSet.Y;
			AdjustRect(position, rectWidth, rectHeight, ref newOffSet, isLeft: false, isTop: true);
			System.Windows.Point point3 = rotateTransform.Transform(new System.Windows.Point(0.0, newOffSet.Y));
			RectCenterPoint += new Vector(point3.X, point3.Y) / 2.0;
			break;
		}
		case "right":
		{
			rectWidth += newOffSet.X;
			AdjustRect(position, rectWidth, rectHeight, ref newOffSet, isLeft: false, isTop: true);
			System.Windows.Point point2 = rotateTransform.Transform(new System.Windows.Point(newOffSet.X, 0.0));
			RectCenterPoint += new Vector(point2.X, point2.Y) / 2.0;
			break;
		}
		case "bottom":
		{
			rectHeight += newOffSet.Y;
			AdjustRect(position, rectWidth, rectHeight, ref newOffSet, isLeft: false, isTop: false);
			System.Windows.Point point5 = rotateTransform.Transform(new System.Windows.Point(0.0, newOffSet.Y));
			RectCenterPoint += new Vector(point5.X, point5.Y) / 2.0;
			break;
		}
		case "move":
			RectCenterPoint += vector;
			clickPoint = position;
			break;
		case "rect1":
		{
			rectWidth -= newOffSet.X;
			rectHeight -= newOffSet.Y;
			AdjustRect(position, rectWidth, rectHeight, ref newOffSet, isLeft: true, isTop: true);
			System.Windows.Point point9 = rotateTransform.Transform(new System.Windows.Point(newOffSet.X, newOffSet.Y));
			RectCenterPoint += new Vector(point9.X, point9.Y) / 2.0;
			break;
		}
		case "rect2":
		{
			rectWidth += newOffSet.X;
			rectHeight -= newOffSet.Y;
			AdjustRect(position, rectWidth, rectHeight, ref newOffSet, isLeft: false, isTop: true);
			System.Windows.Point point8 = rotateTransform.Transform(new System.Windows.Point(newOffSet.X, newOffSet.Y));
			RectCenterPoint += new Vector(point8.X, point8.Y) / 2.0;
			break;
		}
		case "rect3":
		{
			rectWidth += newOffSet.X;
			rectHeight += newOffSet.Y;
			AdjustRect(position, rectWidth, rectHeight, ref newOffSet, isLeft: false, isTop: false);
			System.Windows.Point point7 = rotateTransform.Transform(new System.Windows.Point(newOffSet.X, newOffSet.Y));
			RectCenterPoint += new Vector(point7.X, point7.Y) / 2.0;
			break;
		}
		case "rect4":
		{
			rectWidth -= newOffSet.X;
			rectHeight += newOffSet.Y;
			AdjustRect(position, rectWidth, rectHeight, ref newOffSet, isLeft: true, isTop: false);
			System.Windows.Point point6 = rotateTransform.Transform(new System.Windows.Point(newOffSet.X, newOffSet.Y));
			RectCenterPoint += new Vector(point6.X, point6.Y) / 2.0;
			break;
		}
		case "bottomRightRotate":
		case "bottomLeftRotate":
		case "topRightRotate":
		case "topLeftRotate":
		{
			Vector vector2 = new Vector(position.X / ControlToImageRadio - RectCenterPoint.X, position.Y / ControlToImageRadio - RectCenterPoint.Y);
			Vector vector3 = vector2 + vector;
			double num = Vector.AngleBetween(vector2, vector3);
			double num2 = RectAngle + num;
			if (num2 > 180.0)
			{
				num2 -= 360.0;
			}
			else if (num2 < -180.0)
			{
				num2 += 360.0;
			}
			RectAngle = num2;
			clickPoint = position;
			break;
		}
		}
	}

	private void AdjustRect(System.Windows.Point curPoint, double tempRectWidth, double tempRectHeight, ref Vector newOffSet, bool isLeft, bool isTop)
	{
		bool flag = false;
		if (tempRectWidth < 0.0)
		{
			newOffSet.X = (double)(isLeft ? 1 : (-1)) * RectWidth;
			RectWidth = 0.0;
			flag = true;
		}
		else
		{
			RectWidth = tempRectWidth;
		}
		if (tempRectHeight < 0.0)
		{
			newOffSet.Y = (double)(isTop ? 1 : (-1)) * RectHeight;
			RectHeight = 0.0;
			flag = true;
		}
		else
		{
			RectHeight = tempRectHeight;
		}
		if (flag)
		{
			System.Windows.Point point = rotateTransform.Transform(new System.Windows.Point(newOffSet.X, newOffSet.Y));
			Vector vector = new Vector(point.X, point.Y) * ControlToImageRadio;
			clickPoint += vector;
		}
		else
		{
			clickPoint = curPoint;
		}
	}

	private void Move_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		FrameworkElement frameworkElement = sender as FrameworkElement;
		frameworkElement.MouseMove -= Move_MouseMove;
		frameworkElement.MouseLeftButtonUp -= Move_MouseLeftButtonUp;
		frameworkElement.ReleaseMouseCapture();
		if (frameworkElement.Name == "move")
		{
			frameworkElement.MouseWheel -= userControl_MouseWheel;
		}
		DataChangedCommand?.Execute(DataContext);
	}

	private void ChangeContainerWidth()
	{
		ContainerWidth = RectWidth * ControlToImageRadio;
	}

	private void ChangeContainerHeight()
	{
		ContainerHeight = RectHeight * ControlToImageRadio;
	}

	private void ChangeContainerPosition()
	{
		double x = (RectCenterPoint.X - RectWidth / 2.0 + 0.5) * ControlToImageRadio;
		double y = (RectCenterPoint.Y - RectHeight / 2.0 + 0.5) * ControlToImageRadio;
		ContainerPosition = new System.Windows.Point(x, y);
		SetCenterLinePosition();
	}

	private void SetCenterLinePosition()
	{
		OnPropertyChanged("StartPoint");
		OnPropertyChanged("EndPoint");
	}

	private void userControl_MouseWheel(object sender, MouseWheelEventArgs e)
	{
		double num = Math.Round((double)e.Delta / 120.0, MidpointRounding.AwayFromZero) * 0.5;
		double num2 = RectAngle + num;
		if (num2 < -180.0)
		{
			RectAngle = 360.0 + num2;
		}
		else if (num2 > 180.0)
		{
			RectAngle = num2 - 360.0;
		}
		else
		{
			RectAngle = num2;
		}
		e.Handled = true;
	}

	private static void OnRectWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RectROI obj = d as RectROI;
		obj.ChangeContainerWidth();
		obj.ChangeContainerPosition();
	}

	private static void OnRectHeightChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RectROI obj = d as RectROI;
		obj.ChangeContainerHeight();
		obj.ChangeContainerPosition();
	}

	private static void OnRectCenterPointChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as RectROI).ChangeContainerPosition();
	}

	private static void OnRectAngleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RectROI obj = d as RectROI;
		double containerAngle = (double)e.NewValue;
		obj.ContainerAngle = containerAngle;
		obj.OnPropertyChanged("LeftCursor");
		obj.OnPropertyChanged("RightTopCursor");
		obj.OnPropertyChanged("LeftTopCursor");
		obj.OnPropertyChanged("TopCursor");
	}
}
