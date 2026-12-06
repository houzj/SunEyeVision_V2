using System.Windows;
using System.Windows.Markup;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Wpf.Editors;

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
