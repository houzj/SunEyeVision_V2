using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;

namespace SunEyeVision.Frontend.Controls;

public partial class FullScreen : Window, IComponentConnector
{
	private void ModifyPrice_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			Close();
		}
	}

	public FullScreen()
	{
		InitializeComponent();
		Owner = Application.Current.MainWindow;
		ShowInTaskbar = false;
		Topmost = true;
		KeyDown += ModifyPrice_KeyDown;
		WpfScreen screenFrom = WpfScreen.GetScreenFrom(Owner);
		if (screenFrom != null)
		{
			Left = screenFrom.WorkingArea.Left;
			Top = screenFrom.WorkingArea.Top;
			WindowStyle = WindowStyle.None;
			WindowState = WindowState.Maximized;
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		WindowState = WindowState.Maximized;
	}

	public void SetChild(UIElement uiElm)
	{
		Content = uiElm;
	}

	public void RemoveChild()
	{
		Content = null;
	}

	private void window_MouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		Close();
	}
}
