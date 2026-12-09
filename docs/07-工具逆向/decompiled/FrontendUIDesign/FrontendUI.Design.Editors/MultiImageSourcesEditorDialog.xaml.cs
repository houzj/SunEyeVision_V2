using System.Windows;
using System.Windows.Markup;
using VM.Controls;

namespace FrontendUI.Design.Editors;

public partial class MultiImageSourcesEditorDialog : BaseWindow, IComponentConnector
{
	public MultiImageSourcesEditorDialog()
	{
		InitializeComponent();
	}

	private void Apply_OnClick(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}
}
