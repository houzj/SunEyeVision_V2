// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl.UI/ShapePropertyConfig.xaml.cs:1-17
//   形状属性页容器；英文语言下加宽（原件按 Lang 判定）。
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.Localization;

namespace SunEyeVision.DynamicObjectConfigControl.UI;

public partial class ShapePropertyConfig : Control, IComponentConnector
{
	public ShapePropertyConfig()
	{
		InitializeComponent();
		if (AppLocalizationService.GetLang("Language") == "English")
		{
			Width = 500.0;
		}
	}
}
