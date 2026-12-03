using System.Windows.Data;
using System.Windows.Markup;

namespace SunEyeVision.BaseControls.Base.ImageView;

public partial class ROIItem : DynamicItem, IComponentConnector
{
	public ROIItem()
	{
		InitializeComponent();
		// 原厂在 XAML 根元素上写 Converter={StaticResource tempConverter}，而该资源定义在同一元素的
		// Resources 里（解析顺序在其后）。.NET Framework 的 BAML 能容忍，.NET 下会报「找不到资源」。
		// 改为构造后以同一转换器建立绑定，语义不变。
		SetBinding(ContentProperty, new Binding("DataContext")
		{
			RelativeSource = RelativeSource.Self,
			Converter = new ROITempConverter()
		});
	}
}
