using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.FrontendUI.Wpf.Controls;
using SunEyeVision.FrontendUI.Wpf.Controls.Design;
using ICSharpCode.WpfDesign.Designer;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace SunEyeVision.FrontendUI.Wpf.Editors;

[TypeEditor(typeof(SubWindowEditorType))]
public partial class SubWindowBindingPathEditor : UserControl, IComponentConnector
{
	public SubWindowBindingPathEditor()
	{
		InitializeComponent();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		object dataContext = DataContext;
		PropertyNode val = (PropertyNode)((dataContext is PropertyNode) ? dataContext : null);
		if (val == null || val.FirstProperty == null || val.FirstProperty.DesignItem == null || !(val.FirstProperty.DesignItem.Component is SubWindow subWindow))
		{
			return;
		}
		FrontendWindow frontendWindow = FrontendWindowInstanceHelper.GetFrontendWindow();
		if (frontendWindow != null)
		{
			FrontTabControl tabControl = frontendWindow.GetTabControl();
			int itemIndex = tabControl.GetItemIndex(subWindow);
			if (itemIndex < 0)
			{
				FrontTabItem newItem = new FrontTabItem
				{
					DataContext = subWindow,
					ClosAble = true,
					Content = (object)new DesignSurface()
				};
				tabControl.Items.Add(newItem);
			}
			tabControl.Navigate(subWindow);
		}
	}
}
