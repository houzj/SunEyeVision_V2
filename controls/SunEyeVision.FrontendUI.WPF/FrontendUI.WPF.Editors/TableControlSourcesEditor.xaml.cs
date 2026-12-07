using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.FrontendUI.WPF.Controls;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace SunEyeVision.FrontendUI.WPF.Editors;

public partial class TableControlSourcesEditor : UserControl, IComponentConnector
{
	public TableControlSourcesEditor()
	{
		InitializeComponent();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		object dataContext = DataContext;
		PropertyNode val = (PropertyNode)((dataContext is PropertyNode) ? dataContext : null);
		if (val != null && val.FirstProperty != null && val.FirstProperty.DesignItem != null && val.FirstProperty.DesignItem.Component is TableControl dataContext2)
		{
			TableControlSourcesEditorDialog tableControlSourcesEditorDialog = new TableControlSourcesEditorDialog
			{
				DataContext = dataContext2
			};
			if ((!tableControlSourcesEditorDialog.ShowDialog()) ?? false)
			{
			}
		}
	}
}
