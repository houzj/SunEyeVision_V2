using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.FrontendUI.WPF.Controls;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace SunEyeVision.FrontendUI.WPF.Editors;

public partial class TabControlSourcesEditor : UserControl, IComponentConnector
{
	public TabControlSourcesEditor()
	{
		InitializeComponent();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		object dataContext = DataContext;
		PropertyNode val = (PropertyNode)((dataContext is PropertyNode) ? dataContext : null);
		if (val == null || val.FirstProperty == null || val.FirstProperty.DesignItem == null || !(val.FirstProperty.DesignItem.Component is Tab tab))
		{
			return;
		}
		TabControlSourcesEditorDialog tabControlSourcesEditorDialog = new TabControlSourcesEditorDialog
		{
			DataContext = tab
		};
		tab.EditTabItems.Clear();
		foreach (TabColumnItem tabColumn in tab.TabColumns)
		{
			EditTabItem item = new EditTabItem
			{
				TabItemName = tabColumn.Name
			};
			tab.EditTabItems.Add(item);
		}
		if (!(tabControlSourcesEditorDialog.ShowDialog() ?? true) || tab.EditTabItems == null || Enumerable.Count(tab.EditTabItems) <= 0)
		{
			return;
		}
		int num = Enumerable.Count(tab.EditTabItems);
		for (int i = 0; i < num; i++)
		{
			if (tab.TabColumns[i].TabItemName != tab.EditTabItems[i].TabItemName)
			{
				tab.TabColumns[i].TabItemName = tab.EditTabItems[i].TabItemName;
			}
		}
	}
}
