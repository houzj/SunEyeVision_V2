using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace SunEyeVision.XmlUi.ModuleControls;

/// <summary>
/// 原厂 DataSortModuleControl.DataSortParam（DataSortParam.xaml.cs:1-19 逐行照搬）。
/// </summary>
public partial class DataSortParam : Control, IComponentConnector, IStyleConnector
{
	public DataSortParam()
	{
		InitializeComponent();
	}

	private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
	{
		(sender as FrameworkElement).Focus();
	}
}
