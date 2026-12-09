using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.FrontendUI.Design.View;
using SunEyeVision.PropertyGrid.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class TitleBarTemplateEditor : TemplateEditorBase
{
	private CustomTitleBar titleBar = null;

	public override void CreateBinding(PropertyItem propertyItem, DependencyObject element)
	{
		titleBar = propertyItem.DataSourceObj as CustomTitleBar;
	}

	public override FrameworkElement CreateElement(PropertyItem propertyItem)
	{
		FramePannel framePannel = new FramePannel();
		TitleBarTemplateHelper source = new TitleBarTemplateHelper();
		framePannel.SetBinding(FrameworkElement.DataContextProperty, new Binding("TemplateList")
		{
			Source = source
		});
		framePannel.ItemTemplate = TitleBarTemplateHelper.DefaultDataTemplate;
		framePannel.TextBinding = new Binding("Name");
		framePannel.FrameTypeChanged += Pannel_FrameTypeChanged;
		return framePannel;
	}

	private void Pannel_FrameTypeChanged(object sender, MouseButtonEventArgs e)
	{
		SubRootTemplateItemData subRootTemplateItemData = (SubRootTemplateItemData)(sender as FrameworkElement).DataContext;
		ContentPresenter child = SunEyeVision.UIHelper.Extern.UIHelper.GetChild<ContentPresenter>(sender as DependencyObject);
		TitleBarTemplateHelper.ApplayTemplate(titleBar, child);
	}
}
