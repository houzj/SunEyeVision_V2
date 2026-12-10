using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.FrontendUI.Design.View;
using SunEyeVision.PropertyGrid.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class SubRootTemplateEditor : PropertyEditorBase
{
	private SubRoot root = null;

	public override void CreateBinding(PropertyItem propertyItem, DependencyObject element)
	{
		root = propertyItem.DataSourceObj as SubRoot;
	}

	public override FrameworkElement CreateElement(PropertyItem propertyItem)
	{
		FramePannel framePannel = new FramePannel
		{
			TextMargin = new Thickness(0.0, 0.0, -8.0, 0.0)
		};
		SubRootTemplateHelper source = new SubRootTemplateHelper();
		framePannel.SetBinding(FrameworkElement.DataContextProperty, new Binding("TemplateList")
		{
			Source = source
		});
		framePannel.ItemTemplate = SubRootTemplateHelper.DefaultDataTemplate;
		framePannel.TextBinding = new Binding("Name");
		framePannel.FrameTypeChanged += Pannel_FrameTypeChanged;
		return framePannel;
	}

	private void Pannel_FrameTypeChanged(object sender, MouseButtonEventArgs e)
	{
		SubRootTemplateItemData subRootTemplateItemData = (SubRootTemplateItemData)(sender as FrameworkElement).DataContext;
		ContentPresenter child = SunEyeVision.UIHelper.Extern.UIHelper.GetChild<ContentPresenter>(sender as DependencyObject);
		SubRootTemplateHelper.ApplayTemplate(root, child);
	}

	public override DependencyProperty GetDependencyProperty()
	{
		throw new Exception("不需要");
	}
}
