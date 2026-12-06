using System.Windows;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Adorners;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// Description of MultiPointThumb.
/// </summary>
public class PointThumb : DesignerThumb
{
	private class PointPlacementSupport : AdornerPlacement
	{
		public Point p;

		public PointPlacementSupport(Point point)
		{
			p = point;
		}

		public override void Arrange(AdornerPanel panel, UIElement adorner, Size adornedElementSize)
		{
			adorner.Arrange(new Rect(p.X, p.Y, adornedElementSize.Width, adornedElementSize.Height));
		}
	}

	public static readonly DependencyProperty InnerRenderTransformProperty;

	public static readonly DependencyProperty IsEllipseProperty;

	public static readonly DependencyProperty PointProperty;

	public static readonly DependencyProperty RelativeToPointProperty;

	public Transform InnerRenderTransform
	{
		get
		{
			return (Transform)GetValue(InnerRenderTransformProperty);
		}
		set
		{
			SetValue(InnerRenderTransformProperty, value);
		}
	}

	public bool IsEllipse
	{
		get
		{
			return (bool)GetValue(IsEllipseProperty);
		}
		set
		{
			SetValue(IsEllipseProperty, value);
		}
	}

	public Point Point
	{
		get
		{
			return (Point)GetValue(PointProperty);
		}
		set
		{
			SetValue(PointProperty, value);
		}
	}

	public Point? RelativeToPoint
	{
		get
		{
			return (Point?)GetValue(RelativeToPointProperty);
		}
		set
		{
			SetValue(RelativeToPointProperty, value);
		}
	}

	public AdornerPlacement AdornerPlacement { get; private set; }

	private static void OnPointChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PointThumb pointThumb = (PointThumb)d;
		((PointPlacementSupport)pointThumb.AdornerPlacement).p = (Point)e.NewValue;
		pointThumb.GetBindingExpression(RelativeToPointProperty)?.UpdateTarget();
		((PointThumb)d).ReDraw();
	}

	static PointThumb()
	{
		InnerRenderTransformProperty = DependencyProperty.Register("InnerRenderTransform", typeof(Transform), typeof(PointThumb), new PropertyMetadata(null));
		IsEllipseProperty = DependencyProperty.Register("IsEllipse", typeof(bool), typeof(PointThumb), new PropertyMetadata(false));
		PointProperty = DependencyProperty.Register("Point", typeof(Point), typeof(PointThumb), new PropertyMetadata(OnPointChanged));
		RelativeToPointProperty = DependencyProperty.Register("RelativeToPoint", typeof(Point?), typeof(PointThumb), new PropertyMetadata(null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(PointThumb), new FrameworkPropertyMetadata(typeof(PointThumb)));
	}

	public PointThumb(Point point)
	{
		AdornerPlacement = new PointPlacementSupport(point);
		Point = point;
	}

	public PointThumb()
	{
		AdornerPlacement = new PointPlacementSupport(Point);
	}
}
