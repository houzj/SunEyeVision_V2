using System.ComponentModel;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace SunEyeVision.Frontend.Controls;

public class FWToggleButton : ToggleButton
{
	public static readonly DependencyProperty HoverForegroundProperty;

	public static readonly DependencyProperty PressedForegroundProperty;

	public static readonly DependencyProperty DisabledForegroundProperty;

	public static readonly DependencyProperty IconSizeProperty;

	public static readonly DependencyProperty IconStretchProperty;

	public static readonly DependencyProperty IconOpacityProperty;

	public static readonly DependencyProperty NormalIconPathProperty;

	public static readonly DependencyProperty HoverIconPathProperty;

	public static readonly DependencyProperty DisabledIconPathProperty;

	public static readonly DependencyProperty CheckedNormalIconPathProperty;

	public static readonly DependencyProperty CheckedHoverIconPathProperty;

	public static readonly DependencyProperty CheckedDisabledIconPathProperty;

	public static readonly DependencyProperty CustomCornerRadiusProperty;

	public static readonly DependencyProperty HoverBorderBrushProperty;

	public static readonly DependencyProperty PressedBorderBrushProperty;

	public static readonly DependencyProperty DisabledBorderBrushProperty;

	public static readonly DependencyProperty HoverBackgroundProperty;

	public static readonly DependencyProperty PressedBackgroundProperty;

	public static readonly DependencyProperty DisabledBackgroundProperty;

	public Brush HoverForeground
	{
		get
		{
			return (Brush)GetValue(HoverForegroundProperty);
		}
		set
		{
			SetValue(HoverForegroundProperty, value);
		}
	}

	public Brush PressedForeground
	{
		get
		{
			return (Brush)GetValue(PressedForegroundProperty);
		}
		set
		{
			SetValue(PressedForegroundProperty, value);
		}
	}

	public Brush DisabledForeground
	{
		get
		{
			return (Brush)GetValue(DisabledForegroundProperty);
		}
		set
		{
			SetValue(DisabledForegroundProperty, value);
		}
	}

	[TypeConverter(typeof(IconSizeTypeConverter))]
	public IconSize IconSize
	{
		get
		{
			return (IconSize)GetValue(IconSizeProperty);
		}
		set
		{
			SetValue(IconSizeProperty, value);
		}
	}

	public Stretch IconStretch
	{
		get
		{
			return (Stretch)GetValue(IconStretchProperty);
		}
		set
		{
			SetValue(IconStretchProperty, value);
		}
	}

	public double IconOpacity
	{
		get
		{
			return (double)GetValue(IconOpacityProperty);
		}
		set
		{
			SetValue(IconOpacityProperty, value);
		}
	}

	public ImageSource NormalIconPath
	{
		get
		{
			return (ImageSource)GetValue(NormalIconPathProperty);
		}
		set
		{
			SetValue(NormalIconPathProperty, value);
		}
	}

	public ImageSource HoverIconPath
	{
		get
		{
			return (ImageSource)GetValue(HoverIconPathProperty);
		}
		set
		{
			SetValue(HoverIconPathProperty, value);
		}
	}

	public ImageSource DisabledIconPath
	{
		get
		{
			return (ImageSource)GetValue(DisabledIconPathProperty);
		}
		set
		{
			SetValue(DisabledIconPathProperty, value);
		}
	}

	public ImageSource CheckedNormalIconPath
	{
		get
		{
			return (ImageSource)GetValue(CheckedNormalIconPathProperty);
		}
		set
		{
			SetValue(CheckedNormalIconPathProperty, value);
		}
	}

	public ImageSource CheckedHoverIconPath
	{
		get
		{
			return (ImageSource)GetValue(CheckedHoverIconPathProperty);
		}
		set
		{
			SetValue(CheckedHoverIconPathProperty, value);
		}
	}

	public ImageSource CheckedDisabledIconPath
	{
		get
		{
			return (ImageSource)GetValue(CheckedDisabledIconPathProperty);
		}
		set
		{
			SetValue(CheckedDisabledIconPathProperty, value);
		}
	}

	public CornerRadius CustomCornerRadius
	{
		get
		{
			return (CornerRadius)GetValue(CustomCornerRadiusProperty);
		}
		set
		{
			SetValue(CustomCornerRadiusProperty, value);
		}
	}

	public Brush HoverBorderBrush
	{
		get
		{
			return (Brush)GetValue(HoverBorderBrushProperty);
		}
		set
		{
			SetValue(HoverBorderBrushProperty, value);
		}
	}

	public Brush PressedBorderBrush
	{
		get
		{
			return (Brush)GetValue(PressedBorderBrushProperty);
		}
		set
		{
			SetValue(PressedBorderBrushProperty, value);
		}
	}

	public Brush DisabledBorderBrush
	{
		get
		{
			return (Brush)GetValue(DisabledBorderBrushProperty);
		}
		set
		{
			SetValue(DisabledBorderBrushProperty, value);
		}
	}

	public Brush HoverBackground
	{
		get
		{
			return (Brush)GetValue(HoverBackgroundProperty);
		}
		set
		{
			SetValue(HoverBackgroundProperty, value);
		}
	}

	public Brush PressedBackground
	{
		get
		{
			return (Brush)GetValue(PressedBackgroundProperty);
		}
		set
		{
			SetValue(PressedBackgroundProperty, value);
		}
	}

	public Brush DisabledBackground
	{
		get
		{
			return (Brush)GetValue(DisabledBackgroundProperty);
		}
		set
		{
			SetValue(DisabledBackgroundProperty, value);
		}
	}

	static FWToggleButton()
	{
		HoverForegroundProperty = DependencyProperty.Register("HoverForeground", typeof(Brush), typeof(FWToggleButton), new PropertyMetadata(null));
		PressedForegroundProperty = DependencyProperty.Register("PressedForeground", typeof(Brush), typeof(FWToggleButton), new PropertyMetadata(null));
		DisabledForegroundProperty = DependencyProperty.Register("DisabledForeground", typeof(Brush), typeof(FWToggleButton), new PropertyMetadata(null));
		IconSizeProperty = DependencyProperty.Register("IconSize", typeof(IconSize), typeof(FWToggleButton), new PropertyMetadata(new IconSize(double.NaN)));
		IconStretchProperty = DependencyProperty.Register("IconStretch", typeof(Stretch), typeof(FWToggleButton), new PropertyMetadata(Stretch.Uniform));
		IconOpacityProperty = DependencyProperty.Register("IconOpacity", typeof(double), typeof(FWToggleButton), new PropertyMetadata(1.0));
		NormalIconPathProperty = DependencyProperty.Register("NormalIconPath", typeof(ImageSource), typeof(FWToggleButton), new PropertyMetadata(null));
		HoverIconPathProperty = DependencyProperty.Register("HoverIconPath", typeof(ImageSource), typeof(FWToggleButton), new PropertyMetadata(null));
		DisabledIconPathProperty = DependencyProperty.Register("DisabledIconPath", typeof(ImageSource), typeof(FWToggleButton), new PropertyMetadata(null));
		CheckedNormalIconPathProperty = DependencyProperty.Register("CheckedNormalIconPath", typeof(ImageSource), typeof(FWToggleButton), new PropertyMetadata(null));
		CheckedHoverIconPathProperty = DependencyProperty.Register("CheckedHoverIconPath", typeof(ImageSource), typeof(FWToggleButton), new PropertyMetadata(null));
		CheckedDisabledIconPathProperty = DependencyProperty.Register("CheckedDisabledIconPath", typeof(ImageSource), typeof(FWToggleButton), new PropertyMetadata(null));
		CustomCornerRadiusProperty = DependencyProperty.Register("CustomCornerRadius", typeof(CornerRadius), typeof(FWToggleButton), new PropertyMetadata(new CornerRadius(0.0)));
		HoverBorderBrushProperty = DependencyProperty.Register("HoverBorderBrush", typeof(Brush), typeof(FWToggleButton), new PropertyMetadata(null));
		PressedBorderBrushProperty = DependencyProperty.Register("PressedBorderBrush", typeof(Brush), typeof(FWToggleButton), new PropertyMetadata(null));
		DisabledBorderBrushProperty = DependencyProperty.Register("DisabledBorderBrush", typeof(Brush), typeof(FWToggleButton), new PropertyMetadata(null));
		HoverBackgroundProperty = DependencyProperty.Register("HoverBackground", typeof(Brush), typeof(FWToggleButton), new PropertyMetadata(null));
		PressedBackgroundProperty = DependencyProperty.Register("PressedBackground", typeof(Brush), typeof(FWToggleButton), new PropertyMetadata(null));
		DisabledBackgroundProperty = DependencyProperty.Register("DisabledBackground", typeof(Brush), typeof(FWToggleButton), new PropertyMetadata(null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(FWToggleButton), new FrameworkPropertyMetadata(typeof(FWToggleButton)));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (CheckedHoverIconPath == null)
		{
			CheckedHoverIconPath = HoverIconPath;
		}
		if (CheckedNormalIconPath == null)
		{
			CheckedNormalIconPath = NormalIconPath;
		}
		if (CheckedDisabledIconPath == null)
		{
			CheckedDisabledIconPath = DisabledIconPath;
		}
	}
}
