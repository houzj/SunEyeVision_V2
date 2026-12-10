using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.FrontendUI.WPF.Controls;
using ICSharpCode.WpfDesign.PropertyGrid;
using SunEyeVision.PasswordWindowUI;

namespace SunEyeVision.FrontendUI.WPF.Editors;

public partial class SubWindowPasswordEditor : UserControl, IComponentConnector
{
	public SubWindowPasswordEditor()
	{
		InitializeComponent();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		object dataContext = DataContext;
		PropertyNode val = (PropertyNode)((dataContext is PropertyNode) ? dataContext : null);
		if (val == null || val.FirstProperty == null || val.FirstProperty.DesignItem == null || !(val.FirstProperty.DesignItem.Component is SubWindow subWindow))
		{
			return;
		}
		try
		{
			if (string.IsNullOrWhiteSpace(subWindow.SubWindowPassword))
			{
				PasswordSetWindow passwordSetWindow = new PasswordSetWindow();
				passwordSetWindow.ShowDialog();
				if (passwordSetWindow.IsPasswordOK)
				{
					subWindow.SubWindowPassword = passwordSetWindow.Password;
				}
				return;
			}
			PasswordCheckWindow passwordCheckWindow = new PasswordCheckWindow();
			passwordCheckWindow.OriginalPassword = subWindow.SubWindowPassword;
			passwordCheckWindow.ShowDialog();
			if (passwordCheckWindow.IsPasswordOK)
			{
				subWindow.SubWindowPassword = null;
			}
		}
		catch
		{
		}
	}
}
