using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using VMBaseControls.Base.ImageView.Shape;
using VMControls.RenderInterface;

namespace VMBaseControls.Base.ImageView;

internal class ShapeItemsPage : ImageViewItemsPage
{
	public static readonly DependencyProperty ImageSourceWidthProperty;

	public static readonly DependencyProperty ImageSourceHeightProperty;

	private Canvas maincanvas;

	public int ImageSourceWidth
	{
		get
		{
			return (int)GetValue(ImageSourceWidthProperty);
		}
		set
		{
			SetValue(ImageSourceWidthProperty, value);
		}
	}

	public int ImageSourceHeight
	{
		get
		{
			return (int)GetValue(ImageSourceHeightProperty);
		}
		set
		{
			SetValue(ImageSourceHeightProperty, value);
		}
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		string name = e.Property.Name;
		if (name == "ItemsSource")
		{
			OnItemsSourceChanged(e);
		}
	}

	private void OnItemsSourceChanged(DependencyPropertyChangedEventArgs e)
	{
		ClearShapes();
		if (e.OldValue is ObservableCollection<object> observableCollection)
		{
			observableCollection.CollectionChanged -= ShapeListCollectionChanged;
		}
		if (e.NewValue is ObservableCollection<object> observableCollection2)
		{
			observableCollection2.CollectionChanged -= ShapeListCollectionChanged;
			observableCollection2.CollectionChanged += ShapeListCollectionChanged;
		}
	}

	private void ShapeListCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			if (maincanvas == null)
			{
				return;
			}
			{
				foreach (object newItem in e.NewItems)
				{
					AddShape(newItem);
				}
				return;
			}
		}
		if (e.Action == NotifyCollectionChangedAction.Reset)
		{
			ClearShapes();
		}
	}

	private void AddShape(object data)
	{
		FrameworkElement frameworkElement = null;
		if (data is IRectangle rect)
		{
			frameworkElement = RectShape.GetRectGeometry(rect, ImageSourceWidth, ImageSourceHeight, ControlToImageRadio, ThicknessScale);
		}
		else if (data is IAnnularSector annular)
		{
			frameworkElement = AnnularSectorShape.GetSegmentData(annular, ImageSourceWidth, ImageSourceHeight, ControlToImageRadio, ThicknessScale);
		}
		else if (data is IArrowPath arrowPath)
		{
			frameworkElement = ArrowPathShape.GetSegmentData(arrowPath, ImageSourceWidth, ImageSourceHeight, ControlToImageRadio, ThicknessScale);
		}
		else if (data is ICircle circle)
		{
			frameworkElement = CircelShape.GetCircleGeometry(circle, ImageSourceWidth, ImageSourceHeight, ControlToImageRadio, ThicknessScale);
		}
		else if (data is ICoordinateShape coordinate)
		{
			frameworkElement = CoordinateShape.GetCoordinate(coordinate, ImageSourceWidth, ImageSourceHeight, ControlToImageRadio, ThicknessScale);
		}
		else if (data is ICross)
		{
			frameworkElement = new CrossShape();
			frameworkElement.DataContext = data;
		}
		else if (data is IAngleShape)
		{
			frameworkElement = new LineAngleShape();
			frameworkElement.DataContext = data;
		}
		else if (data is ILine line)
		{
			frameworkElement = LineShape.GetLineGeometry(line, ImageSourceWidth, ImageSourceHeight, ControlToImageRadio, ThicknessScale);
		}
		else if (data is IMultiPoint)
		{
			frameworkElement = new MultiPointShape();
			frameworkElement.DataContext = data;
		}
		else if (data is IPoint point)
		{
			frameworkElement = PointShape.GetPointGeometry(point, ImageSourceWidth, ImageSourceHeight, ControlToImageRadio, ThicknessScale);
		}
		else if (data is IPolygon polygon)
		{
			frameworkElement = PolygonShape.GetPolygonShape(polygon, ImageSourceWidth, ImageSourceHeight, ControlToImageRadio, ThicknessScale);
		}
		else if (data is IMultiText multiText)
		{
			TextShape.AddMultiText(multiText, ImageSourceWidth, ImageSourceHeight, ControlToImageRadio, maincanvas);
			return;
		}
		if (frameworkElement != null)
		{
			maincanvas.Children.Add(frameworkElement);
		}
	}

	private void ClearShapes()
	{
		maincanvas?.Children.Clear();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		maincanvas = Template.FindName("maincanvas", this) as Canvas;
	}

	static ShapeItemsPage()
	{
		ImageSourceWidthProperty = DependencyProperty.Register("ImageSourceWidth", typeof(int), typeof(ShapeItemsPage), new PropertyMetadata(0));
		ImageSourceHeightProperty = DependencyProperty.Register("ImageSourceHeight", typeof(int), typeof(ShapeItemsPage), new PropertyMetadata(0));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ShapeItemsPage), new FrameworkPropertyMetadata(typeof(ShapeItemsPage)));
	}
}
