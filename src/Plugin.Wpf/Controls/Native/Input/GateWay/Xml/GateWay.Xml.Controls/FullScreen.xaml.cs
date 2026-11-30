using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Xml.Controls;

public partial class FullScreen : Window, IComponentConnector
{
	private void ModifyPrice_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			Close();
		}
	}

	private void ModifyPrice_PreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		Close();
		e.Handled = true;
	}

	public FullScreen()
	{
		InitializeComponent();
		ShowInTaskbar = false;
		Topmost = true;
		KeyDown += ModifyPrice_KeyDown;
		PreviewMouseDoubleClick += ModifyPrice_PreviewMouseDoubleClick;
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
		m_Grid.Children.Add(uiElm);
	}

	public void RemoveChild()
	{
		m_Grid.Children.Clear();
	}
}
