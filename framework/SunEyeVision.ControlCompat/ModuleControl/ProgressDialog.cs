using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// 训练进度框（原厂 <c>VM.ModuleControl.ProgressDialog : Window</c>，VM.ModuleControl.dll）。
/// 证据：myLibs\VM.ModuleControl.dll → ProgressDialog.xaml + ProgressDialog.xaml.cs:1-86。
///
/// 原厂视觉（等待动画、无边框阴影、HikMessageBox 顶置避让线程）依赖 VM.Controls 的样式资源，
/// 本仓未迁该资源包，这里做**占位实现**：无边框窗口 + 文案 + 百分比，
/// 数据上下文按原厂约定是 <see cref="ProgressDialogContext"/>（Msg / Percent / IsShowProgressBar）。
/// 行为差异：原厂构造后另起后台线程每秒刷新 Topmost，这里不复制（占位窗不抢焦点）。
/// </summary>
public class ProgressDialog : Window
{
	private readonly TextBlock msgBlock = new TextBlock();

	private readonly TextBlock percentBlock = new TextBlock();

	private readonly ProgressBar progressBar = new ProgressBar
	{
		Height = 6,
		Minimum = 0,
		Maximum = 100,
		Margin = new Thickness(0, 8, 0, 0)
	};

	public ProgressDialog()
	{
		Width = 320;
		Height = 120;
		WindowStyle = WindowStyle.None;
		ResizeMode = ResizeMode.NoResize;
		ShowInTaskbar = false;
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		Background = Brushes.White;

		StackPanel panel = new StackPanel { Margin = new Thickness(16) };
		panel.Children.Add(msgBlock);
		panel.Children.Add(progressBar);
		panel.Children.Add(percentBlock);
		Content = panel;

		DataContextChanged += OnDataContextChanged;
	}

	/// <summary>原厂公开方法（ProgressDialog.xaml.cs:44-50）：手动触发属性变更通知。</summary>
	public void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue is ProgressDialogContext oldContext)
		{
			oldContext.PropertyChanged -= OnContextPropertyChanged;
		}
		if (e.NewValue is ProgressDialogContext newContext)
		{
			newContext.PropertyChanged += OnContextPropertyChanged;
			Apply(newContext);
		}
	}

	private void OnContextPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (sender is ProgressDialogContext context)
		{
			Apply(context);
		}
	}

	private void Apply(ProgressDialogContext context)
	{
		msgBlock.Text = context.Msg;
		percentBlock.Text = context.Percent + "%";
		progressBar.Value = context.Percent;
		progressBar.Visibility = context.IsShowProgressBar ? Visibility.Visible : Visibility.Collapsed;
	}
}
