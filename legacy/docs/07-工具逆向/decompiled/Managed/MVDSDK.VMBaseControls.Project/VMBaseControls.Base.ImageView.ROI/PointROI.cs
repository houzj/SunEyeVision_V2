using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Apps.UIHelper.Extern;
using VMControls.RenderInterface;

namespace VMBaseControls.Base.ImageView.ROI;

[ROIDisplayForInterfaceType(typeof(IPointROI))]
public class PointROI : ROIControlBase
{
	public static readonly DependencyProperty ContainerWidthProperty;

	public static readonly DependencyProperty ContainerHeightProperty;

	public static readonly DependencyProperty CenterPointProperty;

	private Canvas move;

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

	public Point CenterPoint
	{
		get
		{
			return (Point)GetValue(CenterPointProperty);
		}
		set
		{
			SetValue(CenterPointProperty, value);
		}
	}

	public Point Center => GetControlPoint(CenterPoint);

	static PointROI()
	{
		ContainerWidthProperty = DependencyProperty.Register("ContainerWidth", typeof(double), typeof(PointROI), new PropertyMetadata(0.0));
		ContainerHeightProperty = DependencyProperty.Register("ContainerHeight", typeof(double), typeof(PointROI), new PropertyMetadata(0.0));
		CenterPointProperty = DependencyProperty.Register("CenterPoint", typeof(Point), typeof(PointROI), new PropertyMetadata(new Point(0.0, 0.0), OnCenterPointChanged));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(PointROI), new FrameworkPropertyMetadata(typeof(PointROI)));
	}

	public PointROI()
	{
		Loaded += PointROI_Loaded;
	}

	private void PointROI_Loaded(object sender, RoutedEventArgs e)
	{
		ChangeContainerSize();
	}

	~PointROI()
	{
	}

	public static void Draw(FrameworkElement parent, Type roiDataType)
	{
		ROIControlBase.BaseBeforeDraw(parent, roiDataType);
		double controlToImageRadio = ROIControlBase.rOIItemsPage.ControlToImageRadio;
		IPointROI pointROI = Activator.CreateInstance(ROIControlBase.drawRoiType) as IPointROI;
		pointROI.CenterPoint = new Point(ROIControlBase.mouseOffset.X / controlToImageRadio - 0.5, ROIControlBase.mouseOffset.Y / controlToImageRadio - 0.5);
		ROIControlBase.rOIItemsPage.CompleteDrawSubstitute(pointROI);
	}

	private static void OnCenterPointChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		move = Template.FindName("move", this) as Canvas;
		move.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		parent = this.GetParent<ImageViewItemsPage>();
	}

	private void Move_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		FrameworkElement obj = sender as FrameworkElement;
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
			string name = obj.Name;
			if (name == "move")
			{
				CenterPoint = GetImagePoint(position);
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
		switch (e.Property.Name)
		{
		case "CenterPoint":
			ChangeContainerPosition();
			break;
		case "StrokeThickness":
			ChangeContainerSize();
			break;
		case "ControlToImageRadio":
			break;
		}
	}

	private void ChangeContainerSize()
	{
		ContainerWidth = HotStrokeThickness * 16.0;
		ContainerHeight = ContainerWidth;
		ChangeContainerPosition();
	}

	private void ChangeContainerPosition()
	{
		double x = Center.X - ContainerWidth / 2.0;
		double y = Center.Y - ContainerHeight / 2.0;
		ContainerPosition = new Point(x, y);
	}
}
