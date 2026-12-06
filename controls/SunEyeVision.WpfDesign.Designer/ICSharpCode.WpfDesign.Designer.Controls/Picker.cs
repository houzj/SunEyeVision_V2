using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace ICSharpCode.WpfDesign.Designer.Controls;

public class Picker : Grid
{
	public static readonly DependencyProperty MarkerProperty = DependencyProperty.Register("Marker", typeof(UIElement), typeof(Picker));

	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(double), typeof(Picker), new FrameworkPropertyMetadata(SharedInstances.BoxedDouble0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

	public static readonly DependencyProperty ValueOffsetProperty = DependencyProperty.Register("ValueOffset", typeof(double), typeof(Picker));

	public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(Picker));

	public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register("Minimum", typeof(double), typeof(Picker));

	public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register("Maximum", typeof(double), typeof(Picker), new FrameworkPropertyMetadata(100.0));

	private bool isMouseDown;

	public UIElement Marker
	{
		get
		{
			return (UIElement)GetValue(MarkerProperty);
		}
		set
		{
			SetValue(MarkerProperty, value);
		}
	}

	public double Value
	{
		get
		{
			return (double)GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	public double ValueOffset
	{
		get
		{
			return (double)GetValue(ValueOffsetProperty);
		}
		set
		{
			SetValue(ValueOffsetProperty, value);
		}
	}

	public Orientation Orientation
	{
		get
		{
			return (Orientation)GetValue(OrientationProperty);
		}
		set
		{
			SetValue(OrientationProperty, value);
		}
	}

	public double Minimum
	{
		get
		{
			return (double)GetValue(MinimumProperty);
		}
		set
		{
			SetValue(MinimumProperty, value);
		}
	}

	public double Maximum
	{
		get
		{
			return (double)GetValue(MaximumProperty);
		}
		set
		{
			SetValue(MaximumProperty, value);
		}
	}

	public Picker()
	{
		SizeChanged += delegate
		{
			UpdateValueOffset();
		};
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (e.Property == MarkerProperty)
		{
			TranslateTransform translateTransform = Marker.RenderTransform as TranslateTransform;
			if (translateTransform == null)
			{
				translateTransform = new TranslateTransform();
				Marker.RenderTransform = translateTransform;
			}
			DependencyProperty dp = ((Orientation == Orientation.Horizontal) ? TranslateTransform.XProperty : TranslateTransform.YProperty);
			BindingOperations.SetBinding(translateTransform, dp, new Binding("ValueOffset")
			{
				Source = this
			});
		}
		else if (e.Property == ValueProperty)
		{
			UpdateValueOffset();
		}
	}

	protected override void OnPreviewMouseDown(MouseButtonEventArgs e)
	{
		isMouseDown = true;
		CaptureMouse();
		UpdateValue();
	}

	protected override void OnPreviewMouseMove(MouseEventArgs e)
	{
		if (isMouseDown)
		{
			UpdateValue();
		}
	}

	protected override void OnPreviewMouseUp(MouseButtonEventArgs e)
	{
		isMouseDown = false;
		ReleaseMouseCapture();
	}

	private void UpdateValue()
	{
		Point position = Mouse.GetPosition(this);
		double num = 0.0;
		double num2 = 0.0;
		if (Orientation == Orientation.Horizontal)
		{
			num = ActualWidth;
			num2 = position.X;
		}
		else
		{
			num = ActualHeight;
			num2 = position.Y;
		}
		num2 = Math.Max(0.0, Math.Min(num, num2));
		Value = Minimum + (Maximum - Minimum) * num2 / num;
	}

	private void UpdateValueOffset()
	{
		double num = ((Orientation == Orientation.Horizontal) ? ActualWidth : ActualHeight);
		ValueOffset = num * (Value - Minimum) / (Maximum - Minimum);
	}
}
