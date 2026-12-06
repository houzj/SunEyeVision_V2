using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SunEyeVision.Frontend.Controls;

public class FWButton : Button
{
	public static readonly DependencyProperty HoverForegroundProperty;

	public static readonly DependencyProperty PressedForegroundProperty;

	public static readonly DependencyProperty DisabledForegroundProperty;

	public static readonly DependencyProperty SvgIconPathProperty;

	public static readonly DependencyProperty SvgIconColorProperty;

	public static readonly DependencyProperty SvgIconHoverColorProperty;

	public static readonly DependencyProperty IconSizeProperty;

	public static readonly DependencyProperty NormalIconPathProperty;

	public static readonly DependencyProperty HoverIconPathProperty;

	public static readonly DependencyProperty PressedIconPathProperty;

	public static readonly DependencyProperty DisabledIconPathProperty;

	public static readonly DependencyProperty CustomCornerRadiusProperty;

	public static readonly DependencyProperty HoverBorderBrushProperty;

	public static readonly DependencyProperty PressedBorderBrushProperty;

	public static readonly DependencyProperty DisabledBorderBrushProperty;

	public static readonly DependencyProperty HoverBackgroundProperty;

	public static readonly DependencyProperty PressedBackgroundProperty;

	public static readonly DependencyProperty DisabledBackgroundProperty;

	public static readonly DependencyProperty IsShowBaseLineProperty;

	public static readonly DependencyProperty BaseLineBrushProperty;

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

	public Uri SvgIconPath
	{
		get
		{
			return (Uri)GetValue(SvgIconPathProperty);
		}
		set
		{
			SetValue(SvgIconPathProperty, value);
		}
	}

	public Brush SvgIconColor
	{
		get
		{
			return (Brush)GetValue(SvgIconColorProperty);
		}
		set
		{
			SetValue(SvgIconColorProperty, value);
		}
	}

	public Brush SvgIconHoverColor
	{
		get
		{
			return (Brush)GetValue(SvgIconHoverColorProperty);
		}
		set
		{
			SetValue(SvgIconHoverColorProperty, value);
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

	public ImageSource PressedIconPath
	{
		get
		{
			return (ImageSource)GetValue(PressedIconPathProperty);
		}
		set
		{
			SetValue(PressedIconPathProperty, value);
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

	public bool IsShowBaseLine
	{
		get
		{
			return (bool)GetValue(IsShowBaseLineProperty);
		}
		set
		{
			SetValue(IsShowBaseLineProperty, value);
		}
	}

	public Brush BaseLineBrush
	{
		get
		{
			return (Brush)GetValue(BaseLineBrushProperty);
		}
		set
		{
			SetValue(BaseLineBrushProperty, value);
		}
	}

	static FWButton()
	{
		HoverForegroundProperty = DependencyProperty.Register("HoverForeground", typeof(Brush), typeof(FWButton), new PropertyMetadata(null));
		PressedForegroundProperty = DependencyProperty.Register("PressedForeground", typeof(Brush), typeof(FWButton), new PropertyMetadata(null));
		DisabledForegroundProperty = DependencyProperty.Register("DisabledForeground", typeof(Brush), typeof(FWButton), new PropertyMetadata(null));
		SvgIconPathProperty = DependencyProperty.Register("SvgIconPath", typeof(Uri), typeof(FWButton), new PropertyMetadata(null));
		SvgIconColorProperty = DependencyProperty.Register("SvgIconColor", typeof(Brush), typeof(FWButton), new PropertyMetadata(Brushes.Transparent));
		SvgIconHoverColorProperty = DependencyProperty.Register("SvgIconHoverColor", typeof(Brush), typeof(FWButton), new PropertyMetadata(Brushes.Transparent));
		IconSizeProperty = DependencyProperty.Register("IconSize", typeof(IconSize), typeof(FWButton), new PropertyMetadata(new IconSize(double.NaN)));
		NormalIconPathProperty = DependencyProperty.Register("NormalIconPath", typeof(ImageSource), typeof(FWButton), new PropertyMetadata(null));
		HoverIconPathProperty = DependencyProperty.Register("HoverIconPath", typeof(ImageSource), typeof(FWButton), new PropertyMetadata(null));
		PressedIconPathProperty = DependencyProperty.Register("PressedIconPath", typeof(ImageSource), typeof(FWButton), new PropertyMetadata(null));
		DisabledIconPathProperty = DependencyProperty.Register("DisabledIconPath", typeof(ImageSource), typeof(FWButton), new PropertyMetadata(null));
		CustomCornerRadiusProperty = DependencyProperty.Register("CustomCornerRadius", typeof(CornerRadius), typeof(FWButton), new PropertyMetadata(new CornerRadius(0.0)));
		HoverBorderBrushProperty = DependencyProperty.Register("HoverBorderBrush", typeof(Brush), typeof(FWButton), new PropertyMetadata(null));
		PressedBorderBrushProperty = DependencyProperty.Register("PressedBorderBrush", typeof(Brush), typeof(FWButton), new PropertyMetadata(null));
		DisabledBorderBrushProperty = DependencyProperty.Register("DisabledBorderBrush", typeof(Brush), typeof(FWButton), new PropertyMetadata(null));
		HoverBackgroundProperty = DependencyProperty.Register("HoverBackground", typeof(Brush), typeof(FWButton), new PropertyMetadata(null));
		PressedBackgroundProperty = DependencyProperty.Register("PressedBackground", typeof(Brush), typeof(FWButton), new PropertyMetadata(null));
		DisabledBackgroundProperty = DependencyProperty.Register("DisabledBackground", typeof(Brush), typeof(FWButton), new PropertyMetadata(null));
		IsShowBaseLineProperty = DependencyProperty.Register("IsShowBaseLine", typeof(bool), typeof(FWButton), new PropertyMetadata(false));
		BaseLineBrushProperty = DependencyProperty.Register("BaseLineBrush", typeof(Brush), typeof(FWButton), new PropertyMetadata(null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(FWButton), new FrameworkPropertyMetadata(typeof(FWButton)));
	}
}
