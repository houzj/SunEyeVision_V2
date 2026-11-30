using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.SourceCommon.Localization;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlUI;

public partial class ParamListView : ListView, IComponentConnector
{
	private double CustomParamCHWidth = 100.0;

	private double CustomParamENWidth = 170.0;

	public static readonly DependencyProperty ChildLeftWidthProperty = DependencyProperty.Register("ChildLeftWidth", typeof(double), typeof(ParamListView), new PropertyMetadata(100.0));

	public static readonly DependencyProperty ChildMarginProperty = DependencyProperty.Register("ChildMargin", typeof(Thickness), typeof(ParamListView), new PropertyMetadata(new Thickness(10.0, 1.0, 15.0, 0.0)));

	private double CustomParamCHAllWidth = 310.0;

	private double CustomParamENAllWidth = 380.0;

	public static readonly DependencyProperty CustomWidthProperty = DependencyProperty.Register("CustomWidth", typeof(double), typeof(ParamListView), new PropertyMetadata(310.0));

	public double ChildLeftWidth
	{
		get
		{
			return (double)GetValue(ChildLeftWidthProperty);
		}
		set
		{
			SetValue(ChildLeftWidthProperty, value);
		}
	}

	public Thickness ChildMargin
	{
		get
		{
			return (Thickness)GetValue(ChildMarginProperty);
		}
		set
		{
			SetValue(ChildMarginProperty, value);
		}
	}

	public double CustomWidth
	{
		get
		{
			return (double)GetValue(CustomWidthProperty);
		}
		set
		{
			SetValue(CustomWidthProperty, value);
		}
	}

	public ParamListView()
	{
		InitializeComponent();
		ChildLeftWidth = ((AppLocalizationService.GetLang("Language") == "English") ? CustomParamENWidth : CustomParamCHWidth);
		CustomWidth = ((AppLocalizationService.GetLang("Language") == "English") ? CustomParamENAllWidth : CustomParamCHAllWidth);
	}
}
