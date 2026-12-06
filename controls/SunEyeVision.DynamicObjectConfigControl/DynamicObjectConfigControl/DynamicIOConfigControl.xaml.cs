// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl/DynamicIOConfigControl.xaml.cs:1-20
//   输入/输出参数页控件；点击页面任意处把焦点从输入框移走，触发改名命令。
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace SunEyeVision.DynamicObjectConfigControl;

public partial class DynamicIOConfigControl : Control, IComponentConnector, IStyleConnector
{
	public DynamicIOConfigControl()
	{
		InitializeComponent();
	}

	private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
	{
		(sender as FrameworkElement).Focus();
	}
}
