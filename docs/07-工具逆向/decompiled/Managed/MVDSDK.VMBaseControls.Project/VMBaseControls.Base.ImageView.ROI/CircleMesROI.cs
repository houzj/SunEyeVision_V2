using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using Apps.UIHelper.Extern;
using VMControls.RenderInterface;

namespace VMBaseControls.Base.ImageView.ROI;

[ROIDisplayForInterfaceType(typeof(ICircleMesROI))]
public class CircleMesROI : ROIControlBase
{
	private static CircleROISubstitute ROISubstitute;

	public static readonly DependencyProperty ContainerWidthProperty;

	public static readonly DependencyProperty ContainerHeightProperty;

	public static readonly DependencyProperty CircleRadiusProperty;

	public static readonly DependencyProperty CircleCenterPointProperty;

	private Grid move;

	private Rectangle SizeRect;

	private Point clickPoint;

	private ImageViewItemsPage parent;

	private double curRadius;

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

	static CircleMesROI()
	{
		ContainerWidthProperty = DependencyProperty.Register("ContainerWidth", typeof(double), typeof(CircleMesROI), new PropertyMetadata(0.0));
		ContainerHeightProperty = DependencyProperty.Register("ContainerHeight", typeof(double), typeof(CircleMesROI), new PropertyMetadata(0.0));
		CircleRadiusProperty = DependencyProperty.Register("CircleRadius", typeof(double), typeof(CircleMesROI), new PropertyMetadata(0.0, OnCircleRadiusChanged));
		CircleCenterPointProperty = DependencyProperty.Register("CircleCenterPoint", typeof(Point), typeof(CircleMesROI), new PropertyMetadata(default(Point), OnCircleCenterPointChanged));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(CircleMesROI), new FrameworkPropertyMetadata(typeof(CircleMesROI)));
	}

	~CircleMesROI()
	{
	}

	public static void Draw(FrameworkElement parent, Type roiDataType)
	{
		ROIControlBase.BaseBeforeDraw(parent, roiDataType);
		ROISubstitute = new CircleROISubstitute();
		ROISubstitute.CenterPoint = ROIControlBase.mouseOffset;
		ROIControlBase.BaseAfterDraw(ROISubstitute, parent);
		parent.MouseMove += Parent_MouseMove;
		parent.MouseLeftButtonUp += Parent_MouseLeftButtonUp;
	}

	private static void Parent_MouseMove(object sender, MouseEventArgs e)
	{
		if (ROISubstitute != null && e.LeftButton == MouseButtonState.Pressed)
		{
			Point position = e.GetPosition(sender as IInputElement);
			ROISubstitute.Radius = (position - ROIControlBase.mouseOffset).Length;
			if (!ROIControlBase.IsMoved)
			{
				ROIControlBase.IsMoved = true;
			}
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
				ICircleMesROI obj = Activator.CreateInstance(ROIControlBase.drawRoiType) as ICircleMesROI;
				obj.CenterPoint = new Point(centerPoint.X / controlToImageRadio - 0.5, centerPoint.Y / controlToImageRadio - 0.5);
				obj.Radius = radius / controlToImageRadio;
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
		CircleMesROI obj = d as CircleMesROI;
		obj.ChangeContainerSize();
		obj.ChangeContainerPosition();
	}

	private static void OnCircleCenterPointChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as CircleMesROI).ChangeContainerPosition();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		move = Template.FindName("move", this) as Grid;
		move.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		SizeRect = Template.FindName("SizeRect", this) as Rectangle;
		SizeRect.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		parent = this.GetParent<ImageViewItemsPage>();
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
		Point position = e.GetPosition(parent);
		Vector vector = (position - clickPoint) / ControlToImageRadio;
		bool flag = false;
		if (position.X / ControlToImageRadio < CircleCenterPoint.X)
		{
			flag = true;
		}
		string name = obj.Name;
		if (!(name == "move"))
		{
			if (name == "SizeRect")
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
			}
		}
		else
		{
			CircleCenterPoint += vector;
			clickPoint = position;
		}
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
			_ = name == "StrokeThickness";
			return;
		}
		ChangeContainerSize();
		ChangeContainerPosition();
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
		ContainerPosition = new Point(x, y);
	}
}
