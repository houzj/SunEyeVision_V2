using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Apps.Localization;
using Apps.UIHelper.Extern;
using VM.Controls;
using VMControls.RenderInterface;

namespace VMBaseControls.Base.ImageView.ROI;

[ROIDisplayForInterfaceType(typeof(IPolygonROI))]
public class PolygonROI : ROIControlBase
{
	private static PolygonROISubstitute ROISubstitute;

	private static int PolygonPointCount;

	[CompilerGenerated]
	private static int MaxPolygonPointNum__BackingField;

	private static bool isDrawFinished;

	private static bool isDrawOnePoint;

	public static readonly DependencyProperty ContainerWidthProperty;

	public static readonly DependencyProperty ContainerHeightProperty;

	public static readonly DependencyProperty PolygonPointsProperty;

	public static readonly DependencyProperty PointsProperty;

	private Grid move;

	private Polygon mPolygon;

	private Point clickPoint;

	private ImageViewItemsPage parent;

	private MoveAreaPage Rects;

	public static int MaxPolygonPointNum
	{
		[CompilerGenerated]
		get
		{
			return MaxPolygonPointNum__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MaxPolygonPointNum__BackingField = value;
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

	public ObservableCollection<Point> PolygonPoints
	{
		get
		{
			return (ObservableCollection<Point>)GetValue(PolygonPointsProperty);
		}
		set
		{
			SetValue(PolygonPointsProperty, value);
		}
	}

	public PointCollection Points
	{
		get
		{
			return (PointCollection)GetValue(PointsProperty);
		}
		set
		{
			SetValue(PointsProperty, value);
		}
	}

	public new double NegativeStrokeThickness => -1.0 * HotStrokeThickness;

	public new Thickness MoveRectMargin => new Thickness(dwidth * NegativeStrokeThickness);

	static PolygonROI()
	{
		MaxPolygonPointNum__BackingField = 32;
		ContainerWidthProperty = DependencyProperty.Register("ContainerWidth", typeof(double), typeof(PolygonROI), new PropertyMetadata(0.0));
		ContainerHeightProperty = DependencyProperty.Register("ContainerHeight", typeof(double), typeof(PolygonROI), new PropertyMetadata(0.0));
		PolygonPointsProperty = DependencyProperty.Register("PolygonPoints", typeof(ObservableCollection<Point>), typeof(PolygonROI), new PropertyMetadata(null, OnPolygonPointsChanged));
		PointsProperty = DependencyProperty.Register("Points", typeof(PointCollection), typeof(PolygonROI), new PropertyMetadata(null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(PolygonROI), new FrameworkPropertyMetadata(typeof(PolygonROI)));
	}

	~PolygonROI()
	{
	}

	public static void Draw(FrameworkElement parent, Type roiDataType)
	{
		isDrawFinished = false;
		isDrawOnePoint = false;
		PolygonPointCount = 0;
		ROIControlBase.BaseBeforeDraw(parent, roiDataType);
		ROISubstitute = new PolygonROISubstitute();
		ROISubstitute.Points = new PointCollection();
		ROISubstitute.Points.Add(ROIControlBase.mouseOffset);
		ROISubstitute.Points.Add(ROIControlBase.mouseOffset);
		PolygonPointCount = 2;
		ROIControlBase.BaseAfterDraw(ROISubstitute, parent);
		parent.MouseMove += Parent_MouseMove;
		parent.MouseLeftButtonUp += Parent_MouseLeftButtonUp;
		parent.MouseLeftButtonDown += Parent_MouseLeftButtonDown;
		parent.MouseRightButtonUp += Parent_MouseRightButtonUp;
	}

	private static void Parent_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (PolygonPointCount > 0)
		{
			PolygonPointCount--;
			if (PolygonPointCount > 0)
			{
				ROISubstitute.Points.RemoveAt(PolygonPointCount - 1);
			}
			e.Handled = true;
		}
	}

	private static void Parent_MouseMove(object sender, MouseEventArgs e)
	{
		if (ROISubstitute != null && PolygonPointCount > 0)
		{
			Point position = e.GetPosition(sender as IInputElement);
			ROISubstitute.Points[PolygonPointCount - 1] = position;
		}
	}

	private static void Parent_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (ROISubstitute == null)
		{
			return;
		}
		if (e.ClickCount == 1)
		{
			if (PolygonPointCount + 1 > MaxPolygonPointNum)
			{
				HikMessageBox.Show(AppLocalizationService.GetLang("多边形点数不超过") + " " + MaxPolygonPointNum, MessageIcons.Warning);
				ROIControlBase.rOIItemsPage.CaptureMouse();
				PolygonPointCount--;
				ROISubstitute.Points.RemoveAt(ROISubstitute.Points.Count - 2);
				return;
			}
			isDrawOnePoint = true;
			if (PolygonPointCount == 0)
			{
				Point position = e.GetPosition(sender as IInputElement);
				ROISubstitute.Points = new PointCollection();
				ROISubstitute.Points.Add(position);
				PolygonPointCount++;
			}
			ROISubstitute.Points.Add(ROISubstitute.Points.Last());
			PolygonPointCount++;
		}
		else if (isDrawOnePoint && PolygonPointCount > 3)
		{
			isDrawOnePoint = false;
			isDrawFinished = true;
			ROISubstitute.Points.RemoveAt(ROISubstitute.Points.Count - 1);
			PolygonPointCount--;
		}
	}

	private static void Parent_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (ROISubstitute == null || !isDrawFinished)
		{
			return;
		}
		PointCollection points = ROISubstitute.Points;
		double radio = ROISubstitute.ControlToImageRadio;
		IPolygonROI polygonROI = Activator.CreateInstance(ROIControlBase.drawRoiType) as IPolygonROI;
		if (polygonROI.PolygonPoints == null)
		{
			ObservableCollection<Point> observableCollection = new ObservableCollection<Point>();
			foreach (Point item in points)
			{
				observableCollection.Add(new Point(item.X, item.Y));
			}
			polygonROI.PolygonPoints = observableCollection;
		}
		else
		{
			polygonROI.PolygonPoints.Clear();
			foreach (Point item2 in points.Select((Point p) => new Point(p.X / radio - 0.5, p.Y / radio - 0.5)))
			{
				polygonROI.PolygonPoints.Add(new Point(item2.X, item2.Y));
			}
		}
		FrameworkElement frameworkElement = sender as FrameworkElement;
		frameworkElement.MouseMove -= Parent_MouseMove;
		frameworkElement.MouseLeftButtonUp -= Parent_MouseLeftButtonUp;
		frameworkElement.MouseLeftButtonDown -= Parent_MouseLeftButtonDown;
		frameworkElement.MouseRightButtonUp -= Parent_MouseRightButtonUp;
		ROIControlBase.BaseFinishDraw(ROISubstitute, frameworkElement, polygonROI);
		ROISubstitute = null;
	}

	private static void OnPolygonPointsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PolygonROI polygonROI = d as PolygonROI;
		if (e.OldValue != null)
		{
			CollectionChangedEventManager.RemoveHandler(e.OldValue as INotifyCollectionChanged, polygonROI.PolygonPoints_CollectionChanged);
		}
		if (e.NewValue is ObservableCollection<Point> observableCollection)
		{
			if (observableCollection.Count < 3)
			{
				throw new ArgumentException("PolygonPoints Invalid");
			}
			polygonROI.ChangeContainerSize();
			polygonROI.ChangeContainerPosition();
			polygonROI.Points = new PointCollection(observableCollection);
			CollectionChangedEventManager.AddHandler(observableCollection, polygonROI.PolygonPoints_CollectionChanged);
		}
	}

	private void PolygonPoints_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		ChangeContainerSize();
		ChangeContainerPosition();
		NotifyCollectionChangedAction action = e.Action;
		if (action != NotifyCollectionChangedAction.Replace)
		{
			return;
		}
		for (int i = 0; i < e.NewItems.Count; i++)
		{
			int num = Points.Select((Point p) => p.GetHashCode()).ToList().IndexOf(e.OldItems[i].GetHashCode());
			if (num >= 0)
			{
				Points[num] = (Point)e.NewItems[i];
			}
		}
		Rects?.CalculateSize();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		move = Template.FindName("move", this) as Grid;
		move.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		Rects = Template.FindName("Rects", this) as MoveAreaPage;
		Rects.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		mPolygon = Template.FindName("mPolygon", this) as Polygon;
		mPolygon.MouseLeftButtonDown += Move_MouseLeftButtonDown;
		parent = this.GetParent<ImageViewItemsPage>();
	}

	private void Move_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		FrameworkElement obj = sender as FrameworkElement;
		clickPoint = e.GetPosition(parent);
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
		Vector offSet = (position - clickPoint) / ControlToImageRadio;
		string name = obj.Name;
		if (!(name == "mPolygon"))
		{
			if (name == "Rects")
			{
				int selectedIndex = Rects.SelectedIndex;
				ChangePoint(selectedIndex, offSet);
				clickPoint = position;
			}
			return;
		}
		for (int i = 0; i < PolygonPoints.Count; i++)
		{
			ChangePoint(i, offSet);
		}
		ChangeContainerPosition();
		mPolygon.InvalidateMeasure();
		mPolygon.InvalidateVisual();
		for (int j = 0; j < PolygonPoints.Count; j++)
		{
			Points[j] = PolygonPoints[j];
		}
		Rects.InvalidateMeasure();
		clickPoint = position;
	}

	private void ChangePoint(int index, Vector offSet)
	{
		double x = PolygonPoints[index].X + offSet.X;
		double y = PolygonPoints[index].Y + offSet.Y;
		PolygonPoints[index] = new Point(x, y);
	}

	private void ChangePosition(int index)
	{
		double x = PolygonPoints[index].X;
		double y = PolygonPoints[index].Y;
		mPolygon.Points[index] = new Point(x, y);
		ChangeContainerSize();
		ChangeContainerPosition();
		mPolygon.InvalidateMeasure();
		mPolygon.InvalidateVisual();
		Rects.InvalidateMeasure();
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
				OnPropertyChanged("MoveRectMargin");
				OnPropertyChanged("NegativeStrokeThickness");
			}
		}
		else
		{
			ChangeContainerSize();
			ChangeContainerPosition();
		}
	}

	private void ChangeContainerSize()
	{
		if (PolygonPoints == null)
		{
			ContainerWidth = 0.0;
			ContainerHeight = 0.0;
			return;
		}
		double num = PolygonPoints.Min((Point p) => p.X);
		double num2 = PolygonPoints.Max((Point p) => p.X);
		double num3 = PolygonPoints.Min((Point p) => p.Y);
		double num4 = PolygonPoints.Max((Point p) => p.Y);
		ContainerWidth = (num2 - num) * ControlToImageRadio;
		ContainerHeight = (num4 - num3) * ControlToImageRadio;
	}

	private void ChangeContainerPosition()
	{
		if (PolygonPoints == null)
		{
			ContainerPosition = default;
			return;
		}
		double x = (PolygonPoints.Min((Point p) => p.X) + 0.5) * ControlToImageRadio;
		double y = (PolygonPoints.Min((Point p) => p.Y) + 0.5) * ControlToImageRadio;
		ContainerPosition = new Point(x, y);
	}
}
