using System.Windows;
using System.Windows.Input;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// 全屏预览窗（原厂 <c>VM.ModuleControl.FullScreen : Window</c>，VM.ModuleControl.dll）。
/// 证据：myLibs\VM.ModuleControl.dll → FullScreen.xaml + FullScreen.xaml.cs:1-59 + WpfScreen.cs:1-72。
/// 行为按原厂保留：不进任务栏、置顶、按所在屏幕定位、打开即最大化、Esc 关闭、内容区双击关闭、
/// <see cref="SetChild"/> / <see cref="RemoveChild"/> 把已有控件临时移进移出。
/// </summary>
public partial class FullScreen : Window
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
