using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SunEyeVision.PropertyGrid.Data;
using SunEyeVision.PropertyGrid.Interactivity;
using Microsoft.Win32;

namespace SunEyeVision.PropertyGrid.Controls;

public class ImageSelector : Control
{
	public static readonly RoutedEvent ImageSelectedEvent = EventManager.RegisterRoutedEvent("ImageSelected", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(ImageSelector));

	public static readonly DependencyProperty StretchProperty = DependencyProperty.Register("Stretch", typeof(Stretch), typeof(ImageSelector), new PropertyMetadata(Stretch.None));

	public static readonly DependencyPropertyKey UriPropertyKey = DependencyProperty.RegisterReadOnly("Uri", typeof(Uri), typeof(ImageSelector), new PropertyMetadata((object)null));

	public static readonly DependencyProperty UriProperty = UriPropertyKey.DependencyProperty;

	public static readonly DependencyPropertyKey PreviewBrushPropertyKey = DependencyProperty.RegisterReadOnly("PreviewBrush", typeof(Brush), typeof(ImageSelector), new PropertyMetadata((object)null));

	public static readonly DependencyProperty PreviewBrushProperty = PreviewBrushPropertyKey.DependencyProperty;

	public static readonly DependencyProperty StrokeThicknessProperty = DependencyProperty.Register("StrokeThickness", typeof(double), typeof(ImageSelector), new FrameworkPropertyMetadata(ValueBoxes.Double1Box, FrameworkPropertyMetadataOptions.AffectsRender));

	public static readonly DependencyProperty StrokeDashArrayProperty = DependencyProperty.Register("StrokeDashArray", typeof(DoubleCollection), typeof(ImageSelector), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

	public static readonly DependencyProperty DefaultExtProperty = DependencyProperty.Register("DefaultExt", typeof(string), typeof(ImageSelector), new PropertyMetadata(".jpg"));

	public static readonly DependencyProperty FilterProperty = DependencyProperty.Register("Filter", typeof(string), typeof(ImageSelector), new PropertyMetadata("(.jpg)|*.jpg|(.png)|*.png"));

	public static readonly DependencyPropertyKey HasValuePropertyKey = DependencyProperty.RegisterReadOnly("HasValue", typeof(bool), typeof(ImageSelector), new PropertyMetadata(ValueBoxes.FalseBox));

	public static readonly DependencyProperty HasValueProperty = HasValuePropertyKey.DependencyProperty;

	public Stretch Stretch
	{
		get
		{
			return (Stretch)GetValue(StretchProperty);
		}
		set
		{
			SetValue(StretchProperty, value);
		}
	}

	public Uri Uri
	{
		get
		{
			return (Uri)GetValue(UriProperty);
		}
		set
		{
			SetValue(UriProperty, value);
		}
	}

	public Brush PreviewBrush
	{
		get
		{
			return (Brush)GetValue(PreviewBrushProperty);
		}
		set
		{
			SetValue(PreviewBrushProperty, value);
		}
	}

	public double StrokeThickness
	{
		get
		{
			return (double)GetValue(StrokeThicknessProperty);
		}
		set
		{
			SetValue(StrokeThicknessProperty, value);
		}
	}

	public DoubleCollection StrokeDashArray
	{
		get
		{
			return (DoubleCollection)GetValue(StrokeDashArrayProperty);
		}
		set
		{
			SetValue(StrokeDashArrayProperty, value);
		}
	}

	public string DefaultExt
	{
		get
		{
			return (string)GetValue(DefaultExtProperty);
		}
		set
		{
			SetValue(DefaultExtProperty, value);
		}
	}

	public string Filter
	{
		get
		{
			return (string)GetValue(FilterProperty);
		}
		set
		{
			SetValue(FilterProperty, value);
		}
	}

	public bool HasValue
	{
		get
		{
			return (bool)GetValue(HasValueProperty);
		}
		set
		{
			SetValue(HasValueProperty, ValueBoxes.BooleanBox(value));
		}
	}

	public event RoutedEventHandler ImageSelected
	{
		add
		{
			AddHandler(ImageSelectedEvent, value);
		}
		remove
		{
			RemoveHandler(ImageSelectedEvent, value);
		}
	}

	public ImageSelector()
	{
		CommandBindings.Add(new CommandBinding(ControlCommands.Switch, SwitchImage));
	}

	private void SwitchImage(object sender, ExecutedRoutedEventArgs e)
	{
		if (!HasValue)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				RestoreDirectory = true,
				Filter = Filter,
				DefaultExt = DefaultExt
			};
			if (openFileDialog.ShowDialog() == true)
			{
				SetValue(UriPropertyKey, new Uri(openFileDialog.FileName, UriKind.RelativeOrAbsolute));
				SetValue(PreviewBrushPropertyKey, new ImageBrush(BitmapFrame.Create(Uri, BitmapCreateOptions.IgnoreImageCache, BitmapCacheOption.None))
				{
					Stretch = Stretch
				});
				SetValue(HasValuePropertyKey, ValueBoxes.TrueBox);
				SetCurrentValue(FrameworkElement.ToolTipProperty, openFileDialog.FileName);
				RaiseEvent(new RoutedEventArgs(ImageSelectedEvent, this));
			}
		}
		else
		{
			SetValue(UriPropertyKey, null);
			SetValue(PreviewBrushPropertyKey, null);
			SetValue(HasValuePropertyKey, ValueBoxes.FalseBox);
			SetCurrentValue(FrameworkElement.ToolTipProperty, null);
		}
	}
}
