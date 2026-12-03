using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;

namespace SunEyeVision.ModuleControl;

public partial class FullScreen : Window, IComponentConnector
{
	public FullScreen()
	{
		InitializeComponent();
		ShowInTaskbar = false;
		Topmost = true;
		KeyDown += ModifyPrice_KeyDown;
		WpfScreen screenFrom = WpfScreen.GetScreenFrom(Owner);
		if (screenFrom != null)
		{
			Left = screenFrom.WorkingArea.Left;
			Top = screenFrom.WorkingArea.Top;
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		WindowState = WindowState.Maximized;
	}

	public void SetChild(UIElement uiElm)
	{
		m_Grid.Children.Add(uiElm);
	}

	public void RemoveChild()
	{
		m_Grid.Children.Clear();
	}

	private void ModifyPrice_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			Close();
		}
	}

	private void m_Grid_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ClickCount == 2)
		{
			e.Handled = true;
			Close();
		}
	}

	private void btnExitFullScreen(object sender, RoutedEventArgs e)
	{
		Close();
	}
}
