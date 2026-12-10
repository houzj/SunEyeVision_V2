using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

public partial class MethodSourceEditorDialog : BaseWindow, IComponentConnector, IStyleConnector
{
	internal const int MaxCount = 10;

	public MethodSourceEditorDialog()
	{
		InitializeComponent();
	}

	private void Apply_OnClick(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
	}

	private void DeleteBtn_Click(object sender, RoutedEventArgs e)
	{
		if (sender != null && !(sender is Button { Tag: null }))
		{
		}
	}
}
