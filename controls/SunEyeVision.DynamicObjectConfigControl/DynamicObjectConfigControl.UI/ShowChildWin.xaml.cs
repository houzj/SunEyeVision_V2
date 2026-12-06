// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl.UI/ShowChildWin.xaml.cs:1-12
//   只读列出该 IO 的全部叶子名称（数据源为 VmIODecorate.LeafIOs）。
using System.Windows.Markup;
using SunEyeVision.PcUi.App.Common;

namespace SunEyeVision.DynamicObjectConfigControl.UI;

public partial class ShowChildWin : ConfirmBaseWindow, IComponentConnector
{
	public ShowChildWin()
	{
		InitializeComponent();
	}
}
