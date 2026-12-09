using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.FrontendUI.Design.Convert;
using SunEyeVision.FrontendUI.Design.Extension;
using ICSharpCode.WpfDesign.Extensions;
using SunEyeVision.Core;

namespace SunEyeVision.FrontendUI.Design;

public class TitleBarHandle : Control
{
	public static readonly DependencyProperty TitleBackgroundProperty;

	public static readonly DependencyProperty TopmostAbleProperty;

	public static readonly DependencyProperty MoveAbleProperty;

	public static readonly DependencyProperty HideTaskBarEnableProperty;

	public static readonly DependencyProperty IsBusyProperty;

	public Brush TitleBackground
	{
		get
		{
			return (Brush)GetValue(TitleBackgroundProperty);
		}
		set
		{
			SetValue(TitleBackgroundProperty, value);
		}
	}

	public bool TopmostAble
	{
		get
		{
			return (bool)GetValue(TopmostAbleProperty);
		}
		set
		{
			SetValue(TopmostAbleProperty, value);
		}
	}

	public bool MoveAble
	{
		get
		{
			return (bool)GetValue(MoveAbleProperty);
		}
		set
		{
			SetValue(MoveAbleProperty, value);
		}
	}

	public bool HideTaskBarEnable
	{
		get
		{
			return (bool)GetValue(HideTaskBarEnableProperty);
		}
		set
		{
			SetValue(HideTaskBarEnableProperty, value);
		}
	}

	public bool IsBusy
	{
		get
		{
			return (bool)GetValue(IsBusyProperty);
		}
		set
		{
			SetValue(IsBusyProperty, value);
		}
	}

	static TitleBarHandle()
	{
		TitleBackgroundProperty = DependencyProperty.Register("TitleBackground", typeof(Brush), typeof(TitleBarHandle), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF1E1E1E"))));
		TopmostAbleProperty = DependencyProperty.Register("TopmostAble", typeof(bool), typeof(TitleBarHandle), new PropertyMetadata(false, OnTopmostAblePropertyChanged));
		MoveAbleProperty = DependencyProperty.Register("MoveAble", typeof(bool), typeof(TitleBarHandle), new PropertyMetadata(true, OnMoveAblePropertyChanged));
		HideTaskBarEnableProperty = DependencyProperty.Register("HideTaskBarEnable", typeof(bool), typeof(TitleBarHandle), new PropertyMetadata(false, OnHideTaskBarEnablePropertyChanged));
		IsBusyProperty = DependencyProperty.Register("IsBusy", typeof(bool), typeof(TitleBarHandle), new PropertyMetadata(false));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(TitleBarHandle));
	}

	public TitleBarHandle()
	{
		MultiBinding multiBinding = new MultiBinding();
		Binding item = new Binding
		{
			Source = SevSolution.Instance,
			Path = new PropertyPath("IsRunning"),
			Mode = BindingMode.OneWay
		};
		Binding item2 = new Binding
		{
			Source = SevSolution.Instance,
			Path = new PropertyPath("ContinuousRunEnable"),
			Mode = BindingMode.OneWay
		};
		multiBinding.Bindings.Add(item);
		multiBinding.Bindings.Add(item2);
		multiBinding.Converter = new MulitBoolOrConvert();
		multiBinding.Mode = BindingMode.OneWay;
		SetBinding(IsBusyProperty, multiBinding);
	}

	~TitleBarHandle()
	{
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (e.Property == DesignerProperties.IsInDesignModeProperty)
		{
			IsEnabled = false;
			SetValue(ICSharpCode.WpfDesign.Extensions.Extension.DisabledExtensionsProperty, string.Format("{0};", "MarginHandleExtension"));
		}
	}

	private static void OnTopmostAblePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TitleBarHandle fe = (TitleBarHandle)d;
		object newValue;
		if ((newValue = e.NewValue) != null)
		{
			Window parentWindow = FrontendWindowData.GetParentWindow(fe);
			if (parentWindow != null && parentWindow is FrontendWindow frontendWindow)
			{
				frontendWindow.Topmost = System.Convert.ToBoolean(newValue);
			}
		}
	}

	private static void OnMoveAblePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TitleBarHandle fe = (TitleBarHandle)d;
		object newValue;
		if ((newValue = e.NewValue) != null)
		{
			Window parentWindow = FrontendWindowData.GetParentWindow(fe);
			if (parentWindow != null && parentWindow is FrontendWindow frontendWindow)
			{
				frontendWindow.MoveAble = System.Convert.ToBoolean(newValue);
			}
		}
	}

	private static void OnHideTaskBarEnablePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TitleBarHandle fe = (TitleBarHandle)d;
		object newValue;
		if ((newValue = e.NewValue) != null)
		{
			Window parentWindow = FrontendWindowData.GetParentWindow(fe);
			if (parentWindow != null && parentWindow is FrontendWindow frontendWindow)
			{
				frontendWindow.IsHideTaskBar = System.Convert.ToBoolean(newValue);
			}
		}
	}
}
