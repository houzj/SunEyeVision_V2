using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// 全屏预览窗（原厂 <c>VM.ModuleControl.FullScreen : Window</c>，VM.ModuleControl.dll）。
/// 证据：myLibs\VM.ModuleControl.dll → FullScreen.xaml + FullScreen.xaml.cs:1-58。
///
/// 行为按原厂保留：不进任务栏、置顶、打开即最大化、Esc 关闭、内容区双击关闭、
/// 通过 <see cref="SetChild"/> / <see cref="RemoveChild"/> 把已有控件临时移进来再移回去
/// （面板的用法见 BatchTrainPage.xaml.cs:539、TrainRegionPage.xaml.cs:184）。
/// 与原厂的差异：原厂窗口的关闭按钮/标题栏样式资源未迁移，这里用无边框窗口 + 右上角关闭按钮。
/// </summary>
public class FullScreen : Window
{
	private readonly Grid contentGrid = new Grid();

	public FullScreen()
	{
		WindowStyle = WindowStyle.None;
		ResizeMode = ResizeMode.NoResize;
		ShowInTaskbar = false;
		Topmost = true;
		Background = Brushes.Black;

		Grid root = new Grid();
		root.Children.Add(contentGrid);

		Button closeButton = new Button
		{
			Content = "×",
			Width = 32,
			Height = 32,
			FontSize = 18,
			HorizontalAlignment = HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0, 8, 12, 0),
			Foreground = Brushes.White,
			Background = Brushes.Transparent,
			BorderThickness = new Thickness(0),
			Cursor = Cursors.Hand
		};
		closeButton.Click += (sender, e) => Close();
		root.Children.Add(closeButton);
		Content = root;

		KeyDown += OnKeyDown;
		contentGrid.PreviewMouseLeftButtonDown += OnContentPreviewMouseLeftButtonDown;
	}

	/// <summary>把已有控件移进全屏内容区（原厂 SetChild，FullScreen.xaml.cs:35-38）。</summary>
	public void SetChild(UIElement uiElm)
	{
		contentGrid.Children.Add(uiElm);
	}

	/// <summary>清空全屏内容区（原厂 RemoveChild，FullScreen.xaml.cs:40-43）。调用方负责把控件移回原父容器。</summary>
	public void RemoveChild()
	{
		contentGrid.Children.Clear();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		WindowState = WindowState.Maximized;
	}

	private void OnKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			Close();
		}
	}

	private void OnContentPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ClickCount == 2)
		{
			e.Handled = true;
			Close();
		}
	}
}
