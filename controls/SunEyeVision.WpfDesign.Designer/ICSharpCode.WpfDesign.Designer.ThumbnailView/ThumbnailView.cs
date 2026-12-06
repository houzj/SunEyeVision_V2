using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.UIExtensions;

namespace ICSharpCode.WpfDesign.Designer.ThumbnailView;

public class ThumbnailView : Control, INotifyPropertyChanged
{
	public static readonly DependencyProperty DesignSurfaceProperty;

	private DesignSurface oldSurface;

	private ZoomControl scrollViewer;

	private Canvas zoomCanvas;

	private Thumb zoomThumb;

	public DesignSurface DesignSurface
	{
		get
		{
			return (DesignSurface)GetValue(DesignSurfaceProperty);
		}
		set
		{
			SetValue(DesignSurfaceProperty, value);
		}
	}

	public ScrollViewer ScrollViewer
	{
		get
		{
			if (DesignSurface != null && scrollViewer == null)
			{
				scrollViewer = DesignSurface.TryFindChild<ZoomControl>();
			}
			return scrollViewer;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private static void OnDesignSurfaceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ThumbnailView thumbnailView = d as ThumbnailView;
		if (thumbnailView.oldSurface != null)
		{
			thumbnailView.oldSurface.LayoutUpdated -= thumbnailView.DesignSurface_LayoutUpdated;
		}
		thumbnailView.oldSurface = thumbnailView.DesignSurface;
		thumbnailView.scrollViewer = null;
		if (thumbnailView.DesignSurface != null)
		{
			thumbnailView.DesignSurface.LayoutUpdated += thumbnailView.DesignSurface_LayoutUpdated;
		}
		thumbnailView.OnPropertyChanged("ScrollViewer");
	}

	static ThumbnailView()
	{
		DesignSurfaceProperty = DependencyProperty.Register("DesignSurface", typeof(DesignSurface), typeof(ThumbnailView), new PropertyMetadata(OnDesignSurfaceChanged));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ThumbnailView), new FrameworkPropertyMetadata(typeof(ThumbnailView)));
	}

	private void DesignSurface_LayoutUpdated(object sender, EventArgs e)
	{
		if (scrollViewer == null)
		{
			OnPropertyChanged("ScrollViewer");
		}
		if (scrollViewer != null)
		{
			InvalidateScale(out var scale, out var xOffset, out var yOffset);
			zoomThumb.Width = scrollViewer.ViewportWidth * scale;
			zoomThumb.Height = scrollViewer.ViewportHeight * scale;
			Canvas.SetLeft(zoomThumb, xOffset + ScrollViewer.HorizontalOffset * scale);
			Canvas.SetTop(zoomThumb, yOffset + ScrollViewer.VerticalOffset * scale);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		zoomThumb = Template.FindName("PART_ZoomThumb", this) as Thumb;
		zoomCanvas = Template.FindName("PART_ZoomCanvas", this) as Canvas;
		zoomThumb.DragDelta += Thumb_DragDelta;
		zoomCanvas.MouseLeftButtonDown += Canvas_MouseLeftButtonDown;
	}

	private void Canvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		Point position = e.GetPosition(zoomCanvas);
		double left = Canvas.GetLeft(zoomThumb);
		double top = Canvas.GetTop(zoomThumb);
		InvalidateScale(out var scale, out var _, out var _);
		double num = position.X - left - zoomThumb.Width / 2.0;
		double num2 = position.Y - top - zoomThumb.Height / 2.0;
		scrollViewer.ScrollToHorizontalOffset(scrollViewer.HorizontalOffset + num / scale);
		scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset + num2 / scale);
	}

	private void Thumb_DragDelta(object sender, DragDeltaEventArgs e)
	{
		if (DesignSurface != null && scrollViewer != null)
		{
			InvalidateScale(out var scale, out var _, out var _);
			scrollViewer.ScrollToHorizontalOffset(scrollViewer.HorizontalOffset + e.HorizontalChange / scale);
			scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset + e.VerticalChange / scale);
		}
	}

	private void InvalidateScale(out double scale, out double xOffset, out double yOffset)
	{
		scale = 1.0;
		xOffset = 0.0;
		yOffset = 0.0;
		if (DesignSurface.DesignContext != null && DesignSurface.DesignContext.RootItem != null && DesignSurface.DesignContext.RootItem.Component is FrameworkElement frameworkElement)
		{
			double num = frameworkElement.ActualWidth / zoomCanvas.ActualWidth;
			double num2 = frameworkElement.ActualHeight / zoomCanvas.ActualHeight;
			double num3 = zoomCanvas.ActualWidth;
			double num4 = zoomCanvas.ActualHeight;
			if (num < num2)
			{
				num3 = frameworkElement.ActualWidth / num2;
				xOffset = (zoomCanvas.ActualWidth - num3) / 2.0;
				yOffset = 0.0;
			}
			else
			{
				num4 = frameworkElement.ActualHeight / num;
				xOffset = 0.0;
				yOffset = (zoomCanvas.ActualHeight - num4) / 2.0;
			}
			double actualWidth = frameworkElement.ActualWidth;
			double actualHeight = frameworkElement.ActualHeight;
			double num5 = num3 / actualWidth;
			double num6 = num4 / actualHeight;
			scale = ((num5 < num6) ? num5 : num6);
			if (scrollViewer.ViewportHeight > actualHeight)
			{
				yOffset -= (scrollViewer.ViewportHeight - actualHeight) / 2.0 * scale;
			}
			if (scrollViewer.ViewportWidth > actualWidth)
			{
				xOffset -= (scrollViewer.ViewportWidth - actualWidth) / 2.0 * scale;
			}
			xOffset += (num3 - scale * actualWidth) / 2.0;
			yOffset += (num4 - scale * actualHeight) / 2.0;
		}
	}

	protected virtual void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
