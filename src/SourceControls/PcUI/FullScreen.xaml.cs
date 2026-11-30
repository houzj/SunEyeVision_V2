using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.SourceCommon.PcUI;

namespace SunEyeVision.SourceCommon.PcUI.Controls;

public partial class FullScreen : Window, IComponentConnector
{
	private class FullScreenInstance
	{
		internal static readonly FullScreen instance = new FullScreen();
	}

	public static FullScreen Instance => FullScreenInstance.instance;

	private void ModifyPrice_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			Hide();
		}
	}

	private void FullScreen_PreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		if (!(e.OriginalSource as FrameworkElement).IsMouseCaptured)
		{
			Hide();
			e.Handled = true;
		}
	}

	public FullScreen()
	{
		InitializeComponent();
		ShowInTaskbar = false;
		Topmost = true;
		KeyDown += ModifyPrice_KeyDown;
		PreviewMouseDoubleClick += FullScreen_PreviewMouseDoubleClick;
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
