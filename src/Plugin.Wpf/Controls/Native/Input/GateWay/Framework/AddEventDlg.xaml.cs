using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.SourceCommon.Controls;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public partial class AddEventDlg : BaseWindow, IComponentConnector
{
	private double CustomParamCHWidth = 420.0;

	private double CustomParamENWidth = 420.0;

	public static readonly DependencyProperty CustomWidthProperty = DependencyProperty.Register("CustomWidth", typeof(double), typeof(AddEventDlg), new PropertyMetadata(370.0));

	public static readonly DependencyProperty ChildLeftWidthProperty = DependencyProperty.Register("ChildLeftWidth", typeof(double), typeof(AddEventDlg), new PropertyMetadata(89.0));

	private double CustomChileLeftCHWidth = 89.0;

	private double CustomChileLeftENWidth = 110.0;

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

	public AddEventDlg()
	{
		InitializeComponent();
		Width = ((AppLocalizationService.GetLang("Language") == "English") ? CustomParamENWidth : CustomParamCHWidth);
		ChildLeftWidth = ((AppLocalizationService.GetLang("Language") == "English") ? CustomChileLeftENWidth : CustomChileLeftCHWidth);
	}

	private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
	}
}
