using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors.BrushEditor;

public class NormalizedPanel : Panel
{
	public static readonly DependencyProperty XProperty = DependencyProperty.RegisterAttached("X", typeof(double), typeof(NormalizedPanel), new PropertyMetadata(OnPositioningChanged));

	public static readonly DependencyProperty YProperty = DependencyProperty.RegisterAttached("Y", typeof(double), typeof(NormalizedPanel), new PropertyMetadata(OnPositioningChanged));

	public static double GetX(DependencyObject obj)
	{
		return (double)obj.GetValue(XProperty);
	}

	public static void SetX(DependencyObject obj, double value)
	{
		obj.SetValue(XProperty, value);
	}

	public static double GetY(DependencyObject obj)
	{
		return (double)obj.GetValue(YProperty);
	}

	public static void SetY(DependencyObject obj, double value)
	{
		obj.SetValue(YProperty, value);
	}

	private static void OnPositioningChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (VisualTreeHelper.GetParent(d) is NormalizedPanel normalizedPanel)
		{
			normalizedPanel.InvalidateArrange();
		}
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		foreach (UIElement child in Children)
		{
			child.Measure(availableSize);
		}
		return default;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		foreach (UIElement child in Children)
		{
			Rect finalRect = new Rect(child.DesiredSize);
			finalRect.X = GetX(child) * finalSize.Width - child.DesiredSize.Width / 2.0;
			finalRect.Y = GetY(child) * finalSize.Height - child.DesiredSize.Height / 2.0;
			child.Arrange(finalRect);
		}
		return finalSize;
	}
}
