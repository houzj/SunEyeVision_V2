using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using Apps.UIHelper.Extern;
using FrontendUI.Design.Controls;
using FrontendUI.Design.Tool;
using FrontendUI.Design.View;
using HandyControl.Controls;

namespace FrontendUI.Design.Editors;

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
		ContentPresenter child = UIHelper.GetChild<ContentPresenter>(sender as DependencyObject);
		SubRootTemplateHelper.ApplayTemplate(root, child);
	}

	public override DependencyProperty GetDependencyProperty()
	{
		throw new Exception("不需要");
	}
}
