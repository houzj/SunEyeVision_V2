using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;

namespace SunEyeVision.GateWay.XmlUI;

public partial class ParamUserControl : ContentControl, IComponentConnector
{
	// 原件由资源键 userTempConverter 提供实例（globalresources.xaml 声明）；
	// .NET 10 下根标签的 StaticResource 早于 Resources 建立而失败，改为直接用同一类型的实例绑定，
	// 转换语义不变（按 DisplayType 取 styles/ParamUserControlDataTemplate.xaml 里的模板）。
	private static readonly UserTempConverter UserTempConverter = new UserTempConverter();

	public ParamUserControl()
	{
		InitializeComponent();
		SetBinding(ContentControl.ContentTemplateProperty, new Binding("DisplayType")
		{
			Converter = UserTempConverter
		});
	}
}
