using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.Frontend.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

public partial class LayoutTypeEditorWin : BaseWindow, IComponentConnector
{
	public string SelectedStr = string.Empty;

	public int SelectedIndex = 0;

	public LayoutTypeEditorWin(string tempStr)
	{
		InitializeComponent();
		SelectedStr = tempStr;
		foreach (object item in (IEnumerable)cmbTextLayout.Items)
		{
			if (item is ComboBoxItem { Content: not null } comboBoxItem && comboBoxItem.Content.ToString() == tempStr)
			{
				comboBoxItem.IsSelected = true;
				int num = cmbTextLayout.Items.IndexOf(item);
				SelectedIndex = num + 1;
				break;
			}
		}
	}

	private void Apply_OnClick(object sender, RoutedEventArgs e)
	{
		SelectedStr = cmbTextLayout.Text;
		Close();
	}

	private void cmbTextLayout_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		SelectedIndex = cmbTextLayout.SelectedIndex + 1;
	}
}
