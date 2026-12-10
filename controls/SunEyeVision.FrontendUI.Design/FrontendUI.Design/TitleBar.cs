using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using SunEyeVision.Localization;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.CustomAttribute;
using ICSharpCode.WpfDesign.Extensions;

namespace SunEyeVision.FrontendUI.Design;

public class TitleBar : Control, INotifyPropertyChanged, IShowPropertyFilter
{
	public static readonly DependencyProperty TopmostAbleProperty;

	public static readonly DependencyProperty MoveAbleProperty;

	public static readonly DependencyProperty HideTaskBarEnableProperty;

	public static readonly DependencyProperty TitleNameProperty;

	public static readonly DependencyProperty TitleBackgroundProperty;

	public List<FilterProperty> ShowPropertyLstA { get; set; } = new List<FilterProperty>();

	public List<FilterProperty> HidePropertyLstA { get; set; } = new List<FilterProperty>();

	[ShowInPropertyGrid("FrontendTopmostAble", "Layout", false, true, null, 99, 99, true)]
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

	[ShowInPropertyGrid("FrontendWindowMoveAble", "Layout", false, true, null, 99, 99, true)]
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

	[ShowInPropertyGrid("HideTaskBarEnable", "Layout", false, true, null, 99, 99, true)]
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

	[ShowInPropertyGrid("Title", "Lang_Appearance", false, true, null, 99, 99, true)]
	public string TitleName
	{
		get
		{
			return (string)GetValue(TitleNameProperty);
		}
		set
		{
			SetValue(TitleNameProperty, value);
		}
	}

	[ShowInPropertyGrid("Background", "Lang_Appearance", false, true, null, 99, 99, true)]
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

	public event PropertyChangedEventHandler PropertyChanged;

	static TitleBar()
	{
		TopmostAbleProperty = DependencyProperty.Register("TopmostAble", typeof(bool), typeof(TitleBar), new PropertyMetadata(false));
		MoveAbleProperty = DependencyProperty.Register("MoveAble", typeof(bool), typeof(TitleBar), new PropertyMetadata(true));
		HideTaskBarEnableProperty = DependencyProperty.Register("HideTaskBarEnable", typeof(bool), typeof(TitleBar), new PropertyMetadata(false));
		TitleNameProperty = DependencyProperty.Register("TitleName", typeof(string), typeof(TitleBar), new PropertyMetadata(AppLocalizationService.GetLang("Lang_RunSet")));
		TitleBackgroundProperty = DependencyProperty.Register("TitleBackground", typeof(Brush), typeof(TitleBar), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF1E1E1E"))));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(TitleBar));
	}

	public TitleBar()
	{
		SetValue(ICSharpCode.WpfDesign.Extensions.Extension.DisabledExtensionsProperty, string.Format("{0};{1}", "ResizeThumbExtension", "TopLeftContainerDragHandle"));
	}

	private void TitleBar_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (!MoveAble)
		{
			e.Handled = true;
		}
	}

	protected void OnPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}
}
