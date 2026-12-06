using System.Windows;
using System.Windows.Markup;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Wpf.Editors;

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
