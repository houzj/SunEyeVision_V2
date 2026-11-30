using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.SourceCommon.GateWay.CommonLib;
using SunEyeVision.SourceCommon.Controls;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public partial class TitleBar : UserControl, IComponentConnector
{
	public BaseWindow WindowOwner { get; set; }

	public TitleBar()
	{
		InitializeComponent();
	}

	private void UserControl_Loaded(object sender, RoutedEventArgs e)
	{
	}

	private void BtnMinimizeClick(object sender, RoutedEventArgs e)
	{
		WindowOwner.WindowState = ((WindowOwner.WindowState != WindowState.Minimized) ? WindowState.Minimized : WindowState.Normal);
	}

	private void BtnMaxmizeClick(object sender, RoutedEventArgs e)
	{
		SetWindowState();
	}

	private void BtnCloseClick(object sender, RoutedEventArgs e)
	{
		bool isCancel = false;
		if (TitleMenueItemData.Instance.GWClose(ref isCancel) && !isCancel)
		{
			Close();
		}
	}

	private void Close()
	{
		WindowOwner.Close();
	}

	private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ClickCount == 2)
		{
			SetWindowState();
		}
	}

	private void SetWindowState()
	{
		WindowOwner.WindowState = ((WindowOwner.WindowState != WindowState.Maximized) ? WindowState.Maximized : WindowState.Normal);
	}

	private void SaveExecute(int nEventType, object eventParam)
	{
		if (nEventType == 6 && 6 == nEventType)
		{
			HikMessageBox.Show("保存成功！", MessageButtons.Normal, MessageIcons.Ok);
			CurrentUIHelper.Instance.GetDispatcher.Invoke(() =>
			{
				Close();
			});
		}
	}
}
