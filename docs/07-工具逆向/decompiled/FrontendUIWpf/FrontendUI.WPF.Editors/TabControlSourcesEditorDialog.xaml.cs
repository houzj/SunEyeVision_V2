using System.Windows;
using System.Windows.Markup;
using VM.Controls;

namespace FrontendUI.WPF.Editors;

public partial class TabControlSourcesEditorDialog : BaseWindow, IComponentConnector
{
	public TabControlSourcesEditorDialog()
	{
		InitializeComponent();
	}

	private void Apply_OnClick(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}
}
