using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Designer.themes;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors.BrushEditor;

/// <summary>
/// GradientSlider
/// </summary>
public partial class GradientSlider : UserControl, IComponentConnector
{
	private GradientStop newStop;

	private double startOffset;

	private static bool isThumbDragInProgress;

	public static readonly DependencyProperty BrushProperty;

	public static readonly DependencyProperty SelectedStopProperty;

	public static readonly DependencyProperty GradientStopsProperty;

	public GradientBrush Brush
	{
		get
		{
			return (GradientBrush)GetValue(BrushProperty);
		}
		set
		{
			SetValue(BrushProperty, value);
		}
	}

	public GradientStop SelectedStop
	{
		get
		{
			return (GradientStop)GetValue(SelectedStopProperty);
		}
		set
		{
			SetValue(SelectedStopProperty, value);
		}
	}

	public BindingList<GradientStop> GradientStops
	{
		get
		{
			return (BindingList<GradientStop>)GetValue(GradientStopsProperty);
		}
		set
		{
			SetValue(GradientStopsProperty, value);
		}
	}

	public GradientSlider()
	{
		SpecialInitializeComponent();
		BindingOperations.SetBinding(this, SelectedStopProperty, new Binding("SelectedItem")
		{
			Source = itemsControl,
			Mode = BindingMode.TwoWay
		});
		strip.DragStarted += strip_DragStarted;
		strip.DragDelta += strip_DragDelta;
	}

	/// <summary>
	/// Fixes InitializeComponent with multiple Versions of same Assembly loaded
	/// </summary>
	public void SpecialInitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri(VersionedAssemblyResourceDictionary.GetXamlNameForType(GetType()), UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
		InitializeComponent();
	}

	static GradientSlider()
	{
		isThumbDragInProgress = false;
		BrushProperty = DependencyProperty.Register("Brush", typeof(GradientBrush), typeof(GradientSlider));
		SelectedStopProperty = DependencyProperty.Register("SelectedStop", typeof(GradientStop), typeof(GradientSlider));
		GradientStopsProperty = DependencyProperty.Register("GradientStops", typeof(BindingList<GradientStop>), typeof(GradientSlider));
		EventManager.RegisterClassHandler(typeof(GradientSlider), Thumb.DragDeltaEvent, new DragDeltaEventHandler(ThumbDragDelta));
		EventManager.RegisterClassHandler(typeof(GradientSlider), Thumb.DragStartedEvent, new DragStartedEventHandler(ThumbDragStarted));
		EventManager.RegisterClassHandler(typeof(GradientSlider), Thumb.DragCompletedEvent, new DragCompletedEventHandler(ThumbDragCompleted));
	}

	public static Color GetColorAtOffset(IList<GradientStop> stops, double offset)
	{
		GradientStop gradientStop = stops[0];
		GradientStop gradientStop2 = stops.Last();
		foreach (GradientStop stop in stops)
		{
			if (stop.Offset < offset && stop.Offset > gradientStop.Offset)
			{
				gradientStop = stop;
			}
			if (stop.Offset > offset && stop.Offset < gradientStop2.Offset)
			{
				gradientStop2 = stop;
			}
		}
		return Color.FromArgb((byte)((gradientStop.Color.A + gradientStop2.Color.A) / 2), (byte)((gradientStop.Color.R + gradientStop2.Color.R) / 2), (byte)((gradientStop.Color.G + gradientStop2.Color.G) / 2), (byte)((gradientStop.Color.B + gradientStop2.Color.B) / 2));
	}

	private static void ThumbDragDelta(object sender, DragDeltaEventArgs e)
	{
		(sender as GradientSlider).thumb_DragDelta(sender, e);
	}

	private static void ThumbDragStarted(object sender, DragStartedEventArgs e)
	{
		isThumbDragInProgress = true;
	}

	private static void ThumbDragCompleted(object sender, DragCompletedEventArgs e)
	{
		isThumbDragInProgress = false;
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (e.Property != BrushProperty || isThumbDragInProgress)
		{
			return;
		}
		if (Brush != null)
		{
			GradientStops = new BindingList<GradientStop>(Brush.GradientStops);
			if (SelectedStop == null)
			{
				SelectedStop = GradientStops.FirstOrDefault();
			}
		}
		else
		{
			GradientStops = null;
		}
	}

	private void strip_DragStarted(object sender, DragStartedEventArgs e)
	{
		startOffset = e.HorizontalOffset / strip.ActualWidth;
		newStop = new GradientStop(GetColorAtOffset(GradientStops, startOffset), startOffset);
		GradientStops.Add(newStop);
		SelectedStop = newStop;
		e.Handled = true;
	}

	private void strip_DragDelta(object sender, DragDeltaEventArgs e)
	{
		MoveStop(newStop, startOffset, e);
		e.Handled = true;
	}

	private void thumb_DragDelta(object sender, DragDeltaEventArgs e)
	{
		GradientStop gradientStop = (e.OriginalSource as GradientThumb).GradientStop;
		MoveStop(gradientStop, gradientStop.Offset, e);
	}

	private void MoveStop(GradientStop stop, double oldOffset, DragDeltaEventArgs e)
	{
		if (e.VerticalChange > 50.0 && GradientStops.Count > 2)
		{
			GradientStops.Remove(stop);
			SelectedStop = GradientStops.FirstOrDefault();
		}
		else
		{
			stop.Offset = (oldOffset + e.HorizontalChange / strip.ActualWidth).Coerce(0.0, 1.0);
		}
	}
}
