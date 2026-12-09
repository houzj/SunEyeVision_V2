using System.Windows;
using System.Windows.Markup;
using SunEyeVision.Frontend.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

public partial class ValveSourceDialog : BaseWindow, IComponentConnector
{
	public bool IsConfirmed { get; set; }

	public ValveSourceDialog()
	{
		InitializeComponent();
	}

	private void Apply_Click(object sender, RoutedEventArgs e)
	{
		IsConfirmed = true;
		Close();
	}
}
