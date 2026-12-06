// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl.UI/ShapePropertyConfigWin.xaml.cs:1-14
//   形状属性配置窗口；TargetObj 供形状页把改动回写到显示对象。
using System.Windows.Markup;
using SunEyeVision.PcUi.App.Common;

namespace SunEyeVision.DynamicObjectConfigControl.UI;

public partial class ShapePropertyConfigWin : ConfirmBaseWindow, IComponentConnector
{
	public object TargetObj { get; internal set; }

	public ShapePropertyConfigWin()
	{
		InitializeComponent();
	}
}
