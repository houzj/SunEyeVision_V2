// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl/DynamicRunParamConfigWin.xaml.cs:1-91
//   运行参数配置窗：关闭前受加载进度保护；作为 IRelateControl 给配置数据提供「显示/进度/关闭」三件事。
//   差异（已在主证据文档记录）：原厂用 VM.ModuleControl 的 ProgressDialog 浮窗 + windowShadow 遮罩，
//   该浮窗无可用的原厂源码证据；本方用本产品同源的 SunEyeVision.PcUi.App.Controls.ProgressMask
//   承担同一合同（显示消息、设置进度、关闭），窗口本体与关闭保护逻辑保持不变。
using System.ComponentModel;
using System.Windows;
using SunEyeVision.PcUi.App.Common;

namespace SunEyeVision.DynamicObjectConfigControl;

public partial class DynamicRunParamConfigWin : ConfirmBaseWindow, IRelateControl
{
	private bool _isCloseDialog = true;

	public DynamicRunParamConfigWin()
	{
		InitializeComponent();
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		if (!_isCloseDialog)
		{
			e.Cancel = true;
			return;
		}
		DialogResult = true;
		base.OnClosing(e);
	}

	public void ShowProgressDialog(string msg)
	{
		Dispatcher.Invoke(() =>
		{
			_isCloseDialog = false;
			windowShadow.Visibility = Visibility.Visible;
			progressMask.Message = msg;
			progressMask.Value = 10;
			progressMask.Visibility = Visibility.Visible;
		});
	}

	public void CloseProgressDialog()
	{
		Dispatcher.Invoke(() =>
		{
			if (progressMask.Visibility != Visibility.Collapsed)
			{
				progressMask.Value = 100;
				progressMask.Visibility = Visibility.Collapsed;
			}
			if (windowShadow.Visibility != Visibility.Collapsed)
			{
				windowShadow.Visibility = Visibility.Collapsed;
			}
			if (!_isCloseDialog)
			{
				_isCloseDialog = true;
			}
		});
	}

	public void SetProgressValue(int value)
	{
		Dispatcher.Invoke(() =>
		{
			progressMask.Value = value;
		});
	}
}
