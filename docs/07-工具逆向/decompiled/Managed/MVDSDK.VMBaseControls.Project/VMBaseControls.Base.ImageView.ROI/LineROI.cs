using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using Apps.UIHelper.Extern;
using VMControls.RenderInterface;

namespace VMBaseControls.Base.ImageView.ROI;

[ROIDisplayForInterfaceType(typeof(ILineROI))]
public class LineROI : ROIControlBase
{
	private static LineROISubstitute ROISubstitute;

	public static readonly DependencyProperty ContainerWidthProperty;

	public static readonly DependencyProperty ContainerHeightProperty;

	public static readonly DependencyProperty StartPointProperty;

	public static readonly DependencyProperty EndPointProperty;

	private Canvas move;

	private Arrow line;

	private Ellipse startPoint;

	private Ellipse endPoint;

	private Point clickPoint;

	private Point curStartPoint;

	private Point curEndPoint;

	private ImageViewItemsPage parent;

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

	public Point Start => GetControlPoint(StartPoint);

	public Point End => GetControlPoint(EndPoint);

	static LineROI()
	{
		ContainerWidthProperty = DependencyProperty.Register("ContainerWidth", typeof(double), typeof(LineROI), new PropertyMetadata(0.0));
		ContainerHeightProperty = DependencyProperty.Register("ContainerHeight", typeof(double), typeof(LineROI), new PropertyMetadata(0.0));
		StartPointProperty = DependencyProperty.Register("StartPoint", typeof(Point), typeof(LineROI), new PropertyMetadata(new Point(0.0, 0.0), OnStartPointChanged));
		EndPointProperty = DependencyProperty.Register("EndPoint", typeof(Point), typeof(LineROI), new PropertyMetadata(new Point(0.0, 0.0), OnEndPointChanged));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(LineROI), new FrameworkPropertyMetadata(typeof(LineROI)));
	}

	~LineROI()
	{
	}

	public static void Draw(FrameworkElement parent, Type roiDataType)
	{
		ROIControlBase.BaseBeforeDraw(parent, roiDataType);
		ROISubstitute = new LineROISubstitute();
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
			Point position = e.GetPosition(sender as IInputElement);
			ROISubstitute.EndPoint = position;
		}
	}

	private static void Parent_MouseDown(object sender, MouseButtonEventArgs e)
	{
		if (ROISubstitute != null)
		{
			if (ROIControlBase.IsMoved)
			{
				Point point = ROISubstitute.StartPoint;
				Point point2 = ROISubstitute.EndPoint;
				double controlToImageRadio = ROISubstitute.ControlToImageRadio;
				ILineROI obj = Activator.CreateInstance(ROIControlBase.drawRoiType) as ILineROI;
				obj.StartPoint = new Point(point.X / controlToImageRadio - 0.5, point.Y / controlToImageRadio - 0.5);
				obj.EndPoint = new Point(point2.X / controlToImageRadio - 0.5, point2.Y / controlToImageRadio - 0.5);
				ROIControlBase.CompleteDraw(obj);
			}
			FrameworkElement frameworkElement = sender as FrameworkElement;
			frameworkElement.MouseMove -= Parent_MouseMove;
			frameworkElement.MouseDown -= Parent_MouseDown;
			ROIControlBase.BaseFinishDraw(ROISubstitute, frameworkElement);
		}
	}

	private static void OnStartPointChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as LineROI).OnPropertyChanged("Start");
	}

	private static void OnEndPointChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as LineROI).OnPropertyChanged("End");
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		move = Template.FindName("move", this) as Canvas;
		move.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		line = Template.FindName("line", this) as Arrow;
		startPoint = Template.FindName("startPoint", this) as Ellipse;
		startPoint.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		endPoint = Template.FindName("endPoint", this) as Ellipse;
		endPoint.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		parent = this.GetParent<ImageViewItemsPage>();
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
			Point position = e.GetPosition(parent);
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
				StartPoint = new Point(x, y);
				EndPoint = new Point(x2, y2);
				break;
			}
			case "startPoint":
				StartPoint = GetImagePoint(position);
				break;
			case "endPoint":
				EndPoint = GetImagePoint(position);
				break;
			}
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
		OnPropertyChanged("Start");
		OnPropertyChanged("End");
	}
}
