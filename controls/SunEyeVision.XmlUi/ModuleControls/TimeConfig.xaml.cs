using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SunEyeVision.XmlUi.ModuleControls;

/// <summary>
/// 原厂 TimeStatisticModuleControl.TimeConfig（TimeConfig.xaml.cs）逐控件照搬，仅命名空间改名。
/// </summary>
public partial class TimeConfig : Control, IComponentConnector, IStyleConnector
{
	public TimeConfig()
	{
		InitializeComponent();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
	}

	private void Button_Click_1(object sender, RoutedEventArgs e)
	{
	}
}
