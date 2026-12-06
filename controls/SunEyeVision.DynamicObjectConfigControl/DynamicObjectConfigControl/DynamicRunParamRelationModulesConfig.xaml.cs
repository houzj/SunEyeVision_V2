// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl/DynamicRunParamRelationModulesConfig.xaml.cs:1-28
//   关联模块多选列表控件：对外只暴露 ItemsSource 依赖属性。
using System.Collections;
using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.DynamicObjectConfigControl;

public partial class DynamicRunParamRelationModulesConfig : Control
{
	public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register("ItemsSource", typeof(IList), typeof(DynamicRunParamRelationModulesConfig), new PropertyMetadata(null));

	public IList ItemsSource
	{
		get
		{
			return (IList)GetValue(ItemsSourceProperty);
		}
		set
		{
			SetValue(ItemsSourceProperty, value);
		}
	}

	public DynamicRunParamRelationModulesConfig()
	{
		InitializeComponent();
	}
}
