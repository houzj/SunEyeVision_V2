using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace SunEyeVision.FrontendUI.Wpf.Editors;

public partial class CurProcessInfoEditor : UserControl, IComponentConnector
{
	public CurProcessInfoEditor()
	{
		InitializeComponent();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		object dataContext = DataContext;
		PropertyNode val = (PropertyNode)((dataContext is PropertyNode) ? dataContext : null);
		CurProcessInfoEditorWindow curProcessInfoEditorWindow = new CurProcessInfoEditorWindow();
		if (curProcessInfoEditorWindow.ShowDialog() ?? true)
		{
			string selectedItem = curProcessInfoEditorWindow.SelectedItem;
			val.FirstProperty.SetValue((object)selectedItem);
		}
	}
}
