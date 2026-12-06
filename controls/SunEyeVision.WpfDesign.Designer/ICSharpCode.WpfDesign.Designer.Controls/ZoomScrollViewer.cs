using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ICSharpCode.WpfDesign.UIExtensions;

namespace ICSharpCode.WpfDesign.Designer.Controls;

public class ZoomScrollViewer : ScrollViewer
{
	public static readonly DependencyProperty EnableHorizontalWheelSupportProperty;

	public static readonly DependencyProperty CurrentZoomProperty;

	public static readonly DependencyProperty MinimumZoomProperty;

	public static readonly DependencyProperty MaximumZoomProperty;

	public static readonly DependencyProperty MouseWheelZoomProperty;

	public static readonly DependencyProperty AlwaysShowZoomButtonsProperty;

	private static readonly DependencyPropertyKey ComputedZoomButtonCollapsedPropertyKey;

	public static readonly DependencyProperty ComputedZoomButtonCollapsedProperty;

	public bool EnableHorizontalWheelSupport
	{
		get
		{
			return (bool)GetValue(EnableHorizontalWheelSupportProperty);
		}
		set
		{
			SetValue(EnableHorizontalWheelSupportProperty, value);
		}
	}

	public double CurrentZoom
	{
		get
		{
			return (double)GetValue(CurrentZoomProperty);
		}
		set
		{
			SetValue(CurrentZoomProperty, value);
		}
	}

	public double MinimumZoom
	{
		get
		{
			return (double)GetValue(MinimumZoomProperty);
		}
		set
		{
			SetValue(MinimumZoomProperty, value);
		}
	}

	public double MaximumZoom
	{
		get
		{
			return (double)GetValue(MaximumZoomProperty);
		}
		set
		{
			SetValue(MaximumZoomProperty, value);
		}
	}

	public bool MouseWheelZoom
	{
		get
		{
			return (bool)GetValue(MouseWheelZoomProperty);
		}
		set
		{
			SetValue(MouseWheelZoomProperty, value);
		}
	}

	public bool AlwaysShowZoomButtons
	{
		get
		{
			return (bool)GetValue(AlwaysShowZoomButtonsProperty);
		}
		set
		{
			SetValue(AlwaysShowZoomButtonsProperty, value);
		}
	}

	public bool ComputedZoomButtonCollapsed
	{
		get
		{
			return (bool)GetValue(ComputedZoomButtonCollapsedProperty);
		}
		private set
		{
			SetValue(ComputedZoomButtonCollapsedPropertyKey, value);
		}
	}

	static ZoomScrollViewer()
	{
		EnableHorizontalWheelSupportProperty = DependencyProperty.Register("EnableHorizontalWheelSupport", typeof(bool), typeof(ZoomScrollViewer), new PropertyMetadata(false, EnableHorizontalWheelSupportChanged));
		CurrentZoomProperty = DependencyProperty.Register("CurrentZoom", typeof(double), typeof(ZoomScrollViewer), new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, CalculateZoomButtonCollapsed, CoerceZoom));
		MinimumZoomProperty = DependencyProperty.Register("MinimumZoom", typeof(double), typeof(ZoomScrollViewer), new FrameworkPropertyMetadata(0.2));
		MaximumZoomProperty = DependencyProperty.Register("MaximumZoom", typeof(double), typeof(ZoomScrollViewer), new FrameworkPropertyMetadata(5.0));
		MouseWheelZoomProperty = DependencyProperty.Register("MouseWheelZoom", typeof(bool), typeof(ZoomScrollViewer), new FrameworkPropertyMetadata(SharedInstances.BoxedTrue));
		AlwaysShowZoomButtonsProperty = DependencyProperty.Register("AlwaysShowZoomButtons", typeof(bool), typeof(ZoomScrollViewer), new FrameworkPropertyMetadata(SharedInstances.BoxedFalse, CalculateZoomButtonCollapsed));
		ComputedZoomButtonCollapsedPropertyKey = DependencyProperty.RegisterReadOnly("ComputedZoomButtonCollapsed", typeof(bool), typeof(ZoomScrollViewer), new FrameworkPropertyMetadata(SharedInstances.BoxedTrue));
		ComputedZoomButtonCollapsedProperty = ComputedZoomButtonCollapsedPropertyKey.DependencyProperty;
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ZoomScrollViewer), new FrameworkPropertyMetadata(typeof(ZoomScrollViewer)));
	}

	private static void EnableHorizontalWheelSupportChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ZoomScrollViewer zoomScrollViewer = d as ZoomScrollViewer;
		if (!(bool)e.NewValue)
		{
			MouseHorizontalWheelEnabler.RemoveMouseHorizontalWheelHandler(zoomScrollViewer, zoomScrollViewer.OnMouseHorizontalWheel);
		}
		else
		{
			MouseHorizontalWheelEnabler.AddMouseHorizontalWheelHandler(zoomScrollViewer, zoomScrollViewer.OnMouseHorizontalWheel);
		}
	}

	private static object CoerceZoom(DependencyObject d, object baseValue)
	{
		double val = (double)baseValue;
		ZoomScrollViewer zoomScrollViewer = (ZoomScrollViewer)d;
		return Math.Max(zoomScrollViewer.MinimumZoom, Math.Min(zoomScrollViewer.MaximumZoom, val));
	}

	private static void CalculateZoomButtonCollapsed(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ZoomScrollViewer zoomScrollViewer)
		{
			zoomScrollViewer.ComputedZoomButtonCollapsed = !zoomScrollViewer.AlwaysShowZoomButtons && zoomScrollViewer.CurrentZoom == 1.0;
		}
	}

	protected override void OnMouseWheel(MouseWheelEventArgs e)
	{
		if (!e.Handled && Keyboard.Modifiers == ModifierKeys.Control && MouseWheelZoom)
		{
			double currentZoom = CurrentZoom;
			double val = RoundToOneIfClose(CurrentZoom * Math.Pow(1.001, e.Delta));
			val = Math.Max(MinimumZoom, Math.Min(MaximumZoom, val));
			Vector vector;
			if (Template.FindName("PART_Presenter", this) is ContentPresenter contentPresenter)
			{
				Point position = e.GetPosition(contentPresenter);
				vector = new Vector(position.X / contentPresenter.ActualWidth, position.Y / contentPresenter.ActualHeight);
			}
			else
			{
				vector = new Vector(0.5, 0.5);
			}
			Point point = new Point(HorizontalOffset, VerticalOffset);
			Vector vector2 = new Vector(ViewportWidth / 2.0, ViewportHeight / 2.0);
			Vector vector3 = vector2 / val * currentZoom;
			Point point2 = point + vector2;
			Point point3 = point + new Vector(vector.X * ViewportWidth, vector.Y * ViewportHeight);
			double num = Math.Min(val, currentZoom) / Math.Max(val, currentZoom);
			double num2 = 1.0 - num * num;
			if (currentZoom > val)
			{
				num2 = 0.0 - num2;
			}
			Point point4 = point2 + num2 * (point3 - point2);
			point = point4 - vector3;
			SetCurrentValue(CurrentZoomProperty, val);
			ScrollToHorizontalOffset(point.X);
			ScrollToVerticalOffset(point.Y);
			e.Handled = true;
		}
		base.OnMouseWheel(e);
	}

	private void OnMouseHorizontalWheel(object d, RoutedEventArgs e)
	{
		if (Keyboard.Modifiers != ModifierKeys.Control)
		{
			MouseHorizontalWheelEventArgs e2 = e as MouseHorizontalWheelEventArgs;
			ScrollToHorizontalOffset(HorizontalOffset + (double)e2.HorizontalDelta);
		}
	}

	internal static double RoundToOneIfClose(double val)
	{
		if (Math.Abs(val - 1.0) < 0.001)
		{
			return 1.0;
		}
		return val;
	}
}
