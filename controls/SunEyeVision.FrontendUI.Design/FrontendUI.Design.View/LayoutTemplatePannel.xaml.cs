using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace SunEyeVision.FrontendUI.Design.View;

public partial class LayoutTemplatePannel : UserControl, IComponentConnector, IStyleConnector
{
	public event MouseButtonEventHandler LayoutTemplateChanged;

	public event RoutedEventHandler DelTemplateClick;

	public LayoutTemplatePannel()
	{
		InitializeComponent();
	}

	private void LayoutTemplate_click(object sender, MouseButtonEventArgs e)
	{
		if (LayoutTemplateChanged != null)
		{
			LayoutTemplateChanged(sender, e);
		}
	}

	private void Del_Click(object sender, RoutedEventArgs e)
	{
		if (DelTemplateClick != null)
		{
			DelTemplateClick(sender, e);
		}
	}
}
