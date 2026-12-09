using System.Windows;
using System.Windows.Markup;
using VM.Controls;

namespace FrontendUI.Design.Editors;

public partial class TableControlSourcesEditorDialog : BaseWindow, IComponentConnector
{
	public TableControlSourcesEditorDialog()
	{
		InitializeComponent();
	}

	private void Apply_OnClick(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}
}
