using System;
using System.ComponentModel;
using System.Threading;
using System.Windows;
using SunEyeVision.Controls;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// 训练进度框（原厂 <c>VM.ModuleControl.ProgressDialog : Window</c>，VM.ModuleControl.dll）。
/// 证据：myLibs\VM.ModuleControl.dll → ProgressDialog.xaml + ProgressDialog.xaml.cs:1-86。
/// 视觉原样见同目录 ProgressDialog.xaml；行为按原厂保留：
/// - 不进任务栏，最小化时临时进任务栏（StateChanged）；
/// - 后台线程每 100ms 刷新 Topmost，与 <see cref="SevMessageBox"/>（原厂 HikMessageBox）互斥置顶；
/// - 数据上下文约定 <see cref="ProgressDialogContext"/>（Msg / Percent / IsShowProgressBar）。
/// </summary>
public partial class ProgressDialog : Window, INotifyPropertyChanged
{
	private bool isShowIntaskbar;

	private bool isAlive = true;

	public event PropertyChangedEventHandler PropertyChanged;

	public ProgressDialog()
	{
		InitializeComponent();
		isShowIntaskbar = (ShowInTaskbar = false);
		StateChanged += (object s, EventArgs e) =>
		{
			if (WindowState == WindowState.Minimized)
			{
				isShowIntaskbar = ShowInTaskbar;
				ShowInTaskbar = true;
			}
			else
			{
				ShowInTaskbar = isShowIntaskbar;
			}
		};
	}

	public void OnPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	protected override void OnInitialized(EventArgs e)
	{
		base.OnInitialized(e);
		Thread thread = new Thread(() =>
		{
			while (isAlive)
			{
				try
				{
					if (SevMessageBox.Alive)
					{
						Dispatcher.Invoke(() =>
						{
							Topmost = false;
						});
					}
					else
					{
						Dispatcher.Invoke(() =>
						{
							if (!Topmost)
							{
								Topmost = true;
							}
						});
					}
				}
				catch
				{
				}
				Thread.Sleep(100);
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	protected override void OnClosed(EventArgs e)
	{
		isAlive = false;
		base.OnClosed(e);
	}
}
