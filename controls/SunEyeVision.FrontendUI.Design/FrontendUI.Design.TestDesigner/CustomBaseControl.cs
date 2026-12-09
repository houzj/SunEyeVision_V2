using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.CustomAttribute;
using ICSharpCode.WpfDesign.XamlDom;

namespace SunEyeVision.FrontendUI.Design.TestDesigner;

public class CustomBaseControl : ContentControl, IXamlObjectOwner, IShowPropertyFilter
{
	public static readonly DependencyProperty TextProperty;

	public XamlObject XamlObject { get; set; }

	public List<FilterProperty> ShowPropertyLstA { get; set; } = new List<FilterProperty>();

	public List<FilterProperty> HidePropertyLstA { get; set; } = new List<FilterProperty>();

	[ShowInPropertyGrid("文本", "Lang_Appearance", false, true, null, 99, 99, true)]
	public string Text
	{
		get
		{
			return (string)GetValue(TextProperty);
		}
		set
		{
			SetValue(TextProperty, value);
		}
	}

	[ShowInPropertyGrid("类型", "标识", true, true, null, 99, 99, true)]
	public string Type => this.GetContorlType();

	public CustomBaseControl()
	{
		ShowPropertyLstA.Clear();
		ShowPropertyLstA.Add(new FilterProperty("Margin", "位置", "Layout"));
		ShowPropertyLstA.Add(new FilterProperty("Foreground", "颜色", "Lang_Appearance"));
		ShowPropertyLstA.Add(new FilterProperty("FontSize", "字体大小", "Lang_Appearance"));
	}

	static CustomBaseControl()
	{
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(CustomBaseControl), new PropertyMetadata("hellworld"));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(CustomBaseControl), new FrameworkPropertyMetadata(typeof(CustomBaseControl)));
	}
}
